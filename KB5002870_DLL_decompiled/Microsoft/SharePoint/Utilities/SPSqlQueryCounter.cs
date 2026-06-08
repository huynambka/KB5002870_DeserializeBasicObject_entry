using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPSqlQueryCounter : ISPRTScopedPerformanceMonitor, ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization, IFlexibleMonitor
{
	private int m_MaxAllowedQueries;

	internal static int s_MaxQueriesToRecord = 50;

	internal static int s_QueryCounts;

	internal static int s_QueryTotalExecutingTime;

	internal static int s_FinishedQueries;

	private ConcurrentQueue<SqlQueryData> m_SqlQueries = new ConcurrentQueue<SqlQueryData>();

	private int m_TotalQueryCount;

	private int m_TotalQueryDuration;

	private int m_TotalConnectionDuration;

	private int m_TotalConnectionExceptions;

	private int m_TotalQueryExceptions;

	private int m_LastExceptionNumber;

	private int m_TotalRetries;

	private string m_SlowestQueryDatabase;

	private string m_SlowestQueryServer;

	private int m_SlowestQueryDuration;

	private static string s_Name = SPResource.GetString(SPGlobal.ServerCulture, "SPSqlQueryCounterName");

	public static int QueryCounts => s_QueryCounts;

	public static int QueryTotalExecutingTime => s_QueryTotalExecutingTime;

	public static int FinishedQueries => s_FinishedQueries;

	public virtual string Name => s_Name;

	public virtual object Value => TotalQueryCount;

	public virtual string ValueFieldName => "SqlQueryCount";

	public string Description => SPResource.GetString(SPGlobal.ServerCulture, "SPSqlQueryCounterDescription");

	public bool ValueIsExcessive => TotalQueryCount > m_MaxAllowedQueries;

	bool ISPRTScopedPerformanceMonitor.ValueIsEgregious => TotalQueryCount > Math.Max(1, m_MaxAllowedQueries) * 5;

	public IList<SqlQueryData> SqlQueries => new List<SqlQueryData>(m_SqlQueries);

	public int TotalQueryCount => m_TotalQueryCount;

	internal IProducerConsumerCollection<SqlQueryData> UpdatableSqlQueries => m_SqlQueries;

	public long TotalDuration => m_TotalQueryDuration;

	public long TotalConnectionDuration => m_TotalConnectionDuration;

	public long TotalConnectionExceptions => m_TotalConnectionExceptions;

	public long TotalQueryExceptions => m_TotalQueryExceptions;

	public long LastExceptionNumber => m_LastExceptionNumber;

	public long TotalRetries => m_TotalRetries;

	public string SlowestQueryDatabase => m_SlowestQueryDatabase;

	public string SlowestQueryServer => m_SlowestQueryServer;

	public long SlowestQueryDuration => m_SlowestQueryDuration;

	public string Namespace => "SqlQuery";

	public IList<KeyValuePair<string, object>> NameValuePairs
	{
		get
		{
			IList<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
			list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SqlQueryTotalDuration, TotalDuration));
			list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SqlQueryCount, TotalQueryCount));
			return list;
		}
	}

	public string RenderValueForWeb()
	{
		StringBuilder sb = new StringBuilder();
		sb.Append("<table>");
		int num = 0;
		foreach (SqlQueryData sqlQuery in m_SqlQueries)
		{
			num++;
			int num2 = -1;
			if (!string.IsNullOrEmpty(sqlQuery.Text))
			{
				num2 = sqlQuery.Text.IndexOf('\'');
			}
			string text;
			if (num2 == -1)
			{
				text = "Q" + num;
			}
			else
			{
				num2++;
				int num3 = Math.Min(20, sqlQuery.Text.Length - num2);
				int num4 = sqlQuery.Text.IndexOfAny(new char[2] { ' ', '\'' }, num2 + num3);
				num3 = Math.Max(num3, num4 - num2);
				text = sqlQuery.Text.Substring(num2, num3).Trim().TrimEnd('\'');
			}
			if (string.IsNullOrEmpty(sqlQuery.Text) || string.IsNullOrEmpty(sqlQuery.CallStack))
			{
				sb.AppendFormat("<tr><td>{0}</td><td nowrap><span title=\"{2}\">{1:0.00} ms</span></td></tr>", SPEncode.ScriptEncode(SPEncode.HtmlEncode(text)), sqlQuery.Duration, SPEncode.HtmlEncode(Description));
				continue;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string iOStatistic in sqlQuery.IOStatistics)
			{
				stringBuilder.Append(iOStatistic + "\n");
			}
			SPCallCounter.RenderPopupLink(ref sb, text, string.Format(CultureInfo.InvariantCulture, "{0:0.00} ms", new object[1] { sqlQuery.Duration }), Description, SPResource.GetString(SPGlobal.ServerCulture, "DevDashSqlWindowTitle"), sqlQuery.Text, sqlQuery.CallStack, "IO Stats", stringBuilder.ToString());
		}
		sb.Append("</table>");
		return sb.ToString();
	}

	public static void Reset()
	{
		s_QueryTotalExecutingTime = 0;
		s_FinishedQueries = 0;
	}

	public SPSqlQueryCounter()
		: this(2)
	{
	}

	public SPSqlQueryCounter(int maxAllowedQueries)
	{
		m_MaxAllowedQueries = maxAllowedQueries;
	}

	public SPSqlQueryCounter(int maxAllowedQueries, double monitorableDuration)
	{
		m_MaxAllowedQueries = maxAllowedQueries;
		SPThreadContext.Set("SQL_MONITORABLEDURATTION", monitorableDuration);
	}

	internal void Add(SqlQueryData data)
	{
		if (m_SqlQueries.Count < s_MaxQueriesToRecord)
		{
			m_SqlQueries.Enqueue(data);
		}
		Interlocked.Increment(ref m_TotalQueryCount);
		Interlocked.Add(ref m_TotalQueryDuration, Convert.ToInt32(data.Duration, CultureInfo.InvariantCulture));
		Interlocked.Add(ref m_TotalConnectionDuration, Convert.ToInt32(data.ConnectionDuration, CultureInfo.InvariantCulture));
		Interlocked.Add(ref m_TotalConnectionExceptions, Convert.ToInt32(data.ConnectionExceptions, CultureInfo.InvariantCulture));
		Interlocked.Add(ref m_TotalQueryExceptions, Convert.ToInt32(data.QueryExceptions, CultureInfo.InvariantCulture));
		Interlocked.Exchange(ref m_LastExceptionNumber, Convert.ToInt32(data.ExceptionNumber, CultureInfo.InvariantCulture));
		Interlocked.Add(ref m_TotalRetries, Convert.ToInt32(data.Retries, CultureInfo.InvariantCulture));
		if ((double)m_SlowestQueryDuration < data.Duration)
		{
			m_SlowestQueryDuration = Convert.ToInt32(data.Duration, CultureInfo.InvariantCulture);
			m_SlowestQueryDatabase = data.Database;
			m_SlowestQueryServer = data.Server;
		}
	}

	internal void Add(int queryCount, int queryDuration)
	{
		Interlocked.Add(ref m_TotalQueryCount, queryCount);
		Interlocked.Add(ref m_TotalQueryDuration, queryDuration);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx))
		{
			foreach (SqlQueryData sqlQuery in m_SqlQueries)
			{
				if (sqlQuery.NumLogicalReads > 0)
				{
					ULS.SendTraceTag(1714907193u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.VerboseEx, "SQL IO Estimate: Procedure {0}, Total Logical Reads {1}.", sqlQuery.Procedure, sqlQuery.NumLogicalReads);
				}
			}
		}
		SPThreadContext.Set("SQL_MONITORABLEDURATTION", null);
		if (disposing)
		{
			GC.SuppressFinalize(this);
		}
	}

	internal static void AddDataToScope(SqlQueryData data, SPMonitoredScope scope)
	{
		while (scope != null)
		{
			scope.GetMonitor<SPSqlQueryCounter>()?.Add(data);
			scope.GetMonitor<SPSqlQueryTimer>()?.Add(data);
			scope = scope.Parent;
		}
	}

	internal static void AddDataToScope(int count, int duration, SPMonitoredScope scope)
	{
		while (scope != null)
		{
			scope.GetMonitor<SPSqlQueryCounter>()?.Add(count, duration);
			scope.GetMonitor<SPSqlQueryTimer>()?.Add(count, duration);
			scope = scope.Parent;
		}
	}
}
