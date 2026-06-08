namespace Microsoft.AnalysisServices.Turtle;

public sealed class PerspectiveTablePerspectiveMeasureCollection : NamedObjectCollection<PerspectiveTable, PerspectiveMeasure>
{
	internal PerspectiveTablePerspectiveMeasureCollection(PerspectiveTable parent)
		: base(parent)
	{
	}
}
