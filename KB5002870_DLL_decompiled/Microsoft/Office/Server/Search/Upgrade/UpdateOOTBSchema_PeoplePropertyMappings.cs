using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.160.0")]
internal class UpdateOOTBSchema_PeoplePropertyMappings : SearchAdminDatabaseAction
{
	public override string Description => "Updates the OOTB Schema Mappings for People managed properties";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457616u, string.Format(CultureInfo.InvariantCulture, "Updates the OOTB schema mappings for People managed properties in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("ProfileExpertise");
	}
}
