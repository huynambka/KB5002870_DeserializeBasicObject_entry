namespace Microsoft.Office.Server.Search.SubstrateSearch.RestModel;

public class SpoLatency
{
	public string GeoLocation { get; set; }

	public long SharePointRequestDurationFromXapMs { get; set; }

	public long SpBackendDurationMs { get; set; }

	public long SpClientServiceRequestDurationMs { get; set; }

	public long SpElapsedTimeMs { get; set; }
}
