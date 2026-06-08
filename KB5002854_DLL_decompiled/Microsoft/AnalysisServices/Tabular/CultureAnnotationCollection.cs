namespace Microsoft.AnalysisServices.Tabular;

public sealed class CultureAnnotationCollection : NamedMetadataObjectCollection<Annotation, Culture>
{
	public CultureAnnotationCollection(Culture parent)
		: base(ObjectType.Annotation, parent)
	{
	}

	internal CultureAnnotationCollection(Culture parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Annotation, parent, comparerInfo)
	{
	}
}
