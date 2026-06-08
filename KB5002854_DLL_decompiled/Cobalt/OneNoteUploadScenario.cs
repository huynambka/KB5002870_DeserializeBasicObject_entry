namespace Cobalt;

public class OneNoteUploadScenario : ContentUploadScenario
{
	public new const string ScenarioName = "OneNoteUpload";

	public override string Name => "OneNoteUpload";

	protected override ulong GetLatencyThreshold => 250uL;

	public new static OneNoteUploadScenario Get(RoundtripDetails roundtripDetails)
	{
		return Get<OneNoteUploadScenario>(roundtripDetails);
	}

	protected static T Get<T>(RoundtripDetails roundtripDetails) where T : OneNoteUploadScenario, new()
	{
		T val = UploadScenario.Get<T>(roundtripDetails);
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
