using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPGroupInfoCollection : IEnumerable<SPGroupInfo>, IEnumerable
{
	private SPGroupQuery m_query;

	internal SPGroupInfoCollection(SPGroupQuery query)
	{
		m_query = query;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<SPGroupInfo> GetEnumerator()
	{
		return new SPGroupInfoEnumerator(m_query);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
