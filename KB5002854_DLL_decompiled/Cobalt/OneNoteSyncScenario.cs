namespace Cobalt;

public class OneNoteSyncScenario : ContentScenario
{
	public const string ScenarioName = "OneNoteSync";

	public override string Name => "OneNoteSync";

	protected override ulong GetLatencyThreshold => 2000uL;

	public bool IsDownload { get; private set; }

	public bool IsUpload { get; private set; }

	public new static OneNoteSyncScenario Get(RoundtripDetails roundtripDetails)
	{
		if (roundtripDetails.RequestBatch.CoreRequestBatchOption.Input.UserAgent.Client != UserAgentClient.Known.OneNote)
		{
			return null;
		}
		ContentDownloadScenario contentDownloadScenario = ContentDownloadScenario.Get(roundtripDetails);
		if (contentDownloadScenario != null)
		{
			OneNoteSyncScenario oneNoteSyncScenario = new OneNoteSyncScenario(isDownload: true);
			oneNoteSyncScenario.IsMrt = contentDownloadScenario.IsMrt;
			oneNoteSyncScenario.IsPartial = contentDownloadScenario.IsPartial;
			return oneNoteSyncScenario;
		}
		ContentUploadScenario contentUploadScenario = ContentUploadScenario.Get(roundtripDetails);
		if (contentUploadScenario != null)
		{
			OneNoteSyncScenario oneNoteSyncScenario2 = new OneNoteSyncScenario(isDownload: false);
			oneNoteSyncScenario2.IsMrt = contentUploadScenario.IsMrt;
			oneNoteSyncScenario2.IsPartial = contentUploadScenario.IsPartial;
			return oneNoteSyncScenario2;
		}
		return null;
	}

	public OneNoteSyncScenario(bool isDownload)
	{
		IsDownload = isDownload;
		IsUpload = !isDownload;
	}
}
