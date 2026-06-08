namespace Microsoft.AnalysisServices.Tabular;

public sealed class ColumnAnnotationCollection : NamedMetadataObjectCollection<Annotation, Column>
{
	public ColumnAnnotationCollection(Column parent)
		: base(ObjectType.Annotation, parent)
	{
	}

	internal ColumnAnnotationCollection(Column parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Annotation, parent, comparerInfo)
	{
	}
}
