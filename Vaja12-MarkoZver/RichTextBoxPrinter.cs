using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Drawing.Printing;

public static class RichTextBoxPrinter
{
    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct CHARRANGE
    {
        public int cpMin;
        public int cpMax;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct FORMATRANGE
    {
        public IntPtr hdc;
        public IntPtr hdcTarget;
        public RECT rc;
        public RECT rcPage;
        public CHARRANGE chrg;
    }

    [DllImport("user32.dll")]
    private static extern int SendMessage(IntPtr hWnd, int msg, int wParam, IntPtr lParam);

    private const int WM_USER = 0x0400;
    private const int EM_FORMATRANGE = WM_USER + 57;

    private static int _charFrom;
    private static int _charTo;

    public static void PrintRichTextBox(PrintPageEventArgs e, RichTextBox rtb)
    {
        // Convert margins to twips (1/1440 inch)
        int leftMargin = (int)(e.MarginBounds.Left * 14.4);
        int topMargin = (int)(e.MarginBounds.Top * 14.4);
        int rightMargin = (int)(e.MarginBounds.Right * 14.4);
        int bottomMargin = (int)(e.MarginBounds.Bottom * 14.4);

        RECT rcPage = new RECT { Top = 0, Bottom = (int)(e.PageBounds.Height * 14.4), Left = 0, Right = (int)(e.PageBounds.Width * 14.4) };
        RECT rc = new RECT { Top = topMargin, Bottom = bottomMargin, Left = leftMargin, Right = rightMargin };

        FORMATRANGE fmtRange;
        fmtRange.chrg.cpMin = _charFrom;
        fmtRange.chrg.cpMax = _charTo;
        fmtRange.hdc = e.Graphics.GetHdc();
        fmtRange.hdcTarget = fmtRange.hdc;
        fmtRange.rc = rc;
        fmtRange.rcPage = rcPage;

        IntPtr lparam = Marshal.AllocCoTaskMem(Marshal.SizeOf(fmtRange));
        Marshal.StructureToPtr(fmtRange, lparam, false);

        int textPrinted = SendMessage(rtb.Handle, EM_FORMATRANGE, 1, lparam);

        e.Graphics.ReleaseHdc(fmtRange.hdc);
        Marshal.FreeCoTaskMem(lparam);

        _charFrom = textPrinted;
        e.HasMorePages = _charFrom < rtb.TextLength;

        if (!e.HasMorePages)
        {
            SendMessage(rtb.Handle, EM_FORMATRANGE, 0, IntPtr.Zero);
            _charFrom = 0;
            _charTo = -1;
        }
    }
}
