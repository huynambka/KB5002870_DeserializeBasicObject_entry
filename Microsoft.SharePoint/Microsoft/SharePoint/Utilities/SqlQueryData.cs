using System;
using System.Collections;
using System.Diagnostics;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Diagnostics.Eventing;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020F2 RID: 8434
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SqlQueryData : IDisposable
	{
		// Token: 0x1700630B RID: 25355
		// (get) Token: 0x06014AEE RID: 84718 RVA: 0x007FE34A File Offset: 0x007FC54A
		internal SPMonitoredScope ParentScope
		{
			get
			{
				if (this.m_parentScope != null)
				{
					return this.m_parentScope;
				}
				return SPMonitoredScope.Current;
			}
		}

		// Token: 0x1700630C RID: 25356
		// (get) Token: 0x06014AEF RID: 84719 RVA: 0x007FE360 File Offset: 0x007FC560
		// (set) Token: 0x06014AF0 RID: 84720 RVA: 0x007FE387 File Offset: 0x007FC587
		public static double MonitorableDuration
		{
			get
			{
				object obj = SPThreadContext.Get("SQL_MONITORABLEDURATTION");
				if (obj != null)
				{
					return (double)obj;
				}
				return SqlQueryData.s_MonitorableDuration;
			}
			set
			{
				SPThreadContext.Set("SQL_MONITORABLEDURATTION", value);
				SqlQueryData.s_MonitorableDuration = value;
			}
		}

		// Token: 0x1700630D RID: 25357
		// (get) Token: 0x06014AF1 RID: 84721 RVA: 0x007FE39F File Offset: 0x007FC59F
		// (set) Token: 0x06014AF2 RID: 84722 RVA: 0x007FE3A7 File Offset: 0x007FC5A7
		public string Database { get; set; }

		// Token: 0x1700630E RID: 25358
		// (get) Token: 0x06014AF3 RID: 84723 RVA: 0x007FE3B0 File Offset: 0x007FC5B0
		// (set) Token: 0x06014AF4 RID: 84724 RVA: 0x007FE3B8 File Offset: 0x007FC5B8
		public string Server { get; set; }

		// Token: 0x1700630F RID: 25359
		// (get) Token: 0x06014AF5 RID: 84725 RVA: 0x007FE3C1 File Offset: 0x007FC5C1
		// (set) Token: 0x06014AF6 RID: 84726 RVA: 0x007FE3C9 File Offset: 0x007FC5C9
		public string Text { get; set; }

		// Token: 0x17006310 RID: 25360
		// (get) Token: 0x06014AF7 RID: 84727 RVA: 0x007FE3D2 File Offset: 0x007FC5D2
		// (set) Token: 0x06014AF8 RID: 84728 RVA: 0x007FE3DA File Offset: 0x007FC5DA
		public string CallStack { get; set; }

		// Token: 0x17006311 RID: 25361
		// (get) Token: 0x06014AF9 RID: 84729 RVA: 0x007FE3E3 File Offset: 0x007FC5E3
		// (set) Token: 0x06014AFA RID: 84730 RVA: 0x007FE3EB File Offset: 0x007FC5EB
		public Guid ClientConnectionId { get; set; }

		// Token: 0x17006312 RID: 25362
		// (get) Token: 0x06014AFB RID: 84731 RVA: 0x007FE3F4 File Offset: 0x007FC5F4
		public ArrayList IOStatistics
		{
			get
			{
				return this.m_IOStatistics;
			}
		}

		// Token: 0x17006313 RID: 25363
		// (get) Token: 0x06014AFC RID: 84732 RVA: 0x007FE3FC File Offset: 0x007FC5FC
		// (set) Token: 0x06014AFD RID: 84733 RVA: 0x007FE404 File Offset: 0x007FC604
		public string Procedure
		{
			get
			{
				return this.m_procedure;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.m_procedure = "RawSqlText";
					return;
				}
				this.m_procedure = ((value.Length < SqlQueryData.s_MaximumProcedureLength) ? value : value.Substring(0, SqlQueryData.s_MaximumProcedureLength));
			}
		}

		// Token: 0x17006314 RID: 25364
		// (get) Token: 0x06014AFE RID: 84734 RVA: 0x007FE43C File Offset: 0x007FC63C
		// (set) Token: 0x06014AFF RID: 84735 RVA: 0x007FE444 File Offset: 0x007FC644
		public int NumLogicalReads
		{
			get
			{
				return this.m_numLogicalReads;
			}
			set
			{
				this.m_numLogicalReads = value;
			}
		}

		// Token: 0x17006315 RID: 25365
		// (get) Token: 0x06014B00 RID: 84736 RVA: 0x007FE44D File Offset: 0x007FC64D
		// (set) Token: 0x06014B01 RID: 84737 RVA: 0x007FE455 File Offset: 0x007FC655
		public long NumSqlPageReads
		{
			get
			{
				return this.m_NumSqlPageReads;
			}
			set
			{
				this.m_NumSqlPageReads = value;
			}
		}

		// Token: 0x17006316 RID: 25366
		// (get) Token: 0x06014B02 RID: 84738 RVA: 0x007FE45E File Offset: 0x007FC65E
		public double Duration
		{
			get
			{
				if (this.m_Duration == null)
				{
					this.m_Duration = new double?((double)this.m_Stopwatch.ElapsedTicks / SPExecutionTimeCounter.s_TicksPerMillisecond);
				}
				return this.m_Duration.Value;
			}
		}

		// Token: 0x17006317 RID: 25367
		// (get) Token: 0x06014B03 RID: 84739 RVA: 0x007FE495 File Offset: 0x007FC695
		// (set) Token: 0x06014B04 RID: 84740 RVA: 0x007FE49D File Offset: 0x007FC69D
		public double ConnectionDuration
		{
			get
			{
				return this.m_ConnectionDuration;
			}
			set
			{
				this.m_ConnectionDuration = value;
			}
		}

		// Token: 0x17006318 RID: 25368
		// (get) Token: 0x06014B05 RID: 84741 RVA: 0x007FE4A6 File Offset: 0x007FC6A6
		// (set) Token: 0x06014B06 RID: 84742 RVA: 0x007FE4AE File Offset: 0x007FC6AE
		public int ConnectionExceptions
		{
			get
			{
				return this.m_ConnectionExceptions;
			}
			set
			{
				this.m_ConnectionExceptions = value;
			}
		}

		// Token: 0x17006319 RID: 25369
		// (get) Token: 0x06014B07 RID: 84743 RVA: 0x007FE4B7 File Offset: 0x007FC6B7
		// (set) Token: 0x06014B08 RID: 84744 RVA: 0x007FE4BF File Offset: 0x007FC6BF
		public int QueryExceptions
		{
			get
			{
				return this.m_QueryExceptions;
			}
			set
			{
				this.m_QueryExceptions = value;
			}
		}

		// Token: 0x1700631A RID: 25370
		// (get) Token: 0x06014B09 RID: 84745 RVA: 0x007FE4C8 File Offset: 0x007FC6C8
		// (set) Token: 0x06014B0A RID: 84746 RVA: 0x007FE4D0 File Offset: 0x007FC6D0
		public int ExceptionNumber
		{
			get
			{
				return this.m_ExceptionNumber;
			}
			set
			{
				this.m_ExceptionNumber = value;
			}
		}

		// Token: 0x1700631B RID: 25371
		// (get) Token: 0x06014B0B RID: 84747 RVA: 0x007FE4D9 File Offset: 0x007FC6D9
		// (set) Token: 0x06014B0C RID: 84748 RVA: 0x007FE4E1 File Offset: 0x007FC6E1
		public int Retries
		{
			get
			{
				return this.m_Retries;
			}
			set
			{
				this.m_Retries = value;
			}
		}

		// Token: 0x06014B0D RID: 84749 RVA: 0x007FE4EA File Offset: 0x007FC6EA
		internal SqlQueryData(SPMonitoredScope parentScope)
			: this()
		{
			this.m_parentScope = parentScope;
		}

		// Token: 0x06014B0E RID: 84750 RVA: 0x007FE4F9 File Offset: 0x007FC6F9
		public SqlQueryData()
		{
			this.m_Stopwatch = new Stopwatch();
			this.m_IOStatistics = new ArrayList();
			base..ctor();
			this.m_Stopwatch.Start();
			Interlocked.Increment(ref SPSqlQueryCounter.s_QueryCounts);
		}

		// Token: 0x06014B0F RID: 84751 RVA: 0x007FE530 File Offset: 0x007FC730
		internal SqlQueryData(string procedure, double duration, int numOfLogicalReads)
		{
			this.m_Stopwatch = new Stopwatch();
			this.m_IOStatistics = new ArrayList();
			base..ctor();
			if (string.IsNullOrEmpty(procedure))
			{
				this.m_procedure = "RawSqlText";
			}
			else
			{
				this.m_procedure = ((procedure.Length < SqlQueryData.s_MaximumProcedureLength) ? procedure : procedure.Substring(0, SqlQueryData.s_MaximumProcedureLength));
			}
			this.m_Duration = new double?(duration);
			this.m_numLogicalReads = numOfLogicalReads;
		}

		// Token: 0x06014B10 RID: 84752 RVA: 0x007FE5A3 File Offset: 0x007FC7A3
		public static void SaveToThreadContext(SqlQueryData data)
		{
			SPThreadContext.Set<SqlQueryData>(data);
		}

		// Token: 0x06014B11 RID: 84753 RVA: 0x007FE5AB File Offset: 0x007FC7AB
		public void ResetTimer()
		{
			this.m_Stopwatch.Reset();
			this.m_Stopwatch.Start();
		}

		// Token: 0x06014B12 RID: 84754 RVA: 0x007FE5C4 File Offset: 0x007FC7C4
		public static bool GetThreadLock(string lockName)
		{
			if (SPThreadContext.Get(lockName) != null)
			{
				ULS.SendTraceTag(34994205U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "The thread context is set for {0}. We will not log since we would recurse", new object[] { lockName });
				return false;
			}
			SPThreadContext.Set(lockName, true);
			return true;
		}

		// Token: 0x06014B13 RID: 84755 RVA: 0x007FE60A File Offset: 0x007FC80A
		public static void ReleaseThreadLock(string lockName)
		{
			SPThreadContext.Set(lockName, null);
		}

		// Token: 0x06014B14 RID: 84756 RVA: 0x007FE613 File Offset: 0x007FC813
		public static SqlQueryData GetFromThreadContext()
		{
			return SPThreadContext.GetWithoutCreating<SqlQueryData>();
		}

		// Token: 0x06014B15 RID: 84757 RVA: 0x007FE61A File Offset: 0x007FC81A
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06014B16 RID: 84758 RVA: 0x007FE624 File Offset: 0x007FC824
		public void RefreshIOStatistics()
		{
			if (this.m_hasLoggedIO)
			{
				return;
			}
			SPDiagnosticsEventProvider local = SPDiagnosticsEventProvider.Local;
			SPMonitoredScope parentScope = this.ParentScope;
			if (this.Procedure != null && parentScope != null && local != null)
			{
				string text = this.Procedure;
				int num = 256 - "SqlQuery".Length - "NumLogicalReads".Length;
				if (text.Length > num)
				{
					text = text.Substring(0, num);
				}
				local.WriteSPDiagnosticData(parentScope.ScopeId, DiagnosticsDataNamespaceFactory.GetSqlLQueryLogicalReads(text), this.NumLogicalReads);
				StringBuilder stringBuilder = new StringBuilder();
				foreach (object obj in this.IOStatistics)
				{
					stringBuilder.Append(obj.ToString());
				}
				local.WriteSPDiagnosticData(parentScope.ScopeId, DiagnosticsDataNamespaceFactory.GetSqlLQueryIOStatistics(text), stringBuilder.ToString());
			}
			this.m_hasLoggedIO = true;
		}

		// Token: 0x06014B17 RID: 84759 RVA: 0x007FE730 File Offset: 0x007FC930
		private void Dispose(bool disposing)
		{
			this.m_Stopwatch.Stop();
			SPMonitoredScope parentScope = this.ParentScope;
			SPDiagnosticsEventProvider local = SPDiagnosticsEventProvider.Local;
			SPSqlQueryCounter.AddDataToScope(this, parentScope);
			if (this.Procedure != null && parentScope != null && local != null)
			{
				string text = this.Procedure;
				int num = 256 - "SqlQuery".Length - "NumLogicalReads".Length;
				if (text.Length > num)
				{
					text = text.Substring(0, num);
				}
				local.WriteSPDiagnosticData(parentScope.ScopeId, DiagnosticsDataNamespaceFactory.GetSqlQueryDuration(text), this.Duration);
				if (this.IOStatistics.Count > 0)
				{
					this.m_hasLoggedIO = true;
					local.WriteSPDiagnosticData(parentScope.ScopeId, DiagnosticsDataNamespaceFactory.GetSqlLQueryLogicalReads(text), this.NumLogicalReads);
					StringBuilder stringBuilder = new StringBuilder();
					foreach (object obj in this.IOStatistics)
					{
						stringBuilder.Append(obj.ToString());
					}
					local.WriteSPDiagnosticData(parentScope.ScopeId, DiagnosticsDataNamespaceFactory.GetSqlLQueryIOStatistics(text), stringBuilder.ToString());
				}
				if (!string.IsNullOrEmpty(this.CallStack))
				{
					local.WriteSPDiagnosticData(parentScope.ScopeId, DiagnosticsDataNamespaceFactory.GetSqlLQueryCallStack(text), this.CallStack);
				}
				if (!string.IsNullOrEmpty(this.Text))
				{
					local.WriteSPDiagnosticData(parentScope.ScopeId, DiagnosticsDataNamespaceFactory.GetSqlQueryText(text), this.Text.Trim());
				}
			}
			Interlocked.Decrement(ref SPSqlQueryCounter.s_QueryCounts);
			Interlocked.Add(ref SPSqlQueryCounter.s_QueryTotalExecutingTime, (int)this.Duration);
			Interlocked.Increment(ref SPSqlQueryCounter.s_FinishedQueries);
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x0400D790 RID: 55184
		internal const string RawSqlText = "RawSqlText";

		// Token: 0x0400D791 RID: 55185
		private static readonly Guid recurseScopesForJobNameKillSwitch = new Guid("83306d38-8205-46d5-99dd-cd50a7655c52");

		// Token: 0x0400D792 RID: 55186
		private static readonly Guid recurseScopesWhenNoContextKillSwitch = new Guid("c82bb848-af40-4c95-aa53-fb8cd35dc31a");

		// Token: 0x0400D793 RID: 55187
		private Stopwatch m_Stopwatch;

		// Token: 0x0400D794 RID: 55188
		private static double s_MonitorableDuration = 1000.0;

		// Token: 0x0400D795 RID: 55189
		private ArrayList m_IOStatistics;

		// Token: 0x0400D796 RID: 55190
		private int m_numLogicalReads;

		// Token: 0x0400D797 RID: 55191
		private long m_NumSqlPageReads;

		// Token: 0x0400D798 RID: 55192
		private string m_procedure;

		// Token: 0x0400D799 RID: 55193
		private double? m_Duration;

		// Token: 0x0400D79A RID: 55194
		private double m_ConnectionDuration;

		// Token: 0x0400D79B RID: 55195
		private int m_ConnectionExceptions;

		// Token: 0x0400D79C RID: 55196
		private int m_QueryExceptions;

		// Token: 0x0400D79D RID: 55197
		private int m_ExceptionNumber;

		// Token: 0x0400D79E RID: 55198
		private int m_Retries;

		// Token: 0x0400D79F RID: 55199
		private static int s_MaximumProcedureLength = 200;

		// Token: 0x0400D7A0 RID: 55200
		private bool m_hasLoggedIO;

		// Token: 0x0400D7A1 RID: 55201
		private SPMonitoredScope m_parentScope;
	}
}
