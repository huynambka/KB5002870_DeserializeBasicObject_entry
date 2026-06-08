using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.63.0")]
internal class AddRespectPriorityToModifiedByMPToSettingsDB : SearchSettingsDatabaseAction
{
	private const string managedPropertyName = "ModifiedBy";

	public override string Description => string.Format(CultureInfo.InvariantCulture, "Add RespectPriority flag to managed property {0}.", new object[1] { "ModifiedBy" });

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(20488461u, string.Format(CultureInfo.InvariantCulture, "Add RespectPriority flag to managed property '{0}' in database '{1}'.", new object[2]
		{
			"ModifiedBy",
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ModifiedBy");
	}
}
