using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("5D57CB33-C6A6-412d-9E2B-2D4CAC07157E")]
[TypeConverter("Microsoft.AnalysisServices.Design.BindingTypeConverter, Microsoft.AnalysisServices.Design")]
public sealed class RowBinding : Binding
{
	private string tableID;

	[Editor("Microsoft.AnalysisServices.Design.TableIDPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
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

	public RowBinding()
	{
	}

	public RowBinding(string tableId)
	{
		TableID = tableId;
	}

	public override Binding Clone()
	{
		return new RowBinding(TableID);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Count(%0)", TableID);
	}
}
