using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[Obsolete("Use the SPSecurableObject class instead")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISecurableObject
{
	SPRoleAssignmentCollection RoleAssignments { get; }

	bool HasUniqueRoleAssignments { get; }

	SPBasePermissions EffectiveBasePermissions { get; }

	SPReusableAcl ReusableAcl { get; }

	ISecurableObject FirstUniqueAncestor { get; }

	SPRoleDefinitionBindingCollection AllRolesForCurrentUser { get; }

	void CheckPermissions(SPBasePermissions permissionMask);

	bool DoesUserHavePermissions(SPBasePermissions permissionMask);

	void ResetRoleInheritance();

	void BreakRoleInheritance(bool copyRoleAssignments);
}
