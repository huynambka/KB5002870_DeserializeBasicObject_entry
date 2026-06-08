using System;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.62.0")]
internal class UpgradeVideoDefinitionToIncludeFileExtensions : SearchAdminDatabaseAction
{
	internal static Guid SharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	public override string Description => "Updates the OOTB schema with changes required to include individual video files into the video search experience";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455644u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		UpgradeOOTBSchema();
		((SPAction)this).Log.DebugTag(2455645u, string.Format(CultureInfo.InvariantCulture, "Update Query Template for Video Query Transform in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdateVideoQueryTransformTemplateToLatest);
	}

	private void UpgradeOOTBSchema()
	{
		string text = "ows_EncodedAbsUrl";
		string text2 = "PictureThumbnailURL";
		string[] array = new string[2] { "SecondaryFileExtension", "DefaultEncodingURL" };
		((SPAction)this).Log.DebugTag(2455646u, string.Format(CultureInfo.InvariantCulture, "Insert crawled property {0}; modify managed property mappings for {1}; update property {2} in database '{3}'.", text, array.Aggregate(string.Empty, (string props, string next) => props + (string.IsNullOrEmpty(props) ? "" : ", ") + next), text2, base.DatabaseSequence.SearchDatabase.FullName));
		SchemaSqlScripts.RemoveVariantTypeColumn(((SPDatabaseAction)this).SqlSession);
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(SharePointPropertiesCategory, text);
		string[] array2 = array;
		foreach (string friendlyName in array2)
		{
			oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(friendlyName);
		}
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty(text2);
	}
}
