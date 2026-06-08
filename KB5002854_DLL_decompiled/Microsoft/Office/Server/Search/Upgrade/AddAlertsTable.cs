using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.15.0")]
internal class AddAlertsTable : SearchLinksDatabaseAction
{
	public override string Description => "Adding MSSSearchAlertsDocumentInfo table";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2466502u, string.Format(CultureInfo.InvariantCulture, "Adding MSSSearchAlertsDocumentInfo table in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchLinksSqlScripts.AddMSSSearchAlertsDocumentInfoTable);
	}
}
