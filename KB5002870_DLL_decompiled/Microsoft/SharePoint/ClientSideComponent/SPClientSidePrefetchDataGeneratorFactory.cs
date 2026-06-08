using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.ClientSideComponent;

internal sealed class SPClientSidePrefetchDataGeneratorFactory
{
	private const string CanvasContentFieldName = "CanvasContent1";

	private const string HomepageUrl = "SitePages/Home.aspx";

	public static readonly string DefaultCanvasContentVersionKey = "DefaultCanvasContentVersion";

	public static readonly string TeamSiteHomepageV2ContentVersion = "2.0";

	public static readonly string TeamSiteHomepageV2_1ContentVersion = "2.1";

	public static readonly Guid TeamsiteHomePageV2KillSwitch = new Guid("{CC5294D1-2551-4503-921B-7CF6845C9BE2}");

	private static readonly Guid TeamsiteHomePagePreloadSiteActivityKillSwitch = new Guid("{730D3D06-0586-4565-9F06-7CEE1407AAE6}");

	private static Dictionary<string, SPClientSidePrefetchDataGenerator> SupportedPrefetchDataGenerators = new Dictionary<string, SPClientSidePrefetchDataGenerator>
	{
		{
			SPClientSideNewsreelPrefetchDataGenerator.OldManifestAlias,
			new SPClientSideNewsreelPrefetchDataGenerator()
		},
		{
			SPClientSideNewsPrefetchDataGenerator.ManifestAlias,
			new SPClientSideNewsPrefetchDataGenerator()
		}
	};

	private static readonly Guid defaultDesignPackageId = new Guid("00000000-0000-0000-0000-000000000000");

	private static readonly Guid reportDesignPackageId = new Guid("96c933ac-3698-44c7-9f4a-5fd17d71af9e");

	private static readonly Guid portfolioDesignPackageId = new Guid("6142d2a0-63a5-4ba0-aede-d9fefca2c767");

	private static void GetPrefetchDataGeneratorsForTeamSiteHomePage(SPListItem currentListItem, IDictionary<string, SPClientSidePrefetchDataGenerator> prefetchDataGenerators)
	{
		ULS.SendTraceTag(23392666u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSidePrefetchDatatGeneratorFactory::GetPrefetchDataGeneratorsForTeamSiteHomePage : Adding default prefetch data generators for Team site home page.");
		prefetchDataGenerators.Add(SPClientSideNewsPrefetchDataGenerator.ManifestAlias, new SPClientSideNewsPrefetchDataGenerator());
		if (!SPKillSwitch.IsActivated(TeamsiteHomePagePreloadSiteActivityKillSwitch, "02/06/2018", "Preload site activity for Team site HomePage"))
		{
			prefetchDataGenerators.Add(SPClientSideSiteActivityPrefetchDataGenerator.ManifestAlias, new SPClientSideSiteActivityPrefetchDataGenerator());
		}
		if (!SPKillSwitch.IsActivated(TeamsiteHomePageV2KillSwitch, "02/06/2018", "Preload strategy for HomePageV2 experiment"))
		{
			string value = currentListItem.Properties[DefaultCanvasContentVersionKey] as string;
			if (TeamSiteHomepageV2ContentVersion.Equals(value, StringComparison.OrdinalIgnoreCase) || TeamSiteHomepageV2_1ContentVersion.Equals(value, StringComparison.OrdinalIgnoreCase))
			{
				prefetchDataGenerators.Add(SPClientSideQuickLinksPrefetchDataGenerator.ManifestAlias, new SPClientSideQuickLinksPrefetchDataGenerator());
				prefetchDataGenerators.Add(SPClientListWebPartPrefetchDataGenerator.ManifestAlias, new SPClientListWebPartPrefetchDataGenerator());
			}
		}
	}

	private static void GetPrefetchDataGeneratorsForCommunicationHomePage(IDictionary<string, SPClientSidePrefetchDataGenerator> prefetchDataGenerators)
	{
		Guid designPackageId = SPContext.Current.Web.DesignPackageId;
		ULS.SendTraceTag(23392667u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSidePrefetchDatatGeneratorFactory::GetPrefetchDataGeneratorsForCommunicationHomePage : Adding default prefetch data generators for design package: {0}.", designPackageId);
		if (portfolioDesignPackageId.Equals(designPackageId))
		{
			prefetchDataGenerators.Add(SPPortfolioSitePrefetchGenerator.ManifestAlias, new SPPortfolioSitePrefetchGenerator());
		}
		else if (reportDesignPackageId.Equals(designPackageId) || defaultDesignPackageId.Equals(designPackageId))
		{
			prefetchDataGenerators.Add(SPReportSitePrefetchGenerator.ManifestAlias, new SPReportSitePrefetchGenerator());
			prefetchDataGenerators.Add(SPClientSideNewsPrefetchDataGenerator.ManifestAlias, new SPClientSideNewsPrefetchDataGenerator());
		}
	}

	private static bool IsDefaultHomePage(SPListItem listItem)
	{
		if (listItem != null && listItem.File != null)
		{
			return listItem.File.FullUrl.EndsWith("SitePages/Home.aspx", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal static bool IsModernTeamSiteHomePage(SPListItem listItem)
	{
		if (IsDefaultHomePage(listItem))
		{
			if (SPContext.Current.Web.WebTemplateId != 64)
			{
				return SPContext.Current.Web.WebTemplateConfiguration == "STS#3";
			}
			return true;
		}
		return false;
	}

	private static bool IsCommunicationHomePage(SPListItem listItem)
	{
		if (IsDefaultHomePage(listItem))
		{
			return SPContext.Current.Web.WebTemplateId == 68;
		}
		return false;
	}

	private static void GetPrefetchDataGeneratorsForDefaultContent(SPListItem currentListItem, IDictionary<string, SPClientSidePrefetchDataGenerator> prefetchDataGenerators)
	{
		if (IsModernTeamSiteHomePage(currentListItem))
		{
			GetPrefetchDataGeneratorsForTeamSiteHomePage(currentListItem, prefetchDataGenerators);
		}
		else if (IsCommunicationHomePage(currentListItem))
		{
			GetPrefetchDataGeneratorsForCommunicationHomePage(prefetchDataGenerators);
		}
	}

	internal static IList<SPClientSidePrefetchDataGenerator> GetPrefetchDataGenerators(SPListItem currentListItem, IDictionary<string, SPClientSideComponentManifest> webPartManifests)
	{
		Dictionary<string, SPClientSidePrefetchDataGenerator> dictionary = new Dictionary<string, SPClientSidePrefetchDataGenerator>();
		GetPrefetchDataGenerators(currentListItem, webPartManifests, dictionary);
		return dictionary.Values.ToList();
	}

	private static void GetPrefetchDataGenerators(SPListItem currentListItem, IDictionary<string, SPClientSideComponentManifest> webPartManifests, IDictionary<string, SPClientSidePrefetchDataGenerator> prefetchDataGenerators)
	{
		if (webPartManifests.Count != 0)
		{
			ULS.SendTraceTag(20531019u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSidePrefetchDatatGeneratorFactory::GetPrefecthDataGenerators : Adding prefetch data generators based on component manifests.");
			foreach (string key in SupportedPrefetchDataGenerators.Keys)
			{
				try
				{
					if (webPartManifests.ContainsKey(key) && !prefetchDataGenerators.ContainsKey(key))
					{
						prefetchDataGenerators.Add(key, SupportedPrefetchDataGenerators[key]);
					}
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(20531020u, ULSCat.msoulscat_WSS_General, ex, "SPClientSidePrefetchDatatGeneratorFactory::GetPrefecthDataGenerators : Exception occurred. Ex = " + ex.Message);
				}
			}
			if (currentListItem != null)
			{
				GetPrefetchDataGeneratorsForSitePage(currentListItem, prefetchDataGenerators);
			}
		}
		else if (currentListItem != null)
		{
			ULS.SendTraceTag(20531021u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSidePrefetchDatatGeneratorFactory::GetPrefecthDataGenerators : Adding prefetch data generators based on layout.");
			string value = currentListItem["CanvasContent1"] as string;
			if (string.IsNullOrWhiteSpace(value) && IsSitePage(currentListItem))
			{
				GetPrefetchDataGeneratorsForDefaultContent(currentListItem, prefetchDataGenerators);
			}
		}
		if (SPContext.Current != null && currentListItem != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexCommentsPrefetch))
		{
			GetPrefetchDataGeneratorsForComments(currentListItem, prefetchDataGenerators);
		}
	}

	private static void GetPrefetchDataGeneratorsForHomePage(IDictionary<string, SPClientSidePrefetchDataGenerator> prefetchDataGenerators)
	{
		ULS.SendTraceTag(20531022u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSidePrefetchDatatGeneratorFactory::GetPrefetchDataGeneratorsForHomePage : Adding default prefetch data generators.");
		prefetchDataGenerators.Add(SPClientSideNewsPrefetchDataGenerator.ManifestAlias, new SPClientSideNewsPrefetchDataGenerator());
	}

	private static void GetPrefetchDataGeneratorsForSitePage(SPListItem currentListItem, IDictionary<string, SPClientSidePrefetchDataGenerator> prefetchDataGenerators)
	{
		ULS.SendTraceTag(20832913u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSidePrefetchDatatGeneratorFactory::GetPrefetchDataGeneratorsForSitePage : Adding prefetch data generator for web part caching.");
		if (currentListItem != null)
		{
			prefetchDataGenerators.Add(SPClientSideWebPartCachePrefetchDataGenerator.ManifestAlias, new SPClientSideWebPartCachePrefetchDataGenerator(currentListItem));
		}
	}

	private static void GetPrefetchDataGeneratorsForComments(SPListItem currentListItem, IDictionary<string, SPClientSidePrefetchDataGenerator> prefetchDataGenerators)
	{
		ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042308u), ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSidePrefetchDatatGeneratorFactory::GetPrefetchDataGeneratorsForComments : Adding prefetch data generator for comments.");
		if (currentListItem != null)
		{
			prefetchDataGenerators.Add(SPClientSideCommentsPrefetchDataGenerator.ManifestAlias, new SPClientSideCommentsPrefetchDataGenerator(new CommentsDataProvider(currentListItem)));
		}
	}

	private static void GetPrefetchDataGeneratorsForMediaServiceOauthToken(IDictionary<string, SPClientSidePrefetchDataGenerator> prefetchDataGenerators)
	{
		ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042309u), ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSidePrefetchDatatGeneratorFactory::GetPrefetchDataGeneratorsForMediaServiceOauthToken : Adding prefetch data generator for media service oauth token.");
	}

	private static bool IsGroupHomePageUrl(SPListItem listItem)
	{
		if (listItem.File != null)
		{
			return listItem.File.FullUrl.EndsWith("SitePages/Home.aspx", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static bool IsSitePage(SPListItem listItem)
	{
		if (listItem.ContentTypeId.IsChildOf(SitePagesFeatureReceiver.SitePageContentTypeId))
		{
			return listItem.Fields.ContainsField("CanvasContent1");
		}
		return false;
	}
}
