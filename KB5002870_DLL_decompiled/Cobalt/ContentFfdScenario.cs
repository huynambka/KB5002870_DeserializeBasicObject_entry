namespace Cobalt;

public class ContentFfdScenario : ContentDownloadScenario
{
	public new const string ScenarioName = "ContentFullFileDownload";

	public override string Name => "ContentFullFileDownload";

	public new static ContentFfdScenario Get(RoundtripDetails roundtripDetails)
	{
		ContentFfdScenario contentFfdScenario = DownloadScenario.Get<ContentFfdScenario>(roundtripDetails);
		if (contentFfdScenario == null || contentFfdScenario.IsPartial || contentFfdScenario.IsMrt)
		{
			return null;
		}
		return contentFfdScenario;
	}
}
