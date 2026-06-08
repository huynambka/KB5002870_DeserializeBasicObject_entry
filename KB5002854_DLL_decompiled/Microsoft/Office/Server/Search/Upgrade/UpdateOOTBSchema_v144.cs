using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.144.0")]
internal class UpdateOOTBSchema_v144 : SearchAdminDatabaseAction
{
	public override string Description => "Updates some properties and mappings in the OOTB schema";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457600u, string.Format(CultureInfo.InvariantCulture, "Updates some properties and mappings in the OOTB schema in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		Guid propSet = Guid.Parse("00130329-0000-0130-C000-000000131346");
		Guid propSet2 = Guid.Parse("FEA84DF6-A0FC-492C-9AA7-D28B8DCB08B3");
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(propSet2, "ows_r_IMGE_PublishingRollupImage");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(propSet2, "ows_r_IMGE_PublishingPageImage");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(propSet, "ows_DMSCategory");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(Guid.Parse("158D7563-AEFF-4dbf-BF16-4A1445F0366C"), "ProductCatalogItemCategory");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("PublishingImage");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("ows_MetadataFacetInfo");
		oOTBSchemaDefinitionOSS.DeleteManagedProperty(47);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("IndexDocId");
		oOTBSchemaDefinitionOSS.ReinstallManagedProperty("FileExtension");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ItemCategoryText");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("ItemCategoryText");
	}
}
