namespace Cobalt;

public class ContentDownloadScenario : DownloadScenario
{
	public new const string ScenarioName = "ContentDownload";

	public override string Name => "ContentDownload";

	protected override ulong GetLatencyThreshold => 2000uL;

	public new static ContentDownloadScenario Get(RoundtripDetails roundtripDetails, DownloadUploadScenarioFlags flags = DownloadUploadScenarioFlags.Nil)
	{
		return DownloadScenario.Get<ContentDownloadScenario>(roundtripDetails, flags | DownloadUploadScenarioFlags.Content);
	}
}
