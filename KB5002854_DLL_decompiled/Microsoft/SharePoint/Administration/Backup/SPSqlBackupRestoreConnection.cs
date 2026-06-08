using System;
using System.Data.SqlClient;
using System.Text;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup;

internal class SPSqlBackupRestoreConnection : IDisposable
{
	private SafeSqlConnectionStringBuilder m_ConnectionString;

	private SqlConnection m_Connection;

	internal string ConnectionString => m_ConnectionString.ToString();

	internal string MasterConnectionString
	{
		get
		{
			string connectionString = m_ConnectionString.ToString();
			SafeSqlConnectionStringBuilder safeSqlConnectionStringBuilder = new SafeSqlConnectionStringBuilder(connectionString);
			safeSqlConnectionStringBuilder.InitialCatalog = "master";
			return safeSqlConnectionStringBuilder.ToString();
		}
	}

	internal SqlConnection Connection => m_Connection;

	internal SPSqlBackupRestoreConnection(SafeSqlConnectionStringBuilder connectionStr)
	{
		m_ConnectionString = connectionStr;
		m_Connection = new SqlConnection();
	}

	internal SPSqlBackupRestoreConnection(string server, string database, string userid, string password)
	{
		m_ConnectionString = new SafeSqlConnectionStringBuilder();
		m_ConnectionString.DataSource = server;
		m_ConnectionString.InitialCatalog = database;
		if (userid == null || string.IsNullOrEmpty(userid))
		{
			m_ConnectionString.IntegratedSecurity = true;
		}
		else
		{
			m_ConnectionString.UserID = userid;
			m_ConnectionString.Password = password;
		}
		m_Connection = new SqlConnection();
	}

	internal void LogConnectionString(SPBackupRestoreInformation info)
	{
		string text = m_ConnectionString.ToString();
		if (!string.IsNullOrEmpty(m_ConnectionString.Password))
		{
			text = text.Replace(m_ConnectionString.Password, "********");
		}
		info.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SqlConnection", text));
	}

	internal void AddHandler(SqlInfoMessageEventHandler handler)
	{
		m_Connection.InfoMessage += handler;
	}

	internal void ConnectDatabase()
	{
		m_Connection.ConnectionString = ConnectionString;
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				m_Connection.Open();
			}
		}
		catch
		{
			throw;
		}
	}

	internal void Connect()
	{
		ConnectMaster();
	}

	internal void ConnectMaster()
	{
		m_Connection.ConnectionString = MasterConnectionString;
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				m_Connection.Open();
			}
		}
		catch
		{
			throw;
		}
	}

	internal void Close()
	{
		if (m_Connection != null)
		{
			m_Connection.Close();
		}
	}

	internal static string SqlCommandToString(SqlCommand cmd)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(SPResource.GetString("SqlCommand", cmd.CommandText));
		if (cmd.Parameters.Count > 0)
		{
			stringBuilder.Append(Environment.NewLine + "\t");
		}
		int num = cmd.Parameters.Count - 1;
		for (int i = 0; i < cmd.Parameters.Count; i++)
		{
			stringBuilder.AppendFormat("{0}={1}", cmd.Parameters[i], cmd.Parameters[i].Value);
			if (i != num)
			{
				stringBuilder.Append(", ");
			}
		}
		return stringBuilder.ToString();
	}

	public void Dispose()
	{
		Close();
		GC.SuppressFinalize(this);
	}
}
