using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.27.0")]
internal class AddVideoCategoryProperty : SearchAdminDatabaseAction
{
	private const string ManagedPropertyName = "owstaxIdVideoPortalItemCategory";

	private const string crawledPropertyName = "ows_taxId_VideoCategory";

	private static Guid TaxonomyPropertyCategory = new Guid("158D7563-AEFF-4dbf-BF16-4A1445F0366C");

	public override string Description => string.Format(CultureInfo.InvariantCulture, "Update the OOTB schema to add the refinable managed property '{0}'.", new object[1] { "owstaxIdVideoPortalItemCategory" });

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(5002314u, string.Format(CultureInfo.InvariantCulture, "Insert managed property '{0}' in database '{1}'.", new object[2]
		{
			"owstaxIdVideoPortalItemCategory",
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("owstaxIdVideoPortalItemCategory");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(TaxonomyPropertyCategory, "ows_taxId_VideoCategory");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("owstaxIdVideoPortalItemCategory");
	}
}
