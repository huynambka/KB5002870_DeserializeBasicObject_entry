namespace Cobalt;

public class FullSmallFileSaveScenario : SmallFileSaveScenario
{
	public new const string ScenarioName = "FullSmallFileSave";

	public override string Name => "FullSmallFileSave";

	protected override ulong GetLatencyThreshold => 250uL;

	public new static FullSmallFileSaveScenario Get(RoundtripDetails roundtripDetails)
	{
		FullSmallFileSaveScenario fullSmallFileSaveScenario = SmallFileSaveScenario.Get<FullSmallFileSaveScenario>(roundtripDetails);
		if (fullSmallFileSaveScenario == null || fullSmallFileSaveScenario.IsPartial)
		{
			return null;
		}
		return fullSmallFileSaveScenario;
	}
}
