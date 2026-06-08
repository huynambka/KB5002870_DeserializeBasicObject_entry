using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200336E RID: 13166
	internal class SPDataSourceMigrator
	{
		// Token: 0x0601EE21 RID: 126497 RVA: 0x00AA47FF File Offset: 0x00AA29FF
		internal SPDataSourceMigrator()
		{
			this.taskList = new ArrayList();
			this.dir = null;
			this.backupFileName = null;
			this.destDatabaseFilesBaseName = null;
			this.backupDatabase = null;
			this.debugMod = false;
		}

		// Token: 0x0601EE22 RID: 126498 RVA: 0x00AA4838 File Offset: 0x00AA2A38
		internal static void GetDiskFreeSpace(string directoryName, out ulong freeBytesAvailable, out ulong totalNumberOfBytes)
		{
			ulong num;
			if (SPKernel32.GetDiskFreeSpaceEx(directoryName, out freeBytesAvailable, out totalNumberOfBytes, out num) == 0)
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				if (5 == lastWin32Error)
				{
					freeBytesAvailable = (totalNumberOfBytes = 0UL);
				}
			}
		}

		// Token: 0x0601EE23 RID: 126499 RVA: 0x00AA4864 File Offset: 0x00AA2A64
		internal bool ExistsDatabase(SqlSession sessionSafe, string databaseName)
		{
			SPDataSourceMigrator.log.EnterMethod("ExistsDatabase");
			bool flag = false;
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand("SELECT @dbid = DB_ID(@DatabaseName)"))
				{
					sqlCommand.CommandType = CommandType.Text;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@dbid", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.Output;
					SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@DatabaseName", SqlDbType.NVarChar, 128);
					sqlParameter2.Value = databaseName;
					sessionSafe.ExecuteNonQuery(sqlCommand);
					flag = DBNull.Value != sqlParameter.Value;
				}
			}
			catch (SqlException ex)
			{
				SPDataSourceMigrator.log.ErrorLog(ex);
				flag = false;
			}
			SPDataSourceMigrator.log.LeaveMethod("ExistsDatabase");
			return flag;
		}

		// Token: 0x0601EE24 RID: 126500 RVA: 0x00AA4934 File Offset: 0x00AA2B34
		internal static int DiskSize(string dir, out ulong freeBytesAvailable, out ulong totalBytes)
		{
			ulong num = 0UL;
			ulong num2 = 0UL;
			try
			{
				SPBackupRestoreConsole.DiskSize(dir, out num, out num2);
			}
			catch (Win32Exception)
			{
				num2 = (num = 0UL);
			}
			freeBytesAvailable = num;
			totalBytes = num2;
			return 0;
		}

		// Token: 0x17009FB9 RID: 40889
		// (get) Token: 0x0601EE25 RID: 126501 RVA: 0x00AA4974 File Offset: 0x00AA2B74
		// (set) Token: 0x0601EE26 RID: 126502 RVA: 0x00AA497C File Offset: 0x00AA2B7C
		internal string Dir
		{
			get
			{
				return this.dir;
			}
			set
			{
				string text = value;
				if (!text.EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.OrdinalIgnoreCase))
				{
					text += Path.DirectorySeparatorChar;
				}
				if (!Directory.Exists(text))
				{
					SPDataSourceMigratorException.ThrowEx(SPResource.GetString("Dir0NotExists", new object[] { text }));
				}
				this.dir = text;
			}
		}

		// Token: 0x17009FBA RID: 40890
		// (get) Token: 0x0601EE27 RID: 126503 RVA: 0x00AA49DC File Offset: 0x00AA2BDC
		// (set) Token: 0x0601EE28 RID: 126504 RVA: 0x00AA49E4 File Offset: 0x00AA2BE4
		internal string BackupFileName
		{
			get
			{
				return this.backupFileName;
			}
			set
			{
				this.backupFileName = value;
			}
		}

		// Token: 0x17009FBB RID: 40891
		// (get) Token: 0x0601EE29 RID: 126505 RVA: 0x00AA49ED File Offset: 0x00AA2BED
		// (set) Token: 0x0601EE2A RID: 126506 RVA: 0x00AA49F5 File Offset: 0x00AA2BF5
		internal string DestDatabaseFilesBaseName
		{
			get
			{
				return this.destDatabaseFilesBaseName;
			}
			set
			{
				this.destDatabaseFilesBaseName = value;
			}
		}

		// Token: 0x17009FBC RID: 40892
		// (get) Token: 0x0601EE2B RID: 126507 RVA: 0x00AA49FE File Offset: 0x00AA2BFE
		// (set) Token: 0x0601EE2C RID: 126508 RVA: 0x00AA4A06 File Offset: 0x00AA2C06
		internal string BackupDatabase
		{
			get
			{
				return this.backupDatabase;
			}
			set
			{
				this.backupDatabase = value;
			}
		}

		// Token: 0x17009FBD RID: 40893
		// (get) Token: 0x0601EE2D RID: 126509 RVA: 0x00AA4A0F File Offset: 0x00AA2C0F
		// (set) Token: 0x0601EE2E RID: 126510 RVA: 0x00AA4A17 File Offset: 0x00AA2C17
		internal bool DebugMod
		{
			get
			{
				return this.debugMod;
			}
			set
			{
				this.debugMod = value;
			}
		}

		// Token: 0x17009FBE RID: 40894
		// (get) Token: 0x0601EE2F RID: 126511 RVA: 0x00AA4A20 File Offset: 0x00AA2C20
		// (set) Token: 0x0601EE30 RID: 126512 RVA: 0x00AA4A2C File Offset: 0x00AA2C2C
		internal bool VerboseMod
		{
			get
			{
				return SPDataSourceMigratorLog.Destinations.ToConsole;
			}
			set
			{
				SPDataSourceMigratorLog.VerboseLogEnabled = value;
				SPDataSourceMigratorLog.Destinations.ToConsole = value;
			}
		}

		// Token: 0x0601EE31 RID: 126513 RVA: 0x00AA4A40 File Offset: 0x00AA2C40
		internal void Migrate(ISPDataSourceMigrator migrator)
		{
			SPDataSourceMigrator.log.EnterMethod("Migrate");
			int indentLevel = SPDataSourceMigratorLog.IndentLevel;
			try
			{
				this.internalMigrate(migrator);
			}
			catch (Exception ex)
			{
				SPDataSourceMigrator.log.ErrorLog("Migrate failed with an exception. {0}", new object[] { ex });
				throw;
			}
			finally
			{
				SPDataSourceMigratorLog.IndentLevel = indentLevel;
				SPDataSourceMigrator.log.LeaveMethod("Migrate");
			}
		}

		// Token: 0x0601EE32 RID: 126514 RVA: 0x00AA4AC0 File Offset: 0x00AA2CC0
		internal void internalMigrate(ISPDataSourceMigrator migrator)
		{
			this.taskList = new ArrayList();
			ArrayList arrayList = new ArrayList();
			SPDataSourceMigrator.log.DebugLog("Debug mod is {0}", new object[] { this.debugMod });
			SPDataSourceMigrator.log.DebugLog("Test if database {0} exists", new object[] { migrator.SourceDatabaseName });
			SPDataSourceMigrator.log.increaseIndentLevel();
			bool flag = this.ExistsDatabase(migrator.SourceSqlSessionSafe, migrator.SourceDatabaseName);
			SPDataSourceMigrator.log.decreaseIndentLevel();
			if (!flag)
			{
				SPDataSourceMigratorException.ThrowEx(SPResource.GetString("SourceNotExist", new object[0]));
			}
			SPDataSourceMigrator.log.DebugLog("Test if dest database instance exists", new object[0]);
			SPDataSourceMigrator.log.increaseIndentLevel();
			flag = this.ExistsDatabase(migrator.DestSqlSessionSafe, "MASTER");
			SPDataSourceMigrator.log.decreaseIndentLevel();
			if (!flag)
			{
				SPDataSourceMigratorException.ThrowEx(SPResource.GetString("DestInstanceNotExist", new object[0]));
			}
			SPDataSourceMigrator.log.DebugLog("Test if database {0} exists", new object[] { migrator.DestDatabaseName });
			SPDataSourceMigrator.log.increaseIndentLevel();
			flag = this.ExistsDatabase(migrator.DestSqlSessionSafe, migrator.DestDatabaseName);
			SPDataSourceMigrator.log.decreaseIndentLevel();
			if (flag)
			{
				SPDataSourceMigratorException.ThrowEx(SPResource.GetString("DestAlreadyExist", new object[0]));
			}
			SPDataSourceMigratorTaskMakeSingleUser spdataSourceMigratorTaskMakeSingleUser = new SPDataSourceMigratorTaskMakeSingleUser(migrator.SourceSqlSessionSafe, migrator.SourceDatabaseName);
			this.runTask(spdataSourceMigratorTaskMakeSingleUser);
			SPDataSourceMigrator.log.increaseIndentLevel();
			if (!migrator.Migrateable())
			{
				SPDataSourceMigratorException.ThrowEx(SPResource.GetString("MigrationNotPossible", new object[0]));
			}
			SPDataSourceMigrator.log.decreaseIndentLevel();
			SPDataSourceMigrator.log.increaseIndentLevel();
			uint num = SPDataSourceMigratorUtilitiesForTasks.DatabaseSize(migrator.SourceSqlSession, true);
			SPDataSourceMigrator.log.decreaseIndentLevel();
			SPDataSourceMigrator.log.DebugLog("Total size of the source database is {0} KB", new object[] { num });
			string text;
			if (this.dir == null)
			{
				try
				{
					text = SPDataSourceMigratorUtilitiesForTasks.SQLDataDir(migrator.DestSqlSessionSafe) + Path.DirectorySeparatorChar;
					goto IL_0212;
				}
				catch (SPDataSourceMigratorException)
				{
					text = null;
					throw;
				}
			}
			text = this.dir;
			IL_0212:
			SPDataSourceMigrator.log.DebugLog("Directory {0} will be used for new database files.", new object[] { text });
			SPDataSourceMigrator.log.increaseIndentLevel();
			ulong num2;
			ulong num3;
			SPDataSourceMigrator.GetDiskFreeSpace(text, out num2, out num3);
			SPDataSourceMigrator.log.decreaseIndentLevel();
			SPDataSourceMigrator.log.DebugLog("For dir \"{0}\": free/total bytes: {1} / {2}", new object[] { text, num2, num3 });
			ulong num4 = (ulong)num << 10;
			if (num4 > num2 || num4 * 2UL > num2)
			{
				SPDataSourceMigrator.log.ErrorLog("There is not enough space for backup", new object[0]);
				SPDataSourceMigratorException.ThrowEx(SPResource.GetString("NotEnoughDiskSize", new object[0]));
			}
			SPDataSourceMigratorTaskMakeReadOnly spdataSourceMigratorTaskMakeReadOnly = new SPDataSourceMigratorTaskMakeReadOnly(migrator.SourceSqlSessionSafe, migrator.SourceDatabaseName);
			this.runTask(spdataSourceMigratorTaskMakeReadOnly);
			string text2;
			if (this.backupFileName == null)
			{
				do
				{
					Guid guid = Guid.NewGuid();
					text2 = text + migrator.SourceDatabaseName + guid.ToString("N");
				}
				while (new FileInfo(text2).Exists);
			}
			else
			{
				text2 = text + this.backupFileName;
			}
			string text3;
			if (this.destDatabaseFilesBaseName == null)
			{
				text3 = text + migrator.DestDatabaseName + "file_";
			}
			else
			{
				text3 = text + this.destDatabaseFilesBaseName;
			}
			BackupPhysicalNameMatcher backupPhysicalNameMatcher = new BackupPhysicalNameMatcher(text3);
			SPDataSourceMigratorTaskBackupDatabase spdataSourceMigratorTaskBackupDatabase = new SPDataSourceMigratorTaskBackupDatabase(migrator.SourceSqlSession, migrator.SourceDatabaseName, text2, backupPhysicalNameMatcher, arrayList);
			this.runTask(spdataSourceMigratorTaskBackupDatabase);
			string text4;
			if (this.backupDatabase == null)
			{
				do
				{
					Guid guid2 = Guid.NewGuid();
					text4 = migrator.SourceDatabaseName + guid2.ToString("N");
				}
				while (this.ExistsDatabase(migrator.SourceSqlSessionSafe, text4));
			}
			else
			{
				text4 = this.backupDatabase;
			}
			SPDataSourceMigratorTaskRestoreDatabase spdataSourceMigratorTaskRestoreDatabase = new SPDataSourceMigratorTaskRestoreDatabase(migrator.SourceSqlSessionSafe, text2, text4, arrayList);
			this.runTask(spdataSourceMigratorTaskRestoreDatabase);
			spdataSourceMigratorTaskBackupDatabase.UndoTask();
			SPDataSourceMigrator.log.DebugLog("Database is restored as {0}", new object[] { text4 });
			SPDataSourceMigratorTaskPreDetach spdataSourceMigratorTaskPreDetach = new SPDataSourceMigratorTaskPreDetach(migrator, text4);
			this.runTask(spdataSourceMigratorTaskPreDetach);
			SqlConnection.ClearAllPools();
			SPDataSourceMigratorTaskDetach spdataSourceMigratorTaskDetach = new SPDataSourceMigratorTaskDetach(migrator.SourceSqlSessionSafe, text4, arrayList);
			this.runTask(spdataSourceMigratorTaskDetach);
			spdataSourceMigratorTaskRestoreDatabase.undoNeeded = false;
			SPDataSourceMigratorTaskAttach spdataSourceMigratorTaskAttach = new SPDataSourceMigratorTaskAttach(migrator.DestSqlSessionSafe, migrator.DestDatabaseName, arrayList);
			this.runTask(spdataSourceMigratorTaskAttach);
			SPDataSourceMigratorTaskPostAttach spdataSourceMigratorTaskPostAttach = new SPDataSourceMigratorTaskPostAttach(migrator);
			this.runTask(spdataSourceMigratorTaskPostAttach);
			spdataSourceMigratorTaskMakeReadOnly.UndoTask();
			spdataSourceMigratorTaskMakeSingleUser.UndoTask();
		}

		// Token: 0x0601EE33 RID: 126515 RVA: 0x00AA4F50 File Offset: 0x00AA3150
		private void runTask(SPDataSourceMigratorTask task)
		{
			SPDataSourceMigrator.log.DebugLog("Starting task '{0}'.", new object[] { task.TaskName });
			try
			{
				SPDataSourceMigrator.log.increaseIndentLevel();
				task.DoTask();
			}
			catch (Exception ex)
			{
				SPDataSourceMigrator.log.ErrorLog("Exception in Task {0}", new object[] { task.TaskName });
				SPDataSourceMigrator.log.ErrorLog(ex);
				throw;
			}
			finally
			{
				SPDataSourceMigrator.log.decreaseIndentLevel();
			}
			SPDataSourceMigrator.log.DebugLog("Task '{0}' finished successfully.", new object[] { task.TaskName });
			this.taskList.Add(task);
		}

		// Token: 0x0601EE34 RID: 126516 RVA: 0x00AA5014 File Offset: 0x00AA3214
		internal void UndoAll()
		{
			SPDataSourceMigrator.log.DebugLog("Starting undo process !", new object[0]);
			Exception ex = null;
			for (int i = this.taskList.Count - 1; i >= 0; i--)
			{
				SPDataSourceMigrator.log.DebugLog("TASK -- Undo {0} which is {1} th list member.....", new object[]
				{
					((SPDataSourceMigratorTask)this.taskList[i]).TaskName,
					i
				});
				SPDataSourceMigrator.log.increaseIndentLevel();
				try
				{
					((SPDataSourceMigratorTask)this.taskList[i]).UndoTask();
				}
				catch (Exception ex2)
				{
					SPDataSourceMigrator.log.ErrorLog(SPResource.GetString("Task0UndoError", new object[0]), new object[] { ((SPDataSourceMigratorTask)this.taskList[i]).TaskName });
					SPDataSourceMigrator.log.ErrorLog(ex2);
					ex = ex2;
				}
				SPDataSourceMigrator.log.decreaseIndentLevel();
				this.taskList.RemoveAt(i);
			}
			if (ex != null)
			{
				throw ex;
			}
			SPDataSourceMigrator.log.DebugLog("Undo process finished !", new object[0]);
		}

		// Token: 0x04019619 RID: 103961
		private static SPDataSourceMigratorLog log = new SPDataSourceMigratorLog(typeof(SPDataSourceMigrator).Name);

		// Token: 0x0401961A RID: 103962
		private ArrayList taskList;

		// Token: 0x0401961B RID: 103963
		private string dir;

		// Token: 0x0401961C RID: 103964
		private string backupFileName;

		// Token: 0x0401961D RID: 103965
		private string destDatabaseFilesBaseName;

		// Token: 0x0401961E RID: 103966
		private string backupDatabase;

		// Token: 0x0401961F RID: 103967
		private bool debugMod;
	}
}
