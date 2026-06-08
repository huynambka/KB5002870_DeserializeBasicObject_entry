using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.TenantMapping;
using Microsoft.Ceres.SearchCore.TenantMapping.Metrics;
using Microsoft.Ceres.SearchCore.Utils.Topology;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Topology;

namespace Microsoft.Office.Server.Search.TenantMapping;

public sealed class TenantManagement
{
	private readonly TenantManagementInternal management;

	private readonly IIndexSystemRepository indexSystems;

	public IEnumerable<SearchIndexSystemInfo> IndexSystems => management.IndexSystems;

	public TenantManagement(SearchServiceApplication ssa, string constellationName)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		SearchServiceApplicationAccessor ssa2 = new SearchServiceApplicationAccessor(ssa);
		ITenantDatabaseRepository tenantRepository = DatabaseHelper.GetTenantRepository(ssa2, constellationName);
		indexSystems = DatabaseHelper.GetIndexSystems(ssa2, constellationName);
		ITopologyConfiguration settings = SearchTopology.GetSettings(ssa2);
		management = new TenantManagementInternal(indexSystems, tenantRepository, settings, GetComponentOrdinals(ssa), (IIndexSystemChecker)(object)CreateIndexSystemChecker(ssa), (IClock)new SystemClock());
	}

	private IndexSystemChecker CreateIndexSystemChecker(SearchServiceApplication ssa)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		ISearchTopology activeTopology = ssa.ActiveTopology;
		SearchTopologyManager searchTopologyManager = ssa.SearchTopologyManager;
		IEnumerable<IndexComponent> source = activeTopology.GetComponents().OfType<IndexComponent>();
		if (!source.Any())
		{
			return null;
		}
		string adminAgentName = source.First().AdminAgentName;
		IIndexClusterManagementAgent indexClusterManagementAgent = searchTopologyManager.GetIndexClusterManagementAgent(adminAgentName);
		IIndexControllerManagementAgent indexControllerManagementAgent = searchTopologyManager.GetIndexControllerManagementAgent(adminAgentName);
		return new IndexSystemChecker(indexClusterManagementAgent, indexControllerManagementAgent);
	}

	private ISet<int> GetComponentOrdinals(SearchServiceApplication ssa)
	{
		HashSet<int> hashSet = new HashSet<int>();
		ISearchTopology activeTopology = ssa.ActiveTopology;
		IEnumerable<IndexComponent> enumerable = activeTopology.GetComponents().OfType<IndexComponent>();
		foreach (IndexComponent item in enumerable)
		{
			hashSet.Add((int)item.IndexPartitionOrdinal);
		}
		return hashSet;
	}

	public void CrawlFinished(SearchTenantInfo tenant)
	{
		management.CrawlFinished(tenant);
	}

	public SearchTenantInfo GetTenant(string tenantId)
	{
		return management.GetTenant(tenantId);
	}

	public SearchTenantInfo GetTenantInGraphServer(string tenantId)
	{
		return management.GetTenantInGraphServer(tenantId);
	}

	public SearchIndexSystemInfo IndexSystem(int ordinal)
	{
		return management.IndexSystem(ordinal);
	}

	public SearchIndexSystemInfo GraphIndexSystem(int ordinal)
	{
		return management.GraphIndexSystem(ordinal);
	}

	public IEnumerable<SearchTenantInfo> GetTenants(SearchIndexSystemInfo system)
	{
		return management.GetTenants(system);
	}

	public void Move(SearchTenantInfo tenant, SearchIndexSystemInfo targetIndexSystem)
	{
		management.Move(tenant, targetIndexSystem);
	}

	public void OverrideTenantLocation(SearchTenantInfo tenant, SearchIndexSystemInfo overrideTarget)
	{
		management.OverrideTenantLocation(tenant, overrideTarget);
	}

	public void CancelMove(SearchTenantInfo tenant)
	{
		management.CancelMove(tenant);
	}

	public void Reevaluate(SearchIndexSystemInfo indexSystem)
	{
		management.Reevaluate(indexSystem);
	}

	public void CancelReevaluate(SearchIndexSystemInfo indexSystem)
	{
		management.CancelReevaluate(indexSystem);
	}

	public void Close(SearchIndexSystemInfo indexSystem)
	{
		management.Close(indexSystem);
	}

	public void Open(SearchIndexSystemInfo indexSystem)
	{
		management.Open(indexSystem);
	}

	public TenantMetrics CalculateTenantMetrics(IndexSystemIndexType indexSystemType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return management.CalculateTenantMetrics(indexSystemType, TenantLookupFactory.CreateGenerator(indexSystems, indexSystemType));
	}

	public bool IsReadyForRecrawl()
	{
		return management.IsReadyForRecrawl();
	}

	public void Resize(SearchIndexSystemInfo info, int maximumPartitions)
	{
		management.Resize(info, maximumPartitions);
	}
}
