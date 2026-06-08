using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Workflow.Activities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024CF RID: 9423
	[CorrelationParameter("workflowId")]
	[ExternalDataExchange]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface ISharePointService
	{
		// Token: 0x060170B2 RID: 94386
		void LogToHistoryList(Guid workflowId, SPWorkflowHistoryEventType eventId, int userId, TimeSpan duration, string outcome, string description, string otherData);

		// Token: 0x060170B3 RID: 94387
		void SetState(Guid workflowId, int index, int state);

		// Token: 0x060170B4 RID: 94388
		void SendEmail(Guid workflowId, bool includeStatus, StringDictionary headers, string body);

		// Token: 0x060170B5 RID: 94389
		void UpdateAllTasks(Guid workflowId, SPWorkflowTaskProperties properties);

		// Token: 0x060170B6 RID: 94390
		[CorrelationInitializer]
		void InitializeWorkflow(Guid workflowId);

		// Token: 0x14000060 RID: 96
		// (add) Token: 0x060170B7 RID: 94391
		// (remove) Token: 0x060170B8 RID: 94392
		[CorrelationAlias("workflowId", "e.workflowId")]
		[CorrelationInitializer]
		event EventHandler<SPActivationEventArgs> OnWorkflowActivated;

		// Token: 0x14000061 RID: 97
		// (add) Token: 0x060170B9 RID: 94393
		// (remove) Token: 0x060170BA RID: 94394
		[CorrelationAlias("workflowId", "e.workflowId")]
		event EventHandler<SPItemEventArgs> OnWorkflowItemChanged;

		// Token: 0x14000062 RID: 98
		// (add) Token: 0x060170BB RID: 94395
		// (remove) Token: 0x060170BC RID: 94396
		[CorrelationAlias("workflowId", "e.workflowId")]
		event EventHandler<SPItemEventArgs> OnWorkflowItemDeleted;
	}
}
