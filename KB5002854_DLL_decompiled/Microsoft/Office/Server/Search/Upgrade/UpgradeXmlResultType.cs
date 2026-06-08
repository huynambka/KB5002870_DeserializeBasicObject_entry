using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.203.0")]
internal class UpgradeXmlResultType : SearchAdminDatabaseAction
{
	public override string Description => "Upgrades Xml result types to include infopathml";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2462686u, string.Format(CultureInfo.InvariantCulture, "Upgrading xml result types in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.ProvisionOOBResultTypes);
	}
}
