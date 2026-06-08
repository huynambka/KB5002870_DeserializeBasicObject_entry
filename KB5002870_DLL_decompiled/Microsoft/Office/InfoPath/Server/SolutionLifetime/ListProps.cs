using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Guid("543DD7B9-6E48-438d-86D8-300000000000")]
internal sealed class ListProps : SPAutoSerializingObject
{
	[Persisted]
	private string _name;

	[Persisted]
	private string _columnName;

	[Persisted]
	private string _node;

	[Persisted]
	private string _type;

	[Persisted]
	private bool _isReadOnly;

	[Persisted]
	private string _columnTemplate;

	[Persisted]
	private string _aggregation;

	internal string PropName => _name;

	internal string ColumnName => _columnName;

	internal string Node => _node;

	internal string Type => _type;

	internal bool IsReadOnly => _isReadOnly;

	internal string ColumnTemplate => _columnTemplate;

	internal string Aggregation => _aggregation;

	public ListProps()
	{
	}

	private ListProps(PromotedPropertyInformation data)
	{
		_name = data.PropName;
		_columnName = data.ColumnName;
		_node = data.Node;
		_type = data.Type;
		_isReadOnly = data.IsReadOnly;
		_columnTemplate = data.ColumnTemplate;
		_aggregation = data.Aggregation;
	}

	internal static List<ListProps> Create(List<PromotedPropertyInformation> listProperties)
	{
		List<ListProps> list = new List<ListProps>();
		foreach (PromotedPropertyInformation listProperty in listProperties)
		{
			list.Add(new ListProps(listProperty));
		}
		return list;
	}
}
