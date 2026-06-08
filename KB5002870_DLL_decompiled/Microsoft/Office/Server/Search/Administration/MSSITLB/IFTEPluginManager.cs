using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration.MSSITLB;

[ComImport]
[Guid("88DCF6D1-B636-4459-80A6-6B376F44B339")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IFTEPluginManager
{
	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void CreateFTEPluginInstance([In][MarshalAs(UnmanagedType.LPWStr)] string pwszProjectName, [In][MarshalAs(UnmanagedType.LPWStr)] string pwszProjectDirectory, [MarshalAs(UnmanagedType.Interface)] out IFTEPlugin ppGatherDataSink);

	[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
	void InitializeFTE([In] int lComponentID, [In][MarshalAs(UnmanagedType.LPWStr)] string pwszAppName, [In][MarshalAs(UnmanagedType.LPWStr)] string pwszAppDir);
}
