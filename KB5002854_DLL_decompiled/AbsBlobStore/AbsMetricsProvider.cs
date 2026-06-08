using System;
using System.Collections.Concurrent;
using AbsBlobStore.AllMetrics;
using Cobalt;

namespace AbsBlobStore;

public class AbsMetricsProvider : IDisposable
{
	private readonly Guid _hostRequestId;

	private static ConcurrentDictionary<Guid, HostRequestMetrics> s_hostRequestsMetrics = new ConcurrentDictionary<Guid, HostRequestMetrics>();

	private bool _disposed;

	private readonly bool _skipDispose;

	public AbsMetricsProvider(Guid hostRequestId, string partitionKey)
	{
		_hostRequestId = hostRequestId;
		HostRequestMetrics hostRequestMetrics = new HostRequestMetrics
		{
			PartitionKey = partitionKey
		};
		HostRequestMetrics orAdd = s_hostRequestsMetrics.GetOrAdd(_hostRequestId, hostRequestMetrics);
		if (hostRequestMetrics != orAdd)
		{
			_skipDispose = true;
		}
	}

	public void Dispose()
	{
		if (_disposed || _skipDispose)
		{
			return;
		}
		if (s_hostRequestsMetrics.TryGetValue(_hostRequestId, out var value))
		{
			if (value.GetBlobsCount != 0 || value.WriteBlobsCount != 0 || value.DeleteBlobsCount != 0)
			{
				Log.WriteConciseLogTag(9193441u, value);
				UpdateMetricCollector(value);
			}
			if (!s_hostRequestsMetrics.TryRemove(_hostRequestId, out value))
			{
				Log.WriteTag(9193442u, Log.Tag.Metrics, Log.Level.Error, "Unable to remove metrics for {0}.", _hostRequestId);
			}
		}
		else
		{
			Log.WriteTag(9193443u, Log.Tag.Metrics, Log.Level.Error, "Unable to find metrics for {0}.", _hostRequestId);
		}
		_disposed = true;
	}

	private void UpdateMetricCollector(HostRequestMetrics metrics)
	{
		MetricCollector.NumericAdd("AbsBlobStore.GetBlobsCount", metrics.GetBlobsCount);
		MetricCollector.NumericAdd("AbsBlobStore.WriteBlobsCount", metrics.WriteBlobsCount);
		MetricCollector.NumericAdd("AbsBlobStore.DeleteBlobsCount", metrics.DeleteBlobsCount);
	}

	public static HostRequestMetrics GetRequestMetrics(Guid requestId)
	{
		if (!s_hostRequestsMetrics.TryGetValue(requestId, out var value))
		{
			return null;
		}
		return value;
	}
}
