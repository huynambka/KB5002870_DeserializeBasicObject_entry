namespace Microsoft.AnalysisServices.Turtle;

public sealed class CultureExtendedMetadataCollection : NamedObjectCollection<Culture, ExtendedMetadata>
{
	internal CultureExtendedMetadataCollection(Culture parent)
		: base(parent)
	{
	}
}
