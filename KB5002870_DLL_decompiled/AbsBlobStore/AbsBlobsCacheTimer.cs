using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Threading;
using AbsBlobStore.AllMetrics;

namespace AbsBlobStore;

public class AbsBlobsCacheTimer : AbsMetricsCounter
{
	public class AbsBlobsCacheMetrics
	{
		public bool CacheHit { get; private set; }

		public long SizeInBytes { get; private set; }

		public long CacheRTT { get; private set; }

		public bool CacheGetRequestCancelled { get; private set; }

		public AbsBlobsCacheMetrics(bool cacheHit, long sizeInBytes, long cacheRTT, bool cacheGetRequestCancelled)
		{
			CacheHit = cacheHit;
			SizeInBytes = sizeInBytes;
			CacheRTT = cacheRTT;
			CacheGetRequestCancelled = cacheGetRequestCancelled;
		}
	}

	private readonly Stopwatch _stopWatch = new Stopwatch();

	private HostRequestMetrics _hostRequestMetrics;

	public bool? CacheHit { get; internal set; }

	public long? SizeInBytes { get; internal set; }

	public string AbsId { get; internal set; }

	public bool? CacheGetRequestCancelled { get; internal set; }

	public AbsBlobsCacheTimer(HostRequestMetrics hostRequestMetrics, Guid requestId, UpdateMetrics updateMetricsDel, string description, long threshold, MetricsType metricType)
		: base(requestId, updateMetricsDel, description, threshold, metricType)
	{
		CacheHit = null;
		SizeInBytes = null;
		AbsId = null;
		CacheGetRequestCancelled = null;
		_hostRequestMetrics = hostRequestMetrics;
		_stopWatch.Start();
	}

	public override void Dispose()
	{
		if (Disposed)
		{
			return;
		}
		UpdateTimer();
		if (!CacheHit.HasValue || !SizeInBytes.HasValue || AbsId == null)
		{
			base.Dispose();
			return;
		}
		if (_hostRequestMetrics.BlobsCacheMetrics == null)
		{
			Interlocked.CompareExchange(ref _hostRequestMetrics.BlobsCacheMetrics, new ConcurrentDictionary<string, AbsBlobsCacheMetrics>(), null);
		}
		try
		{
			_hostRequestMetrics.BlobsCacheMetrics.TryAdd(AbsId, new AbsBlobsCacheMetrics(CacheHit == true, SizeInBytes.GetValueOrDefault(), Value, CacheGetRequestCancelled == true));
		}
		catch (Exception ex)
		{
			if (ex is OverflowException)
			{
				Log.WriteTag(36542481u, Log.Tag.Metrics, Log.Level.Error, "BlobCacheMetrics Dictionary is full");
			}
		}
		base.Dispose();
	}

	private void UpdateTimer()
	{
		_stopWatch.Stop();
		Value = _stopWatch.ElapsedMilliseconds;
	}
}
