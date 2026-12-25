using System;
using System.Windows;
using System.Windows.Media;

namespace ChenPet
{
    // Origin at the centre of the guard. The caller moves and rotates the whole sword.
    internal sealed class Blade
    {
        private const string Ink = "#30212D";
        private const string Etching =
            "M0 12 L3 18 0 23 -3 18Z " +
            "M-4.7 19 L-1 25 -1 35 -4.7 29Z M4.7 19 L1 25 1 35 4.7 29Z " +
            "M0 35 L3 40 0 46 -3 40Z M0 46 L1.2 50 1.2 67 0 74 -1.2 67 -1.2 50Z " +
            "M-4 66 L-1 76 -1 82 -4 76Z M4 66 L1 76 1 82 4 76Z " +
            "M0 81 L3.6 87 0 95 -3.6 87Z";

        private readonly DrawingGroup metal = ChenPet.Ink.Layer(PaintMetal);
        private readonly DrawingGroup fire = ChenPet.Ink.Layer(PaintFire);
        private readonly DrawingGroup knot = ChenPet.Ink.Layer(PaintKnot);
        private readonly DrawingGroup fringe = ChenPet.Ink.Layer(PaintFringe);

        private static Brush ColorOf(string hex)
        {
            return new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        }

        private static Brush Steel(string a, string b, string c)
        {
            LinearGradientBrush g = new LinearGradientBrush();
            g.StartPoint = new Point(0, 0);
            g.EndPoint = new Point(0.75, 1);
            g.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString(a), 0));
            g.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString(b), 0.47));
            g.GradientStops.Add(new GradientStop((Color)ColorConverter.ConvertFromString(c), 1));
            return g;
        }

        private static void Path(DrawingContext dc, string path, object fill, double edge = 0, string line = Ink)
        {
            Pen border = edge > 0 ? new Pen(ColorOf(line), edge) : null;
            if (border != null) border.LineJoin = PenLineJoin.Round;
            dc.DrawGeometry(fill is string ? ColorOf((string)fill) : (Brush)fill, border, Geometry.Parse(path));
        }

        private static void PaintMetal(DrawingContext dc)
        {
            Brush brass = Steel("#FFEBB6", "#D4AB76", "#906051");
            Brush iron = Steel("#A7968B", "#665965", "#413946");
            // Double bevel with an asymmetric, rounded cutting edge.
            Path(dc, "M-12 1 L-12.4 84 Q-12.6 93 -14 99 Q-10 107 1 110 Q10 102 12 95 L12 1Z",
                Steel("#D9CBBB", "#ABA09D", "#796D73"), 2.6);
            Path(dc, "M-12 2 L-12 84 Q-12 93 -13 99 Q-9 105 1 109 L-7.5 96 -7.5 2Z",
                Steel("#CEBDB1", "#FFF5D9", "#D1BC9D"));
            Path(dc, "M7 3 L11.4 3 11.4 95 Q9 102 1 109 L6.5 94Z", "#544B5A");
            Path(dc, "M0 5 L7 6 6.5 94 1 106 0 96Z", "#83777D");
            Path(dc, "M-7.5 3 L-7.5 96 -1 104 -5.8 95 -5.8 10Z M-11.9 75 L-11.9 49 -8.1 42 -8.1 55Z", "#F7E6C8");
            Path(dc, "M-12 3 L-12 12 -7 11 0 19 7 11 12 13 12 4Z", "#655463");
            Path(dc, Etching, "#453947");
            Path(dc, "M0 84 L1.6 87 0 91 -1.6 87Z M0 37.5 L1.2 40 0 42 -1.2 40Z", "#E8C387");

            // Leather grip with metal collars.
            Path(dc, "M-5 -41 L5 -41 5 -3 -5 -3Z", iron, 2);
            Path(dc, "M-3 -36 H0 V-8 H-3Z", "#CBBBA8");
            Path(dc, "M-5 -25 L5 -28 5 -25 -5 -22Z M-5 -19 L5 -22 5 -19 -5 -16Z", "#453A4A");
            Path(dc, "M-6 -37 H6 V-32 H-6Z M-6 -13 H6 V-9 H-6Z", brass, 1.7);
            // Hollow pommel, with the two recesses cut all the way through.
            Path(dc, "F0 M-9 -54 Q0 -51 9 -54 L7 -49 C16 -48 13 -36 5 -37 L-5 -37 C-13 -36 -16 -48 -7 -49Z " +
                "M-5 -46 C-11 -47 -10 -39 -5 -40Z M5 -46 C11 -47 10 -39 5 -40Z", iron, 2.1);
            Path(dc, "M-8 -53 Q0 -50 8 -53 L6 -50 Q0 -47 -6 -50Z", "#F2DBAE");
            Path(dc, "M0 -50 L4 -45 0 -40 -4 -45Z", brass, 1.4);
            Path(dc, "M0 -47.5 L1.7 -45 0 -42.5 -1.7 -45Z", "#97384A");

            // Upswept bronze guard and the central seal.
            Path(dc, "M-24 -7 Q-17 -5 -12 -7 L-7 -10 -5 -8 H5 L7 -10 12 -7 Q17 -5 24 -7 " +
                "Q21 -2 22 5 Q14 2 8 6 L0 14 -8 6 Q-14 2 -22 5 Q-21 -2 -24 -7Z", iron, 2.5);
            Path(dc, "M-22 -5 L-15 -4 -8 -7 -10 -3 -16 0 -21 -1Z M22 -5 L15 -4 8 -7 10 -3 16 0 21 -1Z", brass);
            Path(dc, "M-21 3 L-13 0 -5 3 -5 6 -13 3Z M21 3 L13 0 5 3 5 6 13 3Z", "#D9C9AD");
            Path(dc, "M0 -9 L8 -2 7 4 0 12 -7 4 -8 -2Z", brass, 1.9);
            Path(dc, "M0 -6 L5 0 0 8 -5 0Z", "#5D293A", 1.2);
            Path(dc, "M0 -4 L3.7 0 0 5.7 -3.7 0Z", "#C34A4F");
            Path(dc, "M0 -4 L0 1 -3.7 0Z", "#FFCF91");
        }

        private static void PaintFire(DrawingContext dc)
        {
            Path(dc, Etching, "#E85331", 3.1, "#65FF7444");
            Path(dc, Etching, "#FFF9CF", 0.85, "#FFAE59");
            Path(dc, "M0 -6 L5 0 0 8 -5 0Z M0 -48 L2.4 -45 0 -42 -2.4 -45Z", "#FFED97", 1.2, "#FF8748");
            Path(dc, "M-11.5 10 L-11.9 88 -13 99 -9 103 -10.5 98 -9 85Z M11 12 L11 94 9.5 97Z", "#FFF1AD");
        }

        private static void PaintKnot(DrawingContext dc)
        {
            Path(dc, "M0 0 Q4 5 0 12 Q-4 5 0 0Z", "#CD8A66", 1.7);
            Path(dc, "M0 5 L4 10 0 15 -4 10Z", "#AF354A", 1.7);
            Path(dc, "M0 8 L1.6 10 0 12 -1.6 10Z", "#FFE89C");
        }

        private static void PaintFringe(DrawingContext dc)
        {
            Path(dc, "M-2.3 0 C-6 8 -2 14 -5 22 Q-1 21 1 17 L1 21 Q8 16 3 0Z",
                Steel("#ED7955", "#B23449", "#73253B"), 1.65);
            Path(dc, "M-1 2 Q2 11 -2 17 L-1 11Z", "#FFAA72");
            Path(dc, "M-3 0 H3 V3 H-3Z", "#EDC785", 1.3);
        }

        public void Draw(DrawingContext dc, double seconds, double power, double cordAngle)
        {
            dc.DrawDrawing(metal);
            if (power > 0.005)
            {
                dc.PushOpacity(Math.Min(1, power) * (0.94 + 0.06 * Math.Sin(seconds * 11)));
                dc.DrawDrawing(fire);
                dc.Pop();
            }
            // The solver supplies an angle relative to the guard. The free silk
            // bends slightly beyond the knot as the weapon changes direction.
            dc.PushTransform(new TranslateTransform(19.5, 2.5));
            dc.PushTransform(new RotateTransform(cordAngle));
            dc.DrawDrawing(knot);
            dc.PushTransform(new TranslateTransform(0, 14));
            dc.PushTransform(new RotateTransform(6 * Math.Sin(seconds * 2.6 - 1.1)));
            dc.DrawDrawing(fringe);
            dc.Pop();
            dc.Pop();
            dc.Pop();
            dc.Pop();
        }
    }
}
