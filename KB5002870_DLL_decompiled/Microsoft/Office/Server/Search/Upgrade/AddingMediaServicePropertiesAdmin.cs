using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.152.0")]
internal class AddingMediaServicePropertiesAdmin : SearchAdminDatabaseAction
{
	private Guid sharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	private Guid documentParserCategory = new Guid("64AE120F-487D-445A-8D5A-5258F99CB970");

	private string[][] mediaServiceManagedproperties = new string[2][]
	{
		new string[2] { "MediaServiceAutoTags", "ows_MediaServiceAutoTags" },
		new string[2] { "MediaServiceLocation", "ows_MediaServiceLocation" }
	};

	private readonly string[] mediaServiceDocumentParserCategoryManagedProperty = new string[2] { "MediaServiceMetadata", "MediaServiceMetadata" };

	public override string Description => "Add managed properties MediaServiceAutoTags, MediaServiceLocation, and MediaServiceMetadata.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(35136535u, string.Format(CultureInfo.InvariantCulture, "Create managed properties for MediaService in the topology database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		string[][] array = mediaServiceManagedproperties;
		foreach (string[] array2 in array)
		{
			((SPAction)this).Log.DebugTag(35136536u, string.Format(CultureInfo.InvariantCulture, "Adding MediaService Property '{0}' and mapping from '{1}'.", new object[2]
			{
				array2[0],
				array2[1]
			}));
			oOTBSchemaDefinitionOSS.UpgradeManagedPropertyWithCheckForDuplicatePrimaryKey(array2[0]);
			oOTBSchemaDefinitionOSS.InsertCrawledProperty(sharePointPropertiesCategory, array2[1]);
			oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(array2[0]);
		}
		((SPAction)this).Log.DebugTag(35136537u, string.Format(CultureInfo.InvariantCulture, "Adding MediaService Property '{0}' and mapping from '{1}'.", new object[2]
		{
			mediaServiceDocumentParserCategoryManagedProperty[0],
			mediaServiceDocumentParserCategoryManagedProperty[1]
		}));
		oOTBSchemaDefinitionOSS.UpgradeManagedPropertyWithCheckForDuplicatePrimaryKey(mediaServiceDocumentParserCategoryManagedProperty[0]);
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(documentParserCategory, mediaServiceDocumentParserCategoryManagedProperty[1]);
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(mediaServiceDocumentParserCategoryManagedProperty[0]);
	}
}
