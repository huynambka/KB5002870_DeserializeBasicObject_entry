namespace Microsoft.AnalysisServices.Tabular;

public sealed class MeasureCollection : NamedMetadataObjectCollection<Measure, Table>
{
	internal MeasureCollection(Table parent)
		: base(ObjectType.Measure, parent)
	{
	}

	internal MeasureCollection(Table parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Measure, parent, comparerInfo)
	{
	}
}
