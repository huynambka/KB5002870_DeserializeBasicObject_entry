using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.192.0")]
internal class EditorialControlUpgradeRecsFillInQueryTemplate : SearchAdminDatabaseAction
{
	public override string Description => "Update Recommendations Fill In query template: set query template to null as only the query template of the Result Source which this query template points to should be executed.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457676u, string.Format(CultureInfo.InvariantCulture, "Update QueryTransform for Recommendation Fill In in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpgradeEditorialControlVersion6());
	}
}
