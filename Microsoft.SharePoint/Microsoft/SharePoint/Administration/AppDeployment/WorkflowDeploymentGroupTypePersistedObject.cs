using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x02000D29 RID: 3369
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class WorkflowDeploymentGroupTypePersistedObject : SPPersistedObject
	{
		// Token: 0x06008FA5 RID: 36773 RVA: 0x003E5731 File Offset: 0x003E3931
		public WorkflowDeploymentGroupTypePersistedObject()
		{
		}

		// Token: 0x06008FA6 RID: 36774 RVA: 0x003E5739 File Offset: 0x003E3939
		public WorkflowDeploymentGroupTypePersistedObject(string name, SPPersistedObject parent, Guid id)
			: base(name, parent, id)
		{
		}

		// Token: 0x17002B12 RID: 11026
		// (get) Token: 0x06008FA7 RID: 36775 RVA: 0x003E5744 File Offset: 0x003E3944
		// (set) Token: 0x06008FA8 RID: 36776 RVA: 0x003E574C File Offset: 0x003E394C
		public string DeploymentGroupAssemblyQualifiedTypeName
		{
			get
			{
				return this.deploymentGroupAssemblyQualifiedTypeName;
			}
			set
			{
				this.deploymentGroupAssemblyQualifiedTypeName = value;
			}
		}

		// Token: 0x0400504C RID: 20556
		[Persisted]
		private string deploymentGroupAssemblyQualifiedTypeName;
	}
}
