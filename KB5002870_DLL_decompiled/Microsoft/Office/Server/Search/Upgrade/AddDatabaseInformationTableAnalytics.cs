using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.5.0")]
internal class AddDatabaseInformationTableAnalytics : SearchAnalyticsReportingDatabaseAction
{
	public override string Description => "Adds the new table DatabaseInformation to the Analytics Reporting database.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(36997013u, string.Format(CultureInfo.InvariantCulture, "Adding new table DatabaseInformation in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchCommonSqlScripts.AddDatabaseInformationTable);
	}
}
