using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Utilities;

namespace Microsoft.Office.Project.Server.Data;

internal sealed class SqlDatabaseManager
{
	private class SqlServerLoginAndDatabaseUser : SqlServerLogin
	{
		private readonly string _name;

		public string UserName => _name;

		protected SqlServerLoginAndDatabaseUser(SqlServerLogin login, string userName)
			: base(login)
		{
			if (login == null)
			{
				throw new ArgumentNullException("login");
			}
			if (string.IsNullOrEmpty(userName))
			{
				throw new ArgumentException("Cannot create database user with with null or empty name", "userName");
			}
			_name = userName;
		}

		public static SqlServerLoginAndDatabaseUser GetInstance(SqlServerLogin login, string userName)
		{
			return new SqlServerLoginAndDatabaseUser(login, userName);
		}

		public override string ToString()
		{
			if (UserName.Equals(base.LoginName, StringComparison.InvariantCultureIgnoreCase))
			{
				return base.ToString();
			}
			return string.Format(CultureInfo.InvariantCulture, "[{0}] for login {1}", new object[2]
			{
				UserName,
				base.ToString()
			});
		}

		public SqlCommand GetCommandForAddingUserToRole(SqlDatabaseRole role, out SqlParameter userExistsOnDatabase, out SqlParameter resultParam)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "DECLARE {0} NVARCHAR(128)", new object[1] { SqlServerLogin.UserNameParamName });
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("SET @operationResult = 1");
			stringBuilder.AppendLine("SET @userExists = 0");
			stringBuilder.AppendLine(SqlServerLogin.SelectUserNameForSidSqlStatement);
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n                IF {0} IS NOT NULL\r\n                BEGIN\r\n                   SET @userExists = 1\r\n                   IF NOT EXISTS (SELECT members.principal_id FROM sys.database_role_members membership\r\n                                                          JOIN sys.database_principals roles ON roles.principal_id = membership.role_principal_id AND roles.name = @roleName\r\n                                                          JOIN sys.database_principals members ON members.principal_id = membership.member_principal_id and members.sid = {1})\r\n                   BEGIN\r\n                       EXECUTE @operationResult = sp_addrolemember @roleName, {0}\r\n                   END\r\n                   ELSE\r\n                   BEGIN\r\n                       SET @operationResult = 0\r\n                   END\r\n                END", new object[2]
			{
				SqlServerLogin.UserNameParamName,
				SqlServerLogin.LoginSidParamName
			});
			SqlCommand sqlCommand = new SqlCommand(stringBuilder.ToString());
			sqlCommand.Parameters.Add("@roleName", SqlDbType.NVarChar, 128).Value = role.ToString();
			sqlCommand.Parameters.Add(SqlServerLogin.LoginSidParamName, SqlDbType.VarBinary, 85).Value = _sid;
			resultParam = sqlCommand.Parameters.Add("@operationResult", SqlDbType.Int);
			resultParam.Direction = ParameterDirection.Output;
			userExistsOnDatabase = sqlCommand.Parameters.Add("@userExists", SqlDbType.Int);
			userExistsOnDatabase.Direction = ParameterDirection.Output;
			return sqlCommand;
		}

		public SqlCommand GetCommandForDroppingUserFromRole(SqlDatabaseRole role, out SqlParameter resultParam)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "DECLARE {0} NVARCHAR(128)", new object[1] { SqlServerLogin.UserNameParamName });
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("SET @operationResult = 0");
			stringBuilder.AppendLine(SqlServerLogin.SelectUserNameForSidSqlStatement);
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\r\n                IF {0} IS NOT NULL\r\n                BEGIN\r\n                   IF EXISTS (SELECT members.principal_id FROM sys.database_role_members membership\r\n                                                          JOIN sys.database_principals roles ON roles.principal_id = membership.role_principal_id AND roles.name = @roleName\r\n                                                          JOIN sys.database_principals members ON members.principal_id = membership.member_principal_id and members.sid = {1})\r\n                   BEGIN\r\n                       EXECUTE @operationResult = sp_droprolemember @roleName, {0}\r\n                   END\r\n                END", new object[2]
			{
				SqlServerLogin.UserNameParamName,
				SqlServerLogin.LoginSidParamName
			});
			SqlCommand sqlCommand = new SqlCommand(stringBuilder.ToString());
			sqlCommand.Parameters.Add("@roleName", SqlDbType.NVarChar, 128).Value = role.ToString();
			sqlCommand.Parameters.Add(SqlServerLogin.LoginSidParamName, SqlDbType.VarBinary, 85).Value = _sid;
			resultParam = sqlCommand.Parameters.Add("@operationResult", SqlDbType.Int);
			resultParam.Direction = ParameterDirection.Output;
			return sqlCommand;
		}
	}

	private const string DefaultSchema = "dbo";

	private static readonly TimeSpan DefaultLongCommandTimeout = TimeSpan.Zero;

	private string m_Name;

	private string m_FullName;

	private SqlServerManager m_ServerManager;

	private SqlSession m_Session;

	private bool m_IntegratedSecurity;

	public SqlServerManager ServerManager => m_ServerManager;

	public bool Exists => m_ServerManager.Exists(m_Name);

	public bool IsEmpty
	{
		get
		{
			using SqlCommand sqlCommand = new SqlCommand("if exists (select top 1 null from dbo.sysobjects where (objectproperty(id, 'IsMsShipped') = 0) and ((type = 'U') or (type = 'P') or (type = 'FN'))) set @is_empty = 0 else set @is_empty = 1");
			sqlCommand.CommandType = CommandType.Text;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@is_empty", SqlDbType.Bit);
			sqlParameter.Direction = ParameterDirection.Output;
			m_Session.ExecuteNonQuery(sqlCommand);
			return (bool)sqlParameter.Value;
		}
	}

	public bool IntegratedSecurity => m_IntegratedSecurity;

	public string FullName => m_FullName;

	public SqlCollation Collation
	{
		get
		{
			return new SqlCollation((string)GetProperty("Collation"));
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			ULS.SendTraceTag(1701721188u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Setting collation to '{0}' in database '{1}'.", value.ToString(), FullName);
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "alter database {0} collate {1}", new object[2]
				{
					SqlSession.QuoteIdentifier(m_Name),
					value.ToString()
				});
				m_Session.ExecuteNonQuery(sqlCommand);
			}
			ULS.SendTraceTag(1701721189u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Set collation to '{0}' in database '{1}'.", value.ToString(), FullName);
		}
	}

	public bool ArithmeticAbort
	{
		get
		{
			if ((int)GetProperty("IsArithmeticAbortEnabled") != 1)
			{
				return false;
			}
			return true;
		}
		set
		{
			SetOption("arithabort", value ? "on" : "off");
		}
	}

	public bool TruncateLogOnCheckpoint
	{
		get
		{
			if (string.Compare((string)GetProperty("Recovery"), "simple", StringComparison.OrdinalIgnoreCase) != 0)
			{
				return false;
			}
			return true;
		}
		set
		{
			SetOption("recovery", value ? "simple" : "full");
		}
	}

	public SqlDatabaseManager(string server, string database)
		: this(server, database, null, null)
	{
	}

	public SqlDatabaseManager(string server, string database, string user, string password)
	{
		if (server == null)
		{
			throw new ArgumentNullException("server");
		}
		if (database == null)
		{
			throw new ArgumentNullException("database");
		}
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder
		{
			DataSource = server,
			InitialCatalog = database
		};
		if (user == null || user.Trim().Length == 0)
		{
			sqlConnectionStringBuilder.IntegratedSecurity = true;
		}
		else
		{
			user = WindowsSecurity.GetNT4AccountName(user);
			sqlConnectionStringBuilder.UserID = user;
			sqlConnectionStringBuilder.Password = password;
		}
		Initialize(sqlConnectionStringBuilder);
	}

	private SqlDatabaseManager(SqlConnectionStringBuilder connectionStringBuilder)
	{
		if (connectionStringBuilder == null)
		{
			throw new ArgumentNullException("connectionStringBuilder");
		}
		if (connectionStringBuilder.DataSource == null || connectionStringBuilder.DataSource.Length == 0)
		{
			throw new ArgumentException(StringResourceManager.GetString("Exception_SqlDatabaseManager_cs0"), "connectionStringBuilder");
		}
		if (connectionStringBuilder.InitialCatalog == null || connectionStringBuilder.InitialCatalog.Length == 0)
		{
			throw new ArgumentException(StringResourceManager.GetString("Exception_SqlDatabaseManager_cs1"), "connectionStringBuilder");
		}
		Initialize(connectionStringBuilder);
	}

	private void Initialize(SqlConnectionStringBuilder connectionStringBuilder)
	{
		connectionStringBuilder.Pooling = false;
		m_Name = connectionStringBuilder.InitialCatalog;
		m_FullName = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { connectionStringBuilder.DataSource, m_Name });
		m_Session = new SqlSession(connectionStringBuilder.ConnectionString);
		m_ServerManager = SqlServerManager.FromConnectionString(connectionStringBuilder.ConnectionString);
		m_IntegratedSecurity = connectionStringBuilder.IntegratedSecurity;
	}

	public static SqlDatabaseManager FromConnectionString(string connectionString)
	{
		if (connectionString == null)
		{
			throw new ArgumentNullException("connectionString");
		}
		SqlConnectionStringBuilder connectionStringBuilder = new SqlConnectionStringBuilder(connectionString);
		return new SqlDatabaseManager(connectionStringBuilder);
	}

	public void Create()
	{
		Create(DefaultLongCommandTimeout, null);
	}

	public void Create(TimeSpan timeout)
	{
		Create(timeout, null);
	}

	public void Create(SqlCollation collation)
	{
		Create(DefaultLongCommandTimeout, collation);
	}

	public void Create(TimeSpan timeout, SqlCollation collation)
	{
		if (timeout.TotalSeconds > 2147483647.0)
		{
			throw new ArgumentOutOfRangeException("timeout");
		}
		ULS.SendTraceTag(1701720948u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Creating database '{0}'.", FullName);
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "create database {0}", new object[1] { SqlSession.QuoteIdentifier(m_Name) });
			if (collation != null)
			{
				sqlCommand.CommandText = sqlCommand.CommandText + " collate " + collation.ToString();
			}
			sqlCommand.CommandTimeout = (int)timeout.TotalSeconds;
			m_ServerManager.Session.ExecuteNonQuery(sqlCommand);
		}
		ULS.SendTraceTag(1701720949u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Created database '{0}'.", FullName);
	}

	public void Drop()
	{
		Drop(DefaultLongCommandTimeout);
	}

	public void Drop(TimeSpan timeout)
	{
		if (timeout.TotalSeconds > 2147483647.0)
		{
			throw new ArgumentOutOfRangeException("timeout");
		}
		ULS.SendTraceTag(1701720950u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Dropping database '{0}'.", FullName);
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "alter database {0} set single_user with rollback immediate drop database {0}", new object[1] { SqlSession.QuoteIdentifier(m_Name) });
			sqlCommand.CommandTimeout = (int)timeout.TotalSeconds;
			m_ServerManager.Session.ExecuteNonQuery(sqlCommand);
		}
		ULS.SendTraceTag(1701720951u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Dropped database '{0}'.", FullName);
	}

	public void AddRole(string role)
	{
		if (role == null)
		{
			throw new ArgumentNullException("role");
		}
		ULS.SendTraceTag(1701720952u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Adding role '{0}' in database '{1}'.", role, FullName);
		using (SqlCommand sqlCommand = new SqlCommand("sp_addrole"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@rolename", SqlDbType.NVarChar, 128);
			sqlParameter.Value = role;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter2.Direction = ParameterDirection.ReturnValue;
			m_Session.ExecuteNonQuery(sqlCommand);
			if ((int)sqlParameter2.Value != 0)
			{
				throw new DatabaseException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("StoredProcedureException"), new object[2]
				{
					(int)sqlParameter2.Value,
					sqlCommand.CommandText
				}));
			}
		}
		ULS.SendTraceTag(1701720953u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Added role '{0}' to database '{1}'.", role, FullName);
	}

	public void DropRole(string role)
	{
		if (role == null)
		{
			throw new ArgumentNullException("role");
		}
		ULS.SendTraceTag(1701720954u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Dropping role '{0}' from database '{1}'.", role, FullName);
		using (SqlCommand sqlCommand = new SqlCommand("sp_droprole"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@rolename", SqlDbType.NVarChar, 128);
			sqlParameter.Value = role;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter2.Direction = ParameterDirection.ReturnValue;
			m_Session.ExecuteNonQuery(sqlCommand);
			if ((int)sqlParameter2.Value != 0)
			{
				throw new DatabaseException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("StoredProcedureException"), new object[2]
				{
					(int)sqlParameter2.Value,
					sqlCommand.CommandText
				}));
			}
		}
		ULS.SendTraceTag(1701721136u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Dropped role '{0}' from database '{1}'.", role, FullName);
	}

	public void ChangeOwner(string user)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		ULS.SendTraceTag(1701721137u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Changing owner of database '{0}' to '{1}'.", FullName, user);
		user = WindowsSecurity.GetNT4AccountName(user);
		SqlCommand databaseUserCommand = GetDatabaseUserCommand(user);
		databaseUserCommand.CommandText += "if (@db_user_name is not null and @db_user_name != 'dbo') exec @revoke_result = sp_revokedbaccess @db_user_name exec @changeowner_result = sp_changedbowner @user_name";
		SqlParameter sqlParameter = databaseUserCommand.Parameters.Add("@revoke_result", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		SqlParameter sqlParameter2 = databaseUserCommand.Parameters.Add("@changeowner_result", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Output;
		m_Session.ExecuteNonQuery(databaseUserCommand);
		ULS.SendTraceTag(1701721138u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Codes returned by stored procedures in SqlDatabaseManager.ChangeOwner: sp_revokedbaccess - {0}, sp_changedbowner - {1}", sqlParameter.Value, sqlParameter2.Value);
		if (DBNull.Value != sqlParameter2.Value && (int)sqlParameter2.Value != 0)
		{
			throw new DatabaseException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("StoredProcedureException"), new object[2]
			{
				(int)sqlParameter2.Value,
				"sp_changedbowner"
			}));
		}
		ULS.SendTraceTag(1701721139u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Changed owner of database '{0}' to '{1}'.", FullName, user);
	}

	public void GrantAccess(SqlServerLogin login)
	{
		if (login == null)
		{
			throw new ArgumentNullException("login");
		}
		ULS.SendTraceTag(1979985u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "Granting login {0} access to database [{1}]", login, FullName);
		if (!TryGetDatabaseUserForLogin(login, out var dbUser))
		{
			try
			{
				SqlParameter resultParam;
				using (SqlCommand command = BuildGrantLoginNameAccessToDatabaseCommandText(login, out resultParam))
				{
					m_Session.ExecuteNonQuery(command);
					ULS.ShipAssertTag(1979986u, ULSCat.msoulscat_OSRV_General, resultParam.Value != DBNull.Value, "resultParam was not set inside the SQL command! (login = {0}, connection string = {1}). Stack: {2}", login, SqlSession.GetConnectionStringForLogging(m_Session.ConnectionString), Environment.StackTrace);
					if ((int)resultParam.Value != 0)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "SQL command for granting access to the database return value ({0}) indicates failure", new object[1] { (int)resultParam.Value }));
					}
				}
				ULS.SendTraceTag(1979987u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "Successfully granted login {0} access on database [{1}]", login, FullName);
				return;
			}
			catch (Exception ex)
			{
				if (!SqlUtils.IsSqlExceptionMatch(ex, SqlExceptionNumber.LoginAlreadyHasUserOnDatabase))
				{
					ULS.SendTraceTag(1979988u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Unexpected, "Failed to grant login {0} access to database [{1}] (connection string = {2}) with exception: {3}", login, FullName, SqlSession.GetConnectionStringForLogging(m_Session.ConnectionString), ex.ToString());
					throw;
				}
			}
		}
		ULS.SendTraceTag(1979989u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "{0} already has access to database [{1}]. Nothing was changed", dbUser, FullName);
	}

	private bool TryGetDatabaseUserForLogin(SqlServerLogin login, out SqlServerLoginAndDatabaseUser dbUser)
	{
		if (login == null)
		{
			throw new ArgumentNullException("login");
		}
		dbUser = null;
		string text = null;
		try
		{
			SqlParameter userNameParam;
			using SqlCommand command = login.GetCommandForReadingTheUserNameForLogin(out userNameParam);
			m_Session.ExecuteNonQuery(command);
			text = userNameParam.Value as string;
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(1979990u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "Could not find a database user corresponding to login {0} on database [{1}]", login, FullName);
				return false;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1979991u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Unexpected, "Failed to get the database user for login {0} on database [{1}] (connection string = {2}) with exception: {3}", login, FullName, SqlSession.GetConnectionStringForLogging(m_Session.ConnectionString), ex.ToString());
			throw;
		}
		dbUser = SqlServerLoginAndDatabaseUser.GetInstance(login, text);
		ULS.SendTraceTag(1979992u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "Successfully found user {0} with access on database [{1}]", dbUser, FullName);
		return true;
	}

	public void RevokeAccess(string user)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		if (m_Session.IsSqlAzure)
		{
			return;
		}
		ULS.SendTraceTag(1701721143u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Revoking user '{0}' access to database '{1}'.", user, FullName);
		user = WindowsSecurity.GetNT4AccountName(user);
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = "declare @db_user_name sysname select @db_user_name = name from dbo.sysusers where (sid = SUSER_SID(@user_name)) and (hasdbaccess = 1) ";
			sqlCommand.CommandText += "if (@db_user_name is not null and @db_user_name != 'dbo') exec @revoke_result = sp_revokedbaccess @db_user_name";
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@user_name", SqlDbType.NVarChar, 128);
			sqlParameter.Value = user;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@revoke_result", SqlDbType.Int);
			sqlParameter2.Direction = ParameterDirection.Output;
			m_Session.ExecuteNonQuery(sqlCommand);
			if (DBNull.Value != sqlParameter2.Value && (int)sqlParameter2.Value != 0)
			{
				throw new DatabaseException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("StoredProcedureException"), new object[2]
				{
					(int)sqlParameter2.Value,
					"sp_revokedbaccess"
				}));
			}
		}
		ULS.SendTraceTag(1701721144u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Revoked access for user '{0}' in database '{1}'.", user, FullName);
	}

	public bool HasAccess(SqlServerLogin login)
	{
		if (login == null)
		{
			throw new ArgumentNullException("login");
		}
		ULS.SendTraceTag(1979993u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "Checking if login {0} has access to database [{1}]", login, FullName);
		if (!TryGetDatabaseUserForLogin(login, out var _))
		{
			ULS.SendTraceTag(1979994u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "Login {0} does not have access to database [{1}]", login, FullName);
			return false;
		}
		ULS.SendTraceTag(1979995u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "Login {0} has access to database [{1}]", login, FullName);
		return true;
	}

	public void AddRoleMember(SqlDatabaseRole role, SqlServerLogin login)
	{
		if (role == null)
		{
			throw new ArgumentNullException("role");
		}
		if (login == null)
		{
			throw new ArgumentNullException("login");
		}
		ULS.SendTraceTag(1979996u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "Adding database user for login {0} to role [{1}] in database [{2}]", login, role, FullName);
		try
		{
			if (!TryGetDatabaseUserForLogin(login, out var dbUser))
			{
				throw new InvalidOperationException("Specified login does not have a user on the database");
			}
			if (dbUser.UserName.Equals("dbo", StringComparison.InvariantCultureIgnoreCase))
			{
				ULS.SendTraceTag(2125955u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Skipped adding login {0} to role [{1}] in database [{2}] because the corresponding database user is [dbo]", login, role, FullName);
			}
			else
			{
				SqlParameter userExistsOnDatabase;
				SqlParameter resultParam;
				using SqlCommand command = dbUser.GetCommandForAddingUserToRole(role, out userExistsOnDatabase, out resultParam);
				m_Session.ExecuteNonQuery(command);
				ULS.ShipAssertTag(1979997u, ULSCat.msoulscat_OSRV_General, resultParam.Value != DBNull.Value, "resultParam was not set inside the SQL command! (login = {0}, connection string = {1}). Stack: {2}", login, SqlSession.GetConnectionStringForLogging(m_Session.ConnectionString), Environment.StackTrace);
				ULS.ShipAssertTag(1979998u, ULSCat.msoulscat_OSRV_General, userExistsOnDatabase.Value != DBNull.Value, "userExistsParam was not set inside the SQL command! (login = {0}, connection string = {1}). Stack: {2}", login, SqlSession.GetConnectionStringForLogging(m_Session.ConnectionString), Environment.StackTrace);
				if ((int)userExistsOnDatabase.Value != 1)
				{
					throw new InvalidOperationException("Specified login does not have a user on the database");
				}
				if ((int)resultParam.Value != 0)
				{
					throw new DatabaseException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("StoredProcedureException"), new object[2]
					{
						(int)resultParam.Value,
						"sp_addrolemember"
					}));
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1979999u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Unexpected, "Failed to add login {0} to role [{1}] on database [{2}] (connection string = {3}) with exception: {4}", login, role, FullName, SqlSession.GetConnectionStringForLogging(m_Session.ConnectionString), ex.ToString());
			throw;
		}
		ULS.SendTraceTag(1701721185u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "Successfully added login {0} to role [{1}] in database [{2}]", login, role, FullName);
	}

	public void DropRoleMember(SqlDatabaseRole role, SqlServerLogin login)
	{
		if (role == null)
		{
			throw new ArgumentNullException("role");
		}
		if (login == null)
		{
			throw new ArgumentNullException("login");
		}
		ULS.SendTraceTag(1980000u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "Dropping database user for login {0} from role [{1}] in database [{2}]", login, role, FullName);
		try
		{
			if (TryGetDatabaseUserForLogin(login, out var dbUser))
			{
				if (dbUser.UserName.Equals("dbo", StringComparison.InvariantCultureIgnoreCase))
				{
					ULS.SendTraceTag(2125956u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Monitorable, "Skipped dropping login {0} to role [{1}] in database [{2}] because the corresponding database user is [dbo]", login, role, FullName);
				}
				else
				{
					SqlParameter resultParam;
					using SqlCommand command = dbUser.GetCommandForDroppingUserFromRole(role, out resultParam);
					m_Session.ExecuteNonQuery(command);
					ULS.ShipAssertTag(1980001u, ULSCat.msoulscat_OSRV_General, resultParam.Value != DBNull.Value, "resultParam was not set inside the SQL command! (login = {0}, connection string = {1}). Stack: {2}", login, SqlSession.GetConnectionStringForLogging(m_Session.ConnectionString), Environment.StackTrace);
					if ((int)resultParam.Value != 0)
					{
						throw new DatabaseException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("StoredProcedureException"), new object[2]
						{
							(int)resultParam.Value,
							"sp_droprolemember"
						}));
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1980002u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Unexpected, "Failed to drop login {0} from role [{1}] on database [{2}] (connection string = {3}) with exception: {4}", login, role, FullName, SqlSession.GetConnectionStringForLogging(m_Session.ConnectionString), ex.ToString());
			throw;
		}
		ULS.SendTraceTag(1980003u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Monitorable, "Successfully dropped login {0} from role [{1}] in database [{2}]", login, role, FullName);
	}

	public bool IsRoleMember(SqlDatabaseRole role, SqlServerLogin login)
	{
		if (role == null)
		{
			throw new ArgumentNullException("role");
		}
		if (login == null)
		{
			throw new ArgumentNullException("login");
		}
		if (TryGetDatabaseUserForLogin(login, out var dbUser))
		{
			string nT4AccountName = WindowsSecurity.GetNT4AccountName(dbUser.LoginName);
			if (dbUser.UserName.Equals("dbo", StringComparison.InvariantCultureIgnoreCase))
			{
				return true;
			}
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = "select @is_member = COUNT(1) FROM\r\n                                                    sys.database_role_members AS i \r\n                                                    JOIN sys.database_principals AS n ON i.role_principal_id = n.principal_id\r\n                                                    JOIN sys.database_principals AS m ON i.member_principal_id = m.principal_id\r\n                                                    WHERE n.name = @role AND m.Name = @user_name";
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@user_name", SqlDbType.NVarChar, 128);
			sqlParameter.Value = nT4AccountName;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@role", SqlDbType.NVarChar, 128);
			sqlParameter2.Value = role.ToString();
			SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@is_member", SqlDbType.Int);
			sqlParameter3.Direction = ParameterDirection.Output;
			m_Session.ExecuteNonQuery(sqlCommand);
			return 1 == (int)sqlParameter3.Value;
		}
		return false;
	}

	public uint GetSize()
	{
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.CommandText = "select @pages = sum(convert(float(53),size)) from dbo.sysfiles";
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@pages", SqlDbType.Float);
		sqlParameter.Direction = ParameterDirection.Output;
		m_Session.ExecuteNonQuery(sqlCommand);
		return (DBNull.Value != sqlParameter.Value) ? Convert.ToUInt32((double)sqlParameter.Value / 128.0) : 0u;
	}

	public bool ExistsTable(string table)
	{
		return ExistsTable(table, "dbo");
	}

	public bool ExistsTable(string table, string schema)
	{
		if (string.IsNullOrEmpty(table))
		{
			throw new ArgumentNullException("table");
		}
		if (string.IsNullOrEmpty(schema))
		{
			throw new ArgumentNullException("schema");
		}
		string cmdText = string.Format(CultureInfo.InvariantCulture, "SELECT * FROM dbo.sysobjects WHERE id = object_id(N'{0}.{1}') AND OBJECTPROPERTY(id, N'IsTable') = 1", new object[2]
		{
			SqlSession.QuoteIdentifier(schema),
			SqlSession.QuoteIdentifier(table)
		});
		using (SqlCommand command = new SqlCommand(cmdText))
		{
			using SqlDataReader sqlDataReader = m_Session.ExecuteReader(command);
			if (!sqlDataReader.Read())
			{
				return false;
			}
		}
		return true;
	}

	private SqlCommand GetDatabaseUserCommand(string user)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		user = WindowsSecurity.GetNT4AccountName(user);
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.CommandText = "declare @db_user_name sysname select @db_user_name = name from dbo.sysusers where sid = SUSER_SID(@user_name) ";
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@user_name", SqlDbType.NVarChar, 128);
		sqlParameter.Value = user;
		return sqlCommand;
	}

	private object GetProperty(string property)
	{
		if (property == null)
		{
			throw new ArgumentNullException("property");
		}
		SqlCommand sqlCommand = new SqlCommand("select @value = databasepropertyex(@database, @property)");
		sqlCommand.CommandType = CommandType.Text;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@value", SqlDbType.Variant);
		sqlParameter.Direction = ParameterDirection.Output;
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@database", SqlDbType.NVarChar, 128);
		sqlParameter2.Value = m_Name;
		SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@property", SqlDbType.NVarChar, 128);
		sqlParameter3.Value = property;
		m_Session.ExecuteNonQuery(sqlCommand);
		if (DBNull.Value == sqlParameter.Value)
		{
			return null;
		}
		return sqlParameter.Value;
	}

	private void SetOption(string option, string value)
	{
		ULS.SendTraceTag(1701721191u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Setting option '{0}' to '{1}' in database '{2}'.", option.ToString(), value.ToString(), FullName);
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "alter database {0} set {1} {2}", new object[3]
			{
				SqlSession.QuoteIdentifier(m_Name),
				option,
				value
			});
			m_Session.ExecuteNonQuery(sqlCommand);
		}
		ULS.SendTraceTag(1701721192u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Set option '{0}' to '{1}' in database '{2}'.", option.ToString(), value.ToString(), FullName);
	}

	private SqlCommand BuildGrantLoginNameAccessToDatabaseCommandText(SqlServerLogin login, out SqlParameter resultParam)
	{
		SqlCommand sqlCommand = SqlUtils.BuildSafeSqlCommand(m_Session, "'CREATE USER ' + QUOTENAME({0}) + ' FOR LOGIN ' + QUOTENAME({0})", login.LoginName);
		resultParam = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
		resultParam.Direction = ParameterDirection.ReturnValue;
		return sqlCommand;
	}
}
