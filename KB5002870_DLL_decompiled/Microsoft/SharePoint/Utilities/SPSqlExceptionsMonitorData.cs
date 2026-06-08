using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPSqlExceptionsMonitorData
{
	private int m_Count;

	private DateTime? m_StartTime = null;

	private Guid m_FirstCorrelationId;

	internal void Increment()
	{
		Interlocked.Add(ref m_Count, 1);
		if (m_StartTime.HasValue)
		{
			return;
		}
		lock (this)
		{
			if (!m_StartTime.HasValue)
			{
				m_StartTime = DateTime.UtcNow;
				m_FirstCorrelationId = ULS.CorrelationGetVisibleID();
			}
		}
	}

	internal int LogUsage(string key, DateTime logImportTime)
	{
		int result = 0;
		if (m_Count == 0)
		{
			return result;
		}
		try
		{
			SPUsageManager local = SPUsageManager.Local;
			if (local != null && local.LoggingEnabled)
			{
				SPSqlExceptionsUsageEntry sPSqlExceptionsUsageEntry = new SPSqlExceptionsUsageEntry();
				string[] array = key.Split(',');
				if (array.Length == 6)
				{
					sPSqlExceptionsUsageEntry.DataSource = array[0];
					sPSqlExceptionsUsageEntry.InitialCatalog = array[1];
					sPSqlExceptionsUsageEntry.UserID = array[2];
					sPSqlExceptionsUsageEntry.ExceptionNumber = int.Parse(array[3], CultureInfo.InvariantCulture);
					sPSqlExceptionsUsageEntry.Count = m_Count;
					sPSqlExceptionsUsageEntry.StartTime = m_StartTime.Value;
					sPSqlExceptionsUsageEntry.EndTime = DateTime.UtcNow;
					sPSqlExceptionsUsageEntry.User = "SPSqlExceptionsMonitorData";
					sPSqlExceptionsUsageEntry.CorrelationId = m_FirstCorrelationId;
					sPSqlExceptionsUsageEntry.Retried = bool.Parse(array[4]);
					sPSqlExceptionsUsageEntry.ProcessName = array[5];
					sPSqlExceptionsUsageEntry.TimestampUtc = logImportTime;
					local.LogUsage(sPSqlExceptionsUsageEntry);
				}
				else
				{
					ULS.SendTraceTag(1434573u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlExceptionsMonitorData.LogUsage: invalid key value");
				}
			}
			result = m_Count;
			lock (this)
			{
				m_Count = 0;
				m_StartTime = null;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1434574u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlExceptionsMonitorData.LogUsage: exception encountered: {0}", ex.ToString());
		}
		return result;
	}
}
