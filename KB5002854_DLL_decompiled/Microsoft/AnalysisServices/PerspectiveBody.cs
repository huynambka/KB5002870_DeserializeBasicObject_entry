namespace Microsoft.AnalysisServices;

internal class PerspectiveBody : MajorObjectBody
{
	public TranslationCollection translations;

	public PerspectiveDimensionCollection dimensions;

	public PerspectiveMeasureGroupCollection measureGroups;

	public PerspectiveCalculationCollection calculations;

	public PerspectiveKpiCollection kpis;

	public PerspectiveActionCollection actions;

	public string defaultMeasure;

	public PerspectiveBody(Perspective parent)
		: base((MajorObject)(object)parent)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		translations = new TranslationCollection((ModelComponent)(object)parent);
		dimensions = new PerspectiveDimensionCollection(parent);
		measureGroups = new PerspectiveMeasureGroupCollection(parent);
		calculations = new PerspectiveCalculationCollection(parent);
		kpis = new PerspectiveKpiCollection(parent);
		actions = new PerspectiveActionCollection(parent);
	}
}
