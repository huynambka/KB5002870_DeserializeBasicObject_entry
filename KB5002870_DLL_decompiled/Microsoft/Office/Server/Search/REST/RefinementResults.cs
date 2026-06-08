using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "RefinementResults", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{F3B3BFC2-9DD9-4F5E-BC53-0EF63E0709F6}")]
internal sealed class RefinementResults
{
	[ClientCallable]
	public Dictionary<string, object> Properties { get; set; }

	[ClientCallable]
	public string ResultTitle { get; set; }

	[ClientCallable]
	public string ResultTitleUrl { get; set; }

	[ClientCallable]
	public string GroupTemplateId { get; set; }

	[ClientCallable]
	public string ItemTemplateId { get; set; }

	[ClientCallable]
	public IEnumerable<Refiner> Refiners { get; set; }
}
