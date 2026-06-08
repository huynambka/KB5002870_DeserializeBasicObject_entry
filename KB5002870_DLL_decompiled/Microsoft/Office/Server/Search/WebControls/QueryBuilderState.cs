using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.WebControls;

[Serializable]
internal class QueryBuilderState
{
	public string QueryTemplate;

	public bool Async;

	public string SourceId;

	public string SourceName;

	public string SourceLevel;

	public string CollapseSpecification;

	public string RankModelId;

	public string ClientType;

	public List<ResultSort> Sorts;

	public Dictionary<string, object> Properties;

	public bool EnableQueryRules;

	public List<RankRule> RankRules;

	public RefinementCategory[] Filters;

	public bool TrimDuplicates;

	public int TimeZoneId;
}
