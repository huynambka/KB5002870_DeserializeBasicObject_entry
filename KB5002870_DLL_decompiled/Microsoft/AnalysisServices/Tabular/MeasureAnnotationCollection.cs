namespace Microsoft.AnalysisServices.Tabular;

public sealed class MeasureAnnotationCollection : NamedMetadataObjectCollection<Annotation, Measure>
{
	public MeasureAnnotationCollection(Measure parent)
		: base(ObjectType.Annotation, parent)
	{
	}

	internal MeasureAnnotationCollection(Measure parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Annotation, parent, comparerInfo)
	{
	}
}
