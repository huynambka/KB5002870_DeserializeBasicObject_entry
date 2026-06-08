using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "ExpandedQueryParameters", ValueObject = true, ServerTypeId = "{22CCDE11-B3CE-403A-8C87-28EF2F5FD3E9}")]
public class ExpandedQueryParameters
{
	[ClientCallable]
	public Dictionary<string, object> Properties { get; set; }
}
