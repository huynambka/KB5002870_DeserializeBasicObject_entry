namespace Microsoft.AnalysisServices.Turtle;

public sealed class PerspectiveExtendedMetadataCollection : NamedObjectCollection<Perspective, ExtendedMetadata>
{
	internal PerspectiveExtendedMetadataCollection(Perspective parent)
		: base(parent)
	{
	}
}
