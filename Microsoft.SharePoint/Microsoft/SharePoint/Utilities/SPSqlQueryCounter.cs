using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020F3 RID: 8435
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPSqlQueryCounter : ISPRTScopedPerformanceMonitor, ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization, IFlexibleMonitor
	{
		// Token: 0x1700631C RID: 25372
		// (get) Token: 0x06014B19 RID: 84761 RVA: 0x007FE92C File Offset: 0x007FCB2C
		public static int QueryCounts
		{
			get
			{
				return SPSqlQueryCounter.s_QueryCounts;
			}
		}

		// Token: 0x1700631D RID: 25373
		// (get) Token: 0x06014B1A RID: 84762 RVA: 0x007FE933 File Offset: 0x007FCB33
		public static int QueryTotalExecutingTime
		{
			get
			{
				return SPSqlQueryCounter.s_QueryTotalExecutingTime;
			}
		}

		// Token: 0x1700631E RID: 25374
		// (get) Token: 0x06014B1B RID: 84763 RVA: 0x007FE93A File Offset: 0x007FCB3A
		public static int FinishedQueries
		{
			get
			{
				return SPSqlQueryCounter.s_FinishedQueries;
			}
		}

		// Token: 0x1700631F RID: 25375
		// (get) Token: 0x06014B1C RID: 84764 RVA: 0x007FE941 File Offset: 0x007FCB41
		public virtual string Name
		{
			get
			{
				return SPSqlQueryCounter.s_Name;
			}
		}

		// Token: 0x17006320 RID: 25376
		// (get) Token: 0x06014B1D RID: 84765 RVA: 0x007FE948 File Offset: 0x007FCB48
		public virtual object Value
		{
			get
			{
				return this.TotalQueryCount;
			}
		}

		// Token: 0x17006321 RID: 25377
		// (get) Token: 0x06014B1E RID: 84766 RVA: 0x007FE955 File Offset: 0x007FCB55
		public virtual string ValueFieldName
		{
			get
			{
				return "SqlQueryCount";
			}
		}

		// Token: 0x17006322 RID: 25378
		// (get) Token: 0x06014B1F RID: 84767 RVA: 0x007FE95C File Offset: 0x007FCB5C
		public string Description
		{
			get
			{
				return SPResource.GetString(SPGlobal.ServerCulture, "SPSqlQueryCounterDescription", new object[0]);
			}
		}

		// Token: 0x17006323 RID: 25379
		// (get) Token: 0x06014B20 RID: 84768 RVA: 0x007FE973 File Offset: 0x007FCB73
		public bool ValueIsExcessive
		{
			get
			{
				return this.TotalQueryCount > this.m_MaxAllowedQueries;
			}
		}

		// Token: 0x17006324 RID: 25380
		// (get) Token: 0x06014B21 RID: 84769 RVA: 0x007FE983 File Offset: 0x007FCB83
		bool ISPRTScopedPerformanceMonitor.ValueIsEgregious
		{
			get
			{
				return this.TotalQueryCount > Math.Max(1, this.m_MaxAllowedQueries) * 5;
			}
		}

		// Token: 0x17006325 RID: 25381
		// (get) Token: 0x06014B22 RID: 84770 RVA: 0x007FE99B File Offset: 0x007FCB9B
		public IList<SqlQueryData> SqlQueries
		{
			get
			{
				return new List<SqlQueryData>(this.m_SqlQueries);
			}
		}

		// Token: 0x17006326 RID: 25382
		// (get) Token: 0x06014B23 RID: 84771 RVA: 0x007FE9A8 File Offset: 0x007FCBA8
		public int TotalQueryCount
		{
			get
			{
				return this.m_TotalQueryCount;
			}
		}

		// Token: 0x17006327 RID: 25383
		// (get) Token: 0x06014B24 RID: 84772 RVA: 0x007FE9B0 File Offset: 0x007FCBB0
		internal IProducerConsumerCollection<SqlQueryData> UpdatableSqlQueries
		{
			get
			{
				return this.m_SqlQueries;
			}
		}

		// Token: 0x17006328 RID: 25384
		// (get) Token: 0x06014B25 RID: 84773 RVA: 0x007FE9B8 File Offset: 0x007FCBB8
		public long TotalDuration
		{
			get
			{
				return (long)this.m_TotalQueryDuration;
			}
		}

		// Token: 0x17006329 RID: 25385
		// (get) Token: 0x06014B26 RID: 84774 RVA: 0x007FE9C1 File Offset: 0x007FCBC1
		public long TotalConnectionDuration
		{
			get
			{
				return (long)this.m_TotalConnectionDuration;
			}
		}

		// Token: 0x1700632A RID: 25386
		// (get) Token: 0x06014B27 RID: 84775 RVA: 0x007FE9CA File Offset: 0x007FCBCA
		public long TotalConnectionExceptions
		{
			get
			{
				return (long)this.m_TotalConnectionExceptions;
			}
		}

		// Token: 0x1700632B RID: 25387
		// (get) Token: 0x06014B28 RID: 84776 RVA: 0x007FE9D3 File Offset: 0x007FCBD3
		public long TotalQueryExceptions
		{
			get
			{
				return (long)this.m_TotalQueryExceptions;
			}
		}

		// Token: 0x1700632C RID: 25388
		// (get) Token: 0x06014B29 RID: 84777 RVA: 0x007FE9DC File Offset: 0x007FCBDC
		public long LastExceptionNumber
		{
			get
			{
				return (long)this.m_LastExceptionNumber;
			}
		}

		// Token: 0x1700632D RID: 25389
		// (get) Token: 0x06014B2A RID: 84778 RVA: 0x007FE9E5 File Offset: 0x007FCBE5
		public long TotalRetries
		{
			get
			{
				return (long)this.m_TotalRetries;
			}
		}

		// Token: 0x1700632E RID: 25390
		// (get) Token: 0x06014B2B RID: 84779 RVA: 0x007FE9EE File Offset: 0x007FCBEE
		public string SlowestQueryDatabase
		{
			get
			{
				return this.m_SlowestQueryDatabase;
			}
		}

		// Token: 0x1700632F RID: 25391
		// (get) Token: 0x06014B2C RID: 84780 RVA: 0x007FE9F6 File Offset: 0x007FCBF6
		public string SlowestQueryServer
		{
			get
			{
				return this.m_SlowestQueryServer;
			}
		}

		// Token: 0x17006330 RID: 25392
		// (get) Token: 0x06014B2D RID: 84781 RVA: 0x007FE9FE File Offset: 0x007FCBFE
		public long SlowestQueryDuration
		{
			get
			{
				return (long)this.m_SlowestQueryDuration;
			}
		}

		// Token: 0x06014B2E RID: 84782 RVA: 0x007FEA08 File Offset: 0x007FCC08
		public string RenderValueForWeb()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<table>");
			int num = 0;
			foreach (SqlQueryData sqlQueryData in this.m_SqlQueries)
			{
				num++;
				int num2 = -1;
				if (!string.IsNullOrEmpty(sqlQueryData.Text))
				{
					num2 = sqlQueryData.Text.IndexOf('\'');
				}
				string text;
				if (num2 == -1)
				{
					text = "Q" + num;
				}
				else
				{
					num2++;
					int num3 = Math.Min(20, sqlQueryData.Text.Length - num2);
					int num4 = sqlQueryData.Text.IndexOfAny(new char[] { ' ', '\'' }, num2 + num3);
					num3 = Math.Max(num3, num4 - num2);
					text = sqlQueryData.Text.Substring(num2, num3).Trim().TrimEnd(new char[] { '\'' });
				}
				if (string.IsNullOrEmpty(sqlQueryData.Text) || string.IsNullOrEmpty(sqlQueryData.CallStack))
				{
					stringBuilder.AppendFormat("<tr><td>{0}</td><td nowrap><span title=\"{2}\">{1:0.00} ms</span></td></tr>", SPEncode.ScriptEncode(SPEncode.HtmlEncode(text)), sqlQueryData.Duration, SPEncode.HtmlEncode(this.Description));
				}
				else
				{
					StringBuilder stringBuilder2 = new StringBuilder();
					foreach (object obj in sqlQueryData.IOStatistics)
					{
						string text2 = (string)obj;
						stringBuilder2.Append(text2 + "\n");
					}
					SPCallCounter.RenderPopupLink(ref stringBuilder, text, string.Format(CultureInfo.InvariantCulture, "{0:0.00} ms", new object[] { sqlQueryData.Duration }), this.Description, SPResource.GetString(SPGlobal.ServerCulture, "DevDashSqlWindowTitle", new object[0]), sqlQueryData.Text, sqlQueryData.CallStack, "IO Stats", stringBuilder2.ToString());
				}
			}
			stringBuilder.Append("</table>");
			return stringBuilder.ToString();
		}

		// Token: 0x06014B2F RID: 84783 RVA: 0x007FEC60 File Offset: 0x007FCE60
		public static void Reset()
		{
			SPSqlQueryCounter.s_QueryTotalExecutingTime = 0;
			SPSqlQueryCounter.s_FinishedQueries = 0;
		}

		// Token: 0x06014B30 RID: 84784 RVA: 0x007FEC6E File Offset: 0x007FCE6E
		public SPSqlQueryCounter()
			: this(2)
		{
		}

		// Token: 0x06014B31 RID: 84785 RVA: 0x007FEC77 File Offset: 0x007FCE77
		public SPSqlQueryCounter(int maxAllowedQueries)
		{
			this.m_SqlQueries = new ConcurrentQueue<SqlQueryData>();
			base..ctor();
			this.m_MaxAllowedQueries = maxAllowedQueries;
		}

		// Token: 0x06014B32 RID: 84786 RVA: 0x007FEC91 File Offset: 0x007FCE91
		public SPSqlQueryCounter(int maxAllowedQueries, double monitorableDuration)
		{
			this.m_SqlQueries = new ConcurrentQueue<SqlQueryData>();
			base..ctor();
			this.m_MaxAllowedQueries = maxAllowedQueries;
			SPThreadContext.Set("SQL_MONITORABLEDURATTION", monitorableDuration);
		}

		// Token: 0x06014B33 RID: 84787 RVA: 0x007FECBC File Offset: 0x007FCEBC
		internal void Add(SqlQueryData data)
		{
			if (this.m_SqlQueries.Count < SPSqlQueryCounter.s_MaxQueriesToRecord)
			{
				this.m_SqlQueries.Enqueue(data);
			}
			Interlocked.Increment(ref this.m_TotalQueryCount);
			Interlocked.Add(ref this.m_TotalQueryDuration, Convert.ToInt32(data.Duration, CultureInfo.InvariantCulture));
			Interlocked.Add(ref this.m_TotalConnectionDuration, Convert.ToInt32(data.ConnectionDuration, CultureInfo.InvariantCulture));
			Interlocked.Add(ref this.m_TotalConnectionExceptions, Convert.ToInt32(data.ConnectionExceptions, CultureInfo.InvariantCulture));
			Interlocked.Add(ref this.m_TotalQueryExceptions, Convert.ToInt32(data.QueryExceptions, CultureInfo.InvariantCulture));
			Interlocked.Exchange(ref this.m_LastExceptionNumber, Convert.ToInt32(data.ExceptionNumber, CultureInfo.InvariantCulture));
			Interlocked.Add(ref this.m_TotalRetries, Convert.ToInt32(data.Retries, CultureInfo.InvariantCulture));
			if ((double)this.m_SlowestQueryDuration < data.Duration)
			{
				this.m_SlowestQueryDuration = Convert.ToInt32(data.Duration, CultureInfo.InvariantCulture);
				this.m_SlowestQueryDatabase = data.Database;
				this.m_SlowestQueryServer = data.Server;
			}
		}

		// Token: 0x06014B34 RID: 84788 RVA: 0x007FEDFB File Offset: 0x007FCFFB
		internal void Add(int queryCount, int queryDuration)
		{
			Interlocked.Add(ref this.m_TotalQueryCount, queryCount);
			Interlocked.Add(ref this.m_TotalQueryDuration, queryDuration);
		}

		// Token: 0x06014B35 RID: 84789 RVA: 0x007FEE17 File Offset: 0x007FD017
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06014B36 RID: 84790 RVA: 0x007FEE20 File Offset: 0x007FD020
		protected virtual void Dispose(bool disposing)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx))
			{
				foreach (SqlQueryData sqlQueryData in this.m_SqlQueries)
				{
					if (sqlQueryData.NumLogicalReads > 0)
					{
						ULS.SendTraceTag(1714907193U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx, "SQL IO Estimate: Procedure {0}, Total Logical Reads {1}.", new object[] { sqlQueryData.Procedure, sqlQueryData.NumLogicalReads });
					}
				}
			}
			SPThreadContext.Set("SQL_MONITORABLEDURATTION", null);
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x17006331 RID: 25393
		// (get) Token: 0x06014B37 RID: 84791 RVA: 0x007FEECC File Offset: 0x007FD0CC
		public string Namespace
		{
			get
			{
				return "SqlQuery";
			}
		}

		// Token: 0x17006332 RID: 25394
		// (get) Token: 0x06014B38 RID: 84792 RVA: 0x007FEED4 File Offset: 0x007FD0D4
		public IList<KeyValuePair<string, object>> NameValuePairs
		{
			get
			{
				return new List<KeyValuePair<string, object>>
				{
					new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SqlQueryTotalDuration, this.TotalDuration),
					new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SqlQueryCount, this.TotalQueryCount)
				};
			}
		}

		// Token: 0x06014B39 RID: 84793 RVA: 0x007FEF20 File Offset: 0x007FD120
		internal static void AddDataToScope(SqlQueryData data, SPMonitoredScope scope)
		{
			while (scope != null)
			{
				SPSqlQueryCounter spsqlQueryCounter = scope.GetMonitor<SPSqlQueryCounter>();
				if (spsqlQueryCounter != null)
				{
					spsqlQueryCounter.Add(data);
				}
				spsqlQueryCounter = scope.GetMonitor<SPSqlQueryTimer>();
				if (spsqlQueryCounter != null)
				{
					spsqlQueryCounter.Add(data);
				}
				scope = scope.Parent;
			}
		}

		// Token: 0x06014B3A RID: 84794 RVA: 0x007FEF5C File Offset: 0x007FD15C
		internal static void AddDataToScope(int count, int duration, SPMonitoredScope scope)
		{
			while (scope != null)
			{
				SPSqlQueryCounter spsqlQueryCounter = scope.GetMonitor<SPSqlQueryCounter>();
				if (spsqlQueryCounter != null)
				{
					spsqlQueryCounter.Add(count, duration);
				}
				spsqlQueryCounter = scope.GetMonitor<SPSqlQueryTimer>();
				if (spsqlQueryCounter != null)
				{
					spsqlQueryCounter.Add(count, duration);
				}
				scope = scope.Parent;
			}
		}

		// Token: 0x0400D7A7 RID: 55207
		private int m_MaxAllowedQueries;

		// Token: 0x0400D7A8 RID: 55208
		internal static int s_MaxQueriesToRecord = 50;

		// Token: 0x0400D7A9 RID: 55209
		internal static int s_QueryCounts;

		// Token: 0x0400D7AA RID: 55210
		internal static int s_QueryTotalExecutingTime;

		// Token: 0x0400D7AB RID: 55211
		internal static int s_FinishedQueries;

		// Token: 0x0400D7AC RID: 55212
		private ConcurrentQueue<SqlQueryData> m_SqlQueries;

		// Token: 0x0400D7AD RID: 55213
		private int m_TotalQueryCount;

		// Token: 0x0400D7AE RID: 55214
		private int m_TotalQueryDuration;

		// Token: 0x0400D7AF RID: 55215
		private int m_TotalConnectionDuration;

		// Token: 0x0400D7B0 RID: 55216
		private int m_TotalConnectionExceptions;

		// Token: 0x0400D7B1 RID: 55217
		private int m_TotalQueryExceptions;

		// Token: 0x0400D7B2 RID: 55218
		private int m_LastExceptionNumber;

		// Token: 0x0400D7B3 RID: 55219
		private int m_TotalRetries;

		// Token: 0x0400D7B4 RID: 55220
		private string m_SlowestQueryDatabase;

		// Token: 0x0400D7B5 RID: 55221
		private string m_SlowestQueryServer;

		// Token: 0x0400D7B6 RID: 55222
		private int m_SlowestQueryDuration;

		// Token: 0x0400D7B7 RID: 55223
		private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPSqlQueryCounterName", new object[0]);
	}
}
