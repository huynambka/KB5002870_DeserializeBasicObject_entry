namespace Microsoft.AnalysisServices.Turtle;

public sealed class LevelExtendedMetadataCollection : NamedObjectCollection<Level, ExtendedMetadata>
{
	internal LevelExtendedMetadataCollection(Level parent)
		: base(parent)
	{
	}
}
