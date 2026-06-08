using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup;

internal sealed class SPSqlBackupHelper : SPSqlBackupRestoreHelper
{
	private bool m_FoundSize;

	private ulong m_DiskSize;

	private string m_InternalName;

	private string m_InternalLogName;

	public SPSqlBackupHelper(SPBackupRestoreInformation info, string server, string database, string username, string password)
		: base(info, server, database, username, password)
	{
		m_DiskSize = ulong.MaxValue;
	}

	public ulong DiskSizeRequired()
	{
		FindSizeAndDirInfo();
		return m_DiskSize;
	}

	protected override void UpdateParameters(SPBackupRestoreParameterCollection parameters)
	{
		base.UpdateParameters(parameters);
		parameters.SetParameter("SPDiskSize", DiskSizeRequired().ToString(CultureInfo.InvariantCulture));
		if (!parameters.Contains("SPLocation") || parameters["SPLocation"].Value.Length == 0)
		{
			if (base.Location.Length > 0)
			{
				parameters.SetParameter("SPLocation", base.Location);
			}
			else
			{
				parameters.SetParameter("SPLocation", "[Required]");
			}
		}
		if (!string.IsNullOrEmpty(m_InternalName) && !m_InternalName.Equals(base.Name))
		{
			parameters.SetParameter("SPInternalLogicalDatabaseName", m_InternalName);
		}
		if (!string.IsNullOrEmpty(m_InternalLogName) && !string.Equals(m_InternalLogName, base.Name + "_log", StringComparison.InvariantCultureIgnoreCase))
		{
			parameters.SetParameter("SPInternalLogicalLogName", m_InternalLogName);
		}
	}

	public sealed override bool Run(SPBackupRestoreInformation args)
	{
		bool flag = true;
		try
		{
			return base.Run(args);
		}
		finally
		{
			CloseConnection();
			SetParentDirectoryAndPosition(args);
		}
	}

	protected override List<SqlCommand> BuildCommand(SPBackupRestoreInformation arguments, string filename, bool restart)
	{
		List<SqlCommand> list = new List<SqlCommand>();
		SPBackupInformation sPBackupInformation = (SPBackupInformation)arguments;
		SPBackupDevice backupDevice = sPBackupInformation.BackupDevice;
		string value = backupDevice.Location + filename;
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.Text;
		StringBuilder stringBuilder = new StringBuilder(136);
		stringBuilder.AppendFormat("BACKUP DATABASE {0} TO DISK=@db_loc", SqlSession.QuoteIdentifier(base.Name));
		stringBuilder.AppendFormat(" WITH NAME=@db_name, STATS={0},", sPBackupInformation.UpdateProgress);
		stringBuilder.Append(" NOINIT, NOSKIP, NOFORMAT, NOREWIND ");
		if (sPBackupInformation.BackupMethod == SPBackupMethodType.Differential || sPBackupInformation.IsDifferentialBackupRequested)
		{
			stringBuilder.Append(", DIFFERENTIAL");
		}
		sqlCommand.CommandText = stringBuilder.ToString();
		SetDatabaseName(sqlCommand);
		sqlCommand.Parameters.AddWithValue("@db_loc", value);
		list.Add(sqlCommand);
		return list;
	}

	private void SetParentDirectoryAndPosition(SPBackupRestoreInformation arguments)
	{
		if (arguments.BackupMethod != SPBackupMethodType.Differential)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		AppendLastFullBackup(stringBuilder);
		arguments.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SqlCommand", stringBuilder.ToString()));
		SPDatabase sPDatabase = arguments.Self.IBackupRestore as SPDatabase;
		SPSqlBackupRestoreConnection sPSqlBackupRestoreConnection = new SPSqlBackupRestoreConnection(sPDatabase.ConnectionString);
		sPSqlBackupRestoreConnection.LogConnectionString(arguments);
		sPSqlBackupRestoreConnection.Connect();
		SqlDataReader sqlDataReader = null;
		try
		{
			using SqlCommand sqlCommand = new SqlCommand(stringBuilder.ToString(), sPSqlBackupRestoreConnection.Connection);
			SetDatabaseName(sqlCommand);
			sqlDataReader = sqlCommand.ExecuteReader();
			if (sqlDataReader.Read())
			{
				string text = sqlDataReader.GetValue(0).ToString();
				string value = sqlDataReader.GetValue(1).ToString();
				if (text.IndexOf("spbr") == -1 || text.Substring(0, 6) != arguments.Location.Substring(0, 6))
				{
					arguments.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("SqlFullBackup", base.Name));
				}
				arguments.SetParameter("SPSqlFullLocation", text);
				arguments.SetParameter("SPSqlPreviousPosition", value);
			}
		}
		finally
		{
			sqlDataReader?.Close();
			sPSqlBackupRestoreConnection.Close();
		}
	}

	private static void AppendLastFullBackup(StringBuilder build)
	{
		build.Append("\r\nUSE [msdb]\r\nSELECT TOP 1\r\n    f.physical_device_name, b.position\r\nFROM backupmediafamily f, backupset b\r\nWHERE b.database_name=@db_name and b.Type=N'D' and\r\n    f.media_set_id = b.media_set_id\r\nORDER BY backup_finish_date DESC\r\n");
	}

	private void SetDatabaseName(SqlCommand sqlCommand)
	{
		sqlCommand.Parameters.AddWithValue("@db_name", base.Name);
	}

	private void AppendDiskSize(StringBuilder build)
	{
		build.AppendFormat("\r\nUSE [master]\r\nIF EXISTS (SELECT * FROM master.dbo.sysdatabases WHERE name=@db_name)\r\nBEGIN\r\n     SELECT sum(convert(float,size)) * (8192.0) from {0}.dbo.sysfiles\r\nEND\r\nELSE\r\nBEGIN\r\n    SELECT 0\r\nEND", SqlSession.QuoteIdentifier(base.Name));
	}

	private void FindSizeAndDirInfo()
	{
		SPSqlBackupRestoreConnection sPSqlBackupRestoreConnection = null;
		if (m_FoundSize && !string.IsNullOrEmpty(base.Location))
		{
			return;
		}
		try
		{
			SPDatabase sPDatabase = base.Information.Self.IBackupRestore as SPDatabase;
			sPSqlBackupRestoreConnection = new SPSqlBackupRestoreConnection(sPDatabase.ConnectionString);
			if (base.Information != null)
			{
				sPSqlBackupRestoreConnection.LogConnectionString(base.Information);
			}
			sPSqlBackupRestoreConnection.ConnectDatabase();
			if (!m_FoundSize)
			{
				SetDiskSizeInfo(sPSqlBackupRestoreConnection);
			}
			if (string.IsNullOrEmpty(base.Location))
			{
				SetLocationInfo(sPSqlBackupRestoreConnection);
			}
		}
		catch (SqlException ex)
		{
			if (base.Information != null)
			{
				base.Information.Log(SPBackupRestoreLogSeverity.Error, ex.Message);
				base.Information.Log(DeploymentLogSeverity.Debug, ex.StackTrace);
			}
		}
		finally
		{
			sPSqlBackupRestoreConnection.Close();
		}
	}

	private void SetDiskSizeInfo(SPSqlBackupRestoreConnection connection)
	{
		StringBuilder stringBuilder = new StringBuilder();
		AppendDiskSize(stringBuilder);
		if (base.Information != null)
		{
			base.Information.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SqlCommand", stringBuilder.ToString()));
		}
		m_DiskSize = ulong.MaxValue;
		SqlDataReader sqlDataReader = null;
		try
		{
			SqlCommand sqlCommand = new SqlCommand(stringBuilder.ToString(), connection.Connection);
			SetDatabaseName(sqlCommand);
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					sqlDataReader = sqlCommand.ExecuteReader();
				}
			}
			catch
			{
				throw;
			}
			sqlDataReader.Read();
			string s = sqlDataReader.GetValue(0).ToString();
			if (ulong.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out m_DiskSize))
			{
				m_FoundSize = true;
			}
		}
		catch (SqlException ex)
		{
			if (base.Information != null)
			{
				base.Information.Log(SPBackupRestoreLogSeverity.Warning, ex.Message);
				base.Information.Log(DeploymentLogSeverity.Debug, ex.StackTrace);
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}

	private void SetLocationInfo(SPSqlBackupRestoreConnection connection)
	{
		if (!string.IsNullOrEmpty(base.Location))
		{
			return;
		}
		SqlDataReader sqlDataReader = null;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(" SELECT name, filename, fileid FROM {0}.dbo.sysfiles ORDER BY fileid ", SqlSession.QuoteIdentifier(base.Name));
		try
		{
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Connection = connection.Connection;
			sqlCommand.CommandText = stringBuilder.ToString();
			sqlDataReader = sqlCommand.ExecuteReader();
			sqlDataReader.Read();
			m_InternalName = sqlDataReader.GetValue(0).ToString().Trim();
			base.Location = Path.GetDirectoryName(sqlDataReader.GetValue(1).ToString().Trim());
			if (sqlDataReader.Read())
			{
				m_InternalLogName = sqlDataReader.GetValue(0).ToString().Trim();
				string directoryName = Path.GetDirectoryName(sqlDataReader.GetValue(1).ToString().Trim());
				if (!string.IsNullOrEmpty(directoryName) && !string.Equals(base.Location, directoryName, StringComparison.InvariantCultureIgnoreCase))
				{
					base.Information.SetParameter("SPInternalLogLocation", directoryName);
				}
			}
			int num = 0;
			while (sqlDataReader.Read())
			{
				string value = sqlDataReader.GetValue(1).ToString().Trim();
				base.Information.SetParameter(string.Format(CultureInfo.InvariantCulture, "SqlPhysicalFile{0}", new object[1] { num }), value);
				base.Information.SetParameter(string.Format(CultureInfo.InvariantCulture, "SqlLogicalName{0}", new object[1] { num }), sqlDataReader.GetValue(0).ToString().Trim());
				num++;
			}
			if (num > 0)
			{
				base.Information.SetParameter("SqlFilegroups", num.ToString(CultureInfo.InvariantCulture));
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
		AddFilestreamFilegroups(connection);
	}

	private void AddFilestreamFilegroups(SPSqlBackupRestoreConnection connection)
	{
		SqlDataReader sqlDataReader = null;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(" SELECT name, physical_name FROM {0}.sys.database_files WHERE type = 2", SqlSession.QuoteIdentifier(base.Name));
		try
		{
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.Connection = connection.Connection;
			sqlCommand.CommandText = stringBuilder.ToString();
			sqlDataReader = sqlCommand.ExecuteReader();
			int num = 0;
			while (sqlDataReader.Read())
			{
				string value = sqlDataReader.GetValue(1).ToString().Trim();
				base.Information.SetParameter(string.Format(CultureInfo.InvariantCulture, "SqlFileStreamPhysicalFile{0}", new object[1] { num }), value);
				base.Information.SetParameter(string.Format(CultureInfo.InvariantCulture, "SqlFileStreamLogicalName{0}", new object[1] { num }), sqlDataReader.GetValue(0).ToString().Trim());
				num++;
			}
			if (num > 0)
			{
				base.Information.SetParameter("SqlFileStreams", num.ToString(CultureInfo.InvariantCulture));
			}
		}
		finally
		{
			sqlDataReader?.Close();
		}
	}
}
