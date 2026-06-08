using System.Collections;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

internal class SPDataSourceMigratorTaskRestoreDatabase : SPDataSourceMigratorTask
{
	private SqlSession sessionSafe;

	private string fileFullPath;

	private string newDatabaseName;

	private ArrayList backupDatabaseFileList;

	internal SPDataSourceMigratorTaskRestoreDatabase(SqlSession sessionSafe, string fileFullPath, string newDatabaseName, ArrayList backupDatabaseFileList)
		: base(undoNeeded: false, "RestoreDatabase")
	{
		string functionName = GetType().Name + " constructor";
		SPDataSourceMigratorException.ThrowExIfNullArg(sessionSafe, "sessionSafe", functionName);
		SPDataSourceMigratorException.ThrowExIfNullArg(fileFullPath, "fileFullPath", functionName);
		SPDataSourceMigratorException.ThrowExIfNullArg(newDatabaseName, "newDatabaseName", functionName);
		SPDataSourceMigratorException.ThrowExIfNullArg(backupDatabaseFileList, "backupDatabaseFileList", functionName);
		this.sessionSafe = sessionSafe;
		this.fileFullPath = fileFullPath;
		this.newDatabaseName = newDatabaseName;
		this.backupDatabaseFileList = backupDatabaseFileList;
	}

	protected override void _DoTask()
	{
		log.DebugLog("Starting restore from file {0}", fileFullPath);
		string text = "";
		for (int i = 0; i < backupDatabaseFileList.Count; i++)
		{
			text = ((i != 0) ? (text + " , ") : (text + " WITH "));
			DBFile dBFile = (DBFile)backupDatabaseFileList[i];
			object obj = text;
			text = string.Concat(obj, "MOVE '", dBFile.logicalName, "' TO @NewPhysicalName", i);
		}
		string cmdText = "RESTORE DATABASE @NewDatabaseName FROM DISK=@FileFullPath" + text;
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.Text;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@NewDatabaseName", SqlDbType.NVarChar, 512);
		sqlParameter.Value = newDatabaseName;
		SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@FileFullPath", SqlDbType.NVarChar, 512);
		sqlParameter2.Value = fileFullPath;
		for (int i = 0; i < backupDatabaseFileList.Count; i++)
		{
			SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@NewPhysicalName" + i, SqlDbType.NVarChar, 512);
			DBFile dBFile = (DBFile)backupDatabaseFileList[i];
			sqlParameter3.Value = dBFile.newPhysicalName;
		}
		log.DebugLog(sqlCommand);
		sessionSafe.ExecuteNonQuery(sqlCommand);
		undoNeeded = true;
		SPDataSourceMigratorUtilitiesForTasks.ChangeDatabaseAccess(sessionSafe, newDatabaseName, "READ_WRITE");
		SPDataSourceMigratorUtilitiesForTasks.ChangeDatabaseAccess(sessionSafe, newDatabaseName, "SINGLE_USER");
	}

	protected override void _UndoTask()
	{
		SPDataSourceMigratorUtilitiesForTasks.DeleteDatabase(sessionSafe, newDatabaseName);
	}
}
