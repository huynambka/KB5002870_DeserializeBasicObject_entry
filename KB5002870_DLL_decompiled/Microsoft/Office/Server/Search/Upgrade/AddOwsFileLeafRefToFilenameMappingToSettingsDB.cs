using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.8.0")]
internal class AddOwsFileLeafRefToFilenameMappingToSettingsDB : SearchSettingsDatabaseAction
{
	public override string Description => "Add ows_FileLeafRef to Filename's mappings, and add RespectPriority";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(6861147u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Filename");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("Filename");
	}
}
