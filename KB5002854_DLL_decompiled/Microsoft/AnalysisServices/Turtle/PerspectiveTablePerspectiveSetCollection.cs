namespace Microsoft.AnalysisServices.Turtle;

public sealed class PerspectiveTablePerspectiveSetCollection : NamedObjectCollection<PerspectiveTable, PerspectiveSet>
{
	internal PerspectiveTablePerspectiveSetCollection(PerspectiveTable parent)
		: base(parent)
	{
	}
}
