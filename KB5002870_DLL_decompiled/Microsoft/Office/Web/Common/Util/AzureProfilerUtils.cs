using System;
using System.Threading;

namespace Microsoft.Office.Web.Common.Util;

public class AzureProfilerUtils
{
	private class PeakHourCollectionState
	{
		public DateTime LastExecutionTime { get; set; } = DateTime.MinValue;

		public bool IsTheSecondCollectionDuringPeakHour { get; set; }
	}

	private const string PeakHourCollectionFuseName = "Global\\TestPass-Fuse";

	private static readonly Random _peakHourCollectionShiftGenerator = new Random();

	private static readonly object _peakHourCollectionTimerLock = new object();

	private static Timer _peakHourCollectionTimer;

	public static void InitializePeakHourCollectionTimer()
	{
		try
		{
			lock (_peakHourCollectionTimerLock)
			{
				if (_peakHourCollectionTimer == null)
				{
					Log.TraceTag(37332807u, (LogCategory)385, Log.Level.Info, "AzureProfilerUtils: Initializing PeakHourCollectionTimer.");
					_peakHourCollectionTimer = new Timer(delegate(object s)
					{
						TriggerPeakHourCollection((PeakHourCollectionState)s);
					}, new PeakHourCollectionState(), -1, -1);
					ScheduleNextPeakHourCollectionTimerExecution(isTheSecondCollectionDuringPeakHour: false);
				}
			}
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			Log.TraceTag(37332808u, (LogCategory)385, Log.Level.Error, "AzureProfilerUtils: exception when intializing PeakHourCollectionTimer. [ExceptionType:{0}] [Exception:{0}]", ex.GetType(), ex);
		}
	}

	private static void TriggerPeakHourCollection(PeakHourCollectionState state)
	{
		using (new CorrelationStarter(Guid.NewGuid()))
		{
			try
			{
				lock (_peakHourCollectionTimerLock)
				{
					if (state.LastExecutionTime.AddMinutes(5.0) > DateTime.UtcNow)
					{
						Log.TraceTag(37332809u, (LogCategory)385, Log.Level.Warning, "AzureProfilerUtils: TriggerPeakHourCollection called again within 5 minutes of previous execution.");
						return;
					}
					if (EventWaitHandle.TryOpenExisting("Global\\TestPass-Fuse", out var result))
					{
						using (result)
						{
							result.Set();
							Log.TraceTag(37332810u, (LogCategory)385, Log.Level.Info, "AzureProfilerUtils: Triggered Global\\TestPass-Fuse WaitHandle.");
						}
					}
					else
					{
						Log.TraceTag(37332811u, (LogCategory)385, Log.Level.Warning, "AzureProfilerUtils: Failed to open Global\\TestPass-Fuse WaitHandle.");
					}
					state.IsTheSecondCollectionDuringPeakHour = !state.IsTheSecondCollectionDuringPeakHour;
					ScheduleNextPeakHourCollectionTimerExecution(state.IsTheSecondCollectionDuringPeakHour);
					state.LastExecutionTime = DateTime.UtcNow;
				}
			}
			catch (Exception ex)
			{
				if (ExceptionUtils.IsFatalException(ex))
				{
					throw;
				}
				Log.TraceTag(37332812u, (LogCategory)385, Log.Level.Error, "AzureProfilerUtils: exception in TriggerPeakHourCollection. [ExceptionType:{0}] [Exception:{0}]", ex.GetType(), ex);
			}
		}
	}

	private static void ScheduleNextPeakHourCollectionTimerExecution(bool isTheSecondCollectionDuringPeakHour)
	{
		if (Config.GetClusterSpecificValueWithFallback("AzureProfilerPeakHourCollectionIsEnabled", defaultValue: false))
		{
			int clusterSpecificValueWithFallback = Config.GetClusterSpecificValueWithFallback("AzureProfilerPeakHourCollectionHour", 0);
			int shift = _peakHourCollectionShiftGenerator.Next(5, 26);
			TimeSpan timeTillNextPeakHourCollectionTimerExecution = GetTimeTillNextPeakHourCollectionTimerExecution(isTheSecondCollectionDuringPeakHour, clusterSpecificValueWithFallback, shift, DateTime.UtcNow);
			_peakHourCollectionTimer.Change(timeTillNextPeakHourCollectionTimerExecution, Timeout.InfiniteTimeSpan);
			Log.TraceTag(37332813u, (LogCategory)385, Log.Level.Info, "AzureProfilerUtils: Scheduling next TriggerPeakHourCollection execution in " + timeTillNextPeakHourCollectionTimerExecution.TotalMinutes + " minutes, at " + (DateTime.UtcNow + timeTillNextPeakHourCollectionTimerExecution).ToString("u"));
		}
	}

	internal static TimeSpan GetTimeTillNextPeakHourCollectionTimerExecution(bool isTheSecondCollectionDuringPeakHour, int peakHour, int shift, DateTime currentTimeUtc)
	{
		DateTime dateTime2;
		if (!isTheSecondCollectionDuringPeakHour)
		{
			DateTime dateTime = currentTimeUtc.Date.AddHours(peakHour);
			if (dateTime < currentTimeUtc)
			{
				dateTime = dateTime.AddDays(1.0);
			}
			dateTime2 = dateTime.AddMinutes(shift);
		}
		else
		{
			dateTime2 = currentTimeUtc.AddMinutes(30.0);
		}
		return dateTime2 - currentTimeUtc;
	}
}
