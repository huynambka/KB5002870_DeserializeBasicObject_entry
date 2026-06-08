using System;
using Microsoft.Office.ServiceInfrastructure.Runtime.Settings;

namespace Microsoft.Office.Web.Common;

internal class WatchdogCallbackRegistration
{
	private const HealthStatus DefaultWorstHealthStatusToEverReport = HealthStatus.Error;

	private readonly string _worstHealthResultToReportSettingName;

	private readonly IOsiSetting<string> _worstHealthResultToReportSetting;

	internal OfficeServiceType AgentType { get; private set; }

	internal WatchdogHelper.CheckServiceInstance Callback { get; private set; }

	internal string ShouldRunSettingName { get; private set; }

	internal WatchdogCallbackRegistration(OfficeServiceType agentType, WatchdogHelper.CheckServiceInstance callback, string worstHealthResultToReportSettingName, string shouldRunSettingName)
	{
		AgentType = agentType;
		Callback = callback;
		_worstHealthResultToReportSettingName = worstHealthResultToReportSettingName;
		_worstHealthResultToReportSetting = null;
		ShouldRunSettingName = shouldRunSettingName;
	}

	internal WatchdogCallbackRegistration(OfficeServiceType agentType, WatchdogHelper.CheckServiceInstance callback, IOsiSetting<string> worstHealthResultToReportSetting, string shouldRunSettingName)
	{
		AgentType = agentType;
		Callback = callback;
		_worstHealthResultToReportSetting = worstHealthResultToReportSetting;
		_worstHealthResultToReportSettingName = null;
		ShouldRunSettingName = shouldRunSettingName;
	}

	internal HealthStatus GetWorstHealthStatusToReport()
	{
		string value;
		if (_worstHealthResultToReportSetting != null)
		{
			value = _worstHealthResultToReportSetting.CurrentValue;
		}
		else if (!Config.TryGetValue<string>(_worstHealthResultToReportSettingName, out value))
		{
			Log.TraceTag(5623896u, (LogCategory)392, Log.Level.Info, "Could not read worst health status setting (\"{0}\") from configuration store, using default of {1}", _worstHealthResultToReportSettingName, HealthStatus.Error);
			return HealthStatus.Error;
		}
		if (!Enum.TryParse<HealthStatus>(value, ignoreCase: true, out var result))
		{
			Log.TraceTag(5623897u, (LogCategory)392, Log.Level.Warning, "Worst health status setting (\"{0}\") value (\"{1}\") is not a valid HealthStatus, using default of {2}", _worstHealthResultToReportSettingName, value, HealthStatus.Error);
			return HealthStatus.Error;
		}
		Log.TraceTag(5623898u, (LogCategory)392, Log.Level.Info, "Read worst health status setting (\"{0}\") from configuration store, value = {1}", (_worstHealthResultToReportSettingName != null) ? _worstHealthResultToReportSettingName : _worstHealthResultToReportSetting.BrsName, value);
		return result;
	}
}
