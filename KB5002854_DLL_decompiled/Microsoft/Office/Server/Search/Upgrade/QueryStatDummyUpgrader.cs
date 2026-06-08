using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.224.0")]
internal class QueryStatDummyUpgrader : SearchAdminDatabaseAction
{
	public override string Description => "Query stat dummy upgrader";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2650308u, string.Format(CultureInfo.InvariantCulture, "Query stat dummy upgrader in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
	}
}
