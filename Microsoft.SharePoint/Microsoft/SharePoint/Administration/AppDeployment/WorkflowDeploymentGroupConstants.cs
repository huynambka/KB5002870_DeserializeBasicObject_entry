using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000D28 RID: 3368
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public static class WorkflowDeploymentGroupConstants
	{
		// Token: 0x17002B10 RID: 11024
		// (get) Token: 0x06008FA2 RID: 36770 RVA: 0x003E5712 File Offset: 0x003E3912
		public static Guid WorkflowDeploymentGroupTypePersistedObjectGuid
		{
			get
			{
				return WorkflowDeploymentGroupConstants.workflowDeploymentGroupTypePersistedObjectGuid;
			}
		}

		// Token: 0x17002B11 RID: 11025
		// (get) Token: 0x06008FA3 RID: 36771 RVA: 0x003E5719 File Offset: 0x003E3919
		public static string WorkflowDeploymentGroupTypePersistedObjectName
		{
			get
			{
				return "WorkflowDeploymentGroupTypePersistedObject";
			}
		}

		// Token: 0x0400504B RID: 20555
		private static Guid workflowDeploymentGroupTypePersistedObjectGuid = new Guid("F0F5A80E-9FEB-4AAF-9E86-ABCF973D7881");
	}
}
