using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "SpecialTermResults", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, ServerTypeId = "{185764A3-378A-4436-B87D-6B5CD50B8E6A}")]
internal sealed class SpecialTermResults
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
	public IEnumerable<SpecialTermResult> Results { get; set; }
}
