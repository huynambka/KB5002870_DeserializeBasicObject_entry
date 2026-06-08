using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.12.0")]
internal class AddBlockIdAndO14Clicks : SearchLinksDatabaseAction
{
	public override string Description => "Adding block id columns and O14 clicks";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2466499u, string.Format(CultureInfo.InvariantCulture, "Adding block id columns and O14 clicks in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchLinksSqlScripts.AddBlockIdAndO14Clicks);
	}
}
