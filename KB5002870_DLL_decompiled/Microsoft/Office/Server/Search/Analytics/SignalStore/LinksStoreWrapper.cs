using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics.SignalStore;

internal class LinksStoreWrapper : ISignalStorePartition
{
	private LinksStore LinksStore { get; set; }

	public string DatabaseConnectionString => LinksStore.DatabaseConnectionString;

	public bool IsValid => true;

	public LinksStoreWrapper(LinksStore linksStore)
	{
		LinksStore = linksStore;
	}

	public void ExecuteNonQuery(SqlCommand command)
	{
		try
		{
			LinksStore.Database.SqlSession.ExecuteNonQuery(command);
		}
		catch (SqlException)
		{
			if (!ReportingDbIsFlighted())
			{
				throw;
			}
		}
	}

	public IDataReader ExecuteReader(SqlCommand command)
	{
		try
		{
			return LinksStore.Database.SqlSession.ExecuteReader(command);
		}
		catch (SqlException)
		{
			if (!ReportingDbIsFlighted())
			{
				throw;
			}
			return new DataTableReader(new DataTable());
		}
	}

	public string GetDatabaseName()
	{
		return ((SPPersistedObject)LinksStore.Database).Name;
	}

	public int ExecuteNonQueryWithTimeout(SqlCommand command, int timeoutInSeconds)
	{
		try
		{
			SqlSession session = SqlSession.GetSession(((SPDatabase)LinksStore.Database).DatabaseConnectionString);
			session.MinimumCommandTimeout = timeoutInSeconds;
			command.CommandTimeout = timeoutInSeconds;
			return session.ExecuteNonQuery(command);
		}
		catch (SqlException)
		{
			if (!ReportingDbIsFlighted())
			{
				throw;
			}
			if (command.CommandText.Contains(SignalStoreSqlScripts.SprocNameBatchAppendSignals))
			{
				string sqlTableName = command.Parameters["@TableName"].Value as string;
				if (!this.SqlSprocExists(SignalStoreSqlScripts.SprocNameBatchAppendSignals))
				{
					throw;
				}
				if (!this.SqlTableExists(sqlTableName))
				{
					throw;
				}
			}
			return 0;
		}
	}

	private bool ReportingDbIsFlighted()
	{
		return true;
	}
}
