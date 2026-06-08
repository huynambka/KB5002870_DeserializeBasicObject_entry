using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.4.0")]
internal class EndContinuousCrawl : SearchGathererDatabaseAction
{
	public override string Description => "End Continuous Crawl";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2474251u, string.Format(CultureInfo.InvariantCulture, "EndContinuousCrawl on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchGathererSqlScripts.EndContinuousCrawl);
	}
}
