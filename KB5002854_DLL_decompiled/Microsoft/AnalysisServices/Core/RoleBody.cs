namespace Microsoft.AnalysisServices.Core;

internal class RoleBody : MajorObjectBody
{
	public RoleMemberCollection members;

	public ExternalRoleMemberCollection extMembers;

	public RoleBody(Role parent)
		: base(parent)
	{
		members = new RoleMemberCollection();
		extMembers = new ExternalRoleMemberCollection();
	}
}
