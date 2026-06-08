namespace Microsoft.AnalysisServices.Turtle;

public sealed class MeasureExtendedMetadataCollection : NamedObjectCollection<Measure, ExtendedMetadata>
{
	internal MeasureExtendedMetadataCollection(Measure parent)
		: base(parent)
	{
	}
}
