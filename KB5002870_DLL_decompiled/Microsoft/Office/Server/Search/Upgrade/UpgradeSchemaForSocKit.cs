using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.181.0")]
internal class UpgradeSchemaForSocKit : SearchAdminDatabaseAction
{
	public override string Description => "Upgrades SocKit-related crawled and managed properties";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457665u, string.Format(CultureInfo.InvariantCulture, "Upgrading SocKit-related crawled and managed properties in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("CommunityMembersCount");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("CommunityTopicsCount");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("CommunityRepliesCount");
	}
}
