using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.20.0")]
internal class UpgradeForceIndexSchemaTimestamp : SearchAdminDatabaseAction
{
	public override string Description => "Upgrade schema tables for forced config updates";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455563u, string.Format(CultureInfo.InvariantCulture, "{0} '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpgradeForceIndexSchemaTimestamp);
	}
}
