using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Query.Throttling;

internal class QueryThrottlingMonitor : IQueryThrottlingMonitor
{
	internal enum MonitorMode
	{
		Average,
		Sum
	}

	protected class MonitorValue
	{
		internal double Sum;

		internal int NumValues;
	}

	private delegate double CalculateValueDelegate(double sum, int numValues);

	protected delegate void MonitorValuesDelegate(Dictionary<DateTime, MonitorValue> monitorValues);

	private Dictionary<DateTime, MonitorValue> m_monitorValues = new Dictionary<DateTime, MonitorValue>();

	private object m_monitorLock = new object();

	private int m_monitorRetainIntervalMinutes;

	private CalculateValueDelegate CalculateValue;

	public QueryThrottlingMonitor(int monitorRetainIntervalMinutes, MonitorMode mode)
	{
		m_monitorRetainIntervalMinutes = monitorRetainIntervalMinutes;
		if (mode == MonitorMode.Average)
		{
			CalculateValue = CalculateAverage;
		}
		else
		{
			CalculateValue = CalculateSum;
		}
	}

	public double GetValue()
	{
		double num = 0.0;
		double sum = 0.0;
		int numValues = 0;
		AccessMonitorValues(delegate(Dictionary<DateTime, MonitorValue> monitorValues)
		{
			foreach (MonitorValue value in monitorValues.Values)
			{
				sum += value.Sum;
				numValues += value.NumValues;
			}
		});
		if (numValues > 0)
		{
			num = CalculateValue(sum, numValues);
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1439385u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "QueryThrottlingMonitor::GetValue Result value is {0}", num);
		}
		return num;
	}

	public void Cleanup()
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1439386u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "QueryThrottlingMonitor::Cleanup");
		}
		DateTime now = DateTime.Now;
		TimeSpan threshold = default(TimeSpan);
		ref TimeSpan reference = ref threshold;
		reference = new TimeSpan(0, m_monitorRetainIntervalMinutes, 0);
		List<DateTime> entriesToRemove = new List<DateTime>();
		AccessMonitorValues(delegate(Dictionary<DateTime, MonitorValue> monitorValues)
		{
			foreach (DateTime key in monitorValues.Keys)
			{
				if (key < now.Subtract(threshold))
				{
					if (m_monitorRetainIntervalMinutes == 0)
					{
						if (m_monitorValues[key].NumValues == 0)
						{
							entriesToRemove.Add(key);
						}
					}
					else
					{
						entriesToRemove.Add(key);
					}
				}
			}
			foreach (DateTime item in entriesToRemove)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
				{
					ULS.SendTraceTag(1439387u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "Removing key {0} from monitor values", item.ToString());
				}
				monitorValues.Remove(item);
			}
		});
	}

	public int NumValues()
	{
		int totalNumValues = 0;
		AccessMonitorValues(delegate(Dictionary<DateTime, MonitorValue> monitorValues)
		{
			foreach (MonitorValue value in monitorValues.Values)
			{
				totalNumValues += value.NumValues;
			}
		});
		return totalNumValues;
	}

	internal void AddValue(DateTime time, float value, int numValues = 1)
	{
		DateTime t = GetDateKey(time);
		MonitorValue monitorValue = null;
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1439388u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "QueryThrottlingMonitor::AddValue Adding value for \"{0}\"={1}", time.ToString(), value);
		}
		AccessMonitorValues(delegate(Dictionary<DateTime, MonitorValue> monitorValues)
		{
			if (!monitorValues.TryGetValue(t, out monitorValue))
			{
				monitorValue = new MonitorValue();
				monitorValues.Add(t, monitorValue);
			}
			monitorValue.Sum += value;
			monitorValue.NumValues += numValues;
		});
	}

	internal void RemoveValue(DateTime time, float value, int numValues = 1)
	{
		DateTime t = GetDateKey(time);
		MonitorValue monitorValue = null;
		if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1439389u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "QueryThrottlingMonitor::RemoveValue Removing value for {0}={1}", time.ToString(), value);
		}
		AccessMonitorValues(delegate(Dictionary<DateTime, MonitorValue> monitorValues)
		{
			if (monitorValues.TryGetValue(t, out monitorValue) && monitorValue.Sum >= (double)value)
			{
				monitorValue.Sum -= value;
				monitorValue.NumValues -= numValues;
			}
			else if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(1439390u, ULSCat.msoulscat_SEARCH_QueryThrottling, ULSTraceLevel.VerboseEx, "Not removing value for {0}, date not found in monitor", time.ToString());
			}
		});
	}

	protected void AccessMonitorValues(MonitorValuesDelegate monitorValuesDelegate)
	{
		lock (m_monitorLock)
		{
			monitorValuesDelegate(m_monitorValues);
		}
	}

	private double CalculateAverage(double sum, int numValues)
	{
		return sum / (double)numValues;
	}

	private double CalculateSum(double sum, int numValues)
	{
		return sum;
	}

	private DateTime GetDateKey(DateTime time)
	{
		return new DateTime(time.Year, time.Month, time.Day, time.Hour, time.Minute, 0);
	}
}
