using System;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using System.Transactions;
using System.Workflow.Activities;
using System.Workflow.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPWorkflowExternalDataExchangeService
{
	public delegate void BatchOperation(Transaction transaction, params object[] arguments);

	private SPWinOeHostServices m_host;

	private SPWorkflowExternalDataExchangeServiceCollection m_parentCollection;

	public SPWorkflowExternalDataExchangeServiceCollection ParentCollection => m_parentCollection;

	public IPendingWork PendingWorkBatch => m_host.PendingWorkBatch;

	public SPWorkflow CurrentWorkflow => m_host.CurrentWorkflow;

	public static void RaiseEvent(SPWeb web, Guid workflowId, Type eventType, string eventName, object[] eventData)
	{
		RaiseEvent(web, web.CurrentUser.ID, workflowId, eventType, eventName, eventData, SPWorkflowRunOptions.SynchronousAllowPostpone);
	}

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
		SPWorkflowEvent sPWorkflowEvent = new SPWorkflowEvent(eventName, eventType, null, isActivation: false);
		sPWorkflowEvent.RunAsUserId = userId;
		sPWorkflowEvent.EventData = eventData;
		collection.Add(sPWorkflowEvent);
		if (web.CurrentUser.ID == 1073741823)
		{
			ULS.SendTraceTag(1878155u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "In RaiseEvent(), calling RunWorkflowElev for instance {0}, event type: {1}", workflowId, eventType);
			SPWorkflow workflow = new SPWorkflow(web, workflowId, fetchInstanceData: true);
			web.Site.WorkflowManager.RunWorkflowElev(workflow, collection, (SPWorkflowRunOptionsInternal)runOptions);
		}
		else
		{
			ULS.SendTraceTag(1878156u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "In RaiseEvent(), calling RunWorkflow for instance {0}, event type: {1}", workflowId, eventType);
			web.Site.WorkflowManager.RunWorkflow(null, web, workflowId, collection, runOptions);
		}
	}

	public void AddBatch(BatchOperation operation, object[] arguments)
	{
		SPWinOeHostServices.CurrentBatch.Add(PendingWorkBatch, new SPPendingWork(operation, SPWorkflowPendingWorkOptions.None, arguments));
	}

	public virtual void BeforeWorkflowRun(SPWorkflow workflow, IPendingWork pendingWork)
	{
	}

	public virtual void AfterWorkflowRun(Guid instanceId)
	{
	}

	public abstract void CreateSubscription(MessageEventSubscription subscription);

	public abstract void DeleteSubscription(Guid subscriptionId);

	public abstract void CallEventHandler(Type eventType, string eventName, object[] eventData, SPWorkflow workflow, string identity, IPendingWork workHandler, object workItem);

	internal Type GetInterfaceType(Guid id)
	{
		Type[] interfaces = GetType().GetInterfaces();
		foreach (Type type in interfaces)
		{
			if (type.GUID == id)
			{
				return type;
			}
		}
		return null;
	}

	internal void RunEvent(SPWorkflowEvent workflowEvent, SPWorkflow workflow, IPendingWork workHandler, SPPendingWork eventDequeue)
	{
		Type interfaceType = GetInterfaceType(workflowEvent.EventType);
		if (!(interfaceType != null))
		{
			return;
		}
		string identity = null;
		if (workflowEvent.RunAsUserId <= 0)
		{
			identity = null;
		}
		else if (workflowEvent.RunAsUserId == 1073741823)
		{
			identity = workflow.ParentWeb.Site.SystemAccount.LoginName;
		}
		else if (workflow.ParentWeb.CurrentUser != null && workflowEvent.RunAsUserId == workflow.ParentWeb.CurrentUser.ID)
		{
			identity = workflow.ParentWeb.CurrentUser.LoginName;
		}
		else
		{
			SPUser byIDNoThrow = workflow.ParentWeb.SiteUsers.GetByIDNoThrow(workflowEvent.RunAsUserId);
			if (byIDNoThrow != null)
			{
				identity = byIDNoThrow.LoginName;
			}
		}
		CallEventHandler(interfaceType, workflowEvent.EventName, workflowEvent.EventData, workflow, identity, workHandler, eventDequeue);
	}

	internal void SetHost(SPWinOeHostServices host)
	{
		m_host = host;
	}

	internal void TriggerBeforeWorkflowRun(SPWorkflow workflow, IPendingWork pendingWork)
	{
		BeforeWorkflowRun(workflow, pendingWork);
	}

	internal void TriggerAfterWorkflowRun(Guid instanceId)
	{
		AfterWorkflowRun(instanceId);
	}

	internal void SetParent(SPWorkflowExternalDataExchangeServiceCollection parent)
	{
		m_parentCollection = parent;
	}
}
