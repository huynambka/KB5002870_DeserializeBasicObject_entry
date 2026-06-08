using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.66.0")]
internal class HideDocPreviewAndLowLatencyUpdateGroupManagedPropertiesInAdminDatabase : SearchAdminDatabaseAction
{
	public override string Description => "Update hidden flag based on OOTB schema for managed properties in lowlatency and docpreview update groups";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(8393740u, string.Format(CultureInfo.InvariantCulture, "Updates the OOTB schema for LowLatency and DocPreview update groups"));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ViewCountLifetime");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("LikeCountLifetime");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("CommentCountLifetime");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ShareCountLifetime");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("DocumentPreviewMetadata");
	}
}
