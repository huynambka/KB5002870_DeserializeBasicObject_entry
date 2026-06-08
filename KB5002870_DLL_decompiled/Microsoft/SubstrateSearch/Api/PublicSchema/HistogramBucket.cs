using System.Collections.Generic;

namespace Microsoft.SubstrateSearch.Api.PublicSchema;

public class HistogramBucket
{
	public string Value { get; set; }

	public uint EstimatedCount { get; set; }

	public Dictionary<string, string> Properties { get; set; }

	public RefiningQuery RefiningQuery { get; set; }
}
