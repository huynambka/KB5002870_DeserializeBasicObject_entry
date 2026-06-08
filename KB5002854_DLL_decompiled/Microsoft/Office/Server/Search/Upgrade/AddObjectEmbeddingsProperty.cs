using System;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.121.0")]
internal class AddObjectEmbeddingsProperty : SearchAdminDatabaseAction
{
	private const string ObjectEmbeddingsManagedProperty = "ObjectEmbeddings";

	private readonly Guid docParserCategory = new Guid("64AE120F-487D-445A-8D5A-5258F99CB970");

	private readonly string[] crawledProperties = new string[5] { "NumberOfTables", "NumberOfCharts", "NumberOfSmartArt", "NumberOfImages", "NumberOfOLEObjects" };

	public override string Description => "Add 'ObjectEmbeddings' managed property to OOTB schema and map crawled properties into it.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(21538577u, "Installing new OOTB property '{0}' and mapping from crawled properties.", new object[1] { "ObjectEmbeddings" });
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ObjectEmbeddings");
		for (int i = 0; i < crawledProperties.Length; i++)
		{
			oOTBSchemaDefinitionOSS.InsertCrawledProperty(docParserCategory, crawledProperties[i]);
		}
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("ObjectEmbeddings");
	}
}
