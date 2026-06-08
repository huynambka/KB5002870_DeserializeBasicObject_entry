using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Threading;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class ParallelQuery
{
	private class ExecutionInfo
	{
		public readonly CountdownEvent Countdown;

		public readonly ConcurrentBag<Exception> Exceptions;

		public readonly SqlSession Session;

		public readonly SqlCommand Command;

		public ExecutionInfo(CountdownEvent countdown, ConcurrentBag<Exception> exceptions, SqlSession session, SqlCommand command)
		{
			Countdown = countdown;
			Exceptions = exceptions;
			Session = session;
			Command = command;
		}
	}

	private DataTable dt;

	private object tableLock;

	public ParallelQuery()
	{
		tableLock = new object();
	}

	public void ExecuteNonQuery(IList<SqlSession> sessions, SqlCommand command)
	{
		if (sessions.Count < 1)
		{
			return;
		}
		ConcurrentBag<Exception> exceptions = new ConcurrentBag<Exception>();
		CountdownEvent countdownEvent = new CountdownEvent(sessions.Count);
		foreach (SqlSession session in sessions)
		{
			ExecutionInfo state = new ExecutionInfo(countdownEvent, exceptions, session, command);
			ThreadPool.QueueUserWorkItem(ExecuteNonQueryOnSession, state);
		}
		countdownEvent.Wait();
		ThrowThreadExceptions(exceptions);
	}

	public DataTable ExecuteReader(IList<SqlSession> sessions, SqlCommand command)
	{
		if (dt != null)
		{
			dt.Dispose();
			dt = null;
		}
		dt = new DataTable();
		dt.Locale = CultureInfo.InvariantCulture;
		if (sessions.Count < 1)
		{
			return dt;
		}
		ConcurrentBag<Exception> exceptions = new ConcurrentBag<Exception>();
		CountdownEvent countdownEvent = new CountdownEvent(sessions.Count);
		foreach (SqlSession session in sessions)
		{
			ExecutionInfo state = new ExecutionInfo(countdownEvent, exceptions, session, command);
			ThreadPool.QueueUserWorkItem(ExecuteReaderOnSession, state);
		}
		countdownEvent.Wait();
		ThrowThreadExceptions(exceptions);
		return dt;
	}

	public DataTable ExecuteReader(CrawlStoreCollection crawlStores, SqlCommand command)
	{
		IList<SqlSession> list = new List<SqlSession>();
		foreach (CrawlStore item in (IEnumerable<CrawlStore>)crawlStores)
		{
			if (item != null && (SPPersistedObject)(object)item.Database != (SPPersistedObject)null && item.Database.SqlSession != null)
			{
				list.Add(item.Database.SqlSession);
			}
		}
		return ExecuteReader(list, command);
	}

	private void ThrowThreadExceptions(ConcurrentBag<Exception> exceptions)
	{
		if (exceptions.Count == 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(StringResourceManager.GetString(LocStringId.CrawlLog_ParallelQueryThreadException_ExceptionMessage));
		int num = 0;
		foreach (Exception exception in exceptions)
		{
			num++;
			stringBuilder.AppendLine(string.Format(StringResourceManager.GetString(LocStringId.CrawlLog_ExceptionOrdinalLabel_ExceptionMessage), num));
			stringBuilder.AppendLine(exception.ToString());
			stringBuilder.AppendLine();
		}
		throw new Exception(stringBuilder.ToString());
	}

	private void ExecuteNonQueryOnSession(object o)
	{
		if (!(o is ExecutionInfo executionInfo))
		{
			throw new ArgumentException($"ExecuteNonQueryOnSession expected object to be of type ExecutionInfo.  Instead, it was of type '{o.GetType()}'");
		}
		try
		{
			using SqlCommand sqlCommand = executionInfo.Command.Clone();
			executionInfo.Session.ExecuteNonQuery(sqlCommand);
			ULS.SendTraceTag(4253279u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ExecuteNonQueryOnSession with command '{0}' and connection string '{1}'.", sqlCommand.CommandText, executionInfo.Session.ConnectionString);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4253280u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ExecuteNonQueryOnSession caught exception {0}. Adding this to the ExecutionInfo instance and returning.", ex.ToString());
			executionInfo.Exceptions.Add(ex);
		}
		finally
		{
			executionInfo.Countdown.Signal();
		}
	}

	private void ExecuteReaderOnSession(object o)
	{
		if (!(o is ExecutionInfo executionInfo))
		{
			throw new ArgumentException($"ExecuteReaderOnSession expected object to be of type ExecutionInfo.  Instead, it was of type '{o.GetType()}'");
		}
		try
		{
			using SqlCommand sqlCommand = executionInfo.Command.Clone();
			using DataReaderAdapter dataReaderAdapter = new DataReaderAdapter();
			using SqlDataReader dataReader = executionInfo.Session.ExecuteReader(sqlCommand);
			lock (tableLock)
			{
				dataReaderAdapter.FillFromReader(dt, dataReader);
			}
			ULS.SendTraceTag(4253282u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ExecuteReaderOnSession with command '{0}' and connection string '{1}'.", sqlCommand.CommandText, executionInfo.Session.ConnectionString);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4253283u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "ExecuteReaderOnSession caught exception {0}. Adding this to the ExecutionInfo instance and returning.", ex.ToString());
			executionInfo.Exceptions.Add(ex);
		}
		finally
		{
			executionInfo.Countdown.Signal();
		}
	}
}
