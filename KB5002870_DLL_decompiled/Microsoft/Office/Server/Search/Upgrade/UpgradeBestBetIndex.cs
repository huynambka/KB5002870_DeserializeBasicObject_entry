using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.158.0")]
internal class UpgradeBestBetIndex : SearchAdminDatabaseAction
{
	public override string Description => "Upgrade BestBet Index to allow null values";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457614u, string.Format(CultureInfo.InvariantCulture, "Upgrade BestBet Index to allow null values in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpgradeBestBetIndex);
	}
}
