using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.138.0")]
internal class AddColorProperty : SearchAdminDatabaseAction
{
	private readonly Guid sharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	private readonly string[] property = new string[2] { "Color", "ThemePrimary" };

	public override string Description => "Add Color managed property and map it to ThemePrimary crawl property.";

	public override void Upgrade()
	{
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		((SPAction)this).Log.DebugTag(24508290u, string.Format(CultureInfo.InvariantCulture, "Adding Color managed property '{0}' and mapping from '{1}'.", new object[2]
		{
			property[0],
			property[1]
		}));
		oOTBSchemaDefinitionOSS.UpgradeManagedPropertyWithCheckForDuplicatePrimaryKey(property[0]);
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(sharePointPropertiesCategory, property[1]);
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(property[0]);
	}
}
