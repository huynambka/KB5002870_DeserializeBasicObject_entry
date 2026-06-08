using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.130.0")]
internal class UpgradeQueryTransforms : SearchAdminDatabaseAction
{
	public override string Description => "Upgrade query transform table";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455768u, string.Format(CultureInfo.InvariantCulture, "UpgradeQueryTransforms in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpgradeQueryTransforms);
	}
}
