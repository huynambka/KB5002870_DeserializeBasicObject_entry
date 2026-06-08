using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("4A79BC52-2965-49d3-88D1-486D5FFCEF12")]
public sealed class QueryBinding : TabularBinding
{
	private string dataSourceID;

	private string queryDefinition;

	[ReadOnly(true)]
	[XmlElement(IsNullable = false)]
	public string DataSourceID
	{
		get
		{
			return dataSourceID;
		}
		set
		{
			dataSourceID = Utils.Trim(value);
		}
	}

	[XmlElement(IsNullable = false)]
	public string QueryDefinition
	{
		get
		{
			return queryDefinition;
		}
		set
		{
			queryDefinition = Utils.Trim(value);
		}
	}

	public QueryBinding()
	{
	}

	public QueryBinding(string dataSourceId, string query)
	{
		DataSourceID = dataSourceId;
		QueryDefinition = query;
	}

	public override Binding Clone()
	{
		return CopyTo(new QueryBinding());
	}

	public QueryBinding CopyTo(QueryBinding obj)
	{
		CopyTo((TabularBinding)obj);
		obj.DataSourceID = DataSourceID;
		obj.QueryDefinition = QueryDefinition;
		return obj;
	}
}
