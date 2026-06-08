using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.91.0")]
internal class AddHashTagsPropertyAdminDb : SearchAdminDatabaseAction
{
	private const string ManagedPropertyName = "HashTags";

	private const string CrawledPropertyName = "ows_HashTags";

	private static Guid SharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	public override string Description => "Updates the OOTB schema to add the HashTags managed property.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(17635523u, string.Format(CultureInfo.InvariantCulture, "Insert managed property '{0}', crawled property '{1}'.", new object[2] { "HashTags", "ows_HashTags" }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		if (oOTBSchemaDefinitionOSS.OOTBManagedPropertyExists("HashTags") && oOTBSchemaDefinitionOSS.OOTBCrawlPropertyExists(SharePointPropertiesCategory, "ows_HashTags"))
		{
			oOTBSchemaDefinitionOSS.UpgradeManagedProperty("HashTags");
			oOTBSchemaDefinitionOSS.InsertCrawledProperty(SharePointPropertiesCategory, "ows_HashTags");
			oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("HashTags");
		}
		else
		{
			((SPAction)this).Log.DebugTag(20547779u, string.Format(CultureInfo.InvariantCulture, "Managed and/or crawl properties do not exist in the OOTBSchema. Skip this upgrader."));
		}
	}
}
