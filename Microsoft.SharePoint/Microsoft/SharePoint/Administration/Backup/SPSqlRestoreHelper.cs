using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CD0 RID: 3280
	internal sealed class SPSqlRestoreHelper : SPSqlBackupRestoreHelper
	{
		// Token: 0x06008D06 RID: 36102 RVA: 0x003DE86A File Offset: 0x003DCA6A
		public SPSqlRestoreHelper(SPBackupRestoreInformation info)
			: base(info)
		{
			this.RetrieveParameters(info.Parameters);
		}

		// Token: 0x06008D07 RID: 36103 RVA: 0x003DE880 File Offset: 0x003DCA80
		private string GetNewLogLocation(SPBackupRestoreInformation info)
		{
			SPBackupRestoreParameter parameterObject = info.GetParameterObject("SPInternalLogLocation");
			if (parameterObject != null)
			{
				if (parameterObject.HasInputValue)
				{
					return parameterObject.InputValue;
				}
				if (!string.IsNullOrEmpty(parameterObject.Value))
				{
					return parameterObject.Value;
				}
			}
			if (!string.IsNullOrEmpty(base.NewLocation))
			{
				return base.NewLocation;
			}
			return base.Location;
		}

		// Token: 0x06008D08 RID: 36104 RVA: 0x003DE8DC File Offset: 0x003DCADC
		private string GetInternalLogName(SPBackupRestoreInformation info)
		{
			string text = info.GetParameter("SPInternalLogicalLogName");
			if (string.IsNullOrEmpty(text))
			{
				text = base.Name + "_log";
			}
			return text;
		}

		// Token: 0x06008D09 RID: 36105 RVA: 0x003DE910 File Offset: 0x003DCB10
		private string GetInternalName(SPBackupRestoreInformation info)
		{
			string text = info.GetParameter("SPInternalLogicalDatabaseName");
			if (string.IsNullOrEmpty(text))
			{
				text = base.Name;
			}
			return text;
		}

		// Token: 0x06008D0A RID: 36106 RVA: 0x003DE93C File Offset: 0x003DCB3C
		protected override void RetrieveParameters(SPBackupRestoreParameterCollection parameters)
		{
			base.RetrieveParameters(parameters);
			if (parameters.Contains("SPSqlFullLocation"))
			{
				this.m_PreviousLocation = parameters["SPSqlFullLocation"].Value;
			}
			if (parameters.Contains("SPSqlPreviousPosition"))
			{
				this.m_PreviousPosition = parameters["SPSqlPreviousPosition"].Value;
			}
		}

		// Token: 0x06008D0B RID: 36107 RVA: 0x003DE998 File Offset: 0x003DCB98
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
			}
			return flag;
		}

		// Token: 0x06008D0C RID: 36108 RVA: 0x003DE9CC File Offset: 0x003DCBCC
		protected override List<SqlCommand> BuildCommand(SPBackupRestoreInformation arguments, string filename, bool restart)
		{
			List<SqlCommand> list = new List<SqlCommand>();
			SPRestoreInformation sprestoreInformation = (SPRestoreInformation)arguments;
			if (sprestoreInformation.ParentRestore != null)
			{
				list.Add(this.BuildCommandCore(sprestoreInformation.ParentRestoreInformation, restart, true));
			}
			else if (sprestoreInformation.WasDifferentialBackupRequested)
			{
				list.Add(this.BuildCommandCore(sprestoreInformation, restart, true));
			}
			list.Add(this.BuildCommandCore(sprestoreInformation, restart, false));
			return list;
		}

		// Token: 0x06008D0D RID: 36109 RVA: 0x003DEA2C File Offset: 0x003DCC2C
		private SqlCommand BuildCommandCore(SPRestoreInformation args, bool restart, bool full)
		{
			string text;
			if (args.RestoreMethod == SPRestoreMethodType.Overwrite)
			{
				text = base.Name;
			}
			else
			{
				if (!base.HasNewName)
				{
					throw new SPException(SPResource.GetString("RestoreNewNameLocationNeeded", new object[0]));
				}
				text = base.NewName;
			}
			return this.BuildRestoreCommand(args, text, restart, full);
		}

		// Token: 0x06008D0E RID: 36110 RVA: 0x003DEA7C File Offset: 0x003DCC7C
		internal static SqlCommand BuildCommandBasic(string location, string databaseName, string renameString, string postRestoreAction)
		{
			SqlCommand sqlCommand = new SqlCommand();
			string text = "@db_location";
			sqlCommand.Parameters.AddWithValue(text, location);
			sqlCommand.Parameters.AddWithValue("@db_name", databaseName);
			sqlCommand.CommandText = SPSqlRestoreHelper.BuildRestoreCommandText(location, databaseName, renameString, text, postRestoreAction, false, true, 1, 5);
			return sqlCommand;
		}

		// Token: 0x06008D0F RID: 36111 RVA: 0x003DEACC File Offset: 0x003DCCCC
		private SqlCommand BuildRestoreCommand(SPRestoreInformation args, string databaseName, bool restart, bool isParent)
		{
			SqlCommand sqlCommand = new SqlCommand();
			string text = SPSqlBackupRestoreHelper.FileMappingName(args.Parameters["SPServer"].Value, args.Parameters["SPName"].Value);
			text = args.ReverseFileMapping(text);
			SPRestore sprestore = (SPRestore)args.BackupRestore;
			SPBackupDevice backupDevice = args.BackupDevice;
			int num = 1;
			string text2 = Path.Combine(backupDevice.Location, text);
			if (isParent)
			{
				if (!string.IsNullOrEmpty(this.m_PreviousLocation) && !this.m_PreviousLocation.Equals(text2))
				{
					text2 = this.m_PreviousLocation;
				}
				if (text2.StartsWith(sprestore.PreviousBackupDirectory, StringComparison.OrdinalIgnoreCase))
				{
					text2 = text2.Replace(sprestore.PreviousBackupDirectory, sprestore.CurrentRestoreDirectory);
				}
				if (!File.Exists(text2))
				{
					throw new SPException(SPResource.GetString("BackupFileNotFound", new object[] { text2 }));
				}
				if (!string.IsNullOrEmpty(this.m_PreviousPosition) && !int.TryParse(this.m_PreviousPosition, NumberStyles.None, CultureInfo.InvariantCulture, out num))
				{
					num = 1;
				}
			}
			else if (args.WasDifferentialBackupRequested)
			{
				num = 2;
			}
			string text3;
			if (!isParent)
			{
				text3 = "@db_location";
			}
			else
			{
				text3 = "@db_parent_location";
			}
			sqlCommand.Parameters.AddWithValue(text3, text2);
			string text4;
			if (args.RestoreMethod == SPRestoreMethodType.Overwrite)
			{
				text4 = null;
			}
			else
			{
				string text5 = Path.Combine(this.GetNewLogLocation(args), base.NewName);
				string text6;
				if (!string.IsNullOrEmpty(base.NewLocation))
				{
					text6 = Path.Combine(base.NewLocation, base.NewName);
				}
				else
				{
					text6 = Path.Combine(base.Location, base.NewName);
				}
				string internalName = this.GetInternalName(args);
				string text7 = text6 + ".mdf";
				string internalLogName = this.GetInternalLogName(args);
				string text8 = text5 + "_log.ldf";
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(", MOVE @db_OldName TO @db_NewFile");
				stringBuilder.Append(", MOVE @db_OldLogName TO @db_NewLogFile");
				this.AddNewFileGroups(args, stringBuilder, sqlCommand);
				this.AddNewFilestreamFilegroup(args, stringBuilder, sqlCommand);
				sqlCommand.Parameters.AddWithValue("@db_OldName", internalName);
				sqlCommand.Parameters.AddWithValue("@db_NewFile", text7);
				sqlCommand.Parameters.AddWithValue("@db_OldLogName", internalLogName);
				sqlCommand.Parameters.AddWithValue("@db_NewLogFile", text8);
				text4 = stringBuilder.ToString();
			}
			bool flag = !args.HasMoreRestore && (!isParent || !args.WasDifferentialBackupRequested);
			sqlCommand.CommandText = SPSqlRestoreHelper.BuildRestoreCommandText(text2, databaseName, text4, text3, null, restart, flag, num, args.UpdateProgress);
			sqlCommand.Parameters.AddWithValue("@db_name", databaseName);
			return sqlCommand;
		}

		// Token: 0x06008D10 RID: 36112 RVA: 0x003DED6C File Offset: 0x003DCF6C
		private static string BuildRestoreCommandText(string location, string databaseName, string renameString = null, string diskParamName = "@db_location", string postRestoreAction = null, bool restart = false, bool recovery = true, int position = 1, int updateProgress = 5)
		{
			if (!File.Exists(location))
			{
				throw new SPException(SPResource.GetString("BackupFileNotFound", new object[] { location }));
			}
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = renameString == null;
			stringBuilder.Append("\r\nIF EXISTS ( SELECT * FROM master..sysdatabases WHERE has_dbaccess(name)=1 AND name=@db_name )\r\nBEGIN\r\n");
			if (flag)
			{
				SPSqlHelper.SetSingleUserMode(stringBuilder, databaseName);
				SPSqlHelper.AddCode(stringBuilder, "END");
			}
			else
			{
				stringBuilder.Append("    SELECT 1 as ErrorCode\r\nEND\r\nELSE\r\nBEGIN");
			}
			stringBuilder.AppendFormat(" RESTORE DATABASE {0} ", SqlSession.QuoteIdentifier(databaseName));
			stringBuilder.Append("FROM DISK=");
			stringBuilder.Append(diskParamName);
			stringBuilder.AppendFormat(" WITH STATS={0}", updateProgress);
			stringBuilder.AppendFormat(", FILE={0}", position);
			if (flag)
			{
				stringBuilder.Append(", REPLACE");
			}
			else
			{
				stringBuilder.Append(renameString);
			}
			stringBuilder.Append(", NOREWIND, NOUNLOAD");
			SPSqlHelper.AppendTo(stringBuilder, "RESTART", restart);
			SPSqlHelper.AppendNoTo(stringBuilder, "RECOVERY", recovery);
			if (!string.IsNullOrEmpty(postRestoreAction))
			{
				stringBuilder.Append("\n" + postRestoreAction);
			}
			if (!flag)
			{
				SPSqlHelper.AddCode(stringBuilder, "END");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06008D11 RID: 36113 RVA: 0x003DEE94 File Offset: 0x003DD094
		private void AddNewFileGroups(SPRestoreInformation info, StringBuilder build, SqlCommand cmd)
		{
			SPBackupRestoreParameter spbackupRestoreParameter = info.GetParameterObject("SqlFilegroups");
			if (spbackupRestoreParameter != null)
			{
				int num = int.Parse(spbackupRestoreParameter.Value, CultureInfo.InvariantCulture);
				if (num < 0 || num > 20)
				{
					return;
				}
				for (int i = 0; i < num; i++)
				{
					spbackupRestoreParameter = info.GetParameterObject(string.Format(CultureInfo.InvariantCulture, "SqlPhysicalFile{0}", new object[] { i }));
					if (spbackupRestoreParameter != null)
					{
						string text = spbackupRestoreParameter.Value;
						if (spbackupRestoreParameter.HasInputValue)
						{
							text = spbackupRestoreParameter.InputValue;
						}
						spbackupRestoreParameter = info.GetParameterObject(string.Format(CultureInfo.InvariantCulture, "SqlLogicalName{0}", new object[] { i }));
						if (spbackupRestoreParameter != null)
						{
							string text2 = string.Format(CultureInfo.InvariantCulture, "@fg_old{0}", new object[] { i });
							string text3 = string.Format(CultureInfo.InvariantCulture, "@fg_new{0}", new object[] { i });
							build.AppendFormat(", MOVE {0} TO {1}", text2, text3);
							cmd.Parameters.AddWithValue(text2, spbackupRestoreParameter.Value);
							cmd.Parameters.AddWithValue(text3, text);
						}
					}
				}
			}
		}

		// Token: 0x06008D12 RID: 36114 RVA: 0x003DEFD0 File Offset: 0x003DD1D0
		private void AddNewFilestreamFilegroup(SPRestoreInformation info, StringBuilder build, SqlCommand cmd)
		{
			SPBackupRestoreParameter spbackupRestoreParameter = info.GetParameterObject("SqlFileStreams");
			if (spbackupRestoreParameter != null)
			{
				int num = int.Parse(spbackupRestoreParameter.Value, CultureInfo.InvariantCulture);
				if (num < 0 || num > 20)
				{
					return;
				}
				for (int i = 0; i < num; i++)
				{
					spbackupRestoreParameter = info.GetParameterObject(string.Format(CultureInfo.InvariantCulture, "SqlFileStreamPhysicalFile{0}", new object[] { i }));
					if (spbackupRestoreParameter != null)
					{
						string text = spbackupRestoreParameter.Value;
						if (spbackupRestoreParameter.HasInputValue)
						{
							text = spbackupRestoreParameter.InputValue;
						}
						spbackupRestoreParameter = info.GetParameterObject(string.Format(CultureInfo.InvariantCulture, "SqlFileStreamLogicalName{0}", new object[] { i }));
						if (spbackupRestoreParameter != null)
						{
							string text2 = string.Format(CultureInfo.InvariantCulture, "@fsfg_old{0}", new object[] { i });
							string text3 = string.Format(CultureInfo.InvariantCulture, "@fsfg_new{0}", new object[] { i });
							build.AppendFormat(", MOVE {0} TO {1}", text2, text3);
							cmd.Parameters.AddWithValue(text2, spbackupRestoreParameter.Value);
							cmd.Parameters.AddWithValue(text3, text);
						}
					}
				}
			}
		}

		// Token: 0x06008D13 RID: 36115 RVA: 0x003DF10C File Offset: 0x003DD30C
		internal bool IsRestoreComplete()
		{
			string text = (base.HasNewServer ? base.NewServer : base.Server);
			string text2 = (base.HasNewName ? base.NewName : base.Name);
			string text3 = (base.HasNewUsername ? base.NewUsername : base.Username);
			string text4 = (base.HasNewPassword ? base.NewPassword : base.Password);
			return this.IsRestoreComplete(text, text2, text3, text4);
		}

		// Token: 0x06008D14 RID: 36116 RVA: 0x003DF180 File Offset: 0x003DD380
		private bool IsRestoreComplete(string server, string dbName, string username, string password)
		{
			SPSqlBackupRestoreConnection spsqlBackupRestoreConnection = null;
			bool flag = false;
			bool flag2 = false;
			try
			{
				spsqlBackupRestoreConnection = new SPSqlBackupRestoreConnection(server, "master", username, password);
				spsqlBackupRestoreConnection.Connect();
				using (SqlCommand sqlCommand = new SqlCommand())
				{
					sqlCommand.CommandText = "USE [master]\r\n                        SELECT status FROM master..sysdatabases WHERE name=@db_name";
					sqlCommand.Parameters.AddWithValue("@db_name", dbName);
					if (base.Information != null)
					{
						base.Information.Log(sqlCommand);
					}
					sqlCommand.Connection = spsqlBackupRestoreConnection.Connection;
					using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
					{
						if (sqlDataReader.Read())
						{
							int @int = sqlDataReader.GetInt32(0);
							if ((@int & 40928) == 0)
							{
								flag2 = true;
							}
							if (base.Information != null)
							{
								base.Information.Log(DeploymentLogSeverity.Debug, SPResource.GetString("DatabaseStatus", new object[] { @int }));
							}
						}
					}
				}
				if (flag2)
				{
					using (SqlCommand sqlCommand2 = new SqlCommand())
					{
						sqlCommand2.CommandText = string.Format(CultureInfo.InvariantCulture, "SELECT TOP 1 1 FROM {0}..sysobjects", new object[] { SqlSession.QuoteIdentifier(dbName) });
						if (base.Information != null)
						{
							base.Information.Log(sqlCommand2);
						}
						sqlCommand2.Connection = spsqlBackupRestoreConnection.Connection;
						using (SqlDataReader sqlDataReader2 = sqlCommand2.ExecuteReader())
						{
							if (sqlDataReader2.Read())
							{
								flag = true;
							}
						}
					}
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
			catch (InvalidCastException)
			{
			}
			finally
			{
				if (spsqlBackupRestoreConnection != null)
				{
					spsqlBackupRestoreConnection.Close();
				}
			}
			return flag;
		}

		// Token: 0x06008D15 RID: 36117 RVA: 0x003DF3DC File Offset: 0x003DD5DC
		internal bool RemoveSingleUserMode()
		{
			string text = (base.HasNewServer ? base.NewServer : base.Server);
			string text2 = (base.HasNewName ? base.NewName : base.Name);
			string text3 = (base.HasNewUsername ? base.NewUsername : base.Username);
			string text4 = (base.HasNewPassword ? base.NewPassword : base.Password);
			return this.RemoveSingleUserMode(text, text2, text3, text4);
		}

		// Token: 0x06008D16 RID: 36118 RVA: 0x003DF450 File Offset: 0x003DD650
		private bool RemoveSingleUserMode(string server, string dbName, string username, string password)
		{
			SPSqlBackupRestoreConnection spsqlBackupRestoreConnection = null;
			bool flag = false;
			try
			{
				spsqlBackupRestoreConnection = new SPSqlBackupRestoreConnection(server, "master", username, password);
				spsqlBackupRestoreConnection.Connect();
				using (SqlCommand sqlCommand = new SqlCommand())
				{
					sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "USE [master]\r\nDECLARE @status int\r\nSELECT @status = status FROM master..sysdatabases WHERE name=@db_name\r\nif @status & 4096 = 4096 alter database {0} set single_user", new object[] { SqlSession.QuoteIdentifier(dbName) });
					base.Information.Log(sqlCommand);
					sqlCommand.Connection = spsqlBackupRestoreConnection.Connection;
					sqlCommand.ExecuteNonQuery();
					flag = true;
				}
			}
			finally
			{
				if (spsqlBackupRestoreConnection != null)
				{
					spsqlBackupRestoreConnection.Close();
				}
			}
			return flag;
		}

		// Token: 0x04004ECA RID: 20170
		private const int SysDatabaseStatusColumns = 40928;

		// Token: 0x04004ECB RID: 20171
		private string m_PreviousLocation;

		// Token: 0x04004ECC RID: 20172
		private string m_PreviousPosition;
	}
}
