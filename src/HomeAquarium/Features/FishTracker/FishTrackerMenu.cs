using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewModdingAPI;
using StardewValley;
using StardewValley.BellsAndWhistles;
using StardewValley.Menus;

namespace HomeAquarium.Features.FishTracker
{
    /// <summary>F06: the fish-tracking computer. A grid of every fish (left) and details for the selected one (right).</summary>
    internal sealed class FishTrackerMenu : IClickableMenu
    {
        private enum Filter { All, Missing, Today, Legendary }

        private const int Pad = 40;
        private const int Cols = 8;
        private const int MaxRows = 6;
        private const int MinRows = 2;
        private const int Cell = 72;
        private const int TabHeight = 56;
        private const int MenuWidth = 1120;
        private const int MenuHeight = 720;

        private readonly ITranslationHelper i18n;
        private readonly List<FishInfo> allFish;
        private List<FishInfo> shown = new();
        private Filter filter = Filter.All;
        private int page;
        private FishInfo? selected;
        private FishInfo? hovered;
        /// <summary>Grid rows that fit on screen (fewer on small windows; more pages instead).</summary>
        private int rows = MaxRows;
        /// <summary>First detail row shown under the fish's name (mouse wheel over the panel scrolls it).</summary>
        private int detailScroll;
        private int detailRowCount;
        private bool detailOverflow;

        private readonly List<(Filter Filter, Rectangle Bounds)> tabs = new();
        private Rectangle grid;
        private Rectangle panel;
        private ClickableTextureComponent prevButton = null!;
        private ClickableTextureComponent nextButton = null!;

        public FishTrackerMenu(ITranslationHelper i18n)
            : base(0, 0, MenuWidth, MenuHeight, showUpperRightCloseButton: true)
        {
            this.i18n = i18n;
            this.allFish = FishDataBuilder.Build(i18n);
            this.Layout();
            this.ApplyFilter();
            Game1.playSound("bigSelect");
        }

        private int PageSize => Cols * this.rows;
        private int PageCount => Math.Max(1, (int)Math.Ceiling(this.shown.Count / (double)this.PageSize));

        /*********
        ** Layout and state
        *********/
        private void Layout()
        {
            this.width = Math.Min(MenuWidth, Game1.uiViewport.Width);
            // 96px above the box for the title scroll, plus a small margin.
            this.height = Math.Min(MenuHeight, Game1.uiViewport.Height - 128);
            this.xPositionOnScreen = (Game1.uiViewport.Width - this.width) / 2;
            this.yPositionOnScreen = (Game1.uiViewport.Height - this.height) / 2 + 48;
            this.initializeUpperRightCloseButton();

            int x = this.xPositionOnScreen + Pad;
            int y = this.yPositionOnScreen + Pad;

            this.tabs.Clear();
            int tabX = x;
            foreach (Filter f in Enum.GetValues<Filter>())
            {
                int w = (int)Game1.smallFont.MeasureString(this.FilterLabel(f)).X + 40;
                this.tabs.Add((f, new Rectangle(tabX, y, w, TabHeight)));
                tabX += w + 12;
            }

            // Space under the grid: page arrows (16 + 44), legend (12 + 28), bottom padding.
            int gridTop = y + TabHeight + 24;
            int spaceBelow = 16 + 44 + 12 + 28 + Pad;
            this.rows = Math.Clamp((this.yPositionOnScreen + this.height - spaceBelow - gridTop) / Cell, MinRows, MaxRows);
            this.page = Math.Clamp(this.page, 0, this.PageCount - 1);
            this.grid = new Rectangle(x, gridTop, Cols * Cell, this.rows * Cell);
            int panelX = this.grid.Right + 32;
            this.panel = new Rectangle(panelX, this.grid.Y, this.xPositionOnScreen + this.width - Pad - panelX, this.yPositionOnScreen + this.height - Pad - this.grid.Y);

            int arrowY = this.grid.Bottom + 16;
            this.prevButton = new ClickableTextureComponent(new Rectangle(this.grid.X, arrowY, 48, 44), Game1.mouseCursors, new Rectangle(352, 495, 12, 11), 4f);
            this.nextButton = new ClickableTextureComponent(new Rectangle(this.grid.Right - 48, arrowY, 48, 44), Game1.mouseCursors, new Rectangle(365, 495, 12, 11), 4f);
        }

        private void ApplyFilter()
        {
            this.shown = this.filter switch
            {
                Filter.Missing => this.allFish.Where(f => !f.Caught && f.CountsForCollection).ToList(),
                Filter.Today => this.allFish.Where(f => f.CatchableToday).ToList(),
                Filter.Legendary => this.allFish.Where(f => f.Legendary).ToList(),
                _ => this.allFish
            };
            this.page = 0;
            if (this.selected is null || !this.shown.Contains(this.selected))
            {
                this.selected = this.shown.FirstOrDefault();
                this.detailScroll = 0;
            }
        }

        private string FilterLabel(Filter f)
        {
            return this.i18n.Get("tracker.filter." + f.ToString().ToLowerInvariant());
        }

        private IEnumerable<(FishInfo Fish, Rectangle Bounds)> VisibleCells()
        {
            int start = this.page * this.PageSize;
            for (int i = 0; i < this.PageSize && start + i < this.shown.Count; i++)
                yield return (this.shown[start + i], new Rectangle(this.grid.X + i % Cols * Cell, this.grid.Y + i / Cols * Cell, Cell, Cell));
        }

        private void ChangePage(int delta)
        {
            int next = Math.Clamp(this.page + delta, 0, this.PageCount - 1);
            if (next != this.page)
            {
                this.page = next;
                Game1.playSound("shwip");
            }
        }

        /*********
        ** Input
        *********/
        public override void receiveLeftClick(int x, int y, bool playSound = true)
        {
            base.receiveLeftClick(x, y, playSound);

            foreach ((Filter f, Rectangle bounds) in this.tabs)
            {
                if (bounds.Contains(x, y) && f != this.filter)
                {
                    this.filter = f;
                    this.ApplyFilter();
                    Game1.playSound("smallSelect");
                    return;
                }
            }

            if (this.prevButton.containsPoint(x, y)) { this.ChangePage(-1); return; }
            if (this.nextButton.containsPoint(x, y)) { this.ChangePage(1); return; }

            foreach ((FishInfo fish, Rectangle bounds) in this.VisibleCells())
            {
                if (bounds.Contains(x, y))
                {
                    this.selected = fish;
                    this.detailScroll = 0;
                    Game1.playSound("smallSelect");
                    return;
                }
            }
        }

        public override void receiveScrollWheelAction(int direction)
        {
            if (this.panel.Contains(Game1.getMouseX(), Game1.getMouseY()))
            {
                int next = direction > 0 ? this.detailScroll - 1 : (this.detailOverflow ? this.detailScroll + 1 : this.detailScroll);
                next = Math.Clamp(next, 0, Math.Max(0, this.detailRowCount - 1));
                if (next != this.detailScroll)
                {
                    this.detailScroll = next;
                    Game1.playSound("shiny4");
                }
                return;
            }
            this.ChangePage(direction > 0 ? -1 : 1);
        }

        public override void receiveGamePadButton(Buttons b)
        {
            if (b is Buttons.LeftShoulder or Buttons.LeftTrigger) this.ChangePage(-1);
            else if (b is Buttons.RightShoulder or Buttons.RightTrigger) this.ChangePage(1);
            else base.receiveGamePadButton(b);
        }

        public override void performHoverAction(int x, int y)
        {
            base.performHoverAction(x, y);
            this.hovered = this.VisibleCells().FirstOrDefault(c => c.Bounds.Contains(x, y)).Fish;
            this.prevButton.tryHover(x, y);
            this.nextButton.tryHover(x, y);
        }

        public override void gameWindowSizeChanged(Rectangle oldBounds, Rectangle newBounds)
        {
            base.gameWindowSizeChanged(oldBounds, newBounds);
            this.Layout();
        }

        /*********
        ** Drawing
        *********/
        public override void draw(SpriteBatch b)
        {
            if (!Game1.options.showMenuBackground)
                b.Draw(Game1.fadeToBlackRect, Game1.graphics.GraphicsDevice.Viewport.Bounds, Color.Black * 0.6f);
            else
                this.drawBackground(b);

            Game1.drawDialogueBox(this.xPositionOnScreen, this.yPositionOnScreen - 96, this.width, this.height + 96, speaker: false, drawOnlyBox: true);
            SpriteText.drawStringWithScrollCenteredAt(b, this.i18n.Get("tracker.title"), this.xPositionOnScreen + this.width / 2, this.yPositionOnScreen - 64);

            this.DrawTabs(b);
            this.DrawGrid(b);
            this.DrawPanel(b);

            base.draw(b); // close button
            if (this.hovered is not null)
                drawHoverText(b, this.hovered.Name, Game1.smallFont);
            this.drawMouse(b);
        }

        private void DrawTabs(SpriteBatch b)
        {
            foreach ((Filter f, Rectangle r) in this.tabs)
            {
                drawTextureBox(b, Game1.mouseCursors, new Rectangle(432, 439, 9, 9), r.X, r.Y, r.Width, r.Height, f == this.filter ? Color.White : Color.White * 0.55f, 4f, drawShadow: false);
                string label = this.FilterLabel(f);
                Vector2 size = Game1.smallFont.MeasureString(label);
                Utility.drawTextWithShadow(b, label, Game1.smallFont, new Vector2(r.Center.X - size.X / 2, r.Center.Y - size.Y / 2 + 2), Game1.textColor);
            }

            int caught = this.allFish.Count(f => f.Caught && f.CountsForCollection);
            string summary = this.i18n.Get("tracker.summary", new { caught, total = this.allFish.Count(f => f.CountsForCollection) });
            Vector2 sumSize = Game1.smallFont.MeasureString(summary);
            Utility.drawTextWithShadow(b, summary, Game1.smallFont, new Vector2(this.panel.Right - sumSize.X, this.tabs[0].Bounds.Center.Y - sumSize.Y / 2), Game1.textColor);
        }

        private void DrawGrid(SpriteBatch b)
        {
            if (this.shown.Count == 0)
            {
                Utility.drawTextWithShadow(b, this.i18n.Get("tracker.empty"), Game1.smallFont, new Vector2(this.grid.X + 8, this.grid.Y + 8), Game1.textColor);
            }

            foreach ((FishInfo fish, Rectangle r) in this.VisibleCells())
            {
                Rectangle inner = new(r.X + 2, r.Y + 2, r.Width - 4, r.Height - 4);
                Color bg = fish == this.selected ? Color.CornflowerBlue * 0.55f
                    : fish.Legendary ? Color.Gold * 0.45f
                    : Color.SaddleBrown * 0.18f;
                if (fish == this.hovered && fish != this.selected)
                    bg = Color.Lerp(bg, Color.White, 0.35f);
                b.Draw(Game1.staminaRect, inner, bg);

                Texture2D texture = fish.Item.GetTexture();
                Rectangle source = fish.Item.GetSourceRect();
                var pos = new Vector2(r.Center.X - source.Width * 2, r.Center.Y - source.Height * 2);
                b.Draw(texture, pos, source, fish.Caught ? Color.White : Color.Black * 0.35f, 0f, Vector2.Zero, 4f, SpriteEffects.None, 1f);

                if (fish.InTank)
                {
                    var dot = new Rectangle(r.Right - 18, r.Y + 6, 12, 12);
                    b.Draw(Game1.staminaRect, new Rectangle(dot.X - 2, dot.Y - 2, dot.Width + 4, dot.Height + 4), Color.Black * 0.6f);
                    b.Draw(Game1.staminaRect, dot, Color.DeepSkyBlue);
                }
            }

            if (this.PageCount > 1)
            {
                if (this.page > 0) this.prevButton.draw(b);
                if (this.page < this.PageCount - 1) this.nextButton.draw(b);
                string pageText = $"{this.page + 1} / {this.PageCount}";
                Vector2 size = Game1.smallFont.MeasureString(pageText);
                Utility.drawTextWithShadow(b, pageText, Game1.smallFont, new Vector2(this.grid.Center.X - size.X / 2, this.prevButton.bounds.Center.Y - size.Y / 2), Game1.textColor);
            }

            // legend
            int ly = this.prevButton.bounds.Bottom + 12;
            b.Draw(Game1.staminaRect, new Rectangle(this.grid.X, ly + 6, 12, 12), Color.DeepSkyBlue);
            Utility.drawTextWithShadow(b, this.i18n.Get("tracker.legend.tank"), Game1.smallFont, new Vector2(this.grid.X + 20, ly - 4), Game1.textColor, 0.8f);
            int lx = this.grid.X + 20 + (int)(Game1.smallFont.MeasureString(this.i18n.Get("tracker.legend.tank")).X * 0.8f) + 24;
            b.Draw(Game1.staminaRect, new Rectangle(lx, ly + 6, 12, 12), Color.Gold);
            Utility.drawTextWithShadow(b, this.i18n.Get("tracker.legend.legendary"), Game1.smallFont, new Vector2(lx + 20, ly - 4), Game1.textColor, 0.8f);
        }

        private void DrawPanel(SpriteBatch b)
        {
            drawTextureBox(b, Game1.menuTexture, new Rectangle(0, 256, 60, 60), this.panel.X, this.panel.Y, this.panel.Width, this.panel.Height, Color.White, 1f, drawShadow: false);
            FishInfo? fish = this.selected;
            if (fish is null)
                return;

            int x = this.panel.X + 28;
            int y = this.panel.Y + 28;
            int textWidth = this.panel.Width - 56;

            // sprite + name
            Rectangle source = fish.Item.GetSourceRect();
            b.Draw(fish.Item.GetTexture(), new Vector2(x, y), source, fish.Caught ? Color.White : Color.Black * 0.35f, 0f, Vector2.Zero, 5f, SpriteEffects.None, 1f);
            int nameX = x + source.Width * 5 + 16;
            string name = Game1.parseText(fish.Name, Game1.dialogueFont, this.panel.Right - 28 - nameX);
            Utility.drawTextWithShadow(b, name, Game1.dialogueFont, new Vector2(nameX, y + 4), Game1.textColor);
            y += Math.Max(source.Height * 5, (int)Game1.dialogueFont.MeasureString(name).Y) + 12;

            // Everything below the name scrolls as one list of rows.
            var rowsToDraw = new List<(string Text, Color Color, int Indent, int GapBefore)>();
            string status = fish.Caught
                ? this.i18n.Get("tracker.caught", new { count = fish.TimesCaught, size = fish.BiggestSize })
                : this.i18n.Get("tracker.notcaught");
            rowsToDraw.Add((status, fish.Caught ? Color.DarkGreen : Color.DarkRed, 0, 0));
            var badges = new List<string>();
            if (fish.Legendary) badges.Add(this.i18n.Get("tracker.legend.legendary"));
            if (fish.InTank) badges.Add(this.i18n.Get("tracker.legend.tank"));
            if (badges.Count > 0)
                rowsToDraw.Add((string.Join("  ·  ", badges), Color.DarkSlateBlue, 0, 0));
            if (!fish.CountsForCollection)
                rowsToDraw.Add((this.i18n.Get("tracker.notcounted"), Color.DarkSlateBlue, 0, 0));

            int gap = 8;
            foreach ((string label, string value) in this.GetFacts(fish))
            {
                rowsToDraw.Add(($"{label}: {value}", Game1.textColor, 0, gap));
                gap = 0;
            }

            rowsToDraw.Add((this.i18n.Get("tracker.label.where") + ":", Game1.textColor, 0, 8));
            List<string> places = fish.Locations.Count > 0 ? fish.Locations : new List<string> { this.i18n.Get("tracker.where.unknown") };
            foreach (string place in places)
                rowsToDraw.Add(("• " + place, Game1.textColor, 12, 0));

            this.detailRowCount = rowsToDraw.Count;
            this.detailScroll = Math.Clamp(this.detailScroll, 0, Math.Max(0, rowsToDraw.Count - 1));
            this.detailOverflow = false;
            int bottom = this.panel.Bottom - 28;
            int hintHeight = (int)Game1.smallFont.MeasureString("X").Y + 4;

            if (this.detailScroll > 0)
                y = this.DrawWrapped(b, this.i18n.Get("tracker.above", new { count = this.detailScroll }), x, y, textWidth, Game1.textColor * 0.6f);
            for (int i = this.detailScroll; i < rowsToDraw.Count; i++)
            {
                (string text, Color color, int indent, int gapBefore) = rowsToDraw[i];
                if (i == this.detailScroll)
                    gapBefore = 0;
                string wrapped = Game1.parseText(text, Game1.smallFont, textWidth - indent);
                int rowHeight = gapBefore + (int)Game1.smallFont.MeasureString(wrapped).Y + 4;
                int needed = i < rowsToDraw.Count - 1 ? rowHeight + hintHeight : rowHeight;
                if (y + needed > bottom)
                {
                    this.detailOverflow = true;
                    this.DrawWrapped(b, this.i18n.Get("tracker.more", new { count = rowsToDraw.Count - i }), x, y, textWidth, Game1.textColor * 0.6f);
                    break;
                }
                y += gapBefore;
                Utility.drawTextWithShadow(b, wrapped, Game1.smallFont, new Vector2(x + indent, y), color);
                y += rowHeight - gapBefore;
            }
        }

        private List<(string Label, string Value)> GetFacts(FishInfo fish)
        {
            var facts = new List<(string Label, string Value)>();
            if (!fish.HasFishData)
                facts.Add((this.i18n.Get("tracker.label.note"), this.i18n.Get("tracker.nodata")));
            else if (fish.IsTrapFish)
            {
                facts.Add((this.i18n.Get("tracker.label.how"), this.i18n.Get("tracker.crabpot")));
                facts.Add((this.i18n.Get("tracker.label.seasons"), this.i18n.Get("tracker.any")));
            }
            else
            {
                string seasons = fish.OnIsland && fish.Seasons.Count < 4
                    ? this.SeasonList(fish.Seasons) + " " + this.i18n.Get("tracker.island")
                    : this.SeasonList(fish.Seasons);
                facts.Add((this.i18n.Get("tracker.label.seasons"), seasons));
                facts.Add((this.i18n.Get("tracker.label.weather"), this.i18n.Get("tracker.weather." + (fish.Weather ?? "both"))));
                facts.Add((this.i18n.Get("tracker.label.time"), fish.Times.Count == 0 ? this.i18n.Get("tracker.any")
                    : string.Join(", ", fish.Times.Select(t => (string)this.i18n.Get("tracker.timerange", new { start = Game1.getTimeOfDayString(t.Start), end = Game1.getTimeOfDayString(t.End) })))));
                facts.Add((this.i18n.Get("tracker.label.difficulty"), this.i18n.Get("tracker.difficulty", new
                {
                    value = fish.Difficulty,
                    behavior = this.i18n.Get("tracker.behavior." + fish.Behavior).Default(fish.Behavior ?? "")
                })));
                if (fish.MinFishingLevel > 0)
                    facts.Add((this.i18n.Get("tracker.label.level"), fish.MinFishingLevel.ToString()));
            }
            return facts;
        }

        private string SeasonList(List<string> seasons)
        {
            return seasons.Count is 0 or 4 ? this.i18n.Get("tracker.any") : string.Join(", ", seasons.Select(FishDataBuilder.SeasonName));
        }

        private int DrawWrapped(SpriteBatch b, string text, int x, int y, int width, Color color)
        {
            string wrapped = Game1.parseText(text, Game1.smallFont, width);
            Utility.drawTextWithShadow(b, wrapped, Game1.smallFont, new Vector2(x, y), color);
            return y + (int)Game1.smallFont.MeasureString(wrapped).Y + 4;
        }
    }
}
