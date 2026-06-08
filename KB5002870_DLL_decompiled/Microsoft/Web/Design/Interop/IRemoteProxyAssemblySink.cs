using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("C31B0852-6048-4D1A-B5F1-A8514D9B8CAE")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IRemoteProxyAssemblySink
{
	void OnAssemblyReady([In][MarshalAs(UnmanagedType.LPWStr)] string assemblyName, [In][MarshalAs(UnmanagedType.Interface)] IRemoteProxyAssembly assembly);

	void OnCreateFailed([In][MarshalAs(UnmanagedType.LPWStr)] string assemblyName, [In][MarshalAs(UnmanagedType.LPWStr)] string errorMessage);
}
