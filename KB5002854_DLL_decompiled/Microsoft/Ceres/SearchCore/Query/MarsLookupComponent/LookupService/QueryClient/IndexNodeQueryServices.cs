using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services.Query;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal sealed class IndexNodeQueryServices
{
	private class QueryServiceMutex
	{
	}

	internal delegate void ResetStatesForNode(string indexNode);

	private readonly LogContext log = new LogContext(typeof(IndexNodeQueryServices));

	private readonly ConcurrentDictionary<IIndexNodeQueryService, Guid> serviceIdCache = new ConcurrentDictionary<IIndexNodeQueryService, Guid>();

	private readonly ConcurrentDictionary<string, IIndexNodeQueryService> queryServices = new ConcurrentDictionary<string, IIndexNodeQueryService>();

	private readonly ConcurrentDictionary<IIndexNodeQueryService, QueryServiceProxy> proxies = new ConcurrentDictionary<IIndexNodeQueryService, QueryServiceProxy>();

	private readonly IQuerySessions sessions;

	private readonly QueryServiceMutex mutex = new QueryServiceMutex();

	private readonly ResetStatesForNode nodeResetter;

	private readonly IIndexNodeQueryServiceFactory queryServiceFactory;

	public int Count => queryServices.Count;

	public IndexNodeQueryServices(IQuerySessions sessions, ResetStatesForNode nodeResetter)
		: this(sessions, nodeResetter, null)
	{
	}

	public IndexNodeQueryServices(IQuerySessions sessions, ResetStatesForNode nodeResetter, IIndexNodeQueryServiceFactory queryServiceFactory)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		this.sessions = sessions;
		this.nodeResetter = nodeResetter;
		this.queryServiceFactory = queryServiceFactory;
	}

	public QueryServiceProxy GetService(string indexNode)
	{
		if (queryServices.TryGetValue(indexNode, out var value) && value != null)
		{
			return proxies.GetOrAdd(value, (IIndexNodeQueryService s) => new QueryServiceProxy(s));
		}
		return LazyResolveService(indexNode);
	}

	private QueryServiceProxy LazyResolveService(string indexNode)
	{
		if (queryServiceFactory != null)
		{
			IIndexNodeQueryService val = queryServiceFactory.Create(indexNode);
			if (val != null)
			{
				AddIndexNodeQueryService(val, indexNode, Guid.NewGuid());
				return proxies.GetOrAdd(val, (IIndexNodeQueryService s) => new QueryServiceProxy(s));
			}
		}
		throw new KeyNotFoundException($"No lookup service exists for node {indexNode}.");
	}

	public Guid GetServiceId(string indexNode)
	{
		return GetServiceId(indexNode, lazyResolve: true);
	}

	private Guid GetServiceId(string indexNode, bool lazyResolve)
	{
		if (queryServices.TryGetValue(indexNode, out var value) && value != null)
		{
			if (serviceIdCache.TryGetValue(value, out var value2))
			{
				return value2;
			}
			ULS.SendTraceTag(6066882u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)10, log.Format("There exists no query service id for the query service from index node {0}.", new object[1] { indexNode }));
			throw new KeyNotFoundException($"No service id exists for node {indexNode}.");
		}
		if (lazyResolve)
		{
			LazyResolveService(indexNode);
			return GetServiceId(indexNode, lazyResolve: false);
		}
		throw new KeyNotFoundException($"No lookup service exists for node {indexNode}.");
	}

	public bool HasLookupService(string indexNode)
	{
		if (queryServices.TryGetValue(indexNode, out var value))
		{
			return value != null;
		}
		if (queryServiceFactory != null)
		{
			LazyResolveService(indexNode);
		}
		if (queryServices.TryGetValue(indexNode, out value))
		{
			return value != null;
		}
		return false;
	}

	public void AddIndexNodeQueryService(IIndexNodeQueryService service, string indexNode, Guid id)
	{
		Guid? guid = null;
		lock (mutex)
		{
			if (queryServices.TryGetValue(indexNode, out var value) && value != null && value != service)
			{
				nodeResetter(indexNode);
				guid = UnsafeInternalRemove(value);
			}
			queryServices[indexNode] = service;
			serviceIdCache[service] = id;
		}
		ULS.SendTraceTag(2401217u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Service with hash: {0} injected for node: {1}", new object[2]
		{
			RuntimeHelpers.GetHashCode(service),
			indexNode
		}));
		if (guid.HasValue)
		{
			ULS.SendTraceTag(2401218u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Did replace existing service, removing the existing one with id: {0}", new object[1] { guid }));
			sessions.ServiceRetracted(guid.Value);
		}
	}

	public void RemoveIndexNodeQueryService(IIndexNodeQueryService service, string indexNode)
	{
		Guid? guid = null;
		lock (mutex)
		{
			if (queryServices.TryRemove(indexNode, out var value) && value == service)
			{
				nodeResetter(indexNode);
				guid = UnsafeInternalRemove(value);
			}
		}
		ULS.SendTraceTag(2401219u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Service with hash: {0} retracted for node: {1}", new object[2]
		{
			RuntimeHelpers.GetHashCode(service),
			indexNode
		}));
		if (guid.HasValue)
		{
			ULS.SendTraceTag(6066883u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Did remove service with id {0} for index node {1}", new object[2] { guid, indexNode }));
			sessions.ServiceRetracted(guid.Value);
		}
	}

	private Guid? UnsafeInternalRemove(IIndexNodeQueryService service)
	{
		bool flag = proxies.ContainsKey(service);
		if (flag)
		{
			proxies.TryRemove(service, out var _);
		}
		ULS.SendTraceTag(2401220u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, log.Format("Query service proxy removed: {0}", new object[1] { flag }));
		if (serviceIdCache.TryRemove(service, out var value2))
		{
			return value2;
		}
		return null;
	}
}
