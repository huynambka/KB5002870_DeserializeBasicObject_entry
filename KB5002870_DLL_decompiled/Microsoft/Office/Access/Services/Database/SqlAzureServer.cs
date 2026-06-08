using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal class SqlAzureServer : SqlServer
{
	internal class SqlAzureDatabaseCollection : SqlDatabaseCollection
	{
		internal override string RenameDatabaseScript => SqlUtil.ReadSqlScript("SqlAzureRenameDatabase.sql");

		internal SqlAzureDatabaseCollection(SqlAzureServer server)
			: base(server)
		{
		}

		public override IDatabase Get(IDatabaseConfiguration databaseConfiguration)
		{
			return new SqlAzureDatabase(Server as SqlAzureServer, databaseConfiguration);
		}

		internal override void SetSingleMode(string databaseName)
		{
			ULS.SendTraceTag(7663706u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlAzureServer.SetSingleMode: ServerName='{0}'; DatabaseName='{1}'. Operation is not supported by SQL Azure server. Skipping", Server.Name, databaseName);
		}

		internal override SqlString GetCreateDatabaseQuery(IDatabaseConfiguration configuration)
		{
			SqlString sqlString = ((!string.IsNullOrEmpty(configuration.Collation)) ? SqlString.Format(" COLLATE {0}", SqlString.SafeVariableName(configuration.Collation)) : SqlString.Empty);
			SqlString sqlString2 = ((!string.IsNullOrEmpty(configuration.DatabaseSize)) ? SqlString.ValueAsConstant(ServerDatabaseCollection.ValidateSize(configuration.DatabaseSize)) : SqlString.ValueAsConstant(1));
			return SqlString.Format("SET NOCOUNT ON;\r\nGO\r\nCREATE DATABASE {0}{1} (MAXSIZE = {2} GB, EDITION = 'Web')\r\nGO", SqlString.SafeVariableName(configuration.DatabaseName), sqlString, sqlString2);
		}
	}

	internal class SqlAzureLoginCollection : SqlLoginCollection
	{
		internal SqlAzureLoginCollection(SqlAzureServer server)
			: base(server)
		{
		}

		internal override SqlString GetLoginOptions(byte[] sid)
		{
			if (sid == null)
			{
				return SqlString.Empty;
			}
			return SqlString.Constant(", SID = ") + SqlString.ValueAsConstant(sid);
		}
	}

	public override ServerType Type => ServerType.SqlAzure;

	public override IDatabaseCollection Databases => new SqlAzureDatabaseCollection(this);

	public override ILoginCollection Logins => new SqlAzureLoginCollection(this);

	internal SqlAzureServer(IDatabaseServerConfiguration configuration, SecureSqlConnection connection = null)
		: base(configuration, connection)
	{
	}

	protected override bool UserHasPrivilegeInternal(ServerPrivileges privilege)
	{
		ULS.SendTraceTag(7663705u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SqlAzureServer.UserHasPrivilege: ServerName='{0}'; Privilege='{1}'. We do not check privileges for SQL Azure Servers. Skipping", base.Name, privilege);
		return true;
	}
}
