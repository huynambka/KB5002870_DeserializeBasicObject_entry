using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.14.0")]
internal class AddSPOIndexTypeNameToMssCrawlDeletedURL : SearchGathererDatabaseAction
{
	public override string Description => "Add SPOIndexTypeName To MssCrawlDeletedURL";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(18416963u, string.Format(CultureInfo.InvariantCulture, "Add SPOIndexTypeName To MssCrawlDeletedURL '{0}' {1}", new object[2]
		{
			base.DatabaseSequence.SearchDatabase.FullName,
			SearchGathererSqlScripts.AddSPOIndexTypeNameToMssCrawlDeletedURL
		}));
		((SPDatabaseAction)this).ExecuteSql(SearchGathererSqlScripts.AddSPOIndexTypeNameToMssCrawlDeletedURL);
	}
}
