using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Automation;
using System.Diagnostics;

namespace ChenPet
{
    // The only source of text is a normal, focused WPF control. The desktop
    // animation's passive key notifications are deliberately separate.
    internal sealed class InputBar : Window
    {
        readonly Canvas panel = new Canvas { Width=550, Height=186 };
        readonly TextBox editor = new TextBox();
        readonly TextBlock reply = new TextBlock();
        readonly TextBlock placeholder = new TextBlock();
        readonly Companion actor = new Companion();
        readonly DispatcherTimer message = new DispatcherTimer { Interval=TimeSpan.FromSeconds(4) };
        readonly StackPanel choices = new StackPanel {Orientation=Orientation.Horizontal};
        readonly Action ward;
        internal InputBar(Action onWard)
        {
            ward=onWard;
            Title="谶 · 剑灵输入栏";
            WindowStyle=WindowStyle.None;
            AllowsTransparency=true;
            Background=Brushes.Transparent;
            ResizeMode=ResizeMode.NoResize;
            Topmost=true;
            ShowInTaskbar=true;
            ShowActivated=false;
            FontFamily=new FontFamily("Microsoft YaHei UI");
            UseLayoutRounding=true;
            Width=Math.Min(550,SystemParameters.WorkArea.Width);
            Height=186*Width/550;
            WindowStartupLocation=WindowStartupLocation.CenterScreen;
            Content=new Viewbox { Child=panel };
            var frame = new FrameArt {Width=550,Height=186,Cursor=Cursors.SizeAll};
            At(frame,0,0);
            frame.MouseLeftButtonDown+=delegate(object sender,MouseButtonEventArgs e){
                if (e.LeftButton==MouseButtonState.Pressed) DragMove();
            };
            var title=Label("谶  ·  剑灵",13,"FFF2D5");
            title.FontWeight=FontWeights.SemiBold;
            At(title,49,53);
            At(actor,395,0);
            actor.MouseLeftButtonDown+=delegate { InvokeWard(); };
            AddButton("×","关闭输入栏",372,49,28,25,20,Close,false);
            editor.FontSize=18;
            editor.MaxLength=256;
            editor.Width=281;editor.Height=35;
            editor.VerticalContentAlignment=VerticalAlignment.Center;
            editor.Foreground=Ink.B("492235");
            editor.Background=Brushes.Transparent;
            editor.BorderThickness=new Thickness(0);
            editor.Padding=new Thickness(0);
            editor.FocusVisualStyle=null;
            editor.CaretBrush=Ink.B("AD3447");
            editor.SelectionBrush=Ink.B("E19775");
            editor.SpellCheck.IsEnabled=false;
            AutomationProperties.SetName(editor,"剑灵输入栏");
            At(editor,32,86);
            placeholder.Text="写点什么，按回车唤起护阵";
            placeholder.FontSize=15;
            placeholder.Foreground=Ink.B("966D6B");
            placeholder.IsHitTestVisible=false;
            At(placeholder,36,93);
            AddButton("复制","复制输入内容",323,88,60,30,14,Copy,true);
            At(choices,32,129);
            foreach(string word in new[]{"小呆毛","挥剑","师父的歌","护阵"})
            {
                string text=word;
                var option=MakeButton(text,"插入「"+text+"」",text.Length*14+20,26,13,delegate{
                    editor.Focus();
                    if (editor.Text.Length-editor.SelectionLength+text.Length>editor.MaxLength) return;
                    int i=editor.SelectionStart;
                    editor.SelectedText=text;
                    editor.CaretIndex=i+text.Length;
                },false);
                option.Margin=new Thickness(0,0,4,0);
                choices.Children.Add(option);
            }
            reply.FontSize=14;
            reply.Foreground=Ink.B("903544");
            reply.IsHitTestVisible=false;
            reply.Width=336;
            reply.TextTrimming=TextTrimming.CharacterEllipsis;
            At(reply,38,132);
            AddButton("清空","清空输入内容",331,129,45,26,13,Clear,false);
            message.Tick+=delegate { ResetMessage(); };
            Closed+=delegate { message.Stop(); };
            editor.TextChanged+=delegate {
                placeholder.Visibility=editor.Text.Length==0?Visibility.Visible:Visibility.Hidden;
                ResetMessage();
                actor.Listen();
            };
            // A composition key is processed by the IME before this handler.
            editor.KeyDown+=delegate(object sender,KeyEventArgs e){
                if(e.Key==Key.Return && Keyboard.Modifiers==ModifierKeys.None){
                    InvokeWard();e.Handled=true;
                } else if(e.Key==Key.Escape) { Close(); e.Handled=true; }
            };
        }
        static TextBlock Label(string text,double font,string color)
        {
            return new TextBlock {Text=text,FontSize=font,Foreground=Ink.B(color),IsHitTestVisible=false};
        }
        void At(UIElement item,double x,double y)
        {
            panel.Children.Add(item);Canvas.SetLeft(item,x);Canvas.SetTop(item,y);
        }
        static Button MakeButton(string text,string tip,double w,double h,double size,Action click,bool solid)
        {
            var b=new Button {Content=text,ToolTip=tip,Width=w,Height=h,FontSize=size,Cursor=Cursors.Hand,
                Foreground=Ink.B(solid?"FFF4DE":"783544"),BorderThickness=new Thickness(0)};
            var shell=new FrameworkElementFactory(typeof(Border));
            shell.SetValue(Border.CornerRadiusProperty,new CornerRadius(8));
            shell.SetBinding(Border.BackgroundProperty,new System.Windows.Data.Binding("Background"){
                RelativeSource=System.Windows.Data.RelativeSource.TemplatedParent});
            var caption=new FrameworkElementFactory(typeof(ContentPresenter));
            caption.SetValue(FrameworkElement.HorizontalAlignmentProperty,HorizontalAlignment.Center);
            caption.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);
            shell.AppendChild(caption);
            b.Template=new ControlTemplate(typeof(Button)){VisualTree=shell};
            Brush rest=solid?Ink.B("BE5154/822C40"):Ink.B("0C923740");
            b.Background=rest;
            b.MouseEnter+=delegate{ b.Background=solid?Ink.B("D6645D/9E3D4A"):Ink.B("34CD765D"); };
            b.MouseLeave+=delegate{ b.Background=rest; };
            b.Click+=delegate {click();};
            return b;
        }
        void AddButton(string text,string tip,double x,double y,double w,double h,double size,Action click,bool solid)
        {
            At(MakeButton(text,tip,w,h,size,click,solid),x,y);
        }
        internal void Summon()
        {
            var work=SystemParameters.WorkArea;
            WindowState=WindowState.Normal;
            Left=work.Left+(work.Width-Width)*.5;
            Top=work.Top+(work.Height-Height)*.53;
            Topmost=false; Topmost=true;
            Activate();
            editor.Focus();
            actor.Cast();
        }
        void Clear(){editor.Clear();editor.Focus();}
        void Copy()
        {
            if(editor.Text.Length==0){editor.Focus();Notify("先写一句话吧。");return;}
            try {Clipboard.SetText(editor.Text);Notify("已复制到剪贴板。");}
            catch(System.Runtime.InteropServices.ExternalException){Notify("剪贴板正忙，请再试一次。");}
            editor.Focus();
        }
        void ResetMessage()
        {
            message.Stop();reply.Text="";choices.Visibility=Visibility.Visible;
        }
        void Notify(string line)
        {
            message.Stop();choices.Visibility=Visibility.Hidden;
            reply.Text=line;message.Start();
        }
        void InvokeWard()
        {
            var s=editor.Text;
            string answer=s.Contains("呆毛")?"小呆毛？你在叫我？":
                s.Contains("挥剑")?"挥剑是什么？":
                s.Contains("师父")||s.Contains("歌")?"师父的歌像风。":
                s.Contains("宠物")?"我不是宠物。我是剑灵。":"星际猎手，护阵！";
            Notify(answer);actor.Cast();ward();
        }

        sealed class Companion : FrameworkElement
        {
            readonly Guardian guardian=new Guardian();
            readonly Stopwatch clock=Stopwatch.StartNew();
            readonly DispatcherTimer tick=new DispatcherTimer(DispatcherPriority.Background);
            double action=-10, listen=-10;
            internal Companion()
            {
                Width=154;Height=181;Cursor=Cursors.Hand;ToolTip="召唤护阵";
                tick.Interval=TimeSpan.FromMilliseconds(50);
                tick.Tick+=delegate{InvalidateVisual();};
                Loaded+=delegate{tick.Start();};Unloaded+=delegate{tick.Stop();};
            }
            internal void Listen(){ listen=clock.Elapsed.TotalSeconds; }
            internal void Cast(){action=clock.Elapsed.TotalSeconds;InvalidateVisual();}
            protected override void OnRender(DrawingContext d)
            {
                double t=clock.Elapsed.TotalSeconds, age=t-action;
                double power=Ink.Clamp(Math.Min(age*6,(1.95-age)*2));
                Ink.At(d,0,0,0,.385,.385);
                guardian.Draw(d,t,Ink.Clamp(1-(t-listen)),Ink.Clamp(1-Math.Abs(age-.4)*4),power);
                d.Pop();
            }
        }
        sealed class FrameArt : FrameworkElement
        {
            protected override void OnRender(DrawingContext d)
            {
                for(int i=5;i>0;i--)
                    d.DrawRoundedRectangle(Ink.B("0E481D34"),null,new Rect(10-i,76-i,454+2*i,101+2*i),20+i,20+i);
                d.DrawRoundedRectangle(Ink.B("9F3948/53203A"),Ink.PenFor("491C31",2),new Rect(9,70,456,104),19,19);
                d.DrawRoundedRectangle(Ink.B("FFFCED/FFEAD8"),Ink.PenFor("FBC883",2),new Rect(13,74,448,95),16,16);
                d.DrawRoundedRectangle(null,Ink.PenFor("D99E79",.9),new Rect(17,78,440,87),13,13);
                Ink.P(d,"M19 78 L24 58 Q26 46 41 46 H109 Q119 46 125 56 L140 77Z","B35052/78263F","552337",2);
                Ink.P(d,"M23 75 L28 58 Q29 50 42 50 H107 Q116 50 121 59 L131 74",null,"FFD68E",1.3);
                Ink.Star(d,38,62,8,"FFE294");
                Ink.P(d,"M124 70 L131 65 L365 65 L373 70Z","7D3441","592033",1.1);
                Ink.P(d,"M140 66 H350 M145 69 H355",null,"F5C182",1);
                Ink.P(d,"M156 67 L163 62 L170 67 L163 72 Z M311 67 L318 62 L325 67 L318 72Z","BA4447","F2BD75",1.5);
                Ink.P(d,"M235 67 L246 59 L257 67 L246 75Z","89283F","FBC982",1.5);
                Ink.Star(d,246,67,5.8,"FFF2BB");
                Ink.P(d,"M31 124 H383",null,"E7BBA2",.95);
                Ink.Star(d,28,124,4,"B15552");Ink.Star(d,386,124,4,"B15552");
                Ink.P(d,"M368 71 V59 Q368 46 382 46 H390 Q404 46 404 59 V71","FFF1DE","773143",1.8);
                Ink.P(d,"M16 148 Q17 162 35 167 L21 168 L12 158Z","E59E64");
                Ink.Star(d,403,102,6,"E3AC76",10);
            }
        }
    }
}
