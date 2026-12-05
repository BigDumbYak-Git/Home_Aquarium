"""
Checks a decoratable Stardew interior .tmx against the rules in docs/specs/F02-interior.md.

    python tools/check-map.py "src/[CP] Home Aquarium/assets/maps/interior.tmx"

Prints ERROR (will break or not work in game), WARN (probably wrong) and INFO lines.
Rules come from the vanilla Shed.tmx / FarmHouse*.tmx layouts:
  - a tilesheet with id 'walls_and_floors' must exist
  - WallID on the TOP row of a 3-tall wall: Back y and y+1 are walls_and_floors
    wall tiles, Buildings y+2 is the walls_and_floors wall base, Buildings y / y+1 empty
  - FloorID tiles are walls_and_floors floor tiles on Back
"""
import re
import sys
from collections import Counter, defaultdict, deque

FLOOR_START = 336  # walls_and_floors: local index >= 336 is flooring, below is wallpaper

problems = Counter()


def out(level, msg):
    problems[level] += 1
    print(f"{level:5} {msg}")


def load(path):
    s = open(path, encoding="utf-8").read()
    m = re.search(r'<map [^>]*width="(\d+)" height="(\d+)"', s)
    W, H = int(m.group(1)), int(m.group(2))
    tilesets = [(int(a), b) for a, b in re.findall(r'<tileset firstgid="(\d+)" name="([^"]+)"', s)]
    layers = {}
    for lm in re.finditer(r'<layer [^>]*name="([^"]+)"[^>]*>\s*<data encoding="csv">(.*?)</data>', s, re.S):
        vals = [int(v) & 0x1FFFFFFF for v in lm.group(2).replace("\n", "").split(",") if v.strip()]
        layers[lm.group(1)] = [vals[i * W:(i + 1) * W] for i in range(H)]
    mapprops = dict(re.findall(r'<map .*?<properties>(.*?)</properties>', s, re.S)[0:1] and
                    re.findall(r'<property name="([^"]+)"[^>]*value="([^"]*)"',
                               re.search(r'<map .*?<properties>(.*?)</properties>', s, re.S).group(1)))
    # tile properties: TileData objects in object layers named after tile layers
    tprops = []  # (layer, x, y, name, value)
    for og in re.finditer(r'<objectgroup [^>]*name="([^"]+)"[^>]*>(.*?)</objectgroup>', s, re.S):
        for om in re.finditer(r'<object [^>]*x="([\d.]+)" y="([\d.]+)"[^>]*>(.*?)</object>', og.group(2), re.S):
            x, y = int(float(om.group(1))) // 16, int(float(om.group(2))) // 16
            for name, value in re.findall(r'<property name="([^"]+)"[^>]*value="([^"]*)"', om.group(3)):
                tprops.append((og.group(1), x, y, name, value))
    return W, H, tilesets, layers, mapprops, tprops


def main(path):
    W, H, tilesets, L, mp, tp = load(path)
    print(f"Map {W}x{H}, layers {list(L)}, tilesheets {[n for _, n in tilesets]}\n")
    wf = next((g for g, n in tilesets if n == "walls_and_floors"), None)
    if wf is None:
        out("ERROR", "No tilesheet named 'walls_and_floors': the game crashes on entry.")
        return
    wf_end = min([g for g, _ in tilesets if g > wf] + [10 ** 9])
    is_wf = lambda gid: wf <= gid < wf_end
    is_wall = lambda gid: is_wf(gid) and gid - wf < FLOOR_START
    is_floor = lambda gid: is_wf(gid) and gid - wf >= FLOOR_START
    back, bld = L.get("Back"), L.get("Buildings")
    inb = lambda x, y: 0 <= x < W and 0 <= y < H

    # ---- region IDs
    def ids(prop):
        return [part.strip().split(" ")[0] for part in mp.get(prop, "").split(",") if part.strip()]
    wall_ids, floor_ids = ids("WallIDs"), ids("FloorIDs")
    print(f"WallIDs: {wall_ids}   FloorIDs: {floor_ids}")
    walls = defaultdict(list); floors = defaultdict(list)
    for layer, x, y, n, v in tp:
        if n in ("WallID", "FloorID"):
            if layer != "Back":
                out("ERROR", f"{n} '{v}' at ({x},{y}) is on object layer '{layer}'; it must be on 'Back'.")
            (walls if n == "WallID" else floors)[v].append((x, y))
    for kind, declared, used in (("WallID", wall_ids, walls), ("FloorID", floor_ids, floors)):
        for rid in used:
            if rid not in declared:
                out("ERROR", f"{kind} '{rid}' is used on tiles but not listed in the map's {kind}s property.")
        for rid in declared:
            if rid not in used:
                out("WARN", f"{kind}s lists '{rid}' but no tile is tagged with it.")

    # ---- walls
    tagged_wall_cells = set()
    for rid, pts in walls.items():
        rows = Counter(y for _, y in pts)
        print(f"  WallID {rid}: {len(pts)} tags, rows {dict(sorted(rows.items()))}")
        for x, y in pts:
            if (x, y - 1) in pts:
                out("WARN", f"WallID {rid} at ({x},{y}) sits directly under another WallID tag. Only tag the TOP row of a wall.")
            if not (inb(x, y + 2)):
                out("ERROR", f"WallID {rid} at ({x},{y}) is too close to the map bottom for a 3-tall wall.")
                continue
            if not is_wall(back[y][x]) or not is_wall(back[y + 1][x]):
                out("ERROR", f"WallID {rid} at ({x},{y}): Back rows {y},{y+1} must be walls_and_floors WALL tiles (wallpaper won't show).")
            if bld[y][x] or bld[y + 1][x]:
                out("ERROR", f"WallID {rid} at ({x},{y}): Buildings has a tile at row {y} or {y+1}; it will cover the wallpaper.")
            if not is_wall(bld[y + 2][x]):
                out("WARN", f"WallID {rid} at ({x},{y}): Buildings row {y+2} has no walls_and_floors wall base (vanilla puts one there; it also blocks walking).")
            tagged_wall_cells |= {(x, y), (x, y + 1)}
    for y in range(H):
        for x in range(W):
            if is_wall(back[y][x]) and (x, y) not in tagged_wall_cells:
                out("WARN", f"Back ({x},{y}) is a walls_and_floors wall tile with no WallID covering it; it won't change with wallpaper.")

    # ---- floors
    tagged_floor = set()
    for rid, pts in floors.items():
        print(f"  FloorID {rid}: {len(pts)} tiles")
        for x, y in pts:
            if (x, y) in tagged_floor:
                out("WARN", f"({x},{y}) has more than one FloorID.")
            tagged_floor.add((x, y))
            if not is_floor(back[y][x]):
                out("ERROR", f"FloorID {rid} at ({x},{y}): Back tile is not a walls_and_floors FLOOR tile, so flooring won't change it.")
    # floor tiles hidden under a Buildings tile (edges, wall bases) can't be seen, so they don't matter
    untagged = [(x, y) for y in range(H) for x in range(W)
                if is_floor(back[y][x]) and (x, y) not in tagged_floor and not bld[y][x]]
    for x, y in untagged[:15]:
        out("WARN", f"Back ({x},{y}) is a walls_and_floors floor tile with no FloorID; it won't change with flooring.")
    if len(untagged) > 15:
        out("WARN", f"...and {len(untagged) - 15} more untagged floor tiles.")

    # ---- warps / entry
    print()
    warps = mp.get("Warp", "").split()
    entry = None
    for i in range(0, len(warps) - 4, 5):
        x, y, target, tx, ty = int(warps[i]), int(warps[i + 1]), warps[i + 2], warps[i + 3], warps[i + 4]
        print(f"  Warp ({x},{y}) -> {target}")
        if not inb(x, y):
            out("ERROR", f"Warp tile ({x},{y}) is outside the map.")
            continue
        if target == "Farm":
            entry = (x, y - 1)
            ex, ey = entry
            if not inb(ex, ey) or not back[ey][ex] or bld[ey][ex]:
                out("ERROR", f"Players arrive one tile above the farm warp, at ({ex},{ey}), but that tile is blocked or empty.")
            elif inb(x, y + 1) and back[y + 1][x]:
                out("WARN", f"Farm warp ({x},{y}) isn't at the map's edge; check it's the doorway tile.")
    if entry is None:
        out("ERROR", "No Warp to Farm: players can't leave (and the game uses it to place arriving players).")

    # ---- tile-change properties pointing at nothing
    for prop in ("DayTiles", "NightTiles"):
        parts = mp.get(prop, "").split()
        for i in range(0, len(parts) - 3, 4):
            layer, x, y = parts[i], int(parts[i + 1]), int(parts[i + 2])
            if layer in L and inb(x, y) and not L[layer][y][x]:
                out("WARN", f"{prop}: {layer} ({x},{y}) has no tile (leftover from an old layout? window tiles live here).")

    # ---- actions
    for layer, x, y, n, v in tp:
        if n in ("Action", "TouchAction"):
            print(f"  {n} on {layer} ({x},{y}): {v}")

    # ---- reachability
    if entry and back:
        passable = lambda x, y: inb(x, y) and back[y][x] and not bld[y][x]
        seen = {entry}; q = deque([entry])
        while q:
            x, y = q.popleft()
            for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                if (nx, ny) not in seen and passable(nx, ny):
                    seen.add((nx, ny)); q.append((nx, ny))
        for rid, pts in floors.items():
            unreached = [p for p in pts if p not in seen and passable(*p)]
            if unreached:
                out("WARN", f"FloorID {rid}: {len(unreached)} walkable tiles can't be reached from the door, e.g. {unreached[:3]}.")
        print(f"  Reachable walkable tiles from the door: {len(seen)}")

    print(f"\n{problems['ERROR']} error(s), {problems['WARN']} warning(s)")


if __name__ == "__main__":
    main(sys.argv[1])
