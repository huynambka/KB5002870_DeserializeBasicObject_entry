namespace Microsoft.AnalysisServices.Tabular;

public sealed class TableAnnotationCollection : NamedMetadataObjectCollection<Annotation, Table>
{
	public TableAnnotationCollection(Table parent)
		: base(ObjectType.Annotation, parent)
	{
	}

	internal TableAnnotationCollection(Table parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Annotation, parent, comparerInfo)
	{
	}
}
