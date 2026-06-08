using System;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "Notifications")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/Notifications/", Name = "Notifications", Description = "Contains the Notifications web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class NotificationsImpl : BusinessObjectWrapperBase, INotifications
{
	internal NotificationsImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "Notifications", errorConversionDelegate)
	{
	}

	internal NotificationsImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "Notifications", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateAlertSubscriptions(AlertSubscriptionInfoDataSet subscriptionDataset)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateAlertSubscriptions", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManagePersonalNotifications, PSSecurityGlobalPermission.ManageResourceNotifications);
			},
			delegate
			{
				Notifications notifications = new Notifications(base.Context);
				notifications.UpdateAlertSubscriptions(subscriptionDataset);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public AlertSubscriptionInfoDataSet ReadAlertSubscriptions()
	{
		AlertSubscriptionInfoDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadAlertSubscriptions", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManagePersonalNotifications, PSSecurityGlobalPermission.ManageResourceNotifications);
			},
			delegate
			{
				Notifications notifications = new Notifications(base.Context);
				retval = notifications.ReadAlertSubscriptions();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateReminderSubscriptions(ReminderSubscriptionInfoDataSet subscriptionDataset)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateReminderSubscriptions", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManagePersonalNotifications, PSSecurityGlobalPermission.ManageResourceNotifications);
			},
			delegate
			{
				Notifications notifications = new Notifications(base.Context);
				notifications.UpdateReminderSubscriptions(subscriptionDataset);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public ReminderSubscriptionInfoDataSet ReadReminderSubscriptions()
	{
		ReminderSubscriptionInfoDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadReminderSubscriptions", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, false, PSSecurityGlobalPermission.ManagePersonalNotifications, PSSecurityGlobalPermission.ManageResourceNotifications);
			},
			delegate
			{
				Notifications notifications = new Notifications(base.Context);
				retval = notifications.ReadReminderSubscriptions();
			}
		});
		return retval;
	}
}
