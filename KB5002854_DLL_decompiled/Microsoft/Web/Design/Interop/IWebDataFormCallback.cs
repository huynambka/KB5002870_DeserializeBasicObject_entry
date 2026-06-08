using System.Runtime.InteropServices;

namespace Microsoft.Web.Design.Interop;

[ComVisible(true)]
[Guid("A49772C6-17B3-4D8B-BBF5-CBFA3E54210C")]
[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IWebDataFormCallback
{
	void RefreshDataView();

	void SwitchToPreview([MarshalAs(UnmanagedType.I4)] int previewIndex);

	void DoShowWithSampleData([MarshalAs(UnmanagedType.Bool)] bool showWithSampleData);

	void DoFilter();

	void DoSortGroup();

	void DoPaging();

	void DoEditColumn();

	void DoViewFormat();

	void DoMoreOptions();

	void DoParameter();

	void DoConfigDatabase();

	void DoConnections();

	void DoConditionalFormat();

	void DoXSLSource();
}
