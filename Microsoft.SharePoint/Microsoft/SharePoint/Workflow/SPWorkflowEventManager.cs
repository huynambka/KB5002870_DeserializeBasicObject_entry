using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024B5 RID: 9397
	internal class SPWorkflowEventManager
	{
		// Token: 0x06016F47 RID: 94023 RVA: 0x008C02CC File Offset: 0x008BE4CC
		internal static bool ValidWorkflowEvent(SPEventReceiverType eventType)
		{
			if (eventType != SPEventReceiverType.WorkflowStarting)
			{
				switch (eventType)
				{
				case SPEventReceiverType.WorkflowStarted:
				case SPEventReceiverType.WorkflowPostponed:
				case SPEventReceiverType.WorkflowCompleted:
					break;
				default:
					return false;
				}
			}
			return true;
		}

		// Token: 0x06016F48 RID: 94024 RVA: 0x008C0300 File Offset: 0x008BE500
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

		// Token: 0x17006DE0 RID: 28128
		// (get) Token: 0x06016F49 RID: 94025 RVA: 0x008C032E File Offset: 0x008BE52E
		public SPEventManager SPEventManager
		{
			get
			{
				if (SPWorkflowEventManager.m_eventManager == null)
				{
					SPWorkflowEventManager.m_eventManager = new SPEventManager();
				}
				return SPWorkflowEventManager.m_eventManager;
			}
		}

		// Token: 0x06016F4A RID: 94026 RVA: 0x008C0348 File Offset: 0x008BE548
		internal static bool FireWorkflowStartingEvent(SPWorkflow workflow, Guid correlationId, SPWorkflowActivationProperties activationProperties, out SPWorkflowEventProperties outProperties)
		{
			bool flag;
			try
			{
				using (new SPMonitoredScope("FireWorkflowStartingEvent", 1000U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter(),
					new SPRequestUsageCounter()
				}))
				{
					SPWorkflowEventProperties spworkflowEventProperties = new SPWorkflowEventProperties(workflow, correlationId, SPEventReceiverType.WorkflowStarting, activationProperties);
					SPWorkflowEventManager.FireWorkflowEvent(workflow, spworkflowEventProperties);
					outProperties = spworkflowEventProperties;
				}
				flag = true;
			}
			catch (Exception)
			{
				outProperties = null;
				flag = false;
			}
			return flag;
		}

		// Token: 0x06016F4B RID: 94027 RVA: 0x008C03CC File Offset: 0x008BE5CC
		internal static bool FireWorkflowStartedEvent(SPWorkflow workflow, string initiationData, string associationData)
		{
			bool flag;
			try
			{
				using (new SPMonitoredScope("FireWorkflowStartedEvent", 1000U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter(),
					new SPRequestUsageCounter()
				}))
				{
					SPWorkflowEventProperties spworkflowEventProperties = new SPWorkflowEventProperties(workflow, SPEventReceiverType.WorkflowStarted, initiationData, associationData);
					SPWorkflowEventManager.FireWorkflowEvent(workflow, spworkflowEventProperties);
				}
				flag = true;
			}
			catch (Exception)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06016F4C RID: 94028 RVA: 0x008C0448 File Offset: 0x008BE648
		internal static bool FireWorkflowPostponedEvent(SPWorkflow workflow, SPWorkflowPostponedEventType postponedEvent)
		{
			bool flag;
			try
			{
				using (new SPMonitoredScope("FireWorkflowPostponedEvent", 1000U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter(),
					new SPRequestUsageCounter()
				}))
				{
					SPWorkflowEventProperties spworkflowEventProperties = new SPWorkflowEventProperties(workflow, SPEventReceiverType.WorkflowPostponed, postponedEvent);
					SPWorkflowEventManager.FireWorkflowEvent(workflow, spworkflowEventProperties);
				}
				flag = true;
			}
			catch (Exception)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06016F4D RID: 94029 RVA: 0x008C04C4 File Offset: 0x008BE6C4
		internal static bool FireWorkflowCompletedEvent(SPWorkflow workflow, SPWorkflowEventCompletionType completionType, int terminatedByUserId, Exception errorException)
		{
			bool flag;
			try
			{
				using (new SPMonitoredScope("FireWorkflowCompletedEvent", 1000U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter(),
					new SPRequestUsageCounter()
				}))
				{
					SPWorkflowEventProperties spworkflowEventProperties = new SPWorkflowEventProperties(workflow, SPEventReceiverType.WorkflowCompleted, completionType, terminatedByUserId, errorException);
					SPWorkflowEventManager.FireWorkflowEvent(workflow, spworkflowEventProperties);
				}
				flag = true;
			}
			catch (Exception)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06016F4E RID: 94030 RVA: 0x008C0544 File Offset: 0x008BE744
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
			SPContentType spcontentType = null;
			SPSite spsite = null;
			if (parentItem != null)
			{
				spcontentType = parentItem.ContentType;
			}
			if (parentWeb != null)
			{
				spsite = parentWeb.Site;
			}
			List<SPEventReceiverDefinition> list = new List<SPEventReceiverDefinition>();
			List<SPEventReceiverDefinition> list2 = new List<SPEventReceiverDefinition>();
			if (parentList != null)
			{
				foreach (object obj in parentList.EventReceivers)
				{
					SPEventReceiverDefinition speventReceiverDefinition = (SPEventReceiverDefinition)obj;
					if (SPWorkflowEventManager.IsValidReceiver(speventReceiverDefinition, eventType, spcontentType))
					{
						if (speventReceiverDefinition.Synchronization == SPEventReceiverSynchronization.Synchronous)
						{
							list.Add(speventReceiverDefinition);
						}
						else if (speventReceiverDefinition.Synchronization == SPEventReceiverSynchronization.Asynchronous)
						{
							list2.Add(speventReceiverDefinition);
						}
					}
				}
			}
			if (parentWeb != null)
			{
				SPEventReceiverDefinitionCollection speventReceiverDefinitionCollection = new SPEventReceiverDefinitionCollection(parentWeb);
				foreach (object obj2 in speventReceiverDefinitionCollection)
				{
					SPEventReceiverDefinition speventReceiverDefinition2 = (SPEventReceiverDefinition)obj2;
					if (SPWorkflowEventManager.IsValidReceiver(speventReceiverDefinition2, eventType, null))
					{
						if (speventReceiverDefinition2.Synchronization == SPEventReceiverSynchronization.Synchronous)
						{
							list.Add(speventReceiverDefinition2);
						}
						else if (speventReceiverDefinition2.Synchronization == SPEventReceiverSynchronization.Asynchronous)
						{
							list2.Add(speventReceiverDefinition2);
						}
					}
				}
			}
			if (spsite != null)
			{
				SPEventReceiverDefinitionCollection speventReceiverDefinitionCollection2 = new SPEventReceiverDefinitionCollection(spsite, parentWeb);
				foreach (object obj3 in speventReceiverDefinitionCollection2)
				{
					SPEventReceiverDefinition speventReceiverDefinition3 = (SPEventReceiverDefinition)obj3;
					if (SPWorkflowEventManager.IsValidReceiver(speventReceiverDefinition3, eventType, null))
					{
						if (speventReceiverDefinition3.Synchronization == SPEventReceiverSynchronization.Synchronous)
						{
							list.Add(speventReceiverDefinition3);
						}
						else if (speventReceiverDefinition3.Synchronization == SPEventReceiverSynchronization.Asynchronous)
						{
							list2.Add(speventReceiverDefinition3);
						}
					}
				}
			}
			byte[] binaryToken = parentWeb.CurrentUser.UserToken.BinaryToken;
			object[,] array;
			if (SPWorkflowEventManager.SetReceiversInArray(list, out array) > 0)
			{
				SPEventManager.ExecuteWorkflowEventReceivers(ref binaryToken, SPUtility.GetCurrentThreadLockerId(), array, properties);
			}
			if (SPWorkflowEventManager.SetReceiversInArray(list2, out array) > 0)
			{
				SPEventManager.EnqueueWorkflowEventReceivers(ref binaryToken, array, properties);
			}
		}

		// Token: 0x06016F4F RID: 94031 RVA: 0x008C076C File Offset: 0x008BE96C
		private static int SetReceiversInArray(List<SPEventReceiverDefinition> receiverList, out object[,] receiverArray)
		{
			int num = 0;
			receiverArray = null;
			if (receiverList == null)
			{
				return num;
			}
			receiverArray = new object[SPEventManager.EventReceiverObjectSize, receiverList.Count];
			foreach (SPEventReceiverDefinition speventReceiverDefinition in receiverList)
			{
				if (num > receiverArray.GetUpperBound(1))
				{
					break;
				}
				SPEventManager.SetReceiverInfo(receiverArray, num++, speventReceiverDefinition);
			}
			return num;
		}

		// Token: 0x06016F50 RID: 94032 RVA: 0x008C07E8 File Offset: 0x008BE9E8
		private static bool IsValidReceiver(SPEventReceiverDefinition receiver, SPEventReceiverType eventType, SPContentType parentContentType)
		{
			return receiver != null && receiver.Type == eventType && receiver.ContextItemId == 0 && (receiver.SourceType != SPEventReceiverSource.ContentType || parentContentType == null || !(parentContentType.Id != new SPContentTypeId(receiver.SourceId)));
		}

		// Token: 0x06016F51 RID: 94033 RVA: 0x008C0834 File Offset: 0x008BEA34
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
			SPWorkflowEventReceiver spworkflowEventReceiver = (SPWorkflowEventReceiver)receiver;
			SPWorkflowEventProperties spworkflowEventProperties = (SPWorkflowEventProperties)properties;
			SPWorkflowEventManager.RunWorkflowEventReceiver(spworkflowEventReceiver, userCodeInfo, spworkflowEventProperties, receiverData);
			return spworkflowEventProperties.Status != SPEventReceiverStatus.Continue;
		}

		// Token: 0x06016F52 RID: 94034 RVA: 0x008C0870 File Offset: 0x008BEA70
		private static void RunWorkflowEventReceiver(SPWorkflowEventReceiver receiver, SPEventManager.SPUserCodeInfo userCodeInfo, SPWorkflowEventProperties properties, string receiverData)
		{
			if (properties == null || receiver == null)
			{
				return;
			}
			SPEventReceiverType eventType = properties.EventType;
			properties.SetReceiverData(receiverData);
			properties.Status = SPEventReceiverStatus.Continue;
			SPEventReceiverType speventReceiverType = eventType;
			if (speventReceiverType == SPEventReceiverType.WorkflowStarting)
			{
				receiver.WorkflowStarting(properties);
				return;
			}
			switch (speventReceiverType)
			{
			case SPEventReceiverType.WorkflowStarted:
				receiver.WorkflowStarted(properties);
				return;
			case SPEventReceiverType.WorkflowPostponed:
				receiver.WorkflowPostponed(properties);
				return;
			case SPEventReceiverType.WorkflowCompleted:
				receiver.WorkflowCompleted(properties);
				return;
			default:
				ULS.SendTraceTag(2002939758U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "RunWorkflowEventReceiver: Invalid Workflow Event Type");
				return;
			}
		}

		// Token: 0x0400EEEF RID: 61167
		private static SPEventManager m_eventManager;
	}
}
