using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.78.0")]
internal class UpgradeReportsAndDataColumns : SearchAdminDatabaseAction
{
	public override string Description => "Provisions columns for ReportsAndData.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455689u, string.Format(CultureInfo.InvariantCulture, "Provision columns for ReportsAndData in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		SchemaSqlScripts.RemoveVariantTypeColumn(((SPDatabaseAction)this).SqlSession);
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("IsData");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("IsReport");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_IsData");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "IsData");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_IsReport");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "IsReport");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("IsData");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("IsReport");
	}
}
