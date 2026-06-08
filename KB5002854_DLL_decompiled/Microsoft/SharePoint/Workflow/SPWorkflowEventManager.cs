using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow;

internal class SPWorkflowEventManager
{
	private static SPEventManager m_eventManager;

	public SPEventManager SPEventManager
	{
		get
		{
			if (m_eventManager == null)
			{
				m_eventManager = new SPEventManager();
			}
			return m_eventManager;
		}
	}

	internal static bool ValidWorkflowEvent(SPEventReceiverType eventType)
	{
		switch (eventType)
		{
		case SPEventReceiverType.WorkflowStarting:
		case SPEventReceiverType.WorkflowStarted:
		case SPEventReceiverType.WorkflowPostponed:
		case SPEventReceiverType.WorkflowCompleted:
			return true;
		default:
			return false;
		}
	}

	internal static bool ValidWorkflowCompletionType(SPWorkflowEventCompletionType completionType)
	{
		switch (completionType)
		{
		case SPWorkflowEventCompletionType.Completed:
		case SPWorkflowEventCompletionType.FailedOnStart:
		case SPWorkflowEventCompletionType.Errored:
		case SPWorkflowEventCompletionType.ExternallyTerminated:
		case SPWorkflowEventCompletionType.InternallyTerminated:
			return true;
		default:
			return false;
		}
	}

	internal static bool FireWorkflowStartingEvent(SPWorkflow workflow, Guid correlationId, SPWorkflowActivationProperties activationProperties, out SPWorkflowEventProperties outProperties)
	{
		try
		{
			using (new SPMonitoredScope("FireWorkflowStartingEvent", 1000u, new SPSqlQueryCounter(), new SPRequestUsageCounter()))
			{
				SPWorkflowEventProperties sPWorkflowEventProperties = new SPWorkflowEventProperties(workflow, correlationId, SPEventReceiverType.WorkflowStarting, activationProperties);
				FireWorkflowEvent(workflow, sPWorkflowEventProperties);
				outProperties = sPWorkflowEventProperties;
			}
			return true;
		}
		catch (Exception)
		{
			outProperties = null;
			return false;
		}
	}

	internal static bool FireWorkflowStartedEvent(SPWorkflow workflow, string initiationData, string associationData)
	{
		try
		{
			using (new SPMonitoredScope("FireWorkflowStartedEvent", 1000u, new SPSqlQueryCounter(), new SPRequestUsageCounter()))
			{
				SPWorkflowEventProperties properties = new SPWorkflowEventProperties(workflow, SPEventReceiverType.WorkflowStarted, initiationData, associationData);
				FireWorkflowEvent(workflow, properties);
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	internal static bool FireWorkflowPostponedEvent(SPWorkflow workflow, SPWorkflowPostponedEventType postponedEvent)
	{
		try
		{
			using (new SPMonitoredScope("FireWorkflowPostponedEvent", 1000u, new SPSqlQueryCounter(), new SPRequestUsageCounter()))
			{
				SPWorkflowEventProperties properties = new SPWorkflowEventProperties(workflow, SPEventReceiverType.WorkflowPostponed, postponedEvent);
				FireWorkflowEvent(workflow, properties);
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	internal static bool FireWorkflowCompletedEvent(SPWorkflow workflow, SPWorkflowEventCompletionType completionType, int terminatedByUserId, Exception errorException)
	{
		try
		{
			using (new SPMonitoredScope("FireWorkflowCompletedEvent", 1000u, new SPSqlQueryCounter(), new SPRequestUsageCounter()))
			{
				SPWorkflowEventProperties properties = new SPWorkflowEventProperties(workflow, SPEventReceiverType.WorkflowCompleted, completionType, terminatedByUserId, errorException);
				FireWorkflowEvent(workflow, properties);
			}
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static void FireWorkflowEvent(SPWorkflow workflow, SPWorkflowEventProperties properties)
	{
		if (properties == null)
		{
			return;
		}
		SPEventReceiverType eventType = properties.EventType;
		SPListItem parentItem = workflow.ParentItem;
		SPList parentList = workflow.ParentList;
		SPWeb parentWeb = workflow.ParentWeb;
		SPContentType parentContentType = null;
		SPSite sPSite = null;
		if (parentItem != null)
		{
			parentContentType = parentItem.ContentType;
		}
		if (parentWeb != null)
		{
			sPSite = parentWeb.Site;
		}
		List<SPEventReceiverDefinition> list = new List<SPEventReceiverDefinition>();
		List<SPEventReceiverDefinition> list2 = new List<SPEventReceiverDefinition>();
		if (parentList != null)
		{
			foreach (SPEventReceiverDefinition eventReceiver in parentList.EventReceivers)
			{
				if (IsValidReceiver(eventReceiver, eventType, parentContentType))
				{
					if (eventReceiver.Synchronization == SPEventReceiverSynchronization.Synchronous)
					{
						list.Add(eventReceiver);
					}
					else if (eventReceiver.Synchronization == SPEventReceiverSynchronization.Asynchronous)
					{
						list2.Add(eventReceiver);
					}
				}
			}
		}
		if (parentWeb != null)
		{
			SPEventReceiverDefinitionCollection sPEventReceiverDefinitionCollection = new SPEventReceiverDefinitionCollection(parentWeb);
			foreach (SPEventReceiverDefinition item in sPEventReceiverDefinitionCollection)
			{
				if (IsValidReceiver(item, eventType, null))
				{
					if (item.Synchronization == SPEventReceiverSynchronization.Synchronous)
					{
						list.Add(item);
					}
					else if (item.Synchronization == SPEventReceiverSynchronization.Asynchronous)
					{
						list2.Add(item);
					}
				}
			}
		}
		if (sPSite != null)
		{
			SPEventReceiverDefinitionCollection sPEventReceiverDefinitionCollection2 = new SPEventReceiverDefinitionCollection(sPSite, parentWeb);
			foreach (SPEventReceiverDefinition item2 in sPEventReceiverDefinitionCollection2)
			{
				if (IsValidReceiver(item2, eventType, null))
				{
					if (item2.Synchronization == SPEventReceiverSynchronization.Synchronous)
					{
						list.Add(item2);
					}
					else if (item2.Synchronization == SPEventReceiverSynchronization.Asynchronous)
					{
						list2.Add(item2);
					}
				}
			}
		}
		byte[] userToken = parentWeb.CurrentUser.UserToken.BinaryToken;
		if (SetReceiversInArray(list, out var receiverArray) > 0)
		{
			SPEventManager.ExecuteWorkflowEventReceivers(ref userToken, SPUtility.GetCurrentThreadLockerId(), receiverArray, properties);
		}
		if (SetReceiversInArray(list2, out receiverArray) > 0)
		{
			SPEventManager.EnqueueWorkflowEventReceivers(ref userToken, receiverArray, properties);
		}
	}

	private static int SetReceiversInArray(List<SPEventReceiverDefinition> receiverList, out object[,] receiverArray)
	{
		int num = 0;
		receiverArray = null;
		if (receiverList == null)
		{
			return num;
		}
		receiverArray = new object[SPEventManager.EventReceiverObjectSize, receiverList.Count];
		foreach (SPEventReceiverDefinition receiver in receiverList)
		{
			if (num <= receiverArray.GetUpperBound(1))
			{
				SPEventManager.SetReceiverInfo(receiverArray, num++, receiver);
				continue;
			}
			break;
		}
		return num;
	}

	private static bool IsValidReceiver(SPEventReceiverDefinition receiver, SPEventReceiverType eventType, SPContentType parentContentType)
	{
		if (receiver == null || receiver.Type != eventType)
		{
			return false;
		}
		if (receiver.ContextItemId != 0)
		{
			return false;
		}
		if (receiver.SourceType == SPEventReceiverSource.ContentType && parentContentType != null && parentContentType.Id != new SPContentTypeId(receiver.SourceId))
		{
			return false;
		}
		return true;
	}

	internal static bool RunWorkflowEventReceiverHelper(object receiver, SPEventManager.SPUserCodeInfo userCodeInfo, object properties, SPEventContext context, string receiverData)
	{
		if (properties == null)
		{
			return false;
		}
		if (receiver == null)
		{
			return false;
		}
		SPWorkflowEventReceiver receiver2 = (SPWorkflowEventReceiver)receiver;
		SPWorkflowEventProperties sPWorkflowEventProperties = (SPWorkflowEventProperties)properties;
		RunWorkflowEventReceiver(receiver2, userCodeInfo, sPWorkflowEventProperties, receiverData);
		return sPWorkflowEventProperties.Status != SPEventReceiverStatus.Continue;
	}

	private static void RunWorkflowEventReceiver(SPWorkflowEventReceiver receiver, SPEventManager.SPUserCodeInfo userCodeInfo, SPWorkflowEventProperties properties, string receiverData)
	{
		if (properties != null && receiver != null)
		{
			SPEventReceiverType eventType = properties.EventType;
			properties.SetReceiverData(receiverData);
			properties.Status = SPEventReceiverStatus.Continue;
			switch (eventType)
			{
			case SPEventReceiverType.WorkflowStarting:
				receiver.WorkflowStarting(properties);
				break;
			case SPEventReceiverType.WorkflowStarted:
				receiver.WorkflowStarted(properties);
				break;
			case SPEventReceiverType.WorkflowPostponed:
				receiver.WorkflowPostponed(properties);
				break;
			case SPEventReceiverType.WorkflowCompleted:
				receiver.WorkflowCompleted(properties);
				break;
			default:
				ULS.SendTraceTag(2002939758u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "RunWorkflowEventReceiver: Invalid Workflow Event Type");
				break;
			}
		}
	}
}
