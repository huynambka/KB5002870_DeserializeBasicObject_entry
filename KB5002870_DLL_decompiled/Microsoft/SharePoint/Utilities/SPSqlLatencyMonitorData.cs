using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPSqlLatencyMonitorData
{
	private List<int> m_Latency = new List<int>(1800 / SPSqlLatencyMonitor.PingIntervalInSeconds);

	private List<int> m_ConnectionLatency = new List<int>(1800 / SPSqlLatencyMonitor.PingIntervalInSeconds);

	private DateTime? m_StartTime = null;

	private int m_ConnectionExceptions;

	private int m_Exceptions;

	private bool m_FailureAlerted;

	internal string Connection { get; set; }

	internal SPSqlLatencyMonitorData(string connection)
	{
		Connection = connection;
	}

	internal void RecordLatency(string key, int msec, int connection_msec)
	{
		if (!m_StartTime.HasValue)
		{
			m_StartTime = DateTime.UtcNow;
		}
		if (msec == int.MinValue)
		{
			m_Exceptions++;
		}
		else
		{
			m_Latency.Add(msec);
		}
		if (connection_msec == int.MinValue)
		{
			m_ConnectionExceptions++;
		}
		else
		{
			m_ConnectionLatency.Add(connection_msec);
		}
		if (!m_FailureAlerted && SPSqlLatencyUsageDefinition.Local.FailureThreshold != 0 && m_Exceptions >= SPSqlLatencyUsageDefinition.Local.FailureThreshold)
		{
			string[] array = key.Split(',');
			if (array.Length == 3)
			{
				ULSEvent.eventSPSQLLatencyProvider_Failures.Send(array[1], m_Exceptions.ToString(CultureInfo.InvariantCulture));
				m_FailureAlerted = true;
			}
			else
			{
				ULSEvent.eventSPSQLLatencyProvider_Failures.Send(key, m_Exceptions.ToString(CultureInfo.InvariantCulture));
				m_FailureAlerted = true;
			}
		}
		if (DateTime.UtcNow.Minute / 15 == m_StartTime.Value.Minute / 15)
		{
			return;
		}
		try
		{
			m_FailureAlerted = false;
			SPUsageManager local = SPUsageManager.Local;
			if (!(local != null) || !local.LoggingEnabled)
			{
				return;
			}
			SPSqlLatencyUsageEntry sPSqlLatencyUsageEntry = new SPSqlLatencyUsageEntry();
			string[] array2 = key.Split(',');
			if (array2.Length == 3)
			{
				sPSqlLatencyUsageEntry.DataSource = array2[0];
				sPSqlLatencyUsageEntry.InitialCatalog = array2[1];
				sPSqlLatencyUsageEntry.UserID = array2[2];
				int count = m_Latency.Count;
				sPSqlLatencyUsageEntry.Count = count + m_Exceptions;
				sPSqlLatencyUsageEntry.StartTime = m_StartTime.Value;
				sPSqlLatencyUsageEntry.EndTime = DateTime.UtcNow;
				sPSqlLatencyUsageEntry.Exceptions = m_Exceptions;
				sPSqlLatencyUsageEntry.ConnectionExceptions = m_ConnectionExceptions;
				if (m_Latency.Count > 0)
				{
					m_Latency.Sort();
					sPSqlLatencyUsageEntry.Percentile50 = m_Latency[(int)((long)count * 50L / 100)];
					sPSqlLatencyUsageEntry.Percentile75 = m_Latency[(int)((long)count * 75L / 100)];
					sPSqlLatencyUsageEntry.Percentile90 = m_Latency[(int)((long)count * 90L / 100)];
					sPSqlLatencyUsageEntry.Percentile95 = m_Latency[(int)((long)count * 95L / 100)];
					sPSqlLatencyUsageEntry.Percentile99 = m_Latency[(int)((long)count * 99L / 100)];
					sPSqlLatencyUsageEntry.MaxLatency = m_Latency[m_Latency.Count - 1];
				}
				if (m_ConnectionLatency.Count > 0)
				{
					count = m_ConnectionLatency.Count + m_ConnectionExceptions;
					m_ConnectionLatency.Sort();
					sPSqlLatencyUsageEntry.ConnectionPercentile50 = m_ConnectionLatency[(int)((long)count * 50L / 100)];
					sPSqlLatencyUsageEntry.ConnectionPercentile75 = m_ConnectionLatency[(int)((long)count * 75L / 100)];
					sPSqlLatencyUsageEntry.ConnectionPercentile90 = m_ConnectionLatency[(int)((long)count * 90L / 100)];
					sPSqlLatencyUsageEntry.ConnectionPercentile95 = m_ConnectionLatency[(int)((long)count * 95L / 100)];
					sPSqlLatencyUsageEntry.ConnectionPercentile99 = m_ConnectionLatency[(int)((long)count * 99L / 100)];
					sPSqlLatencyUsageEntry.ConnectionMaxLatency = m_ConnectionLatency[m_ConnectionLatency.Count - 1];
				}
				string text = "";
				if (SPSqlLatencyUsageDefinition.Local.LatencyThreshold[0] != 0 && SPSqlLatencyUsageDefinition.Local.LatencyThreshold[0] <= sPSqlLatencyUsageEntry.Percentile50 + sPSqlLatencyUsageEntry.ConnectionPercentile50)
				{
					text = text + "The 50th Percentile was over threshold, and was at " + (sPSqlLatencyUsageEntry.Percentile50 + sPSqlLatencyUsageEntry.ConnectionPercentile50).ToString(CultureInfo.InvariantCulture) + " msecs ";
				}
				if (SPSqlLatencyUsageDefinition.Local.LatencyThreshold[1] != 0 && SPSqlLatencyUsageDefinition.Local.LatencyThreshold[1] <= sPSqlLatencyUsageEntry.Percentile75 + sPSqlLatencyUsageEntry.ConnectionPercentile75)
				{
					text = text + "The 75th Percentile was over threshold, and was at " + (sPSqlLatencyUsageEntry.Percentile75 + sPSqlLatencyUsageEntry.ConnectionPercentile75).ToString(CultureInfo.InvariantCulture) + " msecs ";
				}
				if (SPSqlLatencyUsageDefinition.Local.LatencyThreshold[2] != 0 && SPSqlLatencyUsageDefinition.Local.LatencyThreshold[2] <= sPSqlLatencyUsageEntry.Percentile90 + sPSqlLatencyUsageEntry.ConnectionPercentile90)
				{
					text = text + "The 90th Percentile was over threshold, and was at " + (sPSqlLatencyUsageEntry.Percentile90 + sPSqlLatencyUsageEntry.ConnectionPercentile90).ToString(CultureInfo.InvariantCulture) + " msecs ";
				}
				if (SPSqlLatencyUsageDefinition.Local.LatencyThreshold[3] != 0 && SPSqlLatencyUsageDefinition.Local.LatencyThreshold[3] <= sPSqlLatencyUsageEntry.Percentile95 + sPSqlLatencyUsageEntry.ConnectionPercentile95)
				{
					text = text + "The 95th Percentile was over threshold, and was at " + (sPSqlLatencyUsageEntry.Percentile95 + sPSqlLatencyUsageEntry.ConnectionPercentile95).ToString(CultureInfo.InvariantCulture) + " msecs ";
				}
				if (SPSqlLatencyUsageDefinition.Local.LatencyThreshold[4] != 0 && SPSqlLatencyUsageDefinition.Local.LatencyThreshold[4] <= sPSqlLatencyUsageEntry.Percentile99 + sPSqlLatencyUsageEntry.ConnectionPercentile99)
				{
					text = text + "The 99th Percentile was over threshold, and was at " + (sPSqlLatencyUsageEntry.Percentile99 + sPSqlLatencyUsageEntry.ConnectionPercentile99).ToString(CultureInfo.InvariantCulture) + " msecs ";
				}
				if (!string.IsNullOrEmpty(text))
				{
					ULSEvent.eventSPSQLLatencyProvider_Latency.Send(sPSqlLatencyUsageEntry.InitialCatalog, text);
				}
				local.LogUsage(sPSqlLatencyUsageEntry);
				ULS.SendTraceTag(1623564u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "SPSqlLatencyMonitorData.RecordLatency: usage logged for server '{0}', database '{1}'", array2[0], array2[1]);
			}
			else
			{
				ULS.SendTraceTag(1623565u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlLatencyMonitorData.LogUsage: invalid key value");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1623567u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlLatencyMonitorData.LogUsage: exception encountered: {0}", ex.ToString());
		}
		finally
		{
			m_Latency.Clear();
			m_ConnectionLatency.Clear();
			m_ConnectionExceptions = 0;
			m_Exceptions = 0;
			m_StartTime = null;
		}
	}
}
