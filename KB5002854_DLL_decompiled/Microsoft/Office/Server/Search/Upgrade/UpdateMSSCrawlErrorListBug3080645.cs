using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.208.0")]
internal class UpdateMSSCrawlErrorListBug3080645 : SearchAdminDatabaseAction
{
	public override string Description => "Update the MSSCrawlErrorList table according changes made in bug #3080645";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2479644u, string.Format(CultureInfo.InvariantCulture, "MSSCrawlErrorList in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpdateMSSCrawlErrorListForTruncatedItem);
	}
}
