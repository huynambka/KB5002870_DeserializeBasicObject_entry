using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.90.0")]
internal class AddGeoLocationPropertyToSettingsDB : SearchSettingsDatabaseAction
{
	private readonly Guid sharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	private readonly string[] property = new string[2] { "GeoLocation", "ows_GeoLocation" };

	public override string Description => "Add GeoLocation managed property and map it to ows_GeoLocation crawl property.";

	public override void Upgrade()
	{
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		((SPAction)this).Log.DebugTag(24922133u, string.Format(CultureInfo.InvariantCulture, "Adding GeoLocation managed property '{0}' and mapping from '{1}'.", new object[2]
		{
			property[0],
			property[1]
		}));
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty(property[0]);
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(sharePointPropertiesCategory, property[1]);
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(property[0]);
	}
}
