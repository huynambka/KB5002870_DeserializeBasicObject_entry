using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("4B51341E-CF56-40C5-86E3-3A2D86BA5F81")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPServiceApplicationProxyGroupCollection : SPPersistedChildCollection<SPServiceApplicationProxyGroup>
{
	public SPServiceApplicationProxyGroupCollection(SPFarm farm)
		: base((SPPersistedObject)farm)
	{
	}

	public void Remove(SPServiceApplicationProxy serviceApplicationProxy)
	{
		using IEnumerator<SPServiceApplicationProxyGroup> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			SPServiceApplicationProxyGroup current = enumerator.Current;
			if (current.Contains(serviceApplicationProxy))
			{
				current.Remove(serviceApplicationProxy.Id);
				current.Update();
			}
		}
	}
}
