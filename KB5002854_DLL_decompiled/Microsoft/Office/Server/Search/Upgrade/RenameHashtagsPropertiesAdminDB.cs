using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.114.0")]
internal class RenameHashtagsPropertiesAdminDB : SearchAdminDatabaseAction
{
	private readonly Guid sharePointPropertiesCategory = new Guid("00130329-0000-0130-C000-000000131346");

	public override string Description => "Rename hashtag related crawl and managed properties";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(20547780u, string.Format(CultureInfo.InvariantCulture, "Rename hashtag related crawl and managed properties in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.DeleteCrawledProperty(sharePointPropertiesCategory, "ows_HashTags");
		oOTBSchemaDefinitionOSS.DeleteCrawledProperty(sharePointPropertiesCategory, "ows_AppliedHashtags");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(sharePointPropertiesCategory, "ows__STS_x0020_Hashtags");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(sharePointPropertiesCategory, "ows__STS_x0020_AppliedHashtags");
		oOTBSchemaDefinitionOSS.ReinstallManagedProperty("STSHashtagsCollection");
	}
}
