using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SubstrateSearch.Api.PublicSchema;

public class ResultSet
{
	[DefaultValue(null)]
	public uint? Total { get; set; }

	public Provenance Provenance { get; set; }

	public List<Result> Results { get; set; }

	[DefaultValue(null)]
	public bool? MoreResultsAvailable { get; set; }

	public QueryId QueryId { get; set; }

	public Dictionary<string, AggregationResponseBase> Aggregations { get; set; }
}
