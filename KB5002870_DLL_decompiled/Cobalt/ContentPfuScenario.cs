namespace Cobalt;

public class ContentPfuScenario : ContentUploadScenario
{
	public new const string ScenarioName = "ContentPartialFileUpload";

	public override string Name => "ContentPartialFileUpload";

	public new static ContentPfuScenario Get(RoundtripDetails roundtripDetails)
	{
		ContentPfuScenario contentPfuScenario = UploadScenario.Get<ContentPfuScenario>(roundtripDetails);
		if (contentPfuScenario == null || !contentPfuScenario.IsPartial || contentPfuScenario.IsMrt)
		{
			return null;
		}
		return contentPfuScenario;
	}
}
