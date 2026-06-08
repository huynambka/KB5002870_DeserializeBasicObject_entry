using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

[DataContract]
public class ParameterSearchResultNode
{
	[DataMember(Name = "Tx")]
	private string _caption;

	[DataMember(Name = "Id")]
	public string Id { get; set; }

	[DataMember(Name = "Lv")]
	public int Level { get; set; }

	[DataMember(Name = "An")]
	public IList<int> Ancestors { get; set; }

	public string Caption
	{
		get
		{
			return _caption;
		}
		set
		{
			_caption = value;
		}
	}

	public static ParameterSearchResultNode CreateNew(string id, int level, string caption, IList<int> ancestors)
	{
		ParameterSearchResultNode parameterSearchResultNode = new ParameterSearchResultNode();
		parameterSearchResultNode.Id = id;
		parameterSearchResultNode.Level = level;
		parameterSearchResultNode._caption = caption;
		parameterSearchResultNode.Ancestors = ancestors;
		return parameterSearchResultNode;
	}
}
