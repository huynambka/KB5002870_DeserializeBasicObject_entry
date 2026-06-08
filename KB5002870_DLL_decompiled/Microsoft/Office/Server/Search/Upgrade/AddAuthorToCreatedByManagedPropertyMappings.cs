using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.16.0")]
internal class AddAuthorToCreatedByManagedPropertyMappings : SearchSettingsDatabaseAction
{
	public override string Description => "Update mappings for CreatedBy managed property";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(7948352u, string.Format(CultureInfo.InvariantCulture, "Updates the OOTB schema for CreatedBy managed property"));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("CreatedBy");
	}
}
