using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.55.0")]
internal class EndContinuousCrawlAdmin : SearchAdminDatabaseAction
{
	public override string Description => "End Continuous Crawl Admin";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455638u, string.Format(CultureInfo.InvariantCulture, "EndContinuousCrawlAdmin changes on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.EndContinuousCrawl);
	}
}
