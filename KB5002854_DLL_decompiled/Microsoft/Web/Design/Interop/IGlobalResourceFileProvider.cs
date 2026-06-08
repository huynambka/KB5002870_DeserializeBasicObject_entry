using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("88D4DAFB-F46D-4155-8922-DA762DEE833E")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IGlobalResourceFileProvider
{
	[return: MarshalAs(UnmanagedType.BStr)]
	string RequestGetResourceLocalPath([In][MarshalAs(UnmanagedType.LPWStr)] string classKey, [In][MarshalAs(UnmanagedType.LPWStr)] string cultureTag);
}
