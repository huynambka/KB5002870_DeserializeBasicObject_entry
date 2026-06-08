using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.6.0")]
internal class UpdateSPSHideFromAddressListsManagedPropertyToSettingsDb : SearchSettingsDatabaseAction
{
	private const string ManagedProperty = "SPS-HideFromAddressLists";

	public override string Description => "Change datatype for managed property SPS-HideFromAddressLists.";

	public override void Upgrade()
	{
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		((SPAction)this).Log.DebugTag(6824525u, string.Format(CultureInfo.InvariantCulture, "Update datatype for managed property '{0}'.", new object[1] { "SPS-HideFromAddressLists" }));
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("SPS-HideFromAddressLists");
	}
}
