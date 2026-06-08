using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.180.0")]
internal class UpgradeOOTBAnalysisEngineConfig : SearchAdminDatabaseAction
{
	public override string Description => "Upgrades the OOTB Analysis Engine configuration";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457664u, string.Format(CultureInfo.InvariantCulture, "Upgrade the OOTB Analysis Engine configuration in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		new OOTBAnalysisEngineConfiguration().Upgrade(((SPDatabaseAction)this).SqlSession);
	}
}
