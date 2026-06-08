using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.17.0")]
internal class AddSCSClientIDToMssCrawlURL : SearchGathererDatabaseAction
{
	public override string Description => "AddSCSClientIDToMssCrawlURL";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(21603864u, string.Format(CultureInfo.InvariantCulture, "Add SCSClientID to MssCrawlURL '{0}' {1}", new object[2]
		{
			base.DatabaseSequence.SearchDatabase.FullName,
			SearchGathererSqlScripts.AddSCSClientIDToMssCrawlURL
		}));
		((SPDatabaseAction)this).ExecuteSql(SearchGathererSqlScripts.AddSCSClientIDToMssCrawlURL);
	}
}
