using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;
using Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.Topology;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

public class RequestLoadMap
{
	internal class RequestLoadInfo
	{
		public class LoadMutex
		{
		}

		public class Info
		{
			public Guid Guid;

			public DateTime TimeStamp;
		}

		public readonly LoadMutex Mutex = new LoadMutex();

		public readonly Queue<Info> RequestQueue = new Queue<Info>();

		public readonly Dictionary<Guid, DateTime> RequestMap = new Dictionary<Guid, DateTime>();
	}

	private const int DefaultExpireTimeMillis = 60000;

	private readonly TimeSpan expireTime;

	private readonly ConcurrentDictionary<IIndexCell, RequestLoadInfo> map = new ConcurrentDictionary<IIndexCell, RequestLoadInfo>();

	internal RequestLoadMap()
	{
		expireTime = TimeSpan.FromMilliseconds(60000.0);
	}

	internal RequestLoadMap(TimeSpan expireTime)
	{
		this.expireTime = expireTime;
	}

	internal void AddTask(IQueryTask task)
	{
		RequestLoadInfo requestLoadInfo = map[task.IndexCell];
		lock (requestLoadInfo.Mutex)
		{
			DateTime utcNow = DateTime.UtcNow;
			requestLoadInfo.RequestQueue.Enqueue(new RequestLoadInfo.Info
			{
				Guid = task.QueryRequestId,
				TimeStamp = utcNow
			});
			requestLoadInfo.RequestMap.Add(task.QueryRequestId, utcNow);
		}
	}

	internal void RemoveTask(IQueryTask task)
	{
		if (map.TryGetValue(task.IndexCell, out var value))
		{
			lock (value.Mutex)
			{
				value.RequestMap.Remove(task.QueryRequestId);
			}
		}
	}

	internal void AddCell(IIndexCell cell)
	{
		if (!map.ContainsKey(cell))
		{
			map.TryAdd(cell, new RequestLoadInfo());
		}
	}

	internal void RemoveCell(IIndexCell cell)
	{
		map.TryRemove(cell, out var _);
	}

	internal IEnumerable<IIndexCell> GetCells()
	{
		return map.Keys;
	}

	private int GetRequestCount(RequestLoadInfo loadInfo)
	{
		DateTime dateTime = DateTime.UtcNow.Subtract(expireTime);
		lock (loadInfo.Mutex)
		{
			while (loadInfo.RequestQueue.Count > 0 && loadInfo.RequestQueue.Peek().TimeStamp < dateTime)
			{
				RequestLoadInfo.Info info = loadInfo.RequestQueue.Dequeue();
				loadInfo.RequestMap.Remove(info.Guid);
			}
			return loadInfo.RequestMap.Count;
		}
	}

	internal Dictionary<IIndexCell, int> GetRequestCounts()
	{
		return map.ToDictionary((KeyValuePair<IIndexCell, RequestLoadInfo> p) => p.Key, (KeyValuePair<IIndexCell, RequestLoadInfo> p) => GetRequestCount(p.Value));
	}

	internal RequestLoadSummary Summarize()
	{
		return new RequestLoadSummary(GetRequestCounts());
	}
}
