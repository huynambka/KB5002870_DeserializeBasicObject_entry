using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.41.0")]
internal class AddOfficeGraphEnabledUserProperty : SearchAdminDatabaseAction
{
	private static Guid peoplePropertyCategory = new Guid("00110329-0000-0110-C000-000000111146");

	private string property = "OfficeGraphEnabled";

	private string crawlPropertyPrefix = "urn:schemas-microsoft-com:sharepoint:portal:profile:";

	public override string Description => "Create and map property for enabling user level opt-out of the Office graph.";

	public override void Upgrade()
	{
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		((SPAction)this).Log.DebugTag(6111766u, string.Format(CultureInfo.InvariantCulture, "Upgrading OfficeGraphEnabled Property."));
		string name = string.Format(CultureInfo.InvariantCulture, "{0}{1}", new object[2] { crawlPropertyPrefix, property });
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty(property);
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(peoplePropertyCategory, name);
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(property);
	}
}
