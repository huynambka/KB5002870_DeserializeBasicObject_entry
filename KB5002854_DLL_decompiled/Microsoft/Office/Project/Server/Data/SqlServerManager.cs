using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utilities;

namespace Microsoft.Office.Project.Server.Data;

internal sealed class SqlServerManager
{
	private sealed class SqlServerloginInstantiator : SqlServerLogin
	{
		private SqlServerloginInstantiator(string name, byte[] sid)
			: base(name, sid)
		{
		}

		public static SqlServerLogin GetInstance(string name, byte[] sid)
		{
			return new SqlServerloginInstantiator(name, sid);
		}
	}

	private string m_Name;

	private SqlSession m_Session;

	public string Name => m_Name;

	internal SqlSession Session => m_Session;

	public SqlServerManager(string server)
		: this(server, null, null)
	{
	}

	public SqlServerManager(string server, string user, string password)
	{
		if (server == null)
		{
			throw new ArgumentNullException("server");
		}
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder
		{
			DataSource = server
		};
		if (user == null)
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

	private SqlServerManager(SqlConnectionStringBuilder connectionStringBuilder)
	{
		if (connectionStringBuilder == null)
		{
			throw new ArgumentNullException("connectionStringBuilder");
		}
		Initialize(connectionStringBuilder);
	}

	private void Initialize(SqlConnectionStringBuilder connectionStringBuilder)
	{
		connectionStringBuilder.Pooling = false;
		m_Name = connectionStringBuilder.DataSource;
		m_Session = new SqlSession(connectionStringBuilder.ConnectionString);
	}

	public static SqlServerManager FromConnectionString(string connectionString)
	{
		if (connectionString == null)
		{
			throw new ArgumentNullException("connectionString");
		}
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(connectionString);
		sqlConnectionStringBuilder.InitialCatalog = "master";
		return new SqlServerManager(sqlConnectionStringBuilder);
	}

	public bool Exists(string database)
	{
		using SqlCommand sqlCommand = new SqlCommand("SELECT @dbid = database_id FROM sys.databases WHERE name=@databaseName");
		sqlCommand.CommandType = CommandType.Text;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@dbid", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@databaseName", SqlDbType.NVarChar, 128);
		sqlParameter2.Value = database;
		m_Session.ExecuteNonQuery(sqlCommand);
		return DBNull.Value != sqlParameter.Value;
	}

	public void GrantLogin(string loginName, SecureString password = null)
	{
		if (string.IsNullOrWhiteSpace(loginName))
		{
			throw new ArgumentException("Cannot grant access to an empty (or null) login", "loginName");
		}
		if (m_Session.IsSqlAzure && password == null)
		{
			throw new ArgumentNullException("password");
		}
		string text = string.Format(CultureInfo.InvariantCulture, "{0} security login [{1}]", new object[2]
		{
			(password == null) ? "Windows" : "SQL",
			loginName
		});
		ULS.SendTraceTag(1980033u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "Granting {0} access to server [{1}]", text, Name);
		if (!TryGetLoginByName(loginName, out var login))
		{
			ULS.SendTraceTag(1980034u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "{0} does not exist on the server [{1}]. Attempting to create it", text, Name);
			try
			{
				if (password == null)
				{
					ULS.SendTraceTag(1980035u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "Converting to NT4 account name: {0}", loginName);
					loginName = WindowsSecurity.GetNT4AccountName(loginName);
					ULS.SendTraceTag(1980036u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "Successfully Converted to NT4 account name: {0}", loginName);
				}
				SqlParameter resultParam;
				using (SqlCommand command = BuildGrantLoginSqlCommand(loginName, password, out resultParam))
				{
					m_Session.ExecuteNonQuery(command);
					ULS.ShipAssertTag(1980037u, ULSCat.msoulscat_OSRV_General, resultParam.Value != DBNull.Value, "resultParam was not set inside the SQL command! ({0}, connection string = {1}). Stack: {2}", text, SqlSession.GetConnectionStringForLogging(m_Session.ConnectionString), Environment.StackTrace);
					if ((int)resultParam.Value != 0)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "SQL command for creating a login on the SQL server return value ({0}) indicates failure", new object[1] { (int)resultParam.Value }));
					}
				}
				ULS.SendTraceTag(1980038u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Monitorable, "Successfully granted {0} access to server [{1}]", text, Name);
				return;
			}
			catch (Exception ex)
			{
				if (password == null && !SqlUtils.IsSqlExceptionMatch(ex, SqlExceptionNumber.LoginAlreadyExists))
				{
					ULS.SendTraceTag(1980039u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Unexpected, "Failed to create {0} (connection string = {1}) with exception: {2}", text, SqlSession.GetConnectionStringForLogging(m_Session.ConnectionString), ex.ToString());
					throw;
				}
			}
		}
		if (password != null)
		{
			UpdateLoginPassword(login, password);
			ULS.SendTraceTag(1980040u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Monitorable, "{0} already has access to server [{1}]. Password has been updated", text, Name);
		}
		else
		{
			ULS.SendTraceTag(1980041u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "{0} already has access to server [{1}]. Nothing was changed", text, Name);
		}
	}

	public void UpdateLoginPassword(SqlServerLogin login, SecureString password)
	{
		if (login == null)
		{
			throw new ArgumentNullException("login");
		}
		if (password == null)
		{
			throw new ArgumentNullException("password");
		}
		ULS.SendTraceTag(1980042u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "Updating login {0} password on server [{1}]", login, Name);
		try
		{
			SqlParameter resultParam;
			using (SqlCommand command = BuildChangeSqlLoginPasswordCommand(login, password, out resultParam))
			{
				m_Session.ExecuteNonQuery(command);
				ULS.ShipAssertTag(1980043u, ULSCat.msoulscat_OSRV_General, resultParam.Value != DBNull.Value, "resultParam was not set inside the SQL command! (login = {0}, connection string = {1}). Stack: {2}", login, SqlSession.GetConnectionStringForLogging(m_Session.ConnectionString), Environment.StackTrace);
				if ((int)resultParam.Value != 0)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "SQL command for updating login password on the SQL server return value ({0}) indicates failure", new object[1] { (int)resultParam.Value }));
				}
			}
			ULS.SendTraceTag(1980044u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "Successfully updated login {0} password on server [{1}]", login, Name);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1980045u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Unexpected, "Failed to update login {0} password (connection string = {1}) with exception: {2}", login, SqlSession.GetConnectionStringForLogging(m_Session.ConnectionString), ex.ToString());
			throw;
		}
	}

	public void RevokeLogin(string loginName)
	{
		if (string.IsNullOrWhiteSpace(loginName))
		{
			throw new ArgumentException("Cannot revoke access to an empty (or null) login", "userName");
		}
		ULS.SendTraceTag(1980046u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "Revoking login [{0}] access to server [{1}]", loginName, Name);
		if (TryGetLoginByName(loginName, out var login))
		{
			try
			{
				SqlParameter resultParam;
				using (SqlCommand command = BuildRevokeLoginSqlCommand(login, out resultParam))
				{
					m_Session.ExecuteNonQuery(command);
					ULS.ShipAssertTag(1980047u, ULSCat.msoulscat_OSRV_General, resultParam.Value != DBNull.Value, "resultParam was not set inside the SQL command! (login = {0}, connection string = {1}). Stack: {2}", login, SqlSession.GetConnectionStringForLogging(m_Session.ConnectionString), Environment.StackTrace);
					if ((int)resultParam.Value != 0)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "SQL command for revoking access to the SQL server return value ({0}) indicates failure", new object[1] { (int)resultParam.Value }));
					}
				}
				ULS.SendTraceTag(1980048u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Monitorable, "Successfully revoked login {0} access to the server [{1}]", login, Name);
				return;
			}
			catch (Exception ex)
			{
				if (!SqlUtils.IsSqlExceptionMatch(ex, SqlExceptionNumber.LoginDoesNotExist))
				{
					ULS.SendTraceTag(1980049u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Unexpected, "Failed to revoke login [{0}] access to the SQL Server (connection string = {1}) with exception: {2}", loginName, SqlSession.GetConnectionStringForLogging(m_Session.ConnectionString), ex.ToString());
					throw;
				}
			}
		}
		ULS.SendTraceTag(1980050u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "Login [{0}] did not have access to the server [{1}]. Nothing was changed", loginName, Name);
	}

	public bool TryGetLoginByName(string loginName, out SqlServerLogin login)
	{
		if (string.IsNullOrWhiteSpace(loginName))
		{
			throw new ArgumentException("Cannot try to retrieve the login information for an empty (or null) login name", "loginName");
		}
		ULS.SendTraceTag(1980051u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "Looking for login [{0}] on server [{1}]", loginName, Name);
		try
		{
			SqlParameter sidValueParam;
			using SqlCommand command = BuildGetSidForLoginCommand(loginName, m_Session.IsSqlAzure, out sidValueParam);
			m_Session.ExecuteNonQuery(command);
			if (!(sidValueParam.Value is byte[] sid))
			{
				ULS.SendTraceTag(1980052u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "Login [{0}] not found on server [{1}]", loginName, Name);
				login = null;
				return false;
			}
			login = SqlServerloginInstantiator.GetInstance(loginName, sid);
			ULS.SendTraceTag(1980053u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "Found login {0} on server [{1}]", login, Name);
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1980054u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Unexpected, "Failed when looking for login [{0}] (connection string = {1}) with exception: {2}", loginName, SqlSession.GetConnectionStringForLogging(m_Session.ConnectionString), ex.ToString());
			throw;
		}
	}

	public void AddRoleMember(SqlServerRole role, string user)
	{
		if (role == null)
		{
			throw new ArgumentNullException("role");
		}
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		if (!m_Session.IsSqlAzure)
		{
			ULS.SendTraceTag(1701721197u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Adding user '{0}' to role '{1}' on server '{2}'.", user, role.ToString(), Name);
			user = WindowsSecurity.GetNT4AccountName(user);
			using (SqlCommand sqlCommand = new SqlCommand("sp_addsrvrolemember"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@loginame", SqlDbType.NVarChar, 128);
				sqlParameter.Value = user;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@rolename", SqlDbType.NVarChar, 128);
				sqlParameter2.Value = role.ToString();
				m_Session.ExecuteNonQuery(sqlCommand);
			}
			ULS.SendTraceTag(1701721198u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Added user '{0}' to role '{1}' on server '{2}'.", user, role.ToString(), Name);
		}
	}

	public void DropRoleMember(SqlServerRole role, string user)
	{
		if (role == null)
		{
			throw new ArgumentNullException("role");
		}
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		if (!m_Session.IsSqlAzure)
		{
			ULS.SendTraceTag(1701721199u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Dropping user '{0}' from role '{1}' on server '{2}'.", user, role.ToString(), Name);
			user = WindowsSecurity.GetNT4AccountName(user);
			using (SqlCommand sqlCommand = new SqlCommand("sp_dropsrvrolemember"))
			{
				sqlCommand.CommandType = CommandType.Text;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@user_name", SqlDbType.NVarChar, 128);
				sqlParameter.Value = user;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@role", SqlDbType.NVarChar, 128);
				sqlParameter2.Value = role.ToString();
				m_Session.ExecuteNonQuery(sqlCommand);
			}
			ULS.SendTraceTag(1701721200u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Dropped user '{0}' from role '{1}' on server '{2}'.", user, role.ToString(), Name);
		}
	}

	public bool IsRoleMember(SqlServerRole role)
	{
		return IsRoleMember(role, null);
	}

	public bool IsRoleMember(SqlServerRole role, string user)
	{
		if (role == null)
		{
			throw new ArgumentNullException("role");
		}
		if (m_Session.IsSqlAzure)
		{
			return true;
		}
		user = WindowsSecurity.GetNT4AccountName(user);
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		if (user == null)
		{
			sqlCommand.CommandText = "select @is_member = IS_SRVROLEMEMBER(@role)";
		}
		else
		{
			sqlCommand.CommandText = "select @is_member = IS_SRVROLEMEMBER(@role, @user_name)";
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@user_name", SqlDbType.NVarChar, 128);
			sqlParameter.Value = user;
		}
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@is_member", SqlDbType.Int);
		sqlParameter2.Direction = ParameterDirection.Output;
		SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@role", SqlDbType.NVarChar, 128);
		sqlParameter3.Value = role.ToString();
		m_Session.ExecuteNonQuery(sqlCommand);
		if (DBNull.Value == sqlParameter2.Value)
		{
			return false;
		}
		return 1 == (int)sqlParameter2.Value;
	}

	public System.Version GetVersion()
	{
		System.Version version = null;
		using (SqlCommand command = new SqlCommand("SELECT SERVERPROPERTY('ProductVersion')"))
		{
			using SqlDataReader sqlDataReader = m_Session.ExecuteReader(command);
			if (sqlDataReader.Read())
			{
				version = new System.Version(sqlDataReader.GetString(0));
				ULS.SendTraceTag(1701721201u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "SQL Server '{0}' version is '{1}'.", Name, version.ToString());
			}
		}
		return version;
	}

	private SqlCommand BuildGetSidForLoginCommand(string loginName, bool isSqlAzure, out SqlParameter sidValueParam)
	{
		string cmdText = ((!isSqlAzure) ? "SELECT @sidValue = sid FROM sys.server_principals WHERE name = @loginName" : "SELECT @sidValue = sid FROM sys.sql_logins WHERE name = @loginName");
		SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.Parameters.Add("@loginName", SqlDbType.NVarChar, 128).Value = loginName;
		sidValueParam = sqlCommand.Parameters.Add("@sidValue", SqlDbType.VarBinary, 85);
		sidValueParam.Direction = ParameterDirection.Output;
		return sqlCommand;
	}

	private SqlCommand BuildGrantLoginSqlCommand(string loginName, SecureString password, out SqlParameter resultParam)
	{
		SqlCommand sqlCommand = ((password == null) ? SqlUtils.BuildSafeSqlCommand(m_Session, "'CREATE LOGIN ' + QUOTENAME({0}) + ' FROM WINDOWS'", loginName) : SqlUtils.BuildSafeSqlCommand(m_Session, "'CREATE LOGIN ' + QUOTENAME({0}) + ' WITH PASSWORD = ' + QUOTENAME({1}, '''')", loginName, PSUtility.SecureStringToString(password)));
		resultParam = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
		resultParam.Direction = ParameterDirection.ReturnValue;
		return sqlCommand;
	}

	private SqlCommand BuildChangeSqlLoginPasswordCommand(SqlServerLogin login, SecureString password, out SqlParameter resultParam)
	{
		SqlCommand sqlCommand = SqlUtils.BuildSafeSqlCommand(m_Session, "'ALTER LOGIN ' + QUOTENAME({0}) + ' WITH PASSWORD = ' + QUOTENAME({1}, '''')", login.LoginName, PSUtility.SecureStringToString(password));
		resultParam = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
		resultParam.Direction = ParameterDirection.ReturnValue;
		return sqlCommand;
	}

	private SqlCommand BuildRevokeLoginSqlCommand(SqlServerLogin login, out SqlParameter resultParam)
	{
		SqlCommand sqlCommand = SqlUtils.BuildSafeSqlCommand(m_Session, "'DROP LOGIN ' + QUOTENAME({0})", login.LoginName);
		resultParam = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
		resultParam.Direction = ParameterDirection.ReturnValue;
		return sqlCommand;
	}
}
