using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.50.0")]
internal class UpdateIsClassificationProcessingLimitExceededToSearchSettings : SearchSettingsDatabaseAction
{
	public override string Description => "Updates the OOTB schema to update IsClassificationProcessingLimitExceeded managed property.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(18612371u, "Updates the OOTB schema to update IsClassificationProcessingLimitExceeded managed property.");
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("IsClassificationProcessingLimitExceeded");
	}
}
