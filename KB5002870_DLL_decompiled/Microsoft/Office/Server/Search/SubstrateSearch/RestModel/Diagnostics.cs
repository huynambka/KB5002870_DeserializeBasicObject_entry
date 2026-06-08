using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.SubstrateSearch.RestModel;

public class Diagnostics
{
	public IList<LatencyMarker> Latencies { get; set; }
}
