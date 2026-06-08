using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.39.0")]
internal class AddSPWebUrl : SearchAdminDatabaseAction
{
	public override string Description => "Add SPWebUrl managed property";

	public override void Upgrade()
	{
		string text = "SPWebUrl";
		((SPAction)this).Log.DebugTag(5894876u, string.Format(CultureInfo.InvariantCulture, "Adding managed property '{0}' to database '{1}'.", new object[2]
		{
			text,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty(text);
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty(text);
	}
}
