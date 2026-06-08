using System;
using System.Collections.ObjectModel;
using System.Management.Automation;
using System.Security.Permissions;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A51 RID: 6737
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	internal class ConvertResultsHelper<T>
	{
		// Token: 0x06010E25 RID: 69157 RVA: 0x00688384 File Offset: 0x00686584
		public static Collection<T> ConvertResultsToVelocityObject(Collection<PSObject> results)
		{
			if (results == null)
			{
				return null;
			}
			Collection<T> collection = new Collection<T>();
			foreach (PSObject psobject in results)
			{
				collection.Add((T)((object)psobject.BaseObject));
			}
			return collection;
		}
	}
}
