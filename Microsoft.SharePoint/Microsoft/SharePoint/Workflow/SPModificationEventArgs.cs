using System;
using System.Security.Permissions;
using System.Workflow.Activities;
using System.Workflow.Runtime;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024D0 RID: 9424
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class SPModificationEventArgs : ExternalDataEventArgs
	{
		// Token: 0x060170BD RID: 94397 RVA: 0x008C978E File Offset: 0x008C798E
		internal SPModificationEventArgs(Guid modificationId, string user, string data)
			: base(Guid.Empty, null, null)
		{
			this.modificationId = modificationId;
			this.user = user;
			this.data = data;
		}

		// Token: 0x060170BE RID: 94398 RVA: 0x008C97B2 File Offset: 0x008C79B2
		internal SPModificationEventArgs(Guid workflowId, IPendingWork workHandler, object workItem)
			: base(workflowId, workHandler, workItem)
		{
		}

		// Token: 0x0400EF5D RID: 61277
		public Guid modificationId;

		// Token: 0x0400EF5E RID: 61278
		public string user;

		// Token: 0x0400EF5F RID: 61279
		public string data;
	}
}
