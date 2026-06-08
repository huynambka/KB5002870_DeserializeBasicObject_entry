using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.9.0")]
internal class AddTenantID : SearchGathererDatabaseAction
{
	public override string Description => "Add AddTenantID to MSSCrawlLinks and MSSCrawlURL";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(6099218u, string.Format(CultureInfo.InvariantCulture, "Adding AddTenantID to MSSCrawlLinks and MSSCrawlURL '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchGathererSqlScripts.AddTenantID);
	}
}
