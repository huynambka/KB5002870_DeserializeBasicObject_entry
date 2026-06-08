using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.35.0")]
internal class AddMetadataExtractorMappingToMetadataExtractorCategory : SearchAdminDatabaseAction
{
	public override string Description => "Create crawled properties for MetadataExtractor and add to MetadataExtractor category.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(5797014u, string.Format(CultureInfo.InvariantCulture, "Creating crawled properties for MetadataExtractor in database '{0}', then adding to MetadataExtractor category and create mapping to Title and Author managed properties.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.InstallCrawledPropertyCategory(new Guid("E835446C-937B-4492-95F3-D89988B01039"));
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("E835446C-937B-4492-95F3-D89988B01039"), "MetadataExtractorTitle");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("E835446C-937B-4492-95F3-D89988B01039"), "MetadataExtractorAuthor");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("Title");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("Author");
	}
}
