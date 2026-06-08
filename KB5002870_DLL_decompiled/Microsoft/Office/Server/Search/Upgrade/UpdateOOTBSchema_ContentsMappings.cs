using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.190.0")]
internal class UpdateOOTBSchema_ContentsMappings : SearchAdminDatabaseAction
{
	public override string Description => "Updates the OOTB schema to add more mappings to Contents.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457674u, string.Format(CultureInfo.InvariantCulture, "Updates the OOTB schema to add more mappings to Contents in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("Contents");
	}
}
