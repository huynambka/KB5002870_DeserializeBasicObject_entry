using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003378 RID: 13176
	internal class SPDataSourceMigratorTaskRestoreDatabase : SPDataSourceMigratorTask
	{
		// Token: 0x0601EE78 RID: 126584 RVA: 0x00AA5CB8 File Offset: 0x00AA3EB8
		internal SPDataSourceMigratorTaskRestoreDatabase(SqlSession sessionSafe, string fileFullPath, string newDatabaseName, ArrayList backupDatabaseFileList)
			: base(false, "RestoreDatabase")
		{
			string text = base.GetType().Name + " constructor";
			SPDataSourceMigratorException.ThrowExIfNullArg(sessionSafe, "sessionSafe", text);
			SPDataSourceMigratorException.ThrowExIfNullArg(fileFullPath, "fileFullPath", text);
			SPDataSourceMigratorException.ThrowExIfNullArg(newDatabaseName, "newDatabaseName", text);
			SPDataSourceMigratorException.ThrowExIfNullArg(backupDatabaseFileList, "backupDatabaseFileList", text);
			this.sessionSafe = sessionSafe;
			this.fileFullPath = fileFullPath;
			this.newDatabaseName = newDatabaseName;
			this.backupDatabaseFileList = backupDatabaseFileList;
		}

		// Token: 0x0601EE79 RID: 126585 RVA: 0x00AA5D38 File Offset: 0x00AA3F38
		protected override void _DoTask()
		{
			this.log.DebugLog("Starting restore from file {0}", new object[] { this.fileFullPath });
			string text = "";
			for (int i = 0; i < this.backupDatabaseFileList.Count; i++)
			{
				if (i == 0)
				{
					text += " WITH ";
				}
				else
				{
					text += " , ";
				}
				DBFile dbfile = (DBFile)this.backupDatabaseFileList[i];
				object obj = text;
				text = string.Concat(new object[] { obj, "MOVE '", dbfile.logicalName, "' TO @NewPhysicalName", i });
			}
			string text2 = "RESTORE DATABASE @NewDatabaseName FROM DISK=@FileFullPath" + text;
			using (SqlCommand sqlCommand = new SqlCommand(text2))
			{
				sqlCommand.CommandType = CommandType.Text;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@NewDatabaseName", SqlDbType.NVarChar, 512);
				sqlParameter.Value = this.newDatabaseName;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@FileFullPath", SqlDbType.NVarChar, 512);
				sqlParameter2.Value = this.fileFullPath;
				for (int i = 0; i < this.backupDatabaseFileList.Count; i++)
				{
					SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@NewPhysicalName" + i, SqlDbType.NVarChar, 512);
					DBFile dbfile = (DBFile)this.backupDatabaseFileList[i];
					sqlParameter3.Value = dbfile.newPhysicalName;
				}
				this.log.DebugLog(sqlCommand);
				this.sessionSafe.ExecuteNonQuery(sqlCommand);
				this.undoNeeded = true;
				SPDataSourceMigratorUtilitiesForTasks.ChangeDatabaseAccess(this.sessionSafe, this.newDatabaseName, "READ_WRITE");
				SPDataSourceMigratorUtilitiesForTasks.ChangeDatabaseAccess(this.sessionSafe, this.newDatabaseName, "SINGLE_USER");
			}
		}

		// Token: 0x0601EE7A RID: 126586 RVA: 0x00AA5F30 File Offset: 0x00AA4130
		protected override void _UndoTask()
		{
			SPDataSourceMigratorUtilitiesForTasks.DeleteDatabase(this.sessionSafe, this.newDatabaseName);
		}

		// Token: 0x0401963A RID: 103994
		private SqlSession sessionSafe;

		// Token: 0x0401963B RID: 103995
		private string fileFullPath;

		// Token: 0x0401963C RID: 103996
		private string newDatabaseName;

		// Token: 0x0401963D RID: 103997
		private ArrayList backupDatabaseFileList;
	}
}
