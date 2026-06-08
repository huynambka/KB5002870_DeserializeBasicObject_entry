namespace Microsoft.AnalysisServices.Tabular;

public sealed class PerspectiveCollection : NamedMetadataObjectCollection<Perspective, Model>
{
	internal PerspectiveCollection(Model parent)
		: base(ObjectType.Perspective, parent)
	{
	}

	internal PerspectiveCollection(Model parent, StringComparerInfo comparerInfo)
		: base(ObjectType.Perspective, parent, comparerInfo)
	{
	}
}
