namespace Microsoft.AnalysisServices.Turtle;

public sealed class PerspectivePerspectiveTableCollection : NamedObjectCollection<Perspective, PerspectiveTable>
{
	internal PerspectivePerspectiveTableCollection(Perspective parent)
		: base(parent)
	{
	}
}
