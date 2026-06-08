using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PublishingCache
{
	private PublishingCache()
	{
	}

	public static void ListCacheContents(Stream stream, SPSite site)
	{
		if (site != null && stream != null && site.RootWeb != null && site.RootWeb.UserIsSiteAdmin)
		{
			ICacheManager manager = CacheManagerFactory.GetManager(site);
			if (manager.ObjectFactory is CachedObjectFactory cachedObjectFactory)
			{
				cachedObjectFactory.ListCacheContents(stream, outputCacheSizeOnly: false);
			}
		}
	}

	public static void ListCacheContents(Stream stream, bool outputCacheSizeOnly, SPSite site)
	{
		if (site != null && stream != null && site.RootWeb != null && site.RootWeb.UserIsSiteAdmin)
		{
			ICacheManager manager = CacheManagerFactory.GetManager(site);
			if (manager.ObjectFactory is CachedObjectFactory cachedObjectFactory)
			{
				cachedObjectFactory.ListCacheContents(stream, outputCacheSizeOnly);
			}
		}
	}

	public static void FlushBlobCache(SPWebApplication webapplication)
	{
		if ((SPPersistedObject)(object)webapplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("webapplication");
		}
		if (!((SPPersistedObject)webapplication).Farm.CurrentUserIsAdministrator())
		{
			throw new AccessViolationException();
		}
		string s = "0";
		if (((SPPersistedObject)webapplication).Properties.ContainsKey("blobcacheflushcount"))
		{
			s = ((SPPersistedObject)webapplication).Properties["blobcacheflushcount"] as string;
		}
		int num = int.Parse(s, CultureInfo.InvariantCulture);
		num = checked(num + 1);
		((SPPersistedObject)webapplication).Properties["blobcacheflushcount"] = num.ToString(CultureInfo.InvariantCulture);
		((SPPersistedObject)webapplication).Update();
	}
}
