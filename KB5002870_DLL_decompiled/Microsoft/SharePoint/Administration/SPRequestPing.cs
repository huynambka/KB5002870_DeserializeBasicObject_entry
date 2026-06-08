using System;
using System.Security;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities.Sql;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

internal static class SPRequestPing
{
	internal const string PingMethod = "SPPING";

	private static string s_TimeAvailableRegistryKey = SPConstants.SharePointConfigurationKeyName + "\\WSS";

	private static DateTime s_LastWarmupTime = DateTime.MinValue;

	private static bool s_StartupTimeStarted = false;

	private static DateTime s_StartupTime = DateTime.MaxValue;

	internal static bool IsPingRequest(HttpRequest request)
	{
		return string.Equals(request.HttpMethod, "SPPING", StringComparison.OrdinalIgnoreCase);
	}

	internal static void DoPingWork(HttpContext context)
	{
		if (context == null || context.Request == null)
		{
			return;
		}
		SPSqlSchema schemaLatest = SPSqlSchema.SchemaLatest;
		if (bool.TrueString.Equals(context.Request.Headers["X-CircuitBreaker"]))
		{
			ULS.SendTraceTag(6612551u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Request is from circuit breaker, will write a list of servers to registry.");
			try
			{
				WriteServersToRegistry();
				ULS.SendTraceTag(6612552u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Finished writing a list of servers to registry.");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(34748382u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Writing a list of servers to registry failed with exception : {0}", ex);
				throw;
			}
		}
		if (schemaLatest != null)
		{
			ULS.SendTraceTag(1914882u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "Schema data contains Table Count: '{0}', Stored Procedure Count:'{1}'", schemaLatest.StoredProcedures.Count, schemaLatest.Tables.Count);
		}
	}

	internal static int GetPingReturnCode(SPWebApplication webApp)
	{
		int num = 200;
		if (!s_StartupTimeStarted)
		{
			s_StartupTimeStarted = true;
			s_StartupTime = DateTime.Now;
		}
		TimeSpan timeSpan = DateTime.Now - s_StartupTime;
		try
		{
			double result = 0.0;
			DateTime result2 = DateTime.MinValue;
			string pingTimeAvailable = webApp.PingTimeAvailable;
			string s = webApp.PingProcessDelay.ToString();
			if (!DateTime.TryParse(pingTimeAvailable, out result2))
			{
				result2 = DateTime.MinValue;
			}
			if (!double.TryParse(s, out result))
			{
				result = 0.0;
			}
			if (timeSpan.TotalMilliseconds < result)
			{
				ULS.SendTraceTag(1914883u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "Ping failed because application pool has only been up for '{0}'/'{1}' ms", timeSpan.TotalMilliseconds, result);
				num = 519;
			}
			if (DateTime.Now < result2)
			{
				ULS.SendTraceTag(3547682u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "Ping failed because the time to availability flag in registry is '{0}' and current time is '{1}'", result2, DateTime.Now);
				num = 520;
			}
		}
		catch
		{
		}
		ULS.SendTraceTag(6612553u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Checking if RM is enalbed. Return 503 if RM is not initialized yet.");
		if (webApp != null && HttpContext.Current != null && webApp.RequestManagementSettings != null && webApp.RequestManagementSettings.IsRequestManagementEnabledForRequest(HttpContext.Current.Request) && !webApp.RequestManagementSettings.IsInitialized)
		{
			ULS.SendTraceTag(2229781u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "Ping failed because Request Management is enabled and not Initialized yet");
			num = 503;
		}
		ULS.SendTraceTag(6612554u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Finished checking RM status, return code will be {0}.", num);
		return num;
	}

	private static void WriteServersToRegistry()
	{
		SPFarm local = SPFarm.Local;
		if (!(local != null))
		{
			return;
		}
		SPServerCollection servers = local.Servers;
		if (servers == null)
		{
			return;
		}
		int count = servers.Count;
		string[] array = new string[count];
		int num = 0;
		foreach (SPServer item in servers)
		{
			array[num++] = item.Address;
		}
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("Software\\Microsoft\\SharePointGrid\\NlbMonitoring");
			registryKey.SetValue("ServerList", array, RegistryValueKind.MultiString);
			registryKey.Close();
		}
		catch (SecurityException ex)
		{
			ULS.SendTraceTag(2229788u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Failed to update server names in registry due to insufficient permission, circuit breaker is potentially broken. {0}", ex.Message);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(3527387u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Failed to update server names in registry, circuit breaker is potentially broken. {0}", ex2.Message);
		}
	}
}
