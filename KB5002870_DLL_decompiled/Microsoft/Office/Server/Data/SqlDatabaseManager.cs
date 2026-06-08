using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.Office.Server.Data;

internal sealed class SqlDatabaseManager
{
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
			sqlCommand.CommandTimeout = checked((int)timeout.TotalSeconds);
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
			sqlCommand.CommandTimeout = checked((int)timeout.TotalSeconds);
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

	public void GrantAccess(string user)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		if (m_Session.IsSqlAzure)
		{
			return;
		}
		ULS.SendTraceTag(1701721140u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Granting user '{0}' access to database '{1}'.", user, FullName);
		user = WindowsSecurity.GetNT4AccountName(user);
		using (SqlCommand sqlCommand = new SqlCommand())
		{
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = "declare @db_user_name sysname\r\nselect @db_user_name = name from dbo.sysusers where sid = SUSER_SID(@user_name) and hasdbaccess = 1\r\nif (@db_user_name is null)\r\nbegin\r\nif exists(select * from dbo.sysusers where name = @user_name)\r\nexec @revoke_result = sp_revokedbaccess @user_name\r\nexec @grant_result = sp_grantdbaccess @user_name, @db_user_name output\r\nend";
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@user_name", SqlDbType.NVarChar, 128);
			sqlParameter.Value = user;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@revoke_result", SqlDbType.Int);
			sqlParameter2.Direction = ParameterDirection.Output;
			SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@grant_result", SqlDbType.Int);
			sqlParameter3.Direction = ParameterDirection.Output;
			m_Session.ExecuteNonQuery(sqlCommand);
			ULS.SendTraceTag(1701721141u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Codes returned by stored procedures in SqlDatabaseManager.GrantAccess: sp_revokedbaccess - {0}, sp_grantdbaccess - {1}", sqlParameter2.Value, sqlParameter3.Value);
			if (DBNull.Value != sqlParameter3.Value && (int)sqlParameter3.Value != 0)
			{
				throw new DatabaseException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("StoredProcedureException"), new object[2]
				{
					(int)sqlParameter3.Value,
					"sp_grantdbaccess"
				}));
			}
		}
		ULS.SendTraceTag(1701721142u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Granted access to user '{0}' in database '{1}'.", user, FullName);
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

	public bool HasAccess(string user)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		if (m_Session.IsSqlAzure)
		{
			return true;
		}
		user = WindowsSecurity.GetNT4AccountName(user);
		using SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		sqlCommand.CommandText = "select @has_access = case when exists (select * from dbo.sysusers where (sid = SUSER_SID(@user_name)) and (hasdbaccess = 1)) then 1 else 0 end";
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@has_access", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.Output;
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@user_name", SqlDbType.NVarChar, 128);
		sqlParameter2.Value = user;
		m_Session.ExecuteNonQuery(sqlCommand);
		return 1 == (int)sqlParameter.Value;
	}

	public void AddRoleMember(string role, string user)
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
			ULS.SendTraceTag(1701721145u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Adding user '{0}' to role '{1}' in database '{2}'.", user, role, FullName);
			user = WindowsSecurity.GetNT4AccountName(user);
			SqlCommand databaseUserCommand = GetDatabaseUserCommand(user);
			databaseUserCommand.CommandText += "if not user_id(@db_user_name) in (1,0,3,4) exec @add_result = sp_addrolemember @role, @db_user_name";
			SqlParameter sqlParameter = databaseUserCommand.Parameters.Add("@role", SqlDbType.NVarChar, 128);
			sqlParameter.Value = role;
			SqlParameter sqlParameter2 = databaseUserCommand.Parameters.Add("@add_result", SqlDbType.Int);
			sqlParameter2.Direction = ParameterDirection.Output;
			m_Session.ExecuteNonQuery(databaseUserCommand);
			if (DBNull.Value != sqlParameter2.Value && (int)sqlParameter2.Value != 0)
			{
				throw new DatabaseException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("StoredProcedureException"), new object[2]
				{
					(int)sqlParameter2.Value,
					"sp_addrolemember"
				}));
			}
			ULS.SendTraceTag(1980032u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Added user '{0}' to role '{1}' in database '{2}'.", user, role, FullName);
		}
	}

	public void DropRoleMember(string role, string user)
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
			ULS.SendTraceTag(1701721186u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Dropping user '{0}' from role '{1}' in database '{2}'.", user, role, FullName);
			user = WindowsSecurity.GetNT4AccountName(user);
			SqlCommand databaseUserCommand = GetDatabaseUserCommand(user);
			databaseUserCommand.CommandText += "if not user_id(@db_user_name) in (1,0,3,4) exec @drop_result = sp_droprolemember @role, @db_user_name";
			SqlParameter sqlParameter = databaseUserCommand.Parameters.Add("@role", SqlDbType.NVarChar, 128);
			sqlParameter.Value = role;
			SqlParameter sqlParameter2 = databaseUserCommand.Parameters.Add("@drop_result", SqlDbType.Int);
			sqlParameter2.Direction = ParameterDirection.Output;
			m_Session.ExecuteNonQuery(databaseUserCommand);
			if (DBNull.Value != sqlParameter2.Value && (int)sqlParameter2.Value != 0)
			{
				throw new DatabaseException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString("StoredProcedureException"), new object[2]
				{
					(int)sqlParameter2.Value,
					"sp_droprolemember"
				}));
			}
			ULS.SendTraceTag(1701721187u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Dropped user '{0}' from role '{1}' in database '{2}'.", user, role, FullName);
		}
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
}
