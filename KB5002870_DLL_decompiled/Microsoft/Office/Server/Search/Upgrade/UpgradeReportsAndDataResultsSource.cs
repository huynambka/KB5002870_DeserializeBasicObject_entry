using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.143.0")]
internal class UpgradeReportsAndDataResultsSource : SearchAdminDatabaseAction
{
	public override string Description => "Provisions federated sources, transforms and intents for ReportsAndData.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455779u, string.Format(CultureInfo.InvariantCulture, "Provision federated sources, transforms and intents for ReportsAndData in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.GetReportsAndDataProvisioningScript());
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpdateOOBClientTypeIds);
	}
}
