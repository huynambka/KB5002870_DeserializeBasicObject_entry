using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("1C5C164D-5E25-49D2-9D4C-51D37A8D6887")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IFPACWebProjectItemEnum
{
	[return: MarshalAs(UnmanagedType.U4)]
	int Next([In][MarshalAs(UnmanagedType.U4)] int celt, [MarshalAs(UnmanagedType.LPArray)][Out] IFPACWebProjectItem[] rgelt);

	[return: MarshalAs(UnmanagedType.U4)]
	int Count();

	void Reset();
}
