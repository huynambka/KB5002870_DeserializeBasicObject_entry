namespace Microsoft.AnalysisServices.Turtle;

public sealed class RoleExtendedMetadataCollection : NamedObjectCollection<Role, ExtendedMetadata>
{
	internal RoleExtendedMetadataCollection(Role parent)
		: base(parent)
	{
	}
}
