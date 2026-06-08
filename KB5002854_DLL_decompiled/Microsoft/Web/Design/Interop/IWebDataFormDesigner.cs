using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("3755FBC6-1E32-42C5-8629-ED73F4A18631")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IWebDataFormDesigner
{
	void SetDataViewMode([In][MarshalAs(UnmanagedType.I4)] int dataViewMode, [In][MarshalAs(UnmanagedType.Bool)] bool enableEdit, [In][MarshalAs(UnmanagedType.Bool)] bool enableInsert);

	void SetFilterText([In][MarshalAs(UnmanagedType.LPWStr)] string filterText);

	void SetSortGroupText([In][MarshalAs(UnmanagedType.LPWStr)] string sortGroupText);

	void SetPagingText([In][MarshalAs(UnmanagedType.LPWStr)] string pagingText);

	void SetCurrentPreviewMode([In][MarshalAs(UnmanagedType.I4)] int previewMode);

	void SetEnableSampleData([In][MarshalAs(UnmanagedType.Bool)] bool enableSampleData);

	void SetShowWithSampleData([In][MarshalAs(UnmanagedType.Bool)] bool showWithSampleData);

	void SetDisableOption([In][MarshalAs(UnmanagedType.I4)] int diableOption);

	void SetFormEditMode([In][MarshalAs(UnmanagedType.I4)] int formEditMode);

	void SetAvailableDataSource([In][MarshalAs(UnmanagedType.LPWStr)] string dataSourceText, [In][MarshalAs(UnmanagedType.I4)] int index);

	void SetWebPartExist([In][MarshalAs(UnmanagedType.Bool)] bool bWebPartExist);

	void ResetActionPanel();
}
