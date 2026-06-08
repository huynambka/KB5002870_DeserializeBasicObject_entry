using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.58.0")]
internal class AddSharedWithDetailsPropertyAdminDb : SearchAdminDatabaseAction
{
	private const string ManagedPropertyName = "SharedWithDetails";

	private const string CrawledPropertyName = "ows_SharedWithDetails";

	private static Guid SharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	public override string Description => "Updates the OOTB schema to add the SharedWithDetails managed property.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(7120351u, string.Format(CultureInfo.InvariantCulture, "Insert managed property '{0}', crawled property '{1}'.", new object[2] { "SharedWithDetails", "ows_SharedWithDetails" }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("SharedWithDetails");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(SharePointPropertiesCategory, "ows_SharedWithDetails");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("SharedWithDetails");
	}
}
