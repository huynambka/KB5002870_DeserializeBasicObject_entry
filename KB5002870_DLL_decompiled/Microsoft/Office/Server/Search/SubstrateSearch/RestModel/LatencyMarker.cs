using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.SubstrateSearch.RestModel;

public class LatencyMarker
{
	public string ComponentName { get; set; }

	public double LatencyMS { get; set; }

	public int? HttpStatusCode { get; set; }

	public string GeoName { get; set; }

	public IList<LatencyMarker> DownstreamLatencyMarkers { get; set; }
}
