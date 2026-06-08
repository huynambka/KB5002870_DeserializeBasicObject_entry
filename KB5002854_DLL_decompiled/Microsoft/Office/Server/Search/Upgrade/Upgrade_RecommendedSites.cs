using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.138.0")]
internal class Upgrade_RecommendedSites : SearchAdminDatabaseAction
{
	public override string Description => "Add managed properties used for Recommended Sites feature";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455775u, string.Format(CultureInfo.InvariantCulture, "Add managed properties used for Recommended Sites feature in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("FollowRecommendedFor");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("SiteNumFollowers");
	}
}
