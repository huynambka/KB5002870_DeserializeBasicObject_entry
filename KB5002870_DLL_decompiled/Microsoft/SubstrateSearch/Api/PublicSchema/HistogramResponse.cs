using System.Collections.Generic;

namespace Microsoft.SubstrateSearch.Api.PublicSchema;

public class HistogramResponse : AggregationResponseBase
{
	public List<HistogramBucket> Buckets { get; set; }
}
