using System;

namespace Microsoft.Office.Web.Common;

public class Metric
{
	public MetricId Id { get; private set; }

	public virtual uint this[Enum enumValue]
	{
		get
		{
			Log.ShipAssertTag(2885384u, (LogCategory)385, false, "Metric: The {0} metric does not support indexer-getting based on [enumValue: {1}].", Id, enumValue);
			return 0u;
		}
		set
		{
			Log.ShipAssertTag(2885385u, (LogCategory)385, false, "Metric: The {0} metric does not support indexer-setting based on an [enumValue: {1}].", Id, enumValue);
		}
	}

	public Metric(MetricId id)
	{
		Id = id;
	}

	public static Metric operator ++(Metric metric)
	{
		if (metric is NumberMetric numberMetric)
		{
			NumberMetric numberMetric2 = numberMetric;
			return ++numberMetric2;
		}
		Log.ShipAssertTag(2885386u, (LogCategory)385, false, "Metric: The {0} metric does not support the post increment operator.  Performing no-op.", metric.Id);
		return metric;
	}

	public virtual void SetValue(bool value)
	{
		Log.ShipAssertTag(2885387u, (LogCategory)385, false, "Metric: The {0} metric does not support the SetValue(bool: {1}) method.  Performing no-op.", Id, value);
	}

	public virtual void SetValue(uint value)
	{
		Log.ShipAssertTag(2885388u, (LogCategory)385, false, "Metric: The {0} metric does not support the SetValue(uint: {1}) method.  Performing no-op.", Id, value);
	}

	public virtual void SetValue(string value)
	{
		Log.ShipAssertTag(3732819u, (LogCategory)385, false, "Metric: The {0} metric does not support the SetValue(string: {1}) method.  Performing no-op.", Id, value);
	}

	public virtual void AddToAverage(uint valueToAdd)
	{
		Log.ShipAssertTag(2885389u, (LogCategory)385, false, "Metric: The {0} metric does not support the AddToAverage(valuesToAdd: {1}) method.  Performing no-op.", Id, valueToAdd);
	}

	public virtual void AddToLists(params uint[] valuesToAdd)
	{
		Log.ShipAssertTag(2885390u, (LogCategory)385, false, "Metric: The {0} metric does not support the AddToLists(valuesToAdd: [ {1} ]) method.  Performing no-op.", Id, string.Join(", ", valuesToAdd));
	}

	public virtual void AddStringToList(string valueToAdd)
	{
		Log.ShipAssertTag(7405976u, (LogCategory)385, false, "Metric: The {0} metric does not support the AddStringToList(valueToAdd: [ {1} ]) method.  Performing no-op.", Id, valueToAdd);
	}

	public virtual void AddToMax(uint valueToAdd)
	{
		Log.ShipAssertTag(7952128u, (LogCategory)385, false, "Metric: The {0} metric does not support the AddToMax(valuesToAdd: {1}) method.  Performing no-op.", Id, valueToAdd);
	}

	public virtual void AddToRandom(uint valueToAdd)
	{
		Log.ShipAssertTag(7952129u, (LogCategory)385, false, "Metric: The {0} metric does not support the AddToRandom(valuesToAdd: {1}) method.  Performing no-op.", Id, valueToAdd);
	}

	public virtual string SummaryForLogging()
	{
		return $"[{Id}] ";
	}
}
