using System;
using System.Collections.Concurrent;
using System.Diagnostics;

namespace AbsBlobStore;

internal class AbsExecutionTimeCounter : AbsMetricsCounter
{
	private static readonly ConcurrentDictionary<string, AbsExecutionTimeCounter> s_reportOnceMetrics = new ConcurrentDictionary<string, AbsExecutionTimeCounter>();

	private bool _reported;

	private readonly Stopwatch _stopWatch = new Stopwatch();

	public AbsExecutionTimeCounter(Guid requestId, UpdateMetrics updateMetricsDel, string description, long threshold, MetricsType metricType)
		: base(requestId, updateMetricsDel, description, threshold, metricType)
	{
		_stopWatch.Start();
	}

	public override void Dispose()
	{
		if (!Disposed)
		{
			s_reportOnceMetrics.TryRemove(GetRequestMetricsIdKey(RequestId, MetricType), out var _);
			if (!_reported)
			{
				UpdateTimer();
			}
			base.Dispose();
		}
	}

	public static AbsExecutionTimeCounter CreateReportOnceTimer(Guid requestId, UpdateMetrics updateMetricsDel, string description, long threshold, MetricsType metricType)
	{
		AbsExecutionTimeCounter value = new AbsExecutionTimeCounter(requestId, updateMetricsDel, description, threshold, metricType);
		return s_reportOnceMetrics.GetOrAdd(GetRequestMetricsIdKey(requestId, metricType), value);
	}

	public static AbsExecutionTimeCounter GetReportOnceTimer(Guid requestId, MetricsType metricType)
	{
		s_reportOnceMetrics.TryGetValue(GetRequestMetricsIdKey(requestId, metricType), out var value);
		return value;
	}

	public void ReportTimerOnce()
	{
		if (!_reported)
		{
			UpdateTimer();
			_reported = true;
		}
	}

	private void UpdateTimer()
	{
		_stopWatch.Stop();
		Value = _stopWatch.ElapsedMilliseconds;
		UpdateMetricsDel(Value);
	}

	private static string GetRequestMetricsIdKey(Guid requestId, MetricsType metricType)
	{
		return requestId.ToString("D") + metricType.ToString("D");
	}
}
