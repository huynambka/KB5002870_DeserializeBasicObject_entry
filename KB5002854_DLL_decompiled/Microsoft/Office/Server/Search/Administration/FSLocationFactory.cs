using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Administration;

internal class FSLocationFactory
{
	internal static void CreateOBBFSLocationOnAllExtendedSearchServiceApplications()
	{
		foreach (SearchServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)SearchService.Service.SearchApplications)
		{
			if (!((SPPersistedObject)(object)item == (SPPersistedObject)null) && FSMasterJobDefinition.ISFastSearchServiceApplication(item))
			{
				CreateOBBFSSharePointLocation(item);
			}
		}
	}

	internal static void CreateOBBFSSharePointLocation(SearchServiceApplication searchApp)
	{
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			return;
		}
		try
		{
			LocationConfigurationCollection locationConfigurationCollection = null;
			locationConfigurationCollection = searchApp.GetLocationConfigurationsInternal(refreshCache: true);
			CreateLocalFSSharePointLocation(locationConfigurationCollection, ShouldLog: true, null, null);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1684811876u, ULSCat.msoulscat_SEARCH_Admin, ex);
		}
	}

	internal static void CreateLocalFSSharePointLocation(LocationConfigurationCollection LocationCollection, bool ShouldLog, SPLog Logger, SqlSession Session)
	{
		if (LocationCollection != null && LocationCollection.Contains("FASTSearch"))
		{
			if (ShouldLog && Logger != null)
			{
				Logger.Debug(string.Format(CultureInfo.InvariantCulture, "Location with internal name: {0} already exists. Skipping", new object[1] { "FASTSearch" }));
			}
			else if (ShouldLog)
			{
				ULS.SendTraceTag(1684811877u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Location with internal name: {0} already exists. Skipping", "FASTSearch");
			}
			return;
		}
		string displayName = StringResourceManager.GetString(LocStringId.FSLocalSearchIndex_DisplayName_Text);
		string adminDescription = StringResourceManager.GetString(LocStringId.FSLocalSearchIndex_Description_Text);
		string connectionUrlTemplate = "{searchTerms}";
		string moreLinkTemplate = "results.aspx?k={searchTerms}";
		Visualization summaryVisualization = new Visualization("summary", FSFederationUtility.SharePointSummaryXSL, FSFederationUtility.LocalSharepointColumns, FSFederationUtility.LocalSharepointSampleData);
		Visualization topAnswerVisualization = new Visualization("topanswer", FSFederationUtility.SharePointTopAnswerXSL, FSFederationUtility.LocalSharepointColumns, FSFederationUtility.LocalSharepointSampleData);
		Visualization fullVisualization = new Visualization("full", FSFederationUtility.SharePointFullXSL, "\r\n<Columns>\r\n  <Column Name=\"WorkId\"/>\r\n  <Column Name=\"Rank\"/>\r\n  <Column Name=\"Title\"/>\r\n  <Column Name=\"Author\"/>\r\n  <Column Name=\"Size\"/>\r\n  <Column Name=\"Path\"/>\r\n  <Column Name=\"Description\"/>\r\n  <Column Name=\"Write\"/>\r\n  <Column Name=\"SiteName\"/>\r\n  <Column Name=\"CollapsingStatus\"/>\r\n  <Column Name=\"HitHighlightedSummary\"/>\r\n  <Column Name=\"HitHighlightedProperties\"/>\r\n  <Column Name=\"ContentClass\"/>\r\n  <Column Name=\"IsDocument\"/>\r\n  <Column Name=\"PictureThumbnailURL\"/>\r\n  <Column Name=\"Url\"/>\r\n  <Column Name=\"ServerRedirectedUrl\"/>\r\n  <Column Name=\"FileExtension\"/>\r\n  <Column Name=\"SpSiteUrl\"/>\r\n  <Column Name=\"docvector\"/>\r\n  <Column Name=\"fcocount\"/>\r\n  <Column Name=\"fcoid\"/>  \r\n  <Column Name=\"PictureHeight\"/>\r\n  <Column Name=\"PictureWidth\"/>\r\n</Columns>\r\n", FSFederationUtility.LocalSharepointFullVisualizationSampleData);
		if (ShouldLog && Logger != null)
		{
			Logger.Debug(string.Format(CultureInfo.InvariantCulture, "Creating location with internal name: {0}", new object[1] { "FASTSearch" }));
		}
		else if (ShouldLog)
		{
			ULS.SendTraceTag(1684811878u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Creating location with internal name: {0}", "FASTSearch");
		}
		try
		{
			AddLocationConfiguration(LocationCollection, "FASTSearch", displayName, adminDescription, LocationType.FASTSearch, connectionUrlTemplate, moreLinkTemplate, summaryVisualization, fullVisualization, topAnswerVisualization, new AuthenticationInformation(FederationAuthType.LocalNTAuth), null, IsRestrictedLocation: false, null, null, IsPrefixPattern: false, null, null, null, new Version("1.0.0.0"), IsDeletable: false, Session);
			if (ShouldLog && Logger != null)
			{
				Logger.Debug(string.Format(CultureInfo.InvariantCulture, "Successfully created location with internal name: {0}", new object[1] { "FASTSearch" }));
			}
			else if (ShouldLog)
			{
				ULS.SendTraceTag(1684811879u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Successfully created location with internal name: {0}", "FASTSearch");
			}
		}
		catch (DuplicateLocationException)
		{
			if (ShouldLog && Logger != null)
			{
				Logger.Debug(string.Format(CultureInfo.InvariantCulture, "Location with internal name: {0} already exists. Skipping", new object[1] { "FASTSearch" }));
			}
			else if (ShouldLog)
			{
				ULS.SendTraceTag(1684811880u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Location with internal name: {0} already exists. Skipping", "FASTSearch");
			}
		}
		catch (Exception ex2)
		{
			if (ShouldLog && Logger != null)
			{
				Logger.Debug(string.Format(CultureInfo.InvariantCulture, "Error while creating location with internal name:{0}", new object[1] { "FASTSearch" }), ex2);
			}
			else if (ShouldLog)
			{
				ULS.SendExceptionTag(1684811881u, ULSCat.msoulscat_SEARCH_Admin, ex2, "Error while creating location with internal name:{0}", "FASTSearch");
			}
			throw;
		}
	}

	private static void AddLocationConfiguration(LocationConfigurationCollection LocationCollection, string InternalName, string DisplayName, string AdminDescription, LocationType Type, string ConnectionUrlTemplate, string MoreLinkTemplate, Visualization SummaryVisualization, Visualization FullVisualization, Visualization TopAnswerVisualization, AuthenticationInformation AuthenticationInfo, string QueryRestriction, bool IsRestrictedLocation, StringCollection AllowedSiteCollectionUrls, string KindsOfResults, bool IsPrefixPattern, string QueryReformatPattern, IList<CultureInfo> SupportedLanguages, string Author, Version Version, bool IsDeletable, SqlSession Session)
	{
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
		locationConfiguration.IsRestrictedLocation = IsRestrictedLocation;
		locationConfiguration.AllowedSiteCollectionUrls = AllowedSiteCollectionUrls;
		locationConfiguration.KindsOfResults = KindsOfResults;
		locationConfiguration.IsPrefixPattern = IsPrefixPattern;
		locationConfiguration.QueryReformatPattern = QueryReformatPattern;
		locationConfiguration.Languages = SupportedLanguages;
		locationConfiguration.Author = Author;
		locationConfiguration.Version = Version;
		locationConfiguration.SetIsDeletableInternal(IsDeletable);
		if (LocationCollection != null)
		{
			LocationCollection.Add(locationConfiguration);
			return;
		}
		if (Session == null)
		{
			throw new ArgumentOutOfRangeException("Session");
		}
		locationConfiguration.WriteToSQLForUpgrade(NewLocation: true, Session);
	}
}
