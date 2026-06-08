using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.22.0")]
internal class UpdateItemCategoryPropertyInSearchSettingsDB : SearchSettingsDatabaseAction
{
	public override string Description => "Update ItemCategory managed property to include NoWordBreaker flag";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(8422879u, string.Format(CultureInfo.InvariantCulture, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		string friendlyName = "ItemCategory";
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty(friendlyName);
	}
}
