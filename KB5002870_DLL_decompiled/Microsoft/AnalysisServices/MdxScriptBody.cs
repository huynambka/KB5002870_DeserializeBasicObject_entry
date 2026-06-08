namespace Microsoft.AnalysisServices;

internal class MdxScriptBody : MajorObjectBody
{
	public CommandCollection commands;

	public bool defaultScript = true;

	public CalculationPropertyCollection calculationProperties;

	public MdxScriptBody(MdxScript parent)
		: base((MajorObject)(object)parent)
	{
		commands = new CommandCollection(parent);
		calculationProperties = new CalculationPropertyCollection(parent);
	}
}
