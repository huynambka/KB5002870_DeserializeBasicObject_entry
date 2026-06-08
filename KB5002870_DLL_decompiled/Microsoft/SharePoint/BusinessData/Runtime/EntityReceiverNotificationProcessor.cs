using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class EntityReceiverNotificationProcessor : INotificationProcessor
{
	public NotificationProcessorResult ProcessNotification(ISubscriptionProperties subscription, Stream inputStream)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(2381197u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "EntityReceiverNotificationProcessor.ProcessNotification -- IN");
		CheckPermissions(SPContext.Current.Web, GetDemandPermissions(subscription.EventType));
		SPUser currentUser = SPContext.Current.Web.CurrentUser;
		SPEntityInstanceEventProperties sPEntityInstanceEventProperties = new SPEntityInstanceEventProperties(GetEntityEventType(subscription.EventType), marshalOnDemand: false);
		sPEntityInstanceEventProperties.EntityName = subscription.EntityName;
		sPEntityInstanceEventProperties.EntityNamespace = subscription.EntityNamespace;
		sPEntityInstanceEventProperties.LobSystemInstanceName = subscription.LobSystemInstanceName;
		sPEntityInstanceEventProperties.NotificationContext = subscription.NotificationContext;
		sPEntityInstanceEventProperties.SiteId = SPContext.Current.Site.ID;
		sPEntityInstanceEventProperties.WebId = SPContext.Current.Web.ID;
		using (MemoryStream memoryStream = new MemoryStream())
		{
			if (inputStream != null)
			{
				inputStream.CopyTo(memoryStream);
				memoryStream.Flush();
			}
			sPEntityInstanceEventProperties.NotificationMessage = new ReadOnlyCollection<byte>(memoryStream.ToArray());
		}
		SPEventManager sPEventManager = new SPEventManager();
		string[] receiverUrls = new string[1] { GetUrlWithAppIdentifier(subscription.CallbackDeliveryAddress, SPContext.Current.Web) };
		sPEventManager.EnqueueEntityInstanceEventReceivers(currentUser.UserToken, receiverUrls, sPEntityInstanceEventProperties);
		ULS.SendTraceTag(2381198u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "EntityReceiverNotificationProcessor.ProcessNotification -- OUT");
		return NotificationProcessorResult.Success;
	}

	private SPEventReceiverType GetEntityEventType(EntityEventType type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected I4, but got Unknown
		SPEventReceiverType result = SPEventReceiverType.InvalidReceiver;
		switch (type - 1)
		{
		case 0:
			result = SPEventReceiverType.EntityInstanceAdded;
			break;
		case 1:
			result = SPEventReceiverType.EntityInstanceUpdated;
			break;
		case 2:
			result = SPEventReceiverType.EntityInstanceDeleted;
			break;
		}
		return result;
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

	private void CheckPermissions(SPWeb web, SPBasePermissions demandPerms)
	{
		if (web.CurrentUser == null || !web.DoesUserHavePermissions(demandPerms))
		{
			ULS.SendTraceTag(1454533u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "User does not have access for this operation");
			throw new UnauthorizedAccessException();
		}
	}

	private string GetAppIdentifier(SPWeb web)
	{
		if (web != null && web.IsAppWeb)
		{
			return web.OAuthAppId;
		}
		return string.Empty;
	}

	private string GetUrlWithAppIdentifier(string url, SPWeb appWeb)
	{
		string text = url;
		string appIdentifier = GetAppIdentifier(appWeb);
		if (!string.IsNullOrEmpty(url) && !string.IsNullOrEmpty(appIdentifier))
		{
			SPFieldUrlValue sPFieldUrlValue = new SPFieldUrlValue();
			sPFieldUrlValue.Url = url;
			sPFieldUrlValue.Description = appIdentifier;
			text = sPFieldUrlValue.ToString();
		}
		ULS.SendTraceTag(2381199u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "EntityReceiverNotificationProcessor.GetUrlWithAppIdentifier: UrlWithAppIdentifier=" + text);
		return text;
	}
}
