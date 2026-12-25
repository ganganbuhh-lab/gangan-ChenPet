using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ChenPet;
class Figures
{
    [STAThread] static void Main()
    {
        var hero=new Guardian();
        foreach(var name in new[]{"figure","wink"})
        {
            var visual=new DrawingVisual();
            using(var dc=visual.RenderOpen()) {
                dc.PushTransform(new ScaleTransform(2,2));
                hero.Draw(dc,.54,.35,name=="wink"?1:0,0);
                dc.Pop();
            }
            var bmp=new RenderTargetBitmap(800,940,96,96,PixelFormats.Pbgra32);bmp.Render(visual);
            var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(bmp));
            using(var f=File.Create("obj/"+name+".png"))enc.Save(f);
        }
    }
}
