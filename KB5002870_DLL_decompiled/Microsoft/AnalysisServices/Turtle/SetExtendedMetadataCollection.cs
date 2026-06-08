namespace Microsoft.AnalysisServices.Turtle;

public sealed class SetExtendedMetadataCollection : NamedObjectCollection<Set, ExtendedMetadata>
{
	internal SetExtendedMetadataCollection(Set parent)
		: base(parent)
	{
	}
}
