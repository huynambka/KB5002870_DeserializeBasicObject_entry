using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("A43DBB5B-B956-4524-8814-E71FBAB8EB0F")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IRemoteAsyncSoapProvider
{
	void RequestGetDesignTimeData([In][MarshalAs(UnmanagedType.LPWStr)] string controlMarkup, [In][MarshalAs(UnmanagedType.LPWStr)] string contextUrl, [In][MarshalAs(UnmanagedType.Bool)] bool refresh, [In][MarshalAs(UnmanagedType.Interface)] IRemoteAsyncSoapCallback callback);

	void RequestGetProxyAssembly([In][MarshalAs(UnmanagedType.LPWStr)] string assemblyName, [In][MarshalAs(UnmanagedType.LPWStr)] string targetPath, [In][MarshalAs(UnmanagedType.LPWStr)] string interestingBaseTypes, [In][MarshalAs(UnmanagedType.LPWStr)] string interestingDesignerTypes, [In][MarshalAs(UnmanagedType.Interface)] IRemoteAsyncSoapCallback callback);

	void RequestDoProxyUpdate([In][MarshalAs(UnmanagedType.LPWStr)] string requestXml, [In][MarshalAs(UnmanagedType.Interface)] IRemoteAsyncSoapCallback callback);
}
