using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.170.0")]
internal class MakeAliasesForBackCompat : SearchAdminDatabaseAction
{
	public override string Description => "Change some managed properties to aliases for backwards compatibility";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457626u, string.Format(CultureInfo.InvariantCulture, "Change some managed properties to aliases in the database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.DeleteManagedProperty(515);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("FileType");
		oOTBSchemaDefinitionOSS.DeleteManagedProperty(532);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("SPSiteURL");
		oOTBSchemaDefinitionOSS.DeleteManagedProperty(536);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("OriginalPath");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("OriginalPath");
	}
}
