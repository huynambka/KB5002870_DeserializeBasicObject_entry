using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using Microsoft.Ceres.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Utilities;

internal class RealmLookup : IRealmLookup
{
	private static readonly RealmLookup instance = new RealmLookup();

	private readonly ConcurrentDictionary<Guid, Guid> tenantIdMap = new ConcurrentDictionary<Guid, Guid>();

	public static RealmLookup Instance => instance;

	private RealmLookup()
	{
	}

	public bool TryGetRealm(Guid spSiteSubscriptionId, out Guid realm)
	{
		if (!TryIdMapLookup(spSiteSubscriptionId, out realm))
		{
			Stopwatch stopWatch = Stopwatch.StartNew();
			SPSiteSubscription siteSubscription = SPSiteSubscription.Create(spSiteSubscriptionId);
			return LookupAuthRealm(siteSubscription, out realm, stopWatch);
		}
		return true;
	}

	public bool TryGetRealm(SPContext context, out Guid realm)
	{
		realm = Guid.Empty;
		if (context == null || context.SiteSubscription == null)
		{
			return false;
		}
		if (!TryIdMapLookup(SPSiteSubscriptionIdentifier.op_Implicit(context.SiteSubscription.Id), out realm))
		{
			Stopwatch stopWatch = Stopwatch.StartNew();
			return LookupAuthRealm(context.SiteSubscription, out realm, stopWatch);
		}
		return true;
	}

	private bool TryIdMapLookup(Guid spSiteSubscriptionId, out Guid authRealm)
	{
		if (tenantIdMap.TryGetValue(spSiteSubscriptionId, out authRealm))
		{
			ULS.SendTraceTag(19177484u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Got AuthRealm {0} from Cache for spSiteSub: {1}", new object[2] { authRealm, spSiteSubscriptionId });
			return true;
		}
		return false;
	}

	private bool LookupAuthRealm(SPSiteSubscription siteSubscription, out Guid authRealm, Stopwatch stopWatch)
	{
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
		authRealm = GetGuidProperty(settings, "MS.SP.AuthRealm");
		stopWatch.Stop();
		bool flag = authRealm != Guid.Empty;
		if (flag)
		{
			tenantIdMap.TryAdd(SPSiteSubscriptionIdentifier.op_Implicit(siteSubscription.Id), authRealm);
			ULS.SendTraceTag(19177485u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Got AuthRealm {0} from ContentFarm. TimeInMs: {1}. Map size: {2}", new object[3] { authRealm, stopWatch.ElapsedMilliseconds, tenantIdMap.Count });
		}
		return flag;
	}

	internal static Guid GetGuidProperty(SPSiteSubscriptionSettings settings, string propertyName)
	{
		try
		{
			Guid result = default(Guid);
			if (settings.TryGetAdminProperty(propertyName, ref result))
			{
				return result;
			}
		}
		catch (InvalidCastException)
		{
			string g = default(string);
			if (settings.TryGetAdminProperty(propertyName, ref g))
			{
				return new Guid(g);
			}
		}
		catch (Exception inner)
		{
			throw new RealmLookupException("Unable to get realm", inner);
		}
		return Guid.Empty;
	}
}
