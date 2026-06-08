namespace Cobalt;

public class MsoSyncScenario : ContentScenario
{
	public const string ScenarioName = "MsoSync";

	public override string Name => "MsoSync";

	protected override ulong GetLatencyThreshold => 2000uL;

	public bool IsDownload { get; private set; }

	public bool IsUpload { get; private set; }

	public new static MsoSyncScenario Get(RoundtripDetails roundtripDetails)
	{
		if (roundtripDetails.RequestBatch.CoreRequestBatchOption.Input.UserAgent.Client != UserAgentClient.Known.MsoSync)
		{
			return null;
		}
		ContentDownloadScenario contentDownloadScenario = ContentDownloadScenario.Get(roundtripDetails);
		if (contentDownloadScenario != null)
		{
			MsoSyncScenario msoSyncScenario = new MsoSyncScenario(isDownload: true);
			msoSyncScenario.IsMrt = contentDownloadScenario.IsMrt;
			msoSyncScenario.IsPartial = contentDownloadScenario.IsPartial;
			return msoSyncScenario;
		}
		ContentUploadScenario contentUploadScenario = ContentUploadScenario.Get(roundtripDetails);
		if (contentUploadScenario != null)
		{
			MsoSyncScenario msoSyncScenario2 = new MsoSyncScenario(isDownload: false);
			msoSyncScenario2.IsMrt = contentUploadScenario.IsMrt;
			msoSyncScenario2.IsPartial = contentUploadScenario.IsPartial;
			return msoSyncScenario2;
		}
		return null;
	}

	public MsoSyncScenario(bool isDownload)
	{
		IsDownload = isDownload;
		IsUpload = !isDownload;
	}
}
