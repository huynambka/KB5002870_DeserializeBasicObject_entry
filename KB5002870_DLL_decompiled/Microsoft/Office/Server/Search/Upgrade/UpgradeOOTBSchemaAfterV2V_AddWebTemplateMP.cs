using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.105.0")]
internal class UpgradeOOTBSchemaAfterV2V_AddWebTemplateMP : SearchAdminDatabaseAction
{
	public override string Description => "Add WebTemplate MP to OOTB schema";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455715u, string.Format(CultureInfo.InvariantCulture, "Add WebTemplate MP to OOTB schema in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WebTemplate");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "WebTemplate");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("WebTemplate");
	}
}
