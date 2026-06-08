using Newtonsoft.Json;

namespace Microsoft.SubstrateSearch.Api.PublicSchema;

[JsonObject(/*Could not decode attribute arguments.*/)]
public class TermFilter : Filter
{
	[JsonProperty]
	public TermField Field { get; set; }

	[JsonProperty]
	public string Value { get; set; }
}
