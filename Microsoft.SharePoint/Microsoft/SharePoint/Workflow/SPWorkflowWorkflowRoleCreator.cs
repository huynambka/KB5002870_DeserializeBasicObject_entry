using System;
using System.Security.Permissions;
using System.Workflow.Activities;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x0200250D RID: 9485
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class SPWorkflowWorkflowRoleCreator
	{
		// Token: 0x060173C1 RID: 95169 RVA: 0x008E1FB1 File Offset: 0x008E01B1
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.AbstractReturnType)]
		public static WorkflowRole GetWorkflowRoleForPermission(SPWeb web, SPBasePermissions perm)
		{
			return new SPWorkflowRoleProvider(web, perm, SPWorkflowRoleProviderType.BasePermission);
		}

		// Token: 0x060173C2 RID: 95170 RVA: 0x008E1FBB File Offset: 0x008E01BB
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.AbstractReturnType)]
		public static WorkflowRole GetWorkflowRoleForPermission(SPList list, SPBasePermissions perm)
		{
			return new SPWorkflowRoleProvider(list, perm, SPWorkflowRoleProviderType.BasePermission);
		}

		// Token: 0x060173C3 RID: 95171 RVA: 0x008E1FC5 File Offset: 0x008E01C5
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.AbstractReturnType)]
		public static WorkflowRole GetWorkflowRoleForPermission(SPListItem item, SPBasePermissions perm)
		{
			return new SPWorkflowRoleProvider(item, perm, SPWorkflowRoleProviderType.BasePermission);
		}

		// Token: 0x060173C4 RID: 95172 RVA: 0x008E1FCF File Offset: 0x008E01CF
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.AbstractReturnType)]
		public static WorkflowRole GetWorkflowRoleForGroups(SPWeb web, string Name)
		{
			return new SPWorkflowRoleProvider(web, Name, SPWorkflowRoleProviderType.Group);
		}
	}
}
