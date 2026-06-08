using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.186.0")]
internal class SetUseAAMappingForUrlProperties : SearchAdminDatabaseAction
{
	public override string Description => "Set the UseAAMapping property for fields storing URLs.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457670u, string.Format(CultureInfo.InvariantCulture, "Set the UseAAMapping property for fields storing URLs in the database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("PictureURL");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ServerRedirectedURL");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("PictureThumbnailURL");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ParentLink");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("SiteLogo");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("DefaultEncodingURL");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ExternalMediaURL");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("UserEncodingURL");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("deeplinks");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("AttachmentURI");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ServerRedirectedEmbedURL");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ServerRedirectedPreviewURL");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("PublishingImage");
	}
}
