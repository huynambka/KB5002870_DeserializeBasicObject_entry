namespace Microsoft.AnalysisServices.Turtle;

public sealed class PerspectiveTableExtendedMetadataCollection : NamedObjectCollection<PerspectiveTable, ExtendedMetadata>
{
	internal PerspectiveTableExtendedMetadataCollection(PerspectiveTable parent)
		: base(parent)
	{
	}
}
