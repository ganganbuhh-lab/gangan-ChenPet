using System;
using System.Windows;
using System.Windows.Media;

namespace ChenPet
{
    // Independent 400 x 470 pose for the IME assets and the companion editor.
    // Both feet are planted. The elbow and the hilt share a single grip point.
    internal sealed class Guardian
    {
        readonly Portrait face = new Portrait();
        readonly Costume coat = new Costume();
        readonly Blade sword = new Blade();
        readonly Limb left = new Limb(-1), right = new Limb(1);
        internal void Draw(DrawingContext d,double t,double listening,double wink,double power)
        {
            double wind=Math.Sin(2.25*t), breath=wind*1.3;
            double blink=1-Ink.Clamp(Math.Abs((t+1)%4.35-3.71)/.14);
            double tilt=-3.4-2.6*listening-4*wink+wind*.75;
            double angle=56+.75*wind-3*power;
            Point grip=new Point(291+1.8*wind,268+breath-12*power);
            double rad=angle*Math.PI/180;
            Point hilt=grip+new Vector(-Math.Sin(rad),Math.Cos(rad))*42;
            left.Solve(new Point(121,241+breath),new Point(102+2*wind,325+breath),42,0);
            left.Angle=-12+wind*2;
            right.Solve(new Point(247,241+breath),grip+new Vector(-11,8),69,0);
            right.Angle=-126;
            Ink.At(d,15,4);
            if (power>.01) {
                Ink.At(d,185,230,0,.93,.93);Ink.At(d,-200,-199);
                Scene.DrawWard(d,.83*power,t);d.Pop();d.Pop();
            }
            Ink.E(d,183,449,100,8,"3032172B");
            Ink.E(d,183,448,81,5,"3632172B");
            Ink.At(d,hilt.X,hilt.Y,angle,1.49,2.35);
            sword.Draw(d,t,power,6*wind-12);
            d.Pop();
            coat.FullBody(d,t,breath,.09*wind);
            left.DrawUpper(d);right.DrawUpper(d);
            face.Wink=wink; face.Curious=.15*listening;
            face.PoseTuft(t,-.55,.35,0,0,0,.1*wind);
            face.Draw(d,t,-.55,.3+.4*listening,blink,0,.18*power,0,.12*wind,tilt,0,breath+2*listening);
            left.DrawLower(d);right.DrawLower(d);
            // The leather-wrapped handle is between palm and fingertips.
            Ink.At(d,grip.X,grip.Y,angle);
            Ink.P(d,"M-8 -15 H8 V17 H-8Z","563E45/8A7268/3B313E",Ink.Line,2);
            Ink.P(d,"M-6 -11 L7 -14 M-6 9 L7 6",null,"D2A277",1.8);
            for(int i=0;i<3;i++)
            {
                Ink.At(d,-1+i*.6,-8+i*7.2,-6+i*5);
                Ink.P(d,"M-9 -3 C-6 -5 8 -6 10 -2 Q12 3 7 4 L-6 4 Q-10 3 -9 -3Z","FFF2D4/F3AC97",Ink.Line,1.7);
                Ink.P(d,"M-5 -1 L-4 2",null,"CF7B72",1);
                d.Pop();
            }
            Ink.P(d,"M-14 7 Q-15 -5 -8 -10 Q-5 -14 -1 -12 Q3 -8 -4 -3 L-6 6Z","FFE5C9/EFAB96",Ink.Line,1.9);
            d.Pop();
            Ink.Star(d,55,197,13,"F6C167",t*22);
            Ink.Star(d,55,197,7,"FFF5BF",t*22);
            Ink.Star(d,314,138,8,"FFDB88",-12);
            Ink.Star(d,326,122,4,"EF9B71",19);
            d.Pop();
        }
    }
}
