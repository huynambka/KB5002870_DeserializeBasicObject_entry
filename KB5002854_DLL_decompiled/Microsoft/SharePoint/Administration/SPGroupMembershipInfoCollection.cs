using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPGroupMembershipInfoCollection : IEnumerable<SPGroupMembershipInfo>, IEnumerable
{
	private SPGroupMembershipQuery m_query;

	internal SPGroupMembershipInfoCollection(SPGroupMembershipQuery query)
	{
		m_query = query;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<SPGroupMembershipInfo> GetEnumerator()
	{
		return new SPGroupMembershipInfoEnumerator(m_query);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
