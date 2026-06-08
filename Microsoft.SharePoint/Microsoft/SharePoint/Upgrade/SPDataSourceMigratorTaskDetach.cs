using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003379 RID: 13177
	internal class SPDataSourceMigratorTaskDetach : SPDataSourceMigratorTask
	{
		// Token: 0x0601EE7B RID: 126587 RVA: 0x00AA5F44 File Offset: 0x00AA4144
		internal SPDataSourceMigratorTaskDetach(SqlSession sessionSafe, string databaseName, ArrayList backupDatabaseFileList)
			: base(false, "Detach")
		{
			string text = base.GetType().Name + " constructor";
			SPDataSourceMigratorException.ThrowExIfNullArg(sessionSafe, "sessionSafe", text);
			SPDataSourceMigratorException.ThrowExIfNullArg(databaseName, "databaseName", text);
			SPDataSourceMigratorException.ThrowExIfNullArg(backupDatabaseFileList, "backupDatabaseFileList", text);
			this.sessionSafe = sessionSafe;
			this.databaseName = databaseName;
			this.backupDatabaseFileList = backupDatabaseFileList;
		}

		// Token: 0x0601EE7C RID: 126588 RVA: 0x00AA5FAC File Offset: 0x00AA41AC
		protected override void _DoTask()
		{
			this.log.DebugLog("Starting Detach for database {0}", new object[] { this.databaseName });
			string text = "SP_DETACH_DB";
			int num;
			try
			{
				SqlConnection.ClearAllPools();
				SPDataSourceMigratorUtilitiesForTasks.ChangeDatabaseAccess(this.sessionSafe, this.databaseName, "SINGLE_USER");
				using (SqlCommand sqlCommand = new SqlCommand(text))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@dbname", SqlDbType.NVarChar, 512);
					sqlParameter.Value = this.databaseName;
					SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@skipchecks", SqlDbType.NVarChar, 10);
					sqlParameter2.Value = "TRUE";
					SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
					sqlParameter3.Direction = ParameterDirection.ReturnValue;
					this.sessionSafe.ExecuteNonQuery(sqlCommand);
					num = (int)sqlParameter3.Value;
				}
			}
			catch (SqlException ex)
			{
				this.log.ErrorLog(string.Format(CultureInfo.InvariantCulture, "Fail to detach database {0}, with exception {1}", new object[] { this.databaseName, ex }), new object[0]);
				this.log.ErrorLog(ex);
				throw;
			}
			if (num == 0)
			{
				this.log.DebugLog(string.Format(CultureInfo.InvariantCulture, "Successfully detach database {0}.", new object[] { this.databaseName }), new object[0]);
				this.undoNeeded = true;
			}
			else
			{
				this.log.ErrorLog(string.Format(CultureInfo.InvariantCulture, "Failed detach database {0}.", new object[] { this.databaseName }), new object[0]);
				SPDataSourceMigratorException.ThrowEx(SPResource.GetString("CannotDetachDB0", new object[] { this.databaseName }));
			}
			this.log.DebugLog(string.Format(CultureInfo.InvariantCulture, "Leaving DetachDatabase {0}.", new object[] { this.databaseName }), new object[0]);
		}

		// Token: 0x0601EE7D RID: 126589 RVA: 0x00AA61C8 File Offset: 0x00AA43C8
		protected override void _UndoTask()
		{
			this.log.DebugLog("UndoDetach in progress", new object[0]);
			for (int i = 0; i < this.backupDatabaseFileList.Count; i++)
			{
				File.Delete(((DBFile)this.backupDatabaseFileList[i]).newPhysicalName);
			}
		}

		// Token: 0x0401963E RID: 103998
		private SqlSession sessionSafe;

		// Token: 0x0401963F RID: 103999
		private string databaseName;

		// Token: 0x04019640 RID: 104000
		private ArrayList backupDatabaseFileList;
	}
}
