namespace Microsoft.AnalysisServices.Tabular;

public sealed class TablePermissionAnnotationCollection : NamedMetadataObjectCollection<Annotation, TablePermission>
{
	public TablePermissionAnnotationCollection(TablePermission parent)
		: base(ObjectType.Annotation, parent)
	{
	}

	internal TablePermissionAnnotationCollection(TablePermission parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Annotation, parent, comparerInfo)
	{
	}
}
