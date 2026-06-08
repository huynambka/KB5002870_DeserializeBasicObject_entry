namespace Microsoft.AnalysisServices.Tabular;

public sealed class KPIAnnotationCollection : NamedMetadataObjectCollection<Annotation, KPI>
{
	public KPIAnnotationCollection(KPI parent)
		: base(ObjectType.Annotation, parent)
	{
	}

	internal KPIAnnotationCollection(KPI parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Annotation, parent, comparerInfo)
	{
	}
}
