namespace Microsoft.AnalysisServices.Turtle;

public sealed class PerspectiveMeasureExtendedMetadataCollection : NamedObjectCollection<PerspectiveMeasure, ExtendedMetadata>
{
	internal PerspectiveMeasureExtendedMetadataCollection(PerspectiveMeasure parent)
		: base(parent)
	{
	}
}
