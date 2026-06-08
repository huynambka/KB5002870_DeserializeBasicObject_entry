using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.Office.Server.Search.REST;

[ClientCallableType(Name = "QueryRoutingInfo", ValueObject = true, ServerTypeId = "{113E5E32-0E6F-4298-AB9E-DF268086C2FD}")]
public class QueryRoutingInfo
{
	[ClientCallable]
	public QueryState QueryState { get; set; }

	[ClientCallable]
	public IList<SearchEndpoints> SearchEndpoints { get; set; }
}
