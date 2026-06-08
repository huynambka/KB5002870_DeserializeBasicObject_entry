using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020015B3 RID: 5555
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPPermissionInfo
	{
		// Token: 0x0600E2A8 RID: 58024 RVA: 0x00594998 File Offset: 0x00592B98
		internal SPPermissionInfo(SPBasePermissions permissions, Collection<SPRoleAssignment> roleAssignments)
		{
			this.permissions = permissions;
			this.roleAssignments = roleAssignments;
		}

		// Token: 0x17004519 RID: 17689
		// (get) Token: 0x0600E2A9 RID: 58025 RVA: 0x005949AE File Offset: 0x00592BAE
		public SPBasePermissions Permissions
		{
			get
			{
				return this.permissions;
			}
		}

		// Token: 0x1700451A RID: 17690
		// (get) Token: 0x0600E2AA RID: 58026 RVA: 0x005949B6 File Offset: 0x00592BB6
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.CollectionOfSPTypesReturnType)]
		public Collection<SPRoleAssignment> RoleAssignments
		{
			get
			{
				return this.roleAssignments;
			}
		}

		// Token: 0x04008E9F RID: 36511
		private SPBasePermissions permissions;

		// Token: 0x04008EA0 RID: 36512
		private Collection<SPRoleAssignment> roleAssignments;
	}
}
