using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPExternalListNotificationProcessor : INotificationProcessor
{
	private struct SPExternalListAlertItemResult
	{
		internal string ItemId;

		internal int EventType;

		internal Guid SiteId;

		internal Guid WebId;

		internal Guid ListId;

		internal string Title;

		internal string ModifierName;

		internal string EventData;

		internal byte[] Acl;
	}

	private class SPExternalListAlertWorkItemData
	{
		internal SPItemEventProperties ItemEventProperties { get; private set; }

		internal int AlertUserId { get; private set; }

		internal bool IsAppOnlyContext { get; private set; }

		internal SPExternalListAlertWorkItemData(SPItemEventProperties itemEventProperties, int alertUserId, bool isAppOnlyContext)
		{
			ItemEventProperties = itemEventProperties;
			AlertUserId = alertUserId;
			IsAppOnlyContext = isAppOnlyContext;
		}
	}

	public NotificationProcessorResult ProcessNotification(ISubscriptionProperties subscription, Stream inputStream)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		if (subscription == null)
		{
			throw new ArgumentNullException("subscription");
		}
		if (inputStream == null)
		{
			ULS.SendTraceTag(832971u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "No input data received");
		}
		if (string.IsNullOrEmpty(subscription.CallbackDeliveryAddress) || string.IsNullOrEmpty(subscription.NotificationContext) || subscription.ForwarderType != SPExternalListSubscription.ForwarderType)
		{
			throw new ArgumentException("callback object is incorrectly formed");
		}
		SPExternalListNotificationContext sPExternalListNotificationContext = new SPExternalListNotificationContext(subscription.NotificationContext);
		SPWeb web = SPContext.Current.Web;
		SPList listById = web.Lists.GetListById(sPExternalListNotificationContext.ListId, bThrowException: false);
		if (listById == null)
		{
			ULS.SendTraceTag(832972u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "ListNotFound Exception in BusinessNotificationService. ");
			return NotificationProcessorResult.SubscriptionNotRequired;
		}
		CheckPermissions(listById, GetDemandPermissions(subscription.EventType));
		SPUser currentUser = SPContext.Current.Web.CurrentUser;
		if (currentUser == null)
		{
			ULS.SendTraceTag(1454490u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "User does not have access for this operation");
			throw new UnauthorizedAccessException();
		}
		ItemEventReceiverParams itemEventParams = new ItemEventReceiverParams
		{
			bstrAbsWebUrl = web.Path.DecodedUrl,
			bstrRelWebUrl = web.ServerRelativePath.DecodedUrl,
			bstrListTitle = listById.Title,
			bstrUrlPost = null,
			bstrUrlPre = null,
			bVersionless = 1,
			guidSiteId = web.Site.ID,
			guidListId = listById.ID,
			varPropertiesPost = null,
			varPropertiesPre = null,
			guidItemId = Guid.Empty,
			iListItemId = 0,
			eventType = (EventReceiverType)SPExternalListSubscription.GetEventReceiverType(subscription.EventType),
			currentUserId = currentUser.ID,
			bstrUserLoginName = currentUser.LoginName,
			bstrUserDisplayName = currentUser.Name,
			currentUserToken = currentUser.UserToken.BinaryToken
		};
		SPItemEventProperties sPItemEventProperties = new SPItemEventProperties(currentUser.UserToken.BinaryToken, itemEventParams, marshalOnDemand: false);
		byte[] externalNotificationMessage = null;
		using (MemoryStream memoryStream = new MemoryStream(2048))
		{
			if (inputStream != null)
			{
				inputStream.CopyTo(memoryStream);
				memoryStream.Flush();
			}
			externalNotificationMessage = memoryStream.ToArray();
		}
		sPItemEventProperties.SetExternalNotificationMessage(externalNotificationMessage);
		if (HttpContext.Current != null && HttpContext.Current.Request != null)
		{
			sPItemEventProperties.ExternalNotificationHeaders = HttpContext.Current.Request.Headers;
		}
		if (sPExternalListNotificationContext.SubscriberType == SPExternalListSubscriberType.Alert)
		{
			EnsureEntityMetadataIsCached(listById);
			return DeliverAlert(sPExternalListNotificationContext, sPItemEventProperties, currentUser.UserToken);
		}
		if (sPExternalListNotificationContext.SubscriberType == SPExternalListSubscriberType.EventReceiver)
		{
			return DeliverEventToReceivers(listById, sPExternalListNotificationContext, sPItemEventProperties, currentUser.UserToken);
		}
		return NotificationProcessorResult.Success;
	}

	private NotificationProcessorResult DeliverEventToReceivers(SPList list, SPExternalListNotificationContext metadata, SPItemEventProperties props, SPUserToken userToken)
	{
		SPEventReceiverDefinition sPEventReceiverDefinition = list.EventReceivers[metadata.SubscriberId];
		if (sPEventReceiverDefinition == null)
		{
			return NotificationProcessorResult.SubscriptionNotRequired;
		}
		SPEventReceiverDefinition[] receivers = new SPEventReceiverDefinition[1] { sPEventReceiverDefinition };
		SPEventManager sPEventManager = new SPEventManager();
		byte[] binaryToken = userToken.BinaryToken;
		sPEventManager.EnqueueItemEventReceivers(binaryToken, receivers, props, SPEventReceiverOperationsType.ServiceAppRequest);
		return NotificationProcessorResult.Success;
	}

	private NotificationProcessorResult DeliverAlert(SPExternalListNotificationContext metadata, SPItemEventProperties props, SPUserToken callingUserToken)
	{
		int userId = GetUserId(SPContext.Current.Web, metadata.SubscriberId);
		if (userId == -1)
		{
			ULS.SendTraceTag(832973u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Alert is deleted without removing the subscription.");
			return NotificationProcessorResult.SubscriptionNotRequired;
		}
		bool isAppOnlyContext = SPAppRequestContext.Current != null && SPAppRequestContext.Current.IsAppOnlyRequest;
		SPExternalListAlertWorkItemData state = new SPExternalListAlertWorkItemData(props, userId, isAppOnlyContext);
		SPThreadPool.QueueUserWorkItemWithCurrentContext(FetchItemAndInsertAlertEvent, state, callingUserToken);
		return NotificationProcessorResult.Success;
	}

	private void FetchItemAndInsertAlertEvent(object callbackData)
	{
		ULS.SendTraceTag(2220361u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "FetchItemAndInsertAlertEvent -IN");
		SPExternalListAlertWorkItemData workItemContextData = (SPExternalListAlertWorkItemData)callbackData;
		SPItemEventProperties props = workItemContextData.ItemEventProperties;
		try
		{
			using (props.OpenSite())
			{
				using SPWeb originalWeb = props.Web;
				SPExternalListAlertItemResult? itemResult = null;
				ULS.SendTraceTag(2220362u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "FetchItemAndInsertAlertEvent -IsAppOnlyContext = " + workItemContextData.IsAppOnlyContext);
				if (workItemContextData.IsAppOnlyContext)
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						ref SPExternalListAlertItemResult? reference2 = ref itemResult;
						reference2 = GetAlertItemResult(props, workItemContextData);
					});
				}
				else
				{
					ref SPExternalListAlertItemResult? reference = ref itemResult;
					reference = GetAlertItemResult(props, workItemContextData);
				}
				if (!itemResult.HasValue)
				{
					ULS.SendTraceTag(2220363u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "GetAlertItemResult failed to return a non-null value.");
					throw new NotSupportedException();
				}
				ULS.SendTraceTag(2220364u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "FetchItemAndInsertAlertEvent - Inserting alert item.");
				SPSecurity.RunWithElevatedSiteAndWeb(originalWeb, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
				{
					InsertAlertItem(elevatedWeb, itemResult.Value);
				});
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2220365u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Alert is not posted. Exception: " + ex.ToString());
			string message = SPResource.GetString("BusinessData_AlertMailCreationFailed", ex.Message);
			SPTenantLogUtility.WriteLogEntry(1002, 1, message);
		}
		ULS.SendTraceTag(2220366u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "FetchItemAndInsertAlertEvent -OUT");
	}

	private SPExternalListAlertItemResult GetAlertItemResult(SPItemEventProperties props, SPExternalListAlertWorkItemData workItemContextData)
	{
		ULS.SendTraceTag(2220367u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "GetAlertItemResult -IN");
		SPExternalListAlertData alertData = SPExternalListAlertData.GetAlertData(props);
		ULS.SendTraceTag(2220368u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "GetAlertItemResult - Created alert data object");
		string itemId = alertData.GetBdcIdentity() ?? string.Empty;
		ULS.SendTraceTag(2220369u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "GetAlertItemResult - Got BdcIdentity");
		string eventData = alertData.GetEventData();
		ULS.SendTraceTag(2220370u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "GetAlertItemResult - Got event data");
		int eventType = alertData.GetEventType();
		byte[] acl = alertData.GetAcl(workItemContextData.AlertUserId);
		CultureInfo languageCulture = props.Web.LanguageCulture;
		string title = string.Format(languageCulture, SPResource.GetString(languageCulture, "ExternalListAlertTitleFormat"), new object[1] { props.List.Title });
		SPExternalListAlertItemResult result = new SPExternalListAlertItemResult
		{
			ItemId = itemId,
			EventData = eventData,
			EventType = eventType,
			Acl = acl,
			Title = title,
			SiteId = props.Site.ID,
			WebId = props.Web.ID,
			ListId = props.ListId,
			ModifierName = props.Site.SystemAccount.Name
		};
		ULS.SendTraceTag(2220371u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "GetAlertItemResult - OUT");
		return result;
	}

	private void InsertAlertItem(SPWeb web, SPExternalListAlertItemResult itemResult)
	{
		ULS.SendTraceTag(2220372u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "InsertAlertItem - IN");
		web.Request.InsertAlertEvent(itemResult.ItemId, itemResult.EventType, itemResult.SiteId, itemResult.WebId, itemResult.ListId, 0u, itemResult.Title, itemResult.ModifierName, itemResult.EventData, itemResult.Acl, -1);
		ULS.SendTraceTag(2220373u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "InsertAlertItem - OUT");
	}

	private int GetUserId(SPWeb web, Guid alertId)
	{
		int userId = -1;
		SPSecurity.RunWithElevatedSiteAndWeb(web, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
		{
			try
			{
				SPAlert sPAlert = elevatedWeb.Alerts[alertId];
				userId = sPAlert.UserId;
			}
			catch (SPException)
			{
			}
		});
		return userId;
	}

	private void CheckPermissions(SPList list, SPBasePermissions perms)
	{
		bool flag = list != null && list.ParentWeb != null && list.ParentWeb.CurrentUser != null;
		if (flag)
		{
			if (SPAppRequestContext.Current != null && SPAppRequestContext.Current.IsAppOnlyRequest)
			{
				SPBasePermissions effectiveBasePermissions = list.GetEffectiveBasePermissions(includeExternalDataSourcePerms: false);
				flag = (effectiveBasePermissions & perms) == perms;
			}
			else
			{
				flag = list.DoesUserHavePermissions(perms);
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(1454491u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "User does not have access for this operation");
			throw new UnauthorizedAccessException();
		}
	}

	private SPBasePermissions GetDemandPermissions(EntityEventType eventType)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected I4, but got Unknown
		SPBasePermissions sPBasePermissions = SPBasePermissions.ViewListItems;
		switch (eventType - 1)
		{
		case 0:
			sPBasePermissions |= SPBasePermissions.AddListItems;
			break;
		case 1:
			sPBasePermissions |= SPBasePermissions.EditListItems;
			break;
		case 2:
			sPBasePermissions |= SPBasePermissions.DeleteListItems;
			break;
		}
		return sPBasePermissions;
	}

	private void EnsureEntityMetadataIsCached(SPList list)
	{
		if (SPAppRequestContext.Current == null || !SPAppRequestContext.Current.IsAppOnlyRequest)
		{
			return;
		}
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			try
			{
				ULS.SendTraceTag(2220374u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Ensure entity is loaded.");
				IEntity entity = list.DataSource.Entity;
				bool flag = entity != null;
				ULS.SendTraceTag(2220375u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Entity load status = " + flag);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2220376u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Unable to load the entity." + ex.ToString());
				throw;
			}
		});
	}
}
