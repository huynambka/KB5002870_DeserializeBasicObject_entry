using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class ExternalNotification
{
	private SPWeb web;

	private Uri contextUri;

	private Stream inputStream;

	internal ExternalNotification(SPWeb web, Uri contextUri, Stream inputStream)
	{
		this.web = web;
		this.contextUri = contextUri;
		this.inputStream = inputStream;
	}

	internal string Process()
	{
		VerifyContext();
		SQM.DpIncrementOne(SQMDP.DATAID_NBR_OF_NOTIFICATIONS);
		ExternalSubscriptionStoreItem subscription = null;
		INotificationProcessor np = null;
		try
		{
			try
			{
				if (!web.DoesUserHavePermissions(SPBasePermissions.BrowseDirectories))
				{
					ULS.SendTraceTag(1454534u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "User {0} does not have enough permissions to perform the operation. ", (web.CurrentUser != null) ? web.CurrentUser.LoginName : string.Empty);
					throw new UnauthorizedAccessException();
				}
				ULS.SendTraceTag(2111639u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Inside ExternalNotification.Process. Getting ExternalNotificationProcessor");
				SPSecurity.RunWithElevatedSiteAndWeb(web, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
				{
					string subscriptionId = DeliveryAddress.GetSubscriptionId(contextUri);
					subscription = elevatedWeb.ExternalSubscriptions.GetSubscription(subscriptionId);
					if (subscription == null)
					{
						throw new BdcNotificationException(BdcNotificationErrorCode.SubscriptionIdNotFound);
					}
					np = NotificationCallbackTypes.Instance.GetNotificationProcessor(subscription.ForwarderType);
				});
				if (np == null)
				{
					ULS.SendTraceTag(1454535u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "NotificationProcessor is not found for this notification.");
					throw new BdcNotificationException(BdcNotificationErrorCode.NotificationProcessorNotFound);
				}
			}
			catch (BdcNotificationException ex)
			{
				ULS.SendTraceTag(832985u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Unhandled Exception in BusinessNotificationService. " + ((object)ex).ToString());
				throw;
			}
			NotificationProcessorResult notificationProcessorResult = np.ProcessNotification(subscription, inputStream);
			if (notificationProcessorResult == NotificationProcessorResult.SubscriptionNotRequired)
			{
				ULS.SendTraceTag(1381216u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Subscription is not required. Hence deleting subscription=" + subscription.Id.ToString());
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					subscription.Delete();
				});
			}
			ULS.SendTraceTag(877199u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Notification processed. Result = " + notificationProcessorResult);
			if (notificationProcessorResult != NotificationProcessorResult.Success)
			{
				throw BdcNotificationException.GetException(notificationProcessorResult);
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(832986u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Unhandled Exception in BusinessNotificationService. " + ex2.ToString());
			string message = SPResource.GetString("BusinessData_NotificationFailed", ex2.Message);
			SPTenantLogUtility.WriteLogEntry(1002, 1, message);
			throw;
		}
		return NotificationProcessorResult.Success.ToString();
	}

	private void VerifyContext()
	{
		if (web.CurrentUser == null)
		{
			SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException());
		}
	}
}
