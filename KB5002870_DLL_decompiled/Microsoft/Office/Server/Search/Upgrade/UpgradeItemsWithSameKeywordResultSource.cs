using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.167.0")]
internal class UpgradeItemsWithSameKeywordResultSource : SearchAdminDatabaseAction
{
	public override string Description => "Updates ItemsWithSameKeyword result source querytransform.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457623u, string.Format(CultureInfo.InvariantCulture, "Updates ItemsWithSameKeyword result source querytransform in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpgradeItemsWithSameKeywordResultSource());
	}
}
