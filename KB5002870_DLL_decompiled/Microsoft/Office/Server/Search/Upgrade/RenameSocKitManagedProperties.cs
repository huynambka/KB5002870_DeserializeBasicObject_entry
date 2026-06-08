using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.207.0")]
internal class RenameSocKitManagedProperties : SearchAdminDatabaseAction
{
	public override string Description => "Rename SocKit managed properties";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2476237u, string.Format(CultureInfo.InvariantCulture, "Rename SocKit managed properties in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.DeleteManagedProperty(723);
		oOTBSchemaDefinitionOSS.DeleteManagedProperty(724);
		oOTBSchemaDefinitionOSS.DeleteManagedProperty(725);
		oOTBSchemaDefinitionOSS.DeleteManagedProperty(726);
		oOTBSchemaDefinitionOSS.DeleteManagedProperty(727);
		oOTBSchemaDefinitionOSS.DeleteManagedProperty(728);
		oOTBSchemaDefinitionOSS.DeleteManagedProperty(729);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("CommunityMembersCount");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("CommunityTopicsCount");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("CommunityRepliesCount");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("DiscussionBestAnswerID");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("DiscussionPost");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("DiscussionCategory");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("DiscussionLikesCount");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("CommunityMembersCount");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("CommunityTopicsCount");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("CommunityRepliesCount");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("DiscussionBestAnswerID");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("DiscussionPost");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("DiscussionCategory");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("DiscussionLikesCount");
	}
}
