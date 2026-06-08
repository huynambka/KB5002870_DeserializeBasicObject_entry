using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Office.Web.AvailabilityManager;

namespace Microsoft.Office.Web.Common.Telemetry;

public class AvailabilityEntityDataRecorder : IEntityDataRecorder
{
	private IAvailabilityMonitorSettings _settings;

	private Func<string, AvailabilityLevel, string, TimeSpan, Task<AvailabilityLevelResponse>> AvailabilityManagerClientReportingDelegate;

	public static IEntityDataRecorder CreateInstance(IAvailabilityMonitorSettings settings, Func<string, AvailabilityLevel, string, TimeSpan, Task<AvailabilityLevelResponse>> availabilityManagerClientReportingDelegate)
	{
		if (settings == null)
		{
			throw new ArgumentNullException("settings");
		}
		if (availabilityManagerClientReportingDelegate == null)
		{
			throw new ArgumentNullException("availabilityManagerClientReportingDelegate");
		}
		return new AvailabilityEntityDataRecorder(settings, availabilityManagerClientReportingDelegate);
	}

	internal AvailabilityEntityDataRecorder(IAvailabilityMonitorSettings settings, Func<string, AvailabilityLevel, string, TimeSpan, Task<AvailabilityLevelResponse>> availabilityManagerClientReportingDelegate)
	{
		_settings = settings;
		AvailabilityManagerClientReportingDelegate = availabilityManagerClientReportingDelegate;
	}

	public void Record(IEntityData data)
	{
		Log.TraceTag(37536961u, (LogCategory)913, Log.Level.Verbose, $"Recording availability for instance {data.EntityId}");
		foreach (IEntityMetric value in data.Metrics.Values)
		{
			RecordMetricData(new QosSessionData(value.Name, value.Type, value.GetValueAndReset()));
		}
	}

	internal void RecordMetricData(QosSessionData metricData)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected O, but got Unknown
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		Log.TraceTag(37536962u, (LogCategory)913, Log.Level.Verbose, $"Entering RecordDataPoint for data point {metricData.Name}.");
		if (!_settings.IsRecorderEnabled)
		{
			Log.TraceTag(37536963u, (LogCategory)913, Log.Level.Info, $"Availability recorder is disabled and will skip data analysis for data point {metricData.Name}.");
			return;
		}
		Dictionary<string, string> value = Config.GetValue<Dictionary<string, string>>(metricData.Name, null);
		if (value == null)
		{
			Log.TraceTag(37536964u, (LogCategory)913, Log.Level.Warning, $"Availability recorder couldn't find availability thresholds for data point {metricData.Name}.");
			return;
		}
		AvailabilityLevel val = (AvailabilityLevel)0;
		try
		{
			val = GetAvailabilityLevel(metricData, value);
		}
		catch (ArgumentException arg)
		{
			Log.TraceTag(37536965u, (LogCategory)913, Log.Level.Warning, $"Availability recorder encountered an error while analysing data point {metricData.Name}. Check the corresponding farm configuration value. {arg}");
			return;
		}
		catch (InvalidCastException)
		{
			Log.TraceTag(37536966u, (LogCategory)913, Log.Level.Warning, $"Availability recorder cannot analyse data point {metricData.Name} because it is not yielding a numeric value.");
			return;
		}
		catch (Exception arg2)
		{
			Log.TraceTag(37536967u, (LogCategory)913, Log.Level.Error, $"Availability recorder encountered an exception while analysing data point {metricData.Name} : {arg2}");
			return;
		}
		AvailabilityLevelRecord val2 = new AvailabilityLevelRecord(metricData.Name, val, DataMiningLoggingUtils.FormatValues(GetType().Name, new Dictionary<string, object>
		{
			{ "Metric", metricData.Name },
			{ "Value", metricData.Value }
		}), TimeSpan.FromSeconds(_settings.ReportingIntervalSeconds));
		Log.TraceTag(37536968u, (LogCategory)913, Log.Level.Info, DataMiningLoggingUtils.FormatValues("Reporting availability level", new Dictionary<string, object>
		{
			{ "ObservationId", val2.ObservationId },
			{ "AvailabilityLevel", val2.Availability },
			{ "Metric", metricData.Name },
			{ "TimeToLive", val2.TimeToLive }
		}));
		AvailabilityManagerClientReportingDelegate(val2.ObservationId, val2.Availability, val2.Details, val2.TimeToLive);
	}

	internal static AvailabilityLevel GetAvailabilityLevel(QosSessionData metricData, Dictionary<string, string> configurableLimits)
	{
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		double datapointValue = Convert.ToDouble(metricData.Value);
		if (configurableLimits == null)
		{
			throw new ArgumentException("No configurable availability limits were passed in.", "configurableLimits");
		}
		List<double> list = configurableLimits.Select((KeyValuePair<string, string> kvp) => double.Parse(kvp.Value)).ToList();
		list.Sort();
		if (!list.Any((double val) => datapointValue >= val))
		{
			return (AvailabilityLevel)0;
		}
		double limit = list.Last((double val) => datapointValue >= val);
		string key = configurableLimits.FirstOrDefault((KeyValuePair<string, string> kvp) => double.Parse(kvp.Value) == limit).Key;
		if (key == null)
		{
			throw new ArgumentException($"Cannot find an availability limit in the config values for {metricData.Name} corresponding to the data point value {datapointValue}", "configurableLimits");
		}
		return (AvailabilityLevel)Enum.Parse(typeof(AvailabilityLevel), key, ignoreCase: true);
	}
}
