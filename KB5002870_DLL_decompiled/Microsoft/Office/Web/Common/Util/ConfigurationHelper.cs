using System;
using Microsoft.Win32;

namespace Microsoft.Office.Web.Common.Util;

public static class ConfigurationHelper
{
	public static void DoServiceLevelConfiguration()
	{
		ConfigureUlsSettings();
	}

	private static void ConfigureUlsSettings()
	{
		ConfigureUlsVersionSettings();
		ConfigureUlsWacSessionIdRetentionSettings();
	}

	private static void ConfigureUlsVersionSettings()
	{
		bool clusterSpecificValueWithFallback = Config.GetClusterSpecificValueWithFallback("UlsEventSourceConfigurationEnabled", defaultValue: false);
		Log.TraceTag(22872797u, (LogCategory)389, Log.Level.Info, string.Format("ULS_Config: Configuring machine to use {0} ULS stack", clusterSpecificValueWithFallback ? "managed" : "native"));
		try
		{
			int num = (clusterSpecificValueWithFallback ? 1 : 0);
			Registry.SetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Osi", "LoggingEventSourceEnabled", num, RegistryValueKind.DWord);
			Log.TraceTag(22872798u, (LogCategory)389, Log.Level.Info, $"ULS_Config: Successfully set the registry setting LoggingEventSourceEnabled={num}");
		}
		catch (Exception ex)
		{
			Log.TraceTag(22807443u, (LogCategory)389, Log.Level.Error, $"ULS_Config: Failed to set registry value controlling the UlsStack version with error : \n{ex}");
			if (ex.IsFatal())
			{
				throw;
			}
		}
	}

	private static void ConfigureUlsWacSessionIdRetentionSettings()
	{
		try
		{
			Registry.SetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Osi", "UlsSessionExtractionCacheRetentionInMinutes", 60, RegistryValueKind.DWord);
			Log.TraceTag(37028865u, (LogCategory)389, Log.Level.Info, $"ULS_Config: Successfully set the registry setting UlsSessionExtractionCacheRetentionInMinutes={60}");
		}
		catch (Exception ex)
		{
			Log.TraceTag(37028866u, (LogCategory)389, Log.Level.Error, $"ULS_Config: Failed to set registry value controlling WacSessionId retention policy with error : \n{ex}");
			if (ex.IsFatal())
			{
				throw;
			}
		}
	}
}
