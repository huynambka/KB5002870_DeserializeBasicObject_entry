using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003859 RID: 14425
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class ExternalNotification
	{
		// Token: 0x0602146D RID: 136301 RVA: 0x00B8A33F File Offset: 0x00B8853F
		internal ExternalNotification(SPWeb web, Uri contextUri, Stream inputStream)
		{
			this.web = web;
			this.contextUri = contextUri;
			this.inputStream = inputStream;
		}

		// Token: 0x0602146E RID: 136302 RVA: 0x00B8A3CC File Offset: 0x00B885CC
		internal string Process()
		{
			this.VerifyContext();
			SQM.DpIncrementOne(SQMDP.DATAID_NBR_OF_NOTIFICATIONS);
			ExternalSubscriptionStoreItem subscription = null;
			INotificationProcessor np = null;
			try
			{
				try
				{
					if (!this.web.DoesUserHavePermissions(SPBasePermissions.BrowseDirectories))
					{
						ULS.SendTraceTag(1454534U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "User {0} does not have enough permissions to perform the operation. ", new object[] { (this.web.CurrentUser != null) ? this.web.CurrentUser.LoginName : string.Empty });
						throw new UnauthorizedAccessException();
					}
					ULS.SendTraceTag(2111639U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Inside ExternalNotification.Process. Getting ExternalNotificationProcessor");
					SPSecurity.RunWithElevatedSiteAndWeb(this.web, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
					{
						string subscriptionId = DeliveryAddress.GetSubscriptionId(this.contextUri);
						subscription = elevatedWeb.ExternalSubscriptions.GetSubscription(subscriptionId);
						if (subscription == null)
						{
							throw new BdcNotificationException(BdcNotificationErrorCode.SubscriptionIdNotFound);
						}
						np = NotificationCallbackTypes.Instance.GetNotificationProcessor(subscription.ForwarderType);
					});
					if (np == null)
					{
						ULS.SendTraceTag(1454535U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "NotificationProcessor is not found for this notification.");
						throw new BdcNotificationException(BdcNotificationErrorCode.NotificationProcessorNotFound);
					}
				}
				catch (BdcNotificationException ex)
				{
					ULS.SendTraceTag(832985U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Unhandled Exception in BusinessNotificationService. " + ex.ToString());
					throw;
				}
				NotificationProcessorResult notificationProcessorResult = np.ProcessNotification(subscription, this.inputStream);
				if (notificationProcessorResult == NotificationProcessorResult.SubscriptionNotRequired)
				{
					ULS.SendTraceTag(1381216U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Subscription is not required. Hence deleting subscription=" + subscription.Id.ToString());
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						subscription.Delete();
					});
				}
				ULS.SendTraceTag(877199U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Medium, "Notification processed. Result = " + notificationProcessorResult.ToString());
				if (notificationProcessorResult != NotificationProcessorResult.Success)
				{
					throw BdcNotificationException.GetException(notificationProcessorResult);
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(832986U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.High, "Unhandled Exception in BusinessNotificationService. " + ex2.ToString());
				string @string = SPResource.GetString("BusinessData_NotificationFailed", new object[] { ex2.Message });
				SPTenantLogUtility.WriteLogEntry(1002, 1, @string);
				throw;
			}
			return NotificationProcessorResult.Success.ToString();
		}

		// Token: 0x0602146F RID: 136303 RVA: 0x00B8A620 File Offset: 0x00B88820
		private void VerifyContext()
		{
			if (this.web.CurrentUser == null)
			{
				SPGlobal.HandleUnauthorizedAccessException(new UnauthorizedAccessException(), false);
			}
		}

		// Token: 0x0401AF9B RID: 110491
		private SPWeb web;

		// Token: 0x0401AF9C RID: 110492
		private Uri contextUri;

		// Token: 0x0401AF9D RID: 110493
		private Stream inputStream;
	}
}
