using Newtonsoft.Json;

namespace Microsoft.SubstrateSearch.Api.PublicSchema;

public class SortRequest
{
	public uint? Count { get; set; }

	[JsonProperty(/*Could not decode attribute arguments.*/)]
	public SortableField Field { get; set; }

	public SortDirection SortDirection { get; set; }
}
