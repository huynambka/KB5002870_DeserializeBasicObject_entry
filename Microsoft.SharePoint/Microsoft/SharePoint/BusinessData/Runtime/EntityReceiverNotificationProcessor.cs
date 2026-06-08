using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003858 RID: 14424
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class EntityReceiverNotificationProcessor : INotificationProcessor
	{
		// Token: 0x06021467 RID: 136295 RVA: 0x00B8A0C8 File Offset: 0x00B882C8
		public NotificationProcessorResult ProcessNotification(ISubscriptionProperties subscription, Stream inputStream)
		{
			ULS.SendTraceTag(2381197U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "EntityReceiverNotificationProcessor.ProcessNotification -- IN");
			this.CheckPermissions(SPContext.Current.Web, this.GetDemandPermissions(subscription.EventType));
			SPUser currentUser = SPContext.Current.Web.CurrentUser;
			SPEntityInstanceEventProperties spentityInstanceEventProperties = new SPEntityInstanceEventProperties(this.GetEntityEventType(subscription.EventType), false);
			spentityInstanceEventProperties.EntityName = subscription.EntityName;
			spentityInstanceEventProperties.EntityNamespace = subscription.EntityNamespace;
			spentityInstanceEventProperties.LobSystemInstanceName = subscription.LobSystemInstanceName;
			spentityInstanceEventProperties.NotificationContext = subscription.NotificationContext;
			spentityInstanceEventProperties.SiteId = SPContext.Current.Site.ID;
			spentityInstanceEventProperties.WebId = SPContext.Current.Web.ID;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				if (inputStream != null)
				{
					inputStream.CopyTo(memoryStream);
					memoryStream.Flush();
				}
				spentityInstanceEventProperties.NotificationMessage = new ReadOnlyCollection<byte>(memoryStream.ToArray());
			}
			SPEventManager speventManager = new SPEventManager();
			string[] array = new string[] { this.GetUrlWithAppIdentifier(subscription.CallbackDeliveryAddress, SPContext.Current.Web) };
			speventManager.EnqueueEntityInstanceEventReceivers(currentUser.UserToken, array, spentityInstanceEventProperties);
			ULS.SendTraceTag(2381198U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "EntityReceiverNotificationProcessor.ProcessNotification -- OUT");
			return NotificationProcessorResult.Success;
		}

		// Token: 0x06021468 RID: 136296 RVA: 0x00B8A21C File Offset: 0x00B8841C
		private SPEventReceiverType GetEntityEventType(Microsoft.BusinessData.Runtime.EntityEventType type)
		{
			SPEventReceiverType speventReceiverType = SPEventReceiverType.InvalidReceiver;
			switch (type)
			{
			case Microsoft.BusinessData.Runtime.EntityEventType.ItemAdded:
				speventReceiverType = SPEventReceiverType.EntityInstanceAdded;
				break;
			case Microsoft.BusinessData.Runtime.EntityEventType.ItemUpdated:
				speventReceiverType = SPEventReceiverType.EntityInstanceUpdated;
				break;
			case Microsoft.BusinessData.Runtime.EntityEventType.ItemDeleted:
				speventReceiverType = SPEventReceiverType.EntityInstanceDeleted;
				break;
			}
			return speventReceiverType;
		}

		// Token: 0x06021469 RID: 136297 RVA: 0x00B8A25C File Offset: 0x00B8845C
		private SPBasePermissions GetDemandPermissions(Microsoft.BusinessData.Runtime.EntityEventType eventType)
		{
			SPBasePermissions spbasePermissions = SPBasePermissions.ViewListItems;
			switch (eventType)
			{
			case Microsoft.BusinessData.Runtime.EntityEventType.ItemAdded:
				spbasePermissions |= SPBasePermissions.AddListItems;
				break;
			case Microsoft.BusinessData.Runtime.EntityEventType.ItemUpdated:
				spbasePermissions |= SPBasePermissions.EditListItems;
				break;
			case Microsoft.BusinessData.Runtime.EntityEventType.ItemDeleted:
				spbasePermissions |= SPBasePermissions.DeleteListItems;
				break;
			}
			return spbasePermissions;
		}

		// Token: 0x0602146A RID: 136298 RVA: 0x00B8A298 File Offset: 0x00B88498
		private void CheckPermissions(SPWeb web, SPBasePermissions demandPerms)
		{
			if (web.CurrentUser == null || !web.DoesUserHavePermissions(demandPerms))
			{
				ULS.SendTraceTag(1454533U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "User does not have access for this operation");
				throw new UnauthorizedAccessException();
			}
		}

		// Token: 0x0602146B RID: 136299 RVA: 0x00B8A2C7 File Offset: 0x00B884C7
		private string GetAppIdentifier(SPWeb web)
		{
			if (web != null && web.IsAppWeb)
			{
				return web.OAuthAppId;
			}
			return string.Empty;
		}

		// Token: 0x0602146C RID: 136300 RVA: 0x00B8A2E0 File Offset: 0x00B884E0
		private string GetUrlWithAppIdentifier(string url, SPWeb appWeb)
		{
			string text = url;
			string appIdentifier = this.GetAppIdentifier(appWeb);
			if (!string.IsNullOrEmpty(url) && !string.IsNullOrEmpty(appIdentifier))
			{
				text = new SPFieldUrlValue
				{
					Url = url,
					Description = appIdentifier
				}.ToString();
			}
			ULS.SendTraceTag(2381199U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "EntityReceiverNotificationProcessor.GetUrlWithAppIdentifier: UrlWithAppIdentifier=" + text);
			return text;
		}
	}
}
