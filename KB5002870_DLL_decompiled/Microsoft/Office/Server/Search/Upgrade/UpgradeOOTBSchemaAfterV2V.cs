using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.59.0")]
internal class UpgradeOOTBSchemaAfterV2V : SearchAdminDatabaseAction
{
	public override string Description => "Updates the OOTB schema with the changes made after V2V upgrade";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455641u, string.Format(CultureInfo.InvariantCulture, "Updates the OOTB schema with the changes made after V2V upgrade in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		SchemaSqlScripts.RemoveVariantTypeColumn(((SPDatabaseAction)this).SqlSession);
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("body");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("DetectedLanguageRanking");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Contents");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("AnchorText");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Rank");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("clickdistance");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("InternalFileType");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("IsEmptyList");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("DetectedLanguage");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("SocialTag");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("PopularSocialTags");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("LevelsToTop");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WeightedMemberships");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("IsDefaultView");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("BasicScope");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("Duplicates");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("OWS_ItemURL");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("DiscoveredTime");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ContentModifiedTime");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("IsListItem");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("CombinedName");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("SpellingTerms");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("companies");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("DocumentSummary");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("DocumentSummarySize");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordCustomRefiner1");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordCustomRefiner2");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordCustomRefiner3");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordCustomRefiner4");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordCustomRefiner5");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordExactCustomRefiner");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordPartCustomRefiner1");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordPartCustomRefiner2");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordPartCustomRefiner3");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordPartCustomRefiner4");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordPartCustomRefiner5");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WordPartExactCustomRefiner");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ContentExcludeFromSummaries");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("StartDate");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("SiteClosed");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("SPContentType");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ProductCatalogGroupNumberOWSTEXT");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("IsContainer");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("UsageEventItemId");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("PublishingImage");
		oOTBSchemaDefinitionOSS.ReinstallManagedProperty("Site");
		oOTBSchemaDefinitionOSS.DeleteManagedProperty(508);
		oOTBSchemaDefinitionOSS.DeleteManagedProperty(521);
		oOTBSchemaDefinitionOSS.DeleteManagedProperty(523);
		oOTBSchemaDefinitionOSS.DeleteManagedProperty(2147418032);
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("B725F130-47EF-101A-A5F1-02608C9EEBAC"), "7");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_DocumentSetDescription");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_Body");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "TermTitle");
		oOTBSchemaDefinitionOSS.DeleteCrawledProperty(new Guid("00130329-0000-0130-C000-000000131346"), "ows_DMSCategory");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("Title");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("LastModifiedTime");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("ContentType");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("SPContentType");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("ProductCatalogGroupNumberOWSTEXT");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("IsContainer");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("UsageAnalyticsId");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("UsageEventItemId");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("Contents");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("Description");
	}
}
