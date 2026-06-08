namespace Microsoft.AnalysisServices.Tabular;

public sealed class ModelAnnotationCollection : NamedMetadataObjectCollection<Annotation, Model>
{
	public ModelAnnotationCollection(Model parent)
		: base(ObjectType.Annotation, parent)
	{
	}

	internal ModelAnnotationCollection(Model parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Annotation, parent, comparerInfo)
	{
	}
}
