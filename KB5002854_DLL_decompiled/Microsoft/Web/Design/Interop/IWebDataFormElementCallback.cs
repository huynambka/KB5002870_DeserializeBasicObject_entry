using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("68ED7168-AE6A-4058-9FE0-129E5F6FB7F5")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IWebDataFormElementCallback
{
	void GetDataFields([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] displayNames, [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_BSTR)] out string[] internalNames);

	void GetCurrentDataField(out string dataFieldName, out string dataFieldXPath);

	void SetCurrentDataField([In][MarshalAs(UnmanagedType.LPWStr)] string dataField);

	void GetFormatAsOptions([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4)] out int[] formatAsOptions);

	int GetCurrentFormatAs();

	void SetCurrentFormatAs(int formatAs);

	void ShowDataBindingDialog();

	int GetShowXlvFieldOptions();

	int GetShowEcbMenu();

	int GetEnableEcbMenu();

	void SetShowEcbMenu(int show);

	int GetShowLinkToItem();

	int GetEnableLinkToItem();

	void SetShowLinkToItem(int show);

	int GetShowField();

	int GetShowFormatAs();
}
