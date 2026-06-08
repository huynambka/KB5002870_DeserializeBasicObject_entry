using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("CEA8E361-51A3-4064-B710-89A0E5CDDABA")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IFPACWebProjectItem
{
	[return: MarshalAs(UnmanagedType.BStr)]
	string Name();

	[return: MarshalAs(UnmanagedType.Interface)]
	IFPACWebProjectItem Parent();

	[return: MarshalAs(UnmanagedType.BStr)]
	string AppRelativeUrl();

	[return: MarshalAs(UnmanagedType.BStr)]
	string PhysicalPath([In][MarshalAs(UnmanagedType.Bool)] bool bRefresh);

	[return: MarshalAs(UnmanagedType.BStr)]
	string Contents();

	void Open();

	[return: MarshalAs(UnmanagedType.Interface)]
	IFPACItemTypeResolutionService GetTypeResolutionService();
}
