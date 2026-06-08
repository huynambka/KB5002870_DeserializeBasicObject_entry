using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.169.0")]
internal class UpgradeSockitResultTypes : SearchAdminDatabaseAction
{
	public override string Description => "Upgrades Sockit result types";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457625u, string.Format(CultureInfo.InvariantCulture, "Upgrading sockit result types in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.ProvisionOOBResultTypes);
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("DiscussionLikesCount");
	}
}
