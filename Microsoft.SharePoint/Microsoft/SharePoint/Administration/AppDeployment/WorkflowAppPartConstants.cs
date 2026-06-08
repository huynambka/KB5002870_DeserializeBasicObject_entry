using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000D25 RID: 3365
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public static class WorkflowAppPartConstants
	{
		// Token: 0x17002B0D RID: 11021
		// (get) Token: 0x06008F9A RID: 36762 RVA: 0x003E5642 File Offset: 0x003E3842
		public static Guid WorkflowAppPartTypePersistedObjectGuid
		{
			get
			{
				return WorkflowAppPartConstants.workflowAppPartTypePersistedObjectGuid;
			}
		}

		// Token: 0x17002B0E RID: 11022
		// (get) Token: 0x06008F9B RID: 36763 RVA: 0x003E5649 File Offset: 0x003E3849
		public static string WorkflowAppPartTypePersistedObjectName
		{
			get
			{
				return "WorkflowAppPartTypePersistedObject";
			}
		}

		// Token: 0x04005049 RID: 20553
		private static Guid workflowAppPartTypePersistedObjectGuid = new Guid("4527F25C-501E-41E6-9DDF-67FF26BB9100");
	}
}
