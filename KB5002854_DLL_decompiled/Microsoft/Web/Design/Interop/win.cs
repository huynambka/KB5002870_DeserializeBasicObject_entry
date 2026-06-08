using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(false)]
internal sealed class win
{
	internal const int CS_DROPSHADOW = 131072;

	internal const int WM_USER = 1024;

	internal const int WS_CHILD = 1073741824;

	internal const int WS_POPUP = int.MinValue;

	internal const int WS_EX_TOOLWINDOW = 128;

	internal const int MAX_PATH = 260;

	private win()
	{
	}
}
