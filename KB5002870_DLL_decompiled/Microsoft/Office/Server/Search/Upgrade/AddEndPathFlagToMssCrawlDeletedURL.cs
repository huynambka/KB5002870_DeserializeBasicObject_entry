using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.16.0")]
internal class AddEndPathFlagToMssCrawlDeletedURL : SearchGathererDatabaseAction
{
	public override string Description => "Add EndPathFlag to MssCrawlDeletedURL";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(20197782u, string.Format(CultureInfo.InvariantCulture, "Add EndPathFlag to MssCrawlDeletedURL '{0}' {1}", new object[2]
		{
			base.DatabaseSequence.SearchDatabase.FullName,
			SearchGathererSqlScripts.AddEndPathFlagToMssCrawlDeletedURL
		}));
		((SPDatabaseAction)this).ExecuteSql(SearchGathererSqlScripts.AddEndPathFlagToMssCrawlDeletedURL);
	}
}
