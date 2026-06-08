using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.RecordsManagement.Internal;

public class ScheduledRetentionInsightsJob : ScheduledTenantLevelJobBase
{
	private const string JobName = "ScheduledRetentionInsightsJob";

	public override string DisplayName => "Scheduled retrieval of retention policy insights";

	public override string Description => "Retrieves insights into the retention policy usage";

	protected override int StaggeringWindowSizeInDays => 30;

	public ScheduledRetentionInsightsJob()
		: base("ScheduledRetentionInsightsJob")
	{
	}

	public ScheduledRetentionInsightsJob(SPService service)
		: base("ScheduledRetentionInsightsJob", service)
	{
	}

	protected override bool ShouldProcessSPSiteSubscription(Guid farmId, SPSiteSubscription subscription)
	{
		if (base.ShouldProcessSPSiteSubscription(farmId, subscription))
		{
			return SPComplianceUtility.IsFlightEnabledForTenant(subscription, farmId, ExpFeatureId.IPScheduledRetentionInsights);
		}
		return false;
	}

	protected override void ProcessSubscription(SPSiteSubscription sub, SPWebApplication app)
	{
		SPWeb rootWeb = GetRootWeb(sub, app);
		try
		{
			if (rootWeb == null)
			{
				return;
			}
			using SPPolicyStore sPPolicyStore = new SPPolicyStore(rootWeb);
			HashSet<Guid> policyDefinitions = new HashSet<Guid>(from pd in GetPolicyDefinitions(sPPolicyStore, PolicyScenario.Retention).Union(GetPolicyDefinitions(sPPolicyStore, PolicyScenario.Hold))
				where pd != null && pd.Enabled && pd.Mode == Mode.Enforce
				select pd.Identity);
			foreach (Workload sPWorkLoad in SPComplianceUtility.SPWorkLoads)
			{
				try
				{
					ulong workloadTotalSize = GetWorkloadTotalSize(sPWorkLoad, sub, rootWeb);
					ulong num = 0uL;
					ULS.SendTraceTag(24933700u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "{0}:Workload size for tenant {1}, workload {2}.", "ScheduledRetentionInsightsJob", SPComplianceUtility.GetTenantId(sub), sPWorkLoad);
					if (policyDefinitions != null && policyDefinitions.Count > 0)
					{
						List<SPPolicyBinding> list = (sPPolicyStore.GetPolicyBindings(sPWorkLoad) ?? new List<SPPolicyBinding>()).Where((SPPolicyBinding pb) => pb.Mode == Mode.Enforce && pb.BindingType != PolicyBindingTypes.SiteTemplate && policyDefinitions.Contains(pb.PolicyDefinitionConfigId)).ToList();
						if (list != null && list.Count > 0)
						{
							num = GetWorloadCoveredSize(list, workloadTotalSize);
						}
					}
					long num2 = (long)(workloadTotalSize - num);
					ULS.SendTraceTag(24933701u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "{0}:Value calculated for tenant {1}, workload {2}. Covered: {3}, Not covered: {4}", "ScheduledRetentionInsightsJob", SPComplianceUtility.GetTenantId(sub), sPWorkLoad, num, num2);
					ScheduledRetentionInsightsLog.WriteLog(SPComplianceUtility.GetTenantId(sub).Value, (long)num, num2, sPWorkLoad.ToString());
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(24397982u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "{0}:Error while processing retention coverage of tenant {1} in workload {2}. Error: {3}", "ScheduledRetentionInsightsJob", SPComplianceUtility.GetTenantId(sub), sPWorkLoad, ex.ToString());
				}
			}
		}
		finally
		{
			((IDisposable)rootWeb)?.Dispose();
		}
	}

	private ICollection<SPPolicyDefinition> GetPolicyDefinitions(SPPolicyStore policyStore, PolicyScenario scenario)
	{
		return policyStore.GetPolicyDefinitions(scenario) ?? new List<SPPolicyDefinition>();
	}

	private ulong GetWorloadCoveredSize(List<SPPolicyBinding> retentionPolicyBindings, ulong totalWorkloadSize)
	{
		Dictionary<Guid, HashSet<string>> dictionary = new Dictionary<Guid, HashSet<string>>();
		Dictionary<Guid, HashSet<string>> dictionary2 = new Dictionary<Guid, HashSet<string>>();
		foreach (SPPolicyBinding retentionPolicyBinding in retentionPolicyBindings)
		{
			Dictionary<Guid, HashSet<string>> dictionary3 = ((!retentionPolicyBinding.IsExempt) ? dictionary : dictionary2);
			if (retentionPolicyBinding.BindingType == PolicyBindingTypes.Tenant || string.Equals(retentionPolicyBinding.Scope, "All", StringComparison.InvariantCultureIgnoreCase))
			{
				dictionary3[retentionPolicyBinding.PolicyDefinitionConfigId] = null;
			}
			else
			{
				if (retentionPolicyBinding.BindingType != PolicyBindingTypes.IndividualResource)
				{
					continue;
				}
				if (dictionary3.ContainsKey(retentionPolicyBinding.PolicyDefinitionConfigId))
				{
					if (dictionary3[retentionPolicyBinding.PolicyDefinitionConfigId] != null)
					{
						dictionary3[retentionPolicyBinding.PolicyDefinitionConfigId].Add(retentionPolicyBinding.Scope);
					}
				}
				else
				{
					dictionary3.Add(retentionPolicyBinding.PolicyDefinitionConfigId, new HashSet<string> { retentionPolicyBinding.Scope });
				}
			}
		}
		HashSet<string> effectiveSiteScopesForSiteLevelBindings = new HashSet<string>();
		HashSet<string> hashSet = null;
		bool flag = false;
		foreach (KeyValuePair<Guid, HashSet<string>> item in dictionary)
		{
			if (item.Value == null && !dictionary2.ContainsKey(item.Key))
			{
				flag = true;
				break;
			}
			if (item.Value == null && dictionary2.ContainsKey(item.Key))
			{
				HashSet<string> hashSet2 = dictionary2[item.Key];
				if (hashSet2 != null)
				{
					hashSet = ((hashSet != null) ? new HashSet<string>(hashSet.Intersect(hashSet2)) : new HashSet<string>(hashSet2));
				}
			}
			else if (item.Value != null && !dictionary2.ContainsKey(item.Key))
			{
				foreach (string item2 in item.Value)
				{
					effectiveSiteScopesForSiteLevelBindings.Add(item2);
				}
			}
			else
			{
				if (item.Value == null || !dictionary2.ContainsKey(item.Key))
				{
					continue;
				}
				HashSet<string> hashSet3 = dictionary2[item.Key];
				if (hashSet3 == null)
				{
					continue;
				}
				foreach (string item3 in item.Value.Except(hashSet3))
				{
					effectiveSiteScopesForSiteLevelBindings.Add(item3);
				}
			}
		}
		if (flag)
		{
			return totalWorkloadSize;
		}
		if (hashSet != null)
		{
			hashSet.RemoveWhere((string scope) => effectiveSiteScopesForSiteLevelBindings.Contains(scope));
			return Math.Max(0uL, totalWorkloadSize - (ulong)hashSet.Sum((string scope) => GetSiteSizeFromBindingScope(scope)));
		}
		return (ulong)effectiveSiteScopesForSiteLevelBindings.Sum((string scope) => GetSiteSizeFromBindingScope(scope));
	}

	private long GetSiteSizeFromBindingScope(string scope)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPSite val = SPSite.TryGetSiteById(SPContainerId.Create(scope).SiteId);
			try
			{
				if (val != null)
				{
					return val.Usage.Storage;
				}
				ULS.SendTraceTag(24397983u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "{0}:could not retrieve site for scope", "ScheduledRetentionInsightsJob");
				return 0L;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24397984u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Medium, "{0}:could not retrieve site for scope. Exception: {1}", "ScheduledRetentionInsightsJob", ex.ToString());
			return 0L;
		}
	}

	private ulong GetWorkloadTotalSize(Workload workload, SPSiteSubscription subscription, SPWeb rootWeb)
	{
		IDictionary<Workload, string> logicalWorkloadSearchValueMapping = SPComplianceUtility.LogicalWorkloadSearchValueMapping;
		if (logicalWorkloadSearchValueMapping.ContainsKey(workload))
		{
			ulong size = 0uL;
			Query val = CreateQuery(string.Format(CultureInfo.InvariantCulture, "(SiteGroup:{0})", new object[1] { logicalWorkloadSearchValueMapping[workload] }), "Size", subscription, rootWeb);
			try
			{
				GetCountAndSize(val, out var _, out size);
				return size;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		throw new ArgumentOutOfRangeException("Not supported retention workload");
	}
}
