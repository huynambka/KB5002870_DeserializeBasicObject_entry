using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.55.0")]
internal class AddPrivacyIndicator : SearchAdminDatabaseAction
{
	public override string Description => "Add the PrivacyIndicator managed property";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(6901776u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		string friendlyName = "PrivacyIndicator";
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty(friendlyName);
	}
}
