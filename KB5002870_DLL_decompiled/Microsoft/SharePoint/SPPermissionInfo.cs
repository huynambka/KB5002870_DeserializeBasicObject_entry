using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPPermissionInfo
{
	private SPBasePermissions permissions;

	private Collection<SPRoleAssignment> roleAssignments;

	public SPBasePermissions Permissions => permissions;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.CollectionOfSPTypesReturnType)]
	public Collection<SPRoleAssignment> RoleAssignments => roleAssignments;

	internal SPPermissionInfo(SPBasePermissions permissions, Collection<SPRoleAssignment> roleAssignments)
	{
		this.permissions = permissions;
		this.roleAssignments = roleAssignments;
	}
}
