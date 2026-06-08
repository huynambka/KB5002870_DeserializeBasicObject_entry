namespace Microsoft.AnalysisServices.Turtle;

public sealed class TableMeasureCollection : NamedObjectCollection<Table, Measure>
{
	internal TableMeasureCollection(Table parent)
		: base(parent)
	{
	}
}
