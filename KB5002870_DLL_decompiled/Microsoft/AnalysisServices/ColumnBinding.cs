using System.ComponentModel;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("212B3A61-40A5-4ce9-A46E-0B30768D60E8")]
[TypeConverter("Microsoft.AnalysisServices.Design.BindingTypeConverter, Microsoft.AnalysisServices.Design")]
public sealed class ColumnBinding : Binding
{
	private string tableID;

	private string columnID;

	[Editor("Microsoft.AnalysisServices.Design.TableIDPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedDescription("PropertyDescription_ColumnBinding_TableID")]
	[TypeConverter("Microsoft.AnalysisServices.Design.TableIDTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false, DataType = "NCName")]
	public string TableID
	{
		get
		{
			return tableID;
		}
		set
		{
			tableID = value;
		}
	}

	[Editor("Microsoft.AnalysisServices.Design.ColumnIDPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedDescription("PropertyDescription_ColumnBinding_ColumnID")]
	[TypeConverter("Microsoft.AnalysisServices.Design.ColumnIDTypeConverter, Microsoft.AnalysisServices.Design")]
	[XmlElement(IsNullable = false, DataType = "NCName")]
	public string ColumnID
	{
		get
		{
			return columnID;
		}
		set
		{
			columnID = value;
		}
	}

	public ColumnBinding()
	{
	}

	public ColumnBinding(string tableId, string columnId)
	{
		TableID = tableId;
		ColumnID = columnId;
	}

	public override Binding Clone()
	{
		return new ColumnBinding(TableID, ColumnID);
	}

	public override string ToString()
	{
		return TableID + "." + ColumnID;
	}
}
