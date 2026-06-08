namespace Microsoft.AnalysisServices.Turtle;

public sealed class KPIExtendedMetadataCollection : NamedObjectCollection<KPI, ExtendedMetadata>
{
	internal KPIExtendedMetadataCollection(KPI parent)
		: base(parent)
	{
	}
}
