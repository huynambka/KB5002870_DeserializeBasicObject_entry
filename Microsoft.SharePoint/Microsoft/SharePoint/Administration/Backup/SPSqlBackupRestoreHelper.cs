using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration.Backup
{
	// Token: 0x02000CCC RID: 3276
	internal abstract class SPSqlBackupRestoreHelper : SPBackupRestoreHelper
	{
		// Token: 0x06008CC9 RID: 36041 RVA: 0x003DD010 File Offset: 0x003DB210
		internal SPSqlBackupRestoreHelper(SPBackupRestoreInformation info, SPDatabase db, SqlConnectionStringBuilder sqlString)
			: base(info, sqlString.DataSource, string.Empty, sqlString.InitialCatalog)
		{
			this.Username = db.Username;
			this.m_Password = db.Password;
		}

		// Token: 0x06008CCA RID: 36042 RVA: 0x003DD042 File Offset: 0x003DB242
		protected SPSqlBackupRestoreHelper(SPBackupRestoreInformation info, string server, string name, string username, string password)
			: base(info, server, string.Empty, name)
		{
			this.m_Timeout = 3600;
			this.Username = username;
			this.m_Password = password;
		}

		// Token: 0x06008CCB RID: 36043 RVA: 0x003DD06D File Offset: 0x003DB26D
		protected SPSqlBackupRestoreHelper(SPBackupRestoreInformation info)
			: base(info)
		{
			this.m_Timeout = 3600;
		}

		// Token: 0x17002A3B RID: 10811
		// (get) Token: 0x06008CCC RID: 36044 RVA: 0x003DD081 File Offset: 0x003DB281
		internal SPSqlBackupRestoreConnection Connection
		{
			get
			{
				return this.m_Connection;
			}
		}

		// Token: 0x17002A3C RID: 10812
		// (get) Token: 0x06008CCD RID: 36045 RVA: 0x003DD089 File Offset: 0x003DB289
		// (set) Token: 0x06008CCE RID: 36046 RVA: 0x003DD09C File Offset: 0x003DB29C
		internal string Username
		{
			get
			{
				return base.Information.GetParameter("SPUserName");
			}
			set
			{
				string text = base.Trim(value);
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				base.Information.SetParameter("SPUserName", text);
			}
		}

		// Token: 0x17002A3D RID: 10813
		// (get) Token: 0x06008CCF RID: 36047 RVA: 0x003DD0CB File Offset: 0x003DB2CB
		internal string NewUsername
		{
			get
			{
				return base.GetNewValue("SPUserName");
			}
		}

		// Token: 0x17002A3E RID: 10814
		// (get) Token: 0x06008CD0 RID: 36048 RVA: 0x003DD0D8 File Offset: 0x003DB2D8
		internal string Password
		{
			get
			{
				return this.m_Password;
			}
		}

		// Token: 0x17002A3F RID: 10815
		// (get) Token: 0x06008CD1 RID: 36049 RVA: 0x003DD0E0 File Offset: 0x003DB2E0
		internal string NewPassword
		{
			get
			{
				return this.m_NewPassword;
			}
		}

		// Token: 0x17002A40 RID: 10816
		// (get) Token: 0x06008CD2 RID: 36050 RVA: 0x003DD0E8 File Offset: 0x003DB2E8
		internal bool HasNewUsername
		{
			get
			{
				return !string.IsNullOrEmpty(this.NewUsername);
			}
		}

		// Token: 0x17002A41 RID: 10817
		// (get) Token: 0x06008CD3 RID: 36051 RVA: 0x003DD0F8 File Offset: 0x003DB2F8
		internal bool HasNewPassword
		{
			get
			{
				return !string.IsNullOrEmpty(this.NewPassword);
			}
		}

		// Token: 0x06008CD4 RID: 36052 RVA: 0x003DD108 File Offset: 0x003DB308
		internal void CalculateTimeout(int dbSize)
		{
			if (dbSize > this.m_Timeout)
			{
				this.m_Timeout = dbSize;
			}
		}

		// Token: 0x06008CD5 RID: 36053 RVA: 0x003DD11C File Offset: 0x003DB31C
		internal string FormatTimeoutInHours()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0:N2}", new object[] { (double)this.m_Timeout / 3600.0 });
		}

		// Token: 0x06008CD6 RID: 36054
		protected abstract List<SqlCommand> BuildCommand(SPBackupRestoreInformation i, string filename, bool restart);

		// Token: 0x06008CD7 RID: 36055 RVA: 0x003DD15C File Offset: 0x003DB35C
		protected virtual void RetrieveParameters(SPBackupRestoreParameterCollection parameters)
		{
			if (parameters.Contains("SPTimeout"))
			{
				int num;
				if (int.TryParse(parameters["SPTimeout"].Value, NumberStyles.None, CultureInfo.InvariantCulture, out num))
				{
					this.m_Timeout = num;
				}
				else
				{
					base.Information.Log(SPBackupRestoreLogSeverity.Error, SPResource.GetString("TimeoutNotAnInteger", new object[0]));
				}
			}
			if (parameters.Contains("SPNewPassword"))
			{
				this.m_NewPassword = parameters["SPNewPassword"].Value;
			}
		}

		// Token: 0x06008CD8 RID: 36056 RVA: 0x003DD1DD File Offset: 0x003DB3DD
		protected virtual void UpdateParameters(SPBackupRestoreParameterCollection parameters)
		{
			parameters.SetParameter("SPTimeout", this.m_Timeout.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x06008CD9 RID: 36057 RVA: 0x003DD1FA File Offset: 0x003DB3FA
		public bool Abort()
		{
			if (this.m_Connection != null)
			{
				this.m_Connection.Close();
			}
			return true;
		}

		// Token: 0x06008CDA RID: 36058 RVA: 0x003DD210 File Offset: 0x003DB410
		public virtual bool Run(SPBackupRestoreInformation args)
		{
			if (args is SPRestoreInformation)
			{
				this.RetrieveParameters(args.Parameters);
			}
			else
			{
				this.UpdateParameters(base.Information.Parameters);
			}
			this.m_Connection = null;
			int num = 0;
			SPDatabase spdatabase = base.Information.Self.IBackupRestore as SPDatabase;
			if (base.Information.IsBackup)
			{
				string text = spdatabase.Password;
				this.m_Connection = new SPSqlBackupRestoreConnection(spdatabase.ConnectionString);
				this.m_Connection.LogConnectionString(base.Information);
				this.m_Connection.ConnectDatabase();
			}
			else
			{
				string text2 = (base.HasNewServer ? base.NewServer : base.Server);
				string text3 = (base.HasNewName ? base.NewName : base.Name);
				string text;
				string text4;
				if (string.IsNullOrEmpty(this.NewUsername))
				{
					text4 = null;
					text = null;
				}
				else
				{
					text4 = this.NewUsername;
					text = this.NewPassword;
					if (string.IsNullOrEmpty(this.m_NewPassword))
					{
						throw new SPException(SPResource.GetString("SQLAuthNeedsUserNamePassword", new object[0]));
					}
				}
				spdatabase.EnsureServerandServiceInstance(text2, text4, text, true);
				this.m_Connection = new SPSqlBackupRestoreConnection(text2, text3, text4, text);
				this.m_Connection.LogConnectionString(base.Information);
				this.m_Connection.Connect();
			}
			this.m_Connection.AddHandler(new SqlInfoMessageEventHandler(this.ConnectionHandler));
			string text5 = SPSqlBackupRestoreHelper.FileMappingName(base.Server, base.Name);
			SPBackupInformation spbackupInformation = args as SPBackupInformation;
			if (spbackupInformation != null && !spbackupInformation.IsDifferentialBackupRequested)
			{
				text5 = args.GenerateFileMapping(text5);
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						string text6 = Path.Combine(args.Location, text5);
						File.Delete(text6);
						this.m_DatabaseWatcher = new FileSystemWatcher();
						this.m_DatabaseWatcher.Path = args.Location;
						this.m_DatabaseWatcher.Filter = text5;
						this.m_DatabaseWatcher.NotifyFilter = NotifyFilters.LastWrite;
						this.m_DatabaseWatcher.Changed += this.OnChanged;
						this.m_DatabaseWatcher.EnableRaisingEvents = true;
					}
					goto IL_0221;
				}
				catch
				{
					throw;
				}
			}
			text5 = args.ReverseFileMapping(text5);
			IL_0221:
			List<SqlCommand> list = this.BuildCommand(args, text5, false);
			List<SqlCommand> list2 = this.BuildCommand(args, text5, true);
			int i = 0;
			while (i < list.Count)
			{
				bool flag = false;
				do
				{
					SqlCommand sqlCommand = (flag ? list2[i] : list[i]);
					if ((this.m_Connection.Connection.State & ConnectionState.Broken) != ConnectionState.Closed)
					{
						base.Information.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("SqlConnectionIsBroken", new object[0]));
						this.m_Connection.Close();
					}
					if (this.m_Connection.Connection.State == ConnectionState.Closed)
					{
						base.Information.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SqlRetryToConnect", new object[0]));
						this.m_Connection.Connect();
					}
					base.Information.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SqlCommandStartedAtTime", new object[] { DateTime.Now }));
					if (this.RunCommand(sqlCommand, args, num == 3, ref flag, this.m_Connection))
					{
						break;
					}
					if (flag)
					{
						base.Information.Log(SPBackupRestoreLogSeverity.Warning, SPResource.GetString("SqlCommandRestarted", new object[0]));
						num++;
						Thread.Sleep(15000 * num * num);
					}
					if (num > 3)
					{
						goto Block_15;
					}
				}
				while (flag);
				base.Information.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SqlCommandCompletedAtTime", new object[] { DateTime.Now }));
				i++;
				continue;
				Block_15:
				throw new global::System.ServiceProcess.TimeoutException();
			}
			return true;
		}

		// Token: 0x06008CDB RID: 36059 RVA: 0x003DD5D8 File Offset: 0x003DB7D8
		public static string FileMappingName(string server, string dbName)
		{
			return server + ":" + dbName + ".dat";
		}

		// Token: 0x06008CDC RID: 36060 RVA: 0x003DD5EB File Offset: 0x003DB7EB
		public void CloseConnection()
		{
			if (this.m_Connection != null)
			{
				this.m_Connection.Close();
				this.m_Connection = null;
			}
		}

		// Token: 0x06008CDD RID: 36061 RVA: 0x003DD608 File Offset: 0x003DB808
		private bool RunCommand(SqlCommand sqlCommand, SPBackupRestoreInformation args, bool throwOnRestart, ref bool restart, SPSqlBackupRestoreConnection connection)
		{
			SqlDataReader sqlDataReader = null;
			int num = -1;
			try
			{
				sqlCommand.Connection = connection.Connection;
				sqlCommand.CommandTimeout = this.m_Timeout;
				args.Log(sqlCommand);
				args.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SqlTimeoutSetTo", new object[] { this.FormatTimeoutInHours() }));
				sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
				if (sqlDataReader.HasRows && sqlDataReader.Read())
				{
					num = sqlDataReader.GetInt32(0);
					if (num == 1)
					{
						throw new SPException(SPResource.GetString("NewRestoreCannotOverwrite", new object[0]));
					}
				}
			}
			catch (Exception ex)
			{
				bool flag = false;
				if (ex.Message.StartsWith("Timeout", StringComparison.OrdinalIgnoreCase))
				{
					int num2 = (int)Math.Ceiling(100.0 / (double)(base.Information.CurrentProgress + 1)) + 1;
					this.m_Timeout *= num2;
					if (this.m_Timeout < 0)
					{
						this.m_Timeout = int.MaxValue;
					}
					base.Information.Log(SPBackupRestoreLogSeverity.Warning, ex.Message);
					restart = true;
				}
				else if (ex.Message.IndexOf("ALTER DATABASE", StringComparison.OrdinalIgnoreCase) > 0)
				{
					if (ex.Message.IndexOf("RESTORE DATABASE successfully", StringComparison.OrdinalIgnoreCase) <= 0)
					{
						throw;
					}
					base.Information.CurrentProgress = 100;
					flag = true;
				}
				else
				{
					if (throwOnRestart || num == 1)
					{
						throw;
					}
					base.Information.Log(SPBackupRestoreLogSeverity.Warning, ex.Message);
					base.Information.Log(DeploymentLogSeverity.Debug, ex.StackTrace);
					restart = true;
				}
				return flag;
			}
			finally
			{
				if (sqlDataReader != null)
				{
					sqlDataReader.Close();
				}
				if (this.m_DatabaseWatcher != null)
				{
					this.m_DatabaseWatcher.EnableRaisingEvents = false;
				}
			}
			return true;
		}

		// Token: 0x06008CDE RID: 36062 RVA: 0x003DD7DC File Offset: 0x003DB9DC
		private void ConnectionHandler(object sender, SqlInfoMessageEventArgs e)
		{
			string message = e.Message;
			int num = message.IndexOf(" ", StringComparison.OrdinalIgnoreCase);
			if (num > 0 && num < 4)
			{
				string text = message.Substring(0, num);
				int num2;
				if (int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out num2))
				{
					base.Information.CurrentProgress = num2;
					return;
				}
			}
			else
			{
				base.Information.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("SqlMessage", new object[] { message }));
			}
		}

		// Token: 0x06008CDF RID: 36063 RVA: 0x003DD850 File Offset: 0x003DBA50
		private void OnChanged(object source, FileSystemEventArgs e)
		{
			if (base.Information == null)
			{
				return;
			}
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					FileInfo fileInfo = new FileInfo(e.FullPath);
					long length = fileInfo.Length;
					if (length > this.m_ChangedSize)
					{
						base.Information.Log(SPBackupRestoreLogSeverity.Verbose, SPResource.GetString("BackupFileSizeChanged", new object[] { SPSqlBackupRestoreHelper.ConvertBytesToString(length) }));
						this.m_ChangedSize = length;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06008CE0 RID: 36064 RVA: 0x003DD8E4 File Offset: 0x003DBAE4
		private static string ConvertBytesToString(long value)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (value < 1024L)
			{
				stringBuilder.Append(value);
				stringBuilder.Append(" ");
			}
			else
			{
				double num = (double)value;
				int i;
				for (i = 0; i < SPSqlBackupRestoreHelper.SIZE.Length; i++)
				{
					num /= 1024.0;
					if (num < 1024.0)
					{
						break;
					}
				}
				stringBuilder.Append(num.ToString("F2", CultureInfo.InvariantCulture));
				stringBuilder.Append(" ");
				stringBuilder.Append(SPSqlBackupRestoreHelper.SIZE[i]);
			}
			stringBuilder.Append(SPSqlBackupRestoreHelper.BYTE);
			return stringBuilder.ToString();
		}

		// Token: 0x04004EB4 RID: 20148
		internal const string SP_TIMEOUT = "SPTimeout";

		// Token: 0x04004EB5 RID: 20149
		internal const int g_Timeout = 3600;

		// Token: 0x04004EB6 RID: 20150
		internal const int g_Retries = 3;

		// Token: 0x04004EB7 RID: 20151
		internal const int g_RetryTimeout = 15000;

		// Token: 0x04004EB8 RID: 20152
		private int m_Timeout;

		// Token: 0x04004EB9 RID: 20153
		private SPSqlBackupRestoreConnection m_Connection;

		// Token: 0x04004EBA RID: 20154
		private FileSystemWatcher m_DatabaseWatcher;

		// Token: 0x04004EBB RID: 20155
		private string m_Password;

		// Token: 0x04004EBC RID: 20156
		private string m_NewPassword;

		// Token: 0x04004EBD RID: 20157
		private long m_ChangedSize;

		// Token: 0x04004EBE RID: 20158
		private static readonly string BYTE = "B";

		// Token: 0x04004EBF RID: 20159
		private static readonly string[] SIZE = new string[] { "K", "M", "G", "T" };
	}
}
