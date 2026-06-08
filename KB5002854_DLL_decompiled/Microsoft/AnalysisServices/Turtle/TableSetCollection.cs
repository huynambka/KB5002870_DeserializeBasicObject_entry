namespace Microsoft.AnalysisServices.Turtle;

public sealed class TableSetCollection : NamedObjectCollection<Table, Set>
{
	internal TableSetCollection(Table parent)
		: base(parent)
	{
	}
}
