using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace ChenPet
{
    // Positions are in the same logical coordinate system as the hands.
    internal sealed class Keys
    {
        private sealed class Cap
        {
            public Point Center;
            public double Width;
            public int[] Codes;
            public Drawing Side, Rest, Lit, Legend, Idle;
            public TranslateTransform Position;
            public double Travel, Speed;
            public bool Down;
        }

        private readonly List<Cap> caps = new List<Cap>();
        private readonly Dictionary<int, Cap> targets = new Dictionary<int, Cap>();
        private readonly Drawing keyboard, idle, legends, mouse, roller, jewel;
        private readonly GlyphTypeface font;
        private readonly Drawing[] click = new Drawing[3];
        private readonly Brush well = Gradient("#4E2436", "#3C2030");
        private readonly Brush ivory = Gradient("#FFFDF1", "#FFDFAF");
        private readonly Brush peach = Gradient("#FFF0D7", "#FFA88D");
        private readonly Brush wine = Gradient("#E97968", "#AC364E");
        private readonly Brush gold = Gradient("#FFFFC0", "#FFAB28");
        private readonly Brush brass = Gradient("#FFE6A6", "#9B6250");
        private readonly Brush amber = Ink("#FFE9AF");
        private readonly Brush enamel = Ink("#76283A");
        private readonly Pen rim = Line("#3E2330", 1.1);
        private readonly Brush glow = Freeze(new RadialGradientBrush(
            Color.FromArgb(220, 255, 193, 61), Color.FromArgb(0, 249, 118, 33)));
        private readonly Pen border = Line("#322331", 3.6);

        public Keys()
        {
            new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.Bold,
                FontStretches.Normal).TryGetGlyphTypeface(out font);
            // All five rows span 15 units. Aliases keep the function row and
            // number pad in sync with their counterparts on this compact board.
            Add(0, 0, 1, "*", true, 27, 192);
            for (int i = 0; i < 10; i++)
            {
                int n = (i + 1) % 10;
                Add(0, i + 1, 1, n.ToString(), false, 48 + n, 96 + n, 112 + i);
            }
            Add(0, 11, 1, "-", false, 189, 109, 122);
            Add(0, 12, 1, "+", false, 187, 107, 123);
            Add(0, 13, 2, "back", true, 8, 46);

            Add(1, 0, 1.5, "tab", true, 9);
            Letters(1, 1.5, "QWERTYUIOP");
            Add(1, 11.5, 1, "[", false, 219, 36);
            Add(1, 12.5, 1, "]", false, 221, 35);
            Add(1, 13.5, 1.5, "|", true, 220, 33);

            Add(2, 0, 1.75, "caps", true, 20);
            Letters(2, 1.75, "ASDFGHJKL");
            Add(2, 10.75, 1, ";", false, 186);
            Add(2, 11.75, 1, "'", false, 222);
            Add(2, 12.75, 2.25, "enter", true, 13);

            Add(3, 0, 2.25, "shift", true, 16, 160);
            Letters(3, 2.25, "ZXCVBNM");
            Add(3, 9.25, 1, "<", false, 188);
            Add(3, 10.25, 1, ">", false, 190, 110);
            Add(3, 11.25, 1, "?", false, 191, 111);
            Add(3, 12.25, 1.75, "shift", true, 161, 34);
            Add(3, 14, 1, "up", true, 38);

            Add(4, 0, 1.25, "ctrl", true, 17, 162);
            Add(4, 1.25, 1.25, "*", false, 91, 92);
            Add(4, 2.5, 1.25, "alt", true, 18, 164);
            Add(4, 3.75, 5.5, "sword", false, 32);
            Add(4, 9.25, 1.25, "alt", true, 165);
            Add(4, 10.5, 1.5, "ctrl", false, 163, 93, 45, 106, 144, 145);
            Add(4, 12, 1, "left", true, 37);
            Add(4, 13, 1, "down", true, 40);
            Add(4, 14, 1, "right", true, 39);

            keyboard = ChenPet.Ink.Layer(Keyboard);
            jewel = ChenPet.Ink.Layer(dc => {
                dc.DrawEllipse(glow, null, new Point(164, 369), 44, 12);
                Path(dc, gold, Line("#FFFEE1", 1.2), "M156 369 L164 364 L172 369 L164 374 Z");
            });
            idle = ChenPet.Ink.Layer(dc => { foreach (Cap cap in caps) dc.DrawDrawing(cap.Idle); });
            legends = ChenPet.Ink.Layer(dc => {
                foreach (Cap cap in caps)
                {
                    if (cap.Legend == null) continue;
                    dc.PushTransform(cap.Position);
                    dc.DrawDrawing(cap.Legend);
                    dc.Pop();
                }
            });
            mouse = ChenPet.Ink.Layer(Mouse);
            roller = ChenPet.Ink.Layer(dc => Button(dc, 2, false));
            for (int i = 0; i < 3; i++)
                click[i] = ChenPet.Ink.Layer(dc => Button(dc, i, true));
        }

        private void Letters(int row, double x, string text)
        {
            foreach (char c in text) Add(row, x++, 1, c.ToString(), false, c);
        }

        private void Add(int row, double x, double width, string mark, bool red, params int[] codes)
        {
            double step = 14.2 + row * .51;
            var cap = new Cap {
                Center = new Point(166.5 + (x + width / 2 - 7.5) * step, 277 + row * (15 + .25 * row)),
                Width = width * step - 1.35, Codes = codes
            };
            cap.Position = Freeze(new TranslateTransform(cap.Center.X, cap.Center.Y));
            cap.Side = ChenPet.Ink.Layer(dc => Side(dc, cap.Width, mark, red));
            cap.Rest = ChenPet.Ink.Layer(dc => Keycap(dc, cap.Width, mark, red, false));
            cap.Lit = ChenPet.Ink.Layer(dc => Keycap(dc, cap.Width, mark, red, true));
            cap.Idle = ChenPet.Ink.Layer(dc => {
                dc.PushTransform(cap.Position);
                dc.DrawDrawing(cap.Side);
                dc.DrawDrawing(cap.Rest);
                dc.Pop();
            });
            if (mark.Length == 1 && mark != "*" && mark != "|" && font != null)
            {
                ushort glyph;
                if (font.CharacterToGlyphMap.TryGetValue(mark[0], out glyph))
                {
                    Geometry outline = font.GetGlyphOutline(glyph, 9, 9);
                    if (outline.Bounds.Height > 7)
                        outline = font.GetGlyphOutline(glyph, 8, 8);
                    Rect bounds = outline.Bounds;
                    double y = bounds.Height > 5 ? -bounds.Y - bounds.Height / 2 : 2.8;
                    cap.Legend = ChenPet.Ink.Layer(dc => {
                        dc.PushTransform(new TranslateTransform(-bounds.X - bounds.Width / 2, y));
                        dc.DrawGeometry(Ink("#5D383A"), null, outline);
                        dc.Pop();
                    });
                }
            }
            foreach (int code in codes) targets[code] = cap;
            caps.Add(cap);
        }

        public Point Target(int vk)
        {
            Cap cap;
            return targets.TryGetValue(vk, out cap) ? cap.Center : targets[32].Center;
        }

        public double Offset(int vk)
        {
            Cap cap;
            return targets.TryGetValue(vk, out cap) ? cap.Travel : 0;
        }

        private static double Pressure(Cap cap, Func<int, double> pressure)
        {
            double p = 0;
            foreach (int vk in cap.Codes) p = Math.Max(p, pressure(vk));
            return p;
        }

        // The mechanical bottom stop damps the downstroke. The return spring
        // overshoots briefly. Solve the damped oscillator exactly at any tick rate.
        public void Step(double dt, Func<int, double> keyPressure)
        {
            if (dt <= 0) return;
            foreach (Cap cap in caps)
            {
                bool pressed = Pressure(cap, keyPressure) >= (cap.Down ? .55 : .62);
                if (!cap.Down && pressed)
                {
                    double impulse = cap == targets[32] ? 55 : 34;
                    foreach (Cap near in caps)
                    {
                        double gap = Math.Abs(near.Center.X - cap.Center.X) - (near.Width + cap.Width) * .5;
                        if (near.Center.Y == cap.Center.Y && gap > 0 && gap < 3 && !near.Down)
                            near.Speed = Math.Min(impulse, near.Speed + impulse);
                    }
                }
                cap.Down = pressed;
            }
            foreach (Cap cap in caps)
            {
                double rest = cap.Down ? 4.45 : 0;
                double y = cap.Travel - rest;
                if (y == 0 && cap.Speed == 0) continue;
                double drag = cap.Down ? 40 : 11.5;
                double freq = cap.Down ? 44 : 34;
                double a = Math.Exp(-drag * dt), sn = Math.Sin(freq * dt), cs = Math.Cos(freq * dt);
                double q = (cap.Speed + drag * y) / freq;
                double moved = a * (y * cs + q * sn);
                cap.Speed = freq * a * (q * cs - y * sn) - drag * moved;
                cap.Travel = rest + moved;
                if (Math.Abs(moved) < .015 && Math.Abs(cap.Speed) < .5)
                {
                    cap.Speed = 0;
                    cap.Travel = rest;
                }
            }
        }

        public Point MouseCenter(double dx, double dy)
        {
            return new Point(337 + 3 * dx, 317 + 3 * dy);
        }

        public void Draw(DrawingContext dc, Func<int, double> keyPressure,
                         Func<int, double> mousePressure, double wheel, double dx, double dy,
                         double petSize = 260)
        {
            dc.DrawDrawing(keyboard);
            bool moving = false;
            foreach (Cap cap in caps)
                if (cap.Travel != 0 || cap.Down) { moving = true; break; }
            if (!moving)
            {
                dc.DrawDrawing(idle);
                if (petSize >= 200) dc.DrawDrawing(legends);
            }
            else
            {
                foreach (Cap cap in caps)
                {
                    bool still = cap.Travel == 0 && !cap.Down;
                    if (still) dc.DrawDrawing(cap.Idle);
                    if (still && (petSize < 200 || cap.Legend == null)) continue;
                    dc.PushTransform(cap.Position);
                    if (!still)
                    {
                        double p = Pressure(cap, keyPressure);
                        if (p > 0)
                        {
                            dc.PushOpacity(p);
                            dc.DrawEllipse(glow, null, new Point(), cap.Width * .55 + 9, 16);
                            dc.Pop();
                        }
                        // The skirt telescopes into the switch while the rigid top
                        // and its legend move by precisely the fingertip offset.
                        dc.PushTransform(new ScaleTransform(1, 1 - cap.Travel / 9.8, 0, 9.8));
                        dc.DrawDrawing(cap.Side);
                        dc.Pop();
                        dc.PushTransform(new TranslateTransform(0, cap.Travel));
                        dc.DrawDrawing(cap.Down ? cap.Lit : cap.Rest);
                    }
                    if (petSize >= 200 && cap.Legend != null) dc.DrawDrawing(cap.Legend);
                    if (!still) dc.Pop();
                    dc.Pop();
                }
                if (targets[32].Down) dc.DrawDrawing(jewel);
            }

            Point pos = MouseCenter(dx, dy);
            dc.PushTransform(new TranslateTransform(pos.X, pos.Y));
            dc.DrawDrawing(mouse);
            for (int i = 0; i < 3; ++i)
            {
                // The wheel sits above both buttons even while a click is held.
                if (i == 2) dc.DrawDrawing(roller);
                double p = mousePressure(i);
                if (i == 2) p = Math.Max(p, Math.Abs(wheel));
                if (p <= 0) continue;
                dc.PushOpacity(p);
                dc.PushTransform(new TranslateTransform(0, .95 * p));
                dc.DrawDrawing(click[i]);
                dc.Pop();
                dc.Pop();
            }
            if (wheel != 0)
            {
                dc.PushOpacity(Math.Abs(wheel));
                dc.PushTransform(new TranslateTransform(0, -13 - 3 * wheel));
                dc.DrawDrawing(wheel > 0 ? scrollUp : scrollDown);
                dc.Pop();
                dc.Pop();
            }
            dc.Pop();
        }

        private void Keyboard(DrawingContext dc)
        {
            // Bevel, inset switch plate and front fascia recede toward the hands.
            Path(dc, Gradient("#A14B52", "#532238"), border,
                "M22 354 L42 272 Q44 263 56 263 H275 Q287 263 289 274 L306 354 V366 Q306 379 292 379 H37 Q22 379 22 366 Z");
            Path(dc, Gradient("#E78868", "#AE3848"), Line("#66263C", 1.8),
                "M24 349 L43 272 Q45 264 56 264 H275 Q286 264 288 274 L304 349 Q307 362 292 362 H37 Q21 362 24 349Z");
            Path(dc, null, Line("#FFB481", 2.1),
                "M27 345 L45 272 Q47 266 56 266 H275 Q284 266 286 274 L301 346");
            Path(dc, well, Line("#FFD093", 2.1),
                "M36 348 L52 274 Q53 268 61 268 H271 Q279 268 280 275 L295 348 Q297 356 288 356 H43 Q34 356 36 348Z");
            Path(dc, null, Line("#FC8661", 1.6), "M36 360 H291");
            Path(dc, null, Line("#A75251", 2.3), "M39 375 H289");
            for (int i = 0; i < 2; ++i)
            {
                if (i == 1) dc.PushTransform(new ScaleTransform(-1, 1, 164, 0));
                Path(dc, brass, rim,
                    "M23 351 L26 339 L29 345 Q27 356 37 357 L51 357 L55 362 L49 366 H36 Q26 366 23 361Z");
                Path(dc, amber, null, "M24 351 Q26 359 40 358 H48 L50 360 H37 Q25 360 24 351");
                Path(dc, brass, rim, "M24 363 Q28 368 36 367 H48 L43 377 H35 Q24 377 24 366Z");
                dc.DrawEllipse(amber, rim, new Point(35, 372), 2.3, 2.3);
                Path(dc, brass, null, "M51 370 L58 366 L65 370 L58 374 Z M67 370 L76 368 H130 L123 371 H76Z M131 370 L137 366 L143 370 L137 374Z");
                Path(dc, amber, null, "M143 363 Q150 367 160 367 L163 375 Q151 373 143 363Z");
                if (i == 1) dc.Pop();
            }
            Path(dc, brass, rim, "M150 369 L164 360 L178 369 L164 378 Z");
            Path(dc, enamel, rim, "M155 369 L164 363 L173 369 L164 375 Z");
            Path(dc, Ink("#FF8364"), null, "M156 369 L164 364 L169 367 L164 370 Z");
            dc.DrawEllipse(amber, null, new Point(162, 367.4), 1.6, 1.1);
        }

        private void Side(DrawingContext dc, double w, string mark, bool red)
        {
            var lacquer = red ? Gradient("#B43A4D", "#762537")
                        : mark == "sword" ? Gradient("#F59862", "#CF5361") : Gradient("#F1AB84", "#B97162");
            dc.DrawRoundedRectangle(lacquer, Line("#452233", 1.25),
                new Rect(-w / 2, -3, w, 12.8), 3.6, 3.6);
            dc.DrawLine(Line(red ? "#DB5852" : "#FFD393", 1.25), new Point(-w / 2 + 2.6, 7.1), new Point(w / 2 - 3.7, 7.1));
            if (mark == "F" || mark == "J")
                dc.DrawLine(Line("#FFEFCD", 1.6), new Point(-2.3, 7.6), new Point(2.3, 7.6));
        }

        private void Keycap(DrawingContext dc, double w, string mark, bool red, bool lit)
        {
            double left = -w / 2;
            Brush face = lit ? gold : red ? wine : mark == "sword" ? peach : ivory;
            dc.DrawRoundedRectangle(face,
                Line(lit ? "#FFFFDA" : red ? "#F68D68" : "#8B4742", lit ? 1.3 : .9),
                new Rect(left + .35, -5.6, w - .7, 11.1), 3.5, 3.5);
            dc.DrawLine(Line(lit ? "#FFFFFF" : red ? "#FFAF85" : "#FFFFFF", 1.3),
                new Point(left + 3.35, -4.1), new Point(-left - 4, -4.1));
            dc.DrawEllipse(Ink(red && !lit ? "#FFBEA0" : "#FFFFFF"), null, new Point(left + 2.25, -2.5), .72, 1);
            if (mark == "F" || mark == "J")
                dc.DrawLine(Line("#DF8C65", 1.05), new Point(-2.3, 4), new Point(2.3, 4));
            if (mark.Length == 1 && mark != "*" && mark != "|") return;
            Brush glyph = Ink(lit ? "#39262A" : (red ? "#FFF2C5" : "#342B30"));
            var pen = Freeze(new Pen(glyph, 1.5) { LineJoin = PenLineJoin.Round, StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round });
            switch (mark)
            {
                case "sword":
                    Path(dc, lit ? Ink("#A64C2D") : enamel, null, "M-25,0 L-16,-2.2 H8 V-4 L13,-1.5 L19,-1.2 L21,-2.4 L25,0 L21,2.4 L19,1.2 L13,1.5 L8,4 V2.2 H-16 Z");
                    Path(dc, Ink("#FFF7C3"), null, "M-20,0 L-16,-1.1 H7 V0 Z M-38,0 L-34,-3 L-30,0 L-34,3 Z M30,0 L34,-3 L38,0 L34,3 Z");
                    Path(dc, amber, null, "M9,0 L10,-1.3 L11,0 L10,1.3 Z M19,0 L20,-1 L21,0 L20,1 Z");
                    break;
                case "*": Path(dc, glyph, null, "M0,-3.6 L1,-1 L4,0 L1,1 L0,3 L-1,1 L-4,0 L-1,-1 Z"); break;
                case "|": Path(dc, null, pen, "M-1.7,-2.4 L1.7,2.4"); break;
                case "back": Path(dc, null, pen, "M-2,-2.4 L-5,0 L-2,2.4 M-5,0 H5"); break;
                case "enter": Path(dc, null, pen, "M-3,-1.7 L-6,0.5 L-3,2.7 M-6,.5 H5 V-2.5"); break;
                case "tab": Path(dc, null, pen, "M0,-2 L3,0 L0,2 M-4,0 H3 M5,-2 V2"); break;
                case "caps": Path(dc, glyph, null, "M-4,.4 L0,-3 L4,.4 Z M-2,1.3 H2 V2.3 H-2 Z"); break;
                case "shift": Path(dc, null, pen, "M0,-2.8 L4,0 H2 V2 H-2 V0 H-4 Z"); break;
                case "up": case "ctrl": Path(dc, null, pen, "M-2.8,.7 L0,-1.7 L2.8,.7"); break;
                case "down": Path(dc, null, pen, "M-2.8,-1.6 L0,.8 L2.8,-1.6"); break;
                case "left": Path(dc, null, pen, "M1,-2.4 L-2,0 L1,2.4"); break;
                case "right": Path(dc, null, pen, "M-1,-2.4 L2,0 L-1,2.4"); break;
                case "alt": Path(dc, null, pen, "M-4,-2 H-1 L2,1.6 H4 M1,-2 H4"); break;
            }
        }

        private void Mouse(DrawingContext dc)
        {
            Path(dc, Gradient("#BE4A4E", "#69243B"), border,
                "M-24 3 C-24 -20 -17 -33 0 -33 C17 -33 24 -20 24 3 L24 11 C24 24 15 34 0 34 C-15 34 -24 24 -24 11 Z");
            Path(dc, Gradient("#FFFBE1", "#E9A37D"), Line("#5C2E3B", 1.4),
                "M-22 0 C-21 -17 -14 -31 0 -31 C14 -31 21 -17 22 0 Q24 26 0 27 Q-24 26 -22 0Z");
            Path(dc, Gradient("#FFF5D8", "#FFC197"), null,
                "M-19 1 Q0 -5 19 1 Q18 21 0 22 Q-18 20 -19 1Z");
            Path(dc, null, Line("#FFE09B", 1.7), "M-20 15 Q-17 29 0 29 Q17 29 20 15");
            Path(dc, null, Line("#FFFFFF", 2.2), "M-17 4 Q-17 8 -15 11");
            Path(dc, wine, Line("#70273A", 1.4), "M0 1 Q1 8 11 10 Q3 11 0 22 Q-3 11 -11 10 Q-1 8 0 1 Z");
            Path(dc, amber, null, "M0 5 L3 10 L0 16 L-3 10 Z");
            Path(dc, wine, Line("#482231", 1.2), "M12 24 L16 29 L13 37 L9 30 Z");
            Path(dc, Ink("#FFD184"), null, "M11 28 L14 30 L12 34 Z");
            for (int i = 0; i < 2; i++) Button(dc, i, false);
        }

        private void Button(DrawingContext dc, int i, bool lit)
        {
            if (i == 2)
            {
                if (lit) dc.DrawEllipse(glow, null, new Point(0, -15), 10, 12);
                dc.DrawRoundedRectangle(well, null, new Rect(-4.6, -24, 9.2, 19), 3, 3);
                dc.DrawRoundedRectangle(lit ? gold : Gradient("#E28A61", "#973440"),
                    Line(lit ? "#E9BB6B" : "#292329", .72), new Rect(-3, -22, 6, 15), 2, 2);
                Path(dc, null, Line("#FFDA8B", 1.2), "M-1.6,-12 H1.6 M-1.6,-15 H1.6 M-1.6,-18 H1.6");
                return;
            }
            if (i == 1) dc.PushTransform(new ScaleTransform(-1, 1));
            if (lit) dc.DrawEllipse(glow, null, new Point(-10, -13), 11, 13);
            Path(dc, lit ? gold : Gradient("#FFFDF1", "#FFDDAC"),
                Line(lit ? "#E8B767" : "#754040", 1.3),
                "M-22 0 C-21 -15 -16 -30 -.7 -30 L-.7 -3 Q-9 -5 -22 0 Z");
            Path(dc, null, Line("#FFFFFF", 2), "M-18 -7 Q-15 -21 -7 -24");
            if (i == 1) dc.Pop();
        }

        private readonly Drawing scrollUp = ChenPet.Ink.Layer(dc => Path(dc, null, Line("#973723", 1.4), "M-1.7,1 L0,-1 L1.7,1"));
        private readonly Drawing scrollDown = ChenPet.Ink.Layer(dc => Path(dc, null, Line("#973723", 1.4), "M-1.7,-1 L0,1 L1.7,-1"));

        private static T Freeze<T>(T value) where T : Freezable { value.Freeze(); return value; }
        private static Color ColorOf(string value) { return (Color)ColorConverter.ConvertFromString(value); }
        private static Brush Ink(string value) { return Freeze(new SolidColorBrush(ColorOf(value))); }
        private static Brush Gradient(string top, string bottom) { return Freeze(new LinearGradientBrush(ColorOf(top), ColorOf(bottom), 90)); }
        private static Pen Line(string rgb, double width) { return Freeze(new Pen(Ink(rgb), width) { LineJoin = PenLineJoin.Round, StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }); }
        private static void Path(DrawingContext dc, Brush fill, Pen outline, string path) { dc.DrawGeometry(fill, outline, Geometry.Parse(path)); }
    }
}
