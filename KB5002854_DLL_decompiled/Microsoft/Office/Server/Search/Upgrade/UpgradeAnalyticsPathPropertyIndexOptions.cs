using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.31.0")]
internal class UpgradeAnalyticsPathPropertyIndexOptions : SearchAdminDatabaseAction
{
	public override string Description => "Update AnalyticsPath managed property with IndexOptions = OptNoPrefix | OptNoPositions.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(5326853u, string.Format(CultureInfo.InvariantCulture, "Updated AnalyticsPath Property '{0}' with IndexOptions = OptNoPrefix | OptNoPositions.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		string friendlyName = "AnalyticsPath";
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty(friendlyName);
	}
}
