using System;
using System.Collections.Generic;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.Admin.Config;
using Microsoft.Ceres.SearchCore.TenantMapping;
using Microsoft.Ceres.SearchCore.Utils.Topology;

namespace Microsoft.Office.Server.Search.Administration.Topology;

internal class SearchTenantDatabase : ISearchTenantDatabase
{
	private readonly SearchTenantMappingDao tenantMappingDao;

	private readonly bool enabled;

	private readonly ISearchServiceApplicationAccessor ssaAccessor;

	public SearchTenantInfo this[Guid tenantId]
	{
		get
		{
			if (!enabled)
			{
				return null;
			}
			return tenantMappingDao.Load(tenantId);
		}
	}

	public SearchTenantDatabase(ISearchServiceApplicationAccessor ssassaAccessor, IndexSystemIndexType type, IIndexSystemRepository indexSystems, ITopologyConfiguration config)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		ssaAccessor = ssassaAccessor;
		tenantMappingDao = new SearchTenantMappingDao(ssassaAccessor, type, indexSystems);
		if (tenantMappingDao.TableExists())
		{
			enabled = true;
		}
	}

	public string GetConnectionString()
	{
		return ssaAccessor.SearchAdminDatabaseSqlSession.ConnectionString;
	}

	public void Clear()
	{
		if (enabled)
		{
			tenantMappingDao.ClearAll();
		}
	}

	public IEnumerable<SearchTenantInfo> GetIndexSystemTenants(SearchIndexSystemInfo indexSystem)
	{
		if (enabled)
		{
			return tenantMappingDao.GetTenantsForIndexSystem(indexSystem);
		}
		return new List<SearchTenantInfo>();
	}

	public IEnumerable<SearchTenantInfo> GetAll()
	{
		if (enabled)
		{
			return tenantMappingDao.GetAll();
		}
		return new List<SearchTenantInfo>();
	}

	public void Update(SearchTenantInfo newTenantMappingInfo, SearchTenantInfo oldTenantMappingInfo)
	{
		if (enabled)
		{
			tenantMappingDao.Update(newTenantMappingInfo, oldTenantMappingInfo);
		}
	}

	public void Add(SearchTenantInfo tenantMappingInfo)
	{
		if (enabled)
		{
			tenantMappingDao.Store(tenantMappingInfo);
		}
	}
}
