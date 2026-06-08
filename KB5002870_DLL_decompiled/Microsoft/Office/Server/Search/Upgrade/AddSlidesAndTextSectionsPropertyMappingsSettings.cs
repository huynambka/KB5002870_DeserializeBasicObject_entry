using System;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.77.0")]
internal class AddSlidesAndTextSectionsPropertyMappingsSettings : SearchSettingsDatabaseAction
{
	private const string ObjectEmbeddingsManagedProperty = "ObjectEmbeddings";

	private const string CrawledPropertyToRemove = "NumberOfTapSections";

	private readonly Guid docParserCategory = new Guid("64AE120F-487D-445A-8D5A-5258F99CB970");

	private readonly string[] crawledProperties = new string[2] { "NumberOfTapSlides", "NumberOfTextSections" };

	public override string Description => "Add mapping from NumberOfTapSlides and NumberOfTextSections crawled properties to ObjectEmbeddings managed property.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(22828166u, "Upgrading crawled property mappings for managed property '{0}'.", new object[1] { "ObjectEmbeddings" });
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		for (int i = 0; i < crawledProperties.Length; i++)
		{
			oOTBSchemaDefinitionOSS.InsertCrawledProperty(docParserCategory, crawledProperties[i]);
		}
		oOTBSchemaDefinitionOSS.DeleteCrawledProperty(docParserCategory, "NumberOfTapSections");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("ObjectEmbeddings");
	}
}
