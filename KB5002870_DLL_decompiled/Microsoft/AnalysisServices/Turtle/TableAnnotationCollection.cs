namespace Microsoft.AnalysisServices.Turtle;

public sealed class TableAnnotationCollection : AnnotationCollection<Table>
{
	internal TableAnnotationCollection(Table parent)
		: base(parent)
	{
	}
}
