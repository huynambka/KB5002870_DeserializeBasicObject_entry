using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.48.0")]
internal class AddIsClassificationProcessingLimitExceededToSearchSettings : SearchSettingsDatabaseAction
{
	public override string Description => "Updates the OOTB schema to add IsClassificationProcessingLimitExceeded managed property.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(18470867u, "Updates the OOTB schema to add IsClassificationProcessingLimitExceeded managed property.");
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("IsClassificationProcessingLimitExceeded");
	}
}
