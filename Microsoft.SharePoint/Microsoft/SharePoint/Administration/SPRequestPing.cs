using System;
using System.Security;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities.Sql;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200099C RID: 2460
	internal static class SPRequestPing
	{
		// Token: 0x060065D8 RID: 26072 RVA: 0x003012F8 File Offset: 0x002FF4F8
		internal static bool IsPingRequest(HttpRequest request)
		{
			return string.Equals(request.HttpMethod, "SPPING", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x060065D9 RID: 26073 RVA: 0x00301318 File Offset: 0x002FF518
		internal static void DoPingWork(HttpContext context)
		{
			if (context != null && context.Request != null)
			{
				SPSqlSchema schemaLatest = SPSqlSchema.SchemaLatest;
				if (bool.TrueString.Equals(context.Request.Headers["X-CircuitBreaker"]))
				{
					ULS.SendTraceTag(6612551U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Request is from circuit breaker, will write a list of servers to registry.");
					try
					{
						SPRequestPing.WriteServersToRegistry();
						ULS.SendTraceTag(6612552U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Finished writing a list of servers to registry.");
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(34748382U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Writing a list of servers to registry failed with exception : {0}", new object[] { ex });
						throw;
					}
				}
				if (schemaLatest != null)
				{
					ULS.SendTraceTag(1914882U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "Schema data contains Table Count: '{0}', Stored Procedure Count:'{1}'", new object[]
					{
						schemaLatest.StoredProcedures.Count,
						schemaLatest.Tables.Count
					});
				}
			}
		}

		// Token: 0x060065DA RID: 26074 RVA: 0x00301410 File Offset: 0x002FF610
		internal static int GetPingReturnCode(SPWebApplication webApp)
		{
			int num = 200;
			if (!SPRequestPing.s_StartupTimeStarted)
			{
				SPRequestPing.s_StartupTimeStarted = true;
				SPRequestPing.s_StartupTime = DateTime.Now;
			}
			TimeSpan timeSpan = DateTime.Now - SPRequestPing.s_StartupTime;
			try
			{
				double num2 = 0.0;
				DateTime dateTime = DateTime.MinValue;
				string pingTimeAvailable = webApp.PingTimeAvailable;
				string text = webApp.PingProcessDelay.ToString();
				if (!DateTime.TryParse(pingTimeAvailable, out dateTime))
				{
					dateTime = DateTime.MinValue;
				}
				if (!double.TryParse(text, out num2))
				{
					num2 = 0.0;
				}
				if (timeSpan.TotalMilliseconds < num2)
				{
					ULS.SendTraceTag(1914883U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "Ping failed because application pool has only been up for '{0}'/'{1}' ms", new object[] { timeSpan.TotalMilliseconds, num2 });
					num = 519;
				}
				if (DateTime.Now < dateTime)
				{
					ULS.SendTraceTag(3547682U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "Ping failed because the time to availability flag in registry is '{0}' and current time is '{1}'", new object[]
					{
						dateTime,
						DateTime.Now
					});
					num = 520;
				}
			}
			catch
			{
			}
			ULS.SendTraceTag(6612553U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Checking if RM is enalbed. Return 503 if RM is not initialized yet.");
			if (webApp != null && HttpContext.Current != null && webApp.RequestManagementSettings != null && webApp.RequestManagementSettings.IsRequestManagementEnabledForRequest(HttpContext.Current.Request) && !webApp.RequestManagementSettings.IsInitialized)
			{
				ULS.SendTraceTag(2229781U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "Ping failed because Request Management is enabled and not Initialized yet");
				num = 503;
			}
			ULS.SendTraceTag(6612554U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Finished checking RM status, return code will be {0}.", new object[] { num });
			return num;
		}

		// Token: 0x060065DB RID: 26075 RVA: 0x003015EC File Offset: 0x002FF7EC
		private static void WriteServersToRegistry()
		{
			SPFarm local = SPFarm.Local;
			if (local != null)
			{
				SPServerCollection servers = local.Servers;
				if (servers != null)
				{
					int count = servers.Count;
					string[] array = new string[count];
					int num = 0;
					foreach (SPServer spserver in servers)
					{
						array[num++] = spserver.Address;
					}
					try
					{
						using (RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("Software\\Microsoft\\SharePointGrid\\NlbMonitoring"))
						{
							registryKey.SetValue("ServerList", array, RegistryValueKind.MultiString);
							registryKey.Close();
						}
					}
					catch (SecurityException ex)
					{
						ULS.SendTraceTag(2229788U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Failed to update server names in registry due to insufficient permission, circuit breaker is potentially broken. {0}", new object[] { ex.Message });
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(3527387U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Failed to update server names in registry, circuit breaker is potentially broken. {0}", new object[] { ex2.Message });
					}
				}
			}
		}

		// Token: 0x04003CAA RID: 15530
		internal const string PingMethod = "SPPING";

		// Token: 0x04003CAB RID: 15531
		private static string s_TimeAvailableRegistryKey = SPConstants.SharePointConfigurationKeyName + "\\WSS";

		// Token: 0x04003CAC RID: 15532
		private static DateTime s_LastWarmupTime = DateTime.MinValue;

		// Token: 0x04003CAD RID: 15533
		private static bool s_StartupTimeStarted = false;

		// Token: 0x04003CAE RID: 15534
		private static DateTime s_StartupTime = DateTime.MaxValue;
	}
}
