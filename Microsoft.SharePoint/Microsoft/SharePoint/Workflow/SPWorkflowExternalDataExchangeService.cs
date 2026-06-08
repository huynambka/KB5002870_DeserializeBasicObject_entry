using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using System.Transactions;
using System.Workflow.Activities;
using System.Workflow.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024CD RID: 9421
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPWorkflowExternalDataExchangeService
	{
		// Token: 0x0601709C RID: 94364 RVA: 0x008C94E9 File Offset: 0x008C76E9
		public static void RaiseEvent(SPWeb web, Guid workflowId, Type eventType, string eventName, object[] eventData)
		{
			SPWorkflowExternalDataExchangeService.RaiseEvent(web, web.CurrentUser.ID, workflowId, eventType, eventName, eventData, SPWorkflowRunOptions.SynchronousAllowPostpone);
		}

		// Token: 0x0601709D RID: 94365 RVA: 0x008C9504 File Offset: 0x008C7704
		public static void RaiseEvent(SPWeb web, int userId, Guid workflowId, Type eventType, string eventName, object[] eventData, SPWorkflowRunOptions runOptions)
		{
			if (eventData != null)
			{
				foreach (object obj in eventData)
				{
					if (obj != null && !obj.GetType().IsSerializable)
					{
						throw new ArgumentException();
					}
				}
			}
			Collection<SPWorkflowEvent> collection = new Collection<SPWorkflowEvent>();
			collection.Add(new SPWorkflowEvent(eventName, eventType, null, false)
			{
				RunAsUserId = userId,
				EventData = eventData
			});
			if (web.CurrentUser.ID == 1073741823)
			{
				ULS.SendTraceTag(1878155U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "In RaiseEvent(), calling RunWorkflowElev for instance {0}, event type: {1}", new object[] { workflowId, eventType });
				SPWorkflow spworkflow = new SPWorkflow(web, workflowId, true);
				web.Site.WorkflowManager.RunWorkflowElev(spworkflow, collection, (SPWorkflowRunOptionsInternal)runOptions);
				return;
			}
			ULS.SendTraceTag(1878156U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "In RaiseEvent(), calling RunWorkflow for instance {0}, event type: {1}", new object[] { workflowId, eventType });
			web.Site.WorkflowManager.RunWorkflow(null, web, workflowId, collection, runOptions);
		}

		// Token: 0x0601709E RID: 94366 RVA: 0x008C9613 File Offset: 0x008C7813
		public void AddBatch(SPWorkflowExternalDataExchangeService.BatchOperation operation, object[] arguments)
		{
			SPWinOeHostServices.CurrentBatch.Add(this.PendingWorkBatch, new SPPendingWork(operation, SPWorkflowPendingWorkOptions.None, arguments));
		}

		// Token: 0x0601709F RID: 94367 RVA: 0x008C962D File Offset: 0x008C782D
		public virtual void BeforeWorkflowRun(SPWorkflow workflow, IPendingWork pendingWork)
		{
		}

		// Token: 0x060170A0 RID: 94368 RVA: 0x008C962F File Offset: 0x008C782F
		public virtual void AfterWorkflowRun(Guid instanceId)
		{
		}

		// Token: 0x060170A1 RID: 94369
		public abstract void CreateSubscription(MessageEventSubscription subscription);

		// Token: 0x060170A2 RID: 94370
		public abstract void DeleteSubscription(Guid subscriptionId);

		// Token: 0x060170A3 RID: 94371
		public abstract void CallEventHandler(Type eventType, string eventName, object[] eventData, SPWorkflow workflow, string identity, IPendingWork workHandler, object workItem);

		// Token: 0x060170A4 RID: 94372 RVA: 0x008C9634 File Offset: 0x008C7834
		internal Type GetInterfaceType(Guid id)
		{
			foreach (Type type in base.GetType().GetInterfaces())
			{
				if (type.GUID == id)
				{
					return type;
				}
			}
			return null;
		}

		// Token: 0x060170A5 RID: 94373 RVA: 0x008C9674 File Offset: 0x008C7874
		internal void RunEvent(SPWorkflowEvent workflowEvent, SPWorkflow workflow, IPendingWork workHandler, SPPendingWork eventDequeue)
		{
			Type interfaceType = this.GetInterfaceType(workflowEvent.EventType);
			if (interfaceType != null)
			{
				string text = null;
				if (workflowEvent.RunAsUserId <= 0)
				{
					text = null;
				}
				else if (workflowEvent.RunAsUserId == 1073741823)
				{
					text = workflow.ParentWeb.Site.SystemAccount.LoginName;
				}
				else if (workflow.ParentWeb.CurrentUser != null && workflowEvent.RunAsUserId == workflow.ParentWeb.CurrentUser.ID)
				{
					text = workflow.ParentWeb.CurrentUser.LoginName;
				}
				else
				{
					SPUser byIDNoThrow = workflow.ParentWeb.SiteUsers.GetByIDNoThrow(workflowEvent.RunAsUserId);
					if (byIDNoThrow != null)
					{
						text = byIDNoThrow.LoginName;
					}
				}
				this.CallEventHandler(interfaceType, workflowEvent.EventName, workflowEvent.EventData, workflow, text, workHandler, eventDequeue);
			}
		}

		// Token: 0x060170A6 RID: 94374 RVA: 0x008C973F File Offset: 0x008C793F
		internal void SetHost(SPWinOeHostServices host)
		{
			this.m_host = host;
		}

		// Token: 0x060170A7 RID: 94375 RVA: 0x008C9748 File Offset: 0x008C7948
		internal void TriggerBeforeWorkflowRun(SPWorkflow workflow, IPendingWork pendingWork)
		{
			this.BeforeWorkflowRun(workflow, pendingWork);
		}

		// Token: 0x060170A8 RID: 94376 RVA: 0x008C9752 File Offset: 0x008C7952
		internal void TriggerAfterWorkflowRun(Guid instanceId)
		{
			this.AfterWorkflowRun(instanceId);
		}

		// Token: 0x060170A9 RID: 94377 RVA: 0x008C975B File Offset: 0x008C795B
		internal void SetParent(SPWorkflowExternalDataExchangeServiceCollection parent)
		{
			this.m_parentCollection = parent;
		}

		// Token: 0x17006E66 RID: 28262
		// (get) Token: 0x060170AA RID: 94378 RVA: 0x008C9764 File Offset: 0x008C7964
		public SPWorkflowExternalDataExchangeServiceCollection ParentCollection
		{
			get
			{
				return this.m_parentCollection;
			}
		}

		// Token: 0x17006E67 RID: 28263
		// (get) Token: 0x060170AB RID: 94379 RVA: 0x008C976C File Offset: 0x008C796C
		public IPendingWork PendingWorkBatch
		{
			get
			{
				return this.m_host.PendingWorkBatch;
			}
		}

		// Token: 0x17006E68 RID: 28264
		// (get) Token: 0x060170AC RID: 94380 RVA: 0x008C9779 File Offset: 0x008C7979
		public SPWorkflow CurrentWorkflow
		{
			get
			{
				return this.m_host.CurrentWorkflow;
			}
		}

		// Token: 0x0400EF5B RID: 61275
		private SPWinOeHostServices m_host;

		// Token: 0x0400EF5C RID: 61276
		private SPWorkflowExternalDataExchangeServiceCollection m_parentCollection;

		// Token: 0x020024CE RID: 9422
		// (Invoke) Token: 0x060170AF RID: 94383
		public delegate void BatchOperation(Transaction transaction, params object[] arguments);
	}
}
