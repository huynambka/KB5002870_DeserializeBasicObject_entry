using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteInfoCollection : IEnumerable<SPSiteInfo>, IEnumerable
{
	private SPSiteQuery m_query;

	internal SPSiteInfoCollection(SPSiteQuery query)
	{
		m_query = query;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<SPSiteInfo> GetEnumerator()
	{
		return new SPSiteInfoEnumerator(m_query);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
