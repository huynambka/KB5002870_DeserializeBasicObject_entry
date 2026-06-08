using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IAnalyticsItemData
{
	int EventType { get; }

	Guid SiteId { get; }

	Guid? ScopeId { get; }

	Guid TenantId { get; }

	string ItemId { get; }

	DateTime LastProcessingTime { get; }

	DateTime CurrentDate { get; }

	int TotalHits { get; }

	int TotalUniqueUsers { get; }

	int LastProcessingHits { get; }

	int LastProcessingUniqueUsers { get; }

	void GetDailyData(DateTime day, out int hits, out int uniqueUsers);

	void GetMonthlyData(DateTime month, out int hits, out int uniqueUsers);

	int GetHitCountForDay(DateTime day);

	int GetUniqueUsersCountForDay(DateTime day);

	int GetHitCountForMonth(DateTime month);

	int GetUniqueUsersCountForMonth(DateTime month);
}
