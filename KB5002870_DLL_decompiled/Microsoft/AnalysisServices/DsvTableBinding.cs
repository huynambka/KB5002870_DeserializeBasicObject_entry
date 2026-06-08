using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("54FAF89E-8DE3-4bb0-B3F7-BE305103548B")]
public sealed class DsvTableBinding : TabularBinding
{
	private string dataSourceViewID;

	private string tableID;

	private DataEmbeddingStyle dataEmbeddingStyle;

	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string DataSourceViewID
	{
		get
		{
			return dataSourceViewID;
		}
		set
		{
			dataSourceViewID = Utils.Trim(value);
		}
	}

	[ReadOnly(true)]
	[XmlElement(IsNullable = false, DataType = "NCName")]
	public string TableID
	{
		get
		{
			return tableID;
		}
		set
		{
			tableID = Utils.Trim(value);
		}
	}

	[DefaultValue(DataEmbeddingStyle.NotEmbedded)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	public DataEmbeddingStyle DataEmbeddingStyle
	{
		get
		{
			return dataEmbeddingStyle;
		}
		set
		{
			dataEmbeddingStyle = value;
		}
	}

	public DsvTableBinding()
	{
	}

	public DsvTableBinding(string dataSourceViewId, string tableId)
	{
		DataSourceViewID = dataSourceViewId;
		TableID = tableId;
	}

	public override Binding Clone()
	{
		return CopyTo(new DsvTableBinding());
	}

	public DsvTableBinding CopyTo(DsvTableBinding obj)
	{
		CopyTo((TabularBinding)obj);
		obj.DataSourceViewID = DataSourceViewID;
		obj.TableID = TableID;
		obj.DataEmbeddingStyle = DataEmbeddingStyle;
		return obj;
	}
}
