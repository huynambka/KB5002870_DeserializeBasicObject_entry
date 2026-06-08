namespace Microsoft.AnalysisServices.Turtle;

public sealed class LinguisticMetadataExtendedMetadataCollection : NamedObjectCollection<LinguisticMetadata, ExtendedMetadata>
{
	internal LinguisticMetadataExtendedMetadataCollection(LinguisticMetadata parent)
		: base(parent)
	{
	}
}
