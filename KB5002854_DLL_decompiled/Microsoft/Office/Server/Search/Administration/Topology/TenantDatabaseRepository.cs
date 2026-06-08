using System.Collections.Generic;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.TenantMapping;
using Microsoft.Ceres.SearchCore.Utils.Topology;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal sealed class TenantDatabaseRepository : ITenantDatabaseRepository
{
	private readonly Dictionary<IndexSystemIndexType, ISearchTenantDatabase> databases = new Dictionary<IndexSystemIndexType, ISearchTenantDatabase>();

	public ISearchTenantDatabase this[IndexSystemIndexType type] => databases[type];

	public TenantDatabaseRepository(ISearchServiceApplicationAccessor ssa, IIndexSystemRepository indexSystems, ITopologyConfiguration config)
	{
		databases[(IndexSystemIndexType)1] = (ISearchTenantDatabase)(object)new SearchTenantDatabase(ssa, (IndexSystemIndexType)1, indexSystems, config);
		databases[(IndexSystemIndexType)2] = (ISearchTenantDatabase)(object)new SearchTenantDatabase(ssa, (IndexSystemIndexType)2, indexSystems, config);
	}
}
