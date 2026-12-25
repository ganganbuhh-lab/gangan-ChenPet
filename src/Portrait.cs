using System;
using System.Windows;
using System.Windows.Media;

namespace ChenPet
{
    // A hand-drawn puppet. Face, eyes, fringe and cowlick each have a different pivot.
    internal sealed class Portrait
    {
        const string L=Ink.Line, H="512735";
        public double Joy,Shock,Pout,Wink,Effort,Yawn;
        public double Curious,Peek,Dazed,Flick;
        readonly DrawingGroup back=Ink.Layer(Back), fringe=Ink.Layer(Fringe);
        readonly DrawingGroup iris=Ink.Layer(Iris), blush=Ink.Layer(Blush), reflection=Ink.Layer(SwordReflection);
        readonly DrawingGroup sparkle=Ink.Layer(Sparkle), flush=Ink.Layer(Flush);

        // Keep the eyelid and lip landmarks inside a single pose even if
        // several keys land before the previous expression has relaxed.
        struct Mood
        {
            public readonly double Joy,Shock,Pout,Wink,Effort,Yawn,Curious,Peek,Dazed;
            public Mood(Portrait p,double amount)
            {
                Joy=Ink.Clamp(p.Joy); Shock=Ink.Clamp(p.Shock); Pout=Ink.Clamp(p.Pout);
                Wink=Ink.Clamp(p.Wink); Effort=Ink.Clamp(p.Effort); Yawn=Ink.Clamp(p.Yawn);
                Curious=Ink.Clamp(p.Curious); Peek=Ink.Clamp(p.Peek); Dazed=Ink.Clamp(p.Dazed);
                amount/=Math.Max(1,Joy+Shock+Pout+Wink+Effort+Yawn+Curious+Peek+Dazed);
                Curious*=amount; Peek*=amount; Dazed*=amount;
                Joy*=amount; Shock*=amount; Pout*=amount;
                Wink*=amount; Effort*=amount; Yawn*=amount;
            }
        }
        static void Back(DrawingContext d)
        {
            Ink.P(d, "M86 118 Q120 38 198 47 Q294 55 293 141 Q292 182 310 201 L295 194 Q300 219 274 234 L277 215 Q270 231 246 238 L251 221 Q227 246 214 241 L143 239 Q117 231 107 214 L109 232 Q81 220 82 194 L70 208 Q79 186 75 163 Z", "965462/713B49/4A2A3A",L,3.7);
            Ink.P(d,"M97 177 Q83 166 80 182 Q78 202 107 207 L272 204 C294 202 300 168 280 174 L268 179 L238 107 L134 103 Z","FFCEBC/FFB2A9",L,3.2);
            Ink.P(d,"M88 183 Q92 180 101 193 M284 182 Q278 181 273 189",null,"A04D52",2.1);
            Ink.P(d,"M98 151 C95 181 96 204 120 221 C133 231 168 243 186 243 C209 242 241 231 253 220 C271 207 274 187 271 155 L262 111 L222 84 L124 98 Z","FFC5B2/FFF2E5/FFF3E8/FFE8DC",L,3.3);
            Ink.P(d,"M99 158 L110 184 L116 162 L139 147 L132 158 L161 143 L155 156 L185 139 L179 166 L174 174 Q211 164 237 133 L246 152 L260 158 L258 179 L273 161 L266 106 L131 95 Z", "F6B9A9");
            Ink.P(d,"M108 203 Q119 231 186 240 Q234 235 251 219 Q229 239 186 241 Q126 231 108 203","FDBFA8");
            Ink.P(d,"M82 177 Q83 206 98 219 L91 204 L98 210 L88 179 M291 184 Q292 212 279 221 L283 210 L276 216 L285 176","A3585D");
            Ink.P(d,"M90 193 Q92 205 94 202 M289 191 L285 200",null,"D88378",1.1);
        }
        static void Blush(DrawingContext d)
        {
            var tint=new RadialGradientBrush(Color.FromArgb(220,254,143,139),Color.FromArgb(0,251,132,135));
            tint.Freeze();
            for(int i=0;i<2;i++)
            {
                Ink.At(d,i==0?129:241,201,i==0?6:-6);
                d.DrawEllipse(tint,null,new Point(),23,10.5);
                Ink.P(d,"M-7 2 L-4 -1.8 M-1 2 L2 -2 M5 2 L7 -1",null,"DF7C82",1.3);
                Ink.E(d,9,1.6,2,.95,"FFF6DF");
                d.Pop();
            }
        }
        static void Iris(DrawingContext d)
        {
            Ink.E(d,0,0,15.8,18.2,"20162B/442139/88394C/DF695A","351B30",1.85);
            Ink.P(d,"M-13 2 Q-1 16 13 1 Q12 15 0 17 Q-11 16 -13 2","CB4B5C/FFB47D");
            Ink.P(d,"M-13 4 L-11 10 L-10 8 L-8 13 L-6 10 L-9 6 L-9 9 Z M12 5 L10 11 L8 10 L7 14 L6 10Z","FFB474");
            Ink.E(d,0,-2.1,6.6,11.6,"211A2E/4F203B");
            Ink.P(d,"M-4 5 Q0 10 4 5 Q1 10 0 10 Q-3 9 -4 5","812E49");
            Ink.P(d,"M-6 13 Q0 10 6 13 L2 14 L0 16 L-2 14Z","FFF0A8");
            Ink.E(d,-6.3,-5.7,4.4,3.8,"FFFDF4");
            Ink.E(d,-10.4,-.8,1.6,1.35,"FFF4E5");
            Ink.Star(d,8.4,5.3,4.2,"FFF6CE");
            Ink.E(d,9,-6.6,2.9,1.5,"A4677D");
            Ink.E(d,4,1.9,.85,.8,"EAA3A1");
        }

        static void Flush(DrawingContext d)
        {
            var sunset=new RadialGradientBrush(Color.FromArgb(215,255,120,123),Color.FromArgb(0,255,144,124));
            sunset.Freeze();
            for(int side=-1;side<=1;side+=2)
            {
                Ink.At(d,185+side*53,203,-side*6);
                d.DrawEllipse(sunset,null,new Point(),27,13);
                Ink.E(d,0,0,17,6,"58FF8185");
                Ink.P(d,"M-9 2 L-6 -2 M-3 2.5 L0 -2.5 M3 2 L6 -2",null,"DC6378",1.7);
                Ink.E(d,10,-1,2.8,1.6,"FFF8E0");
                d.Pop();
            }
        }

        static void Sparkle(DrawingContext d)
        {
            Ink.E(d,0,2,14,15,"832543/B7454A/FBAC4C");
            Ink.P(d,"M-12 2 Q-4 1 -2 -3 L0 -11 L3 -4 Q4 0 12 1 L5 5 L1 13 L-3 6 Z","FFFADD/FDE362/FF973A","F0873A",1.2);
            Ink.Star(d,0,1,9.4,"FFFCE8");
            Ink.E(d,-8.6,-6.5,3.5,3,"FFFFFF");
            Ink.E(d,9.4,7.5,1.8,1.7,"FFF6C8");
            Ink.Star(d,8,-4.5,4.7,"FFF9CF");
        }

        static void SwordReflection(DrawingContext d)
        {
            // The warm reflection follows the iris and is clipped by both lids.
            var halo=new RadialGradientBrush(Color.FromArgb(188,255,192,83),Color.FromArgb(0,255,113,54));
            halo.Freeze();
            d.DrawEllipse(halo,null,new Point(0,9),14,10);
            Ink.P(d,"M-13 4 Q-3 16 12 6 Q2 19 -10 11 Z","F59A50/FFEBA5");
            Ink.P(d,"M-10 -2 L-7 -3 L-1 -3 L-5 -1 L-13 0Z","FFF1C9");
            Ink.Star(d,0,7,5.5,"FFF9B0");
            Ink.E(d,9.6,3.8,1.85,1.45,"FFEFBA");
        }

        // Both eyelids meet along a shared arc. Most of the motion comes from
        // the upper lid. The iris remains round and moves behind the aperture.
        void Eye(DrawingContext d,int side,double x,double y,double close,double happy,double fierce,double sleep,Mood m)
        {
            double wink=side>0?m.Wink:0;
            // The searching eye stays half-open, the other at rest.
            double puzzled=m.Dazed*(1-Ink.Clamp(close));
            double round=m.Shock+.81*puzzled+.21*m.Curious;
            double wide=m.Joy+.62*(m.Wink-wink);
            double grin=happy+wink;
            double a=Ink.Clamp(close)*(1-m.Shock-m.Wink-m.Joy-.55*m.Pout-m.Peek);
            a=Ink.Clamp(a+m.Peek*(side>0?.32:1));
            a=Math.Max(a,Math.Max(wink,.79*m.Yawn));
            double lockOn=fierce*(1-a);
            double focus=lockOn+m.Effort;
            double roll=side*(7-6.7*focus+1.7*grin+7*m.Pout-7*round);
            Ink.At(d,185+side*(41-3*round),177+2*round,roll,-side*1.055,1.12);
            double rise=1.5*sleep-2*happy+1.8*fierce+1.2*lockOn-2*wide+8*m.Pout+4*m.Effort+3*wink+5*m.Yawn;
            rise+=3.5*m.Curious+(3+side*8)*m.Dazed+(side>0?3:-1)*m.Peek;
            Ink.At(d,0,rise,(side>0?9:-12)*m.Dazed+6*m.Curious-7*m.Peek+7*m.Effort+3.4*lockOn-13*grin-6*sleep-19*m.Pout-12*m.Yawn-10*wide);
            Ink.P(d,"M-22 -32 Q-12 -36 16 -26 Q20 -24 21 -27 Q20 -22 16 -22 Q-17 -30 -22 -32","68333C",H,.75);
            d.Pop();

            double smile=grin*a;
            double outer=Ink.Mix(-9,1,a)+smile*7-1.8*focus+6*m.Pout+4*wide+9*round+6*m.Curious*(1-a);
            double inner=Ink.Mix(-5,2,a)+smile*3+2.2*focus+2*wide+5*round+2*m.Curious*(1-a);
            double meet=8.5-grin*19+sleep*1.6-1.8*fierce;
            double gaze=1.6*y*(1-a)*(1-round);
            var start=new Point(-22+3*round,outer);
            var end=new Point(19,inner);
            var topL=new Point(-14-5*round,Ink.Mix(-13.5-8*wide-11*round-5*m.Curious+5*m.Pout+5*m.Effort,meet,a)+gaze+1.6*lockOn);
            var topR=new Point(7+12*round,Ink.Mix(-13-9*wide-11.5*round-4*m.Curious+13*m.Effort,meet,a)+gaze+5.4*lockOn);
            var lowL=new Point(-14-5*round,Ink.Mix(24-10*m.Effort-4*m.Pout,meet,a)-3.3*lockOn);
            var lowR=new Point(7+12*round,Ink.Mix(27-11*m.Effort-4*m.Pout-3*round,meet,a)-2.6*lockOn);

            if(a<.998)
            {
                var opening=new StreamGeometry();
                using(var g=opening.Open())
                {
                    g.BeginFigure(start,true,true);
                    g.BezierTo(topL,topR,end,true,false);
                    g.BezierTo(lowR,lowL,start,true,false);
                }
                opening.Freeze();
                d.DrawGeometry(Ink.B("DDAAAC/FFFDF8/FFF9EE"),null,opening);
                if(round>.001)
                {
                    d.PushOpacity(round);
                    d.DrawGeometry(Ink.B("FFF5EB/FFFFFF/FFF8E9"),Ink.PenFor("402134",3.5),opening);
                    d.Pop();
                }
                d.PushClip(opening);
                // The iris contracts to a dot before disappearing in surprise.
                double irisScale=(1+.12*wide-.25*m.Effort)*(1-.93*m.Shock-.62*puzzled-.08*m.Curious);
                double irisY=Ink.Mix(y*3-1.5,-1,wide)+2*m.Pout+3*m.Yawn;
                Ink.At(d,1-side*x*4.85*(1-wide*.75),irisY,0,-side*1.055*irisScale,1.13*irisScale);
                if(round>.8)d.PushOpacity(5*(1-round));
                d.DrawDrawing(iris);
                if(round>.8)d.Pop();
                if(lockOn>.001)
                {
                    d.PushOpacity(lockOn);
                    d.DrawDrawing(reflection);
                    d.Pop();
                }
                if(wide>.001)
                {
                    d.PushOpacity(wide);
                    d.DrawDrawing(sparkle);
                    d.Pop();
                }
                d.Pop();
                d.Pop();
                var lower=new StreamGeometry();
                using(var g=lower.Open())
                {
                    g.BeginFigure(start,false,false);
                    g.BezierTo(lowL,lowR,end,true,false);
                }
                lower.Freeze();
                d.DrawGeometry(null,Ink.PenFor("887B3947",1.2),lower);
            }
            // The lashes follow the rim even mid-blink and taper at the nose.
            var lash=new StreamGeometry();
            using(var g=lash.Open())
            {
                g.BeginFigure(start,true,true);
                g.BezierTo(topL,topR,end,true,false);
                g.BezierTo(new Point(10,topR.Y-4),new Point(-13,topL.Y-6),new Point(-24,outer-6),true,false);
                g.LineTo(new Point(-26,outer-9),true,false);
                g.LineTo(new Point(-25,outer-4),true,false);
                g.LineTo(new Point(-30,outer-6),true,false);
                g.LineTo(new Point(-22,outer+2),true,false);
                g.LineTo(new Point(-19,outer+(1-a)*9+2),true,false);
            }
            lash.Freeze();
            if(round>0)d.PushOpacity(1-round);
            d.DrawGeometry(Ink.B("4C2133/30172A"),Ink.PenFor("301B2C",1.1),lash);
            d.PushOpacity((1-a)*(1-wide));
            Ink.P(d,"M-20 -20 Q-7 -24 6 -18",null,"A1545A",1.15);
            Ink.P(d,"M-16 -14 Q-11 -16 -7 -15",null,"945366",1.05);
            d.Pop();
            if(round>0)d.Pop();
            double mist=Ink.Clamp(m.Pout+(side<0?m.Yawn:0));
            if(mist>.001)
            {
                d.PushOpacity(mist);
                Ink.At(d,-14,10+3*m.Pout,-17,mist,mist);
                Ink.P(d,"M-6 -2 Q-4 -5 2 -4 Q7 -3 6 0 Q5 4 2 4 Q-1 4 -2 1 Q-6 3 -6 -2Z","FCFFFF/99DCE6","7E6580",1.05);
                Ink.E(d,2,-1,2,1.5,"FFFFFF");
                d.Pop();d.Pop();
            }
            d.Pop();
        }

        static void Lips(DrawingContext d,double t,double happy,double fierce,double sleep,Mood m)
        {
            // Shape the upper lip first, then drop the jaw around the corners.
            double laugh=happy+m.Joy+m.Wink;
            double round=m.Shock+m.Yawn+.6*m.Peek+.57*m.Curious+.32*m.Dazed;
            double opening=laugh+round+sleep;
            double w=5+8*happy+2*fierce+10*m.Joy+3*m.Shock+3*m.Yawn+5*m.Wink+5*m.Effort+3*m.Pout-sleep*1.6+.8*m.Curious+1.6*m.Dazed;
            double mid=185+2*m.Wink+1.4*m.Peek;
            double corners=215-7*laugh+.65*fierce-3*round+2*m.Pout;
            double arc=1.8-2.1*fierce-laugh-5*m.Pout-4*m.Effort-13*round-sleep*4.5+1.2*m.Dazed;
            double drop=19*happy+23*m.Joy+15*m.Wink+12*m.Shock+16*m.Yawn+7*m.Peek+6*m.Curious+3*m.Dazed+sleep*(3+.6*Math.Sin(t*1.5));
            double handle=w*(.5+.52*round+.52*sleep);
            var start=new Point(mid-w,corners+1.6*m.Wink);
            var end=new Point(mid+w,corners-1.6*m.Wink);
            var line=new StreamGeometry();
            using(var g=line.Open())
            {
                g.BeginFigure(start,true,true);
                g.BezierTo(new Point(mid-handle,corners+arc),new Point(mid+handle,corners+arc),end,true,true);
                g.BezierTo(new Point(mid+handle,corners+drop+(1-opening)*arc),
                           new Point(mid-handle,corners+drop+(1-opening)*arc),start,true,true);
            }
            line.Freeze();
            d.DrawGeometry(Ink.B("62273B/9A374B/E5676D"),Ink.PenFor("63283A",2.6),line);
            if(opening>.08)
            {
                d.PushClip(line);
                Ink.E(d,mid,corners+drop*.72,w*.87,drop*.38,"FFAAA1/FC697D","DC5D73",.9);
                if(laugh>.02)
                {
                    d.PushOpacity(laugh);
                    Ink.At(d,mid,corners,0,w/13,laugh);
                    Ink.P(d,"M-12 -2 L12 -2 L8 2 Q-2 5 -8 3 Z","FFFDEE");
                    Ink.P(d,"M-7 9 Q-4 7 0 8",null,"FFDDC2",1.4);
                    d.Pop();d.Pop();
                }
                d.Pop();
            }
        }
        // Cross sections of the strand share the same root, bent tip and fork.
        // Only the free end flexes when clicked. The crown stays planted.
        static readonly double[] tuftRelaxed={
            215,66, 229,49, 226,29, 211,23, 206,21, 199,21, 192,22, 197,26,
            174,24, 190,10, 213,15, 242,20, 255,47, 228,67 };
        static readonly double[] tuftUpright={
            215,66, 226,45, 209,46, 210,26, 210,18, 211,14, 213,10, 218,17,
            220,21, 226,20, 229,25, 240,39, 235,58, 228,67 };
        static readonly double[] tuftDrowsy={
            215,66, 198,45, 178,39, 158,49, 151,52, 145,58, 144,63, 141,58,
            138,43, 156,30, 181,33, 202,35, 227,45, 228,67 };
        static readonly double[] tuftQuestion={
            215,66, 202,39, 241,40, 232,26, 228,19, 217,20, 213,24, 220,30,
            189,34, 207,6, 234,13, 275,33, 223,44, 228,67 };
        readonly Point[] tuft=new Point[14];
        public Point TuftCenter {get;private set;}
        public Portrait(){PoseTuft(0,0,0,0,0,0,0);}
        public void PoseTuft(double t,double x,double y,double happy,double fierce,double sleep,double bounce)
        {
            var m=new Mood(this,(1-fierce)*(1-happy)*(1-sleep));
            double upright=m.Shock+.65*m.Curious+.24*m.Joy;
            double low=sleep+.8*m.Pout+.55*m.Yawn;
            double hook=m.Dazed+.3*m.Peek;
            double play=happy*Math.Sin(t*6.8)+m.Joy*Math.Sin(t*11);
            double flick=Ink.Clamp(Flick,-1,1);
            double sway=(1-.85*sleep)*(2.3*Math.Sin(t*2.9)+12*play+9*bounce+4*m.Wink)+34*flick;
            // The local picking ellipse follows the very same control points.
            for(int i=0;i<tuft.Length;++i)
            {
                int j=i*2;
                double rest=1-upright-low-hook;
                double px=tuftRelaxed[j]*rest+tuftUpright[j]*upright+tuftDrowsy[j]*low+tuftQuestion[j]*hook;
                ++j;
                double py=tuftRelaxed[j]*rest+tuftUpright[j]*upright+tuftDrowsy[j]*low+tuftQuestion[j]*hook;
                double flex=Ink.Clamp((65-py)/50);
                tuft[i]=new Point(px+flex*flex*sway,py+flex*(9*flick*flick-2*play*play));
            }
            TuftCenter=TuftPoint(.1)+new Vector(x*1.6+.8*bounce,.65*Math.Sin(t*2.8)*(1-.85*sleep)+y*1.7);
        }
        // The centre of the tuft is between its inner and outer cubic contours.
        Point TuftPoint(double u)
        {
            double k=1-u;
            var a=tuft[3]+(tuft[10]-tuft[3])*.5;
            var b=tuft[2]+(tuft[11]-tuft[2])*.5;
            var c=tuft[1]+(tuft[12]-tuft[1])*.5;
            var e=tuft[0]+(tuft[13]-tuft[0])*.5;
            return a+(b-a)*(3*k*k*u)+(c-a)*(3*k*u*u)+(e-a)*(u*u*u);
        }
        void DrawTuft(DrawingContext d)
        {
            var form=new StreamGeometry();
            using(var g=form.Open())
            {
                g.BeginFigure(tuft[0],true,true);
                g.BezierTo(tuft[1],tuft[2],tuft[3],true,true);
                g.BezierTo(tuft[4],tuft[5],tuft[6],true,true);
                g.LineTo(tuft[7],true,false);
                g.BezierTo(tuft[8],tuft[9],tuft[10],true,true);
                g.BezierTo(tuft[11],tuft[12],tuft[13],true,true);
            }
            form.Freeze();
            d.DrawGeometry(Ink.B("CC8A78/A6595C/743441/66313A"),Ink.PenFor(L,3.5),form);
            var glint=new StreamGeometry();
            using(var g=glint.Open())
            {
                g.BeginFigure(TuftPoint(.02),false,false);
                g.QuadraticBezierTo(TuftPoint(.15),TuftPoint(.31),true,false);
            }
            glint.Freeze();
            d.PushClip(form);
            d.DrawGeometry(null,Ink.PenFor("FEBC95",2.8),glint);
            Point p=TuftPoint(.42);
            Ink.E(d,p.X,p.Y,1.3,1.2,"FFE0BC");
            d.Pop();
        }
        static void Fringe(DrawingContext d)
        {
            // Warm auburn crown, layered asymmetrical locks and long sideburns.
            Ink.P(d,"M222 55 C190 37 138 44 111 76 Q96 90 76 91 L90 95 Q78 108 76 126 Q72 142 57 145 Q61 152 79 151 L67 164 Q77 164 91 158 Q85 175 99 190 L101 177 Q106 200 123 207 Q113 185 119 156 L148 130 L140 150 L165 138 L158 149 L198 128 Q196 144 175 164 Q210 158 241 123 L250 145 L254 138 Q267 159 252 186 Q267 182 273 170 Q282 179 275 199 Q295 184 291 156 L305 170 L294 127 Q290 76 243 58 Q231 53 222 55 Z","BC8280/A4636A/874654/583046",L,3.8);
            Ink.P(d,"M86 131 Q103 78 164 58 Q142 69 130 84 Q156 68 195 72 L165 84 L183 83 Q155 88 123 115 L133 96Z","BC7A7B");
            Ink.P(d,"M97 91 Q147 36 211 54 L183 54 L192 58 Q147 54 97 91","E6AB94");
            Ink.P(d,"M96 105 Q84 143 65 146 Q87 155 114 128 L94 154 L104 148 Q94 158 98 174 Q108 150 133 133 L121 153 L151 126 L159 107 L118 120 Z","733641");
            Ink.P(d,"M72 159 Q94 149 115 118 M102 164 Q106 143 135 111 M84 119 Q99 93 122 88 M92 93 Q117 87 139 72",null,"65313C",1.55);
            Ink.P(d,"M108 171 Q109 145 149 114 L138 135 L160 124 L122 154 L119 156 Q109 184 119 201 Q105 184 108 171 Z","A36060/693342",H,1.65);
            Ink.P(d,"M111 177 Q109 161 130 141 Q118 160 111 177Z","DA8B77");
            Ink.P(d,"M225 65 Q213 91 149 99 Q140 106 135 121 L151 116 Q149 130 142 146 Q175 119 198 115 L198 127 L233 111 L245 82Z","AA6566/87454B",H,1.5);
            Ink.P(d,"M177 162 Q206 123 196 105 L232 71 Q245 72 256 85 Q240 132 177 162","B9736B/8A464D/703743",H,2.1);
            Ink.P(d,"M193 151 Q214 131 223 105 L238 98 Q222 132 193 151","B56A62");
            Ink.P(d,"M231 73 C219 105 163 125 131 111 Q149 126 184 118 L172 125 Q229 119 249 78", "6D3440");
            Ink.P(d,"M222 60 Q218 77 186 83 L199 84 Q166 103 129 107 Q149 119 178 111 L164 119 C197 116 236 100 247 77", "B6726D/A86563/955156",H,1.8);
            Ink.P(d,"M230 62 Q244 53 262 80 L254 78 Q268 93 264 114 Q273 101 269 88 Q287 103 284 139 L292 132 L299 158 L286 145 Q294 177 281 189 Q286 161 275 154 L272 169 Q267 176 257 182 C276 134 246 137 251 99 L236 125 Q250 98 248 81 L227 77Z","9E585B/8D494F/69323D");
            Ink.P(d,"M235 69 Q268 77 251 127 L246 109 M267 92 Q270 110 259 131 M277 112 Q285 136 275 165 M287 131 L291 153",null,"63303A",1.9);
            Ink.P(d,"M241 66 Q264 72 276 98 Q259 81 248 79 L255 77Z","DE9481");
            Ink.P(d,"M90 116 L112 98 L106 108 L115 106 L105 115 L106 111Z M118 97 L130 91 L125 97 L113 101Z M149 85 L166 78 L154 86 L155 83Z M163 99 L179 92 L174 96 L192 90 L175 101 L176 97 L158 105Z M201 83 L209 79 L202 87 L197 87 Z M227 113 L242 98 L238 107 L234 107 L226 121Z M268 118 L273 108 L274 122 L271 118 L266 126Z","DB9587");
            Ink.P(d,"M101 111 L111 101 M172 98 L181 94 M235 107 L239 102 M271 116 L273 113",null,"FFD3A6",1.5);
            Ink.P(d,"M152 68 Q179 54 206 62 M121 79 Q157 53 190 57 M235 85 Q224 101 194 108 M216 58 Q229 58 234 63",null,"81404B",1.3);
            Ink.P(d,"M65 139 Q78 133 83 105 M84 175 Q72 181 68 185 M275 88 Q295 101 299 126",null,L,1.65);
        }
        public void Draw(DrawingContext d, double t, double x, double y, double close, double happy,
                         double fierce, double sleep, double bounce, double tilt, double ox, double oy)
        {
            fierce=Ink.Clamp(fierce);
            happy*=1-fierce;
            var m=new Mood(this,(1-fierce)*(1-happy)*(1-sleep));
            Ink.At(d,ox+185,oy+190,tilt);
            Ink.At(d,-185,-190);
            d.DrawDrawing(back);
            Ink.At(d,x*3,y*1.6);
            d.PushOpacity((.66+.34*happy)*(1-.53*fierce));
            d.DrawDrawing(blush); d.Pop();
            double warmth=happy+.85*m.Joy+.51*m.Shock+.82*m.Wink+m.Pout+.4*m.Effort+.42*m.Yawn+.28*m.Curious+.7*m.Peek;
            if(warmth>.01)
            {
                d.PushOpacity(Ink.Clamp(warmth)); d.DrawDrawing(flush); d.Pop();
            }
            Eye(d,-1,x,y,close,happy,fierce,sleep,m);
            Eye(d,1,x,y,close,happy,fierce,sleep,m);
            Lips(d,t,happy,fierce,sleep,m);
            d.Pop();
            double rest=1-.85*sleep;
            double drift=Ink.Clamp(bounce,-1,1);
            Ink.At(d,x*1.6+.8*drift,.65*Math.Sin(t*2.8)*rest+y*1.7);
            DrawTuft(d);
            d.DrawDrawing(fringe);
            // Strands swing a little further than the crown when the head turns.
            Ink.Pivot(d,177,131,-1.35*drift+.44*rest*Math.Sin(t*2.8-.5));
            Ink.P(d,"M87 132 Q74 190 112 215 L106 201 L122 212 C104 182 114 165 116 147 L101 163 L100 149 L94 156","894655/6F3948/633442");
            Ink.P(d,"M87 132 Q74 190 112 215 L106 201 L122 212 C104 182 114 165 116 147",null,L,2.4);
            Ink.P(d,"M86 156 Q87 190 102 199 L95 177 L99 181 L97 167 L89 177Z","AE636A");
            Ink.P(d,"M267 135 Q276 178 252 203 L269 192 L266 206 Q288 190 282 149","804655/633344",L,2.3);
            Ink.P(d,"M275 173 L281 160 Q279 184 265 193 L273 179 L268 180Z","B06B71");
            Ink.P(d,"M77 149 Q67 164 74 183 M289 156 Q303 176 294 197 M83 186 Q74 212 100 223 M282 207 Q270 225 260 227",null,"512B3D",1.6);
            Ink.P(d,"M97 138 Q87 167 102 193 M109 161 Q100 185 126 210 M284 153 Q281 193 264 200",null,"D5867F",1.05);
            Ink.P(d,"M89 167 L92 156 L94 167 L96 164 L96 169 L93 173 L93 169Z M277 167 L278 158 L279 163 L278 168Z","EAAC95");
            d.Pop();
            Ink.P(d,"M97 95 Q129 56 182 60 L169 64 L176 65 L153 69 L159 64 L123 81 L132 71 Z","62FFBE9D");
            Ink.P(d,"M124 89 L155 74 L141 85 L141 82 L119 94 Z M190 63 Q211 59 219 71 L205 65 L208 69Z","75FECCB2");
            Ink.P(d,"M81 127 L80 134 L86 129 L90 118Z M113 105 L117 100 L117 105 L113 109 Z M159 89 L162 85 L163 88 Z M251 98 L255 87 L256 95Z M267 105 L269 99 L270 103Z","E5AC99");
            Ink.P(d,"M84 131 L87 126 M128 93 L134 90 M165 99 L169 97 M252 93 L253 89",null,"FFF1D4",1.25);
            Ink.P(d,"M80 120 Q85 99 116 95 Q98 102 80 120 M137 82 Q162 59 195 67 Q163 66 137 82 M138 107 Q161 108 194 92 Q163 109 138 107 M188 154 Q219 132 229 111 Q217 139 188 154","91F2A990");
            Ink.P(d,"M69 146 Q96 141 110 115 M143 126 Q155 129 181 120 M265 90 Q282 113 278 134 M269 122 L267 133",null,"823C2035",1.15);
            Ink.P(d,"M89 117 L98 109 L96 113 L99 112 L90 119Z M147 101 L157 95 L154 99 L158 98 L148 103Z M218 129 L224 122 L223 126 L219 130Z M268 100 L274 110 L270 108Z","FCC1A3");
            Ink.Pivot(d,182,77,-2.2*drift+.65*rest*Math.Sin(t*2.8-.8));
            Ink.P(d,"M99 96 C90 119 69 151 47 141 Q66 142 76 132 M94 103 Q71 114 66 129 M267 87 Q295 113 304 148 M177 53 C153 38 129 57 121 65",null,"66313D",1.4);
            Ink.P(d,"M198 126 C208 138 189 164 165 169 Q192 160 198 126","84434A");
            Ink.P(d,"M195 145 Q186 166 163 169",null,H,1.1);
            d.Pop(); d.Pop();
            d.Pop();d.Pop();
        }
    }
}
