namespace Cobalt;

public class ContentFfuScenario : ContentUploadScenario
{
	public new const string ScenarioName = "ContentFullFileUpload";

	public override string Name => "ContentFullFileUpload";

	public new static ContentFfuScenario Get(RoundtripDetails roundtripDetails)
	{
		ContentFfuScenario contentFfuScenario = UploadScenario.Get<ContentFfuScenario>(roundtripDetails);
		if (contentFfuScenario == null || contentFfuScenario.IsPartial || contentFfuScenario.IsMrt)
		{
			return null;
		}
		return contentFfuScenario;
	}
}
