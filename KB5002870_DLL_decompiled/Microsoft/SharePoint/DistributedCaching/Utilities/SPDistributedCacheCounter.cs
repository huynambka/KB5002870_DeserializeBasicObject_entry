using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DistributedCaching.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPDistributedCacheCounter : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization
{
	private int _totalReads;

	private int _totalWrites;

	private int _totalReadDuration;

	private int _totalWriteDuration;

	private int _totalReadSize;

	private int _totalWriteSize;

	private int _totalMisses;

	private int _maxMisses;

	private int _totalFailures;

	private int _totalObjectsRequested;

	private int _totalObjectsReturned;

	private ConcurrentQueue<SPDistributedCacheTelemetryData> _cacheTele = new ConcurrentQueue<SPDistributedCacheTelemetryData>();

	public int TotalReads => _totalReads;

	public int TotalWrites => _totalWrites;

	public int TotalReadDuration => _totalReadDuration;

	public int TotalWriteDuration => _totalWriteDuration;

	public int TotalReadSize => _totalReadSize;

	public int TotalWriteSize => _totalWriteSize;

	public int TotalMisses => _totalMisses;

	public int TotalFailures => _totalFailures;

	public int TotalHits => _totalObjectsReturned;

	public int TotalObjectsRequested => _totalObjectsRequested;

	public virtual string Name => "Distributed Cache";

	public virtual object Value => _totalMisses;

	public string Description => "Distributed Cache Counters";

	public bool ValueIsExcessive => _totalMisses > _maxMisses;

	public IList<SPDistributedCacheTelemetryData> CacheTelemetryDetails => new List<SPDistributedCacheTelemetryData>(_cacheTele);

	public string Namespace => "SPDistributedCache";

	public IList<KeyValuePair<string, object>> NameValuePairs
	{
		get
		{
			IList<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
			foreach (SPDistributedCacheTelemetryData item in _cacheTele)
			{
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetMethodName(item.MethodName), item.MethodName));
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCacheOperationDuration(item.MethodName), item.Duration));
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedKey(item.MethodName), item.Key));
				switch (item.OpType)
				{
				case CacheOperation.Read:
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectReadSize(item.MethodName), item.ObjectSize));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectHitCount(item.MethodName), item.NumberOfObjectsReturned));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectWriteSize(item.MethodName), 0));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectMissCount(item.MethodName), 0));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectFailure(item.MethodName), 0));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectsRequested(item.MethodName), item.NumberOfObjectsRequested));
					break;
				case CacheOperation.Write:
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectWriteSize(item.MethodName), item.ObjectSize));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectReadSize(item.MethodName), 0));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectHitCount(item.MethodName), 0));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectMissCount(item.MethodName), 0));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectFailure(item.MethodName), 0));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectsRequested(item.MethodName), 0));
					break;
				case CacheOperation.Miss:
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectMissCount(item.MethodName), 1));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectReadSize(item.MethodName), 0));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectHitCount(item.MethodName), item.NumberOfObjectsReturned));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectWriteSize(item.MethodName), 0));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectFailure(item.MethodName), 0));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectsRequested(item.MethodName), item.NumberOfObjectsRequested));
					break;
				case CacheOperation.ReadFailure:
				case CacheOperation.WriteFailure:
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectFailure(item.MethodName), 1));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectReadSize(item.MethodName), 0));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectHitCount(item.MethodName), 0));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectWriteSize(item.MethodName), 0));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectMissCount(item.MethodName), 0));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectsRequested(item.MethodName), item.NumberOfObjectsRequested));
					break;
				}
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCacheCallStack(item.MethodName), item.CallStack));
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCacheUsageName(item.MethodName), item.UsageName));
			}
			if (_cacheTele.Count() > 0)
			{
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SPDistributedCacheTotalReads, TotalReads));
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SPDistributedCacheReadsDuration, TotalReadDuration));
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SPDistributedCacheReadsSize, TotalReadSize));
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SPDistributedCacheTotalWrites, TotalWrites));
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SPDistributedCacheWritesDuration, TotalWriteDuration));
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SPDistributedCacheWritesSize, TotalWriteSize));
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SPDistributedCacheMisses, TotalMisses));
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SPDistributedCacheHits, TotalHits));
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SPDistributedCacheFailures, TotalFailures));
				list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SPDistributedCachedObjectsRequested, TotalObjectsRequested));
			}
			return list;
		}
	}

	public SPDistributedCacheCounter(int maxValue)
	{
		_maxMisses = maxValue;
	}

	public string RenderValueForWeb()
	{
		return "";
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	protected virtual void Dispose(bool disposing)
	{
	}

	internal void Add(SPDistributedCacheTelemetryData data)
	{
		if (_cacheTele.Count < 100)
		{
			_cacheTele.Enqueue(data);
		}
		switch (data.OpType)
		{
		case CacheOperation.Read:
			Interlocked.Increment(ref _totalReads);
			Interlocked.Add(ref _totalReadDuration, (int)data.Duration);
			Interlocked.Add(ref _totalReadSize, data.ObjectSize);
			Interlocked.Add(ref _totalObjectsRequested, data.NumberOfObjectsRequested);
			Interlocked.Add(ref _totalObjectsReturned, data.NumberOfObjectsReturned);
			break;
		case CacheOperation.Miss:
			Interlocked.Increment(ref _totalReads);
			Interlocked.Add(ref _totalReadDuration, (int)data.Duration);
			Interlocked.Add(ref _totalReadSize, data.ObjectSize);
			Interlocked.Add(ref _totalObjectsRequested, data.NumberOfObjectsRequested);
			Interlocked.Add(ref _totalObjectsReturned, data.NumberOfObjectsReturned);
			Interlocked.Add(ref _totalMisses, data.NumberOfObjectsRequested - data.NumberOfObjectsReturned);
			break;
		case CacheOperation.ReadFailure:
			Interlocked.Increment(ref _totalReads);
			Interlocked.Add(ref _totalReadDuration, (int)data.Duration);
			Interlocked.Add(ref _totalReadSize, data.ObjectSize);
			Interlocked.Increment(ref _totalFailures);
			Interlocked.Add(ref _totalObjectsRequested, data.NumberOfObjectsRequested);
			Interlocked.Add(ref _totalObjectsReturned, data.NumberOfObjectsReturned);
			break;
		case CacheOperation.Write:
			Interlocked.Increment(ref _totalWrites);
			Interlocked.Add(ref _totalWriteDuration, (int)data.Duration);
			Interlocked.Add(ref _totalWriteSize, data.ObjectSize);
			break;
		case CacheOperation.WriteFailure:
			Interlocked.Increment(ref _totalWrites);
			Interlocked.Add(ref _totalWriteDuration, (int)data.Duration);
			Interlocked.Add(ref _totalWriteSize, data.ObjectSize);
			Interlocked.Increment(ref _totalFailures);
			break;
		}
	}

	internal static void AddDataToScope(SPDistributedCacheTelemetryData data, SPMonitoredScope scope)
	{
		while (scope != null)
		{
			scope.GetMonitor<SPDistributedCacheCounter>()?.Add(data);
			scope = scope.Parent;
		}
	}
}
