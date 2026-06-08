using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("3751ED05-5BB3-4A25-9BA2-252439AE0F27")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IWebDocumentDesigner
{
	void AddContentDefinition([In][MarshalAs(UnmanagedType.LPWStr)] string contentPlaceholderId, [In][MarshalAs(UnmanagedType.LPWStr)] string defaultContent);

	[return: MarshalAs(UnmanagedType.Interface)]
	IWebElementDesigner CreateElementDesigner([In][MarshalAs(UnmanagedType.Interface)] IWebElement webElement, [In][MarshalAs(UnmanagedType.I4)] int designTimeAttributeCount, [In][MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.BStr, SizeParamIndex = 1)] string[] designTimeAttributeNames, [In][MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.Struct, SizeParamIndex = 1)] object[] designTimeAttributeValues);

	[return: MarshalAs(UnmanagedType.Interface)]
	IWebIntrinsicElementDesigner CreateIntrinsicElementDesigner([In][MarshalAs(UnmanagedType.Interface)] IWebElement webElement);

	[return: MarshalAs(UnmanagedType.Interface)]
	IWebElementDesigner CreateProxyElementDesigner([In][MarshalAs(UnmanagedType.Interface)] IWebElement webElement);

	void Destroy();

	[return: MarshalAs(UnmanagedType.BStr)]
	string EvaluateExpression([In][MarshalAs(UnmanagedType.LPWStr)] string expression);

	void GenerateLocalResources();

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetHtmlFromDataObject([In][MarshalAs(UnmanagedType.Interface)] object dataObject);

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetMasterPageFileFromConfig();

	[return: MarshalAs(UnmanagedType.Interface)]
	IWebRegisterDirectiveManager GetRegisterDirectiveManager();

	[return: MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1)]
	byte[] GetResourceData([In][MarshalAs(UnmanagedType.LPWStr)] string assemblyName, [In][MarshalAs(UnmanagedType.LPWStr)] string resourceName);

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetStyleSheetThemeFromConfig();

	void Initialize([In][MarshalAs(UnmanagedType.Interface)] IWebDocument document, [In][MarshalAs(UnmanagedType.Interface)] IOleServiceProvider nativeServiceProvider, [In][MarshalAs(UnmanagedType.Interface)] IWebRegisterDirectiveManager registerDirectiveManager);

	[return: MarshalAs(UnmanagedType.Bool)]
	bool IsValidName([In][MarshalAs(UnmanagedType.LPWStr)] string name);

	[return: MarshalAs(UnmanagedType.Bool)]
	bool IsDataObjectSupported([In][MarshalAs(UnmanagedType.Interface)] object dataObject);

	void OnLoadComplete();

	void OnSetPageAttribute([In][MarshalAs(UnmanagedType.LPWStr)] string attributeName, [In][MarshalAs(UnmanagedType.LPWStr)] string attributeValue);

	void CreateDataFormDesigner([In][MarshalAs(UnmanagedType.Interface)] IWebDataFormCallback callback, [MarshalAs(UnmanagedType.Interface)] out IWebDataFormDesigner designer);

	void CreateDataFormXslValueOfDesigner([In][MarshalAs(UnmanagedType.Interface)] IWebDataFormElementCallback callback, [MarshalAs(UnmanagedType.Interface)] out IWebSmartTasksProvider designer);
}
