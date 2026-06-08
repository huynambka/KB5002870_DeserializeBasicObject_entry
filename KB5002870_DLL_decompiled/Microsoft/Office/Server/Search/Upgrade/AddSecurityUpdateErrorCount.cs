using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.12.0")]
internal class AddSecurityUpdateErrorCount : SearchGathererDatabaseAction
{
	public override string Description => "Add SecurityUpdateErrorCount column to MSSCrawlURL";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(8992534u, string.Format(CultureInfo.InvariantCulture, "Adding SecurityUpdateErrorCount to MSSCrawlURL '{0}' {1}", new object[2]
		{
			base.DatabaseSequence.SearchDatabase.FullName,
			SearchGathererSqlScripts.AddSecurityUpdateErrorCount
		}));
		((SPDatabaseAction)this).ExecuteSql(SearchGathererSqlScripts.AddSecurityUpdateErrorCount);
	}
}
