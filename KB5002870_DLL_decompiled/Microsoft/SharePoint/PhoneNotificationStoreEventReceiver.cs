using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class PhoneNotificationStoreEventReceiver : SPItemEventReceiver
{
	public override void ItemAdding(SPItemEventProperties properties)
	{
		if (properties.Web != null && properties.Web.CurrentUser != null && IsSiteAdminOrElevatedUserContext(properties.Web.CurrentUser))
		{
			SPPushNotificationSubscriberProvider sPPushNotificationSubscriberProvider = new SPPushNotificationSubscriberProvider(properties.Web);
			int id = Convert.ToInt32(properties.AfterProperties["Author"], CultureInfo.InvariantCulture);
			SPUser byID = properties.Web.AllUsers.GetByID(id);
			Guid deviceAppInstanceId = new Guid((string)properties.AfterProperties["DeviceAppInstanceId"]);
			SPPushNotificationSubscriber sPPushNotificationSubscriber = sPPushNotificationSubscriberProvider.ReadSubscriber(deviceAppInstanceId, byID, throwIfNotExists: false);
			if (sPPushNotificationSubscriber == null)
			{
				try
				{
					try
					{
						sPPushNotificationSubscriberProvider.EnsureStoreQuotaNotExceeded();
					}
					catch (SPException)
					{
						SQM.DpIncrementOne(SQMDP.DATAID_NOTIFICATIONREGISTERCALLEXCEPTIONCOUNT);
						throw;
					}
					sPPushNotificationSubscriberProvider.EnsureUserQuotaNotExceeded(byID);
					return;
				}
				catch (SPException ex2)
				{
					properties.Status = SPEventReceiverStatus.CancelWithError;
					properties.ErrorMessage = ex2.Message;
					return;
				}
			}
			string serviceToken = (string)properties.AfterProperties["ServiceToken"];
			sPPushNotificationSubscriber.ServiceToken = serviceToken;
			sPPushNotificationSubscriber.Update();
			properties.Status = SPEventReceiverStatus.CancelNoError;
		}
		else
		{
			properties.Status = SPEventReceiverStatus.CancelWithError;
			properties.ErrorMessage = SPResource.GetString(CultureInfo.CurrentCulture, "PhoneNotificationStoreItemAddFailure");
		}
	}

	internal static bool IsSiteAdminOrElevatedUserContext(SPUser user)
	{
		if (!user.IsSiteAdmin && !SPSecurity.ImpersonatingSelf && !user.IsApplicationPrincipal)
		{
			return user.LoginName.Equals("SHAREPOINT\\system", StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}
}
