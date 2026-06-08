using Newtonsoft.Json.Linq;

namespace Microsoft.SubstrateSearch.Api.PublicSchema;

public class SearchResult : Result
{
	public JObject Source { get; set; }

	public string SearchKey { get; set; }
}
