using System;
using Cobalt;

namespace AbsBlobStore;

public abstract class AbsMetricsCounter : IDisposable
{
	public delegate void UpdateMetrics(long value);

	protected bool Disposed;

	public UpdateMetrics UpdateMetricsDel;

	protected string Description;

	protected long Threshold;

	protected long Value;

	protected MetricsType MetricType;

	protected Guid RequestId;

	protected AbsMetricsCounter(Guid requestId, UpdateMetrics updateMetricsDel, string description, long threshold, MetricsType metricType)
	{
		UpdateMetricsDel = updateMetricsDel;
		Description = description;
		Threshold = threshold;
		MetricType = metricType;
		RequestId = requestId;
	}

	public virtual void Dispose()
	{
		if (!Disposed)
		{
			HostServices.Singleton.StartLoggingCorrelationId(RequestId);
			if (Value > Threshold)
			{
				Log.WriteTag(9193472u, Log.Tag.Metrics, Log.Level.Info, "{0} has value {1} that exceeds {2}.", Description, Value, Threshold);
			}
			else
			{
				Log.WriteTag(9193473u, Log.Tag.Metrics, Log.Level.VerboseEx, "{0} has value {1}.", Description, Value);
			}
			HostServices.Singleton.WriteMetricDataPerformanceCounter(MetricType, Value, Threshold);
			UpdateMetricCollector(MetricType, Value);
			Disposed = true;
		}
	}

	private void UpdateMetricCollector(MetricsType metricType, long metrics)
	{
		string text = null;
		switch (metricType)
		{
		case MetricsType.GetBlobsElapsed:
			text = "AbsBlobStore.GetBlobsElapsedTime";
			break;
		case MetricsType.GetBlobsExecution:
			text = "AbsBlobStore.GetBlobsExecutionTime";
			break;
		case MetricsType.GetBlobsAwaitTime:
			text = "AbsBlobStore.GetBlobsAwaitTime";
			break;
		case MetricsType.WriteBlobsElapsed:
			text = "AbsBlobStore.WriteBlobsElapsedTime";
			break;
		case MetricsType.WriteBlobsExecution:
			text = "AbsBlobStore.WriteBlobsExecutionTime";
			break;
		case MetricsType.WriteBlobsAwaitTime:
			text = "AbsBlobStore.WriteBlobsAwaitTime";
			break;
		}
		if (text != null)
		{
			MetricCollector.NumericAdd(text, Value);
		}
	}
}
