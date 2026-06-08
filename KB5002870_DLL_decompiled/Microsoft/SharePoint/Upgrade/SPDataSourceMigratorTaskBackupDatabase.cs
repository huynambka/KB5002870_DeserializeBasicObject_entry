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

namespace Microsoft.SharePoint.Upgrade;

internal class SPDataSourceMigratorTaskBackupDatabase : SPDataSourceMigratorTask
{
	private SqlSession session;

	private string sourceDatabaseName;

	private string backupFileFullPath;

	private BackupPhysicalNameMatcher matcher;

	private ArrayList backupDatabaseFileList;

	internal SPDataSourceMigratorTaskBackupDatabase(SqlSession session, string sourceDatabaseName, string backupFileFullPath, BackupPhysicalNameMatcher matcher, ArrayList backupDatabaseFileList)
		: base(undoNeeded: false, "BackupDatabase")
	{
		string functionName = GetType().Name + " constructor";
		SPDataSourceMigratorException.ThrowExIfNullArg(session, "session", functionName);
		SPDataSourceMigratorException.ThrowExIfNullArg(sourceDatabaseName, "sourceDatabaseName", functionName);
		SPDataSourceMigratorException.ThrowExIfNullArg(backupFileFullPath, "backupFileFullPath", functionName);
		SPDataSourceMigratorException.ThrowExIfNullArg(matcher, "matcher", functionName);
		SPDataSourceMigratorException.ThrowExIfNullArg(backupDatabaseFileList, "backupDatabaseFileList", functionName);
		this.session = session;
		this.sourceDatabaseName = sourceDatabaseName;
		this.backupFileFullPath = backupFileFullPath;
		this.matcher = matcher;
		this.backupDatabaseFileList = backupDatabaseFileList;
	}

	private void SetACL()
	{
		FileInfo fileInfo = new FileInfo(backupFileFullPath);
		DirectoryInfo directory = fileInfo.Directory;
		DirectorySecurity directorySecurity = directory.GetAccessControl();
		if (!directorySecurity.AreAccessRulesCanonical)
		{
			directorySecurity = SPProvisioningAssistant.CreateDuplicateAcl(directorySecurity);
		}
		directorySecurity.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
		directory.SetAccessControl(directorySecurity);
	}

	protected override void _DoTask()
	{
		log.DebugLog("Backup file will be {0}", backupFileFullPath);
		SetACL();
		try
		{
			GetFilesList();
			using SqlCommand sqlCommand = new SqlCommand("BACKUP DATABASE @DatabaseName TO DISK=@FileFullPath");
			sqlCommand.CommandType = CommandType.Text;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@DatabaseName", SqlDbType.NVarChar, 512);
			sqlParameter.Value = sourceDatabaseName;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@FileFullPath", SqlDbType.NVarChar, 512);
			sqlParameter2.Value = backupFileFullPath;
			log.DebugLog("Query going to be run: ");
			log.DebugLog(sqlCommand);
			session.ExecuteNonQuery(sqlCommand);
			undoNeeded = true;
		}
		catch (Exception ex)
		{
			log.ErrorLog(ex);
			throw;
		}
	}

	protected override void _UndoTask()
	{
		if (backupFileFullPath != null)
		{
			File.Delete(backupFileFullPath);
		}
	}

	private void GetFilesList()
	{
		log.EnterMethod("GetFilesList");
		string cmdText = "SP_HELPFILE";
		backupDatabaseFileList.Clear();
		try
		{
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			using SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand);
			while (sqlDataReader.Read())
			{
				string logicalFileName = sqlDataReader.GetString(0);
				string text = sqlDataReader.GetString(2);
				log.DebugLog(string.Format(CultureInfo.InvariantCulture, "File \"{0}\" is associated with Database.", new object[1] { text }));
				backupDatabaseFileList.Add(new DBFile(logicalFileName, text, matcher));
			}
		}
		catch (SqlException ex)
		{
			log.DebugLog(string.Format(CultureInfo.InvariantCulture, "Fail to get files list, with exception {0}", new object[1] { ex.ToString() }));
			log.ErrorLog(ex);
			throw;
		}
		log.LeaveMethod("GetFilesList");
	}
}
