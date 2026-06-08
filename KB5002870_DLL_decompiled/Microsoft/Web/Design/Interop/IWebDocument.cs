using System;
using System.Runtime.InteropServices;
using System.Web.UI.Design;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("BCDDA231-EA44-44E7-AC50-355D70B840D3")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IWebDocument
{
	void AddClientScriptToDocument([In][MarshalAs(UnmanagedType.LPWStr)] string scriptHtml);

	string AddControlToDocument([In][MarshalAs(UnmanagedType.LPWStr)] string originalId, [In][MarshalAs(UnmanagedType.LPWStr)] string controlOuterHtml, [In][MarshalAs(UnmanagedType.Interface)] IWebElement referenceElement, [In][MarshalAs(UnmanagedType.I4)] ControlLocation location);

	void AddCustomControlRegisterDirective([In][MarshalAs(UnmanagedType.LPWStr)] string tagPrefix, [In][MarshalAs(UnmanagedType.LPWStr)] string typeNamespace, [In][MarshalAs(UnmanagedType.LPWStr)] string assembly);

	void AddUserControlRegisterDirective([In][MarshalAs(UnmanagedType.LPWStr)] string tagPrefix, [In][MarshalAs(UnmanagedType.LPWStr)] string tagName, [In][MarshalAs(UnmanagedType.LPWStr)] string source);

	[return: MarshalAs(UnmanagedType.BStr)]
	string ConvertToAppRelativePath([In][MarshalAs(UnmanagedType.LPWStr)] string filePath);

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetAbsoluteUrl();

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetAppRelativeUrl();

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetContextRelativeUrl();

	void GetClientScriptsInDocument([MarshalAs(UnmanagedType.I4)] out int elements, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[,] clientScripts);

	[return: MarshalAs(UnmanagedType.Bool)]
	bool GetContentIsDefault([In][MarshalAs(UnmanagedType.LPWStr)] string contentPlaceholderId);

	IntPtr GetDialogFont();

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetPageAttribute([In][MarshalAs(UnmanagedType.LPWStr)] string attributeName);

	void GetPageAttributes([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] attributeNames, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] attributeValues);

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetProjectHashKey();

	string GetResourceUrl([In][MarshalAs(UnmanagedType.LPWStr)] string assemblyName, [In][MarshalAs(UnmanagedType.LPWStr)] string resourceName);

	[return: MarshalAs(UnmanagedType.BStr)]
	string GetTitleElementContent();

	int GetUniqueID();

	void RemoveControlFromDocument([In][MarshalAs(UnmanagedType.Interface)] IWebElement element);

	void SetContentIsDefault([In][MarshalAs(UnmanagedType.LPWStr)] string contentPlaceholderId, [In][MarshalAs(UnmanagedType.Bool)] bool isDefault, [In] IntPtr hwndDialogOwner);

	void SetPageAttribute([In][MarshalAs(UnmanagedType.LPWStr)] string attributeName, [In][MarshalAs(UnmanagedType.LPWStr)] string attributeValue);

	int ShowMessage([In] IntPtr parentWindow, [In][MarshalAs(UnmanagedType.LPWStr)] string message, [In][MarshalAs(UnmanagedType.LPWStr)] string caption, [In] int buttons, [In] int icon, [In] int defaultButton, [In] int options);

	void OnTransactionBegin([In][MarshalAs(UnmanagedType.LPWStr)] string description);

	void OnTransactionEnd([In][MarshalAs(UnmanagedType.Bool)] bool commit);

	[return: MarshalAs(UnmanagedType.Bool)]
	bool IsGhostedPage();
}
