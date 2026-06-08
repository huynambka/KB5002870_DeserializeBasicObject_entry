using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Microsoft.SubstrateSearch.Api.PublicSchema;

public class RangeFilter : Filter
{
	[JsonConverter(typeof(StringEnumConverter))]
	public RangeField Field { get; set; }

	[JsonProperty("gt")]
	public string GreaterThan { get; set; }

	[JsonProperty("gte")]
	public string GreaterThanOrEqualTo { get; set; }

	[JsonProperty("lt")]
	public string LowerThan { get; set; }

	[JsonProperty("lte")]
	public string LowerThanOrEqualTo { get; set; }
}
