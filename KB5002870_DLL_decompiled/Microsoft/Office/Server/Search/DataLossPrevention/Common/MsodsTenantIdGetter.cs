using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using Microsoft.Ceres.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.DataLossPrevention.Common;

internal class MsodsTenantIdGetter : IMsodsTenantIdGetter
{
	private readonly ConcurrentDictionary<Guid, Entry<Guid, Guid>> tenantIdMap = new ConcurrentDictionary<Guid, Entry<Guid, Guid>>();

	public MsodsTenantIdGetter()
	{
		Guid key = Guid.Parse("ec63b09b-9748-47ba-9018-beeadd405204");
		Guid value = Guid.Parse("72f988bf-86f1-41af-91ab-2d7cd011db47");
		tenantIdMap.TryAdd(key, new Entry<Guid, Guid>
		{
			Key = key,
			Value = value
		});
	}

	private Guid GetGuidProperty(SPSiteSubscriptionSettings settings, string propertyName)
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
			throw new MsodsTenantIdGetterException("Lookup fail", inner);
		}
		throw new MsodsTenantIdGetterException("False response");
	}

	public Guid GetMsodsTenantId(Guid spSiteSubscriptionId)
	{
		if (tenantIdMap.TryGetValue(spSiteSubscriptionId, out var value))
		{
			if (value.Key == spSiteSubscriptionId)
			{
				return value.Value;
			}
			ULS.SendTraceTag(25809314u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "OfficeGraphApi: Got wrong key in entry for spSiteSub: {0}. No cookie today!", new object[1] { spSiteSubscriptionId.ToString() });
			tenantIdMap.TryRemove(spSiteSubscriptionId, out value);
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		SPSiteSubscription val = SPSiteSubscription.Create(spSiteSubscriptionId);
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(val);
		Guid guidProperty = GetGuidProperty(settings, "MS.SP.AuthRealm");
		stopwatch.Stop();
		if (guidProperty != Guid.Empty)
		{
			Entry<Guid, Guid> entry = new Entry<Guid, Guid>();
			entry.Key = spSiteSubscriptionId;
			entry.Value = guidProperty;
			value = entry;
			tenantIdMap.TryAdd(spSiteSubscriptionId, value);
			ULS.SendTraceTag(25809315u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "MsodsTenantIdGetter: Got AuthRealm {0} from ContentFarm. TimeInMs: {1}", new object[2]
			{
				guidProperty.ToString(),
				stopwatch.ElapsedMilliseconds
			});
			ULS.SendTraceTag(25809344u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "MsodsTenantIdGetter: TenantIdMap size {0}", new object[1] { tenantIdMap.Skip(0).Count() });
			return value.Value;
		}
		ULS.SendTraceTag(25809345u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "OfficeGraphApi: Got EmptyGUID from ContentFarm for spSiteSubscriptionId {0}.", new object[1] { spSiteSubscriptionId.ToString() });
		throw new MsodsTenantIdGetterException("Empty response");
	}
}
