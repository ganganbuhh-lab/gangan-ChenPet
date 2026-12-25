using System;
using System.Windows;
using System.Windows.Interop;
using System.Threading;
using System.Reflection;
using System.Text;
using System.Runtime.InteropServices;

[assembly: AssemblyTitle("谶 · 剑灵")]
[assembly: AssemblyProduct("谶 · 键盘宠物")]
[assembly: AssemblyVersion(ChenPet.VersionInfo.Number)]
[assembly: AssemblyFileVersion(ChenPet.VersionInfo.Number)]
[assembly: AssemblyInformationalVersion(ChenPet.VersionInfo.Label)]

namespace ChenPet
{
    internal static class VersionInfo
    {
        public const string Number="0.8.0";
        public const string Label="v"+Number;
    }
    internal static class App
    {
        // Keep the old name so this release also detects earlier editions.
        private const string InstanceName=@"Local\ChenPet-SwordSpirit-4cdc1f98";
        private const string Prefix="谶 · 剑灵  ";
        private static readonly IntPtr Accepted=new IntPtr(0x4348);
        private static readonly int RecallMessage=RegisterWindowMessage("ChenPet-SwordSpirit-4cdc1f98.Recall");

        [STAThread]
        public static void Main(string[] args)
        {
            bool input=Array.Exists(args, delegate(string arg)
            {
                return string.Equals(arg,"/input",StringComparison.OrdinalIgnoreCase);
            });
            bool first;
            // Use the lifetime of the handle, without acquiring the mutex.
            using (var instance=new Mutex(false,InstanceName,out first))
            {
                if (!first)
                {
                    RecallExisting(input);
                    return;
                }
                var application=new Application();
                var window=new PetWindow();
                HwndSourceHook recall=null;
                // PetWindow's own Loaded handler builds the menu and tray first.
                window.Loaded+=delegate
                {
                    if (recall!=null) return;
                    var source=(HwndSource)PresentationSource.FromVisual(window);
                    recall=delegate(IntPtr hwnd,int message,IntPtr command,IntPtr data,ref bool handled)
                    {
                        if (RecallMessage==0 || message!=RecallMessage) return IntPtr.Zero;
                        handled=true;
                        window.Dispatcher.BeginInvoke(new Action(delegate
                        {
                            window.ReturnHome();
                            if (command==new IntPtr(1)) window.OpenInput();
                        }));
                        return Accepted;
                    };
                    source.AddHook(recall);
                    if (input) window.OpenInput();
                };
                application.Run(window);
                GC.KeepAlive(recall);
            }
        }

        private delegate bool WindowEnumerator(IntPtr hwnd,IntPtr data);
        [DllImport("user32.dll")] private static extern bool EnumWindows(WindowEnumerator callback,IntPtr data);
        [DllImport("user32.dll",CharSet=CharSet.Unicode)] private static extern int GetWindowText(IntPtr hwnd,StringBuilder text,int length);
        [DllImport("user32.dll",CharSet=CharSet.Unicode)] private static extern int GetClassName(IntPtr hwnd,StringBuilder text,int length);
        [DllImport("user32.dll",CharSet=CharSet.Unicode)] private static extern int RegisterWindowMessage(string name);
        [DllImport("user32.dll",CharSet=CharSet.Unicode)] private static extern IntPtr SendMessageTimeout(
            IntPtr hwnd,int msg,IntPtr command,IntPtr data,uint flags,uint milliseconds,out IntPtr reply);

        private static void RecallExisting(bool input)
        {
            // Named mutexes span the session. Only contact a pet window that
            // this desktop can reach and require a positive reply from it.
            var text=new StringBuilder(256);
            for (int attempt=0;attempt<40;attempt++)
            {
                IntPtr pet=IntPtr.Zero;
                string version=null;
                EnumWindows(delegate(IntPtr hwnd,IntPtr data)
                {
                    if (GetWindowText(hwnd,text,text.Capacity)==0) return true;
                    string title=text.ToString();
                    if (!title.StartsWith(Prefix+"v",StringComparison.Ordinal)) return true;
                    GetClassName(hwnd,text,text.Capacity);
                    if (!text.ToString().StartsWith("HwndWrapper[",StringComparison.Ordinal)) return true;
                    pet=hwnd;
                    version=title.Substring(Prefix.Length);
                    return false;
                },IntPtr.Zero);
                if (pet!=IntPtr.Zero)
                {
                    if (version!=VersionInfo.Label)
                    {
                        MessageBox.Show("当前桌面正在运行谶 "+version+"。请右键谶，选择「退出」，再打开 "+VersionInfo.Label+"。","谶 · 剑灵");
                        return;
                    }
                    IntPtr reply;
                    if (RecallMessage==0 || SendMessageTimeout(pet,RecallMessage,new IntPtr(input?1:0),
                        IntPtr.Zero,0x23,1500,out reply)==IntPtr.Zero) break;
                    if (reply==Accepted) return;
                }
                // A second launch can arrive before the first window loads.
                Thread.Sleep(75);
            }
            MessageBox.Show("当前桌面未收到谶的响应。若谶在其他桌面运行，请先在那里退出，再打开此程序。","谶 · 剑灵");
        }
    }
}
