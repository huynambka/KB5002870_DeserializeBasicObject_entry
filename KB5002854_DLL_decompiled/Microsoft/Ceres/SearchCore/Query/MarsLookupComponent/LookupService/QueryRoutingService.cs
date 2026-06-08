using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Ceres.CoreServices.Services.Node;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Flighting;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal class QueryRoutingService : IQueryRoutingService, IDisposable
{
	private sealed class RoutingMutex
	{
	}

	private AzureBackedQueryRoutingService azureRoutingService;

	private DbBackedQueryRoutingService dbRoutingService;

	private readonly RoutingMutex mutex = new RoutingMutex();

	private string constellationName;

	public IConstellationEndpointConfiguration FallbackConfiguration { get; set; }

	public void SetAzureRouter(AzureBackedQueryRoutingService routingService)
	{
		IQueryRoutingService val;
		lock (mutex)
		{
			val = (IQueryRoutingService)(object)azureRoutingService;
			azureRoutingService = routingService;
			if (azureRoutingService != null)
			{
				azureRoutingService.Constellation = constellationName;
			}
		}
		((IDisposable)val)?.Dispose();
	}

	public void SetDbRouter(DbBackedQueryRoutingService routingService)
	{
		IQueryRoutingService val;
		lock (mutex)
		{
			val = (IQueryRoutingService)(object)dbRoutingService;
			dbRoutingService = routingService;
		}
		((IDisposable)val)?.Dispose();
	}

	public void Dispose()
	{
		GC.SuppressFinalize(this);
		Dispose(userRequested: false);
	}

	private void Dispose(bool userRequested)
	{
		IQueryRoutingService val;
		IQueryRoutingService val2;
		lock (mutex)
		{
			val = (IQueryRoutingService)(object)azureRoutingService;
			val2 = (IQueryRoutingService)(object)dbRoutingService;
			azureRoutingService = null;
			dbRoutingService = null;
		}
		((IDisposable)val)?.Dispose();
		((IDisposable)val2)?.Dispose();
	}

	public IList<ConstellationInfo> GetTargetEndpoints(Guid tenantId, Guid siteCollectionId, bool graphQuery)
	{
		IQueryRoutingService routingService;
		lock (mutex)
		{
			if (azureRoutingService != null)
			{
				ULS.SendTraceTag(16847901u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Using azure backed routing service");
				routingService = (IQueryRoutingService)(object)azureRoutingService;
			}
			else
			{
				if (dbRoutingService == null)
				{
					ULS.SendTraceTag(17610903u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "No routing service configured");
					return null;
				}
				ULS.SendTraceTag(16847902u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Using db backed routing service");
				routingService = (IQueryRoutingService)(object)dbRoutingService;
			}
		}
		return DoTargetEndpointsLookup(tenantId, siteCollectionId, graphQuery, routingService, constellationName);
	}

	private IList<ConstellationInfo> DoTargetEndpointsLookup(Guid tenantId, Guid siteCollectionId, bool graphQuery, IQueryRoutingService routingService, string localConstellation)
	{
		IList<ConstellationInfo> list = routingService.GetTargetEndpoints(tenantId, siteCollectionId, graphQuery);
		IConstellationEndpointConfiguration fallbackConfiguration = FallbackConfiguration;
		if ((list == null || !list.Any()) && fallbackConfiguration != null)
		{
			ULS.SendTraceTag(19947971u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "Unable to to route request to endpoints, using fallback routing config instead");
			list = fallbackConfiguration.GetEndpoints(graphQuery);
		}
		ULS.SendTraceTag(16847903u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Candidate endpoints: {0}", new object[1] { PrintTargets(list) });
		if (list != null && list.Count == 1 && list.First().Name.Equals(localConstellation, StringComparison.Ordinal))
		{
			if (VariantConfigurationCache.IsFeatureEnabled((ExpFeatureId)(-1221261220)))
			{
				ULS.SendTraceTag(16847904u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Forcing multi level dispatching for local target");
				return list;
			}
			return null;
		}
		return list;
	}

	private static string PrintTargets(IEnumerable<ConstellationInfo> targets)
	{
		if (targets == null)
		{
			return "NULL";
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (ConstellationInfo target in targets)
		{
			stringBuilder.Append("[C(").Append(target.RelativeSize).Append("): ")
				.Append(target.Name)
				.Append(", EP: ");
			foreach (string endpoint in target.Endpoints)
			{
				stringBuilder.Append(endpoint).Append(", ");
			}
			stringBuilder.Remove(stringBuilder.Length - 2, 2);
			stringBuilder.Append("]");
		}
		return stringBuilder.ToString();
	}

	public void SetNodeLocal(INodeLocal nodeLocal)
	{
		lock (mutex)
		{
			object value;
			if (nodeLocal == null)
			{
				constellationName = null;
			}
			else if (nodeLocal.NodeProperties.TryGetValue("Managed.SystemManager.ConstellationName", out value))
			{
				constellationName = value as string;
			}
			if (azureRoutingService != null)
			{
				azureRoutingService.Constellation = constellationName;
			}
		}
	}

	public IList<ConstellationInfo> GetAllTargetEndpoints()
	{
		if (azureRoutingService != null)
		{
			return azureRoutingService.GetAllTargetEndpoints();
		}
		if (dbRoutingService != null)
		{
			return dbRoutingService.GetAllTargetEndpoints();
		}
		return null;
	}

	internal bool IsAzureRoutingClientOutdated()
	{
		AzureBackedQueryRoutingService azureBackedQueryRoutingService;
		lock (mutex)
		{
			azureBackedQueryRoutingService = azureRoutingService;
		}
		return azureBackedQueryRoutingService?.IsClientOutdated() ?? false;
	}
}
