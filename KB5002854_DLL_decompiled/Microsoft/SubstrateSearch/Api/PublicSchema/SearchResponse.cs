using System.Collections.Generic;
using Microsoft.SubstrateSearch.Responses.Common;
using Newtonsoft.Json;

namespace Microsoft.SubstrateSearch.Api.PublicSchema;

public class SearchResponse : Response
{
	public List<EntitySet> EntitySets { get; set; }

	[JsonProperty]
	public List<string> SearchTerms { get; set; }

	[JsonProperty]
	public string SessionId { get; set; }
}
