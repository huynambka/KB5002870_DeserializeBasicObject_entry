using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "QueryContext", ValueObject = true, ServerTypeId = "{98AB242F-D338-4D4D-9578-A4D6851873B4}")]
public class QueryContext
{
	[ClientCallable]
	public Guid SpSiteId { get; set; }

	[ClientCallable]
	public Guid SpWebId { get; set; }

	[ClientCallable]
	public Uri PortalUrl { get; set; }
}
