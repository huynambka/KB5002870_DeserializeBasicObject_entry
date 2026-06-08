namespace Cobalt;

public class ContentPfdScenario : ContentDownloadScenario
{
	public new const string ScenarioName = "ContentPartialFileDownload";

	public override string Name => "ContentPartialFileDownload";

	public new static ContentPfdScenario Get(RoundtripDetails roundtripDetails)
	{
		ContentPfdScenario contentPfdScenario = DownloadScenario.Get<ContentPfdScenario>(roundtripDetails);
		if (contentPfdScenario == null || !contentPfdScenario.IsPartial || contentPfdScenario.IsMrt)
		{
			return null;
		}
		return contentPfdScenario;
	}
}
