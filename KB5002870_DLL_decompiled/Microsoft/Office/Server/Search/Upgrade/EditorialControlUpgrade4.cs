using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.162.0")]
internal class EditorialControlUpgrade4 : SearchAdminDatabaseAction
{
	public override string Description => "Adds query property expression to recommendations query rule.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457618u, string.Format(CultureInfo.InvariantCulture, "Adds query property expression to recommendations query rule in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpgradeEditorialControlVersion4());
	}
}
