namespace Microsoft.AnalysisServices.Turtle;

public sealed class PerspectiveSetExtendedMetadataCollection : NamedObjectCollection<PerspectiveSet, ExtendedMetadata>
{
	internal PerspectiveSetExtendedMetadataCollection(PerspectiveSet parent)
		: base(parent)
	{
	}
}
