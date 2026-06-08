namespace Microsoft.AnalysisServices.Turtle;

public sealed class TablePermissionAnnotationCollection : AnnotationCollection<TablePermission>
{
	internal TablePermissionAnnotationCollection(TablePermission parent)
		: base(parent)
	{
	}
}
