using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.115.0")]
internal class FixDocumentLinkAndIsAllDayProperty : SearchAdminDatabaseAction
{
	private readonly Guid sharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	private readonly string[] propertyLink = new string[2] { "DocumentLink", "ows_DocumentLink" };

	private readonly string[] propertyAllDay = new string[2] { "IsAllDayEvent", "ows_fAllDayEvent" };

	public override string Description => "Fix DocumentLink and IsAllDayEvent managed property.";

	public override void Upgrade()
	{
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		((SPAction)this).Log.DebugTag(20559626u, string.Format(CultureInfo.InvariantCulture, "Refreshing properties DocumentLink and IsAllDayEvent."));
		oOTBSchemaDefinitionOSS.UpgradeManagedPropertyWithCheckForDuplicatePrimaryKey(propertyLink[0]);
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(sharePointPropertiesCategory, propertyLink[1]);
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(propertyLink[0]);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty(propertyAllDay[0]);
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(sharePointPropertiesCategory, propertyAllDay[1]);
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(propertyAllDay[0]);
	}
}
