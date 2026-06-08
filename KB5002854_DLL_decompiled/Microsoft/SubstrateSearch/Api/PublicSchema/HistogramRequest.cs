using System.ComponentModel;

namespace Microsoft.SubstrateSearch.Api.PublicSchema;

public class HistogramRequest
{
	public string Field { get; set; }

	[DefaultValue(null)]
	public ushort? NumberOfBuckets { get; set; }
}
