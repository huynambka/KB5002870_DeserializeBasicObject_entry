using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "RefinerEntry", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{316905B6-359D-44A3-B728-25F2D292E1E8}")]
internal sealed class RefinerEntry
{
	[ClientCallable]
	public string RefinementName { get; set; }

	[ClientCallable]
	public string RefinementValue { get; set; }

	[ClientCallable]
	public string RefinementToken { get; set; }

	[ClientCallable]
	public long RefinementCount { get; set; }
}
