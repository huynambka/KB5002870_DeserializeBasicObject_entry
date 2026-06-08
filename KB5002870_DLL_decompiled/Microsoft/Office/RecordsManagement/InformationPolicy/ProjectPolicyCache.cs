using System;
using System.Collections;
using System.Globalization;
using System.Web.Configuration;
using Microsoft.Office.Server.ObjectCache;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

internal class ProjectPolicyCache
{
	private const string ProjectPolicyCacheConfigLocation = "SharePoint/ProjectPolicyCache";

	private const string ProjectPolicyCacheDurationInMinutesKey = "ProjectPolicyCacheDurationInMinutes";

	private const int DefaultCacheDurationInMinutes = 480;

	private const string ProjectPolicyCacheSizeKey = "ProjectPolicyCacheSize";

	private const ulong DefaultCacheSize = 1048576uL;

	private const string CacheType = "Microsoft.Office.ProjectPolicyCache";

	private const string CacheKeyFormat = "Site_{0}_DeleteDate";

	private static volatile ProjectPolicyCache policyCache = null;

	private static object syncRoot = new object();

	private TimeSpan retentionPeriod;

	private ISPReaderWriterLock cacheLock;

	internal static ProjectPolicyCache Cache
	{
		get
		{
			lock (syncRoot)
			{
				if (policyCache == null)
				{
					policyCache = new ProjectPolicyCache();
				}
			}
			return policyCache;
		}
	}

	private ProjectPolicyCache()
	{
		cacheLock = SPReaderWriterLock.Create("Microsoft.Office.ProjectPolicyCache");
		if (!SPCache.Cache.ObjectCacheExists("Microsoft.Office.ProjectPolicyCache"))
		{
			Hashtable settings = WebConfigurationManager.GetSection("SharePoint/ProjectPolicyCache") as Hashtable;
			int value = GetValue(settings, "ProjectPolicyCacheDurationInMinutes", 480);
			retentionPeriod = new TimeSpan(0, value, 0);
			ulong value2 = GetValue(settings, "ProjectPolicyCacheSize", 1048576uL);
			SPCache.Cache.CreateMossObjectCache("Microsoft.Office.ProjectPolicyCache", 1, retentionPeriod, value2);
		}
	}

	private static t GetValue<t>(Hashtable settings, string key, t defaultValue)
	{
		t result = defaultValue;
		if (settings != null && settings.ContainsKey(key))
		{
			string text = settings[key] as string;
			if (!string.IsNullOrEmpty(text))
			{
				if (typeof(t) == typeof(ulong))
				{
					result = (t)(object)ulong.Parse(text, CultureInfo.CurrentCulture);
				}
				else if (typeof(t) == typeof(int))
				{
					result = (t)(object)int.Parse(text, CultureInfo.CurrentCulture);
				}
			}
		}
		return result;
	}

	private static string CreateCacheKey(SPWeb web)
	{
		return string.Format(CultureInfo.InvariantCulture, "Site_{0}_DeleteDate", new object[1] { web.ID.ToString("N") });
	}

	internal DateTime? GetDeleteDate(SPWeb web)
	{
		DateTime? result = null;
		string id = CreateCacheKey(web);
		using (cacheLock.AcquireReaderLock())
		{
			object obj = SPCache.Cache.Get("Microsoft.Office.ProjectPolicyCache", id);
			if (obj != null)
			{
				return (DateTime)obj;
			}
			return result;
		}
	}

	internal void SetDeleteDate(SPWeb web, DateTime datetime)
	{
		string id = CreateCacheKey(web);
		using (cacheLock.AcquireWriterLock())
		{
			if (SPCache.Cache.Get("Microsoft.Office.ProjectPolicyCache", id) is string)
			{
				SPCache.Cache.Delete("Microsoft.Office.ProjectPolicyCache", id);
			}
			SPCache.Cache.Put("Microsoft.Office.ProjectPolicyCache", new SPCachedObject(id, datetime, retentionPeriod));
		}
	}
}
