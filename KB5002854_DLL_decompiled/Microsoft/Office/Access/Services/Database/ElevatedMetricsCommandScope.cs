using System;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal class ElevatedMetricsCommandScope : ApplicationCommandScope
{
	public static ElevatedMetricsCommandScope Open(Application application)
	{
		ULS.SendTraceTag(2212439u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Creating a new ElevatedMetricsCommandScope");
		string databaseConnectionString = application.GetDatabaseConnectionString();
		ElevatedSqlConnectionScope elevatedSqlConnectionScope = null;
		ElevatedMetricsCommandScope elevatedMetricsCommandScope;
		try
		{
			elevatedSqlConnectionScope = new ElevatedSqlConnectionScope(new RetryableSqlConnection(databaseConnectionString), fRevert: false);
			elevatedMetricsCommandScope = new ElevatedMetricsCommandScope(elevatedSqlConnectionScope, application);
		}
		catch (Exception ex)
		{
			elevatedSqlConnectionScope?.Dispose();
			ULS.SendExceptionTag(2212440u, ULSCat.msoulscat_ACCSRV_Database, ex, "Exception occurred opening a new ElevatedMetricsCommandscope");
			throw;
		}
		using SecureSqlCommand secureSqlCommand = elevatedMetricsCommandScope.CreateCommand();
		secureSqlCommand.CommandText = SqlString.Constant(" SET SHOWPLAN_ALL ON ");
		secureSqlCommand.ExecuteNonQueryLogged();
		return elevatedMetricsCommandScope;
	}

	protected ElevatedMetricsCommandScope(ElevatedSqlConnectionScope connectionScope, Application application)
		: base(connectionScope, application, "AccessAuthor")
	{
	}

	protected override void Revert()
	{
		using (SecureSqlCommand secureSqlCommand = base.Connection.CreateCommand())
		{
			secureSqlCommand.CommandText = SqlString.Constant(" SET SHOWPLAN_ALL OFF ");
			secureSqlCommand.ExecuteNonQueryLogged();
		}
		base.Revert();
	}
}
