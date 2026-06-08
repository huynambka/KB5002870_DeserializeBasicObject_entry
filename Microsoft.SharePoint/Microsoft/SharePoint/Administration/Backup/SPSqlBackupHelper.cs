using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CCD RID: 3277
	internal sealed class SPSqlBackupHelper : SPSqlBackupRestoreHelper
	{
		// Token: 0x06008CE2 RID: 36066 RVA: 0x003DD9D0 File Offset: 0x003DBBD0
		public SPSqlBackupHelper(SPBackupRestoreInformation info, string server, string database, string username, string password)
			: base(info, server, database, username, password)
		{
			this.m_DiskSize = ulong.MaxValue;
		}

		// Token: 0x06008CE3 RID: 36067 RVA: 0x003DD9E7 File Offset: 0x003DBBE7
		public ulong DiskSizeRequired()
		{
			this.FindSizeAndDirInfo();
			return this.m_DiskSize;
		}

		// Token: 0x06008CE4 RID: 36068 RVA: 0x003DD9F8 File Offset: 0x003DBBF8
		protected override void UpdateParameters(SPBackupRestoreParameterCollection parameters)
		{
			base.UpdateParameters(parameters);
			parameters.SetParameter("SPDiskSize", this.DiskSizeRequired().ToString(CultureInfo.InvariantCulture));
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
			if (!string.IsNullOrEmpty(this.m_InternalName) && !this.m_InternalName.Equals(base.Name))
			{
				parameters.SetParameter("SPInternalLogicalDatabaseName", this.m_InternalName);
			}
			if (!string.IsNullOrEmpty(this.m_InternalLogName) && !string.Equals(this.m_InternalLogName, base.Name + "_log", StringComparison.InvariantCultureIgnoreCase))
			{
				parameters.SetParameter("SPInternalLogicalLogName", this.m_InternalLogName);
			}
		}

		// Token: 0x06008CE5 RID: 36069 RVA: 0x003DDAEC File Offset: 0x003DBCEC
		public sealed override bool Run(SPBackupRestoreInformation args)
		{
			bool flag = true;
			try
			{
				flag = base.Run(args);
			}
			finally
			{
				base.CloseConnection();
				this.SetParentDirectoryAndPosition(args);
			}
			return flag;
		}

		// Token: 0x06008CE6 RID: 36070 RVA: 0x003DDB24 File Offset: 0x003DBD24
		protected override List<SqlCommand> BuildCommand(SPBackupRestoreInformation arguments, string filename, bool restart)
		{
			List<SqlCommand> list = new List<SqlCommand>();
			SPBackupInformation spbackupInformation = (SPBackupInformation)arguments;
			SPBackupDevice backupDevice = spbackupInformation.BackupDevice;
			string text = backupDevice.Location + filename;
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.Text;
			StringBuilder stringBuilder = new StringBuilder(136);
			stringBuilder.AppendFormat("BACKUP DATABASE {0} TO DISK=@db_loc", SqlSession.QuoteIdentifier(base.Name));
			stringBuilder.AppendFormat(" WITH NAME=@db_name, STATS={0},", spbackupInformation.UpdateProgress);
			stringBuilder.Append(" NOINIT, NOSKIP, NOFORMAT, NOREWIND ");
			if (spbackupInformation.BackupMethod == SPBackupMethodType.Differential || spbackupInformation.IsDifferentialBackupRequested)
			{
				stringBuilder.Append(", DIFFERENTIAL");
			}
			sqlCommand.CommandText = stringBuilder.ToString();
			this.SetDatabaseName(sqlCommand);
			sqlCommand.Parameters.AddWithValue("@db_loc", text);
			list.Add(sqlCommand);
			return list;
		}

		// Token: 0x06008CE7 RID: 36071 RVA: 0x003DDBFC File Offset: 0x003DBDFC
		private void SetParentDirectoryAndPosition(SPBackupRestoreInformation arguments)
		{
			if (arguments.BackupMethod != SPBackupMethodType.Differential)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			SPSqlBackupHelper.AppendLastFullBackup(stringBuilder);
			arguments.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SqlCommand", new object[] { stringBuilder.ToString() }));
			SPDatabase spdatabase = arguments.Self.IBackupRestore as SPDatabase;
			SPSqlBackupRestoreConnection spsqlBackupRestoreConnection = new SPSqlBackupRestoreConnection(spdatabase.ConnectionString);
			spsqlBackupRestoreConnection.LogConnectionString(arguments);
			spsqlBackupRestoreConnection.Connect();
			SqlDataReader sqlDataReader = null;
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand(stringBuilder.ToString(), spsqlBackupRestoreConnection.Connection))
				{
					this.SetDatabaseName(sqlCommand);
					sqlDataReader = sqlCommand.ExecuteReader();
					if (sqlDataReader.Read())
					{
						string text = sqlDataReader.GetValue(0).ToString();
						string text2 = sqlDataReader.GetValue(1).ToString();
						if (text.IndexOf("spbr") == -1 || text.Substring(0, 6) != arguments.Location.Substring(0, 6))
						{
							arguments.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("SqlFullBackup", new object[] { base.Name }));
						}
						arguments.SetParameter("SPSqlFullLocation", text);
						arguments.SetParameter("SPSqlPreviousPosition", text2);
					}
				}
			}
			finally
			{
				if (sqlDataReader != null)
				{
					sqlDataReader.Close();
				}
				spsqlBackupRestoreConnection.Close();
			}
		}

		// Token: 0x06008CE8 RID: 36072 RVA: 0x003DDD64 File Offset: 0x003DBF64
		private static void AppendLastFullBackup(StringBuilder build)
		{
			build.Append("\r\nUSE [msdb]\r\nSELECT TOP 1\r\n    f.physical_device_name, b.position\r\nFROM backupmediafamily f, backupset b\r\nWHERE b.database_name=@db_name and b.Type=N'D' and\r\n    f.media_set_id = b.media_set_id\r\nORDER BY backup_finish_date DESC\r\n");
		}

		// Token: 0x06008CE9 RID: 36073 RVA: 0x003DDD72 File Offset: 0x003DBF72
		private void SetDatabaseName(SqlCommand sqlCommand)
		{
			sqlCommand.Parameters.AddWithValue("@db_name", base.Name);
		}

		// Token: 0x06008CEA RID: 36074 RVA: 0x003DDD8B File Offset: 0x003DBF8B
		private void AppendDiskSize(StringBuilder build)
		{
			build.AppendFormat("\r\nUSE [master]\r\nIF EXISTS (SELECT * FROM master.dbo.sysdatabases WHERE name=@db_name)\r\nBEGIN\r\n     SELECT sum(convert(float,size)) * (8192.0) from {0}.dbo.sysfiles\r\nEND\r\nELSE\r\nBEGIN\r\n    SELECT 0\r\nEND", SqlSession.QuoteIdentifier(base.Name));
		}

		// Token: 0x06008CEB RID: 36075 RVA: 0x003DDDA4 File Offset: 0x003DBFA4
		private void FindSizeAndDirInfo()
		{
			SPSqlBackupRestoreConnection spsqlBackupRestoreConnection = null;
			if (this.m_FoundSize && !string.IsNullOrEmpty(base.Location))
			{
				return;
			}
			try
			{
				SPDatabase spdatabase = base.Information.Self.IBackupRestore as SPDatabase;
				spsqlBackupRestoreConnection = new SPSqlBackupRestoreConnection(spdatabase.ConnectionString);
				if (base.Information != null)
				{
					spsqlBackupRestoreConnection.LogConnectionString(base.Information);
				}
				spsqlBackupRestoreConnection.ConnectDatabase();
				if (!this.m_FoundSize)
				{
					this.SetDiskSizeInfo(spsqlBackupRestoreConnection);
				}
				if (string.IsNullOrEmpty(base.Location))
				{
					this.SetLocationInfo(spsqlBackupRestoreConnection);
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
				spsqlBackupRestoreConnection.Close();
			}
		}

		// Token: 0x06008CEC RID: 36076 RVA: 0x003DDE80 File Offset: 0x003DC080
		private void SetDiskSizeInfo(SPSqlBackupRestoreConnection connection)
		{
			StringBuilder stringBuilder = new StringBuilder();
			this.AppendDiskSize(stringBuilder);
			if (base.Information != null)
			{
				base.Information.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SqlCommand", new object[] { stringBuilder.ToString() }));
			}
			this.m_DiskSize = ulong.MaxValue;
			SqlDataReader sqlDataReader = null;
			try
			{
				SqlCommand sqlCommand = new SqlCommand(stringBuilder.ToString(), connection.Connection);
				this.SetDatabaseName(sqlCommand);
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
				string text = sqlDataReader.GetValue(0).ToString();
				if (ulong.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out this.m_DiskSize))
				{
					this.m_FoundSize = true;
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
				if (sqlDataReader != null)
				{
					sqlDataReader.Close();
				}
			}
		}

		// Token: 0x06008CED RID: 36077 RVA: 0x003DDFB4 File Offset: 0x003DC1B4
		private void SetLocationInfo(SPSqlBackupRestoreConnection connection)
		{
			if (string.IsNullOrEmpty(base.Location))
			{
				SqlDataReader sqlDataReader = null;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendFormat(" SELECT name, filename, fileid FROM {0}.dbo.sysfiles ORDER BY fileid ", SqlSession.QuoteIdentifier(base.Name));
				try
				{
					sqlDataReader = new SqlCommand
					{
						CommandType = CommandType.Text,
						Connection = connection.Connection,
						CommandText = stringBuilder.ToString()
					}.ExecuteReader();
					sqlDataReader.Read();
					this.m_InternalName = sqlDataReader.GetValue(0).ToString().Trim();
					base.Location = Path.GetDirectoryName(sqlDataReader.GetValue(1).ToString().Trim());
					if (sqlDataReader.Read())
					{
						this.m_InternalLogName = sqlDataReader.GetValue(0).ToString().Trim();
						string directoryName = Path.GetDirectoryName(sqlDataReader.GetValue(1).ToString().Trim());
						if (!string.IsNullOrEmpty(directoryName) && !string.Equals(base.Location, directoryName, StringComparison.InvariantCultureIgnoreCase))
						{
							base.Information.SetParameter("SPInternalLogLocation", directoryName);
						}
					}
					int num = 0;
					while (sqlDataReader.Read())
					{
						string text = sqlDataReader.GetValue(1).ToString().Trim();
						base.Information.SetParameter(string.Format(CultureInfo.InvariantCulture, "SqlPhysicalFile{0}", new object[] { num }), text);
						base.Information.SetParameter(string.Format(CultureInfo.InvariantCulture, "SqlLogicalName{0}", new object[] { num }), sqlDataReader.GetValue(0).ToString().Trim());
						num++;
					}
					if (num > 0)
					{
						base.Information.SetParameter("SqlFilegroups", num.ToString(CultureInfo.InvariantCulture));
					}
				}
				finally
				{
					if (sqlDataReader != null)
					{
						sqlDataReader.Close();
					}
				}
				this.AddFilestreamFilegroups(connection);
			}
		}

		// Token: 0x06008CEE RID: 36078 RVA: 0x003DE1A4 File Offset: 0x003DC3A4
		private void AddFilestreamFilegroups(SPSqlBackupRestoreConnection connection)
		{
			SqlDataReader sqlDataReader = null;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(" SELECT name, physical_name FROM {0}.sys.database_files WHERE type = 2", SqlSession.QuoteIdentifier(base.Name));
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand())
				{
					sqlCommand.CommandType = CommandType.Text;
					sqlCommand.Connection = connection.Connection;
					sqlCommand.CommandText = stringBuilder.ToString();
					sqlDataReader = sqlCommand.ExecuteReader();
					int num = 0;
					while (sqlDataReader.Read())
					{
						string text = sqlDataReader.GetValue(1).ToString().Trim();
						base.Information.SetParameter(string.Format(CultureInfo.InvariantCulture, "SqlFileStreamPhysicalFile{0}", new object[] { num }), text);
						base.Information.SetParameter(string.Format(CultureInfo.InvariantCulture, "SqlFileStreamLogicalName{0}", new object[] { num }), sqlDataReader.GetValue(0).ToString().Trim());
						num++;
					}
					if (num > 0)
					{
						base.Information.SetParameter("SqlFileStreams", num.ToString(CultureInfo.InvariantCulture));
					}
				}
			}
			finally
			{
				if (sqlDataReader != null)
				{
					sqlDataReader.Close();
				}
			}
		}

		// Token: 0x04004EC0 RID: 20160
		private bool m_FoundSize;

		// Token: 0x04004EC1 RID: 20161
		private ulong m_DiskSize;

		// Token: 0x04004EC2 RID: 20162
		private string m_InternalName;

		// Token: 0x04004EC3 RID: 20163
		private string m_InternalLogName;
	}
}
