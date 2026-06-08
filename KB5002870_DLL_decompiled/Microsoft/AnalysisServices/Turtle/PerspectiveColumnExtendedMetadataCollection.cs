namespace Microsoft.AnalysisServices.Turtle;

public sealed class PerspectiveColumnExtendedMetadataCollection : NamedObjectCollection<PerspectiveColumn, ExtendedMetadata>
{
	internal PerspectiveColumnExtendedMetadataCollection(PerspectiveColumn parent)
		: base(parent)
	{
	}
}
