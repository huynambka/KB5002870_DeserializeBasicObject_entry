using System;
using System.Web;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public class ArrUtility
{
	private const string ArrFirstTimeThroughContextItemParamName = "ArrFirstTimeThrough";

	public const string LoopbackHeaderName = "X-OfficeArrLoopBack";

	private static bool _isArrRunningOnCurrentMachine;

	private static readonly MinimumIntervalTimer _isArrRunningOnCurrentMachineRefreshTimer;

	static ArrUtility()
	{
		_isArrRunningOnCurrentMachineRefreshTimer = new MinimumIntervalTimer(Config.GetValue("IsCurrentMachineRunningArrInSetupArrFirstTimeThroughRefreshIntervalInMs", 300000));
		UpdateIsArrRunningOnCurrentMachineIfNeeded();
	}

	private static void SetupArrFirstTimeThrough(HttpContextBase context)
	{
		if (!Config.GetValue("FrontDoorConfigUpdateIsEnabled", defaultValue: false))
		{
			context.Items["ArrFirstTimeThrough"] = "not enabled";
			return;
		}
		string text = context.Request.Headers["X-OfficeArrLoopBack"];
		Log.TraceTag(6419484u, (LogCategory)686, Log.Level.Verbose, "{0} header value: [{1}]", "X-OfficeArrLoopBack", text);
		bool flag = false;
		if (string.IsNullOrEmpty(text))
		{
			if (Config.GetValue("CacheIsCurrentMachineRunningArrInSetupArrFirstTimeThrough", defaultValue: false))
			{
				UpdateIsArrRunningOnCurrentMachineIfNeeded();
				flag = _isArrRunningOnCurrentMachine;
			}
			else
			{
				flag = IsCurrentMachineRunningArr();
				Log.TraceTag(6419485u, (LogCategory)686, Log.Level.Verbose, "Is this machine is running arr: [{0}]", flag);
			}
		}
		context.Items["ArrFirstTimeThrough"] = (flag ? "first time" : "second time");
	}

	private static void UpdateIsArrRunningOnCurrentMachineIfNeeded()
	{
		if (_isArrRunningOnCurrentMachineRefreshTimer.CheckAndRefresh())
		{
			Log.TraceTag(36266825u, (LogCategory)686, Log.Level.Verbose, "UpdateIsArrRunningOnCurrentMachineIfNeeded: refreshing _isArrMachineRunningOnCurrentMachine based on data from ServiceInstanceFinder.");
			_isArrRunningOnCurrentMachine = IsCurrentMachineRunningArr();
			Log.TraceTag(36266826u, (LogCategory)686, Log.Level.Verbose, "UpdateIsArrRunningOnCurrentMachineIfNeeded: Is this machine is running arr: [{0}]", _isArrRunningOnCurrentMachine);
		}
	}

	private static bool IsCurrentMachineRunningArr()
	{
		return ServiceInstanceFinder.GetLocalAgentInstance(OfficeServiceType.ArrConfigurator) != null;
	}

	public static bool IsArrFirstTimeThrough(HttpContext context)
	{
		return IsArrFirstTimeThrough(new HttpContextWrapper(context));
	}

	public static bool IsArrFirstTimeThrough(HttpContextBase context)
	{
		if (context == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(context.Items["ArrFirstTimeThrough"] as string))
		{
			SetupArrFirstTimeThrough(context);
		}
		return string.Equals(context.Items["ArrFirstTimeThrough"] as string, "first time", StringComparison.OrdinalIgnoreCase);
	}
}
