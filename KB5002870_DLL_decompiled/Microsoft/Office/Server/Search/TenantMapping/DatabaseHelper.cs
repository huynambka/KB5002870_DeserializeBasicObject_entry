using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.TenantMapping;
using Microsoft.Ceres.SearchCore.Utils.Topology;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Administration.Topology;

namespace Microsoft.Office.Server.Search.TenantMapping;

internal static class DatabaseHelper
{
	internal static ISearchTenantDatabase GetTenantDatabase(ISearchServiceApplicationAccessor ssa, string constellationName, IndexSystemIndexType type, ITopologyConfiguration config = null)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		config = config ?? SearchTopology.GetSettings(ssa);
		return GetTenantRepository(ssa, constellationName, config)[type];
	}

	internal static ITenantDatabaseRepository GetTenantRepository(ISearchServiceApplicationAccessor ssa, string constellationName = null, ITopologyConfiguration config = null)
	{
		config = config ?? SearchTopology.GetSettings(ssa);
		return (ITenantDatabaseRepository)(object)new TenantDatabaseRepository(ssa, GetIndexSystems(ssa, constellationName, config), config);
	}

	internal static ISet<int> GetPartitions(ISearchTopology topology)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (IIndexComponent item in topology.GetComponents().OfType<IIndexComponent>())
		{
			hashSet.Add((int)item.IndexPartitionOrdinal);
		}
		return hashSet;
	}

	internal static IIndexSystemRepository GetIndexSystems(ISearchServiceApplicationAccessor ssa, string constellationName, ITopologyConfiguration config = null)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		config = config ?? SearchTopology.GetSettings(ssa);
		IndexSystemGenerator indexSystemGenerator = new IndexSystemGenerator(ssa.ApplicationName, GetPartitions(ssa.ActiveTopology), config);
		IndexSystemRepository indexSystemRepository = new IndexSystemRepository(ssa, constellationName, (IIndexSystemGenerator)(object)indexSystemGenerator);
		return (IIndexSystemRepository)new CachingIndexSystemRepository((IIndexSystemRepository)(object)indexSystemRepository, (IClock)new SystemClock(), config.TenantPartitioningClientCacheTTL);
	}
}
