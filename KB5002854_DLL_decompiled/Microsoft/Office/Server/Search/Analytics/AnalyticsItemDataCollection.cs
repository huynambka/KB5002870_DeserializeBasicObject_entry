using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class AnalyticsItemDataCollection : IEnumerable<AnalyticsItemData>, IEnumerable
{
	private AnalyticsItemDataEnumerator _enumerator;

	internal AnalyticsItemDataCollection(AnalyticsReportingApi dbApi, int eventType, Guid tenantId, Guid siteId)
	{
		_enumerator = new AnalyticsItemDataEnumerator(dbApi, eventType, tenantId, siteId);
	}

	internal AnalyticsItemDataCollection(AnalyticsReportingApi dbApi, int eventType)
	{
		_enumerator = new AnalyticsItemDataEnumerator(dbApi, eventType);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<AnalyticsItemData> GetEnumerator()
	{
		return _enumerator;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return _enumerator;
	}
}
