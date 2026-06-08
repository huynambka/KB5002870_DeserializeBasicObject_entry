namespace Microsoft.AnalysisServices.Turtle;

public sealed class ColumnAnnotationCollection : AnnotationCollection<Column>
{
	internal ColumnAnnotationCollection(Column parent)
		: base(parent)
	{
	}
}
