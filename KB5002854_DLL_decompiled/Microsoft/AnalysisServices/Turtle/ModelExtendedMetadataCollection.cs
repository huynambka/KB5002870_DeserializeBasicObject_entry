namespace Microsoft.AnalysisServices.Turtle;

public sealed class ModelExtendedMetadataCollection : NamedObjectCollection<Model, ExtendedMetadata>
{
	internal ModelExtendedMetadataCollection(Model parent)
		: base(parent)
	{
	}
}
