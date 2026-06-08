using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

internal class SPDataSourceMigratorTaskDetach : SPDataSourceMigratorTask
{
	private SqlSession sessionSafe;

	private string databaseName;

	private ArrayList backupDatabaseFileList;

	internal SPDataSourceMigratorTaskDetach(SqlSession sessionSafe, string databaseName, ArrayList backupDatabaseFileList)
		: base(undoNeeded: false, "Detach")
	{
		string functionName = GetType().Name + " constructor";
		SPDataSourceMigratorException.ThrowExIfNullArg(sessionSafe, "sessionSafe", functionName);
		SPDataSourceMigratorException.ThrowExIfNullArg(databaseName, "databaseName", functionName);
		SPDataSourceMigratorException.ThrowExIfNullArg(backupDatabaseFileList, "backupDatabaseFileList", functionName);
		this.sessionSafe = sessionSafe;
		this.databaseName = databaseName;
		this.backupDatabaseFileList = backupDatabaseFileList;
	}

	protected override void _DoTask()
	{
		log.DebugLog("Starting Detach for database {0}", databaseName);
		string cmdText = "SP_DETACH_DB";
		int num;
		try
		{
			SqlConnection.ClearAllPools();
			SPDataSourceMigratorUtilitiesForTasks.ChangeDatabaseAccess(sessionSafe, databaseName, "SINGLE_USER");
			using SqlCommand sqlCommand = new SqlCommand(cmdText);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			SqlParameter sqlParameter = sqlCommand.Parameters.Add("@dbname", SqlDbType.NVarChar, 512);
			sqlParameter.Value = databaseName;
			SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@skipchecks", SqlDbType.NVarChar, 10);
			sqlParameter2.Value = "TRUE";
			SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
			sqlParameter3.Direction = ParameterDirection.ReturnValue;
			sessionSafe.ExecuteNonQuery(sqlCommand);
			num = (int)sqlParameter3.Value;
		}
		catch (SqlException ex)
		{
			log.ErrorLog(string.Format(CultureInfo.InvariantCulture, "Fail to detach database {0}, with exception {1}", new object[2] { databaseName, ex }));
			log.ErrorLog(ex);
			throw;
		}
		if (num == 0)
		{
			log.DebugLog(string.Format(CultureInfo.InvariantCulture, "Successfully detach database {0}.", new object[1] { databaseName }));
			undoNeeded = true;
		}
		else
		{
			log.ErrorLog(string.Format(CultureInfo.InvariantCulture, "Failed detach database {0}.", new object[1] { databaseName }));
			SPDataSourceMigratorException.ThrowEx(SPResource.GetString("CannotDetachDB0", databaseName));
		}
		log.DebugLog(string.Format(CultureInfo.InvariantCulture, "Leaving DetachDatabase {0}.", new object[1] { databaseName }));
	}

	protected override void _UndoTask()
	{
		log.DebugLog("UndoDetach in progress");
		for (int i = 0; i < backupDatabaseFileList.Count; i++)
		{
			File.Delete(((DBFile)backupDatabaseFileList[i]).newPhysicalName);
		}
	}
}
