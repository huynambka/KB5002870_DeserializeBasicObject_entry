using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.107.0")]
internal class UpdateAllOOTBProperties : SearchAdminDatabaseAction
{
	public override string Description => "Update all OOTB managed properties.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455745u, string.Format(CultureInfo.InvariantCulture, "Update all OOTB managed properties in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.Upgrade();
	}
}
