using System;
using System.Collections;
using System.Security.Permissions;
using System.Workflow.Activities;
using System.Workflow.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024D6 RID: 9430
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public class SPListItemServiceEventArgs : ExternalDataEventArgs
	{
		// Token: 0x060170D4 RID: 94420 RVA: 0x008C97F4 File Offset: 0x008C79F4
		[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		internal SPListItemServiceEventArgs(Guid id, Guid listId, int itemId, string executor, Hashtable beforeProperties, Hashtable afterProperties)
			: base(Guid.Empty, null, null)
		{
			this.id = id;
			this.listId = listId;
			this.itemId = itemId;
			this.executor = executor;
			this.beforeProperties = beforeProperties;
			this.afterProperties = afterProperties;
		}

		// Token: 0x060170D5 RID: 94421 RVA: 0x008C9830 File Offset: 0x008C7A30
		internal SPListItemServiceEventArgs(Guid workflowId, IPendingWork workHandler, object workItem)
			: base(workflowId, workHandler, workItem)
		{
		}

		// Token: 0x0400EF69 RID: 61289
		public Guid id;

		// Token: 0x0400EF6A RID: 61290
		public Guid listId;

		// Token: 0x0400EF6B RID: 61291
		public int itemId;

		// Token: 0x0400EF6C RID: 61292
		public string executor;

		// Token: 0x0400EF6D RID: 61293
		public Hashtable beforeProperties;

		// Token: 0x0400EF6E RID: 61294
		public Hashtable afterProperties;
	}
}
