using System;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Workflow.Activities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024D5 RID: 9429
	[CorrelationParameter("taskId")]
	[ExternalDataExchange]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface ITaskService
	{
		// Token: 0x060170C8 RID: 94408
		[CorrelationInitializer]
		int CreateTask(Guid taskId, SPWorkflowTaskProperties properties, HybridDictionary specialPermissions);

		// Token: 0x060170C9 RID: 94409
		[CorrelationInitializer]
		int CreateTaskWithContentType(Guid taskId, SPWorkflowTaskProperties properties, string taskContentTypeId, HybridDictionary specialPermissions);

		// Token: 0x060170CA RID: 94410
		void UpdateTask(Guid taskId, SPWorkflowTaskProperties properties);

		// Token: 0x060170CB RID: 94411
		void DeleteTask(Guid taskId);

		// Token: 0x060170CC RID: 94412
		void CompleteTask(Guid taskId, string taskOutcome);

		// Token: 0x060170CD RID: 94413
		void RollbackTask(Guid taskId, string reason);

		// Token: 0x14000064 RID: 100
		// (add) Token: 0x060170CE RID: 94414
		// (remove) Token: 0x060170CF RID: 94415
		[CorrelationAlias("taskId", "e.taskId")]
		event EventHandler<SPTaskServiceEventArgs> OnTaskCreated;

		// Token: 0x14000065 RID: 101
		// (add) Token: 0x060170D0 RID: 94416
		// (remove) Token: 0x060170D1 RID: 94417
		[CorrelationAlias("taskId", "e.taskId")]
		event EventHandler<SPTaskServiceEventArgs> OnTaskDeleted;

		// Token: 0x14000066 RID: 102
		// (add) Token: 0x060170D2 RID: 94418
		// (remove) Token: 0x060170D3 RID: 94419
		[CorrelationAlias("taskId", "e.taskId")]
		event EventHandler<SPTaskServiceEventArgs> OnTaskChanged;
	}
}
