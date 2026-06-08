using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.10.0")]
internal class UpgradeOOTBSchema : SearchAdminDatabaseAction
{
	public override string Description => "Upgrades the OOTB schema";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455555u, string.Format(CultureInfo.InvariantCulture, "Upgrade the OOTB schema in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		SchemaSqlScripts.RemoveVariantTypeColumn(((SPDatabaseAction)this).SqlSession);
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.Upgrade();
	}
}
