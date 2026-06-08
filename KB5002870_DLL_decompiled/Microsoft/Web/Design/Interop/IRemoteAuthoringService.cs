using System;
using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("A913B5BF-1802-4605-A7DB-58799B3D1B43")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
internal interface IRemoteAuthoringService
{
	void AddInterestingProxyType([In][MarshalAs(UnmanagedType.LPWStr)] string typeName, [In][MarshalAs(UnmanagedType.LPWStr)] string designerTypeName);

	void BatchControlUpdate([In][MarshalAs(UnmanagedType.Interface)] IWebDocumentDesigner document, [In][MarshalAs(UnmanagedType.Interface)] IWebElementDesigner element);

	void BatchPropertyUpdate([In][MarshalAs(UnmanagedType.IUnknown)] object propertyOwner);

	[return: MarshalAs(UnmanagedType.Bool)]
	bool CheckProxyAssemblyCache([In][MarshalAs(UnmanagedType.LPWStr)] string assemblyName, [In][MarshalAs(UnmanagedType.LPWStr)] string metadata, [MarshalAs(UnmanagedType.BStr)] out string assemblyPath);

	[return: MarshalAs(UnmanagedType.IUnknown)]
	object CreateGenericProxyControl([In][MarshalAs(UnmanagedType.LPWStr)] string assemblyName, [In][MarshalAs(UnmanagedType.LPWStr)] string typeName);

	void Dispose();

	void FreezePropertyUpdateRecording([In][MarshalAs(UnmanagedType.Interface)] IWebElementDesigner element, [In][MarshalAs(UnmanagedType.Bool)] bool freeze);

	[return: MarshalAs(UnmanagedType.I4)]
	ControlCategories GetProxyControlCategories([In][MarshalAs(UnmanagedType.IUnknown)] object control);

	[return: MarshalAs(UnmanagedType.Interface)]
	IRemoteProxyAssembly GetProxyForAssembly([In][MarshalAs(UnmanagedType.LPWStr)] string assemblyName);

	[return: MarshalAs(UnmanagedType.Bool)]
	bool HasUpdatesPending([In][MarshalAs(UnmanagedType.Interface)] IWebDocumentDesigner designer);

	void Initialize([In][MarshalAs(UnmanagedType.Interface)] IRemoteAsyncSoapProvider provider, [In][MarshalAs(UnmanagedType.LPWStr)] string proxyAssemblyLocalDir, [In][MarshalAs(UnmanagedType.LPWStr)] string proxyAssemblySharedDir);

	[return: MarshalAs(UnmanagedType.Bool)]
	bool IsProxyForAssemblyAvailable([In][MarshalAs(UnmanagedType.LPWStr)] string assemblyName);

	[return: MarshalAs(UnmanagedType.Bool)]
	bool IsRealAssemblyAvailable([In][MarshalAs(UnmanagedType.LPWStr)] string assemblyName);

	void RegisterControlStateListener([In][MarshalAs(UnmanagedType.Interface)] IWebElementDesigner designer, [In][MarshalAs(UnmanagedType.Interface)] IRemoteProxyStateListener listener);

	void RegisterUpdateSink([In][MarshalAs(UnmanagedType.IUnknown)] object targetObject, [In][MarshalAs(UnmanagedType.Interface)] IRemoteProxyUpdateSink sink);

	void RequestBatchedUpdates();

	void RequestDesignTimeData([In][MarshalAs(UnmanagedType.LPWStr)] string controlMarkup, [In][MarshalAs(UnmanagedType.LPWStr)] string contextUrl, [In][MarshalAs(UnmanagedType.Bool)] bool refresh, [In][MarshalAs(UnmanagedType.Interface)] IRemoteAsyncSoapCallback sink);

	void RequestDocumentUpdate([In][MarshalAs(UnmanagedType.Interface)] IWebDocumentDesigner designer);

	void RequestProxyAssembly([In][MarshalAs(UnmanagedType.LPWStr)] string assemblyName, [In][MarshalAs(UnmanagedType.Interface)] IRemoteProxyAssemblySink sink);

	void SetPreviewIsDirty([In][MarshalAs(UnmanagedType.Interface)] IWebElementDesigner designer);

	bool ShouldUseLocalControl([In][MarshalAs(UnmanagedType.IUnknown)] Type realControlType);

	void UnbatchDocumentUpdate([In][MarshalAs(UnmanagedType.Interface)] IWebDocumentDesigner designer);

	void UnregisterControlStateListener([In][MarshalAs(UnmanagedType.Interface)] IWebElementDesigner designer, [In][MarshalAs(UnmanagedType.Interface)] IRemoteProxyStateListener listener);

	void UnregisterUpdateSink([In][MarshalAs(UnmanagedType.IUnknown)] object targetObject, [In][MarshalAs(UnmanagedType.Interface)] IRemoteProxyUpdateSink sink);

	void AddAssemblyRedirect([In][MarshalAs(UnmanagedType.LPWStr)] string assemblyFrom, [In][MarshalAs(UnmanagedType.LPWStr)] string assemblyTo);

	void LoadCachedAssemblies();
}
