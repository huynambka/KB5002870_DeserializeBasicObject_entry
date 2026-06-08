using System;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.WebServices;

internal class ElevatedExecutor<T> : IElevatedExecutor<T>
{
	public T Execute(Guid realmId, Guid subscriptionId, Func<T> action)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		Guid guid = new Guid(SharePointAdminUtils.GetSystemTenant());
		if (guid == realmId)
		{
			return action();
		}
		SPSiteSubscriptionIdentifier val = new SPSiteSubscriptionIdentifier(subscriptionId);
		SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, val);
		SPServiceContextScope val2 = new SPServiceContextScope(context);
		try
		{
			return action();
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}
}
