using System;
using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("6d5140c1-7436-11ce-8034-00aa006009fa")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IOleServiceProvider
{
	[PreserveSig]
	int QueryService([In] ref Guid serviceId, [In] ref Guid interfaceId, out IntPtr unknown);
}
