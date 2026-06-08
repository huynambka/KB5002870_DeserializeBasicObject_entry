using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.1.0")]
internal class AnalyticsReportingDBTableForAdminDB : SearchAdminDatabaseAction
{
	public override string Description => "Add MSSAnalyticsReportingStores tables to admin db";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455518u, string.Format(CultureInfo.InvariantCulture, "Add MSSAnalyticsReportingStores tables to admin db '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.AddMSSAnalyticsReportingStores);
	}
}
