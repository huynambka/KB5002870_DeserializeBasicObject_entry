using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "SearchEndpoints", ValueObject = true, ServerTypeId = "{06F786EF-6725-4225-9107-137C215291F0}")]
public class SearchEndpoints
{
	[ClientCallable]
	public string AdminEndpoint { get; set; }

	[ClientCallable]
	public string QueryEndpoint { get; set; }

	[ClientCallable]
	public string AfdEndpoint { get; set; }

	[ClientCallable]
	public string Geolocation { get; set; }

	[ClientCallable]
	public QueryContext QueryContext { get; set; }
}
