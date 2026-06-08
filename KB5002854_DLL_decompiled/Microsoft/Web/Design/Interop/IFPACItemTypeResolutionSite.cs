using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("D1EFC00D-8EB7-4876-AB81-7143A7E86DF5")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IFPACItemTypeResolutionSite
{
	void AddReference([In][MarshalAs(UnmanagedType.BStr)] string bstrReferencePath);

	void WaitForReferencesReady();

	[return: MarshalAs(UnmanagedType.Bool)]
	bool IsCodeDirectoryAssembly([In][MarshalAs(UnmanagedType.BStr)] string assembly);

	[return: MarshalAs(UnmanagedType.Interface)]
	IOleServiceProvider GetServiceProvider();
}
