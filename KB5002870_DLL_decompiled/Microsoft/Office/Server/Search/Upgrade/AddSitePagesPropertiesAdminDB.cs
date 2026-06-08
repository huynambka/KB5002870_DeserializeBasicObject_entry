using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.97.0")]
internal class AddSitePagesPropertiesAdminDB : SearchAdminDatabaseAction
{
	private static readonly Guid SharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	public override string Description => "Add search properties for modern SharePoint site pages.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(18482462u, string.Format(CultureInfo.InvariantCulture, "{0} on database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(SharePointPropertiesCategory, "ows_BannerImageUrl");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("PictureThumbnailURL");
	}
}
