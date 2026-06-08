namespace Microsoft.Office.Project.Server.Library;

public enum ProjectSecurityRules
{
	AllCurrentAndFuture,
	Listed,
	ManagedByUser,
	UserAssignedAsTeamMember,
	ManagedByResourcesManagedByUser,
	AssignedToResourcesManagedByUser,
	OwnerAtSameRbsNode
}
