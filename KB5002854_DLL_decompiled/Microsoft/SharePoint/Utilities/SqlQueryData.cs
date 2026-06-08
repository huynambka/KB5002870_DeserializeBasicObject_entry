using System;
using System.Collections;
using System.Diagnostics;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Diagnostics.Eventing;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SqlQueryData : IDisposable
{
	internal const string RawSqlText = "RawSqlText";

	private static readonly Guid recurseScopesForJobNameKillSwitch = new Guid("83306d38-8205-46d5-99dd-cd50a7655c52");

	private static readonly Guid recurseScopesWhenNoContextKillSwitch = new Guid("c82bb848-af40-4c95-aa53-fb8cd35dc31a");

	private Stopwatch m_Stopwatch = new Stopwatch();

	private static double s_MonitorableDuration = 1000.0;

	private ArrayList m_IOStatistics = new ArrayList();

	private int m_numLogicalReads;

	private long m_NumSqlPageReads;

	private string m_procedure;

	private double? m_Duration;

	private double m_ConnectionDuration;

	private int m_ConnectionExceptions;

	private int m_QueryExceptions;

	private int m_ExceptionNumber;

	private int m_Retries;

	private static int s_MaximumProcedureLength = 200;

	private bool m_hasLoggedIO;

	private SPMonitoredScope m_parentScope;

	internal SPMonitoredScope ParentScope
	{
		get
		{
			if (m_parentScope != null)
			{
				return m_parentScope;
			}
			return SPMonitoredScope.Current;
		}
	}

	public static double MonitorableDuration
	{
		get
		{
			object obj = SPThreadContext.Get("SQL_MONITORABLEDURATTION");
			if (obj != null)
			{
				return (double)obj;
			}
			return s_MonitorableDuration;
		}
		set
		{
			SPThreadContext.Set("SQL_MONITORABLEDURATTION", value);
			s_MonitorableDuration = value;
		}
	}

	public string Database { get; set; }

	public string Server { get; set; }

	public string Text { get; set; }

	public string CallStack { get; set; }

	public Guid ClientConnectionId { get; set; }

	public ArrayList IOStatistics => m_IOStatistics;

	public string Procedure
	{
		get
		{
			return m_procedure;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				m_procedure = "RawSqlText";
			}
			else
			{
				m_procedure = ((value.Length < s_MaximumProcedureLength) ? value : value.Substring(0, s_MaximumProcedureLength));
			}
		}
	}

	public int NumLogicalReads
	{
		get
		{
			return m_numLogicalReads;
		}
		set
		{
			m_numLogicalReads = value;
		}
	}

	public long NumSqlPageReads
	{
		get
		{
			return m_NumSqlPageReads;
		}
		set
		{
			m_NumSqlPageReads = value;
		}
	}

	public double Duration
	{
		get
		{
			if (!m_Duration.HasValue)
			{
				m_Duration = (double)m_Stopwatch.ElapsedTicks / SPExecutionTimeCounter.s_TicksPerMillisecond;
			}
			return m_Duration.Value;
		}
	}

	public double ConnectionDuration
	{
		get
		{
			return m_ConnectionDuration;
		}
		set
		{
			m_ConnectionDuration = value;
		}
	}

	public int ConnectionExceptions
	{
		get
		{
			return m_ConnectionExceptions;
		}
		set
		{
			m_ConnectionExceptions = value;
		}
	}

	public int QueryExceptions
	{
		get
		{
			return m_QueryExceptions;
		}
		set
		{
			m_QueryExceptions = value;
		}
	}

	public int ExceptionNumber
	{
		get
		{
			return m_ExceptionNumber;
		}
		set
		{
			m_ExceptionNumber = value;
		}
	}

	public int Retries
	{
		get
		{
			return m_Retries;
		}
		set
		{
			m_Retries = value;
		}
	}

	internal SqlQueryData(SPMonitoredScope parentScope)
		: this()
	{
		m_parentScope = parentScope;
	}

	public SqlQueryData()
	{
		m_Stopwatch.Start();
		Interlocked.Increment(ref SPSqlQueryCounter.s_QueryCounts);
	}

	internal SqlQueryData(string procedure, double duration, int numOfLogicalReads)
	{
		if (string.IsNullOrEmpty(procedure))
		{
			m_procedure = "RawSqlText";
		}
		else
		{
			m_procedure = ((procedure.Length < s_MaximumProcedureLength) ? procedure : procedure.Substring(0, s_MaximumProcedureLength));
		}
		m_Duration = duration;
		m_numLogicalReads = numOfLogicalReads;
	}

	public static void SaveToThreadContext(SqlQueryData data)
	{
		SPThreadContext.Set(data);
	}

	public void ResetTimer()
	{
		m_Stopwatch.Reset();
		m_Stopwatch.Start();
	}

	public static bool GetThreadLock(string lockName)
	{
		if (SPThreadContext.Get(lockName) != null)
		{
			ULS.SendTraceTag(34994205u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "The thread context is set for {0}. We will not log since we would recurse", lockName);
			return false;
		}
		SPThreadContext.Set(lockName, true);
		return true;
	}

	public static void ReleaseThreadLock(string lockName)
	{
		SPThreadContext.Set(lockName, null);
	}

	public static SqlQueryData GetFromThreadContext()
	{
		return SPThreadContext.GetWithoutCreating<SqlQueryData>();
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	public void RefreshIOStatistics()
	{
		if (m_hasLoggedIO)
		{
			return;
		}
		SPDiagnosticsEventProvider local = SPDiagnosticsEventProvider.Local;
		SPMonitoredScope parentScope = ParentScope;
		if (Procedure != null && parentScope != null && local != null)
		{
			string text = Procedure;
			int num = 256 - "SqlQuery".Length - "NumLogicalReads".Length;
			if (text.Length > num)
			{
				text = text.Substring(0, num);
			}
			local.WriteSPDiagnosticData(parentScope.ScopeId, DiagnosticsDataNamespaceFactory.GetSqlLQueryLogicalReads(text), NumLogicalReads);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object iOStatistic in IOStatistics)
			{
				stringBuilder.Append(iOStatistic.ToString());
			}
			local.WriteSPDiagnosticData(parentScope.ScopeId, DiagnosticsDataNamespaceFactory.GetSqlLQueryIOStatistics(text), stringBuilder.ToString());
		}
		m_hasLoggedIO = true;
	}

	private void Dispose(bool disposing)
	{
		m_Stopwatch.Stop();
		SPMonitoredScope parentScope = ParentScope;
		SPDiagnosticsEventProvider local = SPDiagnosticsEventProvider.Local;
		SPSqlQueryCounter.AddDataToScope(this, parentScope);
		if (Procedure != null && parentScope != null && local != null)
		{
			string text = Procedure;
			int num = 256 - "SqlQuery".Length - "NumLogicalReads".Length;
			if (text.Length > num)
			{
				text = text.Substring(0, num);
			}
			local.WriteSPDiagnosticData(parentScope.ScopeId, DiagnosticsDataNamespaceFactory.GetSqlQueryDuration(text), Duration);
			if (IOStatistics.Count > 0)
			{
				m_hasLoggedIO = true;
				local.WriteSPDiagnosticData(parentScope.ScopeId, DiagnosticsDataNamespaceFactory.GetSqlLQueryLogicalReads(text), NumLogicalReads);
				StringBuilder stringBuilder = new StringBuilder();
				foreach (object iOStatistic in IOStatistics)
				{
					stringBuilder.Append(iOStatistic.ToString());
				}
				local.WriteSPDiagnosticData(parentScope.ScopeId, DiagnosticsDataNamespaceFactory.GetSqlLQueryIOStatistics(text), stringBuilder.ToString());
			}
			if (!string.IsNullOrEmpty(CallStack))
			{
				local.WriteSPDiagnosticData(parentScope.ScopeId, DiagnosticsDataNamespaceFactory.GetSqlLQueryCallStack(text), CallStack);
			}
			if (!string.IsNullOrEmpty(Text))
			{
				local.WriteSPDiagnosticData(parentScope.ScopeId, DiagnosticsDataNamespaceFactory.GetSqlQueryText(text), Text.Trim());
			}
		}
		Interlocked.Decrement(ref SPSqlQueryCounter.s_QueryCounts);
		Interlocked.Add(ref SPSqlQueryCounter.s_QueryTotalExecutingTime, (int)Duration);
		Interlocked.Increment(ref SPSqlQueryCounter.s_FinishedQueries);
		if (disposing)
		{
			GC.SuppressFinalize(this);
		}
	}
}
