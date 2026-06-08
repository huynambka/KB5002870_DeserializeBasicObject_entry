namespace Microsoft.AnalysisServices.Turtle;

public sealed class RoleRoleMembershipCollection : NamedObjectCollection<Role, RoleMembership>
{
	internal RoleRoleMembershipCollection(Role parent)
		: base(parent)
	{
	}
}
