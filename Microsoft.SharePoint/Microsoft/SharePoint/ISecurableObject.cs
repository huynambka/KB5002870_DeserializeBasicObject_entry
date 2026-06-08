using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02000AE0 RID: 2784
	[Obsolete("Use the SPSecurableObject class instead")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface ISecurableObject
	{
		// Token: 0x1700220B RID: 8715
		// (get) Token: 0x0600756B RID: 30059
		SPRoleAssignmentCollection RoleAssignments { get; }

		// Token: 0x1700220C RID: 8716
		// (get) Token: 0x0600756C RID: 30060
		bool HasUniqueRoleAssignments { get; }

		// Token: 0x1700220D RID: 8717
		// (get) Token: 0x0600756D RID: 30061
		SPBasePermissions EffectiveBasePermissions { get; }

		// Token: 0x1700220E RID: 8718
		// (get) Token: 0x0600756E RID: 30062
		SPReusableAcl ReusableAcl { get; }

		// Token: 0x1700220F RID: 8719
		// (get) Token: 0x0600756F RID: 30063
		ISecurableObject FirstUniqueAncestor { get; }

		// Token: 0x17002210 RID: 8720
		// (get) Token: 0x06007570 RID: 30064
		SPRoleDefinitionBindingCollection AllRolesForCurrentUser { get; }

		// Token: 0x06007571 RID: 30065
		void CheckPermissions(SPBasePermissions permissionMask);

		// Token: 0x06007572 RID: 30066
		bool DoesUserHavePermissions(SPBasePermissions permissionMask);

		// Token: 0x06007573 RID: 30067
		void ResetRoleInheritance();

		// Token: 0x06007574 RID: 30068
		void BreakRoleInheritance(bool copyRoleAssignments);
	}
}
