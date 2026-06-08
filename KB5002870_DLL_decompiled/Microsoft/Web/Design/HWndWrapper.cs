using System;
using System.Windows.Forms;

namespace Microsoft.Web.Design;

internal sealed class HWndWrapper : IWin32Window
{
	private IntPtr _hwnd;

	IntPtr IWin32Window.Handle => _hwnd;

	internal HWndWrapper(IntPtr hwnd)
	{
		_hwnd = hwnd;
	}
}
