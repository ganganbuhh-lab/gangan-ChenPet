using System;
using System.Windows;
using System.Windows.Media;

namespace ChenPet
{
    // One gesture in the foreground at a time. Accents are timed from contact
    // so they do not flash while the hand is still waking up or reaching.
    internal sealed class Reactions
    {
        internal enum Cue { None, Space, Startle, Erase, Tab, Dash, Enter, Shield, Crown, Direction, Music }
        internal Cue Current {get;private set;}
        int arrow;
        double at=-10, click=-10, age, weight, time;
        int button;
        Point origin;
        public double Lift, Roll, Kick, Sweep, Perk;
        static double Mix(double old,double target,double dt)
        {return Ink.Follow(old,target,target>old?30:17,dt);}
        public void Clear(){ Current=Cue.None; at=click=-10; }
        public void MouseClick(int mouseButton,double contact)
        { button=mouseButton; click=contact; }
        public void Fire(int key,double contact,Point target)
        {
            Cue c;
            switch(key)
            {
                case 32: c=Cue.Space;break;
                case 27: c=Cue.Startle;break;
                case 8: case 46: c=Cue.Erase;break;
                case 9: c=Cue.Tab;break;
                case 13: c=Cue.Enter;break;
                case 16: case 160: case 161: c=Cue.Dash;break;
                case 17: case 18: case 91: case 92: case 162: case 163: case 164: case 165:
                    c=Cue.Shield;break;
                case 20: c=Cue.Crown;break;
                case 37: case 38: case 39: case 40:
                    c=Cue.Direction; arrow=key-37;break;
                default:
                    if(key<112||key>123) return;
                    c=Cue.Music;break;
            }
            if(c==Current && contact-at<.27 && c!=Cue.Direction)return;
            Current=c; at=contact; origin=target;
        }
        double For(Cue c) { return Current==c ? weight : 0; }
        public void Step(Portrait face,double t,double dt,double idle,double allow,double speed)
        {
            time=t;
            age=t-at;
            double span=Current==Cue.Direction?.54:Current==Cue.Dash?.65:Current==Cue.Space?1.05:.93;
            weight=Ink.Smooth((age+.05)/.13)*Ink.Smooth((span-age)/.31)*allow;
            double pop=Ink.Smooth((age+.01)/.11)*Ink.Smooth((.47-age)/.33);
            double joy=For(Cue.Space)+For(Cue.Crown)+.7*For(Cue.Music);
            double smile=Ink.Smooth((t-click)/.09)*Ink.Smooth((click+.52-t)/.23)*allow*(1-weight);
            if(button==0)joy+=.46*smile;
            double effort=Math.Max(For(Cue.Dash)+For(Cue.Enter)+.62*For(Cue.Shield),
                                   .72*speed*(1-weight)*allow);
            face.Joy=Mix(face.Joy,joy,dt);
            face.Shock=Mix(face.Shock,For(Cue.Startle),dt);
            face.Pout=Mix(face.Pout,For(Cue.Erase),dt);
            face.Wink=Mix(face.Wink,For(Cue.Tab)+(button==1?.87*smile:0),dt);
            face.Effort=Mix(face.Effort,effort,dt);
            face.Yawn=Mix(face.Yawn,Ink.Smooth((idle-32.5)/.85)*Ink.Smooth((35.9-idle)/.85)*allow,dt);
            Perk=Mix(Perk,pop*(joy+For(Cue.Startle))-.2*For(Cue.Erase),dt);
            Lift=-7.5*Perk+2.2*face.Pout-3.7*face.Yawn;
            Roll=4.6*face.Wink-3.5*face.Pout+1.5*face.Joy-2.8*face.Shock;
            Kick=Mix(Kick,pop*(For(Cue.Space)+.69*For(Cue.Music))+.82*For(Cue.Startle),dt);
            Sweep=Mix(Sweep,For(Cue.Direction)*(arrow==0?1:arrow==2?-1:0),dt);
        }
        public double AimX {get {return For(Cue.Direction)*(arrow==0?-.94:arrow==2?.94:0);}}
        public double AimY {get {return For(Cue.Direction)*(arrow==1?-.89:arrow==3?.89:0);}}
        public double Aim {get {return For(Cue.Direction);}}
        const string edge="602D38";
        static void Jewel(DrawingContext d,double x,double y,double size,double angle)
        {
            Ink.At(d,x,y,angle,size/14,size/14);
            Ink.P(d,"M0 -16 Q2 -4 5 -3 L12 0 Q2 2 0 15 Q-2 3 -12 0 Q-3 -2 0 -16 Z",
                "FFFBB6/FFC349/F67C41",edge,2.5);
            Ink.Star(d,0,-2,9,"FFFEE0");
            d.Pop();
        }
        static void Arrow(DrawingContext d,double x,double y,double a,double size)
        {
            Ink.At(d,x,y,a,size,size);
            Ink.P(d,"M-17 0 L1 -16 L1 -8 L15 -8 V8 H1 V16Z","FFF3AF/FFB440/ED7454",edge,3.2);
            Ink.P(d,"M-9 -1 L-2 -8 M3 -4 H10",null,"FFFBE8",2.5);
            d.Pop();
        }
        void Burst(DrawingContext d)
        {
            double u=Ink.Smooth(age/.67);
            double lift=Math.Sin(u*Math.PI);
            // A pair of sparks lifts off the ends of the space bar, leaving
            // a short golden bow. The accent at the temple lasts a little longer.
            for(int side=-1;side<=1;side+=2)
            {
                double dx=side*(37+u*(side<0?73:109));
                Point point=new Point(origin.X+dx,origin.Y-6-51*lift-22*u);
                d.PushOpacity(1-Ink.Smooth((age-.37)/.33));
                Ink.At(d,point.X,point.Y,side*(u*43-26),side,1);
                Ink.P(d,"M-45 16 Q-19 -1 0 0 Q-27 6 -45 16","FFF6A7/FFAC49");
                Ink.P(d,"M-33 19 Q-11 5 -5 6",null,"F89A56",2);
                Jewel(d,0,0,12+lift*3,side*12);
                d.Pop();d.Pop();
                Jewel(d,193+side*(139+u*13),100-43*u,17+2*Math.Sin(age*10),side*11);
                Jewel(d,194+side*116,58-27*u,7,10);
            }
            d.PushOpacity(.84*(1-u));
            Ink.E(d,origin.X,origin.Y+4,39+59*u,6+10*u,null,"FFFFA4",3.7);
            d.Pop();
        }
        public void Draw(DrawingContext d)
        {
            if(weight<.01 || age<0 || Current==Cue.None)return;
            double u=Ink.Smooth(age/.65), bob=Math.Sin(time*9)*3, size=.65+.35*Ink.Smooth(age/.085)+.14*Math.Sin(10*age)*Math.Exp(-age*3);
            d.PushOpacity(weight);
            switch(Current)
            {
                case Cue.Space:
                    Burst(d);break;
                case Cue.Startle:
                    Ink.At(d,63-8*u,91-23*u,-17,size,size);
                    Ink.P(d,"M-7 4 L-12 -22 C-14 -38 12 -38 10 -23 L6 4Z","FFFFB4/FFB136/F47E46",edge,3.5);
                    Ink.P(d,"M-5 -24 L-4 -14",null,"FFFFEC",3.5);
                    Ink.E(d,0,17,7,7,"FFAB41",edge,3.2);
                    Ink.P(d,"M-18 -6 L-33 -18 L-27 0Z M15 -10 L29 -26 L26 -8Z","FFCD50",edge,2.8);
                    d.Pop();
                    Ink.At(d,312,69,25,size,size);
                    Ink.P(d,"M-6 6 L-1 -20 L6 -23 L3 5 Z M11 9 L25 -6 L31 -1 L17 12 Z","FFE279",edge,2.4);
                    d.Pop();
                    break;
                case Cue.Erase:
                    Ink.At(d,85-9*u,108+28*u,17,size,size);
                    Ink.P(d,"M0 -23 Q-13 -7 -13 3 A13 13 0 1 0 13 3 Q12 -3 0 -23Z",
                        "BCEFFA/77C9F1/65A5E4","49364A",3);
                    Ink.P(d,"M-7 2 Q-8 7 -4 9",null,"F6FFFF",3.4);
                    d.Pop();
                    for(int i=0;i<3;i++)
                        Ink.E(d,origin.X-9-32*u-i*11,origin.Y-17-i*7-6*u,5-i,5-i,"FFF4DE",edge,1.8);
                    break;
                case Cue.Tab:
                    Jewel(d,289+42*u,149-30*u,21*size,-12+25*u);
                    Jewel(d,308+40*u,163-18*u,9*size,-13);
                    Jewel(d,289+35*u,111-22*u,7*size,-3);
                    break;
                case Cue.Enter:
                    Ink.At(d,55,103-17*u,13,size,size);
                    Ink.P(d,"M-14 -2 L-4 9 L17 -16",null,edge,13);
                    Ink.P(d,"M-14 -2 L-4 9 L17 -16",null,"FFE58D",7);
                    d.Pop();
                    Jewel(d,74,61+bob,9,9);
                    break;
                case Cue.Dash:
                    for(int i=0;i<2;i++)Arrow(d,48+i*17,136-34*u-i*12,90,.81-i*.18);
                    break;
                case Cue.Direction:
                    Arrow(d,55+(arrow==0?-1:arrow==2?1:0)*15*u,97+(arrow==1?-1:arrow==3?1:0)*20*u,90*arrow,size);
                    break;
                case Cue.Crown:
                    Ink.At(d,107,66-17*u+bob,-19,size,size);
                    Ink.P(d,"M-21 13 L-28 -14 L-12 -5 L0 -23 L12 -5 L28 -14 L21 13 Q0 20 -21 13Z","FFF9BE/FFCD64/DF6B48",edge,3.3);
                    Ink.P(d,"M-16 8 Q0 13 16 8",null,"FFF5AC",3.3);
                    Ink.P(d,"M0 -10 L6 -2 L0 5 L-6 -2Z","FC6260/B33748",edge,1.8);
                    d.Pop();break;
                case Cue.Shield:
                    Ink.At(d,57,107-24*u,-12,size,size);
                    Ink.P(d,"M0 -24 L21 -16 L18 3 Q16 15 0 24 Q-16 15 -18 3 L-21 -16Z","FFED99/D2884F",edge,3.2);
                    Ink.P(d,"M0 -16 L14 -11 L12 3 Q10 10 0 16 Q-10 10 -12 3 L-14 -11Z","D85D53/7E2941",edge,1.7);
                    Ink.Star(d,0,-1,12,"FFF3BC",0);
                    d.Pop();break;
                case Cue.Music:
                    Ink.At(d,64,112-27*u+bob,-14,size,size);
                    Ink.P(d,"M-13 3 V-15 L17 -21 V6 C18 16 -1 18 -1 10 Q-1 3 10 4 V-11 L-6 -8 V9 C-6 20 -25 22 -24 12 Q-24 4 -13 3Z",
                        "FFF192/FFB247/F17C65",edge,3);
                    d.Pop(); Jewel(d,92,65-25*u,9,11);
                    break;
            }
            d.Pop();
        }
    }
}
