using System;

namespace Microsoft.Office.Server.Search.WebControls;

[Serializable]
public class QueryBuilderAnalyticsEvents
{
	public string Name;

	public string DisplayName;

	public QueryBuilderAnalyticsEvents(string name)
	{
		Name = name;
		DisplayName = name;
	}
}
