using System;
using System.Windows;
using System.Windows.Media;
using System.Collections.Generic;
using System.Globalization;

namespace ChenPet
{
    // Cached paths and immutable layers keep small linework sharp at any display scale.
    internal static class Ink
    {
        public const string Line = "311D29";
        public const string Gold = "FED589";
        static readonly Dictionary<string, Brush> tones = new Dictionary<string, Brush>();
        static readonly Dictionary<string, Pen> pens = new Dictionary<string, Pen>();
        static readonly Dictionary<string, Geometry> shapes = new Dictionary<string, Geometry>();

        static Color Tone(string color) { return (Color)ColorConverter.ConvertFromString("#"+color); }
        public static Brush B(string color)
        {
            if(color == null) return null;
            Brush result;
            if(tones.TryGetValue(color, out result)) return result;
            string[] swatches = color.Split('/');
            if(swatches.Length==1) result=new SolidColorBrush(Tone(color));
            else
            {
                var gradient = new LinearGradientBrush { StartPoint=new Point(.47,0), EndPoint=new Point(.53,1) };
                for(int i=0;i<swatches.Length;i++)
                    gradient.GradientStops.Add(new GradientStop(Tone(swatches[i]), (double)i/(swatches.Length-1)));
                result=gradient;
            }
            result.Freeze();
            return tones[color]=result;
        }
        public static Pen PenFor(string color, double width)
        {
            if (color == null || width<=0) return null;
            // Animation-driven line widths can differ by a tiny floating-point
            // amount every frame. Quantize the cache key so the live pet does
            // not retain an unbounded number of equivalent pens.
            double bucket=Math.Round(width*20)/20;
            string key=color+":"+bucket.ToString("0.00",CultureInfo.InvariantCulture);
            Pen result;
            if(pens.TryGetValue(key,out result)) return result;
            result=new Pen(B(color),bucket){LineJoin=PenLineJoin.Round,StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};
            result.Freeze();
            return pens[key]=result;
        }
        public static Geometry Geo(string path)
        {
            Geometry shape;
            if (shapes.TryGetValue(path,out shape)) return shape;
            shape=Geometry.Parse(path);
            shape.Freeze();
            return shapes[path]=shape;
        }
        public static void P(DrawingContext dc, string path, string color, string edge=null, double w=1.6)
        { dc.DrawGeometry(B(color),PenFor(edge,w),Geo(path)); }
        public static void E(DrawingContext dc,double x,double y,double rx,double ry,string color,string edge=null,double w=1.6)
        { dc.DrawEllipse(B(color),PenFor(edge,w),new Point(x,y),rx,ry); }
        public static DrawingGroup Layer(Action<DrawingContext> paint)
        {
            var layer=new DrawingGroup();
            using(var dc=layer.Open()) paint(dc);
            layer.Freeze();
            return layer;
        }
        public static void At(DrawingContext dc, double x, double y, double angle=0, double sx=1,double sy=1)
        {
            var mat = Matrix.Identity;
            mat.Scale(sx,sy); mat.Rotate(angle); mat.Translate(x,y);
            dc.PushTransform(new MatrixTransform(mat));
        }
        public static void Pivot(DrawingContext dc, double x,double y,double degrees)
        { dc.PushTransform(new RotateTransform(degrees,x,y)); }
        public static void Star(DrawingContext dc,double x,double y,double r,string color,double degrees=0)
        {
            At(dc,x,y,degrees,r,r);
            P(dc,"M0 -1 Q .075 -.155 .71 0 Q .08 .115 0 1 Q -.085 .155 -.71 0 Q -.075 -.14 0 -1 Z",color);
            dc.Pop();
        }
        public static double Clamp(double x, double min=0, double max=1) { return Math.Min(max,Math.Max(min,x)); }
        public static double Smooth(double x)
        {
            x=Clamp(x);
            return x*x*(3-2*x);
        }
        public static double Follow(double current,double target,double rate,double dt)
        {
            return Mix(current,target,1-Math.Exp(-rate*dt));
        }
        public static double Mix(double a,double b,double k) { return a+(b-a)*k; }
    }
}
