namespace Microsoft.AnalysisServices.Tabular;

public sealed class CultureCollection : NamedMetadataObjectCollection<Culture, Model>
{
	internal CultureCollection(Model parent)
		: base(ObjectType.Culture, parent)
	{
	}

	internal CultureCollection(Model parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Culture, parent, comparerInfo)
	{
	}
}
