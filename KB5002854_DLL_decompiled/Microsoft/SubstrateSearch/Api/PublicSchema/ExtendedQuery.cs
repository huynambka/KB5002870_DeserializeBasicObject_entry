using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;

namespace Microsoft.SubstrateSearch.Api.PublicSchema;

public class ExtendedQuery
{
	[JsonConverter(typeof(StringEnumConverter))]
	public SearchProviderType SearchProvider { get; set; }

	public JObject Query { get; set; }
}
