using System;
using System.Threading;

namespace Microsoft.Office.Web.Common.Util;

public static class BehaviorInjectionUtils
{
	private static readonly Random Rnd = new Random();

	public static void InjectSleep(string sleepRateSettingName, string sleepTimeSettingName, TimeType timeType)
	{
		if (ShouldInject(sleepRateSettingName, "InjectSleep"))
		{
			TimeSpan timeSpanFromTime = GetTimeSpanFromTime(Math.Max(Config.GetValue(sleepTimeSettingName, 0), 0), timeType, sleepRateSettingName);
			Log.TraceTag(5886663u, (LogCategory)484, Log.Level.Info, "BehaviorInjectionUtils.InjectSleep: Injecting sleep of {0} for [setting: {1}]", timeSpanFromTime, sleepTimeSettingName);
			Thread.Sleep(timeSpanFromTime);
		}
	}

	public static void InjectException(string exceptionRateSettingName, Action specializedException = null)
	{
		if (!ShouldInject(exceptionRateSettingName, "InjectException"))
		{
			return;
		}
		Log.TraceTag(5886664u, (LogCategory)484, Log.Level.Info, "BehaviorInjectionUtils.{0}: Injecting exception for [setting: {1}]", "InjectException", exceptionRateSettingName);
		specializedException?.Invoke();
		throw new Exception("BehaviorInjectionUtils.InjectException");
	}

	private static bool ShouldInject(string rateSettingName, string injectionName)
	{
		int value = Config.GetValue(rateSettingName, -1);
		if (value <= 0)
		{
			return false;
		}
		int num;
		lock (Rnd)
		{
			num = Rnd.Next(100);
		}
		if (num >= value)
		{
			Log.TraceTag(5886665u, (LogCategory)484, Log.Level.Info, "BehaviorInjectionUtils.{0}: Not injecting exception for [setting: {1}]", injectionName, rateSettingName);
			return false;
		}
		return true;
	}

	private static TimeSpan GetTimeSpanFromTime(int time, TimeType timeType, string logSettingName)
	{
		switch (timeType)
		{
		case TimeType.Milliseconds:
			return TimeSpan.FromMilliseconds(time);
		case TimeType.Seconds:
			return TimeSpan.FromSeconds(time);
		case TimeType.Minutes:
			return TimeSpan.FromMinutes(time);
		case TimeType.Hours:
			return TimeSpan.FromHours(time);
		case TimeType.Days:
			return TimeSpan.FromDays(time);
		default:
			Log.TraceTag(5886666u, (LogCategory)484, Log.Level.Error, "BehaviorInjection.GetTimeSpanFromTime: Unrecognized [timeType: {0}] used for [sleepSettingTime: {1}] returning TimeSpan.Zero instead of using returned [time: {2}].", timeType, logSettingName, time);
			return TimeSpan.Zero;
		}
	}
}
