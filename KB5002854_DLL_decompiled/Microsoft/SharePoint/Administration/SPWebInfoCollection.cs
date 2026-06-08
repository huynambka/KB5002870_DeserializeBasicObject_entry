using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPWebInfoCollection : IEnumerable<SPWebInfo>, IEnumerable
{
	private SPWebQuery m_query;

	internal SPWebInfoCollection(SPWebQuery query)
	{
		m_query = query;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<SPWebInfo> GetEnumerator()
	{
		return new SPWebInfoEnumerator(m_query);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
