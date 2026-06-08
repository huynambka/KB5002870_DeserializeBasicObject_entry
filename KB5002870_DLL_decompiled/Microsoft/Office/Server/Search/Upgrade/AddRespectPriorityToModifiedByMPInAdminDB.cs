using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.111.0")]
internal class AddRespectPriorityToModifiedByMPInAdminDB : SearchAdminDatabaseAction
{
	private const string managedPropertyName = "ModifiedBy";

	public override string Description => string.Format(CultureInfo.InvariantCulture, "Add RespectPriority flag to managed property {0}.", new object[1] { "ModifiedBy" });

	public override void Upgrade()
	{
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		((SPAction)this).Log.DebugTag(20488460u, string.Format(CultureInfo.InvariantCulture, "Add RespectPriority flag to managed property '{0}' in database '{1}'.", new object[2]
		{
			"ModifiedBy",
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ModifiedBy");
	}
}
