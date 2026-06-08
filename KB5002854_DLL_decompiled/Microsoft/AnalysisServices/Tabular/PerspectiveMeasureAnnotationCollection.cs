namespace Microsoft.AnalysisServices.Tabular;

public sealed class PerspectiveMeasureAnnotationCollection : NamedMetadataObjectCollection<Annotation, PerspectiveMeasure>
{
	public PerspectiveMeasureAnnotationCollection(PerspectiveMeasure parent)
		: base(ObjectType.Annotation, parent)
	{
	}

	internal PerspectiveMeasureAnnotationCollection(PerspectiveMeasure parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Annotation, parent, comparerInfo)
	{
	}
}
