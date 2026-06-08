using System;
using System.Security.Permissions;
using System.Workflow.Activities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024D1 RID: 9425
	[CorrelationParameter("modificationId")]
	[ExternalDataExchange]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public interface IWorkflowModificationService
	{
		// Token: 0x060170BF RID: 94399
		[CorrelationInitializer]
		void EnableWorkflowModification(Guid modificationId, string contextData);

		// Token: 0x060170C0 RID: 94400
		[CorrelationInitializer]
		void EnableWorkflowModificationOfType(Guid modificationId, Guid modificationTypeId, string contextData, string nameFormatData);

		// Token: 0x14000063 RID: 99
		// (add) Token: 0x060170C1 RID: 94401
		// (remove) Token: 0x060170C2 RID: 94402
		[CorrelationAlias("modificationId", "e.modificationId")]
		event EventHandler<SPModificationEventArgs> OnWorkflowModified;
	}
}
