namespace Cobalt;

public class OneNoteDownloadScenario : ContentDownloadScenario
{
	public new const string ScenarioName = "OneNoteDownload";

	public override string Name => "OneNoteDownload";

	protected override ulong GetLatencyThreshold => 250uL;

	public new static OneNoteDownloadScenario Get(RoundtripDetails roundtripDetails)
	{
		return Get<OneNoteDownloadScenario>(roundtripDetails);
	}

	protected static T Get<T>(RoundtripDetails roundtripDetails) where T : OneNoteDownloadScenario, new()
	{
		T val = DownloadScenario.Get<T>(roundtripDetails);
		if (val == null)
		{
			return null;
		}
		if (roundtripDetails.RequestBatch.CoreRequestBatchOption.Input.UserAgent.Client != UserAgentClient.Known.OneNote)
		{
			return null;
		}
		return val;
	}
}
