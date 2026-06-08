using System.Data;

namespace Microsoft.Office.Project.PWA.CommonControls;

public struct CustomFilterDataViewStruct
{
	public DataView CustomFilterDataView;

	public string CustomFilterDataTextField;

	public string CustomFilterDataValueField;

	public CustomFilterDataViewStruct(DataView customFilterDataView, string customFilterDataTextField, string customFilterDataValueField)
	{
		CustomFilterDataView = customFilterDataView;
		CustomFilterDataTextField = customFilterDataTextField;
		CustomFilterDataValueField = customFilterDataValueField;
	}
}
