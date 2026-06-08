using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020D5 RID: 8405
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class SPSqlLatencyMonitor
	{
		// Token: 0x06014A0D RID: 84493 RVA: 0x007FBED8 File Offset: 0x007FA0D8
		public static void RegisterSqlServer(string connection)
		{
			if (!SPSqlLatencyMonitor.Enabled)
			{
				return;
			}
			try
			{
				SPSqlLatencyMonitor.Ensure();
				SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connection);
				StringBuilder stringBuilder = new StringBuilder(256);
				string dataSource = sqlConnectionStringBuilder.DataSource;
				string initialCatalog = sqlConnectionStringBuilder.InitialCatalog;
				string userID = sqlConnectionStringBuilder.UserID;
				stringBuilder.Append(dataSource);
				stringBuilder.Append(",");
				stringBuilder.Append(initialCatalog);
				stringBuilder.Append(",");
				stringBuilder.Append(userID);
				string text = stringBuilder.ToString();
				SPSqlLatencyMonitor.s_Data.GetOrAdd(text, new SPSqlLatencyMonitorData(connection));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1623568U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlLatencyMonitor.IncrementCounter: exception encountered: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x170062B4 RID: 25268
		// (get) Token: 0x06014A0E RID: 84494 RVA: 0x007FBFA8 File Offset: 0x007FA1A8
		public static bool Enabled
		{
			get
			{
				if (SPSqlLatencyMonitor.s_Enabled == null)
				{
					try
					{
						if (!SPSecurity.CurrentProcessIsTimerService())
						{
							SPSqlLatencyMonitor.s_Enabled = new bool?(false);
							return false;
						}
						if (!SPFarm.IsSafeToGetLocal)
						{
							return false;
						}
						if (SPThreadContext.Get("InSPSqlLatencyMonitorEnabledCheck") != null)
						{
							return false;
						}
						SPThreadContext.Set("InSPSqlLatencyMonitorEnabledCheck", true);
						if (SPSqlLatencyUsageDefinition.Local == null)
						{
							SPThreadContext.Set("InSPSqlLatencyMonitorEnabledCheck", null);
							return false;
						}
						SPSqlLatencyMonitor.s_Enabled = new bool?(SPSqlLatencyUsageDefinition.Local.Enabled);
						SPThreadContext.Set("InSPSqlLatencyMonitorEnabledCheck", null);
						SPSqlLatencyMonitor.PingIntervalInSeconds = SPSqlLatencyUsageDefinition.Local.PingInterval;
					}
					catch
					{
						return false;
					}
				}
				return SPSqlLatencyMonitor.s_Enabled.Value;
			}
		}

		// Token: 0x06014A0F RID: 84495 RVA: 0x007FC078 File Offset: 0x007FA278
		private static void Ensure()
		{
			if (SPSqlLatencyMonitor.s_FlushThread == null)
			{
				lock (SPSqlLatencyMonitor.s_Data)
				{
					if (SPSqlLatencyMonitor.s_FlushThread == null)
					{
						SPSqlLatencyMonitor.StartPingServersThread();
					}
				}
			}
		}

		// Token: 0x06014A10 RID: 84496 RVA: 0x007FC0C4 File Offset: 0x007FA2C4
		private static void StartPingServersThread()
		{
			ThreadStart threadStart = new ThreadStart(SPSqlLatencyMonitor.PingServers);
			SPSqlLatencyMonitor.s_FlushThread = new Thread(threadStart);
			SPSqlLatencyMonitor.s_FlushThread.IsBackground = true;
			SPSqlLatencyMonitor.s_FlushThread.Start();
			Thread.Sleep(0);
		}

		// Token: 0x06014A11 RID: 84497 RVA: 0x007FC104 File Offset: 0x007FA304
		private static void PingServers()
		{
			Thread.BeginThreadAffinity();
			uint currentThreadId = UnsafeNativeMethods.GetCurrentThreadId();
			foreach (object obj in Process.GetCurrentProcess().Threads)
			{
				ProcessThread processThread = (ProcessThread)obj;
				if ((long)processThread.Id == (long)((ulong)currentThreadId))
				{
					processThread.IdealProcessor = 0;
					processThread.ProcessorAffinity = (IntPtr)1;
				}
			}
			for (;;)
			{
				using (new SPTaskUsageMonitoredScope(null, "SQL Latency Monitor Scope"))
				{
					try
					{
						foreach (KeyValuePair<string, SPSqlLatencyMonitorData> keyValuePair in SPSqlLatencyMonitor.s_Data)
						{
							int num2;
							int num = SPSqlLatencyMonitor.PingServer(keyValuePair.Value.Connection, out num2);
							keyValuePair.Value.RecordLatency(keyValuePair.Key, num, num2);
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1623569U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlLatencyMonitor.PingServers: exception encountered: {0}", new object[] { ex.ToString() });
					}
				}
				Thread.Sleep(SPSqlLatencyMonitor.PingIntervalInSeconds * 1000);
			}
		}

		// Token: 0x06014A12 RID: 84498 RVA: 0x007FC268 File Offset: 0x007FA468
		private static int PingServer(string connection, out int connection_msec)
		{
			int num = int.MaxValue;
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connection);
			sqlConnectionStringBuilder.ConnectTimeout = 30;
			num = int.MinValue;
			connection_msec = int.MinValue;
			using (SqlConnection sqlConnection = new SqlConnection(sqlConnectionStringBuilder.ToString()))
			{
				try
				{
					Stopwatch stopwatch = new Stopwatch();
					stopwatch.Start();
					sqlConnection.Open();
					stopwatch.Stop();
					connection_msec = (int)stopwatch.ElapsedMilliseconds;
					using (SqlCommand sqlCommand = new SqlCommand("SELECT 1"))
					{
						Stopwatch stopwatch2 = new Stopwatch();
						sqlCommand.Connection = sqlConnection;
						stopwatch2.Start();
						sqlCommand.ExecuteNonQuery();
						stopwatch2.Stop();
						num = (int)stopwatch2.ElapsedMilliseconds;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1623570U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlLatencyMonitor.PingServer: exception encountered on database: {0} and server: {1} : {2}", new object[]
					{
						sqlConnectionStringBuilder.InitialCatalog,
						sqlConnectionStringBuilder.DataSource,
						ex.ToString()
					});
				}
				finally
				{
					sqlConnection.Close();
				}
			}
			return num;
		}

		// Token: 0x0400D745 RID: 55109
		internal const int RowSampleDurationInMinutes = 15;

		// Token: 0x0400D746 RID: 55110
		private static ConcurrentDictionary<string, SPSqlLatencyMonitorData> s_Data = new ConcurrentDictionary<string, SPSqlLatencyMonitorData>();

		// Token: 0x0400D747 RID: 55111
		private static bool? s_Enabled = null;

		// Token: 0x0400D748 RID: 55112
		private static Thread s_FlushThread = null;

		// Token: 0x0400D749 RID: 55113
		public static int PingIntervalInSeconds = 5;
	}
}
