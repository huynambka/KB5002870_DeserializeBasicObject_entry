using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Diagnostics;

internal abstract class SPContentDatabaseDiagnosticProvider : SPDiagnosticsProvider
{
	protected abstract string Query { get; }

	protected SPContentDatabaseDiagnosticProvider()
	{
	}

	protected SPContentDatabaseDiagnosticProvider(string displayTitle, string name, string schedule, SPService service)
		: base(displayTitle, name, schedule, service, SPJobLockType.Job)
	{
	}

	public override void Sync()
	{
		SPWebService contentService = SPWebService.ContentService;
		DateTime utcNow = DateTime.UtcNow;
		if (!(contentService != null))
		{
			return;
		}
		foreach (SPWebApplication webApplication in contentService.WebApplications)
		{
			foreach (SPContentDatabase contentDatabase in webApplication.ContentDatabases)
			{
				CollectData(contentDatabase, utcNow);
			}
		}
	}

	private void CollectData(SPContentDatabase database, DateTime lastExecutionTime)
	{
		using SqlConnection sqlConnection = new SqlConnection(database.DatabaseConnectionString);
		using SqlCommand sqlCommand = new SqlCommand(Query, sqlConnection);
		string machineName = GenerateDatabaseName(database);
		sqlCommand.Parameters.AddWithValue("@LastExecutionTimeUTC", GetLastSyncUtc(machineName));
		sqlConnection.Open();
		using SqlDataReader sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
		if (!sqlDataReader.HasRows)
		{
			return;
		}
		object[] array = new object[Columns.Count];
		while (sqlDataReader.Read())
		{
			for (int i = 0; i < sqlDataReader.FieldCount; i++)
			{
				array[i] = sqlDataReader.GetValue(i);
			}
			WriteDataRowToServer(lastExecutionTime, machineName, array);
		}
	}

	public override void Unprovision()
	{
		OnUnprovisioning();
	}

	private static string GenerateDatabaseName(SPContentDatabase database)
	{
		return $"{database.NormalizedDataSource} - {database.Name}";
	}
}
