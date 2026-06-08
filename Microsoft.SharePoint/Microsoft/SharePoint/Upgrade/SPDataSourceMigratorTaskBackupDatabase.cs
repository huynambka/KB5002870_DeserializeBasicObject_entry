using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003377 RID: 13175
	internal class SPDataSourceMigratorTaskBackupDatabase : SPDataSourceMigratorTask
	{
		// Token: 0x0601EE73 RID: 126579 RVA: 0x00AA5964 File Offset: 0x00AA3B64
		internal SPDataSourceMigratorTaskBackupDatabase(SqlSession session, string sourceDatabaseName, string backupFileFullPath, BackupPhysicalNameMatcher matcher, ArrayList backupDatabaseFileList)
			: base(false, "BackupDatabase")
		{
			string text = base.GetType().Name + " constructor";
			SPDataSourceMigratorException.ThrowExIfNullArg(session, "session", text);
			SPDataSourceMigratorException.ThrowExIfNullArg(sourceDatabaseName, "sourceDatabaseName", text);
			SPDataSourceMigratorException.ThrowExIfNullArg(backupFileFullPath, "backupFileFullPath", text);
			SPDataSourceMigratorException.ThrowExIfNullArg(matcher, "matcher", text);
			SPDataSourceMigratorException.ThrowExIfNullArg(backupDatabaseFileList, "backupDatabaseFileList", text);
			this.session = session;
			this.sourceDatabaseName = sourceDatabaseName;
			this.backupFileFullPath = backupFileFullPath;
			this.matcher = matcher;
			this.backupDatabaseFileList = backupDatabaseFileList;
		}

		// Token: 0x0601EE74 RID: 126580 RVA: 0x00AA59F8 File Offset: 0x00AA3BF8
		private void SetACL()
		{
			FileInfo fileInfo = new FileInfo(this.backupFileFullPath);
			DirectoryInfo directory = fileInfo.Directory;
			DirectorySecurity directorySecurity = directory.GetAccessControl();
			if (!directorySecurity.AreAccessRulesCanonical)
			{
				directorySecurity = SPProvisioningAssistant.CreateDuplicateAcl<DirectorySecurity>(directorySecurity);
			}
			directorySecurity.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
			directory.SetAccessControl(directorySecurity);
		}

		// Token: 0x0601EE75 RID: 126581 RVA: 0x00AA5A50 File Offset: 0x00AA3C50
		protected override void _DoTask()
		{
			this.log.DebugLog("Backup file will be {0}", new object[] { this.backupFileFullPath });
			this.SetACL();
			try
			{
				this.GetFilesList();
				using (SqlCommand sqlCommand = new SqlCommand("BACKUP DATABASE @DatabaseName TO DISK=@FileFullPath"))
				{
					sqlCommand.CommandType = CommandType.Text;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@DatabaseName", SqlDbType.NVarChar, 512);
					sqlParameter.Value = this.sourceDatabaseName;
					SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@FileFullPath", SqlDbType.NVarChar, 512);
					sqlParameter2.Value = this.backupFileFullPath;
					this.log.DebugLog("Query going to be run: ", new object[0]);
					this.log.DebugLog(sqlCommand);
					this.session.ExecuteNonQuery(sqlCommand);
					this.undoNeeded = true;
				}
			}
			catch (Exception ex)
			{
				this.log.ErrorLog(ex);
				throw;
			}
		}

		// Token: 0x0601EE76 RID: 126582 RVA: 0x00AA5B58 File Offset: 0x00AA3D58
		protected override void _UndoTask()
		{
			if (this.backupFileFullPath != null)
			{
				File.Delete(this.backupFileFullPath);
			}
		}

		// Token: 0x0601EE77 RID: 126583 RVA: 0x00AA5B70 File Offset: 0x00AA3D70
		private void GetFilesList()
		{
			this.log.EnterMethod("GetFilesList");
			string text = "SP_HELPFILE";
			this.backupDatabaseFileList.Clear();
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand(text))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					using (SqlDataReader sqlDataReader = this.session.ExecuteReader(sqlCommand))
					{
						while (sqlDataReader.Read())
						{
							string @string = sqlDataReader.GetString(0);
							string string2 = sqlDataReader.GetString(2);
							this.log.DebugLog(string.Format(CultureInfo.InvariantCulture, "File \"{0}\" is associated with Database.", new object[] { string2 }), new object[0]);
							this.backupDatabaseFileList.Add(new DBFile(@string, string2, this.matcher));
						}
					}
				}
			}
			catch (SqlException ex)
			{
				this.log.DebugLog(string.Format(CultureInfo.InvariantCulture, "Fail to get files list, with exception {0}", new object[] { ex.ToString() }), new object[0]);
				this.log.ErrorLog(ex);
				throw;
			}
			this.log.LeaveMethod("GetFilesList");
		}

		// Token: 0x04019635 RID: 103989
		private SqlSession session;

		// Token: 0x04019636 RID: 103990
		private string sourceDatabaseName;

		// Token: 0x04019637 RID: 103991
		private string backupFileFullPath;

		// Token: 0x04019638 RID: 103992
		private BackupPhysicalNameMatcher matcher;

		// Token: 0x04019639 RID: 103993
		private ArrayList backupDatabaseFileList;
	}
}
