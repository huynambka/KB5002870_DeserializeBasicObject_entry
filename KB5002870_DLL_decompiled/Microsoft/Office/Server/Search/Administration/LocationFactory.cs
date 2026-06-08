using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal class LocationFactory
{
	internal const string LiveInternalName = "InternetSearchResults";

	internal const string LiveSuggestionsInternalName = "InternetSearchSuggestions";

	internal const string LocalSharepointInternalName = "LocalSearchIndex";

	internal const string LocalPeopleInternalName = "LocalPeopleSearchIndex";

	internal const string FASTLocationInternalName = "FASTSearch";

	internal static void CreateOOBLocations(SearchServiceApplication searchApp)
	{
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("searchApp");
		}
		if (searchApp.LocationConfigurations.Count < 1)
		{
			LocationConfigurationCollection locationConfigurationsInternal = searchApp.GetLocationConfigurationsInternal(refreshCache: true);
			CreateLiveLocation(locationConfigurationsInternal);
			CreateLiveSuggestionsLocation(locationConfigurationsInternal);
			CreateLocalSharepointLocation(locationConfigurationsInternal);
			CreateLocalPeopleLocation(locationConfigurationsInternal);
			CreateLocalFSSharePointLocation(locationConfigurationsInternal);
		}
	}

	internal static void CreateLiveSuggestionsLocation(LocationConfigurationCollection LocationCollection)
	{
		string displayName = StringResourceManager.GetString(LocStringId.LiveSuggestionsLocation_DisplayName_Text);
		string adminDescription = StringResourceManager.GetString(LocStringId.LiveSuggestionsLocation_Description_Text);
		string text = StringResourceManager.GetString(LocStringId.LiveSuggestionsLocation_RSS_Url);
		Visualization summaryVisualization = new Visualization("summary", FederationUtility.LiveSuggestionsSearchSummaryXsl, "\r\n    <Columns>\r\n        <Column Name=\"title\"/>\r\n        <Column Name=\"link\"/>\r\n        <Column Name=\"description\"/>\r\n    </Columns>\r\n", FederationUtility.OpenSearchSampleData);
		Visualization topAnswerVisualization = new Visualization("topanswer", FederationUtility.LiveSuggestionsSearchTopAnswerXsl, "\r\n    <Columns>\r\n        <Column Name=\"title\"/>\r\n        <Column Name=\"link\"/>\r\n        <Column Name=\"description\"/>\r\n    </Columns>\r\n", FederationUtility.OpenSearchSampleData);
		ULS.SendTraceTag(1684826680u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Creating location with internal name: {0}", "InternetSearchSuggestions");
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(1684826681u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "No connection url available for location with internal name: {0}. Skipping", "InternetSearchSuggestions");
			return;
		}
		text = text.Replace("&#47;", "/").Replace("&amp;", "&");
		if (LocationCollection != null && LocationCollection.Contains("InternetSearchSuggestions"))
		{
			ULS.SendTraceTag(1684826928u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Location with internal name: {0} already exists. Skipping", "InternetSearchSuggestions");
			return;
		}
		try
		{
			AddOOBLocationConfiguration(LocationCollection, "InternetSearchSuggestions", displayName, adminDescription, LocationType.OpenSearch, text, string.Empty, summaryVisualization, null, topAnswerVisualization, new AuthenticationInformation(FederationAuthType.Anonymous), IsDeletable: true, null);
			ULS.SendTraceTag(1684826929u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Successfully created location with internal name: {0}", "InternetSearchSuggestions");
		}
		catch (DuplicateLocationException)
		{
			ULS.SendTraceTag(1684826930u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Location with internal name: {0} already exists. Skipping", "InternetSearchSuggestions");
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(1684826931u, ULSCat.msoulscat_SEARCH_Admin, ex2, "Error while creating location with internal name:{0}", "InternetSearchSuggestions");
			throw;
		}
	}

	internal static void CreateLiveLocation(LocationConfigurationCollection LocationCollection)
	{
		string displayName = StringResourceManager.GetString(LocStringId.LiveLocation_DisplayName_Text);
		string adminDescription = StringResourceManager.GetString(LocStringId.LiveLocation_Description_Text);
		string connectionUrlTemplate = StringResourceManager.GetString(LocStringId.LiveLocation_RSS_Url);
		string moreLinkTemplate = StringResourceManager.GetString(LocStringId.LiveLocation_MoreLink_Url);
		Visualization summaryVisualization = new Visualization("summary", FederationUtility.LiveSearchSummaryXsl, "\r\n    <Columns>\r\n        <Column Name=\"title\"/>\r\n        <Column Name=\"link\"/>\r\n        <Column Name=\"description\"/>\r\n    </Columns>\r\n", FederationUtility.OpenSearchSampleData);
		Visualization topAnswerVisualization = new Visualization("topanswer", FederationUtility.LiveSearchTopAnswerXsl, "\r\n    <Columns>\r\n        <Column Name=\"title\"/>\r\n        <Column Name=\"link\"/>\r\n        <Column Name=\"description\"/>\r\n    </Columns>\r\n", FederationUtility.OpenSearchSampleData);
		Visualization fullVisualization = new Visualization("full", FederationUtility.OpenSearchFullXsl, "\r\n    <Columns>\r\n        <Column Name=\"title\"/>\r\n        <Column Name=\"link\"/>\r\n        <Column Name=\"description\"/>\r\n    </Columns>\r\n", FederationUtility.OpenSearchSampleData);
		ULS.SendTraceTag(1684826932u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Creating location with internal name: {0}", "InternetSearchResults");
		if (LocationCollection != null && LocationCollection.Contains("InternetSearchResults"))
		{
			ULS.SendTraceTag(1684826933u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Location with internal name: {0} already exists. Skipping", "InternetSearchResults");
			return;
		}
		try
		{
			AddOOBLocationConfiguration(LocationCollection, "InternetSearchResults", displayName, adminDescription, LocationType.OpenSearch, connectionUrlTemplate, moreLinkTemplate, summaryVisualization, fullVisualization, topAnswerVisualization, new AuthenticationInformation(FederationAuthType.Anonymous), IsDeletable: true, null);
			ULS.SendTraceTag(1684826934u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Successfully created location with internal name: {0}", "InternetSearchResults");
		}
		catch (DuplicateLocationException)
		{
			ULS.SendTraceTag(1684826935u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Location with internal name: {0} already exists. Skipping", "InternetSearchResults");
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(1684826936u, ULSCat.msoulscat_SEARCH_Admin, ex2, "Error while creating location with internal name:{0}", "InternetSearchResults");
			throw;
		}
	}

	private static void CreateLocalSharepointLocation(LocationConfigurationCollection LocationCollection)
	{
		string displayName = StringResourceManager.GetString(LocStringId.LocalSearchIndex_DisplayName_Text);
		string adminDescription = StringResourceManager.GetString(LocStringId.LocalSearchIndex_Description_Text);
		string connectionUrlTemplate = "{searchTerms}";
		string moreLinkTemplate = "results.aspx?k={searchTerms}";
		Visualization summaryVisualization = new Visualization("summary", FederationUtility.SharePointSummaryXSL, "\r\n    <Columns>\r\n        <Column Name=\"title\"/>        \r\n        <Column Name=\"hithighlightedsummary\"/>\r\n        <Column Name=\"hithighlightedproperties\"/>\r\n        <Column Name=\"path\"/>\r\n        <Column Name=\"description\"/>\r\n        <Column Name=\"contentclass\"/>\r\n    </Columns>\r\n", FederationUtility.LocalSharepointSampleData);
		Visualization topAnswerVisualization = new Visualization("topanswer", FederationUtility.SharePointTopAnswerXSL, "\r\n    <Columns>\r\n        <Column Name=\"title\"/>        \r\n        <Column Name=\"hithighlightedsummary\"/>\r\n        <Column Name=\"hithighlightedproperties\"/>\r\n        <Column Name=\"path\"/>\r\n        <Column Name=\"description\"/>\r\n        <Column Name=\"contentclass\"/>\r\n    </Columns>\r\n", FederationUtility.LocalSharepointSampleData);
		Visualization fullVisualization = new Visualization("full", FederationUtility.SharePointFullXSL, "\r\n<Columns>\r\n  <Column Name=\"WorkId\"/>\r\n  <Column Name=\"Rank\"/>\r\n  <Column Name=\"Title\"/>\r\n  <Column Name=\"Author\"/>\r\n  <Column Name=\"Size\"/>\r\n  <Column Name=\"Path\"/>\r\n  <Column Name=\"Description\"/>\r\n  <Column Name=\"Write\"/>\r\n  <Column Name=\"sitename\"/>\r\n  <Column Name=\"CollapsingStatus\"/>\r\n  <Column Name=\"HitHighlightedSummary\"/>\r\n  <Column Name=\"HitHighlightedProperties\"/>\r\n  <Column Name=\"contentclass\"/>\r\n  <Column Name=\"IsDocument\"/>\r\n  <Column Name=\"PictureThumbnailURL\"/>\r\n  <Column Name=\"PopularSocialTags\"/>\r\n  <Column Name=\"PictureWidth\"/>\r\n  <Column Name=\"PictureHeight\"/>\r\n  <Column Name=\"DatePictureTaken\"/>\r\n  <Column Name=\"ServerRedirectedURL\"/>\r\n  \r\n</Columns>\r\n", FederationUtility.LocalSharepointFullVisualizationSampleData);
		ULS.SendTraceTag(1684826937u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Creating location with internal name: {0}", "LocalSearchIndex");
		if (LocationCollection != null && LocationCollection.Contains("LocalSearchIndex"))
		{
			ULS.SendTraceTag(1684827184u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Location with internal name: {0} already exists. Skipping", "LocalSearchIndex");
			return;
		}
		try
		{
			AddOOBLocationConfiguration(LocationCollection, "LocalSearchIndex", displayName, adminDescription, LocationType.LocalSharepoint, connectionUrlTemplate, moreLinkTemplate, summaryVisualization, fullVisualization, topAnswerVisualization, new AuthenticationInformation(FederationAuthType.LocalNTAuth), IsDeletable: false, null);
			ULS.SendTraceTag(1684827185u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Successfully created location with internal name: {0}", "LocalSearchIndex");
		}
		catch (DuplicateLocationException)
		{
			ULS.SendTraceTag(1684827186u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Location with internal name: {0} already exists. Skipping", "InternetSearchResults");
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(1684827187u, ULSCat.msoulscat_SEARCH_Admin, ex2, "Error while creating location with internal name:{0}", "LocalSearchIndex");
			throw;
		}
	}

	internal static void CreateLocalPeopleLocation(LocationConfigurationCollection LocationCollection)
	{
		string displayName = StringResourceManager.GetString(LocStringId.LocalPeopleSearchIndex_DisplayName_Text);
		string adminDescription = StringResourceManager.GetString(LocStringId.LocalPeopleSearchIndex_Description_Text);
		string connectionUrlTemplate = "{searchTerms}";
		string moreLinkTemplate = "peopleresults.aspx?k={searchTerms}";
		Visualization summaryVisualization = new Visualization("summary", FederationUtility.SharePointPeopleSummaryXSL, "\r\n<Columns>\r\n  <Column Name=\"WorkId\"/>\r\n  <Column Name=\"UserProfile_GUID\"/>\r\n  <Column Name=\"AccountName\"/>\r\n  <Column Name=\"PreferredName\" HitHighLight=\"true\"/>\r\n  <Column Name=\"YomiDisplayName\" HitHighLight=\"true\"/>\r\n  <Column Name=\"JobTitle\" HitHighLight=\"true\"/>\r\n  <Column Name=\"Department\" HitHighLight=\"true\"/>\r\n  <Column Name=\"WorkPhone\" HitHighLight=\"true\"/>\r\n  <Column Name=\"OfficeNumber\" HitHighLight=\"true\"/>\r\n  <Column Name=\"PictureURL\"/>\r\n  <Column Name=\"HierarchyUrl\"/>\r\n  <Column Name=\"WorkEmail\" HitHighLight=\"true\"/>\r\n  <Column Name=\"Path\"/>\r\n  <Column Name=\"HitHighlightedSummary\"/>\r\n  <Column Name=\"HitHighlightedProperties\"/>\r\n  <Column Name=\"Responsibility\" HitHighLight=\"true\"/>\r\n  <Column Name=\"Skills\" HitHighLight=\"true\"/>\r\n  <Column Name=\"SipAddress\" HitHighLight=\"true\"/>\r\n  <Column Name=\"Schools\" HitHighLight=\"true\"/>\r\n  <Column Name=\"PastProjects\" HitHighLight=\"true\"/>\r\n  <Column Name=\"Interests\" HitHighLight=\"true\"/> \r\n  <Column Name=\"OrgNames\" HitHighLight=\"true\"/>\r\n  <Column Name=\"OrgUrls\"/>\r\n  <Column Name=\"OrgParentNames\" HitHighLight=\"true\"/>\r\n  <Column Name=\"OrgParentUrls\"/>\r\n  <Column Name=\"Memberships\" HitHighLight=\"true\"/>\r\n  <Column Name=\"AboutMe\" HitHighLight=\"true\"/>\r\n  <Column Name=\"BaseOfficeLocation\" HitHighLight=\"true\"/>\r\n  <Column Name=\"ServiceApplicationID\"/>\r\n  <Column Name=\"SocialDistance\"/>\r\n</Columns>\r\n", FederationUtility.LocalSharepointPeopleSampleData);
		Visualization topAnswerVisualization = new Visualization("topanswer", FederationUtility.SharePointPeopleTopAnswerXSL, "\r\n<Columns>\r\n  <Column Name=\"WorkId\"/>\r\n  <Column Name=\"UserProfile_GUID\"/>\r\n  <Column Name=\"AccountName\"/>\r\n  <Column Name=\"PreferredName\" HitHighLight=\"true\"/>\r\n  <Column Name=\"YomiDisplayName\" HitHighLight=\"true\"/>\r\n  <Column Name=\"JobTitle\" HitHighLight=\"true\"/>\r\n  <Column Name=\"Department\" HitHighLight=\"true\"/>\r\n  <Column Name=\"WorkPhone\" HitHighLight=\"true\"/>\r\n  <Column Name=\"OfficeNumber\" HitHighLight=\"true\"/>\r\n  <Column Name=\"PictureURL\"/>\r\n  <Column Name=\"HierarchyUrl\"/>\r\n  <Column Name=\"WorkEmail\" HitHighLight=\"true\"/>\r\n  <Column Name=\"Path\"/>\r\n  <Column Name=\"HitHighlightedSummary\"/>\r\n  <Column Name=\"HitHighlightedProperties\"/>\r\n  <Column Name=\"Responsibility\" HitHighLight=\"true\"/>\r\n  <Column Name=\"Skills\" HitHighLight=\"true\"/>\r\n  <Column Name=\"SipAddress\" HitHighLight=\"true\"/>\r\n  <Column Name=\"Schools\" HitHighLight=\"true\"/>\r\n  <Column Name=\"PastProjects\" HitHighLight=\"true\"/>\r\n  <Column Name=\"Interests\" HitHighLight=\"true\"/> \r\n  <Column Name=\"OrgNames\" HitHighLight=\"true\"/>\r\n  <Column Name=\"OrgUrls\"/>\r\n  <Column Name=\"OrgParentNames\" HitHighLight=\"true\"/>\r\n  <Column Name=\"OrgParentUrls\"/>\r\n  <Column Name=\"Memberships\" HitHighLight=\"true\"/>\r\n  <Column Name=\"AboutMe\" HitHighLight=\"true\"/>\r\n  <Column Name=\"BaseOfficeLocation\" HitHighLight=\"true\"/>\r\n  <Column Name=\"ServiceApplicationID\"/>\r\n  <Column Name=\"SocialDistance\"/>\r\n</Columns>\r\n", FederationUtility.LocalSharepointPeopleSampleData);
		Visualization fullVisualization = new Visualization("full", FederationUtility.SharePointPeopleCoreResultsXSL, "\r\n<Columns>\r\n  <Column Name=\"WorkId\"/>\r\n  <Column Name=\"UserProfile_GUID\"/>\r\n  <Column Name=\"AccountName\"/>\r\n  <Column Name=\"PreferredName\" HitHighLight=\"true\"/>\r\n  <Column Name=\"YomiDisplayName\" HitHighLight=\"true\"/>\r\n  <Column Name=\"JobTitle\" HitHighLight=\"true\"/>\r\n  <Column Name=\"Department\" HitHighLight=\"true\"/>\r\n  <Column Name=\"WorkPhone\" HitHighLight=\"true\"/>\r\n  <Column Name=\"OfficeNumber\" HitHighLight=\"true\"/>\r\n  <Column Name=\"PictureURL\"/>\r\n  <Column Name=\"HierarchyUrl\"/>\r\n  <Column Name=\"WorkEmail\" HitHighLight=\"true\"/>\r\n  <Column Name=\"Path\"/>\r\n  <Column Name=\"HitHighlightedSummary\"/>\r\n  <Column Name=\"HitHighlightedProperties\"/>\r\n  <Column Name=\"Responsibility\" HitHighLight=\"true\"/>\r\n  <Column Name=\"Skills\" HitHighLight=\"true\"/>\r\n  <Column Name=\"SipAddress\" HitHighLight=\"true\"/>\r\n  <Column Name=\"Schools\" HitHighLight=\"true\"/>\r\n  <Column Name=\"PastProjects\" HitHighLight=\"true\"/>\r\n  <Column Name=\"Interests\" HitHighLight=\"true\"/> \r\n  <Column Name=\"OrgNames\" HitHighLight=\"true\"/>\r\n  <Column Name=\"OrgUrls\"/>\r\n  <Column Name=\"OrgParentNames\" HitHighLight=\"true\"/>\r\n  <Column Name=\"OrgParentUrls\"/>\r\n  <Column Name=\"Memberships\" HitHighLight=\"true\"/>\r\n  <Column Name=\"AboutMe\" HitHighLight=\"true\"/>\r\n  <Column Name=\"BaseOfficeLocation\" HitHighLight=\"true\"/>\r\n  <Column Name=\"ServiceApplicationID\"/>\r\n  <Column Name=\"SocialDistance\"/>\r\n</Columns>\r\n", FederationUtility.LocalSharepointPeopleSampleData);
		ULS.SendTraceTag(1684827188u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Creating location with internal name: {0}", "LocalPeopleSearchIndex");
		if (LocationCollection != null && LocationCollection.Contains("LocalPeopleSearchIndex"))
		{
			ULS.SendTraceTag(1684827189u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Location with internal name: {0} already exists. Skipping", "LocalPeopleSearchIndex");
			return;
		}
		try
		{
			AddOOBLocationConfiguration(LocationCollection, "LocalPeopleSearchIndex", displayName, adminDescription, LocationType.LocalSharepoint, connectionUrlTemplate, moreLinkTemplate, summaryVisualization, fullVisualization, topAnswerVisualization, new AuthenticationInformation(FederationAuthType.LocalNTAuth), IsDeletable: false, "scope:\"" + StringResourceManager.GetString(LocStringId.PeopleSearch_Scope) + "\"");
			ULS.SendTraceTag(1684827190u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Successfully created location with internal name: {0}", "LocalPeopleSearchIndex");
		}
		catch (DuplicateLocationException)
		{
			ULS.SendTraceTag(1684827191u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Location with internal name: {0} already exists. Skipping", "LocalPeopleSearchIndex");
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(1684827192u, ULSCat.msoulscat_SEARCH_Admin, ex2, "Error while creating location with internal name:{0}", "LocalPeopleSearchIndex");
			throw;
		}
	}

	internal static void CreateLocalFSSharePointLocation(LocationConfigurationCollection LocationCollection)
	{
		if (LocationCollection != null && LocationCollection.Contains("FASTSearch"))
		{
			ULS.SendTraceTag(2187395u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Location with internal name: {0} already exists. Skipping", "FASTSearch");
			return;
		}
		string displayName = StringResourceManager.GetString(LocStringId.FSLocalSearchIndex_DisplayName_Text);
		string adminDescription = StringResourceManager.GetString(LocStringId.FSLocalSearchIndex_Description_Text);
		string connectionUrlTemplate = "{searchTerms}";
		string moreLinkTemplate = "results.aspx?k={searchTerms}";
		Visualization summaryVisualization = new Visualization("summary", FSFederationUtility.SharePointSummaryXSL, FSFederationUtility.LocalSharepointColumns, FSFederationUtility.LocalSharepointSampleData);
		Visualization topAnswerVisualization = new Visualization("topanswer", FSFederationUtility.SharePointTopAnswerXSL, FSFederationUtility.LocalSharepointColumns, FSFederationUtility.LocalSharepointSampleData);
		Visualization fullVisualization = new Visualization("full", FSFederationUtility.SharePointFullXSL, "\r\n<Columns>\r\n  <Column Name=\"WorkId\"/>\r\n  <Column Name=\"Rank\"/>\r\n  <Column Name=\"Title\"/>\r\n  <Column Name=\"Author\"/>\r\n  <Column Name=\"Size\"/>\r\n  <Column Name=\"Path\"/>\r\n  <Column Name=\"Description\"/>\r\n  <Column Name=\"Write\"/>\r\n  <Column Name=\"SiteName\"/>\r\n  <Column Name=\"CollapsingStatus\"/>\r\n  <Column Name=\"HitHighlightedSummary\"/>\r\n  <Column Name=\"HitHighlightedProperties\"/>\r\n  <Column Name=\"ContentClass\"/>\r\n  <Column Name=\"IsDocument\"/>\r\n  <Column Name=\"PictureThumbnailURL\"/>\r\n  <Column Name=\"Url\"/>\r\n  <Column Name=\"ServerRedirectedUrl\"/>\r\n  <Column Name=\"FileExtension\"/>\r\n  <Column Name=\"SpSiteUrl\"/>\r\n  <Column Name=\"docvector\"/>\r\n  <Column Name=\"fcocount\"/>\r\n  <Column Name=\"fcoid\"/>  \r\n  <Column Name=\"PictureHeight\"/>\r\n  <Column Name=\"PictureWidth\"/>\r\n</Columns>\r\n", FSFederationUtility.LocalSharepointFullVisualizationSampleData);
		ULS.SendTraceTag(2187396u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Creating location with internal name: {0}", "FASTSearch");
		try
		{
			AddOOBLocationConfiguration(LocationCollection, "FASTSearch", displayName, adminDescription, LocationType.FASTSearch, connectionUrlTemplate, moreLinkTemplate, summaryVisualization, fullVisualization, topAnswerVisualization, new AuthenticationInformation(FederationAuthType.LocalNTAuth), IsDeletable: false, null);
			ULS.SendTraceTag(2187397u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Successfully created location with internal name: {0}", "FASTSearch");
		}
		catch (DuplicateLocationException)
		{
			ULS.SendTraceTag(2187398u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Location with internal name: {0} already exists. Skipping", "FASTSearch");
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(2187399u, ULSCat.msoulscat_SEARCH_Admin, ex2, "Error while creating location with internal name:{0}", "FASTSearch");
			throw;
		}
	}

	private static void AddOOBLocationConfiguration(LocationConfigurationCollection LocationCollection, string InternalName, string DisplayName, string AdminDescription, LocationType Type, string ConnectionUrlTemplate, string MoreLinkTemplate, Visualization SummaryVisualization, Visualization FullVisualization, Visualization TopAnswerVisualization, AuthenticationInformation AuthenticationInfo, bool IsDeletable, string QueryRestriction)
	{
		if (LocationCollection == null)
		{
			throw new ArgumentNullException("LocationCollection");
		}
		LocationConfiguration locationConfiguration = new LocationConfiguration();
		locationConfiguration.InternalName = InternalName;
		locationConfiguration.Name = DisplayName;
		if (!string.IsNullOrEmpty(AdminDescription))
		{
			locationConfiguration.AdminDescription = AdminDescription;
		}
		locationConfiguration.Type = Type;
		locationConfiguration.ConnectionUrlTemplate = ConnectionUrlTemplate;
		if (!string.IsNullOrEmpty(MoreLinkTemplate))
		{
			locationConfiguration.MoreLinkTemplate = MoreLinkTemplate;
		}
		else
		{
			locationConfiguration.MoreLinkTemplate = string.Empty;
		}
		if (FullVisualization != null)
		{
			locationConfiguration.FullVisualization = FullVisualization;
		}
		if (SummaryVisualization != null)
		{
			locationConfiguration.SummaryVisualization = SummaryVisualization;
		}
		if (TopAnswerVisualization != null)
		{
			locationConfiguration.TopAnswerVisualization = TopAnswerVisualization;
		}
		locationConfiguration.AuthInfo = AuthenticationInfo;
		locationConfiguration.QueryRestriction = QueryRestriction;
		locationConfiguration.IsRestrictedLocation = false;
		locationConfiguration.AllowedSiteCollectionUrls = null;
		locationConfiguration.KindsOfResults = null;
		locationConfiguration.IsPrefixPattern = false;
		locationConfiguration.QueryReformatPattern = null;
		locationConfiguration.Languages = null;
		locationConfiguration.Author = null;
		locationConfiguration.Version = new Version("1.0.0.0");
		locationConfiguration.SetIsDeletableInternal(IsDeletable);
		LocationCollection.AddInternal(locationConfiguration);
	}
}
