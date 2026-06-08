using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Throttling;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class QueryClientTypeManager
{
	private ISearchObjectAccessChecker _SearchObjectAccessChecker = new SearchObjectAccessChecker();

	internal IQueryClientTypeOperations ClientTypeOperationsManager { get; set; }

	public QueryClientTypeManager(SearchServiceApplicationProxy searchProxy)
	{
		ClientTypeOperationsManager = searchProxy;
	}

	public QueryClientTypeManager(SearchServiceApplication searchApplication)
	{
		ClientTypeOperationsManager = new QueryClientTypeDatabaseManager(searchApplication);
	}

	public List<QueryClientTypeMapping> GetQueryClientTypeMappings(SearchObjectOwner owner)
	{
		ThrowIfNoRights(owner, SearchObjectRight.Read);
		List<QueryClientTypeMapping> queryClientTypeMappings = ClientTypeOperationsManager.GetQueryClientTypeMappings(owner);
		foreach (QueryClientTypeMapping item in queryClientTypeMappings)
		{
			item.Owner.GetContextFrom(owner);
		}
		return queryClientTypeMappings;
	}

	public QueryClientTypeMapping GetQueryClientTypeMapping(int clientTypeId, SearchObjectOwner owner)
	{
		ThrowIfNoRights(owner, SearchObjectRight.Read);
		QueryClientTypeMapping queryClientTypeMappingById = ClientTypeOperationsManager.GetQueryClientTypeMappingById(clientTypeId, owner);
		queryClientTypeMappingById?.Owner.GetContextFrom(owner);
		return queryClientTypeMappingById;
	}

	public QueryClientTypeMapping GetQueryClientTypeMapping(string clientType, SearchObjectOwner owner)
	{
		ThrowIfNoRights(owner, SearchObjectRight.Read);
		QueryClientTypeMapping queryClientTypeMappingByName = ClientTypeOperationsManager.GetQueryClientTypeMappingByName(clientType, owner);
		queryClientTypeMappingByName?.Owner.GetContextFrom(owner);
		return queryClientTypeMappingByName;
	}

	public List<QueryClientTypeMapping> GetQueryClientTypeMappings(QueryThrottlingTier tier, SearchObjectOwner owner)
	{
		ThrowIfNoRights(owner, SearchObjectRight.Read);
		List<QueryClientTypeMapping> queryClientTypeMappingsByThrottlingTier = ClientTypeOperationsManager.GetQueryClientTypeMappingsByThrottlingTier(tier, owner);
		foreach (QueryClientTypeMapping item in queryClientTypeMappingsByThrottlingTier)
		{
			item.Owner.GetContextFrom(owner);
		}
		return queryClientTypeMappingsByThrottlingTier;
	}

	public void CommitQueryClientTypeMapping(QueryClientTypeMapping clientTypeMapping)
	{
		if (clientTypeMapping == null)
		{
			throw new ArgumentNullException("clientTypeMapping");
		}
		ThrowIfNoRights(clientTypeMapping.Owner, SearchObjectRight.Manage);
		ClientTypeOperationsManager.CommitQueryClientTypeMapping(clientTypeMapping);
	}

	public void DeleteQueryClientTypeMapping(QueryClientTypeMapping clientTypeMapping)
	{
		if (clientTypeMapping == null)
		{
			throw new ArgumentNullException("clientTypeMapping");
		}
		ThrowIfNoRights(clientTypeMapping.Owner, SearchObjectRight.Manage);
		ClientTypeOperationsManager.DeleteQueryClientTypeMapping(clientTypeMapping);
	}

	public bool IsQueryThrottlingEnabled()
	{
		return ClientTypeOperationsManager.IsQueryThrottlingEnabled();
	}

	private void ThrowIfNoRights(SearchObjectOwner owner, SearchObjectRight requestedRights)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		if (owner.Level < SearchObjectLevel.SPSiteSubscription)
		{
			throw new UnauthorizedAccessException();
		}
		_SearchObjectAccessChecker.CheckChildFarmRights(owner, requestedRights, throwException: true);
	}
}
