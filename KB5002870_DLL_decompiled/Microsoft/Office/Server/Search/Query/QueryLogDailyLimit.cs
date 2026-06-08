using System;
using System.Collections.Concurrent;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class QueryLogDailyLimit
{
	private ConcurrentDictionary<NGenWrapper<Guid>, int> tenantDailyItems;

	private DateTime lastAccess;

	public QueryLogDailyLimit()
	{
		tenantDailyItems = new ConcurrentDictionary<NGenWrapper<Guid>, int>();
		lastAccess = DateTime.UtcNow;
	}

	public bool IsLimitExceeded(int dailyLimit, Guid tenantId)
	{
		if (dailyLimit <= 0)
		{
			tenantDailyItems.Clear();
			lastAccess = DateTime.UtcNow;
			return false;
		}
		DateTime utcNow = DateTime.UtcNow;
		if (utcNow.Day != lastAccess.Day)
		{
			tenantDailyItems.Clear();
		}
		lastAccess = utcNow;
		tenantDailyItems.AddOrUpdate(tenantId, 1, delegate(NGenWrapper<Guid> curTenantId, int curTenantDaily)
		{
			curTenantDaily++;
			if (curTenantDaily > dailyLimit && curTenantDaily == dailyLimit + 1)
			{
				ULS.SendTraceTag(2233672u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Daily query logging limit {0} exceeded for tenant {1}.", dailyLimit, tenantId);
			}
			return curTenantDaily;
		});
		int value = 0;
		if (tenantDailyItems.TryGetValue(tenantId, out value) && value > dailyLimit)
		{
			return true;
		}
		return false;
	}
}
