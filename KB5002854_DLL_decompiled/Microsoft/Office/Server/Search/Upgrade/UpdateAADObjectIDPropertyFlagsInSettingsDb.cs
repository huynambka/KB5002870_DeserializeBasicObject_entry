using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.23.0")]
internal class UpdateAADObjectIDPropertyFlagsInSettingsDb : SearchSettingsDatabaseAction
{
	public override string Description => "Update AADObjectID managed property to include NoWordbreaking flag";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(8450640u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		string friendlyName = "AADObjectID";
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty(friendlyName);
	}
}
