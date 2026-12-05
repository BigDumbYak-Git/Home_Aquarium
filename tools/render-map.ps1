<#
.SYNOPSIS
  Renders a Stardew .tmx map (CSV layers, tilesheet PNGs next to the map) to a PNG,
  with optional overlays for WallID / FloorID regions. Lets Claude "see" a map.

.EXAMPLE
  pwsh tools/render-map.ps1 "src/[CP] Home Aquarium/assets/maps/interior.tmx" out.png -Regions
#>
param(
    [Parameter(Mandatory)] [string]$Map,
    [Parameter(Mandatory)] [string]$Out,
    [switch]$Regions,
    [int]$Scale = 2
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$mapPath = (Resolve-Path -LiteralPath $Map).Path
$dir = Split-Path -Parent $mapPath
[xml]$x = Get-Content -Raw -LiteralPath $mapPath
$W = [int]$x.map.width; $H = [int]$x.map.height; $T = 16

$sheets = foreach ($ts in $x.map.tileset) {
    $src = Join-Path $dir $ts.image.source
    if (-not (Test-Path -LiteralPath $src)) { $src = "$src.png" }
    [pscustomobject]@{ First = [int]$ts.firstgid; Cols = [int]$ts.columns; Img = [System.Drawing.Image]::FromFile($src) }
}
$sheets = $sheets | Sort-Object First -Descending

$bmp = New-Object System.Drawing.Bitmap ($W * $T * $Scale), ($H * $T * $Scale)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.InterpolationMode = 'NearestNeighbor'; $g.PixelOffsetMode = 'Half'
$g.Clear([System.Drawing.Color]::Black)

foreach ($layer in $x.map.layer) {
    if ($layer.name -notin 'Back', 'Buildings', 'Front', 'AlwaysFront') { continue }
    $vals = ($layer.data.'#text' -replace '\s', '').Split(',')
    for ($i = 0; $i -lt $vals.Length; $i++) {
        $gid = [int64]$vals[$i] -band 0x1FFFFFFF
        if ($gid -eq 0) { continue }
        $s = $sheets | Where-Object { $_.First -le $gid } | Select-Object -First 1
        $local = $gid - $s.First
        $srcRect = New-Object System.Drawing.Rectangle (($local % $s.Cols) * $T), ([math]::Floor($local / $s.Cols) * $T), $T, $T
        $dst = New-Object System.Drawing.Rectangle (($i % $W) * $T * $Scale), ([math]::Floor($i / $W) * $T * $Scale), ($T * $Scale), ($T * $Scale)
        $g.DrawImage($s.Img, $dst, $srcRect, 'Pixel')
    }
}

if ($Regions) {
    $wall = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(110, 255, 0, 0))
    $floor = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(70, 0, 120, 255))
    foreach ($og in $x.map.objectgroup) {
        foreach ($o in $og.object) {
            foreach ($p in $o.properties.property) {
                $b = if ($p.name -eq 'WallID') { $wall } elseif ($p.name -eq 'FloorID') { $floor } else { $null }
                if ($b) { $g.FillRectangle($b, [int]([double]$o.x * $Scale), [int]([double]$o.y * $Scale), $T * $Scale, $T * $Scale) }
            }
        }
    }
    # grid labels every 5 tiles
    $font = New-Object System.Drawing.Font 'Arial', 7
    for ($cx = 0; $cx -lt $W; $cx += 5) { $g.DrawString("$cx", $font, [System.Drawing.Brushes]::Yellow, $cx * $T * $Scale, 0) }
    for ($cy = 0; $cy -lt $H; $cy += 5) { $g.DrawString("$cy", $font, [System.Drawing.Brushes]::Yellow, 0, $cy * $T * $Scale) }
}

$bmp.Save($Out, [System.Drawing.Imaging.ImageFormat]::Png)
$g.Dispose(); $bmp.Dispose(); $sheets | ForEach-Object { $_.Img.Dispose() }
Write-Host "wrote $Out"
