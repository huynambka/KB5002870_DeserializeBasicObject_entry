using System.Collections.Generic;
using Microsoft.SubstrateSearch.Common;

namespace Microsoft.SubstrateSearch.Api.PublicSchema;

public class SearchRequest : Request
{
	public List<EntityRequest> EntityRequests { get; set; }

	public DiagnosticsRequest DiagnosticsRequest { get; set; }
}
