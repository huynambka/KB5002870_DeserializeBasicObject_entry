using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "SpecialTermResult", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{9D6EB278-1166-420E-8642-37887FEE2BDC}")]
internal sealed class SpecialTermResult
{
	[ClientCallable]
	public string Title { get; set; }

	[ClientCallable]
	public string Url { get; set; }

	[ClientCallable]
	public string Description { get; set; }

	[ClientCallable]
	public bool IsVisualBestBet { get; set; }

	[ClientCallable]
	public string RenderTemplateId { get; set; }

	[ClientCallable]
	public string PiSearchResultId { get; set; }
}
