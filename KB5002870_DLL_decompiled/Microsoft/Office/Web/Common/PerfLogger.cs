using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Web.Common;

public class PerfLogger
{
	public static void TraceOperation(Log.Level level, string operation, bool isSuccessful, string rootOperation, DateTime startTime, long elapsedMilliseconds, long size = 0L, string extraInfo = null)
	{
		DateTime dateTime = startTime.ToUniversalTime();
		Log.TraceTag(3463136u, (LogCategory)804, level, "Setting Completion: [Operation:{0}] [CompletedSuccessfully:{1}] [RootOperation:{2}] [StartTime:{3}] [DurationInMilliseconds:{4}] [SizeInBytes:{5}] [ExtraInfo:{6}]", operation, isSuccessful, rootOperation, dateTime.ToString("MM\\/dd\\/yyyy HH\\:mm\\:ss.fff", CultureInfo.InvariantCulture), elapsedMilliseconds, size, extraInfo);
	}

	public static void TraceOperationWithThreshold(Log.Level level, string operation, bool isSuccessful, string rootOperation, DateTime startTime, long elapsedMilliseconds, long threshold, long size = 0L, string extraInfo = null)
	{
		DateTime dateTime = startTime.ToUniversalTime();
		bool flag = elapsedMilliseconds > threshold;
		PerfCounter.Increment(WacPerfCounters.PerfOperationWithThreshold, operation);
		Dictionary<string, object> fields = new Dictionary<string, object>
		{
			{ "Operation", operation },
			{ "CompletedSuccessfully", isSuccessful },
			{
				"RootOperation",
				rootOperation ?? ""
			},
			{
				"StartTime",
				dateTime.ToString("MM\\/dd\\/yyyy HH\\:mm\\:ss.fff", CultureInfo.InvariantCulture)
			},
			{ "DurationInMilliseconds", elapsedMilliseconds },
			{ "Threshold", threshold },
			{ "ThresholdExceeded", flag },
			{ "SizeInBytes", size },
			{
				"ExtraInfo",
				extraInfo ?? ""
			}
		};
		Log.TraceTag(7454985u, (LogCategory)804, (!flag) ? Log.Level.Verbose : level, DataMiningLoggingUtils.FormatValues("Setting Completion", fields));
	}
}
