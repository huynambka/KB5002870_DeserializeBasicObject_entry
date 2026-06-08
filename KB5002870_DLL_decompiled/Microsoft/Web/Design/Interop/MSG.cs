using System;
using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
public struct MSG
{
	internal IntPtr hwnd;

	internal int message;

	internal IntPtr wParam;

	internal IntPtr lParam;

	internal int time;

	internal int pt_x;

	internal int pt_y;
}
