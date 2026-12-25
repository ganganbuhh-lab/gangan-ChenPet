using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using Forms = System.Windows.Forms;
using Drawing = System.Drawing;

namespace ChenPet
{
    // Raw Input is a passive notification from Windows. Normal system key and
    // mouse delivery continues, even when Chen is visible on top of other apps.
    internal sealed class PetWindow : Window
    {
        private readonly Scene scene = new Scene { Width = 400, Height = 400 };
        private readonly DispatcherTimer pointer = new DispatcherTimer(DispatcherPriority.Input);
        private readonly Forms.NotifyIcon tray = new Forms.NotifyIcon();
        private readonly Forms.ContextMenuStrip menu = new Forms.ContextMenuStrip();
        private readonly Forms.ToolStripMenuItem follow = new Forms.ToolStripMenuItem("键鼠联动");
        private readonly Forms.ToolStripMenuItem pass = new Forms.ToolStripMenuItem("鼠标穿透");
        private readonly Forms.ToolStripMenuItem inputMode = new Forms.ToolStripMenuItem("剑灵输入栏…");
        private readonly Forms.ToolStripMenuItem sizes = new Forms.ToolStripMenuItem("调整大小");
        private Drawing.Icon trayIcon;
        private HwndSource source;
        private IntPtr hwnd;
        private uint taskbarCreated;
        private bool held, dragging, ready;
        private InputBar input;
        private int clicks;
        private double headPosition;
        private Scene.Target pressed;
        private Drawing.Point pressPoint;
        private Native.Rect origin;
        private Point lastLook = new Point(double.NaN, double.NaN);

        public PetWindow()
        {
            Title = "谶 · 剑灵  " + VersionInfo.Label;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            Topmost = true;
            Focusable = ShowInTaskbar = ShowActivated = false;
            ResizeMode = ResizeMode.NoResize;
            Width = Height = 160;
            Left = SystemParameters.WorkArea.Right - Width - 12;
            Top = SystemParameters.WorkArea.Bottom - Height - 6;
            Content = new Viewbox { Child = scene };
            Cursor = Cursors.Hand;
            SourceInitialized += OnSource;
            Loaded += OnLoaded;
            Closed += OnClosed;
            PreviewMouseLeftButtonDown += StartDrag;
            PreviewMouseLeftButtonUp += delegate { UpdateDrag(true); };
            PreviewMouseMove += OnMove;
            PreviewMouseRightButtonUp += delegate(object sender, MouseButtonEventArgs e)
            {
                Point p = e.GetPosition(scene);
                if (!held && !pass.Checked && scene.Hit(p.X, p.Y))
                {
                    menu.Show(Forms.Cursor.Position);
                    e.Handled = true;
                }
            };
            pointer.Interval = TimeSpan.FromMilliseconds(25);
            pointer.Tick += OnPointer;
        }

        private void OnSource(object sender, EventArgs args)
        {
            hwnd = new WindowInteropHelper(this).Handle;
            taskbarCreated = Native.RegisterWindowMessage("TaskbarCreated");
            source = HwndSource.FromHwnd(hwnd);
            // Use the CPU for this small, continuously changing transparent overlay.
            source.CompositionTarget.RenderMode = RenderMode.SoftwareOnly;
            source.AddHook(Messages);
            SetPass(false);
        }

        private void OnLoaded(object sender, RoutedEventArgs args)
        {
            if (ready) return;
            ready = true;
            BuildMenu();
            Place(true);
            SetFollow(true);
            scene.Welcome();
        }

        private void BuildMenu()
        {
            menu.Items.Add(Title).Enabled = false;
            menu.Items.Add(new Forms.ToolStripSeparator());
            menu.Items.Add(follow);
            follow.Click += delegate { SetFollow(!follow.Checked); };
            menu.Items.Add(inputMode);
            inputMode.Click += delegate { OpenInput(); };
            menu.Items.Add(pass);
            pass.Click += delegate { SetPass(!pass.Checked); };
            menu.Items.Add(sizes);
            foreach (int size in new int[] { 128, 160, 200, 260 })
            {
                string label = size == 128 ? "迷你" : size == 160 ? "袖珍" : size == 200 ? "标准" : "放大";
                var item = new Forms.ToolStripMenuItem(label + "  ·  " + size);
                item.Checked = Width == size;
                item.Click += delegate
                {
                    foreach (Forms.ToolStripMenuItem entry in sizes.DropDownItems)
                        entry.Checked = entry == item;
                    Width = Height = size;
                    Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(delegate { Place(false); }));
                };
                sizes.DropDownItems.Add(item);
            }
            menu.Items.Add("回到右下角", null, delegate { ReturnHome(); });
            menu.Items.Add(new Forms.ToolStripSeparator());
            menu.Items.Add("退出", null, delegate { Close(); });
            trayIcon = Drawing.Icon.ExtractAssociatedIcon(Forms.Application.ExecutablePath);
            tray.Icon = trayIcon ?? Drawing.SystemIcons.Application;
            tray.Text = Title + "  ·  右键菜单";
            tray.ContextMenuStrip = menu;
            tray.MouseDoubleClick += delegate(object sender, Forms.MouseEventArgs e)
            {
                if (e.Button == Forms.MouseButtons.Left) ReturnHome();
            };
            tray.Visible = false;
            tray.Visible = true;
            Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(delegate
            {
                tray.Visible = false;
                tray.Visible = true;
            }));
        }

        internal void OpenInput()
        {
            if (input == null)
            {
                input = new InputBar(delegate { scene.TouchAt(Scene.Target.Body,196,1); });
                input.Closed += delegate { input=null; inputMode.Checked=false; };
                inputMode.Checked=true;
                input.Show();
            }
            input.Summon();
        }

        internal void ReturnHome()
        {
            if (!IsVisible) Show();
            WindowState = WindowState.Normal;
            Topmost = false;
            Topmost = true;
            SetPass(false);
            Place(true);
            scene.Welcome();
        }

        private void SetPass(bool value)
        {
            held = dragging = false;
            int style = Native.GetWindowLong(hwnd, -20) | 0x08000000 | 0x80; // NOACTIVATE, TOOLWINDOW
            Native.SetWindowLong(hwnd, -20, value ? style | 0x20 : style & ~0x20);
            pass.Checked = value;
        }

        private void SetFollow(bool value)
        {
            if (!Native.Subscribe(hwnd, value))
            {
                tray.ShowBalloonTip(3000, "谶", "系统未能切换键鼠联动，请在托盘菜单重试。", Forms.ToolTipIcon.Info);
                return;
            }
            follow.Checked = value;
            if (!value) scene.ReleaseInputs();
            lastLook = new Point(double.NaN, double.NaN);
            pointer.IsEnabled = value || held;
        }

        // Win32 positions are device pixels, including negative coordinates on
        // secondary screens. Only Scene.PointFromScreen converts them to art units.
        private void Place(bool home)
        {
            Native.Rect r;
            if (!ready || !Native.GetWindowRect(hwnd, out r)) return;
            Drawing.Rectangle work = (home ? Forms.Screen.PrimaryScreen : Forms.Screen.FromHandle(hwnd)).WorkingArea;
            int right = work.Right - (r.Right - r.Left);
            int bottom = work.Bottom - (r.Bottom - r.Top);
            int x = Math.Max(work.Left, home ? right - 12 : Math.Min(right, r.Left));
            int y = Math.Max(work.Top, home ? bottom - 6 : Math.Min(bottom, r.Top));
            Native.Move(hwnd, x, y);
        }

        private void StartDrag(object sender, MouseButtonEventArgs args)
        {
            Point touch = args.GetPosition(scene);
            if (pass.Checked || !scene.Hit(touch.X, touch.Y) || !Native.GetWindowRect(hwnd, out origin)) return;
            pressed = scene.Pick(touch.X,touch.Y);
            headPosition = touch.X;
            pressPoint = Forms.Cursor.Position;
            clicks = args.ClickCount;
            held = true;
            dragging = false;
            pointer.Start();
            args.Handled = true;
        }

        // A non-activating window cannot rely on foreground mouse capture.
        // Continue a drag across transparent gaps and release outside the pet.
        private void UpdateDrag(bool released)
        {
            if (!held) return;
            Drawing.Point p = Forms.Cursor.Position;
            int dx = p.X - pressPoint.X, dy = p.Y - pressPoint.Y;
            if (!dragging)
            {
                Matrix scale = source.CompositionTarget.TransformToDevice;
                dragging = Math.Abs(dx) >= SystemParameters.MinimumHorizontalDragDistance * scale.M11 ||
                           Math.Abs(dy) >= SystemParameters.MinimumVerticalDragDistance * scale.M22;
            }
            if (dragging) Native.Move(hwnd, origin.Left + dx, origin.Top + dy);
            if (!released) return;
            held = false;
            pointer.IsEnabled = follow.Checked;
            if (dragging) Place(false);
            else scene.TouchAt(pressed,headPosition,clicks);
            dragging = false;
        }

        private void OnMove(object sender, MouseEventArgs args)
        {
            if (held) { UpdateDrag(false); return; }
            if (pass.Checked || menu.Visible || args.LeftButton != MouseButtonState.Released) return;
            Point p = args.GetPosition(scene);
            if (scene.Hit(p.X, p.Y)) scene.Stroke(p.X, p.Y);
        }

        private void OnPointer(object sender, EventArgs args)
        {
            // GetKeyState follows this thread's own queue, which need not receive
            // the release if the user drags across another window.
            if (held) UpdateDrag(Native.GetAsyncKeyState(Forms.SystemInformation.MouseButtonsSwapped ? 2 : 1) >= 0);
            if (!follow.Checked || !ready) return;
            Drawing.Point pixel = Forms.Cursor.Position;
            Point p = scene.PointFromScreen(new Point(pixel.X, pixel.Y));
            if (p == lastLook) return;
            lastLook = p;
            scene.Look(p.X, p.Y);
        }

        private IntPtr Messages(IntPtr handle, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (taskbarCreated != 0 && msg == taskbarCreated)
            {
                tray.Visible = false;
                tray.Visible = true;
                return IntPtr.Zero;
            }
            switch (msg)
            {
                case 0x0021: // WM_MOUSEACTIVATE
                    handled = true;
                    return new IntPtr(3); // MA_NOACTIVATE
                case 0x0084: // WM_NCHITTEST
                    if (!ready || !scene.IsArrangeValid) break;
                    int point = unchecked((int)lParam.ToInt64());
                    Point p = scene.PointFromScreen(new Point(unchecked((short)point), point >> 16));
                    if (pass.Checked || !scene.Hit(p.X, p.Y))
                    {
                        handled = true;
                        return new IntPtr(-1); // HTTRANSPARENT
                    }
                    break;
                case 0x00FF: // WM_INPUT. Leave unhandled for DefWindowProc cleanup.
                    if (ready && follow.Checked) Native.Read(lParam, scene);
                    break;
                case 0x007E: // WM_DISPLAYCHANGE
                case 0x02E0: // WM_DPICHANGED
                case 0x001A: // WM_SETTINGCHANGE
                    if (ready && !held)
                        Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(delegate { Place(false); }));
                    break;
            }
            return IntPtr.Zero;
        }

        private void OnClosed(object sender, EventArgs args)
        {
            ready = false;
            if (input!=null) input.Close();
            pointer.Stop();
            if (follow.Checked) Native.Subscribe(hwnd, false);
            if (source != null && !source.IsDisposed) source.RemoveHook(Messages);
            tray.Visible = false;
            tray.Dispose();
            menu.Dispose();
            if (trayIcon != null) trayIcon.Dispose();
        }

        private static class Native
        {
            [StructLayout(LayoutKind.Sequential)]
            internal struct Rect { public int Left, Top, Right, Bottom; }

            [DllImport("user32.dll")] internal static extern bool GetWindowRect(IntPtr h, out Rect r);
            [DllImport("user32.dll", CharSet=CharSet.Unicode)] internal static extern uint RegisterWindowMessage(string name);
            [DllImport("user32.dll")] internal static extern short GetAsyncKeyState(int button);
            [DllImport("user32.dll", EntryPoint = "GetWindowLongW")] internal static extern int GetWindowLong(IntPtr h, int index);
            [DllImport("user32.dll", EntryPoint = "SetWindowLongW")] internal static extern int SetWindowLong(IntPtr h, int index, int value);
            [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int width, int height, uint flags);

            internal static void Move(IntPtr h, int x, int y)
            {
                SetWindowPos(h, IntPtr.Zero, x, y, 0, 0, 0x15); // NOSIZE | NOZORDER | NOACTIVATE
            }

            [StructLayout(LayoutKind.Sequential)]
            struct Device { public ushort Page, Usage; public uint Flags; public IntPtr Target; }

            [StructLayout(LayoutKind.Sequential)]
            struct Header { public uint Type, Size; public IntPtr Device, WParam; }

            // The data union holds a RAWMOUSE (24 bytes) or RAWKEYBOARD (16).
            [StructLayout(LayoutKind.Explicit, Size = 24)]
            struct Data
            {
                [FieldOffset(0)] public ushort Scan;
                [FieldOffset(2)] public ushort KeyFlags;
                [FieldOffset(6)] public ushort VirtualKey;
                [FieldOffset(4)] public ushort Buttons;
                [FieldOffset(6)] public short Wheel;
            }

            [StructLayout(LayoutKind.Sequential)]
            struct Packet { public Header Header; public Data Data; }

            static readonly uint headerSize = (uint)Marshal.SizeOf(typeof(Header));
            static readonly uint packetSize = (uint)Marshal.SizeOf(typeof(Packet));
            [DllImport("user32.dll")] static extern bool RegisterRawInputDevices(Device[] devices, uint count, uint size);
            [DllImport("user32.dll")] static extern uint GetRawInputData(IntPtr raw, uint op, out Packet packet, ref uint bytes, uint header);

            internal static bool Subscribe(IntPtr target, bool enable)
            {
                uint flags = enable ? 0x100u : 1u; // RIDEV_INPUTSINK / RIDEV_REMOVE
                if (!enable) target = IntPtr.Zero;
                var devices = new Device[] {
                    new Device { Page = 1, Usage = 6, Flags = flags, Target = target },
                    new Device { Page = 1, Usage = 2, Flags = flags, Target = target }
                };
                return RegisterRawInputDevices(devices, 2, (uint)Marshal.SizeOf(typeof(Device)));
            }

            internal static void Read(IntPtr raw, Scene scene)
            {
                uint bytes = packetSize;
                Packet packet;
                uint read = GetRawInputData(raw, 0x10000003, out packet, ref bytes, headerSize);
                if (read == uint.MaxValue || read < headerSize + 16) return;
                Data data = packet.Data;
                if (packet.Header.Type == 1)
                {
                    int key = data.VirtualKey;
                    if (key == 0 || key >= 255) return;
                    bool extended = (data.KeyFlags & 2) != 0;
                    if (key == 0x10) key = data.Scan == 0x36 ? 0xA1 : 0xA0;
                    if (key == 0x11) key = extended ? 0xA3 : 0xA2;
                    if (key == 0x12) key = extended ? 0xA5 : 0xA4;
                    scene.Key(key, (data.KeyFlags & 1) == 0);
                }
                else if (packet.Header.Type == 0 && data.Buttons != 0)
                {
                    for (int i = 0; i < 3; i++)
                    {
                        if ((data.Buttons & (1 << (2 * i))) != 0) scene.Mouse(i, true);
                        if ((data.Buttons & (2 << (2 * i))) != 0) scene.Mouse(i, false);
                    }
                    if ((data.Buttons & 0xC00) != 0 && data.Wheel != 0) scene.Wheel(Math.Sign(data.Wheel));
                }
            }
        }
    }
}
