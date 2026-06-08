using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Microsoft.SubstrateSearch.Api.PublicSchema;

[JsonObject(/*Could not decode attribute arguments.*/)]
public class EntityRequest
{
	[JsonConverter(typeof(StringEnumConverter))]
	public EntityType EntityType { get; set; }

	public List<string> Fields { get; set; }

	public FilterContainer Filter { get; set; }

	public uint? From { get; set; }

	[JsonProperty(ItemConverterType = typeof(StringEnumConverter))]
	public PropertySet PropertySet { get; set; }

	[JsonProperty(ItemConverterType = typeof(StringEnumConverter))]
	public List<Provenance> Provenances { get; set; }

	public Query Query { get; set; }

	public uint? Size { get; set; }

	public List<SortRequest> Sort { get; set; }

	public bool EnableQueryUnderstanding { get; set; }

	public bool EnableSpeller { get; set; }

	public IdFormat IdFormat { get; set; }

	public Dictionary<string, AggregationRequest> Aggs { get; set; }

	public List<RefiningQuery> RefiningQueries { get; set; }

	public List<ExtendedQuery> ExtendedQueries { get; set; }
}
