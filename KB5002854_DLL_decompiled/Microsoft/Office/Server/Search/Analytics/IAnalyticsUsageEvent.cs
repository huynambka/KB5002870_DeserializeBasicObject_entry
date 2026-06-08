using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IAnalyticsUsageEvent
{
	DateTime TimeStamp { get; set; }

	int EventTypeId { get; set; }

	Guid SiteId { get; set; }

	Guid TenantId { get; set; }

	Guid ScopeId { get; set; }

	string ItemId { get; set; }

	string UserId { get; set; }

	string SessionId { get; set; }

	int Weight { get; set; }

	string CustomData { get; set; }
}
