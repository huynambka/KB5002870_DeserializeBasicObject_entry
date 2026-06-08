namespace Microsoft.AnalysisServices.Turtle;

public sealed class PerspectiveTablePerspectiveColumnCollection : NamedObjectCollection<PerspectiveTable, PerspectiveColumn>
{
	internal PerspectiveTablePerspectiveColumnCollection(PerspectiveTable parent)
		: base(parent)
	{
	}
}
