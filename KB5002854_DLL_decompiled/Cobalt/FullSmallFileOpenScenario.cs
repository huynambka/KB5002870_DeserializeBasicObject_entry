namespace Cobalt;

public class FullSmallFileOpenScenario : SmallFileOpenScenario
{
	public new const string ScenarioName = "FullSmallFileOpen";

	public override string Name => "FullSmallFileOpen";

	protected override ulong GetLatencyThreshold => 250uL;

	public new static FullSmallFileOpenScenario Get(RoundtripDetails roundtripDetails)
	{
		FullSmallFileOpenScenario fullSmallFileOpenScenario = SmallFileOpenScenario.Get<FullSmallFileOpenScenario>(roundtripDetails);
		if (fullSmallFileOpenScenario == null || fullSmallFileOpenScenario.IsPartial)
		{
			return null;
		}
		return fullSmallFileOpenScenario;
	}
}
