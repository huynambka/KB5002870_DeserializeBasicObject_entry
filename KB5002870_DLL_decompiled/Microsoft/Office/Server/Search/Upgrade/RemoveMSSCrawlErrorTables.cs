using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.1.0")]
internal class RemoveMSSCrawlErrorTables : SearchGathererDatabaseAction
{
	public override string Description => "Remove MSSCrawlErrorList and MSSCrawlDeletedErrorList tables";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2474248u, string.Format(CultureInfo.InvariantCulture, "Remove MSSCrawlErrorList and MSSCrawlDeletedErrorList tables on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchGathererSqlScripts.RemoveMSSCrawlErrorTablesCmdString);
	}
}
