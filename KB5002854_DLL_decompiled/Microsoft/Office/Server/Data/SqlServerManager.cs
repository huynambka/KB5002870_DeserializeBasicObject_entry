using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;

namespace Microsoft.Office.Server.Data;

internal sealed class SqlServerManager
{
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

	public void GrantLogin(string user)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		if (!m_Session.IsSqlAzure)
		{
			ULS.SendTraceTag(1701721193u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Granting user '{0}' login access to server '{1}'.", user, Name);
			user = WindowsSecurity.GetNT4AccountName(user);
			using (SqlCommand sqlCommand = new SqlCommand("sp_grantlogin"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@loginame", SqlDbType.NVarChar, 128);
				sqlParameter.Value = user;
				m_Session.ExecuteNonQuery(sqlCommand);
			}
			ULS.SendTraceTag(1701721194u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Granted user '{0}' login access to server '{1}'.", user, Name);
		}
	}

	public void RevokeLogin(string user)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		if (!m_Session.IsSqlAzure)
		{
			ULS.SendTraceTag(1701721195u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Revoking user '{0}' login access to server '{1}'.", user, Name);
			user = WindowsSecurity.GetNT4AccountName(user);
			using (SqlCommand sqlCommand = new SqlCommand("sp_revokelogin"))
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@loginame", SqlDbType.NVarChar, 128);
				sqlParameter.Value = user;
				m_Session.ExecuteNonQuery(sqlCommand);
			}
			ULS.SendTraceTag(1701721196u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.High, "Revoked user '{0}' login access to server '{1}'.", user, Name);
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

	public Version GetVersion()
	{
		Version version = null;
		using (SqlCommand command = new SqlCommand("SELECT SERVERPROPERTY('ProductVersion')"))
		{
			using SqlDataReader sqlDataReader = m_Session.ExecuteReader(command);
			if (sqlDataReader.Read())
			{
				version = new Version(sqlDataReader.GetString(0));
				ULS.SendTraceTag(1701721201u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Medium, "SQL Server '{0}' version is '{1}'.", Name, version.ToString());
			}
		}
		return version;
	}
}
