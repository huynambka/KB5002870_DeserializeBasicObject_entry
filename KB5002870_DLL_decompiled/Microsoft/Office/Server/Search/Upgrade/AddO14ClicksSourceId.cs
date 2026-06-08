using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.18.0")]
internal class AddO14ClicksSourceId : SearchLinksDatabaseAction
{
	public override string Description => "Add source id to O14 clicks table";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2466505u, string.Format(CultureInfo.InvariantCulture, "Add source id to O14 clicks table in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchLinksSqlScripts.AddO14ClicksSourceId);
	}
}
