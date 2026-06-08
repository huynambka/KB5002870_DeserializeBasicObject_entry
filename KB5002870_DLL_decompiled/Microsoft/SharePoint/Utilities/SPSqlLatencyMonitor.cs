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

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPSqlLatencyMonitor
{
	internal const int RowSampleDurationInMinutes = 15;

	private static ConcurrentDictionary<string, SPSqlLatencyMonitorData> s_Data = new ConcurrentDictionary<string, SPSqlLatencyMonitorData>();

	private static bool? s_Enabled = null;

	private static Thread s_FlushThread = null;

	public static int PingIntervalInSeconds = 5;

	public static bool Enabled
	{
		get
		{
			if (!s_Enabled.HasValue)
			{
				try
				{
					if (!SPSecurity.CurrentProcessIsTimerService())
					{
						s_Enabled = false;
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
					s_Enabled = SPSqlLatencyUsageDefinition.Local.Enabled;
					SPThreadContext.Set("InSPSqlLatencyMonitorEnabledCheck", null);
					PingIntervalInSeconds = SPSqlLatencyUsageDefinition.Local.PingInterval;
				}
				catch
				{
					return false;
				}
			}
			return s_Enabled.Value;
		}
	}

	public static void RegisterSqlServer(string connection)
	{
		if (!Enabled)
		{
			return;
		}
		try
		{
			Ensure();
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
			string key = stringBuilder.ToString();
			s_Data.GetOrAdd(key, new SPSqlLatencyMonitorData(connection));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1623568u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlLatencyMonitor.IncrementCounter: exception encountered: {0}", ex.ToString());
		}
	}

	private static void Ensure()
	{
		if (s_FlushThread != null)
		{
			return;
		}
		lock (s_Data)
		{
			if (s_FlushThread == null)
			{
				StartPingServersThread();
			}
		}
	}

	private static void StartPingServersThread()
	{
		ThreadStart start = PingServers;
		s_FlushThread = new Thread(start);
		s_FlushThread.IsBackground = true;
		s_FlushThread.Start();
		Thread.Sleep(0);
	}

	private static void PingServers()
	{
		Thread.BeginThreadAffinity();
		uint currentThreadId = UnsafeNativeMethods.GetCurrentThreadId();
		foreach (ProcessThread thread in Process.GetCurrentProcess().Threads)
		{
			if (thread.Id == currentThreadId)
			{
				thread.IdealProcessor = 0;
				thread.ProcessorAffinity = (IntPtr)1;
			}
		}
		while (true)
		{
			using (new SPTaskUsageMonitoredScope(null, "SQL Latency Monitor Scope"))
			{
				try
				{
					foreach (KeyValuePair<string, SPSqlLatencyMonitorData> s_Datum in s_Data)
					{
						int connection_msec;
						int msec = PingServer(s_Datum.Value.Connection, out connection_msec);
						s_Datum.Value.RecordLatency(s_Datum.Key, msec, connection_msec);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1623569u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlLatencyMonitor.PingServers: exception encountered: {0}", ex.ToString());
				}
			}
			Thread.Sleep(PingIntervalInSeconds * 1000);
		}
	}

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
				using SqlCommand sqlCommand = new SqlCommand("SELECT 1");
				Stopwatch stopwatch2 = new Stopwatch();
				sqlCommand.Connection = sqlConnection;
				stopwatch2.Start();
				sqlCommand.ExecuteNonQuery();
				stopwatch2.Stop();
				num = (int)stopwatch2.ElapsedMilliseconds;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1623570u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlLatencyMonitor.PingServer: exception encountered on database: {0} and server: {1} : {2}", sqlConnectionStringBuilder.InitialCatalog, sqlConnectionStringBuilder.DataSource, ex.ToString());
			}
			finally
			{
				sqlConnection.Close();
			}
		}
		return num;
	}
}
