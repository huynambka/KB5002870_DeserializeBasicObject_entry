using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Microsoft.SubstrateSearch.Api.PublicSchema;

public class Request
{
	public string Cvid { get; set; }

	public Scenario Scenario { get; set; }

	[JsonConverter(typeof(StringEnumConverter))]
	public HitHighlightMode TextDecorations { get; set; }

	public string TimeZone { get; set; }
}
