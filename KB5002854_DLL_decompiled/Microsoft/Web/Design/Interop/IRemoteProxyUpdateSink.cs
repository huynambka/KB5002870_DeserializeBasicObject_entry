using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("4A760E38-674D-4CB2-8EA3-C156D8F863D4")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IRemoteProxyUpdateSink
{
	void OnProxyUpdateApplying([In][MarshalAs(UnmanagedType.IUnknown)] object targetObject, [In][MarshalAs(UnmanagedType.LPWStr)] string updateName);

	void OnProxyUpdateComplete([In][MarshalAs(UnmanagedType.IUnknown)] object targetObject);

	void OnProxyUpdateError([In][MarshalAs(UnmanagedType.IUnknown)] object targetObject, [In][MarshalAs(UnmanagedType.LPWStr)] string errorMessage);

	void OnProxyUpdateTransactionFailed([In][MarshalAs(UnmanagedType.IUnknown)] object targetObject, [In][MarshalAs(UnmanagedType.LPWStr)] string errorMessage);

	void OnProxyUpdateTransactionStarted([In][MarshalAs(UnmanagedType.IUnknown)] object targetObject);
}
