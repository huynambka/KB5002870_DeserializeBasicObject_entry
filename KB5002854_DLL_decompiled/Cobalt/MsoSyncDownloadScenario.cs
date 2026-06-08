namespace Cobalt;

public class MsoSyncDownloadScenario : ContentDownloadScenario
{
	public new const string ScenarioName = "MsoSyncDownload";

	public override string Name => "MsoSyncDownload";

	protected override ulong GetLatencyThreshold => 250uL;

	public new static MsoSyncDownloadScenario Get(RoundtripDetails roundtripDetails)
	{
		return Get<MsoSyncDownloadScenario>(roundtripDetails);
	}

	protected static T Get<T>(RoundtripDetails roundtripDetails) where T : MsoSyncDownloadScenario, new()
	{
		T val = DownloadScenario.Get<T>(roundtripDetails);
		if (val == null)
		{
			return null;
		}
		if (roundtripDetails.RequestBatch.CoreRequestBatchOption.Input.UserAgent.Client != UserAgentClient.Known.MsoSync)
		{
			return null;
		}
		return val;
	}
}
