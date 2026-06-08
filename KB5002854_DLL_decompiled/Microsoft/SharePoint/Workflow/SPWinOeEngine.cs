using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Workflow;

internal class SPWinOeEngine : SPWorkflowEngineBase
{
	public override bool IsReentrant => true;

	public override bool IsGlobal => true;

	public SPWinOeEngine()
		: base("SPWinOeEngine")
	{
	}

	internal override SPWorkflow CreateWorkflow(object context, SPWorkflowAssociation association, SPWorkflowEvent startEvent, bool bCreateOnly)
	{
		SPList parentList = association.ParentList;
		SPWeb parentWeb = association.ParentWeb;
		try
		{
			Guid pWorkflowInstanceId = Guid.Empty;
			if (parentList != null)
			{
				int num = -1;
				int lItemLevel = 0;
				int num2 = 0;
				if (context != null && context is SPListItem)
				{
					num = ((SPListItem)context).ID;
					lItemLevel = (int)((SPListItem)context).Level;
					num2 = Convert.ToInt32(((SPListItem)context).GetValue("owshiddenversion"), CultureInfo.InvariantCulture);
					if (startEvent.IsAutostart && num2 < 3)
					{
						num2 = 0;
					}
				}
				SPSecurity.SetListInHttpContext(HttpContext.Current, parentList.InternalName);
				parentWeb.Request.AddWorkflowToListItem(parentWeb.Url, parentList.InternalName, Convert.ToInt32(num, CultureInfo.InvariantCulture), lItemLevel, num2, association.Id, ref pWorkflowInstanceId, association.TaskListId, association.InternalNameStatusField, startEvent.RunAsUserId, null, startEvent.Id);
				if (context != null && context is SPListItem)
				{
					((SPListItem)context).DirtyWorkflowsCache();
				}
			}
			else
			{
				parentWeb.Request.AddWorkflowToSite(parentWeb.Url, association.Id, ref pWorkflowInstanceId, association.TaskListId, startEvent.RunAsUserId, null, startEvent.Id);
			}
			SPWorkflow sPWorkflow = new SPWorkflow(association.ParentWeb, pWorkflowInstanceId, !bCreateOnly);
			sPWorkflow.InitForNewWorkflow(association);
			sPWorkflow.Context = context;
			return sPWorkflow;
		}
		catch (SPException ex)
		{
			if (ex.ErrorCode == 183)
			{
				throw new SPException(SPResource.GetString("WorkflowCantStartAlreadyExists"), ex.ErrorCode);
			}
			if (ex.ErrorCode == -2147016369)
			{
				throw new SPException(SPResource.GetString("WorkflowCannotStartDuplicateCorrelationId"), ex.ErrorCode);
			}
			throw ex;
		}
		catch (Exception)
		{
			throw;
		}
		finally
		{
			if (!bCreateOnly)
			{
				parentList?.ShowWorkflowStatusFieldElev(association);
			}
		}
	}

	internal override bool RunWorkflow(SPWorkflowHostService host, SPWorkflow workflow, Collection<SPWorkflowEvent> events, TimeSpan timeOut)
	{
		if (workflow == null)
		{
			throw new ArgumentNullException();
		}
		SPWinOeHostServices sPWinOeHostServices = (SPWinOeHostServices)host;
		SPWorkflowTemplate baseTemplate = workflow.ParentAssociation.BaseTemplate;
		using (SPWorkflowInstance sPWorkflowInstance = host.CreateInstance(workflow))
		{
			int num = 0;
			SPWinOeWorkflow sPWinOeWorkflow = sPWorkflowInstance as SPWinOeWorkflow;
			while (events.Count > 0 && num++ < 5)
			{
				bool flag = false;
				if (!sPWinOeWorkflow.BeginProcessing())
				{
					return false;
				}
				ULS.SendTraceTag(1878152u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Processing {0} events for workflow instance: {1}, processing id: {2}", events.Count, workflow.InstanceId, workflow.ProcessingId);
				foreach (SPWorkflowEvent @event in events)
				{
					if (!sPWinOeWorkflow.IsLocked)
					{
						ULS.SendTraceTag(1878153u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Stopped processing events for workflow instance: {0} because the instance is unlocked.", workflow.InstanceId);
						break;
					}
					ULS.SendTraceTag(1878154u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Processing event {0} with id {1} for workflow instance: {2}, processing id: {3}", @event.EventName, @event.Id, workflow.InstanceId, workflow.ProcessingId);
					try
					{
						if (@event.Id == Guid.Empty || @event.IsActivation || @event.EventType == SPWorkflowGUIDs.WorkflowTimerType || workflow.EventReceivers.EventReceiverDefinitionExist(@event.Id))
						{
							ULS.SendTraceTag(3540890u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Sending event {0} of type {1} to instance {2}", @event.Id, @event.EventType, workflow.InstanceId);
							sPWinOeHostServices.Send(workflow, sPWinOeWorkflow, @event);
							ULS.SendTraceTag(3540891u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Event {0} successfully sent to instance {1}", @event.Id, workflow.InstanceId);
							flag = true;
						}
						else if (@event.WorkItem != null)
						{
							ULS.SendTraceTag(3540892u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Event {0} for work item {1} was not delivered to instance {2}. IsActivation: {3}, event type: {4}, event receiver def exists: {5}", @event.Id, @event.WorkItem.Id, workflow.InstanceId, @event.IsActivation, @event.EventType, workflow.EventReceivers.EventReceiverDefinitionExist(@event.Id).ToString());
							@event.WorkItem.Delete();
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(959657580u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Engine RunWorkflow: {0}", ex.ToString());
						workflow.LastRuntimeError = ex;
						if (@event.WorkItem != null)
						{
							ULS.SendTraceTag(3540893u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Deleting work item {0} of type {1} for event {2}, event type {3} that could not be delivered to instance {4}", @event.WorkItem.Id, @event.WorkItem.Type, @event.Id, @event.EventType, sPWorkflowInstance.InstanceId);
							@event.WorkItem.Delete();
						}
						host.DehydrateInstance(sPWorkflowInstance);
					}
				}
				events.Clear();
				sPWinOeWorkflow.DoneProcessingEvents();
				if (flag)
				{
					try
					{
						ULS.SendTraceTag(959657581u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "RunWorkflow: Events successfully delivered to Instance: {0}, Association: {1}, BaseTemplate: {2}, processing id: {3}", workflow.InstanceId.ToString(), workflow.AssociationId.ToString(), baseTemplate.Id.ToString(), workflow.ProcessingId);
					}
					catch
					{
					}
					if (host.WaitUntilInstanceIdle(sPWorkflowInstance, timeOut) && num + 1 < 5)
					{
						sPWinOeHostServices.ProcessMoreEvents(sPWinOeWorkflow, events);
					}
				}
				sPWinOeWorkflow.EndProcessing();
			}
		}
		return true;
	}
}
