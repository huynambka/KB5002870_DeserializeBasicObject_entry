using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.44.0")]
internal class AddVideoChannelSettingsProperties : SearchAdminDatabaseAction
{
	private static readonly string[] videoChannelSettingsProperties = new string[4] { "ItemCategory", "ChannelVersion", "TileColor", "SpotlightVideos" };

	private static readonly string[] crawledPropertyNames = new string[4] { "ows_ItemCategory", "ows_ChannelVersion", "ows_TileColor", "ows_SpotlightVideos" };

	private static readonly Guid SharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	public override string Description => string.Format(CultureInfo.InvariantCulture, "Update the OOTB schema to add the managed properties: [{0}] for video channel settings.", new object[1] { string.Join(", ", videoChannelSettingsProperties) });

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(6140428u, string.Format(CultureInfo.InvariantCulture, "Adding video channel settings properties in the database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		for (int i = 0; i < videoChannelSettingsProperties.Length; i++)
		{
			string text = videoChannelSettingsProperties[i];
			((SPAction)this).Log.DebugTag(6140429u, string.Format(CultureInfo.InvariantCulture, "Adding video channel settings Property '{0}'.", new object[1] { text }));
			oOTBSchemaDefinitionOSS.UpgradeManagedProperty(text);
			oOTBSchemaDefinitionOSS.InsertCrawledProperty(SharePointPropertiesCategory, crawledPropertyNames[i]);
			oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(text);
		}
	}
}
