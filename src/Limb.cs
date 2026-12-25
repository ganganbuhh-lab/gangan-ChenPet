using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace ChenPet
{
    // IK in orthographic space. Positive Z points towards the viewer.
    // A pole outside and below the shoulder keeps the elbows out of the ribs.
    internal sealed class Limb
    {
        public const double Upper=54, Lower=51;
        public readonly int Side;
        public Point Shoulder, Elbow, Wrist;
        public double Angle, Plant, Sign, Touch;
        public int Finger;
#if CHEN_TEST
        public double UpperError,LowerError;
        public Point End { get { return Wrist+Pad(Side,Finger,Angle); } }
#endif
        public static readonly Point Brace=new Point(101,254);
        static readonly double[] BaseX={-10.7,-4.3,2.2,8.6,17};
        static readonly double[] Reach={22,25.5,27,26,18.5};
        public Limb(int side) { Side=side; }

        // End is the pad of the contacting finger. The other fingers stay curled.
        public static Vector Pad(int side,int finger,double angle)
        {
            double a=angle*Math.PI/180;
            double x=-side*BaseX[finger],y=Reach[finger]+5;
            return new Vector(x*Math.Cos(a)-y*Math.Sin(a),x*Math.Sin(a)+y*Math.Cos(a));
        }
        static double DepthFor(double length,Vector distance)
        { return Math.Sqrt(Math.Max(0,length*length-distance.LengthSquared)); }

        public void Solve(Point shoulder,Point wrist,double depth,double plant)
        {
            Shoulder=shoulder;
            Plant=plant;
            // At rest, solve the depth of the two segments from the fixed elbow
            // and the palm-on-cheek target. This leaves both bone lengths intact.
            Vector arm=Brace-shoulder;
            double ez=DepthFor(Upper,arm);
            double seatedZ=ez+DepthFor(Lower,wrist-Brace);
            depth=Ink.Mix(depth,seatedZ,plant);
            Vector xy=wrist-shoulder;
            double maxZ=DepthFor(Upper+Lower-.25,xy);
            depth=Math.Min(maxZ,depth);
            var dir=new Vector3D(xy.X,xy.Y,depth);
            double dist=dir.Length;
            if(dist>Upper+Lower-.01) {
                dir*=((Upper+Lower-.01)/dist);
                dist=dir.Length;
            }
            Wrist=shoulder+new Vector(dir.X,dir.Y);
            dir.Normalize();
            double along=(Upper*Upper-Lower*Lower+dist*dist)/(2*dist);
            double radius=Math.Sqrt(Math.Max(0,Upper*Upper-along*along));
            var pole=new Vector3D(Side*.92,.88,-.1);
            Vector3D elbowRest=new Vector3D(arm.X,arm.Y,ez);
            pole=pole*(1-plant)+elbowRest*(plant/35);
            pole-=dir*Vector3D.DotProduct(pole,dir);
            if(pole.LengthSquared < .00001) pole=new Vector3D(Side,0,0);
            pole.Normalize();
            Vector3D joint=dir*along+pole*radius;
            Elbow=shoulder+new Vector(joint.X,joint.Y);
#if CHEN_TEST
            UpperError=Math.Abs(joint.Length-Upper);
            LowerError=Math.Abs((dir*dist-joint).Length-Lower);
#endif
        }
        const string L="30202F";
        static readonly DrawingGroup sleeve=Ink.Layer(Sleeve), bracer=Ink.Layer(Bracer),
            pauldron=Ink.Layer(Pauldron), glove=Ink.Layer(Glove);
        // Filled sleeve is cut on a bias. Its length changes in projection only.
        static void Sleeve(DrawingContext d)
        {
            Ink.P(d,"M-17 0 Q-14 -15 0 -15 Q15 -14 18 -2 Q18 12 22 22 Q25 30 19 36 L21 42 Q17 55 -3 56 Q-20 54 -21 41 L-18 29 L-20 24 Z","B04C4E/98393E/742338/561F31",L,3.3);
            Ink.P(d,"M-15 -2 Q-11 -12 -3 -11 L-7 -4 L6 -6 Q-10 -2 -7 16 L-12 6 L-17 22Z","D0776A");
            Ink.P(d,"M7 0 Q7 17 17 24 L9 22 L16 31 L20 26 L16 17 L17 9Z M-16 18 L-9 26 L7 29 L-11 31 L-17 40 L-16 31 L-19 25 Z","76273A");
            Ink.P(d,"M-14 47 Q-6 35 12 38 L19 35 L16 43 Q4 37 -14 47","C4564F");
            Ink.P(d,"M-16 26 Q-7 32 8 29 M-9 -9 Q3 -16 12 -6",null,"71293B",1.5);
            Ink.P(d,"M-19 36 Q-15 39 -12 37 M6 -9 L10 -6",null,"F19F7B",1.65);
        }
        static void Pauldron(DrawingContext d)
        {
            Ink.P(d,"M9 0 L4 -12 Q-14 -15 -20 -2 L-21 16 L-15 12 L-8 19 L-1 10 L-1 3 Z","FFEABB/B89674/78504E",L,2.2);
            Ink.P(d,"M-18 10 Q-18 -10 -5 -9 L3 -2 Q-11 -2 -10 12 L-14 7Z","61424B",L,1.2);
            Ink.P(d,"M-18 6 Q-16 -4 -9 -5 L-13 -1 L-13 4Z M-8 -11 L1 -8 L4 -3Z","FFF3CE");
            Ink.P(d,"M-9 11 L-4 5 L1 12 L-4 18Z","CE7554/872A44",L,1.6);
            Ink.Star(d,-4,11,3.5,"FFDB89");
        }
        static void Bracer(DrawingContext d)
        {
            Ink.P(d,"M-14 4 L-12 -5 L9 -7 L15 1 L12 32 L10 43 Q0 48 -11 43 L-13 29Z","574452/3A3140/211F2E",L,2.9);
            Ink.P(d,"M-13 6 Q-3 1 13 3 L14 9 L-10 15Z","896251/493642",L,1.5);
            Ink.P(d,"M-10 15 L-3 12 L-7 26 L-4 35 L-10 31Z M3 18 L10 14 L10 28Z","71606B");
            Ink.P(d,"M-10 18 L-6 12 L-3 17 L-7 22 Z M6 9 L10 7 L11 12 L8 14 Z","FEDF99/AD7662",L,1.15);
            Ink.P(d,"M-10 6 L5 4 M-9 30 L-3 27 L8 25",null,"D5A670",1.6);
            Ink.P(d,"M-12 31 L10 27 L13 35 L-11 40Z","4C3C47/322834",L,2.1);
        }
        static void Glove(DrawingContext d)
        {
            Ink.P(d,"M-10 -4 C-12 4 -16 8 -14 16 L-10 20 L-4 17 L2 20 L8 17 L13 17 L12 7 L9 -4 Z","574855/3D3445/292435",L,2.4);
            Ink.P(d,"M-12 5 L-5 11 L-3 17 L-9 14 Z M1 8 L8 4 L10 14 L7 12Z","796676");
            Ink.P(d,"M-13 -5 L12 -5 L11 2 L-12 3Z","9A6959/513842",L,2.1);
            Ink.P(d,"M-10 -4 L-3 -4 M4 -4 L9 -4",null,"F5C77E",1.6);
            Ink.P(d,"M-8 1 L0 -7 L8 1 L0 10Z","FFF0B4/B77F5B",L,2.3);
            Ink.P(d,"M-4 1 L0 -3 L4 1 L0 6 Z","ED8461/89233D","623342",1.25);
            Ink.P(d,"M-1 0 L0 -1",null,"FFF3CA",1.65);
        }

        static double Direction(Vector v)
        { return Math.Atan2(v.Y,v.X)*180/Math.PI-90; }

        public void DrawUpper(DrawingContext d)
        {
            var axis=Elbow-Shoulder;
            Ink.At(d,Shoulder.X,Shoulder.Y,Direction(axis),-Side*.95,(axis.Length+12)/55);
            d.DrawDrawing(sleeve);d.Pop();
            if(Side==-1)
            {
                Ink.At(d,Shoulder.X-10,Shoulder.Y,Direction(axis)*.47,.87,.87);
                d.DrawDrawing(pauldron);d.Pop();
            }
        }
        public void DrawLower(DrawingContext d)
        {
            Vector axis=Wrist-Elbow;
            if(Plant>.01){
                d.PushOpacity(Plant*.65);
                Ink.E(d,Elbow.X,266,18,4,"713C1F26");d.Pop();
            }
            Ink.E(d,Elbow.X,Elbow.Y,14,13,"953743/642637",L,2.5);
            Ink.At(d,Elbow.X,Elbow.Y,Direction(axis),-Side,Math.Max(.28,axis.Length/44));
            d.DrawDrawing(bracer);d.Pop();
            DrawHand(d);
        }

        static readonly DrawingGroup digit=Ink.Layer(delegate(DrawingContext d){
            Ink.P(d,"M-3 -3 Q0 -6 3 -3 L3.45 5 Q3.7 11.5 0 12 Q-4 11 -3.6 6Z","F5BCAB/FFE6CA/FFC4B0",L,1.5);
            Ink.P(d,"M-2 3 L1 2 M-1 8 L1 8",null,"CC827C",.82);
            Ink.P(d,"M-1 5 Q1 3 2 6 L1 7 L-1 7Z","FFF3DD");
        });

        static double Phase(double s,double from,double to)
        {
            double p=Ink.Clamp((s-from)/(to-from));
            return p*p*(3-2*p);
        }
        double HandWidth {get {return -Side*(1-.36*Math.Sin(Math.Max(Plant,Sign)*Math.PI));}}
        double Extension {get {return Phase(Sign,.37,.9);}}
        public Point SignTip
        {
            get
            {
                double a=Angle*Math.PI/180;
                double x=Ink.Mix(6,4.2,Extension)*HandWidth;
                double y=Ink.Mix(26.5,44,Extension);
                return Wrist+new Vector(x*Math.Cos(a)-y*Math.Sin(a),x*Math.Sin(a)+y*Math.Cos(a));
            }
        }

        // The wrist turns the palm forward. The little and ring fingers fold
        // into it, then the thumb settles over them as the other two straighten.
        static readonly DrawingGroup straightPair=Ink.Layer(delegate(DrawingContext d){
            Ink.P(d,"M-4 16 L-4 27 L-3.6 40.5 C-3.4 46.2 3.5 46.6 4.2 41.4 C5.7 45.9 11.8 44.7 12 40.1 L12.8 25 L12 16 Z",
                "E5A08E/FFDCC7/FFEFDC",L,2.2);
            Ink.P(d,"M-3 24 L-2 39 Q-1 43 1.6 43 C-2.7 45.4 -3.1 41 -3 37 Z M4 20 L5.3 39 L6.7 37 L6.5 22Z","EBA99A");
            Ink.P(d,"M4.2 41.4 L4.3 30 L4.1 21",null,"613039",1.65);
            Ink.P(d,"M-1.6 30 L1.5 29.4 M7.1 28.5 L10 29 M-1.1 37.3 L1.6 36.8 M7.2 36.1 L9.7 36.5",null,"CF867A",1.05);
            Ink.P(d,"M10 39 L10.4 33 M1.9 40.3 L2 37.8",null,"FFF9D9",1.3);
            Ink.P(d,"M-4 19 L3.8 18 L4.3 23 L-3.8 24Z M4.2 18 L12 17 L12.8 22 L4.2 23Z",
                "3D2D3F/664556",L,1.5);
            Ink.P(d,"M-2.8 22 L2.5 21 M6 21 L11.1 20",null,"D9A66E",1.2);
        });
        static readonly DrawingGroup foldedPair=Ink.Layer(delegate(DrawingContext d){
            Ink.P(d,"M-13.5 11 Q-19 14 -16 21 Q-15 26 -10 24 L-5 21 L-5 14Z","DF917B/FFE2BE",L,2);
            Ink.P(d,"M-13 21 L-11 19 L-10 15 M-12 23 L-9 21",null,"BD756E",1.05);
            Ink.P(d,"M-9 14 L-10 21 Q-10 29 -4 27 L2 22 L0 13Z","EB9C8A/FFDEBC/FFF1D9",L,1.85);
            Ink.P(d,"M-7 23 L-5 21 L-4 18 M-8 17 L-5 15",null,"B86B63",1.15);
        });
        static readonly DrawingGroup pressingThumb=Ink.Layer(delegate(DrawingContext d){
            Ink.P(d,"M12 7 Q19 11 15 18 L7 23 L-3 23 Q-9 19 -4 16 L2.5 15 L7 11Z",
                "EFA08A/FFEACF/FFCCAE",L,2.2);
            Ink.P(d,"M-3 17 Q-6 19 -2 21 L1 20 L1 17 Z","FFF0D6","B96B61",.82);
            Ink.P(d,"M5 16 Q7 17 6 20 M10 17 L13 14",null,"D7897E",1.03);
            Ink.P(d,"M11 6 L15 9 L8 15 L4 13 L7 9Z","664752/342837",L,1.25);
        });
        void DrawSign(DrawingContext d)
        {
            double extend=Extension, tuck=Phase(Sign,.13,.53);
            Ink.At(d,1.8*(1-extend),17,0,1,Ink.Mix(9.5/27,1,extend));
            Ink.At(d,0,-17);
            d.DrawDrawing(straightPair);
            d.Pop(); d.Pop();
            d.DrawDrawing(glove);
            Ink.P(d,"M-10 6 Q-7 13 -3 14 L7 12 L10 16 L-6 19 L-14 15Z","372433");
            Ink.At(d,0,2*(1-tuck),-7*(1-tuck));
            d.DrawDrawing(foldedPair); d.Pop();
            Ink.Pivot(d,11,9,-56*(1-Phase(Sign,.27,.64)));
            d.DrawDrawing(pressingThumb);d.Pop();
        }
        void DrawHand(DrawingContext d)
        {
            // Hide the back of the hand as it passes edge-on through the turn.
            double lift=Math.Max(Plant,Sign);
            Ink.At(d,Wrist.X,Wrist.Y,Angle,HandWidth,1);
            double palm=Phase(Sign,.17,.40);
            if(palm<1)
            {
                if(palm>0)d.PushOpacity(1-palm);
                DrawRest(d,lift);
                if(palm>0)d.Pop();
            }
            if(palm>0)
            {
                if(palm<1)d.PushOpacity(palm);
                DrawSign(d);
                if(palm<1)d.Pop();
            }
            d.Pop();
        }
        void DrawRest(DrawingContext d,double lift)
        {
            double open=Ink.Clamp((lift-.25)/.75);
            double thumb=Finger==4?Touch:0;
            const double thumbX=7;
            double thumbY=Ink.Mix(10,16.5,thumb);
            d.PushOpacity(1-Plant);
            Ink.At(d,10,7,-Math.Atan2(thumbX,thumbY)*180/Math.PI+open*26,
                .98,Math.Sqrt(thumbX*thumbX+thumbY*thumbY)/12);
            d.DrawDrawing(digit);d.Pop();d.Pop();
            for(int i=0;i<4;++i)
            {
                double press=Finger==i?Touch:0;
                // Bring the other fingertips back when the thumb drops to the space bar.
                double ledge=Reach[i]+press*5-(Reach[i]-19.5)*thumb;
                double extra=(i<2?-6:0)*Phase(Sign,0,.35)+Plant*(i==2?6:i==1?3:0);
                double offset=BaseX[i]+(1-press)*((i-1.5)*1.2);
                Ink.At(d,offset,14+(i==0?-1:0),Plant*11,1,(ledge+extra-(i==0?13:14))/12);
                d.DrawDrawing(digit);d.Pop();
            }
            d.DrawDrawing(glove);
            if(Plant>.01)
            {
                d.PushOpacity(Plant);
                Ink.P(d,"M-7 16 Q-10 23 -16 21 Q-20 17 -13 10 L-9 6Z","FFE2C9/F3B5AB",L,1.7);
                d.Pop();
            }
        }
    }
}
