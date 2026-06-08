using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.102.0")]
internal class EditorialControlUpgrade1 : SearchAdminDatabaseAction
{
	public override string Description => "Update result sources query transforms and add new query transform used for FillIn";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455712u, string.Format(CultureInfo.InvariantCulture, "Update query transforms on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpgradeEditorialControlVersion1());
	}
}
