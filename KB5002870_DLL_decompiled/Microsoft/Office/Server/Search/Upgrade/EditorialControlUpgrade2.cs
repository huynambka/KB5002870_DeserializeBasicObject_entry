using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.119.0")]
internal class EditorialControlUpgrade2 : SearchAdminDatabaseAction
{
	public override string Description => "Updates result sources and recommendations query rule.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455757u, string.Format(CultureInfo.InvariantCulture, "Updates result sources and recommendations query rule in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpgradeEditorialControlVersion2());
	}
}
