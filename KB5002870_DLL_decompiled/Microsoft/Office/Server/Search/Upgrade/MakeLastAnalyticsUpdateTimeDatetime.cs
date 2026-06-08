using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.175.0")]
internal class MakeLastAnalyticsUpdateTimeDatetime : SearchAdminDatabaseAction
{
	public override string Description => "Updates the OOTB schema to make the pre-existing LastAnalyticsUpdateTime managed property datetime type";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457631u, string.Format(CultureInfo.InvariantCulture, "Updates the OOTB schema to make the pre-existing LastAnalyticsUpdateTime managed property datetime type in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("LastAnalyticsUpdateTime");
	}
}
