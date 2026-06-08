namespace Microsoft.AnalysisServices.Tabular;

public sealed class PerspectiveTableAnnotationCollection : NamedMetadataObjectCollection<Annotation, PerspectiveTable>
{
	public PerspectiveTableAnnotationCollection(PerspectiveTable parent)
		: base(ObjectType.Annotation, parent)
	{
	}

	internal PerspectiveTableAnnotationCollection(PerspectiveTable parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Annotation, parent, comparerInfo)
	{
	}
}
