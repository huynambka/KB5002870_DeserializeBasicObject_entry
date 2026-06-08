using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.69.0")]
internal class UpdateOOTBSchema_PeopleManagedProperties : SearchAdminDatabaseAction
{
	public override string Description => "Update the schema for People managed properties";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455680u, string.Format(CultureInfo.InvariantCulture, "Updates the OOTB schema for People managed properties in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("AccountName");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("PreferredName");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WorkEmail");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("JobTitle");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("UserName");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Memberships");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Responsibilities");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ContentsHidden");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("RankingWeightName");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("RankingWeightHigh");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("RankingWeightLow");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Pronunciations");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("SipAddress");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("CombinedName");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("CCAMetadata");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("PeopleKeywords");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ProfileName");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ProfileExpertise");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("ProfileName");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("ProfileExpertise");
	}
}
