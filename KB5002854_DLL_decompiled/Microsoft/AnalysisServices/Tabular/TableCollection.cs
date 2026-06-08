namespace Microsoft.AnalysisServices.Tabular;

public sealed class TableCollection : NamedMetadataObjectCollection<Table, Model>
{
	internal TableCollection(Model parent)
		: base(ObjectType.Table, parent)
	{
	}

	internal TableCollection(Model parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Table, parent, comparerInfo)
	{
	}
}
