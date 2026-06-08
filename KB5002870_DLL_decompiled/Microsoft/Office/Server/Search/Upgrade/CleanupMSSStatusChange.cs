using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.157.0")]
internal class CleanupMSSStatusChange : SearchAdminDatabaseAction
{
	public override string Description => "Cleanup MSSStatusChange table";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457613u, string.Format(CultureInfo.InvariantCulture, "CleanupMSSStatusChange in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.CleanupMSSStatusChange);
	}
}
