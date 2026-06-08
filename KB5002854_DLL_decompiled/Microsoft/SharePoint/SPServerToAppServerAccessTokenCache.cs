using System;
using System.Security.Permissions;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPServerToAppServerAccessTokenCache : SPDistributedCache
{
	private const int DefaultExpirationHours = 24;

	internal override Type ClassType => GetType();

	internal SPServerToAppServerAccessTokenCache(string name)
		: base(name, TimeSpan.FromHours(24.0), SPDistributedCacheContainerType.DistributedServerToAppServerAccessTokenCache, encryptData: false)
	{
	}
}
