namespace Microsoft.AnalysisServices.Tabular;

public sealed class PerspectiveAnnotationCollection : NamedMetadataObjectCollection<Annotation, Perspective>
{
	public PerspectiveAnnotationCollection(Perspective parent)
		: base(ObjectType.Annotation, parent)
	{
	}

	internal PerspectiveAnnotationCollection(Perspective parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Annotation, parent, comparerInfo)
	{
	}
}
