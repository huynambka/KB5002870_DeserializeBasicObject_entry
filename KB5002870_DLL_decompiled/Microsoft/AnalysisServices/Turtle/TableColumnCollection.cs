namespace Microsoft.AnalysisServices.Turtle;

public sealed class TableColumnCollection : NamedObjectCollection<Table, Column>
{
	internal TableColumnCollection(Table parent)
		: base(parent)
	{
	}
}
