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

namespace Microsoft.SharePoint.Upgrade;

internal class SPDataSourceMigrator
{
	private static SPDataSourceMigratorLog log = new SPDataSourceMigratorLog(typeof(SPDataSourceMigrator).Name);

	private ArrayList taskList;

	private string dir;

	private string backupFileName;

	private string destDatabaseFilesBaseName;

	private string backupDatabase;

	private bool debugMod;

	internal string Dir
	{
		get
		{
			return dir;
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
				SPDataSourceMigratorException.ThrowEx(SPResource.GetString("Dir0NotExists", text));
			}
			dir = text;
		}
	}

	internal string BackupFileName
	{
		get
		{
			return backupFileName;
		}
		set
		{
			backupFileName = value;
		}
	}

	internal string DestDatabaseFilesBaseName
	{
		get
		{
			return destDatabaseFilesBaseName;
		}
		set
		{
			destDatabaseFilesBaseName = value;
		}
	}

	internal string BackupDatabase
	{
		get
		{
			return backupDatabase;
		}
		set
		{
			backupDatabase = value;
		}
	}

	internal bool DebugMod
	{
		get
		{
			return debugMod;
		}
		set
		{
			debugMod = value;
		}
	}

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

	internal SPDataSourceMigrator()
	{
		taskList = new ArrayList();
		dir = null;
		backupFileName = null;
		destDatabaseFilesBaseName = null;
		backupDatabase = null;
		debugMod = false;
	}

	internal static void GetDiskFreeSpace(string directoryName, out ulong freeBytesAvailable, out ulong totalNumberOfBytes)
	{
		if (SPKernel32.GetDiskFreeSpaceEx(directoryName, out freeBytesAvailable, out totalNumberOfBytes, out var _) == 0)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (5 == lastWin32Error)
			{
				freeBytesAvailable = (totalNumberOfBytes = 0uL);
			}
		}
	}

	internal bool ExistsDatabase(SqlSession sessionSafe, string databaseName)
	{
		log.EnterMethod("ExistsDatabase");
		bool result = false;
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("SELECT @dbid = DB_ID(@DatabaseName)");
			sqlCommand.CommandType = CommandType.Text;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@dbid", SqlDbType.Int);
			sqlParameter.Direction = ParameterDirection.Output;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@DatabaseName", SqlDbType.NVarChar, 128);
			sqlParameter2.Value = databaseName;
			sessionSafe.ExecuteNonQuery(sqlCommand);
			result = DBNull.Value != sqlParameter.Value;
		}
		catch (SqlException ex)
		{
			log.ErrorLog(ex);
			result = false;
		}
		log.LeaveMethod("ExistsDatabase");
		return result;
	}

	internal static int DiskSize(string dir, out ulong freeBytesAvailable, out ulong totalBytes)
	{
		ulong freeBytesAvailable2 = 0uL;
		ulong totalBytes2 = 0uL;
		try
		{
			SPBackupRestoreConsole.DiskSize(dir, out freeBytesAvailable2, out totalBytes2);
		}
		catch (Win32Exception)
		{
			freeBytesAvailable2 = (totalBytes2 = 0uL);
		}
		freeBytesAvailable = freeBytesAvailable2;
		totalBytes = totalBytes2;
		return 0;
	}

	internal void Migrate(ISPDataSourceMigrator migrator)
	{
		log.EnterMethod("Migrate");
		int indentLevel = SPDataSourceMigratorLog.IndentLevel;
		try
		{
			internalMigrate(migrator);
		}
		catch (Exception ex)
		{
			log.ErrorLog("Migrate failed with an exception. {0}", ex);
			throw;
		}
		finally
		{
			SPDataSourceMigratorLog.IndentLevel = indentLevel;
			log.LeaveMethod("Migrate");
		}
	}

	internal void internalMigrate(ISPDataSourceMigrator migrator)
	{
		taskList = new ArrayList();
		ArrayList backupDatabaseFileList = new ArrayList();
		log.DebugLog("Debug mod is {0}", debugMod);
		log.DebugLog("Test if database {0} exists", migrator.SourceDatabaseName);
		log.increaseIndentLevel();
		bool flag = ExistsDatabase(migrator.SourceSqlSessionSafe, migrator.SourceDatabaseName);
		log.decreaseIndentLevel();
		if (!flag)
		{
			SPDataSourceMigratorException.ThrowEx(SPResource.GetString("SourceNotExist"));
		}
		log.DebugLog("Test if dest database instance exists");
		log.increaseIndentLevel();
		flag = ExistsDatabase(migrator.DestSqlSessionSafe, "MASTER");
		log.decreaseIndentLevel();
		if (!flag)
		{
			SPDataSourceMigratorException.ThrowEx(SPResource.GetString("DestInstanceNotExist"));
		}
		log.DebugLog("Test if database {0} exists", migrator.DestDatabaseName);
		log.increaseIndentLevel();
		flag = ExistsDatabase(migrator.DestSqlSessionSafe, migrator.DestDatabaseName);
		log.decreaseIndentLevel();
		if (flag)
		{
			SPDataSourceMigratorException.ThrowEx(SPResource.GetString("DestAlreadyExist"));
		}
		SPDataSourceMigratorTaskMakeSingleUser sPDataSourceMigratorTaskMakeSingleUser = new SPDataSourceMigratorTaskMakeSingleUser(migrator.SourceSqlSessionSafe, migrator.SourceDatabaseName);
		runTask(sPDataSourceMigratorTaskMakeSingleUser);
		log.increaseIndentLevel();
		if (!migrator.Migrateable())
		{
			SPDataSourceMigratorException.ThrowEx(SPResource.GetString("MigrationNotPossible"));
		}
		log.decreaseIndentLevel();
		log.increaseIndentLevel();
		uint num = SPDataSourceMigratorUtilitiesForTasks.DatabaseSize(migrator.SourceSqlSession, totalsize: true);
		log.decreaseIndentLevel();
		log.DebugLog("Total size of the source database is {0} KB", num);
		string text;
		if (dir == null)
		{
			try
			{
				text = SPDataSourceMigratorUtilitiesForTasks.SQLDataDir(migrator.DestSqlSessionSafe) + Path.DirectorySeparatorChar;
			}
			catch (SPDataSourceMigratorException)
			{
				text = null;
				throw;
			}
		}
		else
		{
			text = dir;
		}
		log.DebugLog("Directory {0} will be used for new database files.", text);
		log.increaseIndentLevel();
		GetDiskFreeSpace(text, out var freeBytesAvailable, out var totalNumberOfBytes);
		log.decreaseIndentLevel();
		log.DebugLog("For dir \"{0}\": free/total bytes: {1} / {2}", text, freeBytesAvailable, totalNumberOfBytes);
		ulong num2 = (ulong)num << 10;
		if (num2 > freeBytesAvailable || num2 * 2 > freeBytesAvailable)
		{
			log.ErrorLog("There is not enough space for backup");
			SPDataSourceMigratorException.ThrowEx(SPResource.GetString("NotEnoughDiskSize"));
		}
		SPDataSourceMigratorTaskMakeReadOnly sPDataSourceMigratorTaskMakeReadOnly = new SPDataSourceMigratorTaskMakeReadOnly(migrator.SourceSqlSessionSafe, migrator.SourceDatabaseName);
		runTask(sPDataSourceMigratorTaskMakeReadOnly);
		string text2;
		if (backupFileName == null)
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
			text2 = text + backupFileName;
		}
		string tempBaseName = ((destDatabaseFilesBaseName != null) ? (text + destDatabaseFilesBaseName) : (text + migrator.DestDatabaseName + "file_"));
		BackupPhysicalNameMatcher matcher = new BackupPhysicalNameMatcher(tempBaseName);
		SPDataSourceMigratorTaskBackupDatabase sPDataSourceMigratorTaskBackupDatabase = new SPDataSourceMigratorTaskBackupDatabase(migrator.SourceSqlSession, migrator.SourceDatabaseName, text2, matcher, backupDatabaseFileList);
		runTask(sPDataSourceMigratorTaskBackupDatabase);
		string text3;
		if (backupDatabase == null)
		{
			do
			{
				Guid guid2 = Guid.NewGuid();
				text3 = migrator.SourceDatabaseName + guid2.ToString("N");
			}
			while (ExistsDatabase(migrator.SourceSqlSessionSafe, text3));
		}
		else
		{
			text3 = backupDatabase;
		}
		SPDataSourceMigratorTaskRestoreDatabase sPDataSourceMigratorTaskRestoreDatabase = new SPDataSourceMigratorTaskRestoreDatabase(migrator.SourceSqlSessionSafe, text2, text3, backupDatabaseFileList);
		runTask(sPDataSourceMigratorTaskRestoreDatabase);
		sPDataSourceMigratorTaskBackupDatabase.UndoTask();
		log.DebugLog("Database is restored as {0}", text3);
		SPDataSourceMigratorTaskPreDetach task = new SPDataSourceMigratorTaskPreDetach(migrator, text3);
		runTask(task);
		SqlConnection.ClearAllPools();
		SPDataSourceMigratorTaskDetach task2 = new SPDataSourceMigratorTaskDetach(migrator.SourceSqlSessionSafe, text3, backupDatabaseFileList);
		runTask(task2);
		sPDataSourceMigratorTaskRestoreDatabase.undoNeeded = false;
		SPDataSourceMigratorTaskAttach task3 = new SPDataSourceMigratorTaskAttach(migrator.DestSqlSessionSafe, migrator.DestDatabaseName, backupDatabaseFileList);
		runTask(task3);
		SPDataSourceMigratorTaskPostAttach task4 = new SPDataSourceMigratorTaskPostAttach(migrator);
		runTask(task4);
		sPDataSourceMigratorTaskMakeReadOnly.UndoTask();
		sPDataSourceMigratorTaskMakeSingleUser.UndoTask();
	}

	private void runTask(SPDataSourceMigratorTask task)
	{
		log.DebugLog("Starting task '{0}'.", task.TaskName);
		try
		{
			log.increaseIndentLevel();
			task.DoTask();
		}
		catch (Exception ex)
		{
			log.ErrorLog("Exception in Task {0}", task.TaskName);
			log.ErrorLog(ex);
			throw;
		}
		finally
		{
			log.decreaseIndentLevel();
		}
		log.DebugLog("Task '{0}' finished successfully.", task.TaskName);
		taskList.Add(task);
	}

	internal void UndoAll()
	{
		log.DebugLog("Starting undo process !");
		Exception ex = null;
		for (int num = taskList.Count - 1; num >= 0; num--)
		{
			log.DebugLog("TASK -- Undo {0} which is {1} th list member.....", ((SPDataSourceMigratorTask)taskList[num]).TaskName, num);
			log.increaseIndentLevel();
			try
			{
				((SPDataSourceMigratorTask)taskList[num]).UndoTask();
			}
			catch (Exception ex2)
			{
				log.ErrorLog(SPResource.GetString("Task0UndoError"), ((SPDataSourceMigratorTask)taskList[num]).TaskName);
				log.ErrorLog(ex2);
				ex = ex2;
			}
			log.decreaseIndentLevel();
			taskList.RemoveAt(num);
		}
		if (ex != null)
		{
			throw ex;
		}
		log.DebugLog("Undo process finished !");
	}
}
