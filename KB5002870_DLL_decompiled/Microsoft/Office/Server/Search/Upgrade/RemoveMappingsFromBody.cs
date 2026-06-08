using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.84.0")]
internal class RemoveMappingsFromBody : SearchAdminDatabaseAction
{
	public override string Description => "Remove all mappings from the body managed property";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455695u, string.Format(CultureInfo.InvariantCulture, "Remove all mappings from the body managed property on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("body");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("body");
	}
}
