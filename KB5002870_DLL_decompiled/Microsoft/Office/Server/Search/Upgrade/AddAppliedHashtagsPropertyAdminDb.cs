using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.101.0")]
internal class AddAppliedHashtagsPropertyAdminDb : SearchAdminDatabaseAction
{
	private const string CrawledPropertyName = "ows_AppliedHashtags";

	private static Guid SharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	public override string Description => "Updates the OOTB schema to add the AppliedHashtags crawl property.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(18960994u, string.Format(CultureInfo.InvariantCulture, "Insert crawled property '{0}'.", new object[1] { "ows_AppliedHashtags" }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		if (oOTBSchemaDefinitionOSS.OOTBCrawlPropertyExists(SharePointPropertiesCategory, "ows_AppliedHashtags"))
		{
			oOTBSchemaDefinitionOSS.InsertCrawledProperty(SharePointPropertiesCategory, "ows_AppliedHashtags");
		}
		else
		{
			((SPAction)this).Log.DebugTag(20709829u, string.Format(CultureInfo.InvariantCulture, "Managed and/or crawl properties do not exist in the OOTBSchema. Skip this upgrader."));
		}
	}
}
