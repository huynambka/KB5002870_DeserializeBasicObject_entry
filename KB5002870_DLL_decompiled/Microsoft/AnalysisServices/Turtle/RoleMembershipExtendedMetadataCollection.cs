namespace Microsoft.AnalysisServices.Turtle;

public sealed class RoleMembershipExtendedMetadataCollection : NamedObjectCollection<RoleMembership, ExtendedMetadata>
{
	internal RoleMembershipExtendedMetadataCollection(RoleMembership parent)
		: base(parent)
	{
	}
}
