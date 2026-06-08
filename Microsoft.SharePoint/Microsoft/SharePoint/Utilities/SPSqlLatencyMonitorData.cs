using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020D4 RID: 8404
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPSqlLatencyMonitorData
	{
		// Token: 0x06014A09 RID: 84489 RVA: 0x007FB82C File Offset: 0x007F9A2C
		internal SPSqlLatencyMonitorData(string connection)
		{
			this.Connection = connection;
		}

		// Token: 0x170062B3 RID: 25267
		// (get) Token: 0x06014A0A RID: 84490 RVA: 0x007FB87E File Offset: 0x007F9A7E
		// (set) Token: 0x06014A0B RID: 84491 RVA: 0x007FB886 File Offset: 0x007F9A86
		internal string Connection { get; set; }

		// Token: 0x06014A0C RID: 84492 RVA: 0x007FB890 File Offset: 0x007F9A90
		internal void RecordLatency(string key, int msec, int connection_msec)
		{
			if (this.m_StartTime == null)
			{
				this.m_StartTime = new DateTime?(DateTime.UtcNow);
			}
			if (msec == -2147483648)
			{
				this.m_Exceptions++;
			}
			else
			{
				this.m_Latency.Add(msec);
			}
			if (connection_msec == -2147483648)
			{
				this.m_ConnectionExceptions++;
			}
			else
			{
				this.m_ConnectionLatency.Add(connection_msec);
			}
			if (!this.m_FailureAlerted && SPSqlLatencyUsageDefinition.Local.FailureThreshold != 0 && this.m_Exceptions >= SPSqlLatencyUsageDefinition.Local.FailureThreshold)
			{
				string[] array = key.Split(new char[] { ',' });
				if (array.Length == 3)
				{
					ULSEvent.eventSPSQLLatencyProvider_Failures.Send(array[1], this.m_Exceptions.ToString(CultureInfo.InvariantCulture));
					this.m_FailureAlerted = true;
				}
				else
				{
					ULSEvent.eventSPSQLLatencyProvider_Failures.Send(key, this.m_Exceptions.ToString(CultureInfo.InvariantCulture));
					this.m_FailureAlerted = true;
				}
			}
			if (DateTime.UtcNow.Minute / 15 != this.m_StartTime.Value.Minute / 15)
			{
				try
				{
					this.m_FailureAlerted = false;
					SPUsageManager local = SPUsageManager.Local;
					if (local != null && local.LoggingEnabled)
					{
						SPSqlLatencyUsageEntry spsqlLatencyUsageEntry = new SPSqlLatencyUsageEntry();
						string[] array2 = key.Split(new char[] { ',' });
						if (array2.Length == 3)
						{
							spsqlLatencyUsageEntry.DataSource = array2[0];
							spsqlLatencyUsageEntry.InitialCatalog = array2[1];
							spsqlLatencyUsageEntry.UserID = array2[2];
							int num = this.m_Latency.Count;
							spsqlLatencyUsageEntry.Count = num + this.m_Exceptions;
							spsqlLatencyUsageEntry.StartTime = this.m_StartTime.Value;
							spsqlLatencyUsageEntry.EndTime = DateTime.UtcNow;
							spsqlLatencyUsageEntry.Exceptions = this.m_Exceptions;
							spsqlLatencyUsageEntry.ConnectionExceptions = this.m_ConnectionExceptions;
							if (this.m_Latency.Count > 0)
							{
								this.m_Latency.Sort();
								spsqlLatencyUsageEntry.Percentile50 = this.m_Latency[(int)((long)num * 50L / 100L)];
								spsqlLatencyUsageEntry.Percentile75 = this.m_Latency[(int)((long)num * 75L / 100L)];
								spsqlLatencyUsageEntry.Percentile90 = this.m_Latency[(int)((long)num * 90L / 100L)];
								spsqlLatencyUsageEntry.Percentile95 = this.m_Latency[(int)((long)num * 95L / 100L)];
								spsqlLatencyUsageEntry.Percentile99 = this.m_Latency[(int)((long)num * 99L / 100L)];
								spsqlLatencyUsageEntry.MaxLatency = this.m_Latency[this.m_Latency.Count - 1];
							}
							if (this.m_ConnectionLatency.Count > 0)
							{
								num = this.m_ConnectionLatency.Count + this.m_ConnectionExceptions;
								this.m_ConnectionLatency.Sort();
								spsqlLatencyUsageEntry.ConnectionPercentile50 = this.m_ConnectionLatency[(int)((long)num * 50L / 100L)];
								spsqlLatencyUsageEntry.ConnectionPercentile75 = this.m_ConnectionLatency[(int)((long)num * 75L / 100L)];
								spsqlLatencyUsageEntry.ConnectionPercentile90 = this.m_ConnectionLatency[(int)((long)num * 90L / 100L)];
								spsqlLatencyUsageEntry.ConnectionPercentile95 = this.m_ConnectionLatency[(int)((long)num * 95L / 100L)];
								spsqlLatencyUsageEntry.ConnectionPercentile99 = this.m_ConnectionLatency[(int)((long)num * 99L / 100L)];
								spsqlLatencyUsageEntry.ConnectionMaxLatency = this.m_ConnectionLatency[this.m_ConnectionLatency.Count - 1];
							}
							string text = "";
							if (SPSqlLatencyUsageDefinition.Local.LatencyThreshold[0] != 0 && SPSqlLatencyUsageDefinition.Local.LatencyThreshold[0] <= spsqlLatencyUsageEntry.Percentile50 + spsqlLatencyUsageEntry.ConnectionPercentile50)
							{
								text = text + "The 50th Percentile was over threshold, and was at " + (spsqlLatencyUsageEntry.Percentile50 + spsqlLatencyUsageEntry.ConnectionPercentile50).ToString(CultureInfo.InvariantCulture) + " msecs ";
							}
							if (SPSqlLatencyUsageDefinition.Local.LatencyThreshold[1] != 0 && SPSqlLatencyUsageDefinition.Local.LatencyThreshold[1] <= spsqlLatencyUsageEntry.Percentile75 + spsqlLatencyUsageEntry.ConnectionPercentile75)
							{
								text = text + "The 75th Percentile was over threshold, and was at " + (spsqlLatencyUsageEntry.Percentile75 + spsqlLatencyUsageEntry.ConnectionPercentile75).ToString(CultureInfo.InvariantCulture) + " msecs ";
							}
							if (SPSqlLatencyUsageDefinition.Local.LatencyThreshold[2] != 0 && SPSqlLatencyUsageDefinition.Local.LatencyThreshold[2] <= spsqlLatencyUsageEntry.Percentile90 + spsqlLatencyUsageEntry.ConnectionPercentile90)
							{
								text = text + "The 90th Percentile was over threshold, and was at " + (spsqlLatencyUsageEntry.Percentile90 + spsqlLatencyUsageEntry.ConnectionPercentile90).ToString(CultureInfo.InvariantCulture) + " msecs ";
							}
							if (SPSqlLatencyUsageDefinition.Local.LatencyThreshold[3] != 0 && SPSqlLatencyUsageDefinition.Local.LatencyThreshold[3] <= spsqlLatencyUsageEntry.Percentile95 + spsqlLatencyUsageEntry.ConnectionPercentile95)
							{
								text = text + "The 95th Percentile was over threshold, and was at " + (spsqlLatencyUsageEntry.Percentile95 + spsqlLatencyUsageEntry.ConnectionPercentile95).ToString(CultureInfo.InvariantCulture) + " msecs ";
							}
							if (SPSqlLatencyUsageDefinition.Local.LatencyThreshold[4] != 0 && SPSqlLatencyUsageDefinition.Local.LatencyThreshold[4] <= spsqlLatencyUsageEntry.Percentile99 + spsqlLatencyUsageEntry.ConnectionPercentile99)
							{
								text = text + "The 99th Percentile was over threshold, and was at " + (spsqlLatencyUsageEntry.Percentile99 + spsqlLatencyUsageEntry.ConnectionPercentile99).ToString(CultureInfo.InvariantCulture) + " msecs ";
							}
							if (!string.IsNullOrEmpty(text))
							{
								ULSEvent.eventSPSQLLatencyProvider_Latency.Send(spsqlLatencyUsageEntry.InitialCatalog, text);
							}
							local.LogUsage(spsqlLatencyUsageEntry);
							ULS.SendTraceTag(1623564U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "SPSqlLatencyMonitorData.RecordLatency: usage logged for server '{0}', database '{1}'", new object[]
							{
								array2[0],
								array2[1]
							});
						}
						else
						{
							ULS.SendTraceTag(1623565U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlLatencyMonitorData.LogUsage: invalid key value");
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1623567U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlLatencyMonitorData.LogUsage: exception encountered: {0}", new object[] { ex.ToString() });
				}
				finally
				{
					this.m_Latency.Clear();
					this.m_ConnectionLatency.Clear();
					this.m_ConnectionExceptions = 0;
					this.m_Exceptions = 0;
					this.m_StartTime = null;
				}
			}
		}

		// Token: 0x0400D73E RID: 55102
		private List<int> m_Latency = new List<int>(1800 / SPSqlLatencyMonitor.PingIntervalInSeconds);

		// Token: 0x0400D73F RID: 55103
		private List<int> m_ConnectionLatency = new List<int>(1800 / SPSqlLatencyMonitor.PingIntervalInSeconds);

		// Token: 0x0400D740 RID: 55104
		private DateTime? m_StartTime = null;

		// Token: 0x0400D741 RID: 55105
		private int m_ConnectionExceptions;

		// Token: 0x0400D742 RID: 55106
		private int m_Exceptions;

		// Token: 0x0400D743 RID: 55107
		private bool m_FailureAlerted;
	}
}
