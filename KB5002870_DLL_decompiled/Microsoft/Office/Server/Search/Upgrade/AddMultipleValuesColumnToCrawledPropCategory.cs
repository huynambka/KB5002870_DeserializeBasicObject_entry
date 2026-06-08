using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.104.0")]
internal class AddMultipleValuesColumnToCrawledPropCategory : SearchAdminDatabaseAction
{
	public override string Description => "Upgrades related to taxonomy properties; add multiple values column for tax category and OOB property for Product Catalog";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455714u, string.Format(CultureInfo.InvariantCulture, "Changes for taxonomy properties on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SchemaSqlScripts.SQLAddMultipleValuesColumn);
		((SPDatabaseAction)this).ExecuteSql(SchemaSqlScripts.SQLSetMultipleValuesBitTaxonomyCategory);
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("158D7563-AEFF-4dbf-BF16-4A1445F0366C"), "ows_taxId_ProductCatalogItemCategory");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("owstaxIdProductCatalogItemCategory");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("owstaxIdProductCatalogItemCategory");
	}
}
