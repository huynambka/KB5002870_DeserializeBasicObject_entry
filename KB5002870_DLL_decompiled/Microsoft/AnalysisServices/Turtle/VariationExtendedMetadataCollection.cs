namespace Microsoft.AnalysisServices.Turtle;

public sealed class VariationExtendedMetadataCollection : NamedObjectCollection<Variation, ExtendedMetadata>
{
	internal VariationExtendedMetadataCollection(Variation parent)
		: base(parent)
	{
	}
}
