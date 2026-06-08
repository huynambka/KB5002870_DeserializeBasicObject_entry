using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.WebControls;

internal class ContextDataProviderState
{
	public string SourceId;

	public string RankModelId;

	public string ClientType;

	public List<ResultSort> Sorts;

	public Dictionary<string, object> Properties;

	public string CollapseSpecification;

	public List<RankRule> RankRules;

	public string QueryTemplate;

	public bool EnableQueryRules;

	public string[] HitHighlightedProperties;

	public string[] SelectedProperties;

	public bool BypassResultTypes;

	public bool EnableInterleaving;

	public bool TrimDuplicates;

	public ComplexResultSort[] AvailableSorts;

	public List<ResultSort> FallbackSort;
}
