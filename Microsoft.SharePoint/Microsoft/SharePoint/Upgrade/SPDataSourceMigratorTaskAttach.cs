using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200337A RID: 13178
	internal class SPDataSourceMigratorTaskAttach : SPDataSourceMigratorTask
	{
		// Token: 0x0601EE7E RID: 126590 RVA: 0x00AA621C File Offset: 0x00AA441C
		internal SPDataSourceMigratorTaskAttach(SqlSession sessionSafe, string databaseName, ArrayList backupDatabaseFileList)
			: base(false, "Attach")
		{
			string text = base.GetType().Name + " constructor";
			SPDataSourceMigratorException.ThrowExIfNullArg(sessionSafe, "sessionSafe", text);
			SPDataSourceMigratorException.ThrowExIfNullArg(databaseName, "databaseName", text);
			SPDataSourceMigratorException.ThrowExIfNullArg(backupDatabaseFileList, "backupDatabaseFileList", text);
			this.sessionSafe = sessionSafe;
			this.databaseName = databaseName;
			this.backupDatabaseFileList = backupDatabaseFileList;
			this.log.DebugLog("Database will be attached as {0}.", new object[] { this.databaseName });
		}

		// Token: 0x0601EE7F RID: 126591 RVA: 0x00AA62A8 File Offset: 0x00AA44A8
		protected override void _DoTask()
		{
			int num;
			try
			{
				using (SqlCommand sqlCommand = new SqlCommand("SP_ATTACH_DB"))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.CommandTimeout = 0;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@dbname", SqlDbType.NVarChar, 512);
					sqlParameter.Value = this.databaseName;
					for (int i = 0; i < this.backupDatabaseFileList.Count; i++)
					{
						SqlParameter sqlParameter2 = sqlCommand.Parameters.Add(string.Format(CultureInfo.InvariantCulture, "@filename{0}", new object[] { i + 1 }), SqlDbType.NVarChar, 250);
						sqlParameter2.Value = ((DBFile)this.backupDatabaseFileList[i]).newPhysicalName;
					}
					SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
					sqlParameter3.Direction = ParameterDirection.ReturnValue;
					this.sessionSafe.ExecuteNonQuery(sqlCommand);
					num = (int)sqlParameter3.Value;
				}
			}
			catch (SqlException ex)
			{
				this.log.ErrorLog("Fail to attach database {0}, with exception {1}", new object[] { this.databaseName, ex });
				this.log.ErrorLog(ex);
				throw;
			}
			if (num == 0)
			{
				this.log.DebugLog("Successfully attached database {0}.", new object[] { this.databaseName });
				this.undoNeeded = true;
				return;
			}
			this.log.DebugLog("Failed attach database {0}.", new object[] { this.databaseName });
			SPDataSourceMigratorException.ThrowEx(SPResource.GetString("CannotAttachDB0", new object[] { this.databaseName }));
		}

		// Token: 0x0601EE80 RID: 126592 RVA: 0x00AA6470 File Offset: 0x00AA4670
		protected override void _UndoTask()
		{
			this.log.DebugLog("UndoAttach in progress", new object[0]);
			SPDataSourceMigratorUtilitiesForTasks.DeleteDatabase(this.sessionSafe, this.databaseName);
		}

		// Token: 0x04019641 RID: 104001
		private SqlSession sessionSafe;

		// Token: 0x04019642 RID: 104002
		private string databaseName;

		// Token: 0x04019643 RID: 104003
		private ArrayList backupDatabaseFileList;
	}
}
