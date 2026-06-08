using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.61.0")]
internal class RemoveMssTopologyStandaloneColumns : SearchAdminDatabaseAction
{
	public override string Description => "Remove Standalone columns from MssTopology table.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455643u, string.Format(CultureInfo.InvariantCulture, "RemoveMssTopologyStandaloneColumns in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.RemoveMssTopologyStandaloneColumns);
	}
}
