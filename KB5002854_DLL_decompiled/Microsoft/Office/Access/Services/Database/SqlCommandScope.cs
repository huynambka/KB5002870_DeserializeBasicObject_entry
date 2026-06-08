using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal abstract class SqlCommandScope : CommandScope
{
	public SecureSqlConnection Connection
	{
		get
		{
			if (m_connectionScope == null)
			{
				return null;
			}
			return (m_connectionScope as ElevatedSqlConnectionScope).Connection;
		}
	}

	internal SqlCommandScope(ElevatedSqlConnectionScope connectionScope)
		: base(connectionScope)
	{
	}

	public virtual SecureSqlCommand CreateCommand()
	{
		return CreateCommand(CommandTimeout);
	}

	public virtual SecureSqlCommand CreateCommand(int commandTimeout)
	{
		SecureSqlCommand secureSqlCommand = Connection.CreateCommand();
		secureSqlCommand.CommandTimeout = commandTimeout;
		return secureSqlCommand;
	}

	protected override void ExecuteReader(string script, ExecuteReaderDelegate readerDelegate)
	{
		using SecureSqlCommand secureSqlCommand = Connection.CreateCommand();
		secureSqlCommand.CommandTimeout = CommandTimeout;
		secureSqlCommand.CommandText = SqlString.Format(script);
		using SqlDataReader reader = secureSqlCommand.ExecuteReaderLogged(this);
		readerDelegate(reader);
	}

	protected override void Revert()
	{
		if (Connection.State != ConnectionState.Open)
		{
			ULS.SendTraceTag(1384645u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "SQL connection is unexpectedly in the '{0}' state. Security context may not be reverted.", Connection.State.ToString());
		}
	}
}
