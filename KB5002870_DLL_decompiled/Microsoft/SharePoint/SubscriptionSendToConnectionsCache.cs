using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SubscriptionSendToConnectionsCache
{
	private const int CachedItemExpirationPolicy = 3;

	private static readonly SPAsyncCache<SPSiteSubscriptionIdentifier, Collection<SPOfficialFileHost>> s_cachedConnections = InitSubscriptionSendToConnectionsCache();

	private static SPAsyncCache<SPSiteSubscriptionIdentifier, Collection<SPOfficialFileHost>> InitSubscriptionSendToConnectionsCache()
	{
		SPAsyncCache<SPSiteSubscriptionIdentifier, Collection<SPOfficialFileHost>> sPAsyncCache = new SPAsyncCache<SPSiteSubscriptionIdentifier, Collection<SPOfficialFileHost>>("SubscriptionSendToConnectionsCache", GetSiteSubscriptionConnections);
		sPAsyncCache.CacheDuration = new TimeSpan(3, 0, 0);
		return sPAsyncCache;
	}

	public static ICollection<SPOfficialFileHost> GetCachedSiteSubscriptionConnections(SPSiteSubscriptionIdentifier siteSubscriptionId)
	{
		bool asynchronous = HttpContext.Current != null;
		if (siteSubscriptionId == SPSiteSubscriptionIdentifier.Default)
		{
			SPServiceContext current = SPServiceContext.Current;
			if (current == null || current.SiteSubscriptionId == Guid.Empty)
			{
				return null;
			}
			return s_cachedConnections.GetValue(current.SiteSubscriptionId, asynchronous);
		}
		return s_cachedConnections.GetValue(siteSubscriptionId, asynchronous);
	}

	public static Collection<SPOfficialFileHost> GetSiteSubscriptionConnections(SPSiteSubscriptionIdentifier currentSiteSubscriptionId)
	{
		Collection<SPOfficialFileHost> result = null;
		SPSiteSubscriptionSettings sPSiteSubscriptionSettings = null;
		if (currentSiteSubscriptionId == SPSiteSubscriptionIdentifier.Default)
		{
			SPServiceContext current = SPServiceContext.Current;
			if (current == null || current.SiteSubscriptionId == Guid.Empty)
			{
				return null;
			}
			sPSiteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(current.SiteSubscriptionId);
		}
		else
		{
			sPSiteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(currentSiteSubscriptionId);
		}
		if (sPSiteSubscriptionSettings != null)
		{
			string subscriptionConnectionsString = GetSubscriptionConnectionsString(sPSiteSubscriptionSettings);
			result = ((!string.IsNullOrEmpty(subscriptionConnectionsString)) ? OfficialFile.DeserializeConnections(subscriptionConnectionsString) : new Collection<SPOfficialFileHost>());
		}
		return result;
	}

	internal static string GetSubscriptionConnectionsString(SPSiteSubscriptionSettings settings)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string officialFileHostProperty in OfficialFile.OfficialFileHostProperties)
		{
			string value;
			try
			{
				settings.TryGetProperty(officialFileHostProperty, out value);
			}
			catch (Exception ex)
			{
				value = null;
				ULS.SendTraceTag(20476249u, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "Fail to get site subscription value for property {0}. Exception {1}", officialFileHostProperty, ex.ToString());
			}
			if (!string.IsNullOrEmpty(value))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("__HOSTSEPARATOR__");
				}
				stringBuilder.Append(value);
				continue;
			}
			break;
		}
		return stringBuilder.ToString();
	}
}
