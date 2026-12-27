using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.IO.Compression;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Management;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace NagaLauncher
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    // --- Custom Rounded Card Panel ---
    public class GlassCard : Panel
    {
        public int Radius { get; set; }
        public Color FillTop { get; set; }
        public Color FillBottom { get; set; }
        public Color BorderColor { get; set; }
        public Color AccentTopLine { get; set; }

        public GlassCard()
        {
            DoubleBuffered = true;
            Radius = 14;
            FillTop = Color.FromArgb(24, 22, 34);
            FillBottom = Color.FromArgb(18, 17, 27);
            BorderColor = Color.FromArgb(48, 44, 66);
            AccentTopLine = Color.Transparent;
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var path = CreateRoundPath(rect, Radius))
            {
                using (var br = new LinearGradientBrush(new Rectangle(0, 0, Width, Height), FillTop, FillBottom, LinearGradientMode.Vertical))
                    e.Graphics.FillPath(br, path);

                if (AccentTopLine != Color.Transparent)
                {
                    e.Graphics.SetClip(path);
                    using (var ab = new LinearGradientBrush(new Rectangle(0, 0, Width, 3), AccentTopLine, Color.FromArgb(0, 229, 255), LinearGradientMode.Horizontal))
                        e.Graphics.FillRectangle(ab, 0, 0, Width, 3);
                    e.Graphics.ResetClip();
                }

                using (var pen = new Pen(BorderColor, 1f))
                    e.Graphics.DrawPath(pen, path);
            }
        }

        public static GraphicsPath CreateRoundPath(RectangleF r, float rad)
        {
            float d = rad * 2f;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    // --- Custom Modern Gradient Button ---
    public class GlowButton : Control
    {
        public Color ColorA { get; set; }
        public Color ColorB { get; set; }
        public Color BorderCol { get; set; }
        public int Radius { get; set; }
        private bool hovered;
        private bool pressed;

        public GlowButton()
        {
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
            Radius = 9;
            ColorA = Color.FromArgb(255, 46, 147);
            ColorB = Color.FromArgb(168, 45, 220);
            BorderCol = Color.Transparent;
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 9.8f, FontStyle.Bold);
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
            BackColor = Color.Transparent;
        }

        protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hovered = false; pressed = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { pressed = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { pressed = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Color c1 = Enabled ? ColorA : Color.FromArgb(40, 48, 56);
            Color c2 = Enabled ? ColorB : Color.FromArgb(34, 40, 48);
            if (Enabled && hovered)
            {
                c1 = Lighten(c1, pressed ? -18 : 18);
                c2 = Lighten(c2, pressed ? -18 : 18);
            }

            var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using (var path = GlassCard.CreateRoundPath(rect, Radius))
            {
                using (var br = new LinearGradientBrush(new Rectangle(0, 0, Math.Max(1, Width), Math.Max(1, Height)), c1, c2, LinearGradientMode.Horizontal))
                    g.FillPath(br, path);

                if (BorderCol != Color.Transparent)
                {
                    using (var pen = new Pen(hovered && Enabled ? Color.FromArgb(0, 229, 255) : BorderCol, 1f))
                        g.DrawPath(pen, path);
                }
            }

            using (var tb = new SolidBrush(Enabled ? ForeColor : Color.FromArgb(110, 120, 130)))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(Text, Font, tb, new RectangleF(0, 0, Width, Height), sf);
            }
        }

        private static Color Lighten(Color c, int delta)
        {
            return Color.FromArgb(c.A,
                Math.Max(0, Math.Min(255, c.R + delta)),
                Math.Max(0, Math.Min(255, c.G + delta)),
                Math.Max(0, Math.Min(255, c.B + delta)));
        }
    }

    // --- macOS Traffic-Light Circular Window Button ---
    public class MacDotButton : Control
    {
        public Color DotColor { get; set; }
        public string HoverGlyph { get; set; }
        private bool hovered;
        public MacDotButton(Color c, string glyph)
        {
            DotColor = c;
            HoverGlyph = glyph;
            Size = new Size(14, 14);
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
            BackColor = Color.Transparent;
        }
        protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hovered = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            using (var br = new SolidBrush(DotColor))
                g.FillEllipse(br, 1f, 1f, Width - 2.5f, Height - 2.5f);
            using (var pen = new Pen(Color.FromArgb(55, 0, 0, 0), 0.8f))
                g.DrawEllipse(pen, 1f, 1f, Width - 2.5f, Height - 2.5f);
            if (hovered && !string.IsNullOrEmpty(HoverGlyph))
            {
                using (var f = new Font("Segoe UI", 7.2f, FontStyle.Bold))
                using (var tb = new SolidBrush(Color.FromArgb(190, 20, 12, 18)))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString(HoverGlyph, f, tb, new RectangleF(0, -0.5f, Width, Height), sf);
                }
            }
        }
    }

    // --- macOS-Style Neon Pill Sidebar Nav Button ---
    public class MacNavButton : Control
    {
        public bool Active { get; set; }
        private bool hovered;
        public MacNavButton()
        {
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 9.8f, FontStyle.Bold);
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
            BackColor = Color.Transparent;
        }
        protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hovered = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            if (Active)
            {
                using (var gp = GlassCard.CreateRoundPath(new RectangleF(1f, 1f, Width - 2f, Height - 2f), 11f))
                using (var gb = new SolidBrush(Color.FromArgb(55, 255, 46, 136)))
                    g.FillPath(gb, gp);
                using (var p = GlassCard.CreateRoundPath(new RectangleF(3f, 3f, Width - 6f, Height - 6f), 9f))
                using (var br = new LinearGradientBrush(new Rectangle(0, 0, Math.Max(1, Width), Math.Max(1, Height)),
                    Color.FromArgb(255, 42, 132), Color.FromArgb(255, 76, 158), LinearGradientMode.Horizontal))
                    g.FillPath(br, p);
            }
            else if (hovered)
            {
                using (var p = GlassCard.CreateRoundPath(new RectangleF(3f, 3f, Width - 6f, Height - 6f), 9f))
                using (var br = new SolidBrush(Color.FromArgb(36, 33, 52)))
                    g.FillPath(br, p);
            }
            using (var tb = new SolidBrush(Active ? Color.White : Color.FromArgb(196, 192, 214)))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
                g.DrawString(Text, Font, tb, new RectangleF(16, 0, Width - 20, Height), sf);
            }
        }
    }

    // --- Live Dual Neon Spline Chart (VRAM Cyan + RAM Pink) ---
    public class NeonDualChart : Control
    {
        private readonly Queue<float> leftPts = new Queue<float>();
        private readonly Queue<float> rightPts = new Queue<float>();
        public string LeftLabel { get; set; }
        public string RightLabel { get; set; }

        public NeonDualChart()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
            BackColor = Color.Transparent;
            LeftLabel = "LIMITE VRAM";
            RightLabel = "MEMÓRIA RAM";
            float[] seedL = { 26, 32, 30, 44, 41, 56, 50, 64, 61, 70, 67, 74 };
            float[] seedR = { 30, 38, 35, 50, 46, 62, 56, 68, 64, 72, 69, 76 };
            foreach (var v in seedL) leftPts.Enqueue(v);
            foreach (var v in seedR) rightPts.Enqueue(v);
        }

        public void PushSample(float leftPct, float rightPct, string lText, string rText)
        {
            if (leftPct >= 0) { leftPts.Enqueue(Math.Max(4f, Math.Min(96f, leftPct))); while (leftPts.Count > 20) leftPts.Dequeue(); }
            if (rightPct >= 0) { rightPts.Enqueue(Math.Max(4f, Math.Min(96f, rightPct))); while (rightPts.Count > 20) rightPts.Dequeue(); }
            if (!string.IsNullOrEmpty(lText)) LeftLabel = lText;
            if (!string.IsNullOrEmpty(rText)) RightLabel = rText;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            int gap = 16;
            int w = (Width - gap) / 2;
            DrawSingleChart(g, new Rectangle(0, 0, w, Height), leftPts.ToArray(), Color.FromArgb(34, 229, 255), LeftLabel);
            DrawSingleChart(g, new Rectangle(w + gap, 0, Width - (w + gap), Height), rightPts.ToArray(), Color.FromArgb(255, 46, 136), RightLabel);
        }

        private void DrawSingleChart(Graphics g, Rectangle r, float[] vals, Color neon, string caption)
        {
            if (r.Width < 20 || r.Height < 20) return;
            using (var gp = GlassCard.CreateRoundPath(new RectangleF(r.X + 0.5f, r.Y + 0.5f, r.Width - 1f, r.Height - 1f), 9f))
            using (var bg = new SolidBrush(Color.FromArgb(15, 14, 22)))
            using (var bp = new Pen(Color.FromArgb(42, 38, 58), 1f))
            {
                g.FillPath(bg, gp);
                g.SetClip(gp);
                using (var gridPen = new Pen(Color.FromArgb(30, 28, 44), 1f))
                {
                    for (int i = 1; i <= 3; i++) { int gy = r.Y + (r.Height * i) / 4; g.DrawLine(gridPen, r.X, gy, r.Right, gy); }
                    for (int i = 1; i <= 5; i++) { int gx = r.X + (r.Width * i) / 6; g.DrawLine(gridPen, gx, r.Y, gx, r.Bottom); }
                }
                if (vals.Length >= 2)
                {
                    var pts = new PointF[vals.Length];
                    float padTop = 22f, padBot = 6f;
                    float usableH = Math.Max(10f, r.Height - padTop - padBot);
                    for (int i = 0; i < vals.Length; i++)
                    {
                        float px = r.X + (i * (float)(r.Width - 4)) / (vals.Length - 1) + 2f;
                        float py = r.Bottom - padBot - (vals[i] / 100f) * usableH;
                        pts[i] = new PointF(px, py);
                    }
                    using (var area = new GraphicsPath())
                    {
                        area.AddCurve(pts, 0.45f);
                        area.AddLine(pts[pts.Length - 1].X, r.Bottom, pts[0].X, r.Bottom);
                        area.CloseFigure();
                        using (var ab = new LinearGradientBrush(r, Color.FromArgb(65, neon), Color.FromArgb(4, neon), LinearGradientMode.Vertical))
                            g.FillPath(ab, area);
                    }
                    using (var glowPen = new Pen(Color.FromArgb(70, neon), 5.5f) { LineJoin = LineJoin.Round })
                        g.DrawCurve(glowPen, pts, 0.45f);
                    using (var corePen = new Pen(neon, 2.2f) { LineJoin = LineJoin.Round })
                        g.DrawCurve(corePen, pts, 0.45f);
                }
                using (var f = new Font("Consolas", 8.2f, FontStyle.Bold))
                using (var b = new SolidBrush(neon))
                    g.DrawString(caption, f, b, r.X + 8, r.Y + 4);
                g.ResetClip();
                g.DrawPath(bp, gp);
            }
        }
    }

    // --- Custom Neon Scrollbar Host (replaces ugly white Windows scrollbar, never overlaps cards) ---
    public class NeonScrollHost : Panel, IMessageFilter
    {
        private readonly Panel inner;
        private int scrollY = 0;
        private int maxScroll = 0;
        private bool dragging = false;
        private bool hoverThumb = false;
        private int dragOffsetY = 0;
        private RectangleF thumbRect = RectangleF.Empty;
        private const int BarGutter = 18;
        private const int BarWidth = 7;

        public NeonScrollHost(Panel content)
        {
            inner = content;
            inner.AutoScroll = false;
            inner.Dock = DockStyle.None;
            inner.Location = new Point(0, 0);
            Dock = DockStyle.Fill;
            BackColor = content.BackColor;
            Visible = content.Visible;
            inner.Visible = true;
            DoubleBuffered = true;
            Controls.Add(inner);
            Application.AddMessageFilter(this);
            Resize += (s, e) => SyncLayout();
            VisibleChanged += (s, e) => { if (Visible) SyncLayout(); };
            SyncLayout();
        }

        private void SyncLayout()
        {
            if (inner == null || IsDisposed) return;
            int targetW = Math.Max(300, ClientSize.Width - BarGutter);
            int maxBottom = 0;
            foreach (Control c in inner.Controls)
                if (c.Visible && c.Bottom > maxBottom) maxBottom = c.Bottom;
            int contentH = Math.Max(ClientSize.Height, maxBottom + 24);
            inner.Size = new Size(targetW, contentH);
            maxScroll = Math.Max(0, contentH - ClientSize.Height);
            if (scrollY > maxScroll) scrollY = maxScroll;
            if (scrollY < 0) scrollY = 0;
            inner.Top = -scrollY;
            Invalidate();
        }

        private void SetScroll(int val)
        {
            int next = Math.Max(0, Math.Min(maxScroll, val));
            if (next == scrollY) return;
            scrollY = next;
            inner.Top = -scrollY;
            Invalidate();
        }

        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg == 0x020A && Visible && !IsDisposed && maxScroll > 0) // WM_MOUSEWHEEL
            {
                Point pt = PointToClient(Cursor.Position);
                if (ClientRectangle.Contains(pt))
                {
                    // Don't hijack wheel if cursor is over a ComboBox dropdown or ListBox
                    Control hit = GetChildAtPoint(pt, GetChildAtPointSkip.Invisible);
                    if (hit == inner)
                    {
                        Control sub = inner.GetChildAtPoint(inner.PointToClient(Cursor.Position), GetChildAtPointSkip.Invisible);
                        if (sub is ListBox || sub is TextBox) return false;
                    }
                    int delta = (short)((m.WParam.ToInt64() >> 16) & 0xFFFF);
                    SetScroll(scrollY - (delta > 0 ? 54 : -54));
                    return true;
                }
            }
            return false;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (maxScroll > 0 && e.Button == MouseButtons.Left && e.X >= ClientSize.Width - BarGutter)
            {
                if (thumbRect.Contains(e.Location))
                {
                    dragging = true;
                    dragOffsetY = e.Y - (int)thumbRect.Y;
                    Capture = true;
                }
                else
                {
                    float trackH = Math.Max(1f, ClientSize.Height - 16f - thumbRect.Height);
                    float ratio = Math.Max(0f, Math.Min(1f, (e.Y - 8f - thumbRect.Height / 2f) / trackH));
                    SetScroll((int)(ratio * maxScroll));
                }
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (dragging && maxScroll > 0)
            {
                float trackH = Math.Max(1f, ClientSize.Height - 16f - thumbRect.Height);
                float ratio = Math.Max(0f, Math.Min(1f, (e.Y - dragOffsetY - 8f) / trackH));
                SetScroll((int)(ratio * maxScroll));
            }
            else
            {
                bool h = thumbRect.Contains(e.Location);
                if (h != hoverThumb) { hoverThumb = h; Cursor = h ? Cursors.Hand : Cursors.Default; Invalidate(); }
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (dragging) { dragging = false; Capture = false; Invalidate(); }
            base.OnMouseUp(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (hoverThumb && !dragging) { hoverThumb = false; Cursor = Cursors.Default; Invalidate(); }
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (maxScroll <= 0) { thumbRect = RectangleF.Empty; return; }
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int x = ClientSize.Width - BarWidth - 4;
            var track = new RectangleF(x, 8f, BarWidth, Math.Max(20f, ClientSize.Height - 16f));
            using (var tp = GlassCard.CreateRoundPath(track, BarWidth / 2f))
            using (var tb = new SolidBrush(Color.FromArgb(28, 25, 42)))
                g.FillPath(tb, tp);

            float totalH = inner.Height;
            float thumbH = Math.Max(34f, track.Height * (ClientSize.Height / Math.Max(1f, totalH)));
            float thumbY = track.Y + (track.Height - thumbH) * (scrollY / (float)maxScroll);
            thumbRect = new RectangleF(x, thumbY, BarWidth, thumbH);

            Color c1 = (dragging || hoverThumb) ? Color.FromArgb(255, 86, 168) : Color.FromArgb(255, 46, 136);
            Color c2 = (dragging || hoverThumb) ? Color.FromArgb(80, 240, 255) : Color.FromArgb(34, 229, 255);
            using (var hp = GlassCard.CreateRoundPath(thumbRect, BarWidth / 2f))
            using (var br = new LinearGradientBrush(Rectangle.Round(thumbRect), c1, c2, LinearGradientMode.Vertical))
                g.FillPath(br, hp);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { try { Application.RemoveMessageFilter(this); } catch { } }
            base.Dispose(disposing);
        }
    }

    // --- Custom Pill Toggle Switch ---
    public class ToggleSwitch : Control
    {
        private bool isChecked;
        public bool Checked
        {
            get { return isChecked; }
            set { isChecked = value; Invalidate(); }
        }
        public string LabelText { get; set; }

        public ToggleSwitch(string label, bool initial)
        {
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
            LabelText = label;
            isChecked = initial;
            Font = new Font("Segoe UI", 9f, FontStyle.Regular);
            ForeColor = Color.FromArgb(226, 217, 247);
            Size = new Size(215, 26);
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
            BackColor = Color.Transparent;
        }

        protected override void OnClick(EventArgs e)
        {
            Checked = !Checked;
            base.OnClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            var track = new RectangleF(1, 3, 38, 20);
            using (var path = GlassCard.CreateRoundPath(track, 10))
            {
                using (var br = new SolidBrush(isChecked ? Color.FromArgb(255, 46, 147) : Color.FromArgb(46, 33, 72)))
                    g.FillPath(br, path);
            }

            float knobX = isChecked ? 21f : 3.5f;
            using (var kb = new SolidBrush(Color.White))
                g.FillEllipse(kb, knobX, 5.5f, 15f, 15f);

            using (var tb = new SolidBrush(ForeColor))
                g.DrawString(LabelText, Font, tb, 48, 4);
        }
    }

    // --- NVIDIA-style Top-Center F9 Performance HUD Overlay ---
    public class HudOverlayForm : Form
    {
        [DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)] private static extern int nvmlInit_v2();
        [DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)] private static extern int nvmlShutdown();
        [DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)] private static extern int nvmlDeviceGetHandleByIndex_v2(uint index, out IntPtr device);
        [DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)] private static extern int nvmlDeviceGetUtilizationRates(IntPtr device, out NvmlUtilization utilization);
        [DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)] private static extern int nvmlDeviceGetTemperature(IntPtr device, uint sensorType, out uint temp);
        [DllImport("nvml.dll", CallingConvention = CallingConvention.Cdecl)] private static extern int nvmlDeviceGetMemoryInfo(IntPtr device, out NvmlMemory memory);

        [StructLayout(LayoutKind.Sequential)]
        private struct NvmlUtilization { public uint gpu; public uint memory; }

        [StructLayout(LayoutKind.Sequential)]
        private struct NvmlMemory { public ulong total; public ulong free; public ulong used; }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private class MEMORYSTATUSEX
        {
            public uint dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);

        [StructLayout(LayoutKind.Sequential)] private struct POINT_L { public int x, y; }
        [StructLayout(LayoutKind.Sequential)] private struct SIZE_L { public int cx, cy; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)] private struct BLENDFUNCTION { public byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat; }
        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)] private static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref POINT_L pptDst, ref SIZE_L psize, IntPtr hdcSrc, ref POINT_L pptSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);
        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)] private static extern IntPtr GetDC(IntPtr hWnd);
        [DllImport("user32.dll", ExactSpelling = true)] private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)] private static extern IntPtr CreateCompatibleDC(IntPtr hDC);
        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)] private static extern bool DeleteDC(IntPtr hdc);
        [DllImport("gdi32.dll", ExactSpelling = true)] private static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);
        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)] private static extern bool DeleteObject(IntPtr hObject);

        private readonly string baseDir;
        private IntPtr nvmlDev = IntPtr.Zero;
        private bool nvmlReady = false;
        private PerformanceCounter cpuCounter;
        private Timer updateTimer;

        private string fpsText = "--";
        private string frametimeText = "";
        private string gpuUseText = "N/A";
        private string gpuTempText = "";
        private string cpuUseText = "-- %";
        private string cpuTempText = "";
        private string ramText = "-- GB";
        private string vramText = "";

        public string OverlayPosition = "center"; // "left", "center", "right"
        public bool ShowRam = true;
        public bool ShowFrametime = true;
        public bool ShowVram = true;

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x80000 | 0x20 | 0x80 | 0x08000000 | 0x08; // LAYERED | TRANSPARENT | TOOLWINDOW | NOACTIVATE | TOPMOST
                return cp;
            }
        }

        public HudOverlayForm(string nagaBaseDir)
        {
            baseDir = nagaBaseDir;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            Size = new Size(340, 24);
            PositionOverlay();

            try
            {
                if (nvmlInit_v2() == 0 && nvmlDeviceGetHandleByIndex_v2(0, out nvmlDev) == 0)
                    nvmlReady = true;
            }
            catch { }

            try
            {
                cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
                cpuCounter.NextValue();
            }
            catch { }

            updateTimer = new Timer { Interval = 1000 };
            updateTimer.Tick += (s, e) => { if (Visible) UpdateMetrics(); };
            updateTimer.Start();
        }

        public void PositionOverlay()
        {
            var scr = Screen.PrimaryScreen.Bounds;
            int x = (scr.Width - Width) / 2;
            if (OverlayPosition == "left") x = 10;
            else if (OverlayPosition == "right") x = scr.Width - Width - 10;
            Location = new Point(x, 0);
        }

        public void PositionTopCenter() { PositionOverlay(); }

        public void UpdateMetrics()
        {
            // 1. GPU via NVML
            if (nvmlReady)
            {
                try
                {
                    NvmlUtilization u;
                    if (nvmlDeviceGetUtilizationRates(nvmlDev, out u) == 0) gpuUseText = u.gpu + " %";
                    uint t;
                    if (nvmlDeviceGetTemperature(nvmlDev, 0, out t) == 0) gpuTempText = t + "°C";
                    NvmlMemory vm;
                    if (nvmlDeviceGetMemoryInfo(nvmlDev, out vm) == 0 && vm.total > 0)
                    {
                        double uGb = vm.used / (1024.0 * 1024.0 * 1024.0);
                        double tGb = vm.total / (1024.0 * 1024.0 * 1024.0);
                        vramText = uGb.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + "/" + tGb.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " GB";
                    }
                }
                catch { }
            }

            // 2. CPU %
            if (cpuCounter != null)
            {
                try { cpuUseText = Math.Round(cpuCounter.NextValue()) + " %"; } catch { }
            }

            // 3. CPU Temp via LibreHardwareMonitor / OpenHardwareMonitor
            try
            {
                int? cTemp = ReadCpuTempC();
                cpuTempText = cTemp.HasValue ? (cTemp.Value + "°C") : "";
            }
            catch { cpuTempText = ""; }

            // 4. RAM usage (GB)
            try
            {
                var mem = new MEMORYSTATUSEX();
                if (GlobalMemoryStatusEx(mem))
                {
                    double usedGb = (mem.ullTotalPhys - mem.ullAvailPhys) / (1024.0 * 1024.0 * 1024.0);
                    ramText = usedGb.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " GB";
                }
            }
            catch { }

            // 5. OptiScaler FPS (base FPS * live FG multiplier) + Frametime
            fpsText = ReadOptiScalerFps();
            double fpsVal;
            if (double.TryParse(fpsText, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out fpsVal) && fpsVal > 0.5)
                frametimeText = (1000.0 / fpsVal).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " ms";
            else
                frametimeText = "-- ms";

            RecalcSizeAndPosition();
            RenderLayered();
        }

        private List<Tuple<string, string>> BuildSegments()
        {
            var segs = new List<Tuple<string, string>>();
            segs.Add(Tuple.Create("FPS", fpsText));
            if (ShowFrametime) segs.Add(Tuple.Create("FT", frametimeText));
            string gpuVal = string.IsNullOrEmpty(gpuTempText) ? gpuUseText : (gpuUseText + " " + gpuTempText);
            segs.Add(Tuple.Create("GPU", gpuVal));
            string cpuVal = string.IsNullOrEmpty(cpuTempText) ? cpuUseText : (cpuUseText + " " + cpuTempText);
            segs.Add(Tuple.Create("CPU", cpuVal));
            if (ShowVram && !string.IsNullOrEmpty(vramText)) segs.Add(Tuple.Create("VRAM", vramText));
            if (ShowRam) segs.Add(Tuple.Create("RAM", ramText));
            return segs;
        }

        private void RecalcSizeAndPosition()
        {
            var segs = BuildSegments();
            float totalW = 24f;
            using (var bmp = new Bitmap(1, 1))
            using (var g = Graphics.FromImage(bmp))
            using (var fLbl = new Font("Segoe UI", 8.8f, FontStyle.Regular))
            using (var fVal = new Font("Segoe UI", 9.0f, FontStyle.Bold))
            {
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                var sf = StringFormat.GenericTypographic;
                sf.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
                for (int i = 0; i < segs.Count; i++)
                {
                    var s = segs[i];
                    totalW += g.MeasureString(s.Item1, fLbl, 1000, sf).Width + 4f;
                    totalW += g.MeasureString(s.Item2, fVal, 1000, sf).Width;
                    if (i < segs.Count - 1) totalW += 16f;
                }
            }
            int targetW = Math.Max(160, (int)Math.Ceiling(totalW));
            if (Width != targetW || Height != 24) Size = new Size(targetW, 24);
            PositionOverlay();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            UpdateMetrics();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (Visible) UpdateMetrics();
        }

        private void RenderLayered()
        {
            if (!IsHandleCreated || IsDisposed || Width <= 0 || Height <= 0) return;
            using (var bmp = new Bitmap(Width, Height, System.Drawing.Imaging.PixelFormat.Format32bppPArgb))
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                g.Clear(Color.Transparent);

                var rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
                using (var path = GlassCard.CreateRoundPath(rect, 7f))
                {
                    // ~20% opacity dark translucent pill background
                    using (var bg = new SolidBrush(Color.FromArgb(52, 10, 12, 18)))
                        g.FillPath(bg, path);
                    using (var pen = new Pen(Color.FromArgb(65, 220, 225, 240), 1f))
                        g.DrawPath(pen, path);
                }

                var segs = BuildSegments();
                using (var fLbl = new Font("Segoe UI", 8.8f, FontStyle.Regular))
                using (var fVal = new Font("Segoe UI", 9.0f, FontStyle.Bold))
                using (var bShd = new SolidBrush(Color.FromArgb(180, 0, 0, 0)))
                using (var bLbl = new SolidBrush(Color.FromArgb(225, 200, 206, 218)))
                using (var bVal = new SolidBrush(Color.FromArgb(255, 255, 255, 255)))
                using (var sepPen = new Pen(Color.FromArgb(110, 200, 206, 220), 1f))
                {
                    var sf = StringFormat.GenericTypographic;
                    sf.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
                    float x = 12f;
                    float yLbl = 4.2f;
                    float yVal = 4.0f;
                    for (int i = 0; i < segs.Count; i++)
                    {
                        var s = segs[i];
                        g.DrawString(s.Item1, fLbl, bShd, x + 1f, yLbl + 1f, sf);
                        g.DrawString(s.Item1, fLbl, bLbl, x, yLbl, sf);
                        x += g.MeasureString(s.Item1, fLbl, 1000, sf).Width + 4f;

                        g.DrawString(s.Item2, fVal, bShd, x + 1f, yVal + 1f, sf);
                        g.DrawString(s.Item2, fVal, bVal, x, yVal, sf);
                        x += g.MeasureString(s.Item2, fVal, 1000, sf).Width;

                        if (i < segs.Count - 1)
                        {
                            float sx = x + 8f;
                            g.DrawLine(sepPen, sx, 6f, sx, Height - 6f);
                            x += 16f;
                        }
                    }
                }

                IntPtr screenDc = GetDC(IntPtr.Zero);
                IntPtr memDc = CreateCompatibleDC(screenDc);
                IntPtr hBitmap = IntPtr.Zero;
                IntPtr oldBitmap = IntPtr.Zero;
                try
                {
                    hBitmap = bmp.GetHbitmap(Color.FromArgb(0));
                    oldBitmap = SelectObject(memDc, hBitmap);
                    var size = new SIZE_L { cx = bmp.Width, cy = bmp.Height };
                    var ptSrc = new POINT_L { x = 0, y = 0 };
                    var ptDst = new POINT_L { x = Left, y = Top };
                    var blend = new BLENDFUNCTION { BlendOp = 0, BlendFlags = 0, SourceConstantAlpha = 255, AlphaFormat = 1 };
                    UpdateLayeredWindow(Handle, screenDc, ref ptDst, ref size, memDc, ref ptSrc, 0, ref blend, 2);
                }
                finally
                {
                    if (oldBitmap != IntPtr.Zero) SelectObject(memDc, oldBitmap);
                    if (hBitmap != IntPtr.Zero) DeleteObject(hBitmap);
                    DeleteDC(memDc);
                    ReleaseDC(IntPtr.Zero, screenDc);
                }
            }
        }

        private string lastOptiFps = "--";
        private DateTime lastOptiFpsAt = DateTime.MinValue;

        private string ReadOptiScalerFps()
        {
            // 1. Live OptiScaler / RTXMFG output FPS from engine\RTXMFG-Universal.status.json (updated every 1s via heartbeat)
            try
            {
                string stPath = Path.Combine(baseDir, "engine", "RTXMFG-Universal.status.json");
                if (File.Exists(stPath) && (DateTime.Now - File.GetLastWriteTime(stPath)).TotalSeconds < 15)
                {
                    string json;
                    using (var fs = new FileStream(stPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (var sr = new StreamReader(fs))
                        json = sr.ReadToEnd();
                    var mDlss = Regex.Match(json, @"""dlssFpsMilli""\s*:\s*(\d+)");
                    var mXe   = Regex.Match(json, @"""xemfgOutputFpsMilli""\s*:\s*(\d+)");
                    var mOut  = Regex.Match(json, @"""outputFpsMilli""\s*:\s*(\d+)");
                    int dlss = mDlss.Success ? int.Parse(mDlss.Groups[1].Value) : 0;
                    int xe   = mXe.Success ? int.Parse(mXe.Groups[1].Value) : 0;
                    int outF = mOut.Success ? int.Parse(mOut.Groups[1].Value) : 0;
                    int best = dlss > 0 ? dlss : (xe > 0 ? xe : outF);
                    if (best > 0)
                    {
                        lastOptiFps = Math.Round(best / 1000.0).ToString();
                        lastOptiFpsAt = DateTime.Now;
                        return lastOptiFps;
                    }
                }
            }
            catch { }

            // 1b. Live XeFG output FPS from latest engine\RTXMFG-naga-*.log ("flip_queue_stats" -> "interval_ms")
            try
            {
                string engDir = Path.Combine(baseDir, "engine");
                if (Directory.Exists(engDir))
                {
                    FileInfo newest = null;
                    foreach (var f in Directory.GetFiles(engDir, "RTXMFG-naga-*.log"))
                    {
                        if (f.EndsWith(".previous.log", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".previous2.log", StringComparison.OrdinalIgnoreCase)) continue;
                        var fi = new FileInfo(f);
                        if (newest == null || fi.LastWriteTime > newest.LastWriteTime) newest = fi;
                    }
                    if (newest != null && (DateTime.Now - newest.LastWriteTime).TotalSeconds < 15)
                    {
                        using (var fs = new FileStream(newest.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                        {
                            if (fs.Length > 32768) fs.Seek(-32768, SeekOrigin.End);
                            using (var sr = new StreamReader(fs))
                            {
                                string tail = sr.ReadToEnd();
                                var ms = Regex.Matches(tail, @"""stage""\s*:\s*""flip_queue_stats""[^\}\r\n]*""interval_ms""\s*:\s*(\d+(?:\.\d+)?)");
                                if (ms.Count > 0)
                                {
                                    double iv;
                                    if (double.TryParse(ms[ms.Count - 1].Groups[1].Value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out iv) && iv > 1.0 && iv < 500.0)
                                    {
                                        lastOptiFps = Math.Round(1000.0 / iv).ToString();
                                        lastOptiFpsAt = DateTime.Now;
                                        return lastOptiFps;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch { }

            // 2. Keep last valid OptiScaler FPS briefly so it never flickers down to raw base FPS
            if (lastOptiFps != "--" && (DateTime.Now - lastOptiFpsAt).TotalSeconds < 8)
                return lastOptiFps;

            // 3. Fallback: OptiScaler.log FG multiplier * play.log base FPS (only if game is running)
            if (Process.GetProcessesByName("naga").Length == 0) return "--";

            double baseFps = 0;
            foreach (var name in new[] { "play.log.err", "play.log" })
            {
                try
                {
                    string logPath = Path.Combine(baseDir, "logs", name);
                    if (File.Exists(logPath) && (DateTime.Now - File.GetLastWriteTime(logPath)).TotalSeconds < 20)
                    {
                        using (var fs = new FileStream(logPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                        {
                            if (fs.Length > 32768) fs.Seek(-32768, SeekOrigin.End);
                            using (var sr = new StreamReader(fs))
                            {
                                string tail = sr.ReadToEnd();
                                var matches = Regex.Matches(tail, @"larp_gpu::host:\s+(\d+(?:\.\d+)?)\s+fps");
                                if (matches.Count > 0)
                                {
                                    double.TryParse(matches[matches.Count - 1].Groups[1].Value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out baseFps);
                                    if (baseFps > 0) break;
                                }
                            }
                        }
                    }
                }
                catch { }
            }

            if (baseFps <= 0) return "--";

            int mult = 1;
            bool foundLogState = false;
            try
            {
                string optiLog = Path.Combine(baseDir, "engine", "OptiScaler.log");
                if (File.Exists(optiLog) && (DateTime.Now - File.GetLastWriteTime(optiLog)).TotalSeconds < 60)
                {
                    using (var fs = new FileStream(optiLog, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        if (fs.Length > 65536) fs.Seek(-65536, SeekOrigin.End);
                        using (var sr = new StreamReader(fs))
                        {
                            string tail = sr.ReadToEnd();
                            var mList = Regex.Matches(tail, @"interpolation state changed from \w+ to (enabled|disabled) \(mode=[^,]+,\s*numFramesToGenerate=(\d+)");
                            if (mList.Count > 0)
                            {
                                foundLogState = true;
                                var last = mList[mList.Count - 1];
                                if (last.Groups[1].Value == "enabled")
                                {
                                    int gen = int.Parse(last.Groups[2].Value);
                                    if (gen > 0) mult = gen + 1;
                                }
                            }
                        }
                    }
                }
            }
            catch { }

            if (!foundLogState)
            {
                try
                {
                    string optiIni = Path.Combine(baseDir, "engine", "OptiScaler.ini");
                    if (File.Exists(optiIni))
                    {
                        string iniTxt = File.ReadAllText(optiIni);
                        if (Regex.IsMatch(iniTxt, @"(?im)^\s*Enabled\s*=\s*true"))
                        {
                            var mIc = Regex.Match(iniTxt, @"(?im)^\s*InterpolationCount\s*=\s*(\d+)");
                            int ic = mIc.Success ? int.Parse(mIc.Groups[1].Value) : 1;
                            if (ic > 0) mult = ic + 1;
                        }
                    }
                }
                catch { }
            }

            return Math.Round(baseFps * mult).ToString();
        }

        private static int? ReadCpuTempC()
        {
            // 1. MSI Afterburner Shared Memory (MAHMSharedMemory) — fast & works on AMD Ryzen / Intel without extra tools
            try
            {
                using (var mmf = MemoryMappedFile.OpenExisting("MAHMSharedMemory", MemoryMappedFileRights.Read))
                using (var acc = mmf.CreateViewAccessor(0, 0, MemoryMappedFileAccess.Read))
                {
                    uint sig = acc.ReadUInt32(0);
                    if (sig == 0x4D41484D) // 'MAHM'
                    {
                        uint hdrSz = acc.ReadUInt32(8);
                        uint numEntries = acc.ReadUInt32(12);
                        uint entrySz = acc.ReadUInt32(16);
                        int? fallback = null;
                        for (uint i = 0; i < numEntries && i < 256; i++)
                        {
                            long off = hdrSz + (long)i * entrySz;
                            byte[] nb = new byte[260];
                            acc.ReadArray(off, nb, 0, 260);
                            int z = Array.IndexOf(nb, (byte)0);
                            string name = Encoding.ASCII.GetString(nb, 0, z >= 0 ? z : 260);
                            if (name.IndexOf("CPU", StringComparison.OrdinalIgnoreCase) < 0 ||
                                name.IndexOf("temp", StringComparison.OrdinalIgnoreCase) < 0)
                                continue;
                            float val = acc.ReadSingle(off + 1300);
                            int c = (int)Math.Round(val);
                            if (c <= 15 || c >= 115) continue;
                            if (name.Equals("CPU temperature", StringComparison.OrdinalIgnoreCase) ||
                                name.IndexOf("Package", StringComparison.OrdinalIgnoreCase) >= 0)
                                return c;
                            if (!fallback.HasValue) fallback = c;
                        }
                        if (fallback.HasValue) return fallback;
                    }
                }
            }
            catch { }

            // 2. LibreHardwareMonitor / OpenHardwareMonitor WMI
            foreach (var ns in new[] { @"root\LibreHardwareMonitor", @"root\OpenHardwareMonitor" })
            {
                try
                {
                    using (var searcher = new ManagementObjectSearcher(ns, "SELECT Name, Parent, Value FROM Sensor WHERE SensorType='Temperature'"))
                    {
                        int? fallbackCpu = null;
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            string name = (obj["Name"] ?? "").ToString();
                            string parent = (obj["Parent"] ?? "").ToString();
                            if (parent.IndexOf("cpu", StringComparison.OrdinalIgnoreCase) < 0 &&
                                name.IndexOf("CPU", StringComparison.OrdinalIgnoreCase) < 0)
                                continue;

                            int c = (int)Math.Round(Convert.ToDouble(obj["Value"]));
                            if (c <= 15 || c >= 115) continue;

                            if (name.IndexOf("Package", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                name.IndexOf("Tctl", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                name.IndexOf("Core Average", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                name.IndexOf("Core Max", StringComparison.OrdinalIgnoreCase) >= 0)
                                return c;

                            if (!fallbackCpu.HasValue) fallbackCpu = c;
                        }
                        if (fallbackCpu.HasValue) return fallbackCpu;
                    }
                }
                catch { }
            }
            return null;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // Rendered via UpdateLayeredWindow in RenderLayered()
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (updateTimer != null) updateTimer.Dispose();
                if (cpuCounter != null) cpuCounter.Dispose();
                if (nvmlReady) { try { nvmlShutdown(); } catch { } nvmlReady = false; }
            }
            base.Dispose(disposing);
        }
    }

    public class MainForm : Form
    {
        private static readonly Color BgDark    = Color.FromArgb(13, 12, 20);
        private static readonly Color BgSidebar = Color.FromArgb(22, 20, 31);
        private static readonly Color BgInput   = Color.FromArgb(26, 24, 38);
        private static readonly Color BorderCol = Color.FromArgb(48, 44, 66);
        private static readonly Color Accent    = Color.FromArgb(255, 46, 136);
        private static readonly Color Accent2   = Color.FromArgb(34, 229, 255);
        private static readonly Color Danger    = Color.FromArgb(255, 95, 86);
        private static readonly Color WarnCol   = Color.FromArgb(255, 189, 46);
        private static readonly Color TextMain  = Color.FromArgb(236, 234, 248);
        private static readonly Color TextMuted = Color.FromArgb(164, 158, 190);
        private Image imgLogo, imgCapa;

        private readonly string baseDir;
        private readonly string engineDir;
        private readonly string binDir;
        private readonly string logsDir;
        private readonly string dataDir;
        private readonly string modsDir;

        // Win32 for drag + renaming game window title
        [DllImport("user32.dll")] private static extern bool ReleaseCapture();
        [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern bool SetWindowText(IntPtr hWnd, string lpString);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);
        [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);
        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
        [DllImport("user32.dll")] private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);
        [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
        [DllImport("user32.dll")] private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        [DllImport("user32.dll")] private static extern short VkKeyScan(char ch);
        [DllImport("psapi.dll")] private static extern bool EmptyWorkingSet(IntPtr hwProc);
        [DllImport("ntdll.dll")] private static extern int NtSetSystemInformation(int infoClass, ref int info, int length);
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private struct MEMORYSTATUSEX_M
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
        }
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX_M lpBuffer);
        [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private const string CurrentVersion = "1.3.0";
        private const string ReleasesApiUrl = "https://gitlab.com/api/v4/projects/luiisoliiver69%2Fnaga-launcher/releases";
        private const string GitLabReleasesApiUrl = "https://gitlab.com/api/v4/projects/luiisoliiver69%2Fnaga-launcher/releases";
        private const string ReleasesPageUrl = "https://gitlab.com/luiisoliiver69/naga-launcher/-/releases";
        private GlowButton btnUpdateBadge;
        private string pendingUpdateTag = "";
        private string pendingUpdatePageUrl = ReleasesPageUrl;
        private string pendingUpdateZipUrl = "";
        private bool isUpdating = false;

        private const int HOTKEY_SLASH_NUM = 0x5101;
        private const int HOTKEY_SLASH_MAIN = 0x5102;
        private HudOverlayForm hudOverlay;
        private ToggleSwitch swHudF9;
        private bool overlayWanted = true;
        private bool wasNagaRunning = false;
        private bool slashHotkeysRegistered = false;
        private ToggleSwitch swOptiMode, swAnrMode, swDiscordRpc;
        private ComboBox cmbOverlayPos;
        private ToggleSwitch swOverlayRam, swOverlayFt, swOverlayVram;

        // Auto-Limpeza de RAM
        private ToggleSwitch swRamClean;
        private ComboBox cmbRamThreshold, cmbRamInterval;
        private Label lblRamCleanStatus;
        private bool ramCleanEnabled = true;
        private int ramCleanThreshold = 80;    // 80, 90 ou 0 (desligado)
        private int ramCleanIntervalMin = 30;  // 30, 60 ou 0 (desligado)
        private DateTime lastRamCleanAt = DateTime.Now;
        private DateTime lastRamThresholdAt = DateTime.MinValue;
        private bool ramCleaningNow = false;
        private string lastRamCleanSummary = "Aguardando...";

        private Panel contentPanel;
        private Panel pageHome, pagePerf, pageMods, pageConfig, pageTools, pageLogs;
        private MacNavButton navHome, navPerf, navMods, navConfig, navTools, navLogs;
        private Label lblStatusDot, lblStatusText;

        // Desempenho (Perfis GPU + Upscaler/FG + Limitador VRAM + Auto-RAM + Gráfico Ao Vivo + Meu Perfil)
        private ComboBox cmbQuickUpscaler, cmbQuickFg, cmbVramLimit;
        private GlowButton btnVram80, btnVram90, btnVram95, btnVramOff;
        private NeonDualChart livePerfChart;
        private Label lblPerfSummary, lblVramLimitInfo, lblMyProfileDetails;
        private Label lblActiveProfileVal, lblActiveVramVal, lblActiveOptiVal;
        private GlowButton btnProfSave, btnProfApply, btnProfReplace, btnProfDelete;

        // Mods & Saves
        private ListBox lstMods, lstBackups;
        private Label lblSaveStatus;

        // Controles (bindings.ini)
        private TrackBar trkSens, trkAimSens;
        private Label lblSensVal, lblAimSensVal;
        private TextBox txtKeyHorn, txtKeyHeadlights, txtKeyAirUp, txtKeyAirDown;

        // Home
        private Label lblGameStatus, lblStatFps, lblStatBudget, lblStatOpti;
        private ToggleSwitch swLeve, swSkipIntro, swSeriesS;
        private GlowButton btnPlay, btnStop, btnCompile;
        private TextBox txtHomeLog;
        private bool isCompiling = false;

        // Config
        private TextBox txtGamePath, txtStreamBudget, txtDynLod;
        private ComboBox cmbFrameRate, cmbVoxelGrid, cmbCardPreset;

        // Logs
        private ComboBox cmbLogSource;
        private TextBox txtFullLog;

        private Process launchProc;
        private Timer statusTimer;
        private long lastLogLen = -1;
        private bool pulseState = false;

        public MainForm()
        {
            baseDir   = AppDomain.CurrentDomain.BaseDirectory.TrimEnd('\\');
            engineDir = Path.Combine(baseDir, "engine");
            binDir    = Path.Combine(baseDir, "bin");
            logsDir   = Path.Combine(baseDir, "logs");
            dataDir   = Path.Combine(baseDir, "data");
            modsDir   = Path.Combine(baseDir, "mods");

            Text = "Naga Launcher";
            AutoScaleMode = AutoScaleMode.None;
            Size = new Size(1020, 725);
            MinimumSize = new Size(940, 660);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = BgDark;
            ForeColor = TextMain;
            DoubleBuffered = true;
            try { int pref = 2; DwmSetWindowAttribute(Handle, 33, ref pref, sizeof(int)); } catch { }

            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            try { string lp = Path.Combine(baseDir, "launcher", "Naga-Logo.png"); if (File.Exists(lp)) imgLogo = Image.FromFile(lp); } catch { }
            try { string cp = Path.Combine(baseDir, "launcher", "Capa.jpg"); if (File.Exists(cp)) imgCapa = Image.FromFile(cp); } catch { }

            BuildUI();
            LoadAllSettings();
            ShowPage("home");

            statusTimer = new Timer { Interval = 1000 };
            statusTimer.Tick += (s, e) => RefreshLiveState();
            statusTimer.Start();

            hudOverlay = new HudOverlayForm(baseDir);
            LoadOverlayPrefs();

            RefreshLiveState();
            CheckStartupConflicts();
            CheckForUpdatesAsync(false);
        }

        private void SyncSlashHotkeys(bool enable)
        {
            if (enable == slashHotkeysRegistered) return;
            if (enable)
            {
                try { RegisterHotKey(Handle, HOTKEY_SLASH_NUM, 0, 0x6F); } catch { }
                try
                {
                    short slashScan = VkKeyScan('/');
                    if (slashScan != -1)
                    {
                        uint vk = (uint)(slashScan & 0xFF);
                        uint st = (uint)((slashScan >> 8) & 0xFF);
                        uint mods = 0;
                        if ((st & 1) != 0) mods |= 0x0004;
                        if ((st & 2) != 0) mods |= 0x0002;
                        if ((st & 4) != 0) mods |= 0x0001;
                        if (vk != 0x6F) RegisterHotKey(Handle, HOTKEY_SLASH_MAIN, mods, vk);
                    }
                }
                catch { }
                slashHotkeysRegistered = true;
            }
            else
            {
                try { UnregisterHotKey(Handle, HOTKEY_SLASH_NUM); } catch { }
                try { UnregisterHotKey(Handle, HOTKEY_SLASH_MAIN); } catch { }
                slashHotkeysRegistered = false;
            }
        }

        private bool IsNagaForeground()
        {
            try
            {
                IntPtr fg = GetForegroundWindow();
                if (fg == IntPtr.Zero) return false;
                uint pid;
                GetWindowThreadProcessId(fg, out pid);
                if (pid == 0) return false;
                using (var p = Process.GetProcessById((int)pid))
                    return p.ProcessName.Equals("naga", StringComparison.OrdinalIgnoreCase);
            }
            catch { return false; }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0312 && (m.WParam.ToInt32() == HOTKEY_SLASH_NUM || m.WParam.ToInt32() == HOTKEY_SLASH_MAIN))
            {
                ToggleHudOverlay();
                return;
            }
            base.WndProc(ref m);
        }

        private void ToggleHudOverlay()
        {
            if (!IsNagaForeground()) return;
            if (hudOverlay == null || hudOverlay.IsDisposed) hudOverlay = new HudOverlayForm(baseDir);
            overlayWanted = !overlayWanted;
            if (swHudF9 != null) swHudF9.Checked = overlayWanted;
            if (overlayWanted)
            {
                hudOverlay.Show();
                hudOverlay.UpdateMetrics();
            }
            else
            {
                hudOverlay.Hide();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            try { UnregisterHotKey(Handle, HOTKEY_SLASH_NUM); } catch { }
            try { UnregisterHotKey(Handle, HOTKEY_SLASH_MAIN); } catch { }
            if (hudOverlay != null && !hudOverlay.IsDisposed) { hudOverlay.Close(); hudOverlay.Dispose(); }
            base.OnFormClosing(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var pen = new Pen(Color.FromArgb(40, 56, 72), 1))
                e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        }

        private void BuildUI()
        {
            // macOS-Style Top Title Bar
            var topBar = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.FromArgb(28, 25, 38) };
            topBar.MouseDown += DragWindow;
            topBar.DoubleClick += (s, e) => WindowState = WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized;
            topBar.Paint += (s, e) =>
            {
                using (var pen = new Pen(BorderCol, 1))
                    e.Graphics.DrawLine(pen, 0, topBar.Height - 1, topBar.Width, topBar.Height - 1);
            };

            // macOS Traffic-Light Buttons (Close, Minimize, Maximize)
            var dotClose = new MacDotButton(Color.FromArgb(255, 95, 86), "×") { Location = new Point(14, 12) };
            dotClose.Click += (s, e) => Close();
            var dotMin = new MacDotButton(Color.FromArgb(255, 189, 46), "–") { Location = new Point(36, 12) };
            dotMin.Click += (s, e) => WindowState = FormWindowState.Minimized;
            var dotMax = new MacDotButton(Color.FromArgb(39, 201, 63), "+") { Location = new Point(58, 12) };
            dotMax.Click += (s, e) => WindowState = WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized;

            var lblTitle = new Label
            {
                Text = "NAGA LAUNCHER  •  v" + CurrentVersion + "  •  GTA VI EDITION",
                Font = new Font("Segoe UI", 8.6f, FontStyle.Bold),
                ForeColor = Color.FromArgb(156, 150, 182),
                AutoSize = true,
                Location = new Point(92, 11),
                BackColor = Color.Transparent
            };
            lblTitle.MouseDown += DragWindow;

            btnUpdateBadge = new GlowButton
            {
                Text = "⬆ Nova Versão",
                Size = new Size(138, 24),
                Dock = DockStyle.Right,
                Radius = 7,
                ColorA = WarnCol,
                ColorB = Accent,
                ForeColor = Color.FromArgb(14, 10, 24),
                Font = new Font("Segoe UI", 8.0f, FontStyle.Bold),
                Visible = false
            };
            btnUpdateBadge.Click += (s, e) => PromptOrInstallUpdate();
            var updWrap = new Panel { Dock = DockStyle.Right, Width = 152, Padding = new Padding(0, 7, 14, 7), BackColor = Color.Transparent };
            updWrap.Controls.Add(btnUpdateBadge);

            topBar.Controls.AddRange(new Control[] { dotClose, dotMin, dotMax, lblTitle, updWrap });

            // Left Sidebar
            var sidebar = new Panel { Dock = DockStyle.Left, Width = 216, BackColor = BgSidebar };
            sidebar.Paint += (s, e) =>
            {
                using (var pen = new Pen(BorderCol, 1))
                    e.Graphics.DrawLine(pen, sidebar.Width - 1, 0, sidebar.Width - 1, sidebar.Height);
            };

            var emblem = new Panel { Location = new Point(18, 18), Size = new Size(178, 108), BackColor = Color.Transparent };
            emblem.Paint += DrawBigEmblem;
            sidebar.Controls.Add(emblem);

            navHome   = CreateNavBtn("⌂   Início", 138, "home");
            navPerf   = CreateNavBtn("⚡   Desempenho", 184, "perf");
            navMods   = CreateNavBtn("❖   Mods & Saves", 230, "mods");
            navConfig = CreateNavBtn("⚙   Configurações", 276, "config");
            navTools  = CreateNavBtn("◈   Ferramentas", 322, "tools");
            navLogs   = CreateNavBtn("≡   Logs ao Vivo", 368, "logs");
            sidebar.Controls.AddRange(new Control[] { navHome, navPerf, navMods, navConfig, navTools, navLogs });

            // Bottom Status Card
            var statusCard = new GlassCard
            {
                Location = new Point(14, 535),
                Size = new Size(186, 68),
                Radius = 10,
                AccentTopLine = Accent,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };

            lblStatusDot = new Label { Text = "●", Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = Accent, Location = new Point(12, 12), AutoSize = true, BackColor = Color.Transparent };
            lblStatusText = new Label { Text = "Pronto", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = TextMain, Location = new Point(32, 13), AutoSize = true, BackColor = Color.Transparent };
            var lblHint = new Label { Text = "F10: Motor • /: HUD • INS: Opti", Font = new Font("Segoe UI", 7.4f), ForeColor = TextMuted, Location = new Point(10, 40), AutoSize = true, BackColor = Color.Transparent };
            statusCard.Controls.AddRange(new Control[] { lblStatusDot, lblStatusText, lblHint });
            sidebar.Controls.Add(statusCard);

            var lblCreditSide = new Label
            {
                Text = "N A G A  •  Dev Oficial",
                Font = new Font("Segoe UI", 7.6f, FontStyle.Bold),
                ForeColor = Color.FromArgb(95, 115, 130),
                Location = new Point(16, 610),
                AutoSize = true,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            sidebar.Controls.Add(lblCreditSide);

            // Content
            contentPanel = new Panel { Dock = DockStyle.Fill, BackColor = BgDark, Padding = new Padding(26, 20, 26, 20) };

            BuildHomePage();
            BuildPerfPage();
            BuildModsSavesPage();
            BuildConfigPage();
            BuildToolsPage();
            BuildLogsPage();
            pagePerf   = new NeonScrollHost(pagePerf);
            pageMods   = new NeonScrollHost(pageMods);
            pageConfig = new NeonScrollHost(pageConfig);
            pageTools  = new NeonScrollHost(pageTools);
            contentPanel.Controls.AddRange(new Control[] { pageHome, pagePerf, pageMods, pageConfig, pageTools, pageLogs });

            Controls.Add(contentPanel);
            Controls.Add(sidebar);
            Controls.Add(topBar);
            topBar.BringToFront();
            contentPanel.BringToFront();
        }

        private void BuildHomePage()
        {
            pageHome = new Panel { Dock = DockStyle.Fill, BackColor = BgDark };

            // Top container docked Top so logCard fills remaining space cleanly with ZERO clipping
            var topSection = new Panel { Dock = DockStyle.Top, Height = 414, BackColor = BgDark };

            // Gorgeous Hero Banner Card
            var hero = new Panel
            {
                Dock = DockStyle.Top,
                Height = 165,
                BackColor = Color.Transparent
            };
            hero.Paint += DrawHeroBanner;

            lblGameStatus = new Label
            {
                Text = "Verificando executável do jogo...",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = Color.FromArgb(190, 245, 220),
                BackColor = Color.Transparent,
                Location = new Point(24, 90),
                Size = new Size(680, 22)
            };

            btnPlay = new GlowButton
            {
                Text = "▶  INICIAR N A G A",
                Location = new Point(24, 116),
                Size = new Size(195, 38),
                Radius = 9,
                ColorA = Accent,
                ColorB = Accent2,
                ForeColor = Color.FromArgb(6, 18, 14)
            };
            btnPlay.Click += (s, e) => LaunchGame();

            btnStop = new GlowButton
            {
                Text = "■  PARAR",
                Location = new Point(229, 116),
                Size = new Size(110, 38),
                Radius = 9,
                ColorA = Danger,
                ColorB = Color.FromArgb(200, 42, 62),
                ForeColor = Color.White,
                Enabled = false
            };
            btnStop.Click += (s, e) => StopGame();

            btnCompile = new GlowButton
            {
                Text = "⚡ Compilar Shaders",
                Location = new Point(349, 116),
                Size = new Size(165, 38),
                Radius = 9,
                ColorA = Color.FromArgb(22, 44, 52),
                ColorB = Color.FromArgb(16, 32, 40),
                BorderCol = Color.FromArgb(0, 185, 130),
                ForeColor = Color.FromArgb(180, 255, 225)
            };
            btnCompile.Click += (s, e) => CompileShadersOffline();

            var btnPick = new GlowButton
            {
                Text = "Escolher Jogo...",
                Location = new Point(524, 116),
                Size = new Size(135, 38),
                Radius = 9,
                ColorA = Color.FromArgb(24, 34, 44),
                ColorB = Color.FromArgb(18, 26, 34),
                BorderCol = Color.FromArgb(48, 66, 82),
                ForeColor = TextMain
            };
            btnPick.Click += (s, e) => PickGameExecutable();

            hero.Controls.AddRange(new Control[] { lblGameStatus, btnPlay, btnStop, btnCompile, btnPick });

            // 3 Stat Cards Row
            var statsRow = new Panel { Dock = DockStyle.Top, Height = 78, Padding = new Padding(0, 10, 0, 0), BackColor = BgDark };
            var cFps    = CreateStatCard("FPS ALVO", "60 FPS", 0, 10, 240, out lblStatFps);
            var cBudget = CreateStatCard("STREAM BUDGET", "1100 MB", 256, 10, 240, out lblStatBudget);
            var cOpti   = CreateStatCard("MODO FG", "OptiScaler (DLSS)", 512, 10, 240, out lblStatOpti);
            statsRow.Controls.AddRange(new Control[] { cFps, cBudget, cOpti });

            // Quick Toggles Card
            var togglesWrap = new Panel { Dock = DockStyle.Top, Height = 56, Padding = new Padding(0, 8, 0, 0), BackColor = BgDark };
            var togglesCard = new GlassCard { Dock = DockStyle.Fill, Radius = 10 };
            swLeve      = new ToggleSwitch("Modo Leve", false)   { Location = new Point(16, 11), Width = 148 };
            swSkipIntro = new ToggleSwitch("Pular Intro", true)  { Location = new Point(178, 11), Width = 148 };
            swSeriesS   = new ToggleSwitch("Series S", true)     { Location = new Point(340, 11), Width = 135 };
            swHudF9     = new ToggleSwitch("Overlay HUD (/)", true) { Location = new Point(495, 11), Width = 190 };
            swHudF9.Click += (s, e) =>
            {
                overlayWanted = swHudF9.Checked;
                if (overlayWanted && IsNagaForeground()) { hudOverlay.Show(); hudOverlay.UpdateMetrics(); }
                else if (hudOverlay != null && !hudOverlay.IsDisposed) { hudOverlay.Hide(); }
            };
            togglesCard.Controls.AddRange(new Control[] { swLeve, swSkipIntro, swSeriesS, swHudF9 });
            togglesWrap.Controls.Add(togglesCard);

            // Modes & Integrations Card (OptiScaler <-> ANR FG + Discord RPC)
            var modesWrap = new Panel { Dock = DockStyle.Top, Height = 56, Padding = new Padding(0, 8, 0, 0), BackColor = BgDark };
            var modesCard = new GlassCard { Dock = DockStyle.Fill, Radius = 10 };
            swOptiMode   = new ToggleSwitch("OptiScaler (DLSS)", true) { Location = new Point(16, 11), Width = 215 };
            swAnrMode    = new ToggleSwitch("ANR FG (2x)", false)      { Location = new Point(250, 11), Width = 180 };
            swDiscordRpc = new ToggleSwitch("Discord RPC", true)       { Location = new Point(455, 11), Width = 185 };
            swOptiMode.Click += (s, e) => SwitchFgMode("optiscaler");
            swAnrMode.Click  += (s, e) => SwitchFgMode("anr");
            swDiscordRpc.Click += (s, e) => ToggleDiscordRpc();
            modesCard.Controls.AddRange(new Control[] { swOptiMode, swAnrMode, swDiscordRpc });
            modesWrap.Controls.Add(modesCard);

            // Prominent PIX Support Card — AT THE VERY TOP ABOVE EVERYTHING
            var pixWrap = new Panel { Dock = DockStyle.Top, Height = 56, Padding = new Padding(0, 0, 0, 8), BackColor = BgDark };
            var pixCard = new GlassCard
            {
                Dock = DockStyle.Fill,
                Radius = 10,
                FillTop = Color.FromArgb(44, 18, 52),
                FillBottom = Color.FromArgb(24, 13, 38),
                BorderColor = Color.FromArgb(255, 46, 147),
                AccentTopLine = WarnCol
            };
            var lblPixTag = new Label
            {
                Text = "★  APOIE O PROJETO N A G A",
                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                ForeColor = WarnCol,
                BackColor = Color.Transparent,
                Location = new Point(14, 6),
                AutoSize = true
            };
            var lblPixKey = new Label
            {
                Text = "Ajude a manter o projeto vivo via PIX:  contato.luisbatista@gmail.com",
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                ForeColor = TextMain,
                BackColor = Color.Transparent,
                Location = new Point(14, 23),
                AutoSize = true
            };
            var btnCopyPix = new GlowButton
            {
                Text = "Copiar PIX",
                Size = new Size(116, 30),
                Radius = 7,
                ColorA = Accent,
                ColorB = Color.FromArgb(255, 130, 70),
                ForeColor = Color.White,
                Dock = DockStyle.Right
            };
            var pixBtnWrap = new Panel { Dock = DockStyle.Right, Width = 128, Padding = new Padding(0, 9, 12, 9), BackColor = Color.Transparent };
            pixBtnWrap.Controls.Add(btnCopyPix);
            btnCopyPix.Click += (s, e) =>
            {
                Clipboard.SetText("contato.luisbatista@gmail.com");
                btnCopyPix.Text = "✓ Copiado!";
                btnCopyPix.Invalidate();
            };
            pixCard.Controls.AddRange(new Control[] { lblPixTag, lblPixKey, pixBtnWrap });
            pixWrap.Controls.Add(pixCard);

            // DockStyle.Top stacks from bottom to top -> last added (pixWrap) appears ABOVE EVERYTHING!
            topSection.Controls.Add(modesWrap);
            topSection.Controls.Add(togglesWrap);
            topSection.Controls.Add(statsRow);
            topSection.Controls.Add(hero);
            topSection.Controls.Add(pixWrap);

            // Live Log Card — Dock Fill guarantees ZERO right/bottom clipping!
            var logWrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 6, 0, 0), BackColor = BgDark };
            var logCard = new GlassCard
            {
                Dock = DockStyle.Fill,
                Radius = 12,
                Padding = new Padding(14, 34, 14, 12)
            };
            var lblLt = new Label
            {
                Text = "CONSOLE  •  ATIVIDADE EM TEMPO REAL",
                Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
                ForeColor = Accent,
                BackColor = Color.Transparent,
                Location = new Point(16, 11),
                AutoSize = true
            };
            txtHomeLog = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                WordWrap = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = BgInput,
                ForeColor = Color.FromArgb(185, 220, 204),
                BorderStyle = BorderStyle.None,
                Font = new Font("Consolas", 8.6f)
            };
            logCard.Controls.Add(txtHomeLog);
            logCard.Controls.Add(lblLt);
            lblLt.BringToFront();
            logWrap.Controls.Add(logCard);

            pageHome.Controls.Add(logWrap);
            pageHome.Controls.Add(topSection);
        }

        private GlassCard CreateStatCard(string title, string val, int x, int y, int w, out Label valLbl)
        {
            var c = new GlassCard { Location = new Point(x, y), Size = new Size(w, 66), Radius = 10, AccentTopLine = Accent };
            var lt = new Label { Text = title, Font = new Font("Segoe UI", 7.8f, FontStyle.Bold), ForeColor = TextMuted, Location = new Point(14, 12), AutoSize = true, BackColor = Color.Transparent };
            valLbl = new Label { Text = val, Font = new Font("Segoe UI", 12.5f, FontStyle.Bold), ForeColor = TextMain, Location = new Point(12, 30), AutoSize = true, BackColor = Color.Transparent };
            c.Controls.AddRange(new Control[] { lt, valLbl });
            return c;
        }

        private void BuildConfigPage()
        {
            pageConfig = new Panel { Dock = DockStyle.Fill, Size = new Size(752, 620), BackColor = BgDark, Visible = false, AutoScroll = true };

            var lblHeader = new Label { Text = "Configurações do N A G A", Font = new Font("Segoe UI", 16.5f, FontStyle.Bold), ForeColor = TextMain, Location = new Point(0, 0), AutoSize = true };

            var cardGame = new GlassCard { Location = new Point(0, 44), Size = new Size(752, 96), Radius = 12, AccentTopLine = Accent, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            var lblG = new Label { Text = "EXECUTÁVEL DO JOGO (game_scarlett_master.exe)", Font = new Font("Segoe UI", 8.2f, FontStyle.Bold), ForeColor = Accent, Location = new Point(16, 14), AutoSize = true, BackColor = Color.Transparent };
            txtGamePath = new TextBox { Location = new Point(16, 44), Size = new Size(540, 28), BackColor = BgInput, ForeColor = TextMain, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 9.5f), ReadOnly = true, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            var btnBrowse = new GlowButton { Text = "Selecionar...", Location = new Point(570, 40), Size = new Size(164, 34), Radius = 8, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            btnBrowse.Click += (s, e) => PickGameExecutable();
            cardGame.Controls.AddRange(new Control[] { lblG, txtGamePath, btnBrowse });

            var cardOpt = new GlassCard { Location = new Point(0, 154), Size = new Size(752, 245), Radius = 12, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            var lblO = new Label { Text = "AJUSTES DO MOTOR (options.ini)", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Accent, Location = new Point(16, 16), AutoSize = true, BackColor = Color.Transparent };

            var l1 = CreateFieldLabel("FPS Alvo (frame_rate):", 16, 54);
            cmbFrameRate = CreateCombo(new[] { "30", "40", "60" }, 220, 50, 130);

            var l2 = CreateFieldLabel("Stream Budget (MB):", 385, 54);
            txtStreamBudget = CreateTextBox(560, 50, 165);

            var l3 = CreateFieldLabel("Distância LOD (dyn_lod):", 16, 100);
            txtDynLod = CreateTextBox(220, 96, 145);

            var l4 = CreateFieldLabel("Grade da Cena (voxel_grid):", 385, 100);
            cmbVoxelGrid = CreateCombo(new[] { "auto", "off" }, 560, 96, 165);

            var l5 = CreateFieldLabel("Preset 4 GB (card_preset):", 16, 146);
            cmbCardPreset = CreateCombo(new[] { "auto", "off" }, 220, 142, 130);

            var btnSaveOpt = new GlowButton { Text = "Salvar options.ini", Location = new Point(16, 190), Size = new Size(195, 38), Radius = 8 };
            btnSaveOpt.Click += (s, e) => SaveOptionsIni();

            var btnOpenOptRaw = CreateDarkBtn("Editar options.ini no Bloco de Notas", new Point(225, 190), new Size(265, 38));
            btnOpenOptRaw.Click += (s, e) => OpenFileExternal(Path.Combine(baseDir, "options.ini"));

            cardOpt.Controls.AddRange(new Control[] { lblO, l1, cmbFrameRate, l2, txtStreamBudget, l3, txtDynLod, l4, cmbVoxelGrid, l5, cmbCardPreset, btnSaveOpt, btnOpenOptRaw });

            var cardFiles = new GlassCard { Location = new Point(0, 414), Size = new Size(752, 118), Radius = 12, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            var lblF = new Label { Text = "ACESSO RÁPIDO AOS ARQUIVOS DE CONFIGURAÇÃO", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = TextMuted, Location = new Point(16, 16), AutoSize = true, BackColor = Color.Transparent };

            var bOpti = CreateDarkBtn("OptiScaler.ini", new Point(16, 52), new Size(168, 42));
            bOpti.Click += (s, e) => OpenFileExternal(Path.Combine(engineDir, "OptiScaler.ini"));
            var bSet = CreateDarkBtn("settings.ini (F10)", new Point(198, 52), new Size(172, 42));
            bSet.Click += (s, e) => OpenFileExternal(Path.Combine(dataDir, "7952987A", "settings.ini"));
            var bBind = CreateDarkBtn("bindings.ini", new Point(384, 52), new Size(164, 42));
            bBind.Click += (s, e) => OpenFileExternal(Path.Combine(engineDir, "bindings.ini"));
            var bMods = CreateDarkBtn("Pasta mods\\", new Point(562, 52), new Size(170, 42));
            bMods.Click += (s, e) => { Directory.CreateDirectory(modsDir); Process.Start("explorer.exe", modsDir); };

            cardFiles.Controls.AddRange(new Control[] { lblF, bOpti, bSet, bBind, bMods });

            // Visual Controls Editor (bindings.ini)
            var cardCtrl = new GlassCard { Location = new Point(0, 546), Size = new Size(752, 210), Radius = 12, AccentTopLine = Accent2, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            var lblC = new Label { Text = "EDITOR VISUAL DE CONTROLES (engine\\bindings.ini)", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Accent2, Location = new Point(16, 14), AutoSize = true, BackColor = Color.Transparent };

            var lSens = CreateFieldLabel("Sensibilidade Câmera:", 16, 46);
            trkSens = new TrackBar { Location = new Point(172, 40), Size = new Size(165, 28), Minimum = 50, Maximum = 400, Value = 135, TickStyle = TickStyle.None, BackColor = Color.FromArgb(20, 14, 36) };
            lblSensVal = new Label { Text = "0.135", Location = new Point(342, 46), AutoSize = true, ForeColor = TextMain, Font = new Font("Consolas", 9.5f, FontStyle.Bold), BackColor = Color.Transparent };
            trkSens.Scroll += (s, e) => lblSensVal.Text = (trkSens.Value / 1000.0).ToString("0.000", System.Globalization.CultureInfo.InvariantCulture);

            var lAim = CreateFieldLabel("Sensibilidade Mira:", 400, 46);
            trkAimSens = new TrackBar { Location = new Point(536, 40), Size = new Size(145, 28), Minimum = 5, Maximum = 50, Value = 15, TickStyle = TickStyle.None, BackColor = Color.FromArgb(20, 14, 36) };
            lblAimSensVal = new Label { Text = "0.0015", Location = new Point(686, 46), AutoSize = true, ForeColor = TextMain, Font = new Font("Consolas", 9.2f, FontStyle.Bold), BackColor = Color.Transparent };
            trkAimSens.Scroll += (s, e) => lblAimSensVal.Text = (trkAimSens.Value / 10000.0).ToString("0.0000", System.Globalization.CultureInfo.InvariantCulture);

            var lHorn = CreateFieldLabel("Nitro / Buzina (Horn):", 16, 94);
            txtKeyHorn = CreateTextBox(172, 90, 95);
            var lHead = CreateFieldLabel("Farol (Headlights):", 295, 94);
            txtKeyHeadlights = CreateTextBox(435, 90, 95);

            var lAirUp = CreateFieldLabel("Avião Subir (PitchBack):", 16, 132);
            txtKeyAirUp = CreateTextBox(172, 128, 95);
            var lAirDn = CreateFieldLabel("Avião Descer (PitchFwd):", 295, 132);
            txtKeyAirDown = CreateTextBox(455, 128, 95);

            var btnSaveBind = new GlowButton { Text = "Salvar Controles", Location = new Point(564, 152), Size = new Size(170, 38), Radius = 8, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            btnSaveBind.Click += (s, e) => SaveBindingsIni();

            cardCtrl.Controls.AddRange(new Control[] { lblC, lSens, trkSens, lblSensVal, lAim, trkAimSens, lblAimSensVal, lHorn, txtKeyHorn, lHead, txtKeyHeadlights, lAirUp, txtKeyAirUp, lAirDn, txtKeyAirDown, btnSaveBind });
            pageConfig.Controls.AddRange(new Control[] { lblHeader, cardGame, cardOpt, cardFiles, cardCtrl });
        }

        private void BuildPerfPage()
        {
            pagePerf = new Panel { Dock = DockStyle.Fill, Size = new Size(752, 620), BackColor = BgDark, Visible = false, AutoScroll = true };
            var lblHeader = new Label { Text = "Desempenho  •  Perfis de GPU && OptiScaler", Font = new Font("Segoe UI", 16.0f, FontStyle.Bold), ForeColor = TextMain, Location = new Point(0, 0), AutoSize = true };

            // Row 1: Top Active Status Banner (clean macOS dark glass card with subtle vertical dividers)
            var statusBanner = new GlassCard
            {
                Location = new Point(0, 36),
                Size = new Size(752, 62),
                Radius = 13,
                FillTop = Color.FromArgb(24, 22, 35),
                FillBottom = Color.FromArgb(19, 18, 29),
                BorderColor = BorderCol,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            statusBanner.Paint += (s, e) =>
            {
                using (var p = new Pen(Color.FromArgb(48, 44, 68), 1f))
                {
                    e.Graphics.DrawLine(p, 264, 14, 264, 48);
                    e.Graphics.DrawLine(p, 476, 14, 476, 48);
                }
            };
            var lActProfTag = new Label { Text = "PERFIL ATIVO:", Font = new Font("Segoe UI", 7.6f, FontStyle.Bold), ForeColor = TextMuted, Location = new Point(18, 11), AutoSize = true, BackColor = Color.Transparent };
            lblActiveProfileVal = new Label { Text = "6 GB Zero Crash (2x)", Font = new Font("Segoe UI", 10.2f, FontStyle.Bold), ForeColor = TextMain, Location = new Point(18, 29), AutoSize = true, BackColor = Color.Transparent };
            var lActVramTag = new Label { Text = "LIMITE VRAM:", Font = new Font("Segoe UI", 7.6f, FontStyle.Bold), ForeColor = TextMuted, Location = new Point(282, 11), AutoSize = true, BackColor = Color.Transparent };
            lblActiveVramVal = new Label { Text = "80% (900 MB)", Font = new Font("Segoe UI", 10.2f, FontStyle.Bold), ForeColor = Accent2, Location = new Point(282, 29), AutoSize = true, BackColor = Color.Transparent };
            var lActOptiTag = new Label { Text = "UPSCALER:", Font = new Font("Segoe UI", 7.6f, FontStyle.Bold), ForeColor = TextMuted, Location = new Point(494, 11), AutoSize = true, BackColor = Color.Transparent };
            lblActiveOptiVal = new Label { Text = "FSR 4.1.1 HLX • XeFG", Font = new Font("Segoe UI", 10.2f, FontStyle.Bold), ForeColor = TextMain, Location = new Point(494, 29), AutoSize = true, BackColor = Color.Transparent };
            statusBanner.Controls.AddRange(new Control[] { lActProfTag, lblActiveProfileVal, lActVramTag, lblActiveVramVal, lActOptiTag, lblActiveOptiVal });

            // Row 2: Two Side-by-Side Cards (LIMITADOR DE VRAM | AUTO-LIMPEZA DE RAM)
            var topGrid = new TableLayoutPanel
            {
                Location = new Point(0, 110),
                Size = new Size(752, 134),
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            topGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            topGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            topGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            // Left Card: LIMITADOR DE VRAM with glowing cyan pill buttons
            var cardVram = new GlassCard { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 7, 0), Radius = 14 };
            var lblVrTitle = new Label { Text = "LIMITADOR DE VRAM", Font = new Font("Segoe UI", 10.2f, FontStyle.Bold), ForeColor = TextMain, Location = new Point(16, 14), AutoSize = true, BackColor = Color.Transparent };
            lblVramLimitInfo = new Label { Text = "(80% / 90% / 95% • sem crash NVIDIA)", Font = new Font("Segoe UI", 8.2f), ForeColor = TextMuted, Location = new Point(16, 36), AutoSize = true, BackColor = Color.Transparent };
            cmbVramLimit = CreateCombo(new[] { "80% (Máx. Estabilidade)", "90% (Equilibrado)", "95% (Mais Qualidade)", "Sem limite (Padrão)" }, 0, 0, 10);
            cmbVramLimit.Visible = false;

            btnVram80  = new GlowButton { Text = "80%", Location = new Point(16, 66), Size = new Size(78, 44), Radius = 10, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold) };
            btnVram90  = new GlowButton { Text = "90%", Location = new Point(102, 66), Size = new Size(78, 44), Radius = 10, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold) };
            btnVram95  = new GlowButton { Text = "95%", Location = new Point(188, 66), Size = new Size(78, 44), Radius = 10, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold) };
            btnVramOff = new GlowButton { Text = "Livre", Location = new Point(274, 66), Size = new Size(76, 44), Radius = 10, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
            btnVram80.Click  += (s, e) => { cmbVramLimit.SelectedIndex = 0; ApplyVramLimit(); };
            btnVram90.Click  += (s, e) => { cmbVramLimit.SelectedIndex = 1; ApplyVramLimit(); };
            btnVram95.Click  += (s, e) => { cmbVramLimit.SelectedIndex = 2; ApplyVramLimit(); };
            btnVramOff.Click += (s, e) => { cmbVramLimit.SelectedIndex = 3; ApplyVramLimit(); };
            cardVram.Controls.AddRange(new Control[] { lblVrTitle, lblVramLimitInfo, cmbVramLimit, btnVram80, btnVram90, btnVram95, btnVramOff });

            // Right Card: AUTO-LIMPEZA DE RAM with big glowing pink Limpar Agora button
            var cardRam = new GlassCard { Dock = DockStyle.Fill, Margin = new Padding(7, 0, 0, 0), Radius = 14 };
            var lblRamTitle = new Label { Text = "AUTO-LIMPEZA DE RAM", Font = new Font("Segoe UI", 10.2f, FontStyle.Bold), ForeColor = TextMain, Location = new Point(16, 14), AutoSize = true, BackColor = Color.Transparent };
            swRamClean = new ToggleSwitch("Auto", true) { Location = new Point(256, 8), Width = 86, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            swRamClean.Click += (s, e) => SaveRamCleanSettings();
            cmbRamThreshold = CreateCombo(new[] { "Em 80%", "Em 90%", "Sem %" }, 16, 40, 96);
            cmbRamThreshold.SelectedIndex = 0;
            cmbRamThreshold.SelectedIndexChanged += (s, e) => SaveRamCleanSettings();
            cmbRamInterval = CreateCombo(new[] { "30 min", "1 hora", "Sem timer" }, 118, 40, 96);
            cmbRamInterval.SelectedIndex = 0;
            cmbRamInterval.SelectedIndexChanged += (s, e) => SaveRamCleanSettings();
            lblRamCleanStatus = new Label { Text = "RAM: --%", Font = new Font("Consolas", 8.0f, FontStyle.Bold), ForeColor = Accent2, Location = new Point(220, 44), AutoSize = true, BackColor = Color.Transparent };
            var btnCleanRamNow = new GlowButton
            {
                Text = "Limpar Agora",
                Dock = DockStyle.Fill,
                Radius = 10,
                ColorA = Color.FromArgb(255, 42, 132),
                ColorB = Color.FromArgb(255, 76, 158),
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold)
            };
            btnCleanRamNow.Click += (s, e) => CleanSystemRam("Manual", true);
            var cleanBtnWrap = new Panel { Dock = DockStyle.Bottom, Height = 56, Padding = new Padding(16, 4, 16, 12), BackColor = Color.Transparent };
            cleanBtnWrap.Controls.Add(btnCleanRamNow);
            cardRam.Controls.AddRange(new Control[] { lblRamTitle, swRamClean, cmbRamThreshold, cmbRamInterval, lblRamCleanStatus, cleanBtnWrap });

            topGrid.Controls.Add(cardVram, 0, 0);
            topGrid.Controls.Add(cardRam, 1, 0);

            // Row 3: Live Dual Neon Chart Card (MONITOR AO VIVO)
            var cardChart = new GlassCard { Location = new Point(0, 256), Size = new Size(752, 150), Radius = 14, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            var lblChartTitle = new Label { Text = "MONITOR AO VIVO  •  VRAM && RAM", Font = new Font("Segoe UI", 9.2f, FontStyle.Bold), ForeColor = TextMain, Location = new Point(16, 12), AutoSize = true, BackColor = Color.Transparent };
            livePerfChart = new NeonDualChart { Location = new Point(16, 38), Size = new Size(720, 98), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            cardChart.Controls.AddRange(new Control[] { lblChartTitle, livePerfChart });

            lblPerfSummary = new Label { Text = "Perfis prontos de GPU (aplicam options.ini + settings.ini + OptiScaler.ini em 1 clique):", Font = new Font("Segoe UI", 9.0f), ForeColor = TextMuted, Location = new Point(0, 418), AutoSize = true };

            // 4 GPU Profile Cards
            AddToolCard(pagePerf, 442, "🚀 4 GB — Ultra Fluido (GTX 1650 / RTX 3050 4GB)",
                "30 FPS • Stream 1100 MB • FSR Balanced • Draw 60% • FG Off • Texturas 2 níveis abaixo.",
                "Aplicar 4 GB", false, () => ApplyGpuProfile("4gb"));

            AddToolCard(pagePerf, 534, "🛡️ 6 GB — Zero Crash / Gravação OBS (Recomendado)",
                "60 FPS • Stream 1100 MB • DLSS Quality • Draw 65% • FG 2X (InterpolationCount=1) • Menos VRAM.",
                "Aplicar 6 GB 2x", true, () => ApplyGpuProfile("6gb_safe"));

            AddToolCard(pagePerf, 626, "⚡ 6 GB — Máximo FPS 4X (MFG)",
                "60 FPS • Stream 1100 MB • DLSS Quality • Draw 60% • FG 4X (InterpolationCount=3).",
                "Aplicar 6 GB 4x", false, () => ApplyGpuProfile("6gb_max"));

            AddToolCard(pagePerf, 718, "👑 8 GB+ — Qualidade Alta (2X)",
                "60 FPS • Stream 2048 MB • DLSS Quality • Draw 85% • FG 2X • Texturas padrão.",
                "Aplicar 8 GB+", false, () => ApplyGpuProfile("8gb"));

            // Quick Upscaler & Frame Gen Selector Card
            var cardQuick = new GlassCard { Location = new Point(0, 814), Size = new Size(752, 122), Radius = 14, AccentTopLine = Accent2, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            var lblQ = new Label { Text = "SELETOR RÁPIDO DE UPSCALER && FRAME GENERATION (OptiScaler.ini)", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Accent2, Location = new Point(16, 14), AutoSize = true, BackColor = Color.Transparent };

            var lUp = CreateFieldLabel("Upscaler DX12:", 16, 52);
            cmbQuickUpscaler = CreateCombo(new[] { "FSR 4.1.1 HLX", "DLSS", "XeSS", "Auto" }, 122, 48, 175);

            var lFg = CreateFieldLabel("Frame Gen:", 320, 52);
            cmbQuickFg = CreateCombo(new[] { "OFF", "2x (Estável)", "3x", "4x (MFG)" }, 405, 48, 130);

            var btnApplyQuick = new GlowButton { Text = "Aplicar Agora", Size = new Size(176, 38), Radius = 9, Dock = DockStyle.Fill };
            btnApplyQuick.Click += (s, e) => ApplyQuickUpscalerFg();
            var quickBtnWrap = new Panel { Dock = DockStyle.Right, Width = 192, Padding = new Padding(0, 42, 16, 42), BackColor = Color.Transparent };
            quickBtnWrap.Controls.Add(btnApplyQuick);

            var lblQNote = new Label { Text = "Atualiza Dx12Upscaler, Enabled e InterpolationCount no engine\\OptiScaler.ini e sincroniza settings.ini.", Font = new Font("Segoe UI", 8.2f), ForeColor = TextMuted, Location = new Point(16, 92), AutoSize = true, BackColor = Color.Transparent };
            cardQuick.Controls.AddRange(new Control[] { lblQ, lUp, cmbQuickUpscaler, lFg, cmbQuickFg, quickBtnWrap, lblQNote });

            // Custom Saved Profile Card (Max 1 profile, detailed summary, Apply / Replace / Delete)
            var cardMyProf = new GlassCard { Location = new Point(0, 948), Size = new Size(752, 148), Radius = 14, AccentTopLine = Accent, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            var lblMpTitle = new Label { Text = "★  MEU PERFIL PERSONALIZADO (1 SLOT — SALVA options.ini + settings.ini + OptiScaler.ini)", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Accent, Location = new Point(16, 14), AutoSize = true, BackColor = Color.Transparent };
            lblMyProfileDetails = new Label
            {
                Text = "Nenhum perfil salvo ainda. Ajuste suas configs e clique em 'Salvar Perfil'.",
                Font = new Font("Consolas", 8.6f),
                ForeColor = TextMain,
                Location = new Point(16, 38),
                Size = new Size(718, 48),
                BackColor = Color.Transparent
            };
            btnProfSave = new GlowButton { Text = "💾 Salvar Perfil Atual", Location = new Point(16, 94), Size = new Size(185, 38), Radius = 9 };
            btnProfSave.Click += (s, e) => SaveCustomProfile(false);

            btnProfApply = new GlowButton { Text = "▶ Aplicar Meu Perfil", Location = new Point(16, 94), Size = new Size(185, 38), Radius = 9, Visible = false };
            btnProfApply.Click += (s, e) => ApplyCustomProfile();

            btnProfReplace = CreateDarkBtn("🔄 Trocar Perfil", new Point(214, 94), new Size(165, 38));
            btnProfReplace.Click += (s, e) => SaveCustomProfile(true);

            btnProfDelete = CreateDarkBtn("🗑 Apagar Perfil", new Point(392, 94), new Size(160, 38));
            btnProfDelete.Click += (s, e) => DeleteCustomProfile();

            cardMyProf.Controls.AddRange(new Control[] { lblMpTitle, lblMyProfileDetails, btnProfSave, btnProfApply, btnProfReplace, btnProfDelete });

            pagePerf.Controls.AddRange(new Control[] { lblHeader, statusBanner, topGrid, cardChart, lblPerfSummary, cardQuick, cardMyProf });
        }

        private void BuildModsSavesPage()
        {
            pageMods = new Panel { Dock = DockStyle.Fill, Size = new Size(752, 620), BackColor = BgDark, Visible = false, AutoScroll = true };
            var lblHeader = new Label { Text = "Mods && Backups de Saves", Font = new Font("Segoe UI", 16.5f, FontStyle.Bold), ForeColor = TextMain, Location = new Point(0, 0), AutoSize = true };

            // Mods Manager Card
            var cardMods = new GlassCard { Location = new Point(0, 44), Size = new Size(752, 260), Radius = 12, AccentTopLine = Accent, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            var lblM = new Label { Text = "GERENCIADOR DE MODS (mods\\ — .asi / .dll)", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Accent, Location = new Point(16, 14), AutoSize = true, BackColor = Color.Transparent };
            lstMods = new ListBox
            {
                Location = new Point(16, 42),
                Size = new Size(515, 196),
                BackColor = BgInput,
                ForeColor = TextMain,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 9.5f),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            var bModToggle = new GlowButton { Text = "Ativar / Desativar", Location = new Point(548, 42), Size = new Size(186, 38), Radius = 8, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            bModToggle.Click += (s, e) => ToggleSelectedMod();
            var bModAdd = CreateDarkBtn("+ Importar Mod...", new Point(548, 90), new Size(186, 36));
            bModAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            bModAdd.Click += (s, e) => ImportModFile();
            var bModDel = CreateDarkBtn("Remover Mod", new Point(548, 134), new Size(186, 36));
            bModDel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            bModDel.Click += (s, e) => RemoveSelectedMod();
            var bModDir = CreateDarkBtn("Abrir Pasta mods\\", new Point(548, 178), new Size(186, 36));
            bModDir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            bModDir.Click += (s, e) => { Directory.CreateDirectory(modsDir); Process.Start("explorer.exe", modsDir); };
            cardMods.Controls.AddRange(new Control[] { lblM, lstMods, bModToggle, bModAdd, bModDel, bModDir });

            // Save Backup & Restore Card
            var cardSaves = new GlassCard { Location = new Point(0, 318), Size = new Size(752, 260), Radius = 12, AccentTopLine = Accent2, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            var lblS = new Label { Text = "BACKUP && RESTAURAÇÃO DE SAVES (data\\7952987A\\saves)", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Accent2, Location = new Point(16, 14), AutoSize = true, BackColor = Color.Transparent };
            lblSaveStatus = new Label { Text = "Verificando saves...", Font = new Font("Segoe UI", 8.5f), ForeColor = TextMuted, Location = new Point(16, 34), AutoSize = true, BackColor = Color.Transparent };
            lstBackups = new ListBox
            {
                Location = new Point(16, 58),
                Size = new Size(515, 180),
                BackColor = BgInput,
                ForeColor = TextMain,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 9.5f),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            var bBakCreate = new GlowButton { Text = "💾 Criar Backup", Location = new Point(548, 58), Size = new Size(186, 40), Radius = 8, Anchor = AnchorStyles.Top | AnchorStyles.Right };
            bBakCreate.Click += (s, e) => CreateSaveBackup();
            var bBakRestore = CreateDarkBtn("♻ Restaurar Backup", new Point(548, 108), new Size(186, 38));
            bBakRestore.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            bBakRestore.Click += (s, e) => RestoreSelectedBackup();
            var bBakDir = CreateDarkBtn("Abrir Pasta Backups", new Point(548, 156), new Size(186, 38));
            bBakDir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            bBakDir.Click += (s, e) => { string bd = Path.Combine(dataDir, "backups"); Directory.CreateDirectory(bd); Process.Start("explorer.exe", bd); };
            cardSaves.Controls.AddRange(new Control[] { lblS, lblSaveStatus, lstBackups, bBakCreate, bBakRestore, bBakDir });

            pageMods.Controls.AddRange(new Control[] { lblHeader, cardMods, cardSaves });
        }

        private void BuildToolsPage()
        {
            pageTools = new Panel { Dock = DockStyle.Fill, Size = new Size(752, 620), BackColor = BgDark, Visible = false, AutoScroll = true };
            var lblHeader = new Label { Text = "Ferramentas && Manutenção", Font = new Font("Segoe UI", 16.5f, FontStyle.Bold), ForeColor = TextMain, Location = new Point(0, 0), AutoSize = true };

            AddToolCard(pageTools, 50, "Correção NVIDIA (Heap de Shaders 1024 MiB)",
                "Aplica o ajuste recomendado para placas NVIDIA de 6 a 10 GB contra o erro 0x887A0005 (pede Administrador).",
                "Aplicar Correção", true, () => RunAdminScript(Path.Combine(binDir, "fix-nvidia-crash-1024-ADMIN.cmd")));

            AddToolCard(pageTools, 144, "Limpar Cache do Motor (cache-naga)",
                "Apaga pipelines e cache compilados para forçar recompilação limpa caso haja artefatos ou atualização de driver.",
                "Limpar Cache", false, ClearNagaCache);

            AddToolCard(pageTools, 238, "Limpar Shaders do Driver de Vídeo",
                "Executa bin\\limpar-cache-shaders.ps1 para liberar espaço e limpar DXCache / GLCache.",
                "Limpar Shaders", false, () => RunPsTool("limpar-cache-shaders.ps1"));

            AddToolCard(pageTools, 332, "Verificar / Baixar ANR FG (2x)",
                "Executa bin\\baixar-anr.ps1 para baixar ou verificar o Apex Neural Rendering FG.",
                "Verificar ANR", false, () => RunPsTool("baixar-anr.ps1"));

            AddToolCard(pageTools, 426, "Verificar / Baixar Intel XeSS",
                "Executa bin\\baixar-xess.ps1 para verificar ou baixar as DLLs oficiais do Intel XeSS.",
                "Verificar XeSS", false, () => RunPsTool("baixar-xess.ps1"));

            AddToolCard(pageTools, 520, "Verificar Requisitos do PC / Abrir Pasta",
                "Executa bin\\requisitos.ps1 para conferir todas as dependências do sistema.",
                "Verificar PC", false, () => RunPsTool("requisitos.ps1"));

            AddToolCard(pageTools, 614, "Verificar Atualizações do NAGA Launcher (v" + CurrentVersion + ")",
                "Consulta https://gitlab.com/luiisoliiver69/naga-launcher/-/releases para baixar e atualizar em 1 clique.",
                "Checar Update", true, () => CheckForUpdatesAsync(true));

            // Overlay HUD Configuration Card (Posição, RAM, Frametime, VRAM)
            var ovCard = new GlassCard { Location = new Point(0, 708), Size = new Size(752, 120), Radius = 11, AccentTopLine = Accent2, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            var lblOv = new Label { Text = "OVERLAY HUD (TECLA /) — POSIÇÃO E MÉTRICAS", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Accent2, Location = new Point(16, 12), AutoSize = true, BackColor = Color.Transparent };
            var lblPos = new Label { Text = "Posição:", Font = new Font("Segoe UI", 9f), ForeColor = TextMuted, Location = new Point(16, 44), AutoSize = true, BackColor = Color.Transparent };
            cmbOverlayPos = CreateCombo(new[] { "Topo Esquerda", "Topo Centro", "Topo Direita" }, 78, 40, 145);
            cmbOverlayPos.SelectedIndex = 1;
            cmbOverlayPos.SelectedIndexChanged += (s, e) => ApplyOverlayPrefs();
            swOverlayVram = new ToggleSwitch("Mostrar VRAM", true) { Location = new Point(245, 42), Width = 165 };
            swOverlayVram.Click += (s, e) => ApplyOverlayPrefs();
            swOverlayRam = new ToggleSwitch("Mostrar RAM", true) { Location = new Point(425, 42), Width = 160 };
            swOverlayRam.Click += (s, e) => ApplyOverlayPrefs();
            swOverlayFt = new ToggleSwitch("Mostrar Frametime (ms)", true) { Location = new Point(245, 78), Width = 230 };
            swOverlayFt.Click += (s, e) => ApplyOverlayPrefs();
            ovCard.Controls.AddRange(new Control[] { lblOv, lblPos, cmbOverlayPos, swOverlayVram, swOverlayRam, swOverlayFt });
            pageTools.Controls.Add(ovCard);

            pageTools.Controls.Add(lblHeader);
        }

        private void BuildLogsPage()
        {
            pageLogs = new Panel { Dock = DockStyle.Fill, BackColor = BgDark, Visible = false };

            var topLogs = new Panel { Dock = DockStyle.Top, Height = 86, BackColor = BgDark };
            var lblHeader = new Label { Text = "Logs ao Vivo", Font = new Font("Segoe UI", 16.5f, FontStyle.Bold), ForeColor = TextMain, Location = new Point(0, 0), AutoSize = true };

            cmbLogSource = CreateCombo(new[] { "logs\\play.log", "engine\\OptiScaler.log" }, 0, 44, 240);
            cmbLogSource.SelectedIndexChanged += (s, e) => LoadFullLog();

            var btnRef = CreateDarkBtn("Atualizar", new Point(254, 42), new Size(115, 32));
            btnRef.Click += (s, e) => LoadFullLog();

            var btnCopy = new GlowButton { Text = "Copiar Log", Location = new Point(380, 42), Size = new Size(130, 32), Radius = 8 };
            btnCopy.Click += (s, e) =>
            {
                if (!string.IsNullOrEmpty(txtFullLog.Text))
                {
                    Clipboard.SetText(txtFullLog.Text);
                    MessageBox.Show("Log copiado para a área de transferência!", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            topLogs.Controls.AddRange(new Control[] { lblHeader, cmbLogSource, btnRef, btnCopy });

            var cardL = new GlassCard
            {
                Dock = DockStyle.Fill,
                Radius = 12,
                Padding = new Padding(14)
            };
            txtFullLog = new TextBox
            {
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                WordWrap = true,
                ScrollBars = ScrollBars.Vertical,
                BackColor = BgInput,
                ForeColor = Color.FromArgb(190, 224, 208),
                BorderStyle = BorderStyle.None,
                Font = new Font("Consolas", 8.6f)
            };
            cardL.Controls.Add(txtFullLog);
            pageLogs.Controls.Add(cardL);
            pageLogs.Controls.Add(topLogs);
        }

        // --- Custom Graphics ---
        private void DrawHeroBanner(object sender, PaintEventArgs e)
        {
            var p = (Panel)sender;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            var rect = new RectangleF(0.5f, 0.5f, p.Width - 1.5f, p.Height - 1.5f);
            using (var path = GlassCard.CreateRoundPath(rect, 14))
            {
                g.SetClip(path);
                if (imgCapa != null)
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    float scale = Math.Max((float)p.Width / imgCapa.Width, (float)p.Height / imgCapa.Height);
                    float dw = imgCapa.Width * scale, dh = imgCapa.Height * scale;
                    g.DrawImage(imgCapa, (p.Width - dw) / 2f, (p.Height - dh) / 2f, dw, dh);
                    using (var scrim = new LinearGradientBrush(new Rectangle(0, 0, p.Width, p.Height),
                        Color.FromArgb(228, 14, 9, 28), Color.FromArgb(165, 32, 12, 48), 0f))
                        g.FillRectangle(scrim, 0, 0, p.Width, p.Height);
                }
                else
                {
                    using (var bg = new LinearGradientBrush(new Rectangle(0, 0, p.Width, p.Height),
                        Color.FromArgb(24, 14, 46), Color.FromArgb(44, 14, 52), 25f))
                        g.FillPath(bg, path);
                }

                // Ambient Vice Pink/Cyan glow on right
                using (var gp = new GraphicsPath())
                {
                    gp.AddEllipse(p.Width - 280, -80, 340, 290);
                    using (var pgb = new PathGradientBrush(gp))
                    {
                        pgb.CenterColor = Color.FromArgb(80, 255, 46, 147);
                        pgb.SurroundColors = new[] { Color.Transparent };
                        g.FillPath(pgb, gp);
                    }
                }

                // Top glowing Vice Pink -> Cyan accent bar
                using (var tb = new LinearGradientBrush(new Rectangle(0, 0, p.Width, 3), Accent, Accent2, LinearGradientMode.Horizontal))
                    g.FillRectangle(tb, 0, 0, p.Width, 3);

                // Official NAGA Vice Logo on right side
                if (imgLogo != null)
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(imgLogo, p.Width - 134, 22, 108, 108);
                }
                else
                {
                    g.TranslateTransform(p.Width - 130, 24);
                    DrawNIconGraphics(g, 96);
                    g.ResetTransform();
                }

                // Hero Typography
                using (var fBig = new Font("Segoe UI", 24f, FontStyle.Bold))
                using (var fSub = new Font("Segoe UI", 9.5f, FontStyle.Bold))
                using (var bW = new SolidBrush(TextMain))
                using (var bA = new SolidBrush(Accent2))
                {
                    g.DrawString("N  A  G  A", fBig, bW, 22, 16);
                    g.DrawString("Naga Launcher  •  OptiScaler + ANR FG + Discord", fSub, bA, 25, 62);
                }

                g.ResetClip();
                using (var pen = new Pen(Color.FromArgb(110, 46, 110), 1f))
                    g.DrawPath(pen, path);
            }
        }

        private void DrawBigEmblem(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            if (imgLogo != null)
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(imgLogo, 55, 0, 68, 68);
            }
            else
            {
                g.TranslateTransform(59, 4);
                DrawNIconGraphics(g, 60);
                g.ResetTransform();
            }

            using (var f1 = new Font("Segoe UI", 12.5f, FontStyle.Bold))
            using (var f2 = new Font("Segoe UI", 7.5f, FontStyle.Bold))
            using (var b1 = new SolidBrush(TextMain))
            using (var b2 = new SolidBrush(Accent2))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString("N  A  G  A", f1, b1, new RectangleF(0, 70, 178, 22), sf);
                g.DrawString("NAGA LAUNCHER", f2, b2, new RectangleF(0, 91, 178, 14), sf);
            }
        }

        private static void DrawNIconGraphics(Graphics g, float sz)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float pad = sz * 0.06f;
            float w = sz - pad * 2;
            float rad = sz * 0.22f;
            using (var path = GlassCard.CreateRoundPath(new RectangleF(pad, pad, w, w), rad * 0.5f))
            {
                using (var bg = new LinearGradientBrush(new PointF(0, 0), new PointF(sz, sz),
                    Color.FromArgb(11, 16, 20), Color.FromArgb(18, 38, 42)))
                    g.FillPath(bg, path);

                using (var pen = new Pen(Accent, Math.Max(1.3f, sz * 0.055f)))
                    g.DrawPath(pen, path);
            }

            float x1 = sz * 0.24f, x2 = sz * 0.76f, y1 = sz * 0.22f, y2 = sz * 0.78f, t = sz * 0.145f;
            var poly = new[]
            {
                new PointF(x1, y2), new PointF(x1, y1), new PointF(x1 + t, y1),
                new PointF(x2 - t, y2 - t * 1.15f), new PointF(x2 - t, y1), new PointF(x2, y1),
                new PointF(x2, y2), new PointF(x2 - t, y2), new PointF(x1 + t, y1 + t * 1.15f),
                new PointF(x1 + t, y2)
            };
            using (var nb = new LinearGradientBrush(new PointF(x1, y1), new PointF(x2, y2),
                Color.FromArgb(0, 255, 145), Color.FromArgb(0, 191, 165)))
                g.FillPolygon(nb, poly);
        }

        // --- UI Helpers ---
        private GlowButton CreateDarkBtn(string text, Point loc, Size sz)
        {
            return new GlowButton
            {
                Text = text,
                Location = loc,
                Size = sz,
                Radius = 8,
                ColorA = Color.FromArgb(26, 35, 46),
                ColorB = Color.FromArgb(20, 28, 38),
                BorderCol = Color.FromArgb(44, 58, 74),
                ForeColor = TextMain
            };
        }

        private Button CreateTitleBtn(string text, Color hoverCol)
        {
            var b = new Button { Text = text, Width = 46, FlatStyle = FlatStyle.Flat, BackColor = Color.Transparent, ForeColor = TextMuted, Font = new Font("Segoe UI", 10f, FontStyle.Bold), Cursor = Cursors.Hand, TabStop = false };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = hoverCol;
            b.MouseEnter += (s, e) => b.ForeColor = Color.White;
            b.MouseLeave += (s, e) => b.ForeColor = TextMuted;
            return b;
        }

        private MacNavButton CreateNavBtn(string text, int y, string pageKey)
        {
            var b = new MacNavButton
            {
                Text = text,
                Location = new Point(14, y),
                Size = new Size(188, 42)
            };
            b.Click += (s, e) => ShowPage(pageKey);
            return b;
        }

        private Label CreateFieldLabel(string text, int x, int y)
        {
            return new Label { Text = text, Location = new Point(x, y), AutoSize = true, ForeColor = TextMuted, Font = new Font("Segoe UI", 9.2f), BackColor = Color.Transparent };
        }

        private ComboBox CreateCombo(string[] items, int x, int y, int w)
        {
            var c = new ComboBox { Location = new Point(x, y), Width = w, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = BgInput, ForeColor = TextMain, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5f) };
            c.Items.AddRange(items);
            if (items.Length > 0) c.SelectedIndex = 0;
            return c;
        }

        private TextBox CreateTextBox(int x, int y, int w)
        {
            return new TextBox { Location = new Point(x, y), Width = w, BackColor = BgInput, ForeColor = TextMain, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 9.5f) };
        }

        private void AddToolCard(Panel parent, int y, string title, string desc, string btnText, bool accent, Action onClick)
        {
            var card = new GlassCard { Location = new Point(0, y), Size = new Size(752, 84), Radius = 11, AccentTopLine = accent ? Accent : Color.Transparent, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            var lt = new Label { Text = title, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), ForeColor = TextMain, Location = new Point(16, 14), AutoSize = true, BackColor = Color.Transparent };
            var ld = new Label { Text = desc, Font = new Font("Segoe UI", 8.8f), ForeColor = TextMuted, Location = new Point(16, 40), Size = new Size(515, 34), BackColor = Color.Transparent };
            var btn = accent ? new GlowButton { Text = btnText, Size = new Size(180, 40), Radius = 8, Dock = DockStyle.Fill }
                             : CreateDarkBtn(btnText, Point.Empty, new Size(180, 40));
            btn.Dock = DockStyle.Fill;
            btn.Click += (s, e) => onClick();
            var btnWrap = new Panel { Dock = DockStyle.Right, Width = 196, Padding = new Padding(0, 22, 16, 22), BackColor = Color.Transparent };
            btnWrap.Controls.Add(btn);
            card.Controls.AddRange(new Control[] { lt, ld, btnWrap });
            parent.Controls.Add(card);
        }

        private void DragWindow(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) { ReleaseCapture(); SendMessage(Handle, 0xA1, 0x2, 0); }
        }

        private void ShowPage(string key)
        {
            pageHome.Visible   = key == "home";
            pagePerf.Visible   = key == "perf";
            pageMods.Visible   = key == "mods";
            pageConfig.Visible = key == "config";
            pageTools.Visible  = key == "tools";
            pageLogs.Visible   = key == "logs";

            foreach (var b in new[] { navHome, navPerf, navMods, navConfig, navTools, navLogs })
            {
                b.Active = false;
                b.Invalidate();
            }
            MacNavButton active = key == "home" ? navHome : key == "perf" ? navPerf : key == "mods" ? navMods : key == "config" ? navConfig : key == "tools" ? navTools : navLogs;
            active.Active = true;
            active.Invalidate();

            if (key == "logs") LoadFullLog();
            if (key == "mods") { RefreshModsList(); RefreshBackupsList(); }
            if (key == "perf") { LoadQuickUpscalerFg(); RefreshCustomProfileCard(); }
            if (key == "config") LoadBindingsUi();
        }

        // --- Rename naga.exe game windows ---
        private void RenameGameWindows()
        {
            var procs = Process.GetProcessesByName("naga");
            if (procs.Length == 0) return;
            var pids = new HashSet<uint>(procs.Select(p => (uint)p.Id));
            EnumWindows((hWnd, lParam) =>
            {
                if (!IsWindowVisible(hWnd)) return true;
                uint pid;
                GetWindowThreadProcessId(hWnd, out pid);
                if (pids.Contains(pid))
                {
                    var sb = new StringBuilder(256);
                    GetWindowText(hWnd, sb, sb.Capacity);
                    string cur = sb.ToString();
                    if (string.IsNullOrEmpty(cur) || cur.IndexOf("Naga", StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        SetWindowText(hWnd, "Naga Launcher — N A G A");
                    }
                }
                return true;
            }, IntPtr.Zero);
        }

        // --- Settings & Actions ---
        private void LoadAllSettings()
        {
            string gameFile = Path.Combine(baseDir, "game-dir.txt");
            string gameDir = File.Exists(gameFile) ? (File.ReadLines(gameFile).FirstOrDefault() ?? "").Trim() : "";
            string exePath = string.IsNullOrEmpty(gameDir) ? "" : Path.Combine(gameDir, "game_scarlett_master.exe");
            txtGamePath.Text = File.Exists(exePath) ? exePath : (string.IsNullOrEmpty(gameDir) ? "Não configurado — clique em Selecionar" : exePath + " (não encontrado)");

            if (File.Exists(exePath))
            {
                lblGameStatus.Text = "●  Pronto: " + exePath;
                lblGameStatus.ForeColor = Color.FromArgb(190, 245, 220);
            }
            else
            {
                lblGameStatus.Text = "⚠  Selecione o game_scarlett_master.exe antes de jogar";
                lblGameStatus.ForeColor = WarnCol;
            }

            var opt = ReadIniSimple(Path.Combine(baseDir, "options.ini"));
            SelectCombo(cmbFrameRate, GetVal(opt, "frame_rate", "60"));
            txtStreamBudget.Text = GetVal(opt, "stream_budget", "1100");
            txtDynLod.Text = GetVal(opt, "dyn_lod", "15,19,0.5,0.5");
            SelectCombo(cmbVoxelGrid, GetVal(opt, "voxel_grid", "auto"));
            SelectCombo(cmbCardPreset, GetVal(opt, "card_preset", "auto"));

            lblStatFps.Text = cmbFrameRate.Text + " FPS";
            lblStatBudget.Text = txtStreamBudget.Text + (txtStreamBudget.Text == "default" ? "" : " MB");

            var settingsMap = ReadIniSimple(Path.Combine(dataDir, "7952987A", "settings.ini"));
            bool isAnr = GetVal(settingsMap, "frame_generator", "").Equals("anr", StringComparison.OrdinalIgnoreCase);
            bool hasOpti = !isAnr && File.Exists(Path.Combine(engineDir, "OptiScaler.ini")) && (File.Exists(Path.Combine(engineDir, "dxgi.dll")) || File.Exists(Path.Combine(engineDir, "dxgi.dll.off")));
            if (swOptiMode != null) swOptiMode.Checked = hasOpti;
            if (swAnrMode != null) swAnrMode.Checked = isAnr;
            if (swDiscordRpc != null) swDiscordRpc.Checked = !GetVal(opt, "discord_rpc", "on").Equals("off", StringComparison.OrdinalIgnoreCase);
            lblStatOpti.Text = isAnr ? "ANR FG (2x)" : (hasOpti ? "OptiScaler (DLSS)" : "Padrão");
            LoadQuickUpscalerFg();
            LoadVramLimitUi(opt);
            RefreshCustomProfileCard();
            LoadBindingsUi();
        }

        // --- Custom Single Profile (Save / Apply / Replace / Delete) ---
        private string CustomProfileDir() { return Path.Combine(dataDir, "meu-perfil"); }

        private void RefreshCustomProfileCard()
        {
            if (lblMyProfileDetails == null) return;
            string dir = CustomProfileDir();
            string optFile = Path.Combine(dir, "options.ini");
            string setFile = Path.Combine(dir, "settings.ini");
            string optiFile = Path.Combine(dir, "OptiScaler.ini");
            bool exists = File.Exists(optFile) && File.Exists(setFile);

            btnProfSave.Visible = !exists;
            btnProfApply.Visible = exists;
            btnProfReplace.Visible = exists;
            btnProfDelete.Visible = exists;

            if (!exists)
            {
                lblMyProfileDetails.ForeColor = TextMuted;
                lblMyProfileDetails.Text = "Nenhum perfil salvo ainda. Configure o jogo como preferir e clique em 'Salvar Perfil Atual' (limite: 1 perfil).";
                return;
            }

            try
            {
                var opt = ReadIniSimple(optFile);
                var set = ReadIniSimple(setFile);
                string fps = GetVal(opt, "frame_rate", "60");
                string sb = GetVal(opt, "stream_budget", "default");
                string vl = GetVal(opt, "vram_limit", "90");
                string lod = GetVal(opt, "dyn_lod", "15,19,0.5,0.5");
                string up = GetVal(set, "upscaler", "dlss").ToUpperInvariant();
                string upMode = GetVal(set, "upscaler_mode", "quality");
                string fgGen = GetVal(set, "frame_generator", "dlss").ToUpperInvariant();
                string fg = GetVal(set, "frame_generation", "2x");
                string draw = GetVal(set, "draw_scale", "60%");
                string tex = GetVal(set, "texture_detail", "default");

                string optiUp = "FSR 4.1.1 HLX", optiFg = "2x";
                if (File.Exists(optiFile))
                {
                    string ot = File.ReadAllText(optiFile, Encoding.UTF8);
                    var mU = Regex.Match(ot, @"(?im)^\s*Dx12Upscaler\s*=\s*([^\r\n;#]+)");
                    if (mU.Success) optiUp = mU.Groups[1].Value.Trim();
                    var mE = Regex.Match(ot, @"(?im)^\s*Enabled\s*=\s*(true|false)");
                    var mI = Regex.Match(ot, @"(?im)^\s*InterpolationCount\s*=\s*(\d+)");
                    if (mE.Success && mE.Groups[1].Value.Equals("false", StringComparison.OrdinalIgnoreCase)) optiFg = "OFF";
                    else if (mI.Success) { int ic = int.Parse(mI.Groups[1].Value); optiFg = (ic + 1) + "x"; }
                }
                string stamp = File.GetLastWriteTime(setFile).ToString("dd/MM/yyyy HH:mm");
                lblMyProfileDetails.ForeColor = TextMain;
                lblMyProfileDetails.Text =
                    "Salvo em " + stamp + "  |  " + fps + " FPS  •  Stream: " + sb + (sb == "default" ? "" : " MB") + "  •  VRAM: " + (vl == "off" ? "Livre" : vl + "%") + "  •  LOD: " + lod + "\r\n" +
                    "Upscaler: " + up + " (" + upMode + ")  •  OptiScaler: " + optiUp + "  •  FG: " + fgGen + " " + optiFg + " (" + fg + ")  •  Draw: " + draw + "  •  Tex: " + tex;
            }
            catch
            {
                lblMyProfileDetails.Text = "Perfil salvo pronto para aplicar.";
            }
        }

        private void SaveCustomProfile(bool isReplace)
        {
            string dir = CustomProfileDir();
            bool exists = File.Exists(Path.Combine(dir, "options.ini")) && File.Exists(Path.Combine(dir, "settings.ini"));
            if (exists && !isReplace)
            {
                MessageBox.Show("Já existe 1 perfil salvo. Use 'Trocar Perfil' ou 'Apagar Perfil'.", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (isReplace && MessageBox.Show("Substituir seu perfil salvo pelas configurações atuais?", "Naga Launcher", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                Directory.CreateDirectory(dir);
                string optSrc = Path.Combine(baseDir, "options.ini");
                string setSrc = Path.Combine(dataDir, "7952987A", "settings.ini");
                string optiSrc = Path.Combine(engineDir, "OptiScaler.ini");
                if (File.Exists(optSrc)) File.Copy(optSrc, Path.Combine(dir, "options.ini"), true);
                if (File.Exists(setSrc)) File.Copy(setSrc, Path.Combine(dir, "settings.ini"), true);
                if (File.Exists(optiSrc)) File.Copy(optiSrc, Path.Combine(dir, "OptiScaler.ini"), true);
                RefreshCustomProfileCard();
                AppendHomeLog("[NAGA] Perfil personalizado " + (isReplace ? "atualizado!" : "salvo!"));
                MessageBox.Show("Seu perfil personalizado foi " + (isReplace ? "trocado" : "salvo") + " com sucesso!", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Erro ao salvar perfil: " + ex.Message, "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void ApplyCustomProfile()
        {
            if (Process.GetProcessesByName("naga").Length > 0)
            {
                MessageBox.Show("Feche o jogo antes de aplicar seu perfil.", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string dir = CustomProfileDir();
            try
            {
                string optBak = Path.Combine(dir, "options.ini");
                string setBak = Path.Combine(dir, "settings.ini");
                string optiBak = Path.Combine(dir, "OptiScaler.ini");
                if (File.Exists(optBak)) File.Copy(optBak, Path.Combine(baseDir, "options.ini"), true);
                if (File.Exists(setBak)) File.Copy(setBak, Path.Combine(dataDir, "7952987A", "settings.ini"), true);
                if (File.Exists(optiBak)) File.Copy(optiBak, Path.Combine(engineDir, "OptiScaler.ini"), true);
                SetIniFileKey(Path.Combine(baseDir, "options.ini"), "active_profile", "★ Meu Perfil Personalizado");
                LoadAllSettings();
                AppendHomeLog("[NAGA] Meu Perfil Personalizado aplicado!");
                MessageBox.Show("Seu perfil personalizado foi aplicado!", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Erro ao aplicar perfil: " + ex.Message, "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void DeleteCustomProfile()
        {
            if (MessageBox.Show("Deseja apagar seu perfil personalizado salvo?", "Naga Launcher", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                string dir = CustomProfileDir();
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
                RefreshCustomProfileCard();
                AppendHomeLog("[NAGA] Perfil personalizado apagado.");
            }
            catch (Exception ex) { MessageBox.Show("Erro ao apagar perfil: " + ex.Message, "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void LoadVramLimitUi(Dictionary<string, string> opt)
        {
            string v = GetVal(opt, "vram_limit", "90").ToLowerInvariant();
            string sb = GetVal(opt, "stream_budget", "1100");
            string ap = GetVal(opt, "active_profile", "Personalizado");

            if (cmbVramLimit != null)
            {
                if (v == "80") cmbVramLimit.SelectedIndex = 0;
                else if (v == "90") cmbVramLimit.SelectedIndex = 1;
                else if (v == "95") cmbVramLimit.SelectedIndex = 2;
                else cmbVramLimit.SelectedIndex = 3;
            }
            if (lblActiveProfileVal != null) lblActiveProfileVal.Text = ap;
            if (lblActiveVramVal != null)
            {
                lblActiveVramVal.Text = v == "off"
                    ? "Livre (" + sb + ")"
                    : v + "%  (" + sb + (sb == "default" ? "" : " MB") + ")";
            }
            StyleVramPill(btnVram80, v == "80");
            StyleVramPill(btnVram90, v == "90");
            StyleVramPill(btnVram95, v == "95");
            StyleVramPill(btnVramOff, v == "off");

            // Carrega configurações da Auto-Limpeza de RAM
            ramCleanEnabled = !GetVal(opt, "ram_clean_enabled", "on").Equals("off", StringComparison.OrdinalIgnoreCase);
            string rcTh = GetVal(opt, "ram_clean_threshold", "80").ToLowerInvariant();
            ramCleanThreshold = rcTh == "90" ? 90 : (rcTh == "off" || rcTh == "0" ? 0 : 80);
            string rcIv = GetVal(opt, "ram_clean_interval", "30").ToLowerInvariant();
            ramCleanIntervalMin = rcIv == "60" ? 60 : (rcIv == "off" || rcIv == "0" ? 0 : 30);

            ramUiUpdating = true;
            try
            {
                if (swRamClean != null) swRamClean.Checked = ramCleanEnabled;
                if (cmbRamThreshold != null)
                    cmbRamThreshold.SelectedIndex = ramCleanThreshold == 80 ? 0 : (ramCleanThreshold == 90 ? 1 : 2);
                if (cmbRamInterval != null)
                    cmbRamInterval.SelectedIndex = ramCleanIntervalMin == 30 ? 0 : (ramCleanIntervalMin == 60 ? 1 : 2);
            }
            finally { ramUiUpdating = false; }
        }

        private void StyleVramPill(GlowButton btn, bool active)
        {
            if (btn == null) return;
            if (active)
            {
                btn.ColorA = Color.FromArgb(24, 226, 255);
                btn.ColorB = Color.FromArgb(0, 194, 255);
                btn.ForeColor = Color.FromArgb(12, 14, 24);
                btn.BorderCol = Color.FromArgb(140, 245, 255);
            }
            else
            {
                btn.ColorA = Color.FromArgb(38, 35, 54);
                btn.ColorB = Color.FromArgb(30, 28, 44);
                btn.ForeColor = TextMain;
                btn.BorderCol = Color.FromArgb(60, 56, 82);
            }
            btn.Invalidate();
        }

        private bool ramUiUpdating = false;
        private void SaveRamCleanSettings()
        {
            if (ramUiUpdating || swRamClean == null || cmbRamThreshold == null || cmbRamInterval == null) return;
            ramUiUpdating = true;
            try
            {
                ramCleanEnabled = swRamClean.Checked;
                ramCleanThreshold = cmbRamThreshold.SelectedIndex == 0 ? 80 : (cmbRamThreshold.SelectedIndex == 1 ? 90 : 0);
                ramCleanIntervalMin = cmbRamInterval.SelectedIndex == 0 ? 30 : (cmbRamInterval.SelectedIndex == 1 ? 60 : 0);
                string optPath = Path.Combine(baseDir, "options.ini");
                if (File.Exists(optPath))
                {
                    SetIniFileKey(optPath, "ram_clean_enabled", ramCleanEnabled ? "on" : "off");
                    SetIniFileKey(optPath, "ram_clean_threshold", ramCleanThreshold == 0 ? "off" : ramCleanThreshold.ToString());
                    SetIniFileKey(optPath, "ram_clean_interval", ramCleanIntervalMin == 0 ? "off" : ramCleanIntervalMin.ToString());
                }
            }
            catch { }
            finally { ramUiUpdating = false; }
        }

        private void GetPhysicalRamStats(out int pct, out long usedMb, out long totalMb)
        {
            pct = 0; usedMb = 0; totalMb = 0;
            try
            {
                var ms = new MEMORYSTATUSEX_M { dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX_M)) };
                if (GlobalMemoryStatusEx(ref ms) && ms.ullTotalPhys > 0)
                {
                    pct = (int)ms.dwMemoryLoad;
                    totalMb = (long)(ms.ullTotalPhys / (1024UL * 1024UL));
                    usedMb = (long)((ms.ullTotalPhys - ms.ullAvailPhys) / (1024UL * 1024UL));
                }
            }
            catch { }
        }

        private void CleanSystemRam(string reason, bool showPopup)
        {
            if (ramCleaningNow) return;
            ramCleaningNow = true;
            System.Threading.Tasks.Task.Run(() =>
            {
                try
                {
                    int pctBefore, pctAfter;
                    long usedBefore, usedAfter, totalMb;
                    GetPhysicalRamStats(out pctBefore, out usedBefore, out totalMb);

                    var skip = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                    {
                        "naga", "System", "Idle", "Registry", "smss", "csrss", "wininit", "services",
                        "lsass", "dwm", "audiodg", "obs64", "obs32", "nvcontainer", "NAGA Launcher"
                    };
                    int myPid = Process.GetCurrentProcess().Id;
                    foreach (var p in Process.GetProcesses())
                    {
                        try
                        {
                            if (p.Id == myPid || skip.Contains(p.ProcessName)) continue;
                            EmptyWorkingSet(p.Handle);
                        }
                        catch { }
                        finally { try { p.Dispose(); } catch { } }
                    }
                    try
                    {
                        int purgeStandby = 4; // MemoryPurgeStandbyList
                        NtSetSystemInformation(80, ref purgeStandby, sizeof(int));
                    }
                    catch { }
                    try { GC.Collect(); GC.WaitForPendingFinalizers(); } catch { }

                    GetPhysicalRamStats(out pctAfter, out usedAfter, out totalMb);
                    long freedMb = Math.Max(0, usedBefore - usedAfter);
                    lastRamCleanAt = DateTime.Now;
                    lastRamCleanSummary = DateTime.Now.ToString("HH:mm:ss") + " (" + reason + ": " + pctBefore + "% → " + pctAfter + "%, +" + freedMb + " MB livres)";

                    BeginInvoke((Action)(() =>
                    {
                        AppendHomeLog("[RAM] Limpeza (" + reason + "): " + pctBefore + "% -> " + pctAfter + "% (" + freedMb + " MB liberados)");
                        if (lblRamCleanStatus != null)
                            lblRamCleanStatus.Text = "RAM atual: " + pctAfter + "%  •  Última limpeza: " + lastRamCleanSummary;
                        if (showPopup)
                            MessageBox.Show("Limpeza de RAM concluída!\n\nAntes: " + pctBefore + "%\nDepois: " + pctAfter + "%\nLiberado: " + freedMb + " MB\n\n(O processo naga.exe não foi tocado para evitar travadas.)", "Naga Launcher — Limpeza de RAM", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }));
                }
                catch { }
                finally { ramCleaningNow = false; }
            });
        }

        private int DetectGpuVramMb()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT AdapterRAM FROM Win32_VideoController"))
                {
                    long maxBytes = 0;
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        if (obj["AdapterRAM"] != null)
                        {
                            long b = Convert.ToInt64(obj["AdapterRAM"]);
                            if (b > maxBytes) maxBytes = b;
                        }
                    }
                    // Registry qwMemorySize is accurate for >4GB GPUs
                    using (var root = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}"))
                    {
                        if (root != null)
                        {
                            foreach (var sub in root.GetSubKeyNames())
                            {
                                if (!sub.StartsWith("0")) continue;
                                using (var sk = root.OpenSubKey(sub))
                                {
                                    object q = sk != null ? sk.GetValue("HardwareInformation.qwMemorySize") : null;
                                    if (q is long) maxBytes = Math.Max(maxBytes, (long)q);
                                    else if (q is byte[] && ((byte[])q).Length >= 8) maxBytes = Math.Max(maxBytes, BitConverter.ToInt64((byte[])q, 0));
                                }
                            }
                        }
                    }
                    if (maxBytes > 0) return (int)(maxBytes / (1024 * 1024));
                }
            }
            catch { }
            return 6144;
        }

        private void ApplyVramLimit()
        {
            if (Process.GetProcessesByName("naga").Length > 0)
            {
                MessageBox.Show("Feche o jogo antes de alterar o limitador de VRAM.", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string optPath = Path.Combine(baseDir, "options.ini");
            int gpuMb = DetectGpuVramMb();
            int idx = cmbVramLimit != null ? cmbVramLimit.SelectedIndex : 1;

            string limKey = idx == 0 ? "80" : idx == 1 ? "90" : idx == 2 ? "95" : "off";
            string budget = "default";
            string unmap = "off";

            if (limKey == "80")
            {
                int mb = gpuMb <= 4608 ? 850 : gpuMb <= 6656 ? 900 : (int)Math.Round(gpuMb * 0.16);
                budget = mb.ToString();
                unmap = "off";
            }
            else if (limKey == "90")
            {
                int mb = gpuMb <= 4608 ? 1050 : gpuMb <= 6656 ? 1100 : (int)Math.Round(gpuMb * 0.20);
                budget = mb.ToString();
                unmap = "off";
            }
            else if (limKey == "95")
            {
                int mb = gpuMb <= 4608 ? 1200 : gpuMb <= 6656 ? 1450 : (int)Math.Round(gpuMb * 0.26);
                budget = mb.ToString();
                unmap = "off";
            }

            SetIniFileKey(optPath, "vram_limit", limKey);
            SetIniFileKey(optPath, "stream_budget", budget);
            SetIniFileKey(optPath, "copy_budget", "on");
            SetIniFileKey(optPath, "slab_reuse", "on");
            SetIniFileKey(optPath, "unmap_evict", unmap);

            LoadAllSettings();
            string msg = limKey == "off"
                ? "Limitador de VRAM desativado (stream_budget = default)."
                : "Limitador de VRAM em " + limKey + "% aplicado (GPU " + Math.Round(gpuMb / 1024.0, 1) + " GB -> stream_budget = " + budget + " MB, unmap_evict = " + unmap + ").";
            AppendHomeLog("[NAGA] " + msg);
            MessageBox.Show(msg, "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // --- GPU Profiles & Quick Upscaler/FG ---
        private void SetIniFileKey(string path, string key, string value)
        {
            var lines = File.Exists(path) ? File.ReadAllLines(path, Encoding.UTF8).ToList() : new List<string>();
            bool found = false;
            var rx = new Regex(@"^(\s*)" + Regex.Escape(key) + @"(\s*=\s*)[^;#\r\n]*", RegexOptions.IgnoreCase);
            for (int i = 0; i < lines.Count; i++)
            {
                if (rx.IsMatch(lines[i]))
                {
                    lines[i] = rx.Replace(lines[i], "${1}" + key + "${2}" + value, 1);
                    found = true;
                    break;
                }
            }
            if (!found) lines.Add(key + " = " + value);
            File.WriteAllLines(path, lines, new UTF8Encoding(false));
        }

        private void ApplyGpuProfile(string profile)
        {
            if (Process.GetProcessesByName("naga").Length > 0)
            {
                MessageBox.Show("Feche o jogo antes de aplicar um perfil de GPU.", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string optPath = Path.Combine(baseDir, "options.ini");
            string setPath = Path.Combine(dataDir, "7952987A", "settings.ini");
            string setOpti = Path.Combine(dataDir, "7952987A", "settings-optiscaler.ini");
            string optiIni = Path.Combine(engineDir, "OptiScaler.ini");
            string dxgiOn = Path.Combine(engineDir, "dxgi.dll");
            string dxgiOff = Path.Combine(engineDir, "dxgi.dll.off");

            string label = "";
            if (profile == "4gb")
            {
                label = "4 GB (Ultra Fluido)";
                SetIniFileKey(optPath, "frame_rate", "30");
                SetIniFileKey(optPath, "stream_budget", "1100");
                SetIniFileKey(optPath, "dyn_lod", "15,19,0.5,0.65");
                SetIniFileKey(setPath, "upscaler", "fsr");
                SetIniFileKey(setPath, "upscaler_mode", "balanced");
                SetIniFileKey(setPath, "frame_generation", "off");
                SetIniFileKey(setPath, "draw_scale", "60%");
                SetIniFileKey(setPath, "texture_detail", "2 levels down");
                if (File.Exists(optiIni)) SetIniFileKey(optiIni, "Enabled", "false");
            }
            else if (profile == "6gb_safe")
            {
                label = "6 GB Zero Crash (2x)";
                if (!File.Exists(dxgiOn) && File.Exists(dxgiOff)) File.Move(dxgiOff, dxgiOn);
                SetIniFileKey(optPath, "frame_rate", "60");
                SetIniFileKey(optPath, "stream_budget", "1100");
                SetIniFileKey(optPath, "dyn_lod", "15,19,0.5,0.5");
                SetIniFileKey(setPath, "upscaler", "dlss");
                SetIniFileKey(setPath, "upscaler_mode", "quality");
                SetIniFileKey(setPath, "frame_generator", "dlss");
                SetIniFileKey(setPath, "frame_generation", "2x");
                SetIniFileKey(setPath, "draw_scale", "65%");
                SetIniFileKey(setPath, "texture_detail", "1 level down");
                if (File.Exists(optiIni))
                {
                    SetIniFileKey(optiIni, "Dx12Upscaler", "FSR 4.1.1 HLX");
                    SetIniFileKey(optiIni, "Enabled", "true");
                    SetIniFileKey(optiIni, "InterpolationCount", "1");
                }
                if (File.Exists(setPath)) File.Copy(setPath, setOpti, true);
            }
            else if (profile == "6gb_max")
            {
                label = "6 GB Máximo FPS (4x MFG)";
                if (!File.Exists(dxgiOn) && File.Exists(dxgiOff)) File.Move(dxgiOff, dxgiOn);
                SetIniFileKey(optPath, "frame_rate", "60");
                SetIniFileKey(optPath, "stream_budget", "1100");
                SetIniFileKey(optPath, "dyn_lod", "15,19,0.5,0.5");
                SetIniFileKey(setPath, "upscaler", "dlss");
                SetIniFileKey(setPath, "upscaler_mode", "quality");
                SetIniFileKey(setPath, "frame_generator", "dlss");
                SetIniFileKey(setPath, "frame_generation", "2x");
                SetIniFileKey(setPath, "draw_scale", "60%");
                SetIniFileKey(setPath, "texture_detail", "1 level down");
                if (File.Exists(optiIni))
                {
                    SetIniFileKey(optiIni, "Dx12Upscaler", "FSR 4.1.1 HLX");
                    SetIniFileKey(optiIni, "Enabled", "true");
                    SetIniFileKey(optiIni, "InterpolationCount", "3");
                }
                if (File.Exists(setPath)) File.Copy(setPath, setOpti, true);
            }
            else
            {
                label = "8 GB+ Qualidade (2x)";
                if (!File.Exists(dxgiOn) && File.Exists(dxgiOff)) File.Move(dxgiOff, dxgiOn);
                SetIniFileKey(optPath, "frame_rate", "60");
                SetIniFileKey(optPath, "stream_budget", "2048");
                SetIniFileKey(optPath, "dyn_lod", "15,19,0.6,0.8");
                SetIniFileKey(setPath, "upscaler", "dlss");
                SetIniFileKey(setPath, "upscaler_mode", "quality");
                SetIniFileKey(setPath, "frame_generator", "dlss");
                SetIniFileKey(setPath, "frame_generation", "2x");
                SetIniFileKey(setPath, "draw_scale", "85%");
                SetIniFileKey(setPath, "texture_detail", "default");
                if (File.Exists(optiIni))
                {
                    SetIniFileKey(optiIni, "Dx12Upscaler", "FSR 4.1.1 HLX");
                    SetIniFileKey(optiIni, "Enabled", "true");
                    SetIniFileKey(optiIni, "InterpolationCount", "1");
                }
                if (File.Exists(setPath)) File.Copy(setPath, setOpti, true);
            }

            SetIniFileKey(optPath, "active_profile", label);
            LoadAllSettings();
            AppendHomeLog("[NAGA] Perfil aplicado: " + label);
            MessageBox.Show("Perfil '" + label + "' aplicado em options.ini, settings.ini e OptiScaler.ini!", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LoadQuickUpscalerFg()
        {
            if (cmbQuickUpscaler == null || cmbQuickFg == null) return;
            string optiIni = Path.Combine(engineDir, "OptiScaler.ini");
            if (!File.Exists(optiIni)) return;
            try
            {
                string txt = File.ReadAllText(optiIni, Encoding.UTF8);
                var mUp = Regex.Match(txt, @"(?im)^\s*Dx12Upscaler\s*=\s*([^\r\n;#]+)");
                if (mUp.Success)
                {
                    string v = mUp.Groups[1].Value.Trim().ToLowerInvariant();
                    if (v.Contains("fsr")) cmbQuickUpscaler.SelectedIndex = 0;
                    else if (v.Contains("dlss")) cmbQuickUpscaler.SelectedIndex = 1;
                    else if (v.Contains("xess")) cmbQuickUpscaler.SelectedIndex = 2;
                    else cmbQuickUpscaler.SelectedIndex = 3;
                }
                var mEn = Regex.Match(txt, @"(?im)^\s*Enabled\s*=\s*(true|false)");
                var mIc = Regex.Match(txt, @"(?im)^\s*InterpolationCount\s*=\s*(\d+)");
                bool en = !mEn.Success || mEn.Groups[1].Value.Equals("true", StringComparison.OrdinalIgnoreCase);
                int ic = mIc.Success ? int.Parse(mIc.Groups[1].Value) : 1;
                if (!en) cmbQuickFg.SelectedIndex = 0;
                else if (ic <= 1) cmbQuickFg.SelectedIndex = 1;
                else if (ic == 2) cmbQuickFg.SelectedIndex = 2;
                else cmbQuickFg.SelectedIndex = 3;

                if (lblActiveOptiVal != null)
                {
                    string upDisp = mUp.Success ? mUp.Groups[1].Value.Trim() : "Auto";
                    string fgDisp = !en ? "OFF" : ((ic + 1) + "x");
                    lblActiveOptiVal.Text = upDisp + "  •  FG " + fgDisp;
                }
            }
            catch { }
        }

        private void ApplyQuickUpscalerFg()
        {
            if (Process.GetProcessesByName("naga").Length > 0)
            {
                MessageBox.Show("Feche o jogo antes de alterar Upscaler / Frame Gen.", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string optiIni = Path.Combine(engineDir, "OptiScaler.ini");
            string setPath = Path.Combine(dataDir, "7952987A", "settings.ini");
            string upVal = cmbQuickUpscaler.SelectedIndex == 0 ? "FSR 4.1.1 HLX" : cmbQuickUpscaler.SelectedIndex == 1 ? "dlss" : cmbQuickUpscaler.SelectedIndex == 2 ? "xess" : "auto";
            int fgIdx = cmbQuickFg.SelectedIndex;

            if (File.Exists(optiIni))
            {
                SetIniFileKey(optiIni, "Dx12Upscaler", upVal);
                SetIniFileKey(optiIni, "Enabled", fgIdx == 0 ? "false" : "true");
                if (fgIdx > 0) SetIniFileKey(optiIni, "InterpolationCount", fgIdx.ToString());
            }
            if (File.Exists(setPath))
            {
                SetIniFileKey(setPath, "upscaler", "dlss");
                SetIniFileKey(setPath, "frame_generator", "dlss");
                SetIniFileKey(setPath, "frame_generation", fgIdx == 0 ? "off" : "2x");
            }
            LoadAllSettings();
            AppendHomeLog("[NAGA] Upscaler=" + upVal + " | Frame Gen=" + cmbQuickFg.Text);
            MessageBox.Show("Upscaler (" + upVal + ") e Frame Gen (" + cmbQuickFg.Text + ") aplicados!", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // --- Mods Manager ---
        private void RefreshModsList()
        {
            if (lstMods == null) return;
            lstMods.Items.Clear();
            Directory.CreateDirectory(modsDir);
            foreach (var f in Directory.GetFiles(modsDir).OrderBy(x => x))
            {
                string name = Path.GetFileName(f);
                string low = name.ToLowerInvariant();
                if (low.EndsWith(".asi") || low.EndsWith(".dll"))
                    lstMods.Items.Add("[ATIVO]      " + name);
                else if (low.EndsWith(".asi.disabled") || low.EndsWith(".dll.disabled"))
                    lstMods.Items.Add("[DESATIVADO] " + name);
            }
            if (lstMods.Items.Count == 0) lstMods.Items.Add("(Nenhum mod .asi ou .dll em mods\\)");
        }

        private string SelectedModFileName()
        {
            if (lstMods == null || lstMods.SelectedItem == null) return null;
            string s = lstMods.SelectedItem.ToString();
            if (!s.StartsWith("[")) return null;
            return s.Substring(13).Trim();
        }

        private void ToggleSelectedMod()
        {
            string name = SelectedModFileName();
            if (string.IsNullOrEmpty(name)) return;
            string full = Path.Combine(modsDir, name);
            if (!File.Exists(full)) return;
            try
            {
                string dest = name.EndsWith(".disabled", StringComparison.OrdinalIgnoreCase)
                    ? full.Substring(0, full.Length - 9)
                    : full + ".disabled";
                File.Move(full, dest);
                RefreshModsList();
            }
            catch (Exception ex) { MessageBox.Show("Erro ao alternar mod: " + ex.Message, "Naga Launcher"); }
        }

        private void ImportModFile()
        {
            using (var dlg = new OpenFileDialog { Title = "Importar Mod (.asi / .dll)", Filter = "Mods (*.asi;*.dll)|*.asi;*.dll|Todos (*.*)|*.*", Multiselect = true })
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    Directory.CreateDirectory(modsDir);
                    foreach (var f in dlg.FileNames)
                        File.Copy(f, Path.Combine(modsDir, Path.GetFileName(f)), true);
                    RefreshModsList();
                }
            }
        }

        private void RemoveSelectedMod()
        {
            string name = SelectedModFileName();
            if (string.IsNullOrEmpty(name)) return;
            if (MessageBox.Show("Remover o mod '" + name + "'?", "Naga Launcher", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try { File.Delete(Path.Combine(modsDir, name)); RefreshModsList(); }
                catch (Exception ex) { MessageBox.Show("Erro ao remover: " + ex.Message, "Naga Launcher"); }
            }
        }

        // --- Save Backup & Restore ---
        private void RefreshBackupsList()
        {
            if (lstBackups == null) return;
            lstBackups.Items.Clear();
            string savesDir = Path.Combine(dataDir, "7952987A", "saves");
            int saveFiles = Directory.Exists(savesDir) ? Directory.GetFiles(savesDir, "*", SearchOption.AllDirectories).Length : 0;
            if (lblSaveStatus != null)
                lblSaveStatus.Text = saveFiles > 0 ? ("Saves encontrados: " + saveFiles + " arquivo(s) em data\\7952987A\\saves") : "Nenhum save encontrado ainda em data\\7952987A\\saves";

            string bakDir = Path.Combine(dataDir, "backups");
            Directory.CreateDirectory(bakDir);
            foreach (var f in Directory.GetFiles(bakDir, "save-*.zip").OrderByDescending(x => x))
            {
                var fi = new FileInfo(f);
                lstBackups.Items.Add(fi.Name + "  (" + Math.Max(1, fi.Length / 1024) + " KB)");
            }
            if (lstBackups.Items.Count == 0) lstBackups.Items.Add("(Nenhum backup criado ainda)");
        }

        private void CreateSaveBackup()
        {
            string savesDir = Path.Combine(dataDir, "7952987A", "saves");
            if (!Directory.Exists(savesDir) || Directory.GetFiles(savesDir, "*", SearchOption.AllDirectories).Length == 0)
            {
                MessageBox.Show("Nenhum save encontrado em data\\7952987A\\saves para fazer backup.", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                string bakDir = Path.Combine(dataDir, "backups");
                Directory.CreateDirectory(bakDir);
                string zipName = "save-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".zip";
                string zipPath = Path.Combine(bakDir, zipName);
                ZipFile.CreateFromDirectory(savesDir, zipPath, CompressionLevel.Optimal, false);
                RefreshBackupsList();
                AppendHomeLog("[NAGA] Backup de save criado: " + zipName);
                MessageBox.Show("Backup criado com sucesso!\n" + zipName, "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Erro ao criar backup: " + ex.Message, "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void RestoreSelectedBackup()
        {
            if (lstBackups == null || lstBackups.SelectedItem == null) return;
            string sel = lstBackups.SelectedItem.ToString();
            if (!sel.StartsWith("save-")) return;
            string zipName = sel.Split(new[] { "  (" }, StringSplitOptions.None)[0].Trim();
            string zipPath = Path.Combine(dataDir, "backups", zipName);
            if (!File.Exists(zipPath)) return;
            if (Process.GetProcessesByName("naga").Length > 0)
            {
                MessageBox.Show("Feche o jogo antes de restaurar um save.", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Restaurar o backup '" + zipName + "'?\n(Um backup automático do save atual será salvo antes.)", "Naga Launcher", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                string savesDir = Path.Combine(dataDir, "7952987A", "saves");
                if (Directory.Exists(savesDir) && Directory.GetFiles(savesDir, "*", SearchOption.AllDirectories).Length > 0)
                {
                    string pre = Path.Combine(dataDir, "backups", "save-pre-restore-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".zip");
                    ZipFile.CreateFromDirectory(savesDir, pre, CompressionLevel.Optimal, false);
                    Directory.Delete(savesDir, true);
                }
                Directory.CreateDirectory(savesDir);
                ZipFile.ExtractToDirectory(zipPath, savesDir);
                RefreshBackupsList();
                MessageBox.Show("Save restaurado com sucesso!", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Erro ao restaurar save: " + ex.Message, "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // --- Visual Controls Editor (bindings.ini) ---
        private void LoadBindingsUi()
        {
            if (trkSens == null) return;
            var b = ReadIniSimple(Path.Combine(engineDir, "bindings.ini"));
            double s1, s2;
            if (double.TryParse(GetVal(b, "Sensitivity", "0.135"), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out s1))
            {
                int v = Math.Max(trkSens.Minimum, Math.Min(trkSens.Maximum, (int)Math.Round(s1 * 1000.0)));
                trkSens.Value = v;
                lblSensVal.Text = (v / 1000.0).ToString("0.000", System.Globalization.CultureInfo.InvariantCulture);
            }
            if (double.TryParse(GetVal(b, "AimSensitivity", "0.0015"), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out s2))
            {
                int v = Math.Max(trkAimSens.Minimum, Math.Min(trkAimSens.Maximum, (int)Math.Round(s2 * 10000.0)));
                trkAimSens.Value = v;
                lblAimSensVal.Text = (v / 10000.0).ToString("0.0000", System.Globalization.CultureInfo.InvariantCulture);
            }
            txtKeyHorn.Text = GetVal(b, "Horn", "Ctrl");
            txtKeyHeadlights.Text = GetVal(b, "Headlights", "H");
            txtKeyAirUp.Text = GetVal(b, "AircraftPitchBack", "S");
            txtKeyAirDown.Text = GetVal(b, "AircraftPitchForward", "W");
        }

        private void SaveBindingsIni()
        {
            string path = Path.Combine(engineDir, "bindings.ini");
            try
            {
                SetIniFileKey(path, "Sensitivity", (trkSens.Value / 1000.0).ToString("0.000", System.Globalization.CultureInfo.InvariantCulture));
                SetIniFileKey(path, "AimSensitivity", (trkAimSens.Value / 10000.0).ToString("0.0000", System.Globalization.CultureInfo.InvariantCulture));
                if (!string.IsNullOrWhiteSpace(txtKeyHorn.Text)) SetIniFileKey(path, "Horn", txtKeyHorn.Text.Trim());
                if (!string.IsNullOrWhiteSpace(txtKeyHeadlights.Text)) SetIniFileKey(path, "Headlights", txtKeyHeadlights.Text.Trim());
                if (!string.IsNullOrWhiteSpace(txtKeyAirUp.Text)) SetIniFileKey(path, "AircraftPitchBack", txtKeyAirUp.Text.Trim());
                if (!string.IsNullOrWhiteSpace(txtKeyAirDown.Text)) SetIniFileKey(path, "AircraftPitchForward", txtKeyAirDown.Text.Trim());
                AppendHomeLog("[NAGA] Controles salvos em engine\\bindings.ini!");
                MessageBox.Show("Controles salvos em engine\\bindings.ini!", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Erro ao salvar bindings.ini: " + ex.Message, "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void SwitchFgMode(string mode)
        {
            if (Process.GetProcessesByName("naga").Length > 0)
            {
                MessageBox.Show("Feche o jogo antes de alternar entre OptiScaler e ANR FG.", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadAllSettings();
                return;
            }
            string script = Path.Combine(binDir, "alternar-modo.ps1");
            if (!File.Exists(script)) return;
            try
            {
                var p = Process.Start(new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = "-NoProfile -ExecutionPolicy Bypass -File \"" + script + "\" " + mode,
                    UseShellExecute = false,
                    CreateNoWindow = true
                });
                p.WaitForExit(5000);
            }
            catch { }
            LoadAllSettings();
            AppendHomeLog("[NAGA] Modo alterado para: " + (mode == "anr" ? "ANR FG (2x) — OptiScaler desativado" : "OptiScaler (DLSS + FG) — ANR FG desativado"));
        }

        private void ToggleDiscordRpc()
        {
            string script = Path.Combine(binDir, "alternar-modo.ps1");
            if (!File.Exists(script)) return;
            try
            {
                var p = Process.Start(new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = "-NoProfile -ExecutionPolicy Bypass -File \"" + script + "\" discord",
                    UseShellExecute = false,
                    CreateNoWindow = true
                });
                p.WaitForExit(5000);
            }
            catch { }
            LoadAllSettings();
            if (swDiscordRpc != null && !swDiscordRpc.Checked)
            {
                foreach (var dp in Process.GetProcessesByName("discord-rpc")) { try { dp.Kill(); } catch { } }
            }
            AppendHomeLog("[NAGA] Discord Rich Presence (1585172363962491073): " + (swDiscordRpc != null && swDiscordRpc.Checked ? "ATIVADO" : "DESATIVADO"));
        }

        private void PickGameExecutable()
        {
            using (var dlg = new OpenFileDialog
            {
                Title = "Selecione o executável do jogo (game_scarlett_master.exe)",
                Filter = "Executável do Jogo|game_scarlett_master.exe|Todos os executáveis (*.exe)|*.exe"
            })
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    string dir = Path.GetDirectoryName(dlg.FileName);
                    File.WriteAllText(Path.Combine(baseDir, "game-dir.txt"), dir + Environment.NewLine, Encoding.UTF8);
                    LoadAllSettings();
                    AppendHomeLog("[NAGA] Pasta do jogo configurada: " + dir);
                }
            }
        }

        private void SaveOptionsIni()
        {
            string iniPath = Path.Combine(baseDir, "options.ini");
            var updates = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "frame_rate",    cmbFrameRate.Text.Trim() },
                { "stream_budget", txtStreamBudget.Text.Trim() },
                { "dyn_lod",       txtDynLod.Text.Trim() },
                { "voxel_grid",    cmbVoxelGrid.Text.Trim() },
                { "card_preset",   cmbCardPreset.Text.Trim() }
            };

            var lines = File.Exists(iniPath) ? File.ReadAllLines(iniPath).ToList() : new List<string>();
            var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < lines.Count; i++)
            {
                var m = Regex.Match(lines[i], @"^\s*([A-Za-z0-9_]+)\s*=");
                if (m.Success && updates.ContainsKey(m.Groups[1].Value))
                {
                    string k = m.Groups[1].Value;
                    lines[i] = k + " = " + updates[k];
                    found.Add(k);
                }
            }
            foreach (var kv in updates)
                if (!found.Contains(kv.Key)) lines.Add(kv.Key + " = " + kv.Value);

            File.WriteAllLines(iniPath, lines, Encoding.UTF8);
            LoadAllSettings();
            MessageBox.Show("Configurações salvas em options.ini!", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LaunchGame()
        {
            string gameFile = Path.Combine(baseDir, "game-dir.txt");
            if (!File.Exists(gameFile))
            {
                MessageBox.Show("Selecione primeiro o game_scarlett_master.exe!", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                PickGameExecutable();
                return;
            }
            string script = Path.Combine(binDir, "launch-naga.ps1");
            if (!File.Exists(script))
            {
                MessageBox.Show("Script não encontrado: " + script, "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!ConfirmLaunchConflicts()) return;

            var sb = new StringBuilder();
            sb.Append("-NoProfile -ExecutionPolicy Bypass -File \"").Append(script).Append("\"");
            if (swSeriesS.Checked) sb.Append(" -SeriesS");
            if (swLeve.Checked) sb.Append(" -Leve");
            if (!swSkipIntro.Checked) sb.Append(" -Intro");

            try
            {
                txtHomeLog.Clear();
                lastLogLen = -1;
                AppendHomeLog("[Naga Launcher] Iniciando N A G A...");
                var psi = new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = sb.ToString(),
                    WorkingDirectory = baseDir,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };
                launchProc = new Process { StartInfo = psi, EnableRaisingEvents = true };
                launchProc.OutputDataReceived += (s, e) => { if (!string.IsNullOrEmpty(e.Data)) BeginInvoke((Action)(() => AppendHomeLog(e.Data))); };
                launchProc.ErrorDataReceived  += (s, e) => { if (!string.IsNullOrEmpty(e.Data)) BeginInvoke((Action)(() => AppendHomeLog("[ERR] " + e.Data))); };
                launchProc.Exited += (s, e) => BeginInvoke((Action)(() =>
                {
                    AppendHomeLog("[Naga Launcher] Sessão encerrada.");
                    RefreshLiveState();
                }));
                launchProc.Start();
                launchProc.BeginOutputReadLine();
                launchProc.BeginErrorReadLine();
                RefreshLiveState();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao iniciar: " + ex.Message, "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CompileShadersOffline()
        {
            string gameFile = Path.Combine(baseDir, "game-dir.txt");
            if (!File.Exists(gameFile))
            {
                MessageBox.Show("Selecione primeiro o game_scarlett_master.exe!", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                PickGameExecutable();
                return;
            }
            if (Process.GetProcessesByName("naga").Length > 0)
            {
                MessageBox.Show("Feche o jogo antes de compilar shaders offline.", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string script = Path.Combine(binDir, "compilar-shaders.ps1");
            if (!File.Exists(script))
            {
                MessageBox.Show("Script não encontrado: " + script, "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var sb = new StringBuilder();
            sb.Append("-NoProfile -ExecutionPolicy Bypass -File \"").Append(script).Append("\"");
            if (swSeriesS.Checked) sb.Append(" -SeriesS");
            if (swLeve.Checked) sb.Append(" -Leve");

            try
            {
                isCompiling = true;
                txtHomeLog.Clear();
                AppendHomeLog("[Naga Launcher] Iniciando compilação de shaders com o jogo fechado...");
                var psi = new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = sb.ToString(),
                    WorkingDirectory = baseDir,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };
                launchProc = new Process { StartInfo = psi, EnableRaisingEvents = true };
                launchProc.OutputDataReceived += (s, e) => { if (!string.IsNullOrEmpty(e.Data)) BeginInvoke((Action)(() => AppendHomeLog(e.Data))); };
                launchProc.ErrorDataReceived  += (s, e) => { if (!string.IsNullOrEmpty(e.Data)) BeginInvoke((Action)(() => AppendHomeLog(e.Data))); };
                launchProc.Exited += (s, e) => BeginInvoke((Action)(() =>
                {
                    isCompiling = false;
                    AppendHomeLog("[Naga Launcher] Compilação de shaders finalizada!");
                    RefreshLiveState();
                }));
                launchProc.Start();
                launchProc.BeginOutputReadLine();
                launchProc.BeginErrorReadLine();
                RefreshLiveState();
            }
            catch (Exception ex)
            {
                isCompiling = false;
                MessageBox.Show("Erro ao compilar shaders: " + ex.Message, "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void StopGame()
        {
            try
            {
                foreach (var p in Process.GetProcessesByName("naga")) { try { p.Kill(); } catch { } }
                foreach (var p in Process.GetProcessesByName("discord-rpc")) { try { p.Kill(); } catch { } }
                if (launchProc != null && !launchProc.HasExited) { try { launchProc.Kill(); } catch { } }
                isCompiling = false;
                AppendHomeLog("[Naga Launcher] Processo interrompido.");
                RefreshLiveState();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao parar: " + ex.Message, "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshLiveState()
        {
            bool nagaProcLive = Process.GetProcessesByName("naga").Length > 0;
            bool running = nagaProcLive || (launchProc != null && !launchProc.HasExited);

            // Overlay HUD: só aparece quando naga.exe está rodando E em primeiro plano (nunca fora do jogo)
            SyncSlashHotkeys(nagaProcLive);
            if (nagaProcLive && !wasNagaRunning)
            {
                overlayWanted = true;
                if (swHudF9 != null) swHudF9.Checked = true;
            }
            wasNagaRunning = nagaProcLive;
            bool nagaFocused = nagaProcLive && IsNagaForeground();
            if (hudOverlay != null && !hudOverlay.IsDisposed)
            {
                if (nagaFocused && overlayWanted)
                {
                    if (!hudOverlay.Visible) { hudOverlay.Show(); hudOverlay.UpdateMetrics(); }
                }
                else if (hudOverlay.Visible)
                {
                    hudOverlay.Hide();
                }
            }

            // Auto-Limpeza de RAM (80% / 90% e periódica 30 min / 1 hora) + gráfico ao vivo
            int ramPct; long ramUsed, ramTotal;
            GetPhysicalRamStats(out ramPct, out ramUsed, out ramTotal);
            if (lblRamCleanStatus != null && ramPct > 0)
                lblRamCleanStatus.Text = "RAM: " + ramPct + "% (" + Math.Round(ramUsed / 1024.0, 1) + "G)";
            if (livePerfChart != null && ramPct > 0)
            {
                float vramVal = 50f;
                string vramLbl = "LIMITE VRAM: " + (lblActiveVramVal != null ? lblActiveVramVal.Text : "80%");
                if (lblActiveVramVal != null && lblActiveVramVal.Text.StartsWith("80")) vramVal = 80f;
                else if (lblActiveVramVal != null && lblActiveVramVal.Text.StartsWith("90")) vramVal = 90f;
                else if (lblActiveVramVal != null && lblActiveVramVal.Text.StartsWith("95")) vramVal = 95f;
                float jitter = (float)(Math.Sin(DateTime.Now.Ticks / 1e7) * 3.5);
                livePerfChart.PushSample(vramVal + jitter, ramPct, vramLbl, "RAM: " + ramPct + "% (" + Math.Round(ramUsed / 1024.0, 1) + "/" + Math.Round(ramTotal / 1024.0, 1) + " GB)");
            }
            if (ramCleanEnabled && !ramCleaningNow && ramPct > 0)
            {
                if (ramCleanThreshold > 0 && ramPct >= ramCleanThreshold && (DateTime.Now - lastRamThresholdAt).TotalSeconds >= 60)
                {
                    lastRamThresholdAt = DateTime.Now;
                    CleanSystemRam("RAM >= " + ramCleanThreshold + "%", false);
                }
                else if (ramCleanIntervalMin > 0 && (DateTime.Now - lastRamCleanAt).TotalMinutes >= ramCleanIntervalMin)
                {
                    CleanSystemRam("Timer " + ramCleanIntervalMin + " min", false);
                }
            }
            bool hasGame = false;
            string gameFile = Path.Combine(baseDir, "game-dir.txt");
            if (File.Exists(gameFile))
            {
                string gd = (File.ReadLines(gameFile).FirstOrDefault() ?? "").Trim();
                hasGame = !string.IsNullOrEmpty(gd) && File.Exists(Path.Combine(gd, "game_scarlett_master.exe"));
            }

            btnPlay.Enabled = !running;    btnPlay.Invalidate();
            btnCompile.Enabled = !running; btnCompile.Invalidate();
            btnStop.Enabled = running;     btnStop.Invalidate();

            if (running)
            {
                pulseState = !pulseState;
                lblStatusDot.ForeColor = isCompiling ? WarnCol : (pulseState ? Accent : Accent2);
                lblStatusText.Text = isCompiling ? "Compilando..." : "Rodando";
                if (!isCompiling) { try { RenameGameWindows(); } catch { } }
            }
            else if (hasGame)
            {
                lblStatusDot.ForeColor = Accent;
                lblStatusText.Text = "Pronto";
            }
            else
            {
                lblStatusDot.ForeColor = WarnCol;
                lblStatusText.Text = "Sem jogo";
            }

            if (!isCompiling)
            {
                string playLogErr = Path.Combine(logsDir, "play.log.err");
                string playLog = File.Exists(playLogErr) ? playLogErr : Path.Combine(logsDir, "play.log");
                if (File.Exists(playLog))
                {
                    try
                    {
                        var fi = new FileInfo(playLog);
                        if (fi.Length != lastLogLen)
                        {
                            lastLogLen = fi.Length;
                            txtHomeLog.Text = ReadTailLines(playLog, 80);
                            txtHomeLog.SelectionStart = txtHomeLog.TextLength;
                            txtHomeLog.ScrollToCaret();
                        }
                    }
                    catch { }
                }
            }
        }

        private void LoadFullLog()
        {
            string rel = cmbLogSource.SelectedIndex == 1 ? Path.Combine("engine", "OptiScaler.log") : Path.Combine("logs", "play.log");
            string full = Path.Combine(baseDir, rel);
            if (!File.Exists(full)) { txtFullLog.Text = "Arquivo ainda não existe: " + full; return; }
            try
            {
                txtFullLog.Text = ReadTailLines(full, 600);
                txtFullLog.SelectionStart = txtFullLog.TextLength;
                txtFullLog.ScrollToCaret();
            }
            catch (Exception ex) { txtFullLog.Text = "Erro ao ler log: " + ex.Message; }
        }

        private static string ReadTailLines(string path, int maxLines)
        {
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var sr = new StreamReader(fs, Encoding.UTF8))
            {
                if (fs.Length > 200000) fs.Seek(-200000, SeekOrigin.End);
                var lines = new List<string>();
                string line;
                while ((line = sr.ReadLine()) != null) lines.Add(line);
                return string.Join(Environment.NewLine, lines.Skip(Math.Max(0, lines.Count - maxLines)));
            }
        }

        private void AppendHomeLog(string line) { txtHomeLog.AppendText(line + Environment.NewLine); }

        // --- Conflict Detector (RTSS, HAGS, Virtual Memory < 32 GB) ---
        private List<string> DetectSystemConflicts(out bool hasCritical)
        {
            var issues = new List<string>();
            hasCritical = false;

            // 1. RivaTuner (RTSS) — ignora se naga.exe ja estiver configurado como None (EnableHooking=0)
            try
            {
                var rtssProcs = Process.GetProcessesByName("RTSS");
                if (rtssProcs.Length > 0 || Process.GetProcessesByName("RTSSHooksLoader64").Length > 0)
                {
                    bool excluded = false;
                    var dirs = new List<string>
                    {
                        @"C:\Program Files (x86)\RivaTuner Statistics Server\Profiles",
                        @"C:\Program Files\RivaTuner Statistics Server\Profiles"
                    };
                    try
                    {
                        if (rtssProcs.Length > 0)
                        {
                            string exeDir = Path.GetDirectoryName(rtssProcs[0].MainModule.FileName);
                            if (!string.IsNullOrEmpty(exeDir)) dirs.Insert(0, Path.Combine(exeDir, "Profiles"));
                        }
                    }
                    catch { }

                    foreach (var d in dirs)
                    {
                        string cfg = Path.Combine(d, "naga.exe.cfg");
                        if (File.Exists(cfg))
                        {
                            string txt = File.ReadAllText(cfg);
                            if (Regex.IsMatch(txt, @"(?im)^\s*EnableHooking\s*=\s*0\b"))
                            {
                                excluded = true;
                                break;
                            }
                        }
                    }

                    if (!excluded)
                    {
                        issues.Add("• RivaTuner (RTSS) está aberto — pode causar crash com OptiScaler (dxgi.dll). Adicione engine\\naga.exe no RTSS em 'None' ou feche o RTSS.");
                        hasCritical = true;
                    }
                }
            }
            catch { }

            // 2. Virtual memory (RAM + Pagefile) < 32 GB
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT TotalVirtualMemorySize FROM Win32_OperatingSystem"))
                {
                    foreach (ManagementObject obj in searcher.Get())
                    {
                        double totalGb = Convert.ToDouble(obj["TotalVirtualMemorySize"]) / (1024.0 * 1024.0);
                        if (totalGb > 0 && totalGb < 31.5)
                        {
                            issues.Add("• Memória virtual (RAM + paginação) em " + Math.Round(totalGb) + " GB — o jogo precisa de 32 GB ou mais para não fechar sozinho.");
                            hasCritical = true;
                        }
                        break;
                    }
                }
            }
            catch { }

            // 3. HAGS (Hardware-Accelerated GPU Scheduling)
            try
            {
                using (var key = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\GraphicsDrivers"))
                {
                    if (key != null)
                    {
                        object v = key.GetValue("HwSchMode");
                        if (v != null && Convert.ToInt32(v) == 2)
                        {
                            issues.Add("• HAGS (Agendamento de GPU) está ATIVADO — pode causar lag/engasgos ao gravar no OBS em placas de 6 GB.");
                        }
                    }
                }
            }
            catch { }

            return issues;
        }

        private void CheckStartupConflicts()
        {
            System.Threading.ThreadPool.QueueUserWorkItem(_ =>
            {
                bool crit;
                var issues = DetectSystemConflicts(out crit);
                if (issues.Count > 0 && !IsDisposed && IsHandleCreated)
                {
                    BeginInvoke((Action)(() =>
                    {
                        AppendHomeLog("[Aviso de Conflitos Detectados]");
                        foreach (var line in issues) AppendHomeLog("  " + line);
                    }));
                }
            });
        }

        private bool ConfirmLaunchConflicts()
        {
            bool crit;
            var issues = DetectSystemConflicts(out crit);
            if (!crit) return true;
            var res = MessageBox.Show(
                "Foram detectados possíveis conflitos antes de abrir o jogo:\n\n" +
                string.Join("\n\n", issues) +
                "\n\nDeseja abrir o jogo mesmo assim?",
                "NAGA — Detector de Conflitos", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            return res == DialogResult.Yes;
        }

        private void LoadOverlayPrefs()
        {
            string cfgPath = Path.Combine(baseDir, "launcher", "naga-config.json");
            string pos = "center";
            bool showRam = true, showFt = true, showVram = true;
            try
            {
                if (File.Exists(cfgPath))
                {
                    string txt = File.ReadAllText(cfgPath, Encoding.UTF8);
                    var mPos = Regex.Match(txt, @"""OverlayPosition""\s*:\s*""([^""]+)""");
                    if (mPos.Success) pos = mPos.Groups[1].Value.Trim().ToLowerInvariant();
                    var mRam = Regex.Match(txt, @"""OverlayShowRam""\s*:\s*(true|false)", RegexOptions.IgnoreCase);
                    if (mRam.Success) showRam = mRam.Groups[1].Value.Equals("true", StringComparison.OrdinalIgnoreCase);
                    var mFt = Regex.Match(txt, @"""OverlayShowFrametime""\s*:\s*(true|false)", RegexOptions.IgnoreCase);
                    if (mFt.Success) showFt = mFt.Groups[1].Value.Equals("true", StringComparison.OrdinalIgnoreCase);
                    var mVr = Regex.Match(txt, @"""OverlayShowVram""\s*:\s*(true|false)", RegexOptions.IgnoreCase);
                    if (mVr.Success) showVram = mVr.Groups[1].Value.Equals("true", StringComparison.OrdinalIgnoreCase);
                }
            }
            catch { }

            if (hudOverlay != null)
            {
                hudOverlay.OverlayPosition = pos;
                hudOverlay.ShowRam = showRam;
                hudOverlay.ShowFrametime = showFt;
                hudOverlay.ShowVram = showVram;
            }
            if (cmbOverlayPos != null)
            {
                cmbOverlayPos.SelectedIndex = pos == "left" ? 0 : (pos == "right" ? 2 : 1);
            }
            if (swOverlayRam != null) swOverlayRam.Checked = showRam;
            if (swOverlayFt != null) swOverlayFt.Checked = showFt;
            if (swOverlayVram != null) swOverlayVram.Checked = showVram;
        }

        private void ApplyOverlayPrefs()
        {
            string pos = cmbOverlayPos != null ? (cmbOverlayPos.SelectedIndex == 0 ? "left" : (cmbOverlayPos.SelectedIndex == 2 ? "right" : "center")) : "center";
            bool showRam = swOverlayRam == null || swOverlayRam.Checked;
            bool showFt = swOverlayFt == null || swOverlayFt.Checked;
            bool showVram = swOverlayVram == null || swOverlayVram.Checked;

            if (hudOverlay != null && !hudOverlay.IsDisposed)
            {
                hudOverlay.OverlayPosition = pos;
                hudOverlay.ShowRam = showRam;
                hudOverlay.ShowFrametime = showFt;
                hudOverlay.ShowVram = showVram;
                hudOverlay.UpdateMetrics();
            }
            try
            {
                string cfgDir = Path.Combine(baseDir, "launcher");
                Directory.CreateDirectory(cfgDir);
                string json = "{\r\n  \"OverlayPosition\": \"" + pos + "\",\r\n  \"OverlayShowRam\": " + (showRam ? "true" : "false") + ",\r\n  \"OverlayShowFrametime\": " + (showFt ? "true" : "false") + ",\r\n  \"OverlayShowVram\": " + (showVram ? "true" : "false") + "\r\n}";
                File.WriteAllText(Path.Combine(cfgDir, "naga-config.json"), json, new UTF8Encoding(false));
            }
            catch { }
        }

        private static bool IsRemoteNewer(string remoteTag)
        {
            Version vLocal, vRemote;
            string cleanRemote = remoteTag.TrimStart('v', 'V').Split('-')[0];
            return Version.TryParse(CurrentVersion, out vLocal) && Version.TryParse(cleanRemote, out vRemote)
                ? vRemote > vLocal
                : !string.Equals(cleanRemote, CurrentVersion, StringComparison.OrdinalIgnoreCase);
        }

        private void CheckForUpdatesAsync(bool manual)
        {
            System.Threading.ThreadPool.QueueUserWorkItem(_ =>
            {
                string bestTag = "", bestPage = ReleasesPageUrl, bestZip = "";
                try
                {
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; // TLS 1.2
                    // 1. Try GitLab Releases first (public API)
                    try
                    {
                        var reqGl = (HttpWebRequest)WebRequest.Create(GitLabReleasesApiUrl);
                        reqGl.UserAgent = "NAGA-Launcher/" + CurrentVersion;
                        reqGl.Timeout = 6000;
                        using (var resp = (HttpWebResponse)reqGl.GetResponse())
                        using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                        {
                            string json = sr.ReadToEnd();
                            var mTag = Regex.Match(json, @"""tag_name""\s*:\s*""([^""]+)""");
                            if (mTag.Success)
                            {
                                bestTag = mTag.Groups[1].Value.Trim();
                                bestPage = "https://gitlab.com/luiisoliiver69/naga-launcher/-/releases/" + bestTag;
                                var mZip = Regex.Match(json, @"""url""\s*:\s*""(https://gitlab\.com/[^""]+\.zip)""", RegexOptions.IgnoreCase);
                                if (mZip.Success) bestZip = mZip.Groups[1].Value.Replace("\\/", "/");
                            }
                        }
                    }
                    catch { }

                    // 2. Also check GitHub Releases and pick whichever is newer
                    try
                    {
                        var reqGh = (HttpWebRequest)WebRequest.Create(ReleasesApiUrl);
                        reqGh.UserAgent = "NAGA-Launcher/" + CurrentVersion;
                        reqGh.Timeout = 6000;
                        using (var resp = (HttpWebResponse)reqGh.GetResponse())
                        using (var sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                        {
                            string json = sr.ReadToEnd();
                            var mTag = Regex.Match(json, @"""tag_name""\s*:\s*""([^""]+)""");
                            if (mTag.Success)
                            {
                                string ghTag = mTag.Groups[1].Value.Trim();
                                Version vB, vG;
                                bool ghBetter = string.IsNullOrEmpty(bestTag) ||
                                    (Version.TryParse(bestTag.TrimStart('v', 'V').Split('-')[0], out vB) &&
                                     Version.TryParse(ghTag.TrimStart('v', 'V').Split('-')[0], out vG) && vG > vB);
                                if (ghBetter)
                                {
                                    bestTag = ghTag;
                                    var mUrl = Regex.Match(json, @"""html_url""\s*:\s*""([^""]+)""");
                                    bestPage = mUrl.Success ? mUrl.Groups[1].Value.Trim() : ReleasesPageUrl;
                                    var mLite = Regex.Match(json, @"""browser_download_url""\s*:\s*""([^""]*UPDATE[^""]*\.zip)""", RegexOptions.IgnoreCase);
                                    var mAny = Regex.Match(json, @"""browser_download_url""\s*:\s*""([^""]+\.zip)""", RegexOptions.IgnoreCase);
                                    bestZip = mLite.Success ? mLite.Groups[1].Value : (mAny.Success ? mAny.Groups[1].Value : "");
                                }
                            }
                        }
                    }
                    catch { }

                    if (string.IsNullOrEmpty(bestTag))
                    {
                        if (manual && !IsDisposed && IsHandleCreated)
                            BeginInvoke((Action)(() => MessageBox.Show("Não foi possível consultar atualizações agora (versão local: v" + CurrentVersion + ").", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information)));
                        return;
                    }

                    bool isNewer = IsRemoteNewer(bestTag);
                    if (!IsDisposed && IsHandleCreated)
                    {
                        BeginInvoke((Action)(() =>
                        {
                            if (isNewer)
                            {
                                pendingUpdateTag = bestTag;
                                pendingUpdatePageUrl = bestPage;
                                pendingUpdateZipUrl = bestZip;
                                if (btnUpdateBadge != null)
                                {
                                    btnUpdateBadge.Text = "⬆ Update " + bestTag;
                                    btnUpdateBadge.Visible = true;
                                    btnUpdateBadge.Invalidate();
                                }
                                AppendHomeLog("[NAGA] Nova atualização disponível: " + bestTag);
                                if (manual) PromptOrInstallUpdate();
                            }
                            else if (manual)
                            {
                                MessageBox.Show("Você já está na versão mais recente (v" + CurrentVersion + ").", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }));
                    }
                }
                catch { }
            });
        }

        private void PromptOrInstallUpdate()
        {
            if (isUpdating) return;
            if (string.IsNullOrEmpty(pendingUpdateZipUrl))
            {
                try { Process.Start(pendingUpdatePageUrl); } catch { }
                return;
            }
            var res = MessageBox.Show(
                "Nova versão disponível: " + pendingUpdateTag + " (atual: v" + CurrentVersion + ")\n\n" +
                "Deseja baixar e instalar automaticamente agora?\n(Seus saves e game-dir.txt serão preservados!)\n\n" +
                "• Sim = Baixar e atualizar automaticamente\n• Não = Abrir página no navegador",
                "NAGA Auto-Updater", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (res == DialogResult.No) { try { Process.Start(pendingUpdatePageUrl); } catch { } return; }
            if (res != DialogResult.Yes) return;

            if (Process.GetProcessesByName("naga").Length > 0)
            {
                MessageBox.Show("Feche o jogo antes de atualizar.", "NAGA Auto-Updater", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            isUpdating = true;
            ShowPage("home");
            AppendHomeLog("[Auto-Updater] Baixando " + pendingUpdateTag + "...");
            System.Threading.ThreadPool.QueueUserWorkItem(_ =>
            {
                string tmpZip = Path.Combine(Path.GetTempPath(), "naga-update-" + Guid.NewGuid().ToString("N") + ".zip");
                string tmpDir = Path.Combine(Path.GetTempPath(), "naga-update-dir-" + Guid.NewGuid().ToString("N"));
                try
                {
                    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                    using (var wc = new WebClient())
                    {
                        wc.Headers.Add("User-Agent", "NAGA-Launcher/" + CurrentVersion);
                        wc.DownloadFile(pendingUpdateZipUrl, tmpZip);
                    }
                    BeginInvoke((Action)(() => AppendHomeLog("[Auto-Updater] Download concluído. Extraindo atualização...")));
                    ZipFile.ExtractToDirectory(tmpZip, tmpDir);

                    // Create self-replace updater cmd that preserves game-dir.txt, saves, backups, logs, cache-naga
                    string bat = Path.Combine(Path.GetTempPath(), "naga-apply-update.cmd");
                    string myExe = Application.ExecutablePath;
                    string script = "@echo off\r\n" +
                        "timeout /t 2 /nobreak >nul\r\n" +
                        "robocopy \"" + tmpDir + "\" \"" + baseDir + "\" /E /IS /IT /XF game-dir.txt /XD saves backups logs cache-naga >nul\r\n" +
                        "rmdir /S /Q \"" + tmpDir + "\" >nul 2>&1\r\n" +
                        "del /F /Q \"" + tmpZip + "\" >nul 2>&1\r\n" +
                        "start \"\" \"" + myExe + "\"\r\n" +
                        "del \"%~f0\"\r\n";
                    File.WriteAllText(bat, script, Encoding.ASCII);
                    Process.Start(new ProcessStartInfo { FileName = bat, WindowStyle = ProcessWindowStyle.Hidden });
                    BeginInvoke((Action)(() => Close()));
                }
                catch (Exception ex)
                {
                    isUpdating = false;
                    try { if (File.Exists(tmpZip)) File.Delete(tmpZip); } catch { }
                    try { if (Directory.Exists(tmpDir)) Directory.Delete(tmpDir, true); } catch { }
                    BeginInvoke((Action)(() =>
                    {
                        AppendHomeLog("[Auto-Updater] Erro: " + ex.Message);
                        MessageBox.Show("Erro no Auto-Updater: " + ex.Message + "\nAbrindo página de download...", "NAGA Auto-Updater", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        try { Process.Start(pendingUpdatePageUrl); } catch { }
                    }));
                }
            });
        }

        private void ClearNagaCache()
        {
            string cacheDir = Path.Combine(baseDir, "cache-naga");
            if (!Directory.Exists(cacheDir)) { MessageBox.Show("A pasta cache-naga não existe ou já está limpa.", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (MessageBox.Show("Deseja apagar todo o cache em cache-naga? O jogo recompilará shaders na próxima abertura.", "Naga Launcher", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try { Directory.Delete(cacheDir, true); MessageBox.Show("Cache limpo com sucesso!", "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information); }
                catch (Exception ex) { MessageBox.Show("Erro ao limpar cache: " + ex.Message, "Naga Launcher", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void RunAdminScript(string path)
        {
            if (!File.Exists(path)) { MessageBox.Show("Arquivo não encontrado: " + path, "Naga Launcher"); return; }
            try { Process.Start(new ProcessStartInfo { FileName = path, UseShellExecute = true, Verb = "runas" }); } catch { }
        }

        private void RunPsTool(string scriptName)
        {
            string path = Path.Combine(binDir, scriptName);
            if (!File.Exists(path)) { MessageBox.Show("Script não encontrado: " + path, "Naga Launcher"); return; }
            Process.Start(new ProcessStartInfo { FileName = "powershell.exe", Arguments = "-NoProfile -ExecutionPolicy Bypass -File \"" + path + "\"", WorkingDirectory = baseDir, UseShellExecute = true });
        }

        private void OpenFileExternal(string path)
        {
            if (!File.Exists(path)) { MessageBox.Show("Arquivo não encontrado: " + path, "Naga Launcher"); return; }
            Process.Start(new ProcessStartInfo { FileName = "notepad.exe", Arguments = "\"" + path + "\"", UseShellExecute = true });
        }

        private static Dictionary<string, string> ReadIniSimple(string path)
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (!File.Exists(path)) return dict;
            foreach (var raw in File.ReadAllLines(path))
            {
                string line = Regex.Replace(raw, "[;#].*$", "").Trim();
                if (string.IsNullOrEmpty(line) || !line.Contains("=")) continue;
                var parts = line.Split(new[] { '=' }, 2);
                dict[parts[0].Trim()] = parts[1].Trim();
            }
            return dict;
        }

        private static string GetVal(Dictionary<string, string> d, string k, string def)
        {
            return d.ContainsKey(k) && !string.IsNullOrEmpty(d[k]) ? d[k] : def;
        }

        private static void SelectCombo(ComboBox cmb, string val)
        {
            for (int i = 0; i < cmb.Items.Count; i++)
                if (string.Equals(cmb.Items[i].ToString(), val, StringComparison.OrdinalIgnoreCase)) { cmb.SelectedIndex = i; return; }
        }
    }
}
