using System;

namespace Microsoft.Office.Access.Services.Database;

internal class RetryableSqlConnection : SecureSqlConnection
{
	private ISqlConnectionFactory m_sqlConnectionFactory;

	internal RetryableSqlConnection()
		: this(null)
	{
		m_sqlConnectionFactory = null;
	}

	internal RetryableSqlConnection(string connectionString)
		: base(connectionString)
	{
		m_sqlConnectionFactory = null;
	}

	internal override SecureSqlCommand CreateCommand()
	{
		if (m_sqlConnectionFactory == null)
		{
			throw new InvalidOperationException("RetryableSqlConnection.CreateCommand: The ISqlConnectionFactory for this RetryableConnection is not Set. Call SetSqlConnectionFactory() function before you CreateCommand");
		}
		return new RetryableSqlCommand(this, m_sqlConnectionFactory);
	}

	internal void SetSqlConnectionFactory(ISqlConnectionFactory sqlConnectionFactory)
	{
		m_sqlConnectionFactory = sqlConnectionFactory;
	}
}
