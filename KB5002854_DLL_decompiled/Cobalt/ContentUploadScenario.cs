namespace Cobalt;

public class ContentUploadScenario : UploadScenario
{
	public new const string ScenarioName = "ContentUpload";

	public override string Name => "ContentUpload";

	protected override ulong GetLatencyThreshold => 2000uL;

	public new static ContentUploadScenario Get(RoundtripDetails roundtripDetails, DownloadUploadScenarioFlags flags = DownloadUploadScenarioFlags.Nil)
	{
		return UploadScenario.Get<ContentUploadScenario>(roundtripDetails, DownloadUploadScenarioFlags.Content | flags);
	}
}
