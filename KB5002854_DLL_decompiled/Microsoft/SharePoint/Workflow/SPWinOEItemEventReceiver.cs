using System;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow;

internal class SPWinOEItemEventReceiver : SPItemEventReceiver
{
	private delegate object[] EventDataGenerator(SPWeb web, SPListItem item, SPItemEventProperties properties, WinOEEventData data);

	private class WinOEEventData
	{
		public string EventName = "";
	}

	private static readonly Guid SharePoint2010WorkflowLoggingKillswitch = new Guid("606E7305-FCBE-4515-8F56-E151398E6D7C");

	private EventDataGenerator GetEventDataGenerator(WinOEEventData data)
	{
		switch (data.EventName)
		{
		case "OnTaskChanged":
		case "OnTaskDeleted":
		case "OnTaskCreated":
			return TaskEventDataGen;
		case "OnWorkflowItemChanged":
		case "OnWorkflowItemDeleted":
			return WorkflowItemEventDataGen;
		case "OnItemCreated":
		case "OnItemChanged":
		case "OnItemDeleted":
		case "OnItemCheckedIn":
		case "OnItemCheckedOut":
		case "OnItemUncheckedOut":
		case "OnItemAttachmentAdded":
		case "OnItemAttachmentDeleted":
		case "OnItemFileMoved":
			return ListItemEventDataGen;
		default:
			throw new NotSupportedException();
		}
	}

	private static string SerializeReceiverData(WinOEEventData data)
	{
		return data.EventName;
	}

	private static WinOEEventData UnSerializeReceiverData(string data)
	{
		WinOEEventData winOEEventData = new WinOEEventData();
		winOEEventData.EventName = data;
		return winOEEventData;
	}

	private object[] TaskEventDataGen(SPWeb web, SPListItem item, SPItemEventProperties properties, WinOEEventData data)
	{
		XmlDocument xmlDocument = new XmlDocument();
		if (properties.EventType != SPEventReceiverType.ItemDeleted)
		{
			if (item == null)
			{
				item = web.Lists[properties.ListId].GetItemById(properties.ListItemId);
			}
			xmlDocument = new XmlDocument();
			string s = "<foo " + (string)item[SPBuiltInFieldId.ExtendedProperties] + " />";
			StringReader txtReader = new StringReader(s);
			xmlDocument.Load(txtReader);
			if (properties.BeforeProperties["AssignedTo"] == null && properties.AfterProperties["AssignedTo"] == null && item[SPBuiltInFieldId.AssignedTo] != null)
			{
				properties.BeforeProperties.Properties["AssignedTo"] = item[SPBuiltInFieldId.AssignedTo].ToString();
				properties.AfterProperties.Properties["AssignedTo"] = item[SPBuiltInFieldId.AssignedTo].ToString();
			}
			if (properties.BeforeProperties["DueDate"] == null && properties.AfterProperties["DueDate"] == null && item.ParentList.Fields.Contains(SPBuiltInFieldId.TaskDueDate))
			{
				properties.BeforeProperties.Properties["DueDate"] = item[SPBuiltInFieldId.TaskDueDate];
				properties.AfterProperties.Properties["DueDate"] = item[SPBuiltInFieldId.TaskDueDate];
			}
			if (properties.BeforeProperties["ID"] == null || properties.AfterProperties["ID"] == null)
			{
				properties.BeforeProperties.Properties["ID"] = properties.ListItemId;
				properties.AfterProperties.Properties["ID"] = properties.ListItemId;
			}
			if (properties.AfterProperties["Modified"] == null)
			{
				properties.AfterProperties.Properties["Modified"] = item["Modified"];
			}
		}
		return new object[4]
		{
			properties.Context.ContextObjectId,
			properties.UserLoginName,
			new SPWorkflowTaskProperties(item, properties.BeforeProperties, xmlDocument),
			new SPWorkflowTaskProperties(item, properties.AfterProperties, xmlDocument)
		};
	}

	private object[] WorkflowItemEventDataGen(SPWeb web, SPListItem item, SPItemEventProperties properties, WinOEEventData data)
	{
		return new object[3]
		{
			properties.Context.ContextId,
			properties.BeforeProperties.Properties,
			properties.AfterProperties.Properties
		};
	}

	private object[] ListItemEventDataGen(SPWeb web, SPListItem item, SPItemEventProperties properties, WinOEEventData data)
	{
		int num = properties.ListItemId;
		if (properties.ReceiverData == "OnItemCreated")
		{
			num = -1;
		}
		return new object[6]
		{
			properties.Context.ContextId,
			properties.ListId,
			num,
			properties.UserLoginName,
			properties.BeforeProperties.Properties,
			properties.AfterProperties.Properties
		};
	}

	private void RouteWorkflowEvent(SPItemEventProperties properties)
	{
		ULS.SendTraceTag(1878157u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Calling RouteWorkflowEvent() on list {0}, item {1} for event type: {2}", properties.ListId, properties.ListItemId, properties.EventType);
		properties.Status = SPEventReceiverStatus.Continue;
		WinOEEventData data = UnSerializeReceiverData(properties.ReceiverData);
		SPEventContext context = properties.Context;
		if (context == null || context.ContextCollectionId == Guid.Empty)
		{
			return;
		}
		try
		{
			Type eventType = null;
			if (context.ContextType == typeof(ITaskService).GUID)
			{
				eventType = typeof(ITaskService);
			}
			else if (context.ContextType == typeof(IWorkflowModificationService).GUID)
			{
				eventType = typeof(IWorkflowModificationService);
			}
			else if (context.ContextType == typeof(ISharePointService).GUID)
			{
				eventType = typeof(ISharePointService);
			}
			else if (context.ContextType == typeof(IListItemService).GUID)
			{
				eventType = typeof(IListItemService);
			}
			SPSecurity.RunWithSystemSiteAndWeb(properties, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
			{
				object[] eventData = GetEventDataGenerator(data)(elevatedWeb, null, properties, data);
				ULS.SendTraceTag(3540896u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Raising Event {0} for instance {1} on list {2}, item {3}", data.EventName, context.ContextCollectionId, properties.ListId, properties.ListItemId);
				SPWorkflowExternalDataExchangeService.RaiseEvent(elevatedWeb, properties.CurrentUserId, context.ContextCollectionId, eventType, data.EventName, eventData, SPWorkflowRunOptions.SynchronousAllowPostpone);
			});
		}
		catch (Exception ex)
		{
			if (!SPKillSwitch.IsActivated(SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
			{
				ULS.SendExceptionTag(23454083u, ULSCat.msoulscat_WSS_Workflow, ex);
			}
		}
	}

	internal static SPEventReceiverDefinition CreateListItemSubscription(Guid subscriptionId, SPWorkflow workflow, SPList list, Guid channelTypeId, Guid dynamicCorrelationId, Guid listItemGuid, Guid subEventType, SPEventReceiverType rt, string assemblyName, string className, string eventName, int itemId, bool fReserveId)
	{
		WinOEEventData winOEEventData = new WinOEEventData();
		winOEEventData.EventName = eventName;
		string data = SerializeReceiverData(winOEEventData);
		SPEventReceiverDefinition sPEventReceiverDefinition = workflow.EventReceivers.Add(subscriptionId, list);
		sPEventReceiverDefinition.ContextType = channelTypeId;
		sPEventReceiverDefinition.ContextId = dynamicCorrelationId;
		if (listItemGuid != Guid.Empty && itemId == -1 && list != null)
		{
			itemId = workflow.GetReservedItemId(list, listItemGuid, fReserveId);
		}
		if (itemId != -1)
		{
			sPEventReceiverDefinition.ContextItemId = itemId;
			if (Guid.Empty == listItemGuid)
			{
				SPListItem itemById = list.GetItemById(itemId);
				listItemGuid = new Guid((string)itemById[SPBuiltInFieldId.GUID]);
			}
		}
		sPEventReceiverDefinition.ContextObjectId = listItemGuid;
		sPEventReceiverDefinition.ContextEventType = subEventType;
		sPEventReceiverDefinition.Type = rt;
		sPEventReceiverDefinition.Assembly = assemblyName;
		sPEventReceiverDefinition.Class = className;
		sPEventReceiverDefinition.Data = data;
		return sPEventReceiverDefinition;
	}

	public override void ItemUpdating(SPItemEventProperties properties)
	{
		if (typeof(ITaskService).GUID != properties.Context.ContextType || properties.AfterProperties["WorkflowVersion"] != null)
		{
			return;
		}
		ULS.SendTraceTag(1878158u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "In Workflow event receiver, ItemUpdating()");
		try
		{
			PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
			permissionSet.Demand();
		}
		catch (SecurityException e)
		{
			properties.Status = SPEventReceiverStatus.CancelWithError;
			properties.ErrorMessage = SPResource.GetString("WorkflowTaskUpdateNotAllowedFromUntrustedCode");
			SPWorkflowUtility.TraceChannelException(e);
			return;
		}
		using SPWeb sPWeb = properties.OpenWeb();
		SPList sPList = sPWeb.Lists[properties.ListId];
		SPListItem itemById = sPList.GetItemById(properties.ListItemId);
		if (!sPWeb.Site.WorkflowManager.WorkflowHasVisibleParentItem(sPWeb, SPUtility.ObjectToGuid(itemById[SPBuiltInFieldId.WorkflowInstanceID])))
		{
			properties.Status = SPEventReceiverStatus.CancelWithError;
			properties.ErrorMessage = SPResource.GetString("WorkflowTaskMissingParentItemError");
		}
		else if ((int)itemById[SPBuiltInFieldId.WorkflowVersion] == 1)
		{
			properties.AfterProperties["WorkflowVersion"] = (int)itemById[SPBuiltInFieldId._UIVersion];
		}
		else
		{
			properties.ErrorMessage = SPResource.GetString("WorkflowTaskLocked");
			properties.Status = SPEventReceiverStatus.CancelWithError;
		}
		if (properties.Status == SPEventReceiverStatus.Continue)
		{
			string value = WorkflowTaskUpdateMailUtil.GenerateEmailBodyForTaskUpdate(itemById, properties);
			if (!string.IsNullOrEmpty(value))
			{
				properties.AfterProperties["EmailBody"] = value;
			}
		}
	}

	public override void ItemUpdated(SPItemEventProperties properties)
	{
		ULS.SendTraceTag(1878159u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "In ItemUpdated() call on workflow event receiver for list id: {0}, item id: {1}", properties.ListId, properties.ListItemId);
		if (!(typeof(ITaskService).GUID == properties.Context.ContextType) || !((string)properties.AfterProperties.Properties["WorkflowVersion"] == "1"))
		{
			RouteWorkflowEvent(properties);
		}
	}

	public override void ItemDeleting(SPItemEventProperties properties)
	{
		SPWeb sPWeb = properties.OpenWeb();
		SPList sPList = sPWeb.Lists[properties.ListId];
		SPListItem itemById = sPList.GetItemById(properties.ListItemId);
		WorkflowTaskUpdateMailUtil.SendEmailForTaskDelete(itemById);
		sPWeb.Close();
	}

	public override void ItemAdded(SPItemEventProperties properties)
	{
		RouteWorkflowEvent(properties);
	}

	public override void ItemDeleted(SPItemEventProperties properties)
	{
		RouteWorkflowEvent(properties);
	}

	public override void ItemCheckedIn(SPItemEventProperties properties)
	{
		RouteWorkflowEvent(properties);
	}

	public override void ItemCheckedOut(SPItemEventProperties properties)
	{
		RouteWorkflowEvent(properties);
	}

	public override void ItemUncheckedOut(SPItemEventProperties properties)
	{
		RouteWorkflowEvent(properties);
	}

	public override void ItemAttachmentAdded(SPItemEventProperties properties)
	{
		RouteWorkflowEvent(properties);
	}

	public override void ItemAttachmentDeleted(SPItemEventProperties properties)
	{
		RouteWorkflowEvent(properties);
	}

	public override void ItemFileMoved(SPItemEventProperties properties)
	{
		RouteWorkflowEvent(properties);
	}
}
