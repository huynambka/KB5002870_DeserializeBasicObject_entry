using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.29.0")]
internal class AddVideoProcessingStatusProperty : SearchAdminDatabaseAction
{
	private const string ManagedPropertyName = "VideoProcessingStatus";

	private const string CrawledPropertyName = "ows_VideoProcessingStatus";

	private static Guid SharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	public override string Description => string.Format(CultureInfo.InvariantCulture, "Update the OOTB schema to add the managed property '{0}'.", new object[1] { "VideoProcessingStatus" });

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(5252489u, string.Format(CultureInfo.InvariantCulture, "Insert managed property '{0}' in database '{1}'.", new object[2]
		{
			"VideoProcessingStatus",
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("VideoProcessingStatus");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(SharePointPropertiesCategory, "ows_VideoProcessingStatus");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("VideoProcessingStatus");
	}
}
