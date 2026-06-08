using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DC0 RID: 7616
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class PhoneNotificationStoreEventReceiver : SPItemEventReceiver
	{
		// Token: 0x06012D1C RID: 77084 RVA: 0x00738464 File Offset: 0x00736664
		public override void ItemAdding(SPItemEventProperties properties)
		{
			if (properties.Web == null || properties.Web.CurrentUser == null || !PhoneNotificationStoreEventReceiver.IsSiteAdminOrElevatedUserContext(properties.Web.CurrentUser))
			{
				properties.Status = SPEventReceiverStatus.CancelWithError;
				properties.ErrorMessage = SPResource.GetString(CultureInfo.CurrentCulture, "PhoneNotificationStoreItemAddFailure", new object[0]);
				return;
			}
			SPPushNotificationSubscriberProvider sppushNotificationSubscriberProvider = new SPPushNotificationSubscriberProvider(properties.Web);
			int num = Convert.ToInt32(properties.AfterProperties["Author"], CultureInfo.InvariantCulture);
			SPUser byID = properties.Web.AllUsers.GetByID(num);
			Guid guid = new Guid((string)properties.AfterProperties["DeviceAppInstanceId"]);
			SPPushNotificationSubscriber sppushNotificationSubscriber = sppushNotificationSubscriberProvider.ReadSubscriber(guid, byID, false);
			if (sppushNotificationSubscriber != null)
			{
				string text = (string)properties.AfterProperties["ServiceToken"];
				sppushNotificationSubscriber.ServiceToken = text;
				sppushNotificationSubscriber.Update();
				properties.Status = SPEventReceiverStatus.CancelNoError;
				return;
			}
			try
			{
				try
				{
					sppushNotificationSubscriberProvider.EnsureStoreQuotaNotExceeded();
				}
				catch (SPException)
				{
					SQM.DpIncrementOne(SQMDP.DATAID_NOTIFICATIONREGISTERCALLEXCEPTIONCOUNT);
					throw;
				}
				sppushNotificationSubscriberProvider.EnsureUserQuotaNotExceeded(byID);
			}
			catch (SPException ex)
			{
				properties.Status = SPEventReceiverStatus.CancelWithError;
				properties.ErrorMessage = ex.Message;
			}
		}

		// Token: 0x06012D1D RID: 77085 RVA: 0x007385AC File Offset: 0x007367AC
		internal static bool IsSiteAdminOrElevatedUserContext(SPUser user)
		{
			return user.IsSiteAdmin || SPSecurity.ImpersonatingSelf || user.IsApplicationPrincipal || user.LoginName.Equals("SHAREPOINT\\system", StringComparison.OrdinalIgnoreCase);
		}
	}
}
