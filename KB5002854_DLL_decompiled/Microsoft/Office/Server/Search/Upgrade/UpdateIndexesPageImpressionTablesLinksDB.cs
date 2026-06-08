using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.2.0")]
internal class UpdateIndexesPageImpressionTablesLinksDB : SearchLinksDatabaseAction
{
	public override string Description => "Update indexes on page impression";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2466461u, string.Format(CultureInfo.InvariantCulture, "Update indexes on page impression tables '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchLinksSqlScripts.UpdateIndexesPageImpressionTablesCmdString);
	}
}
