using System;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.79.0")]
internal class AddIntegerTapCrawledPropertiesSettings : SearchSettingsDatabaseAction
{
	private readonly Guid docParserCategory = new Guid("64AE120F-487D-445A-8D5A-5258F99CB970");

	private readonly string[] crawledProperties = new string[7] { "NumberOfTablesInt", "NumberOfChartsInt", "NumberOfSmartArtInt", "NumberOfImagesInt", "NumberOfOLEObjectsInt", "NumberOfTapSlidesInt", "NumberOfTextSectionsInt" };

	public override string Description => "Add new integer based crawled properties for Tap counts.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(22926879u, "Adding new integer based crawled properties for Tap counts.");
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		for (int i = 0; i < crawledProperties.Length; i++)
		{
			oOTBSchemaDefinitionOSS.InsertCrawledProperty(docParserCategory, crawledProperties[i]);
		}
	}
}
