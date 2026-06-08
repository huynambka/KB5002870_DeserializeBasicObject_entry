using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.SoapServer;

public class TenantInfoHelper
{
	private static object accessHostNameLock = new object();

	private static ConcurrentDictionary<Guid, List<string>> rootSiteHostNameMap = new ConcurrentDictionary<Guid, List<string>>();

	private static ConcurrentDictionary<Guid, List<string>> mySiteHostNameMap = new ConcurrentDictionary<Guid, List<string>>();

	private static ConcurrentDictionary<Guid, string> currentGeoRootSiteHostNameMap = new ConcurrentDictionary<Guid, string>();

	private static ConcurrentDictionary<Guid, string> currentGeoMySiteHostNameMap = new ConcurrentDictionary<Guid, string>();

	internal static List<string> RootSiteHostNameList
	{
		get
		{
			Guid currentSiteSubscriptionId = CurrentSiteSubscriptionId;
			if (!rootSiteHostNameMap.TryGetValue(currentSiteSubscriptionId, out var value))
			{
				AddCurrentHostName();
				if (!rootSiteHostNameMap.TryGetValue(currentSiteSubscriptionId, out value))
				{
					ULS.SendTraceTag(23455962u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Still failed to get current root site host name list after setting current host name list, SiteSubscription={0}", new object[1] { currentSiteSubscriptionId.ToString() });
					throw new Exception("Still failed to get current root site host name list after setting current host name list");
				}
			}
			return value;
		}
	}

	internal static List<string> MySiteHostNameList
	{
		get
		{
			Guid currentSiteSubscriptionId = CurrentSiteSubscriptionId;
			if (!mySiteHostNameMap.TryGetValue(currentSiteSubscriptionId, out var value))
			{
				AddCurrentHostName();
				if (!mySiteHostNameMap.TryGetValue(currentSiteSubscriptionId, out value))
				{
					ULS.SendTraceTag(23455963u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)20, "Still failed to get current my site host name list after set current host name list, SiteSubscription={0}", new object[1] { currentSiteSubscriptionId.ToString() });
					return null;
				}
			}
			return value;
		}
	}

	internal static string CurrentGeoRootSiteHostName
	{
		get
		{
			Guid currentSiteSubscriptionId = CurrentSiteSubscriptionId;
			if (!currentGeoRootSiteHostNameMap.TryGetValue(currentSiteSubscriptionId, out var value))
			{
				value = new Uri(SPContext.Current.Web.Url).Host;
				currentGeoRootSiteHostNameMap.TryAdd(currentSiteSubscriptionId, value);
			}
			return value;
		}
	}

	internal static string CurrentGeoMySiteHostName
	{
		get
		{
			Guid currentSiteSubscriptionId = CurrentSiteSubscriptionId;
			if (!currentGeoMySiteHostNameMap.TryGetValue(currentSiteSubscriptionId, out var value))
			{
				value = new Uri(SPContext.Current.Web.Url).Host;
				currentGeoMySiteHostNameMap.TryAdd(currentSiteSubscriptionId, value);
			}
			return value;
		}
	}

	internal static Guid CurrentSiteSubscriptionId
	{
		get
		{
			if (SPContext.Current.SiteSubscription == null)
			{
				return Guid.Empty;
			}
			return SPSiteSubscriptionIdentifier.op_Implicit(SPContext.Current.SiteSubscription.Id);
		}
	}

	internal static bool IsCurrentGeoLocation(string url)
	{
		string host = new Uri(url).Host;
		if (!string.Equals(host, CurrentGeoRootSiteHostName, StringComparison.OrdinalIgnoreCase))
		{
			return string.Equals(host, CurrentGeoMySiteHostName, StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	private static void AddCurrentHostName()
	{
		lock (accessHostNameLock)
		{
			Guid currentSiteSubscriptionId = CurrentSiteSubscriptionId;
			if (rootSiteHostNameMap.TryGetValue(currentSiteSubscriptionId, out var value) && mySiteHostNameMap.TryGetValue(currentSiteSubscriptionId, out var _) && currentGeoRootSiteHostNameMap.TryGetValue(currentSiteSubscriptionId, out var _) && currentGeoMySiteHostNameMap.TryGetValue(currentSiteSubscriptionId, out var _))
			{
				return;
			}
			mySiteHostNameMap.TryAdd(currentSiteSubscriptionId, new List<string> { CurrentGeoMySiteHostName });
			value = new List<string>();
			if ((SPPersistedObject)(object)SPContext.Current.Site.WebApplication != (SPPersistedObject)null)
			{
				SPAlternateUrlCollection alternateUrls = SPContext.Current.Site.WebApplication.AlternateUrls;
				foreach (SPAlternateUrl item in alternateUrls)
				{
					value.Add(item.Uri.Host);
				}
			}
			else
			{
				value.Add(CurrentGeoRootSiteHostName);
			}
			rootSiteHostNameMap.TryAdd(currentSiteSubscriptionId, value);
		}
	}
}
