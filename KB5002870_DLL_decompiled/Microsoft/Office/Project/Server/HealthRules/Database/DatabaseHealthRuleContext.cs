using System;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.HealthRules.Database;

internal class DatabaseHealthRuleContext : IDatabaseHealthRuleContext
{
	private IProjectDataStorage _database;

	private readonly Lazy<IProjectServerSqlSession> _sessionWithoutSiteAffinity;

	public bool IsDatabaseUpgraded
	{
		get
		{
			SPDatabase sPDatabase = _database.SPDatabase;
			SPContentDatabase val = (SPContentDatabase)(object)((sPDatabase is SPContentDatabase) ? sPDatabase : null);
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				return ((SPPersistedUpgradableObject)val).NeedsUpgrade;
			}
			throw new NotSupportedException("Any other database than Content is not supported.");
		}
	}

	public IProjectServerSqlSession Session => _sessionWithoutSiteAffinity.Value;

	public string DatabaseName => _database.Name;

	public string DatabaseServer => _database.SPDatabase.NormalizedDataSource;

	protected DatabaseHealthRuleContext(IProjectDataStorage database)
	{
		if (database == null)
		{
			throw new ArgumentNullException("database");
		}
		_database = database;
		_sessionWithoutSiteAffinity = new Lazy<IProjectServerSqlSession>(InstantiateDatabaseSession);
	}

	public static IDatabaseHealthRuleContext GetInstance(IProjectDataStorage database)
	{
		return new DatabaseHealthRuleContext(database);
	}

	public IProjectServerDataReader ExecuteSelectAndReturnReader(string commandText, params SqlParameter[] parameters)
	{
		using SqlCommand sqlCommand = new SqlCommand(commandText);
		if (parameters != null)
		{
			foreach (SqlParameter value in parameters)
			{
				sqlCommand.Parameters.Add(value);
			}
		}
		return _sessionWithoutSiteAffinity.Value.ExecuteCommandDataReader(sqlCommand);
	}

	private IProjectServerSqlSession InstantiateDatabaseSession()
	{
		try
		{
			return SqlSessionManager.GetSessionWithoutSiteAffinity(_database, DatabaseAccessLevel.Admin);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1622423u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "[DbHealthCheck] Exception encountered when trying to instantiate the SqlSession object for Project database ({0}): {1}", _database.Name, ex);
			throw;
		}
	}
}
