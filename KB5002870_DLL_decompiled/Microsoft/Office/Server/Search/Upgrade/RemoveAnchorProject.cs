using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.90.0")]
internal class RemoveAnchorProject : SearchAdminDatabaseAction
{
	public override string Description => "Remove Anchor Project";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455700u, string.Format(CultureInfo.InvariantCulture, "RemoveAnchorProject on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.RemoveAnchorProject);
	}
}
