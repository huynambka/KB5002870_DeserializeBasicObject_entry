namespace Microsoft.AnalysisServices.Tabular;

public sealed class LinguisticMetadataAnnotationCollection : NamedMetadataObjectCollection<Annotation, LinguisticMetadata>
{
	public LinguisticMetadataAnnotationCollection(LinguisticMetadata parent)
		: base(ObjectType.Annotation, parent)
	{
	}

	internal LinguisticMetadataAnnotationCollection(LinguisticMetadata parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Annotation, parent, comparerInfo)
	{
	}
}
