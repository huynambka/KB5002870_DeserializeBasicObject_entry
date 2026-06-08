using System;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024DF RID: 9439
	internal class SPWinOEItemEventReceiver : SPItemEventReceiver
	{
		// Token: 0x060171C7 RID: 94663 RVA: 0x008D2AF4 File Offset: 0x008D0CF4
		private SPWinOEItemEventReceiver.EventDataGenerator GetEventDataGenerator(SPWinOEItemEventReceiver.WinOEEventData data)
		{
			string eventName;
			switch (eventName = data.EventName)
			{
			case "OnTaskChanged":
			case "OnTaskDeleted":
			case "OnTaskCreated":
				return new SPWinOEItemEventReceiver.EventDataGenerator(this.TaskEventDataGen);
			case "OnWorkflowItemChanged":
			case "OnWorkflowItemDeleted":
				return new SPWinOEItemEventReceiver.EventDataGenerator(this.WorkflowItemEventDataGen);
			case "OnItemCreated":
			case "OnItemChanged":
			case "OnItemDeleted":
			case "OnItemCheckedIn":
			case "OnItemCheckedOut":
			case "OnItemUncheckedOut":
			case "OnItemAttachmentAdded":
			case "OnItemAttachmentDeleted":
			case "OnItemFileMoved":
				return new SPWinOEItemEventReceiver.EventDataGenerator(this.ListItemEventDataGen);
			}
			throw new NotSupportedException();
		}

		// Token: 0x060171C8 RID: 94664 RVA: 0x008D2C52 File Offset: 0x008D0E52
		private static string SerializeReceiverData(SPWinOEItemEventReceiver.WinOEEventData data)
		{
			return data.EventName;
		}

		// Token: 0x060171C9 RID: 94665 RVA: 0x008D2C5C File Offset: 0x008D0E5C
		private static SPWinOEItemEventReceiver.WinOEEventData UnSerializeReceiverData(string data)
		{
			return new SPWinOEItemEventReceiver.WinOEEventData
			{
				EventName = data
			};
		}

		// Token: 0x060171CA RID: 94666 RVA: 0x008D2C78 File Offset: 0x008D0E78
		private object[] TaskEventDataGen(SPWeb web, SPListItem item, SPItemEventProperties properties, SPWinOEItemEventReceiver.WinOEEventData data)
		{
			XmlDocument xmlDocument = new XmlDocument();
			if (properties.EventType != SPEventReceiverType.ItemDeleted)
			{
				if (item == null)
				{
					item = web.Lists[properties.ListId].GetItemById(properties.ListItemId);
				}
				xmlDocument = new XmlDocument();
				string text = "<foo " + (string)item[SPBuiltInFieldId.ExtendedProperties] + " />";
				StringReader stringReader = new StringReader(text);
				xmlDocument.Load(stringReader);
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
			return new object[]
			{
				properties.Context.ContextObjectId,
				properties.UserLoginName,
				new SPWorkflowTaskProperties(item, properties.BeforeProperties, xmlDocument),
				new SPWorkflowTaskProperties(item, properties.AfterProperties, xmlDocument)
			};
		}

		// Token: 0x060171CB RID: 94667 RVA: 0x008D2EC0 File Offset: 0x008D10C0
		private object[] WorkflowItemEventDataGen(SPWeb web, SPListItem item, SPItemEventProperties properties, SPWinOEItemEventReceiver.WinOEEventData data)
		{
			return new object[]
			{
				properties.Context.ContextId,
				properties.BeforeProperties.Properties,
				properties.AfterProperties.Properties
			};
		}

		// Token: 0x060171CC RID: 94668 RVA: 0x008D2F04 File Offset: 0x008D1104
		private object[] ListItemEventDataGen(SPWeb web, SPListItem item, SPItemEventProperties properties, SPWinOEItemEventReceiver.WinOEEventData data)
		{
			int num = properties.ListItemId;
			if (properties.ReceiverData == "OnItemCreated")
			{
				num = -1;
			}
			return new object[]
			{
				properties.Context.ContextId,
				properties.ListId,
				num,
				properties.UserLoginName,
				properties.BeforeProperties.Properties,
				properties.AfterProperties.Properties
			};
		}

		// Token: 0x060171CD RID: 94669 RVA: 0x008D3094 File Offset: 0x008D1294
		private void RouteWorkflowEvent(SPItemEventProperties properties)
		{
			ULS.SendTraceTag(1878157U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Calling RouteWorkflowEvent() on list {0}, item {1} for event type: {2}", new object[] { properties.ListId, properties.ListItemId, properties.EventType });
			properties.Status = SPEventReceiverStatus.Continue;
			SPWinOEItemEventReceiver.WinOEEventData data = SPWinOEItemEventReceiver.UnSerializeReceiverData(properties.ReceiverData);
			SPEventContext context = properties.Context;
			if (context == null)
			{
				return;
			}
			if (context.ContextCollectionId == Guid.Empty)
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
					object[] array = this.GetEventDataGenerator(data)(elevatedWeb, null, properties, data);
					ULS.SendTraceTag(3540896U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Raising Event {0} for instance {1} on list {2}, item {3}", new object[] { data.EventName, context.ContextCollectionId, properties.ListId, properties.ListItemId });
					SPWorkflowExternalDataExchangeService.RaiseEvent(elevatedWeb, properties.CurrentUserId, context.ContextCollectionId, eventType, data.EventName, array, SPWorkflowRunOptions.SynchronousAllowPostpone);
				});
			}
			catch (Exception ex)
			{
				if (!SPKillSwitch.IsActivated(SPWinOEItemEventReceiver.SharePoint2010WorkflowLoggingKillswitch, "5/23/2017", "SharePoint2010WorkflowLoggingKillswitch"))
				{
					ULS.SendExceptionTag(23454083U, ULSCat.msoulscat_WSS_Workflow, ex);
				}
			}
		}

		// Token: 0x060171CE RID: 94670 RVA: 0x008D3294 File Offset: 0x008D1494
		internal static SPEventReceiverDefinition CreateListItemSubscription(Guid subscriptionId, SPWorkflow workflow, SPList list, Guid channelTypeId, Guid dynamicCorrelationId, Guid listItemGuid, Guid subEventType, SPEventReceiverType rt, string assemblyName, string className, string eventName, int itemId, bool fReserveId)
		{
			string text = SPWinOEItemEventReceiver.SerializeReceiverData(new SPWinOEItemEventReceiver.WinOEEventData
			{
				EventName = eventName
			});
			SPEventReceiverDefinition speventReceiverDefinition = workflow.EventReceivers.Add(subscriptionId, list);
			speventReceiverDefinition.ContextType = channelTypeId;
			speventReceiverDefinition.ContextId = dynamicCorrelationId;
			if (listItemGuid != Guid.Empty && itemId == -1 && list != null)
			{
				itemId = workflow.GetReservedItemId(list, listItemGuid, fReserveId);
			}
			if (itemId != -1)
			{
				speventReceiverDefinition.ContextItemId = itemId;
				if (Guid.Empty == listItemGuid)
				{
					SPListItem itemById = list.GetItemById(itemId);
					listItemGuid = new Guid((string)itemById[SPBuiltInFieldId.GUID]);
				}
			}
			speventReceiverDefinition.ContextObjectId = listItemGuid;
			speventReceiverDefinition.ContextEventType = subEventType;
			speventReceiverDefinition.Type = rt;
			speventReceiverDefinition.Assembly = assemblyName;
			speventReceiverDefinition.Class = className;
			speventReceiverDefinition.Data = text;
			return speventReceiverDefinition;
		}

		// Token: 0x060171CF RID: 94671 RVA: 0x008D3364 File Offset: 0x008D1564
		public override void ItemUpdating(SPItemEventProperties properties)
		{
			if (typeof(ITaskService).GUID != properties.Context.ContextType)
			{
				return;
			}
			if (properties.AfterProperties["WorkflowVersion"] != null)
			{
				return;
			}
			ULS.SendTraceTag(1878158U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "In Workflow event receiver, ItemUpdating()");
			try
			{
				PermissionSet permissionSet = new PermissionSet(PermissionState.Unrestricted);
				permissionSet.Demand();
			}
			catch (SecurityException ex)
			{
				properties.Status = SPEventReceiverStatus.CancelWithError;
				properties.ErrorMessage = SPResource.GetString("WorkflowTaskUpdateNotAllowedFromUntrustedCode", new object[0]);
				SPWorkflowUtility.TraceChannelException(ex);
				return;
			}
			using (SPWeb spweb = properties.OpenWeb())
			{
				SPList splist = spweb.Lists[properties.ListId];
				SPListItem itemById = splist.GetItemById(properties.ListItemId);
				if (!spweb.Site.WorkflowManager.WorkflowHasVisibleParentItem(spweb, SPUtility.ObjectToGuid(itemById[SPBuiltInFieldId.WorkflowInstanceID])))
				{
					properties.Status = SPEventReceiverStatus.CancelWithError;
					properties.ErrorMessage = SPResource.GetString("WorkflowTaskMissingParentItemError", new object[0]);
				}
				else if ((int)itemById[SPBuiltInFieldId.WorkflowVersion] == 1)
				{
					properties.AfterProperties["WorkflowVersion"] = (int)itemById[SPBuiltInFieldId._UIVersion];
				}
				else
				{
					properties.ErrorMessage = SPResource.GetString("WorkflowTaskLocked", new object[0]);
					properties.Status = SPEventReceiverStatus.CancelWithError;
				}
				if (properties.Status == SPEventReceiverStatus.Continue)
				{
					string text = WorkflowTaskUpdateMailUtil.GenerateEmailBodyForTaskUpdate(itemById, properties);
					if (!string.IsNullOrEmpty(text))
					{
						properties.AfterProperties["EmailBody"] = text;
					}
				}
			}
		}

		// Token: 0x060171D0 RID: 94672 RVA: 0x008D350C File Offset: 0x008D170C
		public override void ItemUpdated(SPItemEventProperties properties)
		{
			ULS.SendTraceTag(1878159U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "In ItemUpdated() call on workflow event receiver for list id: {0}, item id: {1}", new object[] { properties.ListId, properties.ListItemId });
			if (typeof(ITaskService).GUID == properties.Context.ContextType && (string)properties.AfterProperties.Properties["WorkflowVersion"] == "1")
			{
				return;
			}
			this.RouteWorkflowEvent(properties);
		}

		// Token: 0x060171D1 RID: 94673 RVA: 0x008D35A4 File Offset: 0x008D17A4
		public override void ItemDeleting(SPItemEventProperties properties)
		{
			SPWeb spweb = properties.OpenWeb();
			SPList splist = spweb.Lists[properties.ListId];
			SPListItem itemById = splist.GetItemById(properties.ListItemId);
			WorkflowTaskUpdateMailUtil.SendEmailForTaskDelete(itemById);
			spweb.Close();
		}

		// Token: 0x060171D2 RID: 94674 RVA: 0x008D35E3 File Offset: 0x008D17E3
		public override void ItemAdded(SPItemEventProperties properties)
		{
			this.RouteWorkflowEvent(properties);
		}

		// Token: 0x060171D3 RID: 94675 RVA: 0x008D35EC File Offset: 0x008D17EC
		public override void ItemDeleted(SPItemEventProperties properties)
		{
			this.RouteWorkflowEvent(properties);
		}

		// Token: 0x060171D4 RID: 94676 RVA: 0x008D35F5 File Offset: 0x008D17F5
		public override void ItemCheckedIn(SPItemEventProperties properties)
		{
			this.RouteWorkflowEvent(properties);
		}

		// Token: 0x060171D5 RID: 94677 RVA: 0x008D35FE File Offset: 0x008D17FE
		public override void ItemCheckedOut(SPItemEventProperties properties)
		{
			this.RouteWorkflowEvent(properties);
		}

		// Token: 0x060171D6 RID: 94678 RVA: 0x008D3607 File Offset: 0x008D1807
		public override void ItemUncheckedOut(SPItemEventProperties properties)
		{
			this.RouteWorkflowEvent(properties);
		}

		// Token: 0x060171D7 RID: 94679 RVA: 0x008D3610 File Offset: 0x008D1810
		public override void ItemAttachmentAdded(SPItemEventProperties properties)
		{
			this.RouteWorkflowEvent(properties);
		}

		// Token: 0x060171D8 RID: 94680 RVA: 0x008D3619 File Offset: 0x008D1819
		public override void ItemAttachmentDeleted(SPItemEventProperties properties)
		{
			this.RouteWorkflowEvent(properties);
		}

		// Token: 0x060171D9 RID: 94681 RVA: 0x008D3622 File Offset: 0x008D1822
		public override void ItemFileMoved(SPItemEventProperties properties)
		{
			this.RouteWorkflowEvent(properties);
		}

		// Token: 0x0400EFA2 RID: 61346
		private static readonly Guid SharePoint2010WorkflowLoggingKillswitch = new Guid("606E7305-FCBE-4515-8F56-E151398E6D7C");

		// Token: 0x020024E0 RID: 9440
		// (Invoke) Token: 0x060171DD RID: 94685
		private delegate object[] EventDataGenerator(SPWeb web, SPListItem item, SPItemEventProperties properties, SPWinOEItemEventReceiver.WinOEEventData data);

		// Token: 0x020024E1 RID: 9441
		private class WinOEEventData
		{
			// Token: 0x0400EFA3 RID: 61347
			public string EventName = "";
		}
	}
}
