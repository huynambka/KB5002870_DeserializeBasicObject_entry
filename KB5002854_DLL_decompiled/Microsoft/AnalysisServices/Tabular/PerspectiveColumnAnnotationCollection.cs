namespace Microsoft.AnalysisServices.Tabular;

public sealed class PerspectiveColumnAnnotationCollection : NamedMetadataObjectCollection<Annotation, PerspectiveColumn>
{
	public PerspectiveColumnAnnotationCollection(PerspectiveColumn parent)
		: base(ObjectType.Annotation, parent)
	{
	}

	internal PerspectiveColumnAnnotationCollection(PerspectiveColumn parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Annotation, parent, comparerInfo)
	{
	}
}
