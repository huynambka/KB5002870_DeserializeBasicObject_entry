using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.15.0")]
internal class VideoSchemaUpgrade : SearchAdminDatabaseAction
{
	public override string Description => "Provisions federated sources, transforms and intents for video.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455559u, string.Format(CultureInfo.InvariantCulture, "Provision federated sources, transforms and intents for video in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.GetVideoOobDataProvisioningScript());
	}
}
