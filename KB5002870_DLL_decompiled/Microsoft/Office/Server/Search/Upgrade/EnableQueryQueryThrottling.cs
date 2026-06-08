using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.36.0")]
internal class EnableQueryQueryThrottling : SearchAdminDatabaseAction
{
	public override string Description => "Create query throttling tables";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455620u, string.Format(CultureInfo.InvariantCulture, "Create tables for query throttling '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpgradeScriptForQueryThrottling);
	}
}
