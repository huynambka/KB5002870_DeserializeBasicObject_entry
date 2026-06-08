using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020D0 RID: 8400
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPSqlExceptionsMonitorData
	{
		// Token: 0x060149F4 RID: 84468 RVA: 0x007FAA28 File Offset: 0x007F8C28
		internal void Increment()
		{
			Interlocked.Add(ref this.m_Count, 1);
			if (this.m_StartTime == null)
			{
				lock (this)
				{
					if (this.m_StartTime == null)
					{
						this.m_StartTime = new DateTime?(DateTime.UtcNow);
						this.m_FirstCorrelationId = ULS.CorrelationGetVisibleID();
					}
				}
			}
		}

		// Token: 0x060149F5 RID: 84469 RVA: 0x007FAAA0 File Offset: 0x007F8CA0
		internal int LogUsage(string key, DateTime logImportTime)
		{
			int num = 0;
			if (this.m_Count == 0)
			{
				return num;
			}
			try
			{
				SPUsageManager local = SPUsageManager.Local;
				if (local != null && local.LoggingEnabled)
				{
					SPSqlExceptionsUsageEntry spsqlExceptionsUsageEntry = new SPSqlExceptionsUsageEntry();
					string[] array = key.Split(new char[] { ',' });
					if (array.Length == 6)
					{
						spsqlExceptionsUsageEntry.DataSource = array[0];
						spsqlExceptionsUsageEntry.InitialCatalog = array[1];
						spsqlExceptionsUsageEntry.UserID = array[2];
						spsqlExceptionsUsageEntry.ExceptionNumber = int.Parse(array[3], CultureInfo.InvariantCulture);
						spsqlExceptionsUsageEntry.Count = this.m_Count;
						spsqlExceptionsUsageEntry.StartTime = this.m_StartTime.Value;
						spsqlExceptionsUsageEntry.EndTime = DateTime.UtcNow;
						spsqlExceptionsUsageEntry.User = "SPSqlExceptionsMonitorData";
						spsqlExceptionsUsageEntry.CorrelationId = this.m_FirstCorrelationId;
						spsqlExceptionsUsageEntry.Retried = bool.Parse(array[4]);
						spsqlExceptionsUsageEntry.ProcessName = array[5];
						spsqlExceptionsUsageEntry.TimestampUtc = logImportTime;
						local.LogUsage(spsqlExceptionsUsageEntry);
					}
					else
					{
						ULS.SendTraceTag(1434573U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlExceptionsMonitorData.LogUsage: invalid key value");
					}
				}
				num = this.m_Count;
				lock (this)
				{
					this.m_Count = 0;
					this.m_StartTime = null;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1434574U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "SPSqlExceptionsMonitorData.LogUsage: exception encountered: {0}", new object[] { ex.ToString() });
			}
			return num;
		}

		// Token: 0x0400D72B RID: 55083
		private int m_Count;

		// Token: 0x0400D72C RID: 55084
		private DateTime? m_StartTime = null;

		// Token: 0x0400D72D RID: 55085
		private Guid m_FirstCorrelationId;
	}
}
