using System.Data;

namespace Microsoft.Office.Access.Services.Database;

internal class SterlingDatabase : SqlAzureDatabase
{
	internal SterlingDatabase(SterlingServer server, IDatabaseConfiguration configuration)
		: base(server, configuration)
	{
	}

	protected override void SetRecursiveTriggersInternal()
	{
		using SecureSqlCommand secureSqlCommand = base.Connection.CreateCommand();
		secureSqlCommand.CommandText = SqlString.Format("ALTER DATABASE {0} SET RECURSIVE_TRIGGERS ON;", SqlString.Identifier(base.Name));
		secureSqlCommand.ExecuteNonQuery();
	}

	protected override void UpdateCollationInternal(string collation)
	{
		using SecureSqlCommand secureSqlCommand = base.Server.Connection.CreateCommand();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = SqlString.Format("ALTER DATABASE {0} COLLATE {1}", SqlString.Identifier(base.Name), SqlString.SafeVariableName(collation));
		secureSqlCommand.ExecuteNonQueryLogged();
	}
}
