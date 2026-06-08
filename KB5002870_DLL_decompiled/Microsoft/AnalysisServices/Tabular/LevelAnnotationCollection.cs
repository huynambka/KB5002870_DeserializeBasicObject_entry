namespace Microsoft.AnalysisServices.Tabular;

public sealed class LevelAnnotationCollection : NamedMetadataObjectCollection<Annotation, Level>
{
	public LevelAnnotationCollection(Level parent)
		: base(ObjectType.Annotation, parent)
	{
	}

	internal LevelAnnotationCollection(Level parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Annotation, parent, comparerInfo)
	{
	}
}
