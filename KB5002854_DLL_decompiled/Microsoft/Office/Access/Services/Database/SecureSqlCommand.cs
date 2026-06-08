using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using Microsoft.Office.Access.Services.Notifications;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

public class SecureSqlCommand : IDisposable
{
	internal interface ISqlCommandGet
	{
		SqlCommand GetSqlCommand();
	}

	internal interface ISqlCommandSet
	{
		void SetSqlCommand(SqlCommand command);
	}

	private enum IndentifierProcessingState
	{
		NotProcessing,
		Processing,
		WaitingForIdentifierToFinish
	}

	private SqlCommand m_command;

	private Stopwatch m_stopwatch;

	private long m_commandExecutionTime;

	internal SqlString CommandText
	{
		get
		{
			return SqlString.ValueAsConstant(this);
		}
		set
		{
			m_command.CommandText = value.ToString();
		}
	}

	internal string InnerCommandText => m_command.CommandText;

	internal int CommandTimeout
	{
		get
		{
			return m_command.CommandTimeout;
		}
		set
		{
			m_command.CommandTimeout = value;
		}
	}

	internal CommandType CommandType
	{
		get
		{
			return m_command.CommandType;
		}
		set
		{
			m_command.CommandType = value;
		}
	}

	internal virtual SqlTransaction Transaction
	{
		get
		{
			return m_command.Transaction;
		}
		set
		{
			m_command.Transaction = value;
		}
	}

	internal SqlConnection Connection
	{
		get
		{
			return m_command.Connection;
		}
		set
		{
			m_command.Connection = value;
		}
	}

	internal SqlParameterCollection Parameters => m_command.Parameters;

	protected SqlCommand SqlCommand => m_command;

	internal long CommandExecutionTimeInMilliseconds => m_commandExecutionTime;

	internal string CommandTextForUsageDB => (CommandType == CommandType.StoredProcedure) ? InnerCommandText : RemoveIndentifiersFromSQL(InnerCommandText);

	internal SecureSqlCommand()
	{
		m_command = new SqlCommand();
		m_stopwatch = new Stopwatch();
	}

	internal SecureSqlCommand(ISqlCommandGet commandGet)
		: this(commandGet.GetSqlCommand())
	{
	}

	private SecureSqlCommand(SqlCommand command)
	{
		m_command = command;
		m_stopwatch = new Stopwatch();
	}

	internal void SetInternalCommand(ISqlCommandSet commandSet)
	{
		commandSet.SetSqlCommand(m_command);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			m_command.Dispose();
		}
	}

	internal static void PublishSqlRequestSent()
	{
		PublishNotification("SqlTelemetry.RequestSent", ULS.CorrelationGetVisibleID());
	}

	internal SecureSqlCommand Clone()
	{
		return new SecureSqlCommand(m_command.Clone());
	}

	internal virtual void PreExecuteCommandActions()
	{
		m_stopwatch.Start();
	}

	internal virtual void PostExecuteCommandActions()
	{
		m_stopwatch.Stop();
		m_commandExecutionTime = m_stopwatch.ElapsedMilliseconds;
		m_stopwatch.Reset();
	}

	internal virtual object ExecuteScalar()
	{
		PublishSqlRequestSent();
		return m_command.ExecuteScalar();
	}

	internal virtual SqlDataReader ExecuteReader()
	{
		PublishSqlRequestSent();
		return m_command.ExecuteReader();
	}

	internal virtual SqlDataReader ExecuteReader(CommandBehavior behavior)
	{
		PublishSqlRequestSent();
		return m_command.ExecuteReader(behavior);
	}

	internal virtual int ExecuteNonQuery()
	{
		PublishSqlRequestSent();
		return m_command.ExecuteNonQuery();
	}

	internal virtual IAsyncResult BeginExecuteNonQuery(AsyncCallback result, SecureSqlCommand command)
	{
		PublishSqlRequestSent();
		return m_command.BeginExecuteNonQuery(result, command);
	}

	internal virtual int EndExecuteNonQuery(IAsyncResult asyncResult)
	{
		return m_command.EndExecuteNonQuery(asyncResult);
	}

	internal virtual int Fill(DataSet dataset)
	{
		using SecureSqlDataAdapter secureSqlDataAdapter = new SecureSqlDataAdapter();
		secureSqlDataAdapter.SelectCommand = this;
		return secureSqlDataAdapter.Fill(dataset);
	}

	internal void SetCommandText(SqlString commandText, CommandType commandType)
	{
		m_command.CommandType = commandType;
		m_command.Parameters.Clear();
		CommandText = commandText;
	}

	private static string RemoveIndentifiersFromSQL(string sqlStatement)
	{
		if (sqlStatement == null)
		{
			return sqlStatement;
		}
		int num = ((sqlStatement.Length < 4000) ? sqlStatement.Length : 4000);
		char[] array = new char[num];
		IndentifierProcessingState indentifierProcessingState = IndentifierProcessingState.NotProcessing;
		for (int i = 0; i < num; i++)
		{
			char c = sqlStatement[i];
			switch (indentifierProcessingState)
			{
			case IndentifierProcessingState.NotProcessing:
				if (c == '\'')
				{
					indentifierProcessingState = IndentifierProcessingState.Processing;
				}
				array[i] = c;
				break;
			case IndentifierProcessingState.Processing:
				if (c == '\'')
				{
					indentifierProcessingState = IndentifierProcessingState.WaitingForIdentifierToFinish;
					array[i] = c;
				}
				else
				{
					array[i] = '*';
				}
				break;
			case IndentifierProcessingState.WaitingForIdentifierToFinish:
				if (c == '\'')
				{
					indentifierProcessingState = IndentifierProcessingState.Processing;
					array[i - 1] = '*';
					array[i] = '*';
				}
				else
				{
					indentifierProcessingState = IndentifierProcessingState.NotProcessing;
					array[i] = c;
				}
				break;
			}
		}
		return new string(array);
	}

	private static void PublishNotification(string id, params object[] data)
	{
		NotificationServiceProvider.GetNotificationService()?.Publish(new TestHelperNotification(id, data));
	}
}
