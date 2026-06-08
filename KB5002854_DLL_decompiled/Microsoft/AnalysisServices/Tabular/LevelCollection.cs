namespace Microsoft.AnalysisServices.Tabular;

public sealed class LevelCollection : NamedMetadataObjectCollection<Level, Hierarchy>
{
	internal LevelCollection(Hierarchy parent)
		: base(ObjectType.Level, parent)
	{
	}

	internal LevelCollection(Hierarchy parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Level, parent, comparerInfo)
	{
	}
}
