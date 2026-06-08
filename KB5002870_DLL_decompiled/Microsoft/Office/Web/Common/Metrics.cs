using System.Collections.Generic;
using System.Text;

namespace Microsoft.Office.Web.Common;

public class Metrics
{
	private Dictionary<MetricId, Metric> _metrics;

	private readonly string _logPrefix;

	public Metric this[MetricId metricId]
	{
		get
		{
			if (!_metrics.TryGetValue(metricId, out var value))
			{
				value = MetricFactory.Create(metricId);
				_metrics[metricId] = value;
			}
			return value;
		}
		set
		{
			_metrics[metricId] = value;
		}
	}

	public Metrics()
	{
		_metrics = new Dictionary<MetricId, Metric>();
	}

	public Metrics(string logPrefix)
		: this()
	{
		_logPrefix = logPrefix;
	}

	public void LogToUls()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Metric value in _metrics.Values)
		{
			stringBuilder.Append(value.SummaryForLogging());
		}
		Log.TraceTag(2885391u, (LogCategory)385, Log.Level.Info, "{0}: {1}", _logPrefix, stringBuilder);
	}
}
