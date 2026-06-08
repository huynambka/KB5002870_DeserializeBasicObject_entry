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

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020D1 RID: 8401
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class SPSqlExceptionsMonitor
	{
		// Token: 0x060149F7 RID: 84471 RVA: 0x007FAC58 File Offset: 0x007F8E58
		public static void ReportException(string connection, int exceptionNumber)
		{
			SPSqlExceptionsMonitor.ReportException(connection, exceptionNumber, false);
		}

		// Token: 0x060149F8 RID: 84472 RVA: 0x007FAC64 File Offset: 0x007F8E64
		public static void ReportException(string connection, int exceptionNumber, bool retried)
		{
			if (!SPSqlExceptionsMonitor.Enabled)
			{
				return;
			}
			try
			{
				SPSqlExceptionsMonitor.Ensure();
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
				string text = stringBuilder.ToString();
				SPSqlExceptionsMonitorData orAdd = SPSqlExceptionsMonitor.s_Data.GetOrAdd(text, new SPSqlExceptionsMonitorData());
				orAdd.Increment();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1434575U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlExceptionsMonitor.IncrementCounter: exception encountered: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x060149F9 RID: 84473 RVA: 0x007FAD90 File Offset: 0x007F8F90
		public static void ReportSuccess(string dataSource, string initialCatalog)
		{
			if (!SPSqlExceptionsMonitor.EnableForsuccessCollection)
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
				string text = stringBuilder.ToString();
				SPSqlExceptionsMonitorData orAdd = SPSqlExceptionsMonitor.s_Data.GetOrAdd(text, new SPSqlExceptionsMonitorData());
				orAdd.Increment();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(7608419U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlExceptionsMonitor.SuccessIncrementCounter: exception encountered: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x170062AF RID: 25263
		// (get) Token: 0x060149FA RID: 84474 RVA: 0x007FAE48 File Offset: 0x007F9048
		public static bool Enabled
		{
			get
			{
				if (SPSqlExceptionsMonitor.s_Enabled == null)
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
						SPSqlExceptionsMonitor.s_Enabled = new bool?(SPSqlExceptionsUsageDefinition.Local.Enabled);
						SPThreadContext.Set("InSPSqlExceptionsMonitorEnabledCheck", null);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(9056274U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlExceptionsMonitor.Enabled: exception encountered: {0}", new object[] { ex.ToString() });
						return false;
					}
				}
				return SPSqlExceptionsMonitor.s_Enabled.Value;
			}
		}

		// Token: 0x170062B0 RID: 25264
		// (get) Token: 0x060149FB RID: 84475 RVA: 0x007FAF1C File Offset: 0x007F911C
		public static bool EnableForsuccessCollection
		{
			get
			{
				if (!SPSqlExceptionsMonitor.Enabled)
				{
					return false;
				}
				if (SPSqlExceptionsMonitor.s_SuccessCollectionEnabled != null)
				{
					return SPSqlExceptionsMonitor.s_SuccessCollectionEnabled.Value;
				}
				bool flag;
				try
				{
					if (SPThreadContext.Get("InSPSqlExceptionsMonitorSuccessCollectionEnabledCheck") != null)
					{
						flag = false;
					}
					else
					{
						SPThreadContext.Set("InSPSqlExceptionsMonitorSuccessCollectionEnabledCheck", true);
						if (SPSqlExceptionsUsageDefinition.Local == null)
						{
							SPThreadContext.Set("InSPSqlExceptionsMonitorSuccessCollectionEnabledCheck", null);
							flag = false;
						}
						else
						{
							bool enableForSuccessCollection = SPSqlExceptionsUsageDefinition.Local.EnableForSuccessCollection;
							SPThreadContext.Set("InSPSqlExceptionsMonitorSuccessCollectionEnabledCheck", null);
							SPSqlExceptionsMonitor.s_SuccessCollectionEnabled = new bool?(enableForSuccessCollection);
							flag = SPSqlExceptionsMonitor.s_SuccessCollectionEnabled.Value;
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(9056275U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlExceptionsMonitor.EnableForSuccessCollection: exception encountered: {0}", new object[] { ex.ToString() });
					flag = false;
				}
				return flag;
			}
		}

		// Token: 0x060149FC RID: 84476 RVA: 0x007FAFF8 File Offset: 0x007F91F8
		private static void Ensure()
		{
			if (SPSqlExceptionsMonitor.s_FlushThread == null)
			{
				lock (SPSqlExceptionsMonitor.s_Data)
				{
					if (SPSqlExceptionsMonitor.s_FlushThread == null)
					{
						SPSqlExceptionsMonitor.StartFlushUsageDataThread();
					}
				}
			}
		}

		// Token: 0x060149FD RID: 84477 RVA: 0x007FB044 File Offset: 0x007F9244
		private static void StartFlushUsageDataThread()
		{
			ThreadStart threadStart = new ThreadStart(SPSqlExceptionsMonitor.FlushUsageData);
			SPSqlExceptionsMonitor.s_FlushThread = new Thread(threadStart);
			SPSqlExceptionsMonitor.s_FlushThread.IsBackground = true;
			SPSqlExceptionsMonitor.s_FlushThread.Start();
			Thread.Sleep(0);
		}

		// Token: 0x060149FE RID: 84478 RVA: 0x007FB084 File Offset: 0x007F9284
		private static void FlushUsageData()
		{
			for (;;)
			{
				using (new SPTaskUsageMonitoredScope(null, "SQL Exceptions Monitor Scope"))
				{
					try
					{
						DateTime utcNow = DateTime.UtcNow;
						foreach (KeyValuePair<string, SPSqlExceptionsMonitorData> keyValuePair in SPSqlExceptionsMonitor.s_Data)
						{
							string[] array = keyValuePair.Key.Split(new char[] { ',' });
							if (array.Length == 6)
							{
								keyValuePair.Value.LogUsage(keyValuePair.Key, utcNow);
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1434576U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlExceptionsMonitor.FlushUsageData: exception encountered: {0}", new object[] { ex.ToString() });
					}
				}
				Thread.Sleep(900000);
			}
		}

		// Token: 0x0400D72E RID: 55086
		internal const int DataCollectionIntervalInSeconds = 900;

		// Token: 0x0400D72F RID: 55087
		private static ConcurrentDictionary<string, SPSqlExceptionsMonitorData> s_Data = new ConcurrentDictionary<string, SPSqlExceptionsMonitorData>();

		// Token: 0x0400D730 RID: 55088
		private static bool? s_Enabled = null;

		// Token: 0x0400D731 RID: 55089
		private static bool? s_SuccessCollectionEnabled = null;

		// Token: 0x0400D732 RID: 55090
		private static Thread s_FlushThread = null;
	}
}
