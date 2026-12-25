using System;
using System.Windows;
using System.Windows.Media;

namespace ChenPet
{
    // The same sampled pose drives the artwork, picking, ribbon, and pupils.
    internal sealed class SwordMotion
    {
        public const double Duration=3.12;
        public Matrix Pose=Matrix.Identity;
        public Matrix PreviousPose=Matrix.Identity;
        public bool Behind;
        public bool FirstBattle;
        public double Sense, Protect;
        public double Gesture, Resolve, Shut, Extend, Gather, Orbit, Ward, Summon, Pursuit;
        public double Angle, GripX, GripY, EyeX, EyeY, TipGlow, Thread, Trail, Tassel;
        public Point Guard { get {return Pose.Transform(new Point());} }
        public Point Wisp {get;private set;}
        double roam, bow, curl, shift, typing, breath, pitch;
        double lastSense, ping=-10, swing, swingSpeed;
        static readonly Point Knot = new Point(19.5,2.5);
        static double Phase(double t,double begin,double end) {return Ink.Smooth((t-begin)/(end-begin));}
        static double Hold(double t,double a,double b,double c,double d)
        { return Phase(t,a,b)*(1-Phase(t,c,d)); }

        public void Step(double t,double dt,double spell,double ward,double seal,double idle,double lastKey,
                         double row,double side,double gazeX,double gazeY,double sleep,double meditate,
                         double smile,double wheel,double pulse,Reactions reaction)
        {
            // Fingertips lead the release. Do not blink during the cut.
            Summon=Hold(spell,0,.65,2.54,Duration);
            Ward=Hold(ward,0,.33,1.06,1.62);
            Gesture=Math.Max(Hold(spell,.04,.49,2.54,3.08),Hold(seal,0,.36,1.08,1.57));
            Shut=Math.Max(Hold(spell,.17,.43,.72,.87),Hold(seal,.12,.3,.38,.53));
            Resolve=Math.Max(Hold(spell,.12,.63,2.27,3.02),.8*Hold(seal,.08,.47,.95,1.55));
            Gather=Hold(spell,0,.54,.88,1.25);
            Extend=Hold(spell,1.22,1.84,2.05,2.54);
            Orbit=Phase(spell,.98,2.26);
            double wind=Hold(spell,.78,1.19,1.29,1.74);
            double settle=Hold(spell,2.09,2.38,2.56,3);
            double release=Hold(spell,1.42,1.84,1.91,2.20);
            double face=Hold(spell,.73,.96,2.4,2.83);
            TipGlow=Math.Max(Hold(spell,.28,.78,2.14,2.73),Hold(seal,.15,.45,.89,1.31));
            Thread=Math.Max(Hold(spell,.44,.74,.96,1.15),Hold(seal,.31,.51,.81,1.23));
            Trail=Hold(spell,.97,1.32,1.95,2.23);
            bool puzzled=FirstBattle && spell>=0 && spell<Duration;
            if(puzzled)
            {
                // He knows the opening stance but stops before the first cut.
                // Leave the wrist and the blade suspended through the two blinks.
                Orbit=Extend=release=Trail=0;
                wind=Hold(spell,.78,.91,2.32,2.78)*.24;
                settle=Hold(spell,1.32,1.66,2.35,2.94)*.54;
                Resolve*=1-Phase(spell,.78,.95);
                Gesture*=1-Phase(spell,2.35,2.95);
                TipGlow*=1-Phase(spell,1.1,1.96);
                Thread*=1-Phase(spell,.85,1.05);
                Summon*=1-.52*Phase(spell,1.28,2.32);
            }
            // The free hand sits under the casting wrist until the release.
            GripX=207-17*wind+85*Extend+14*settle+24*(1-Summon);
            GripY=254-13*wind-22*Extend-7*release+3*settle;
            Angle=177-23*wind+64*Extend+9*release-9*settle+17*(1-Summon);

            // A short inspection flight, from one shoulder to the other. Fade
            // smoothly back over the crown if the user interrupts it.
            double quest=Hold(idle,7.3,8.5,13.2,14.75);
            double want=Hold(idle,8.36,10.14,11.61,13.48);
            if(dt==0 && t==0)roam=0;
            roam+=Ink.Clamp(want-roam,-dt*1.42,dt*1.42);
            Pursuit=Ink.Follow(Pursuit,quest,7,dt);
            double sweepAngle=roam*Math.PI;
            double r=Phase(spell,.95,2.18)*Math.PI*2;
            double glintTime=t*3.8;
            Wisp=new Point(196+145*Math.Cos(sweepAngle+.25*Math.Sin(glintTime)),
                           120-85*Math.Sin(sweepAngle)+19*Math.Sin(glintTime));
            EyeX=Ink.Mix((Wisp.X-196)/146,Math.Cos(r),face);
            EyeY=Ink.Mix((Wisp.Y-170)/105,-Math.Sin(r)*.78,face);
            if(puzzled)
            {
                EyeX=face*(.86-.79*Hold(spell,1.24,1.48,1.98,2.21));
                EyeY=face*(-.43+.68*Hold(spell,1.28,1.56,1.94,2.14));
            }

            // The blade dips towards the playing hand and the pommel bows to a pat.
            double beat=Hold(lastKey,0,.079,.1,.31);
            shift=Ink.Follow(shift,side,12,dt);
            typing=Ink.Follow(typing,Math.Max(pulse,beat),10,dt);
            pitch=Ink.Follow(pitch,row*typing,11,dt);
            bow=Ink.Follow(bow,smile,9,dt);
            curl=Ink.Follow(curl,wheel,11,dt);
            breath=Math.Sin(t*2.18-.45);
            double nod=bow*(.77+.23*Math.Cos(8*t));
            double a=15+4*breath-9*gazeX+curl*23+typing*(21-14*shift)+9*beat;
            double x=338+3*Math.Sin(t*1.7)+7*gazeX-typing*(20-10*shift);
            double y=166+breath*6+14*gazeY+typing*(27+pitch*9)+beat*8;
            a=Ink.Mix(a,-31,nod);x=Ink.Mix(x,322,nod);y=Ink.Mix(y,126,nod);
            // The resting blade leans against the shoulder, point at the desk.
            a+=19*reaction.Sweep;
            x+=4*reaction.Sweep;
            y+=17*reaction.AimY;
            a=Ink.Mix(a,-12,reaction.Kick);
            y=Ink.Mix(y,117,reaction.Kick);
            x=Ink.Mix(x,345,reaction.Kick);
            double rest=Math.Max(sleep,.68*meditate);
            x=Ink.Mix(x,295,rest);
            y=Ink.Mix(y,171+breath*1.2,rest);
            a=Ink.Mix(a,-23,rest);
            double scale=.83-.11*typing+.04*rest;
            // A touch reaches the steel before he can look over his shoulder.
            if(Sense>.001 && lastSense<=.001)ping=t;
            lastSense=Sense;
            double spring=Hold(t-ping,0,.09,.1,.36)*Ink.Smooth(Sense*6);
            x=Ink.Mix(x,317,Sense)+29*spring;
            y=Ink.Mix(y,162+3*breath,Sense)-26*spring;
            a=Ink.Mix(a,4,Sense)-20*spring;
            // Diagonal barrier below the chin, leaving his eyes unobstructed.
            x=Ink.Mix(x,321,Protect);
            y=Ink.Mix(y,205+2*breath,Protect);
            a=Ink.Mix(a,68+2*breath,Protect);
            scale=Ink.Mix(scale,.88,Protect);
            double flight=Math.Max(Pursuit,Ink.Smooth(roam*4));
            x=Ink.Mix(x,196+144*Math.Cos(sweepAngle),flight);
            y=Ink.Mix(y,149-94*Math.Sin(sweepAngle)+6*breath,flight);
            a=Ink.Mix(a,8-16*roam,flight);
            // An interrupted inspection flight must come back behind his head.
            double arrived=1-Phase(roam,.02,.34);
            double cover=Ink.Clamp(Math.Max(Ward,Summon))*arrived;
            x=Ink.Mix(x,315,cover);
            y=Ink.Mix(y,189-6*breath,cover);
            a=Ink.Mix(a,62,cover);

            // During the wind-up it turns point up, cuts behind the crown and
            // finishes across the foreground before recovering beside his hand.
            double turn=Hold(spell,.27,.93,2.31,2.92)*arrived;
            double arc=Orbit*2*Math.PI;
            if(puzzled)
            {
                turn=Hold(spell,.27,.9,2.35,3.05)*arrived;
                double tip=Hold(spell,1.05,1.36,1.78,2.1);
                double shake=Hold(spell,1.88,2.12,2.29,2.54);
                x=Ink.Mix(x,339-11*tip,turn);
                y=Ink.Mix(y,156+9*tip+12*shake,turn);
                a=Ink.Mix(a,-180-23*tip+12*shake,turn);
            }
            else
            {
                x=Ink.Mix(x,196+141*Math.Cos(arc),turn);
                y=Ink.Mix(y,166-102*Math.Sin(arc),turn);
                a=Ink.Mix(a,-180,turn)-360*Orbit;
            }
            // Turn outward at shoulder level. Keep the hilt clear of his eyes.
            scale=Ink.Mix(scale,.82-.13*Math.Sin(arc),turn);
            double pivot=Math.Sin(Math.PI*turn);
            y+=43*pivot;
            scale-=.165*pivot*pivot;
            Behind=(Orbit>.015 && Orbit<.49) || (roam>.03 && roam<.98);
            // Preserve room for both the hilt and the edge as the sword turns.
            double radians=a*Math.PI/180;
            double sx=-Math.Sin(radians)*scale,sy=Math.Cos(radians)*scale;
            double extent=20*scale;
            x=Ink.Clamp(x,extent+Math.Max(56*sx,-111*sx),400-extent-Math.Max(-56*sx,111*sx));
            x=Ink.Clamp(x,55*scale,400-55*scale);
            y=Ink.Clamp(y,extent+Math.Max(56*sy,-111*sy),400-extent-Math.Max(-56*sy,111*sy));
            var m=Matrix.Identity;
            m.Scale(scale,scale);m.Rotate(a);m.Translate(x,y);
            PreviousPose=Pose;
            Pose=m;
            // The cord is a damped pendulum in world space, driven by air drag
            // at the moving attachment. Cancel the rotation of the weapon itself.
            double dx=(Pose.Transform(Knot)-PreviousPose.Transform(Knot)).X;
            double lateral=Ink.Clamp(dx/Math.Max(.01,dt)/265,-1,1);
            double target=breath*3+curl*5+lateral*31;
            swingSpeed+=((target-swing)*166-15*swingSpeed)*dt;
            swing=Ink.Clamp(swing+swingSpeed*dt,-42,42);
            Tassel=swing-a;
        }

    }
}
