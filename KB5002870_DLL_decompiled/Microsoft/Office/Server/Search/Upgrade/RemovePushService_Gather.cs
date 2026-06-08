using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.5.0")]
internal class RemovePushService_Gather : SearchGathererDatabaseAction
{
	public override string Description => "Remove Push Service";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2474252u, string.Format(CultureInfo.InvariantCulture, "RemovePushService_Gather on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchGathererSqlScripts.RemovePushService_Gather);
	}
}
