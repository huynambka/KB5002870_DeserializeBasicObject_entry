using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.15.0")]
internal class AddChangeTimeToLinksAndQueue : SearchGathererDatabaseAction
{
	public override string Description => "Add ChangeTime to MSSCrawlLinks and MSSCrawlQueue";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(18904079u, string.Format(CultureInfo.InvariantCulture, "Add ChangeTime to MSSCrawlLinks and MSSCrawlQueue '{0}' {1}", new object[2]
		{
			base.DatabaseSequence.SearchDatabase.FullName,
			SearchGathererSqlScripts.AddChangeTimeToLinksAndQueue
		}));
		((SPDatabaseAction)this).ExecuteSql(SearchGathererSqlScripts.AddChangeTimeToLinksAndQueue);
	}
}
