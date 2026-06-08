using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

internal class SPDataSourceMigratorTaskAttach : SPDataSourceMigratorTask
{
	private SqlSession sessionSafe;

	private string databaseName;

	private ArrayList backupDatabaseFileList;

	internal SPDataSourceMigratorTaskAttach(SqlSession sessionSafe, string databaseName, ArrayList backupDatabaseFileList)
		: base(undoNeeded: false, "Attach")
	{
		string functionName = GetType().Name + " constructor";
		SPDataSourceMigratorException.ThrowExIfNullArg(sessionSafe, "sessionSafe", functionName);
		SPDataSourceMigratorException.ThrowExIfNullArg(databaseName, "databaseName", functionName);
		SPDataSourceMigratorException.ThrowExIfNullArg(backupDatabaseFileList, "backupDatabaseFileList", functionName);
		this.sessionSafe = sessionSafe;
		this.databaseName = databaseName;
		this.backupDatabaseFileList = backupDatabaseFileList;
		log.DebugLog("Database will be attached as {0}.", this.databaseName);
	}

	protected override void _DoTask()
	{
		int num;
		try
		{
			using SqlCommand sqlCommand = new SqlCommand("SP_ATTACH_DB");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandTimeout = 0;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@dbname", SqlDbType.NVarChar, 512);
			sqlParameter.Value = databaseName;
			for (int i = 0; i < backupDatabaseFileList.Count; i++)
			{
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add(string.Format(CultureInfo.InvariantCulture, "@filename{0}", new object[1] { i + 1 }), SqlDbType.NVarChar, 250);
				sqlParameter2.Value = ((DBFile)backupDatabaseFileList[i]).newPhysicalName;
			}
			SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter3.Direction = ParameterDirection.ReturnValue;
			sessionSafe.ExecuteNonQuery(sqlCommand);
			num = (int)sqlParameter3.Value;
		}
		catch (SqlException ex)
		{
			log.ErrorLog("Fail to attach database {0}, with exception {1}", databaseName, ex);
			log.ErrorLog(ex);
			throw;
		}
		if (num == 0)
		{
			log.DebugLog("Successfully attached database {0}.", databaseName);
			undoNeeded = true;
		}
		else
		{
			log.DebugLog("Failed attach database {0}.", databaseName);
			SPDataSourceMigratorException.ThrowEx(SPResource.GetString("CannotAttachDB0", databaseName));
		}
	}

	protected override void _UndoTask()
	{
		log.DebugLog("UndoAttach in progress");
		SPDataSourceMigratorUtilitiesForTasks.DeleteDatabase(sessionSafe, databaseName);
	}
}
