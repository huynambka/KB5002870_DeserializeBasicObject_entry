using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPSqlExceptionsMonitor
{
	internal const int DataCollectionIntervalInSeconds = 900;

	private static ConcurrentDictionary<string, SPSqlExceptionsMonitorData> s_Data = new ConcurrentDictionary<string, SPSqlExceptionsMonitorData>();

	private static bool? s_Enabled = null;

	private static bool? s_SuccessCollectionEnabled = null;

	private static Thread s_FlushThread = null;

	public static bool Enabled
	{
		get
		{
			if (!s_Enabled.HasValue)
			{
				try
				{
					if (!SPFarm.IsSafeToGetLocal)
					{
						return false;
					}
					if (SPThreadContext.Get("InSPSqlExceptionsMonitorEnabledCheck") != null)
					{
						return false;
					}
					SPThreadContext.Set("InSPSqlExceptionsMonitorEnabledCheck", true);
					if (SPSqlExceptionsUsageDefinition.Local == null)
					{
						SPThreadContext.Set("InSPSqlExceptionsMonitorEnabledCheck", null);
						return false;
					}
					s_Enabled = SPSqlExceptionsUsageDefinition.Local.Enabled;
					SPThreadContext.Set("InSPSqlExceptionsMonitorEnabledCheck", null);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(9056274u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlExceptionsMonitor.Enabled: exception encountered: {0}", ex.ToString());
					return false;
				}
			}
			return s_Enabled.Value;
		}
	}

	public static bool EnableForsuccessCollection
	{
		get
		{
			if (!Enabled)
			{
				return false;
			}
			if (s_SuccessCollectionEnabled.HasValue)
			{
				return s_SuccessCollectionEnabled.Value;
			}
			try
			{
				bool flag = false;
				if (SPThreadContext.Get("InSPSqlExceptionsMonitorSuccessCollectionEnabledCheck") != null)
				{
					return false;
				}
				SPThreadContext.Set("InSPSqlExceptionsMonitorSuccessCollectionEnabledCheck", true);
				if (SPSqlExceptionsUsageDefinition.Local == null)
				{
					SPThreadContext.Set("InSPSqlExceptionsMonitorSuccessCollectionEnabledCheck", null);
					return false;
				}
				flag = SPSqlExceptionsUsageDefinition.Local.EnableForSuccessCollection;
				SPThreadContext.Set("InSPSqlExceptionsMonitorSuccessCollectionEnabledCheck", null);
				s_SuccessCollectionEnabled = flag;
				return s_SuccessCollectionEnabled.Value;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(9056275u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlExceptionsMonitor.EnableForSuccessCollection: exception encountered: {0}", ex.ToString());
				return false;
			}
		}
	}

	public static void ReportException(string connection, int exceptionNumber)
	{
		ReportException(connection, exceptionNumber, retried: false);
	}

	public static void ReportException(string connection, int exceptionNumber, bool retried)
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
			stringBuilder.Append(",");
			stringBuilder.Append(exceptionNumber.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append(",");
			stringBuilder.Append(retried.ToString());
			stringBuilder.Append(",");
			stringBuilder.Append(SPSecurity.ProcessName.ToString());
			string key = stringBuilder.ToString();
			SPSqlExceptionsMonitorData orAdd = s_Data.GetOrAdd(key, new SPSqlExceptionsMonitorData());
			orAdd.Increment();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1434575u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlExceptionsMonitor.IncrementCounter: exception encountered: {0}", ex.ToString());
		}
	}

	public static void ReportSuccess(string dataSource, string initialCatalog)
	{
		if (!EnableForsuccessCollection)
		{
			return;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder(256);
			stringBuilder.Append(dataSource);
			stringBuilder.Append(",");
			stringBuilder.Append(initialCatalog);
			stringBuilder.Append(",Success,0,false,");
			stringBuilder.Append(SPSecurity.ProcessName.ToString());
			string key = stringBuilder.ToString();
			SPSqlExceptionsMonitorData orAdd = s_Data.GetOrAdd(key, new SPSqlExceptionsMonitorData());
			orAdd.Increment();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7608419u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlExceptionsMonitor.SuccessIncrementCounter: exception encountered: {0}", ex.ToString());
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
				StartFlushUsageDataThread();
			}
		}
	}

	private static void StartFlushUsageDataThread()
	{
		ThreadStart start = FlushUsageData;
		s_FlushThread = new Thread(start);
		s_FlushThread.IsBackground = true;
		s_FlushThread.Start();
		Thread.Sleep(0);
	}

	private static void FlushUsageData()
	{
		while (true)
		{
			using (new SPTaskUsageMonitoredScope(null, "SQL Exceptions Monitor Scope"))
			{
				try
				{
					DateTime utcNow = DateTime.UtcNow;
					foreach (KeyValuePair<string, SPSqlExceptionsMonitorData> s_Datum in s_Data)
					{
						string[] array = s_Datum.Key.Split(',');
						if (array.Length == 6)
						{
							s_Datum.Value.LogUsage(s_Datum.Key, utcNow);
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1434576u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlExceptionsMonitor.FlushUsageData: exception encountered: {0}", ex.ToString());
				}
			}
			Thread.Sleep(900000);
		}
	}
}
