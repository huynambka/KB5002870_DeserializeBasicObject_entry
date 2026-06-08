using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "QueryConfiguration", ValueObject = true, ServerTypeId = "{146AF15D-376D-4E37-B8E5-0522F2B3FFF8}")]
public class QueryConfiguration
{
	[ClientCallable]
	public ExpandedQueryParameters QueryParameters { get; set; }

	[ClientCallable]
	public QueryContext QueryContext { get; set; }

	[ClientCallable]
	public SearchEndpoints SearchEndpoints { get; set; }

	[ClientCallable]
	public QueryRoutingInfo QueryRoutingInfo { get; set; }
}
