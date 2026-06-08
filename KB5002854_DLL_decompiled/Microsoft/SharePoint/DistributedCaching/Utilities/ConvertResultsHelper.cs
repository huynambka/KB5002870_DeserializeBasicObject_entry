using System.Collections.ObjectModel;
using System.Management.Automation;
using System.Security.Permissions;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal class ConvertResultsHelper<T>
{
	public static Collection<T> ConvertResultsToVelocityObject(Collection<PSObject> results)
	{
		if (results == null)
		{
			return null;
		}
		Collection<T> collection = new Collection<T>();
		foreach (PSObject result in results)
		{
			collection.Add((T)result.BaseObject);
		}
		return collection;
	}
}
