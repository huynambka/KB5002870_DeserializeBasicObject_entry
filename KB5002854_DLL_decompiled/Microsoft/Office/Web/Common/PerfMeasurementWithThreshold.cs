namespace Microsoft.Office.Web.Common;

public class PerfMeasurementWithThreshold : OperationPerfMeasurement
{
	private const long LogAllAsPartOperationThreshold = -1L;

	public long Threshold { get; private set; }

	public unsafe PerfMeasurementWithThreshold(PerfMeasurementId id, long threshold, bool isSuccessfulDefault = true, string rootOperation = null)
		: this(((object)(*(PerfMeasurementId*)(&id))/*cast due to .constrained prefix*/).ToString(), threshold, isSuccessfulDefault, rootOperation)
	{
	}

	public PerfMeasurementWithThreshold(string operation, long threshold, bool isSuccessfulDefault = true, string rootOperation = null)
		: base(operation, isSuccessfulDefault, rootOperation)
	{
		Threshold = threshold;
	}

	public PerfMeasurementWithThreshold(string operation, string thresholdSettingName, long defaultThreshold, bool isSuccessfulDefault = true, string rootOperation = null)
		: this(operation, Config.GetValue(thresholdSettingName, defaultThreshold), isSuccessfulDefault, rootOperation)
	{
	}

	public unsafe PerfMeasurementWithThreshold(PerfMeasurementId id, string thresholdSettingName, long defaultThreshold, bool isSuccessfulDefault = true, string rootOperation = null)
		: this(((object)(*(PerfMeasurementId*)(&id))/*cast due to .constrained prefix*/).ToString(), thresholdSettingName, defaultThreshold, isSuccessfulDefault, rootOperation)
	{
	}

	public override void LogToUlsInternal()
	{
		if (Threshold == -1)
		{
			base.LogToUlsInternal();
		}
		else
		{
			PerfLogger.TraceOperationWithThreshold(Log.Level.Info, _operation, !_hasError && base.IsSuccessful, _rootOperation, _startTime, _stopwatch.ElapsedMilliseconds, Threshold, base.Size, base.ExtraLogInfo);
		}
	}
}
