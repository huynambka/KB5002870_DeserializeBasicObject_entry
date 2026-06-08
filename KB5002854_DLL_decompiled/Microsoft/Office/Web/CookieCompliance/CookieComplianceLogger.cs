using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.CookieCompliance.NetStd.Monitor;
using Microsoft.CookieCompliance.NetStd.Monitor.Model;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.Web.CookieCompliance;

internal class CookieComplianceLogger : ICookieConsentLogger
{
	private readonly ICookieComplianceSettings _settings;

	public static CookieComplianceLogger Instance { get; } = new CookieComplianceLogger(CookieComplianceBrsSettings.Instance);

	private CookieComplianceLogger(ICookieComplianceSettings settings)
	{
		_settings = settings;
	}

	public void LogError(string message, Exception ex = null)
	{
		if (!(ex is CultureNotFoundException ce))
		{
			ExceptionReporting.ReportExceptionTag(24753232u, (LogCategory)901, ex, message);
		}
		else
		{
			CultureNotFoundLoggingThrottler.LogCultureNotFoundException("ICookieConsentLogger", ce);
		}
	}

	public void LogWarning(string message)
	{
		Log.TraceTag(24753233u, (LogCategory)901, Log.Level.Warning, message);
	}

	public void LogInformation(string message)
	{
		if (_settings.AdditionalLoggingIsEnabled)
		{
			Log.TraceTag(24753234u, (LogCategory)901, Log.Level.Verbose, message);
		}
	}

	public void LogVerbose(string message)
	{
		if (_settings.AdditionalLoggingIsEnabled)
		{
			Log.TraceTag(24753235u, (LogCategory)901, Log.Level.Verbose, message);
		}
	}

	public void LogRefreshConsentSettingsEvent(RefreshConsentSettingsEventData eventData)
	{
		string traceMessage = DataMiningLoggingUtils.FormatValues("CookieComplianceLogger: LogRefreshConsentSettingsEvent.", new Dictionary<string, object>
		{
			{ "ActivityId", eventData.ActivityId },
			{
				"Error",
				eventData.Error ?? "(null)"
			},
			{ "LatencyMs", eventData.LatencyMs },
			{ "ProtocolStatusCode", eventData.ProtocolStatusCode }
		});
		Log.TraceTag(24753236u, (LogCategory)901, Log.Level.Info, traceMessage);
	}
}
