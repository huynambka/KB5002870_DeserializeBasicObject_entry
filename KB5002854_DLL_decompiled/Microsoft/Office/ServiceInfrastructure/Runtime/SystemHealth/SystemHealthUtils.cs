using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.Script.Serialization;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.SystemHealth;

public static class SystemHealthUtils
{
	public static bool TryParseActivityDataPoint(string message, out ActivityDataPoint activityDataPoint)
	{
		try
		{
			Dictionary<string, string> serializedDataPoint = new JavaScriptSerializer().Deserialize<Dictionary<string, string>>(message);
			activityDataPoint = new ActivityDataPoint(serializedDataPoint);
		}
		catch (Exception ex)
		{
			Log.TraceTag(4539520u, (LogCategory)392, Log.Level.Error, "TryParseActivityDataPoint caught expection when deserializing message. Ex: {0} message: {1}", ex, message);
			activityDataPoint = null;
			return false;
		}
		return true;
	}

	public static IActivityDataPoint CreateActivityDataPoint(string name, LogCategory logCategory)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return new DisposableActivityDataPoint(CreateActivity(name, Config.BuildVersion, SystemHealthType.Activity, CreateActivityLogger(logCategory)));
	}

	public static IAvailabilityDataPoint CreateAvailabilityDataPoint(string name, LogCategory logCategory)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return new DisposableActivityDataPoint(CreateActivity(name, Config.BuildVersion, SystemHealthType.Availability, CreateAvailabilityLogger(logCategory)));
	}

	internal static IActivityDataPoint CreateActivityDataPoint(string name, string buildVersion, ISystemHealthLogger logger)
	{
		return new DisposableActivityDataPoint(CreateActivity(name, buildVersion, SystemHealthType.Activity, logger));
	}

	public static void MonitorActivity(string name, LogCategory logCategory, Action<IActivity> activityCallback, Action<IActivity, Exception> errorCallback = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		MonitorActivity(name, Config.BuildVersion, CreateActivityLogger(logCategory), activityCallback, errorCallback);
	}

	public static void MonitorActivity(string name, string buildVersion, ISystemHealthLogger healthLogger, Action<IActivity> activityCallback, Action<IActivity, Exception> errorCallback = null)
	{
		IActivity activity = CreateActivity(name, buildVersion, SystemHealthType.Reliability, healthLogger);
		try
		{
			activity.DataPoint.Success = true;
			activityCallback(activity);
		}
		catch (Exception ex)
		{
			activity.DataPoint.Success = false;
			activity.DataPoint.ThrownException = ex;
			errorCallback?.Invoke(activity, ex);
			throw;
		}
		finally
		{
			activity.Complete();
		}
	}

	public static TResult MonitorActivity<TResult>(string name, LogCategory logCategory, Func<IActivity, TResult> activityCallback, Action<IActivity, Exception> errorCallback = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return MonitorActivity(name, Config.BuildVersion, CreateActivityLogger(logCategory), activityCallback, errorCallback);
	}

	public static TResult MonitorActivity<TResult>(string name, string buildVersion, ISystemHealthLogger healthLogger, Func<IActivity, TResult> activityCallback, Action<IActivity, Exception> errorCallback = null)
	{
		TResult result = default(TResult);
		MonitorActivity(name, buildVersion, healthLogger, delegate(IActivity activity)
		{
			result = activityCallback(activity);
		}, errorCallback);
		return result;
	}

	public static void LogActivity(string name, LogCategory logCategory, bool result, DateTime startTime, DateTime endTime, IReadOnlyDictionary<string, string> dataContext = null, string diagnostics = null, SystemHealthDataSource dataSourceKind = SystemHealthDataSource.Passive, int? errorCode = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		using IActivityDataPoint activityDataPoint = CreateActivityDataPoint(name, logCategory);
		activityDataPoint.Success = result;
		activityDataPoint.StartTime = startTime;
		activityDataPoint.EndTime = endTime;
		activityDataPoint.ErrorCode = errorCode;
		activityDataPoint.DataContext = ((dataContext != null) ? new JavaScriptSerializer().Serialize(dataContext) : null);
		activityDataPoint.DataSourceKind = dataSourceKind;
		activityDataPoint.Diagnostics = diagnostics;
	}

	public static void LogEvent(string name, LogCategory logCategory, long value, IReadOnlyDictionary<string, string> dataContext = null, SystemHealthDataSource dataSourceKind = SystemHealthDataSource.Passive)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<string, string> obj = new Dictionary<string, string>
		{
			["Name"] = name,
			["Value"] = Convert.ToString(value, CultureInfo.InvariantCulture),
			["DC"] = new JavaScriptSerializer().Serialize(dataContext),
			["DSK"] = dataSourceKind.ToString()
		};
		Log.TraceTag(20842562u, logCategory, Log.Level.Info, new JavaScriptSerializer().Serialize(obj));
	}

	internal static ISystemHealthLogger CreateActivityLogger(LogCategory logCategory)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new OsiSystemHealthActivityLogger(logCategory);
	}

	internal static ISystemHealthLogger CreateAvailabilityLogger(LogCategory logCategory)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return new OsiSystemHealthAvailabilityLogger(logCategory);
	}

	internal static IActivity CreateActivity(string name, string buildVersion, SystemHealthType systemHealthType, ISystemHealthLogger healthLogger)
	{
		return new Activity(new ActivityDataPoint(name, buildVersion, systemHealthType), healthLogger);
	}
}
