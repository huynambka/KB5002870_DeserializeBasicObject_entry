using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Data;

namespace Microsoft.Office.Server.Search.Administration;

internal class AsyncSqlSession : SqlSession
{
	internal AsyncSqlSession(SqlSession sessionInner)
		: base(sessionInner)
	{
		base.AsynchronousProcessing = true;
	}

	internal IAsyncResult BeginExecuteReader(object state, AsyncCallback callback, SqlCommand command, CommandBehavior behavior)
	{
		if (command == null)
		{
			throw new ArgumentNullException("command");
		}
		AsyncReaderRequest asyncReaderRequest = null;
		OnExecuteReader(ref behavior);
		SqlConnection sqlConnection = OpenConnection();
		try
		{
			OnPreExecuteCommand(command);
			command.Connection = sqlConnection;
			asyncReaderRequest = new AsyncReaderRequest(state, sqlConnection, command, callback);
			AsyncCallback callback2 = OnExecuteAsyncReader;
			IAsyncResult ready = command.BeginExecuteReader(callback2, asyncReaderRequest, behavior);
			asyncReaderRequest.SetReady(ready);
			return asyncReaderRequest;
		}
		catch (Exception exception)
		{
			try
			{
				LogException(exception, command);
			}
			finally
			{
				command.Connection = null;
				CloseConnection(sqlConnection);
			}
			throw;
		}
	}

	internal IAsyncResult BeginExecuteNonQuery(object state, AsyncCallback callback, SqlCommand command)
	{
		if (command == null)
		{
			throw new ArgumentNullException("command");
		}
		AsyncReaderRequest asyncReaderRequest = null;
		SqlConnection sqlConnection = OpenConnection();
		try
		{
			OnPreExecuteCommand(command);
			command.Connection = sqlConnection;
			asyncReaderRequest = new AsyncReaderRequest(state, sqlConnection, command, callback);
			AsyncCallback callback2 = OnExecuteAsyncReader;
			IAsyncResult ready = command.BeginExecuteNonQuery(callback2, asyncReaderRequest);
			asyncReaderRequest.SetReady(ready);
			return asyncReaderRequest;
		}
		catch (Exception exception)
		{
			try
			{
				LogException(exception, command);
			}
			finally
			{
				command.Connection = null;
				CloseConnection(sqlConnection);
			}
			throw;
		}
	}

	protected override void OnExecuteReader(ref CommandBehavior behavior)
	{
		base.OnExecuteReader(ref behavior);
	}

	protected override void OnPreExecuteCommand(SqlCommand command)
	{
		base.OnPreExecuteCommand(command);
	}

	private void OnExecuteAsyncReader(IAsyncResult ar)
	{
		AsyncReaderRequest asyncReaderRequest = (AsyncReaderRequest)ar.AsyncState;
		if (asyncReaderRequest == null)
		{
			return;
		}
		try
		{
			asyncReaderRequest.MakeCallback();
		}
		finally
		{
			if (asyncReaderRequest.IsCallbackSet)
			{
				if (asyncReaderRequest.Command != null)
				{
					asyncReaderRequest.Command.Dispose();
					asyncReaderRequest.Command = null;
				}
				asyncReaderRequest.Dispose();
			}
		}
		if (asyncReaderRequest.IsCallbackSet)
		{
			CloseConnection(asyncReaderRequest.Connection);
		}
	}

	internal static SqlDataReader EndExecuteReader(IAsyncResult ar)
	{
		SqlDataReader result = null;
		if (ar is AsyncReaderRequest asyncReaderRequest)
		{
			try
			{
				SqlCommand command = asyncReaderRequest.Command;
				IAsyncResult innerResult = asyncReaderRequest.InnerResult;
				result = command.EndExecuteReader(innerResult);
			}
			finally
			{
				asyncReaderRequest.Dispose();
			}
		}
		return result;
	}

	internal static int EndExecuteNonQuery(IAsyncResult ar)
	{
		int result = 0;
		if (ar is AsyncReaderRequest asyncReaderRequest)
		{
			try
			{
				SqlCommand command = asyncReaderRequest.Command;
				IAsyncResult innerResult = asyncReaderRequest.InnerResult;
				result = command.EndExecuteNonQuery(innerResult);
			}
			finally
			{
				asyncReaderRequest.Connection.Close();
				asyncReaderRequest.Dispose();
			}
		}
		return result;
	}

	internal static void WaitAllAsyncResults(ICollection<IAsyncResult> AsyncResults)
	{
		foreach (IAsyncResult AsyncResult in AsyncResults)
		{
			AsyncResult.AsyncWaitHandle.WaitOne();
		}
	}
}
