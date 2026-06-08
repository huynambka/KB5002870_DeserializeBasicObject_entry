using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.33.0")]
internal class AddContentDatabaseIdPropertyForDlpToSearchSettings : SearchSettingsDatabaseAction
{
	private Guid sharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	private string[] dlpMappedProperty = new string[2] { "ContentDatabaseId", "ows_ContentDatabaseId" };

	public override string Description => "Add managed properties ContentDatabaseId for Dlp.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(8943488u, string.Format(CultureInfo.InvariantCulture, "Create managed properties for Dlp in the topology database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		((SPAction)this).Log.DebugTag(8943489u, string.Format(CultureInfo.InvariantCulture, "Adding Dlp Property '{0}' and mapping from '{1}'.", new object[2]
		{
			dlpMappedProperty[0],
			dlpMappedProperty[1]
		}));
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty(dlpMappedProperty[0]);
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(sharePointPropertiesCategory, dlpMappedProperty[1]);
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(dlpMappedProperty[0]);
	}
}
