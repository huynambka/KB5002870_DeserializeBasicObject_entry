using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.67.0")]
internal class FixDocumentLinkAndIsAllDayPropertyToSettingsDB : SearchSettingsDatabaseAction
{
	private readonly Guid sharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	private readonly string[] propertyLink = new string[2] { "DocumentLink", "ows_DocumentLink" };

	private readonly string[] propertyAllDay = new string[2] { "IsAllDayEvent", "ows_fAllDayEvent" };

	public override string Description => "Fix DocumentLink and IsAllDayEvent managed property.";

	public override void Upgrade()
	{
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		((SPAction)this).Log.DebugTag(20559627u, string.Format(CultureInfo.InvariantCulture, "Adding DocumentLink managed property '{0}' and mapping from '{1}'.", new object[2]
		{
			propertyLink[0],
			propertyLink[1]
		}));
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty(propertyLink[0]);
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(sharePointPropertiesCategory, propertyLink[1]);
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(propertyLink[0]);
		((SPAction)this).Log.DebugTag(20559628u, string.Format(CultureInfo.InvariantCulture, "Adding IsAllDayEvent managed property '{0}' and mapping from '{1}'.", new object[2]
		{
			propertyAllDay[0],
			propertyAllDay[1]
		}));
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty(propertyAllDay[0]);
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(sharePointPropertiesCategory, propertyAllDay[1]);
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(propertyAllDay[0]);
	}
}
