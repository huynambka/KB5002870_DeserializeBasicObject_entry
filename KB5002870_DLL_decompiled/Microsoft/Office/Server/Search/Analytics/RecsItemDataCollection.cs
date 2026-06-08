using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Analytics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class RecsItemDataCollection : IEnumerable<RecsItemData>, IEnumerable
{
	private RecsItemDataEnumerator _enumerator;

	internal RecsItemDataCollection(AnalyticsReportingApi dbApi)
	{
		_enumerator = new RecsItemDataEnumerator(dbApi);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<RecsItemData> GetEnumerator()
	{
		return _enumerator;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return _enumerator;
	}
}
