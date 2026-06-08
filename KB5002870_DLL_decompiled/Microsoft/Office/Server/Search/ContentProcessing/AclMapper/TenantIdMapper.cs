using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Office.Server.Search.ContentProcessing.Util;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.ContentProcessing.AclMapper;

internal class TenantIdMapper : ITenantIdMapper
{
	private const string SsaPropertyTenantIdMapperEnableSsaTenantLookup = "TenantIdMapper_EnableSsaTenantLookup";

	private const string SsaPropertyTenantIdMapperEnableSsaAdOURootLookup = "TenantIdMapper_EnableSsaAdOULookup";

	private const string SsaPropertyTenantIdMapperAdOURoot = "TenantIdMapper_AdOURoot";

	private const string SsaPropertyTenantIdMapperEnableSsaTenantLookupPrefix = "TenantIdMapper_";

	private INodeLocal nodeLocal;

	private ConcurrentDictionary<Guid, string> tenantIdMap;

	private bool enableSsaTenantLookup;

	private bool enableSsaAdOULookup;

	private readonly string adOURoot;

	public TenantIdMapper(INodeLocal nodeLocal)
	{
		this.nodeLocal = nodeLocal;
		tenantIdMap = new ConcurrentDictionary<Guid, string>();
		if (nodeLocal != null)
		{
			enableSsaTenantLookup = SsaUtil.GetBoolProperty(nodeLocal, "TenantIdMapper_EnableSsaTenantLookup", fallback: true);
			enableSsaAdOULookup = SsaUtil.GetBoolProperty(nodeLocal, "TenantIdMapper_EnableSsaAdOULookup", fallback: false);
			if (enableSsaAdOULookup)
			{
				adOURoot = SsaUtil.GetStringProperty(nodeLocal, "TenantIdMapper_AdOURoot", null);
			}
		}
	}

	public string GetActiveDirectoryOrgUnit(Guid tenantId)
	{
		string value = string.Empty;
		try
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(17182864u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "TenantIdMapper: Asking for tenant {0}.", new object[1] { tenantId.ToString() });
			}
			if (tenantIdMap.TryGetValue(tenantId, out value))
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(17182865u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "TenantIdMapper: Got odAU {0} from Cache for tenant: {1}", new object[2]
					{
						value,
						tenantId.ToString()
					});
				}
			}
			else
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				SPSiteSubscription val = SPSiteSubscription.Create(tenantId);
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(val);
				settings.TryGetAdminProperty("UserAccountDirectoryPath", ref value);
				stopwatch.Stop();
				if (!string.IsNullOrEmpty(value))
				{
					tenantIdMap.TryAdd(tenantId, value);
					if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
					{
						ULS.SendTraceTag(17182866u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "TenantIdMapper: Got odAU {0} from Content farm for tenant: {1}", new object[2]
						{
							value,
							tenantId.ToString()
						});
					}
					ULS.SendTraceTag(17182867u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "TenantIdMapper: TenantIdMap size {0}", new object[1] { tenantIdMap.Count });
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17182868u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "Unable to extract TenantID<->ADOU conversion. Exception: {0}", new object[1] { ex });
		}
		if (string.IsNullOrEmpty(value) && enableSsaTenantLookup)
		{
			try
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
				{
					ULS.SendTraceTag(18097746u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "TenantIdMapper: Looking for ADOU in SSA for tenant: {0}", new object[1] { tenantId.ToString() });
				}
				string key = "TenantIdMapper_" + tenantId.ToString();
				value = SsaUtil.GetStringProperty(nodeLocal, key, null);
				if (!string.IsNullOrEmpty(value))
				{
					tenantIdMap.TryAdd(tenantId, value);
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(18097747u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)10, "Unable to look up for tenant ADOU in SSA. Exception: {0}", new object[1] { ex2 });
			}
		}
		if (string.IsNullOrEmpty(value) && enableSsaAdOULookup && !string.IsNullOrEmpty(adOURoot))
		{
			if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
			{
				ULS.SendTraceTag(18097748u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "TenantIdMapper: Building ADOU for tenant: {0}", new object[1] { tenantId.ToString() });
			}
			value = $"OU={tenantId},{adOURoot}";
			tenantIdMap.TryAdd(tenantId, value);
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(18097749u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "TenantIdMapper: Returning adou {0} for tenant: {1}", new object[2]
			{
				value,
				tenantId.ToString()
			});
		}
		return value;
	}
}
