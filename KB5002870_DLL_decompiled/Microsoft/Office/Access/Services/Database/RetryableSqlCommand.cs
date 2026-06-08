using System.Data;
using System.Data.SqlClient;

namespace Microsoft.Office.Access.Services.Database;

internal sealed class RetryableSqlCommand : SecureSqlCommand
{
	private RetryableSqlSession m_sqlSession;

	internal override SqlTransaction Transaction
	{
		get
		{
			return base.Transaction;
		}
		set
		{
			base.Transaction = value;
			m_sqlSession.IsTransactionPresent = value != null;
		}
	}

	internal RetryableSqlCommand()
	{
	}

	internal RetryableSqlCommand(ISqlCommandGet commandGet, ISqlConnectionFactory sqlConnectionFactory)
		: base(commandGet)
	{
		m_sqlSession = new RetryableSqlSession(base.SqlCommand.Connection.ConnectionString, sqlConnectionFactory);
		m_sqlSession.MinimumCommandTimeout = commandGet.GetSqlCommand().CommandTimeout;
	}

	internal override object ExecuteScalar()
	{
		SecureSqlCommand.PublishSqlRequestSent();
		return m_sqlSession.ExecuteScalar(base.SqlCommand);
	}

	internal override SqlDataReader ExecuteReader()
	{
		SecureSqlCommand.PublishSqlRequestSent();
		return m_sqlSession.ExecuteReader(base.SqlCommand);
	}

	internal override SqlDataReader ExecuteReader(CommandBehavior behavior)
	{
		SecureSqlCommand.PublishSqlRequestSent();
		return m_sqlSession.ExecuteReader(base.SqlCommand, behavior);
	}

	internal override int Fill(DataSet dataset)
	{
		int result = m_sqlSession.Fill(dataset, base.SqlCommand);
		base.SqlCommand.Connection = m_sqlSession.GetCurrentSqlConnection();
		return result;
	}

	internal override int ExecuteNonQuery()
	{
		SecureSqlCommand.PublishSqlRequestSent();
		int result = m_sqlSession.ExecuteNonQuery(base.SqlCommand);
		base.SqlCommand.Connection = m_sqlSession.GetCurrentSqlConnection();
		return result;
	}

	internal int NonRetryableExecuteNonQuery()
	{
		SecureSqlCommand.PublishSqlRequestSent();
		return base.SqlCommand.ExecuteNonQuery();
	}
}
