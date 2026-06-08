namespace Cobalt;

public class MsoSyncUploadScenario : ContentUploadScenario
{
	public new const string ScenarioName = "MsoSyncUpload";

	public override string Name => "MsoSyncUpload";

	protected override ulong GetLatencyThreshold => 250uL;

	public new static MsoSyncUploadScenario Get(RoundtripDetails roundtripDetails)
	{
		return Get<MsoSyncUploadScenario>(roundtripDetails);
	}

	protected static T Get<T>(RoundtripDetails roundtripDetails) where T : MsoSyncUploadScenario, new()
	{
		T val = UploadScenario.Get<T>(roundtripDetails);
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
