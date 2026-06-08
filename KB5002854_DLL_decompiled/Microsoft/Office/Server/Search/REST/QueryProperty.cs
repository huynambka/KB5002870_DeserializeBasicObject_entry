using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "QueryProperty", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{742338CA-8301-4574-9D77-BFF2AF39AD62}")]
internal sealed class QueryProperty
{
	[ClientCallable]
	public string Name { get; set; }

	[ClientCallable]
	public QueryPropertyValue Value { get; set; }

	[ClientCallable]
	public QueryProperty()
	{
	}
}
