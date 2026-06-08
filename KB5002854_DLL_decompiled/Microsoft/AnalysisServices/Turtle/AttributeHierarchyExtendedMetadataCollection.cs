namespace Microsoft.AnalysisServices.Turtle;

public sealed class AttributeHierarchyExtendedMetadataCollection : NamedObjectCollection<AttributeHierarchy, ExtendedMetadata>
{
	internal AttributeHierarchyExtendedMetadataCollection(AttributeHierarchy parent)
		: base(parent)
	{
	}
}
