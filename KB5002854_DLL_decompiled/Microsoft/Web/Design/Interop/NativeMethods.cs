using System;
using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(false)]
internal sealed class NativeMethods
{
	public static Guid IID_IUnknown = new Guid("{00000000-0000-0000-C000-000000000046}");

	private NativeMethods()
	{
	}

	public static bool Succeeded(int hr)
	{
		return hr >= 0;
	}

	[DllImport("user32", CharSet = CharSet.Auto)]
	public static extern int PostMessage(IntPtr hwnd, int msg, IntPtr wparam, IntPtr lparam);
}
