using System.Security.Permissions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Wcf.Implementation;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.WebServiceProxy;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class Notifications : WcfWorkflowProxyBase<INotifications>
{
	private IPlatformContext _context;

	private INotifications Impl => new NotificationsImpl(_context, FaultExceptionFactory.ConvertContextErrorsIntoFaultException);

	public void UpdateAlertSubscriptions(AlertSubscriptionInfoDataSet subscriptionDataset)
	{
		Impl.UpdateAlertSubscriptions(subscriptionDataset);
	}

	public AlertSubscriptionInfoDataSet ReadAlertSubscriptions()
	{
		return Impl.ReadAlertSubscriptions();
	}

	public void UpdateReminderSubscriptions(ReminderSubscriptionInfoDataSet subscriptionDataset)
	{
		Impl.UpdateReminderSubscriptions(subscriptionDataset);
	}

	public ReminderSubscriptionInfoDataSet ReadReminderSubscriptions()
	{
		return Impl.ReadReminderSubscriptions();
	}

	internal Notifications(IPlatformContext context)
	{
		_context = context;
	}
}
