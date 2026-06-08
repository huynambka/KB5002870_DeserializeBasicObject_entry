using System;
using System.Globalization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.193.0")]
internal class AddCommonManagedProperties : SearchAdminDatabaseAction
{
	public override string Description => "Add common managed properties to the OOTB schema";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457677u, string.Format(CultureInfo.InvariantCulture, "Add common managed properties to the OOTB schema in the database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.RemoveCommonManagedProperties);
		using OOTBSchemaDefinitionOSS oOTBSchemaDefinitionOSS = new OOTBSchemaDefinitionOSS(((SPDatabaseAction)this).SqlSession);
		Guid propSet = Guid.Parse("ED280121-B677-4E2A-8FBC-0D9E2325B0A2");
		Guid propSet2 = Guid.Parse("FEA84DF6-A0FC-492C-9AA7-D28B8DCB08B3");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("AuthorOWSUSER");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(propSet, "ows_q_USER_Author");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("AuthorOWSUSER");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("BodyOWSMTXT");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(propSet2, "ows_r_MTXT_Body");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("BodyOWSMTXT");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("CreatedOWSDATE");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(propSet, "ows_q_DATE_Created");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("CreatedOWSDATE");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("EditorOWSUSER");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(propSet, "ows_q_USER_Editor");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("EditorOWSUSER");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ExpiresOWSDATE");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(propSet, "ows_q_DATE_Expires");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("ExpiresOWSDATE");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("ModifiedOWSDATE");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(propSet, "ows_q_DATE_Modified");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("ModifiedOWSDATE");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("PublishingContactOWSUSER");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(propSet, "ows_q_USER_PublishingContact");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("PublishingContactOWSUSER");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("PublishingIsFurlPageOWSBOOL");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(propSet, "ows_q_BOOL_PublishingIsFurlPage");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("PublishingIsFurlPageOWSBOOL");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("PublishingPageContentOWSHTML");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(propSet2, "ows_r_HTML_PublishingPageContent");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("PublishingPageContentOWSHTML");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("PublishingPageLayoutOWSURLH");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(propSet, "ows_q_URLH_PublishingPageLayout");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("PublishingPageLayoutOWSURLH");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("RobotsNoIndexOWSBOOL");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(propSet, "ows_q_BOOL_RobotsNoIndex");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("RobotsNoIndexOWSBOOL");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("SBWPageContent1OWSHTML");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(propSet2, "ows_r_HTML_SBWPageContent1");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("SBWPageContent1OWSHTML");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("SitemapChangeFrequencyOWSCHCS");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(propSet, "ows_q_CHCS_SitemapChangeFrequency");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("SitemapChangeFrequencyOWSCHCS");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("UIVersionStringOWSTEXT");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(propSet, "ows_q_TEXT__UIVersionString");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("UIVersionStringOWSTEXT");
		oOTBSchemaDefinitionOSS.UpgradeManagedProperty("WikiFieldOWSMTXT");
		oOTBSchemaDefinitionOSS.InsertCrawledProperty(propSet2, "ows_r_MTXT_WikiField");
		oOTBSchemaDefinitionOSS.UpgradeMappingsForManagedProperty("WikiFieldOWSMTXT");
	}
}
