using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x020010AE RID: 4270
	internal sealed class SPClientSidePrefetchDataGeneratorFactory
	{
		// Token: 0x0600AC34 RID: 44084 RVA: 0x004544A8 File Offset: 0x004526A8
		private static void GetPrefetchDataGeneratorsForTeamSiteHomePage(SPListItem currentListItem, IDictionary<string, SPClientSidePrefetchDataGenerator> prefetchDataGenerators)
		{
			ULS.SendTraceTag(23392666U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSidePrefetchDatatGeneratorFactory::GetPrefetchDataGeneratorsForTeamSiteHomePage : Adding default prefetch data generators for Team site home page.");
			prefetchDataGenerators.Add(SPClientSideNewsPrefetchDataGenerator.ManifestAlias, new SPClientSideNewsPrefetchDataGenerator());
			if (!SPKillSwitch.IsActivated(SPClientSidePrefetchDataGeneratorFactory.TeamsiteHomePagePreloadSiteActivityKillSwitch, "02/06/2018", "Preload site activity for Team site HomePage"))
			{
				prefetchDataGenerators.Add(SPClientSideSiteActivityPrefetchDataGenerator.ManifestAlias, new SPClientSideSiteActivityPrefetchDataGenerator());
			}
			if (!SPKillSwitch.IsActivated(SPClientSidePrefetchDataGeneratorFactory.TeamsiteHomePageV2KillSwitch, "02/06/2018", "Preload strategy for HomePageV2 experiment"))
			{
				string text = currentListItem.Properties[SPClientSidePrefetchDataGeneratorFactory.DefaultCanvasContentVersionKey] as string;
				if (SPClientSidePrefetchDataGeneratorFactory.TeamSiteHomepageV2ContentVersion.Equals(text, StringComparison.OrdinalIgnoreCase) || SPClientSidePrefetchDataGeneratorFactory.TeamSiteHomepageV2_1ContentVersion.Equals(text, StringComparison.OrdinalIgnoreCase))
				{
					prefetchDataGenerators.Add(SPClientSideQuickLinksPrefetchDataGenerator.ManifestAlias, new SPClientSideQuickLinksPrefetchDataGenerator());
					prefetchDataGenerators.Add(SPClientListWebPartPrefetchDataGenerator.ManifestAlias, new SPClientListWebPartPrefetchDataGenerator());
				}
			}
		}

		// Token: 0x0600AC35 RID: 44085 RVA: 0x0045456C File Offset: 0x0045276C
		private static void GetPrefetchDataGeneratorsForCommunicationHomePage(IDictionary<string, SPClientSidePrefetchDataGenerator> prefetchDataGenerators)
		{
			Guid designPackageId = SPContext.Current.Web.DesignPackageId;
			ULS.SendTraceTag(23392667U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSidePrefetchDatatGeneratorFactory::GetPrefetchDataGeneratorsForCommunicationHomePage : Adding default prefetch data generators for design package: {0}.", new object[] { designPackageId });
			if (SPClientSidePrefetchDataGeneratorFactory.portfolioDesignPackageId.Equals(designPackageId))
			{
				prefetchDataGenerators.Add(SPPortfolioSitePrefetchGenerator.ManifestAlias, new SPPortfolioSitePrefetchGenerator());
				return;
			}
			if (SPClientSidePrefetchDataGeneratorFactory.reportDesignPackageId.Equals(designPackageId) || SPClientSidePrefetchDataGeneratorFactory.defaultDesignPackageId.Equals(designPackageId))
			{
				prefetchDataGenerators.Add(SPReportSitePrefetchGenerator.ManifestAlias, new SPReportSitePrefetchGenerator());
				prefetchDataGenerators.Add(SPClientSideNewsPrefetchDataGenerator.ManifestAlias, new SPClientSideNewsPrefetchDataGenerator());
			}
		}

		// Token: 0x0600AC36 RID: 44086 RVA: 0x00454612 File Offset: 0x00452812
		private static bool IsDefaultHomePage(SPListItem listItem)
		{
			return listItem != null && listItem.File != null && listItem.File.FullUrl.EndsWith("SitePages/Home.aspx", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600AC37 RID: 44087 RVA: 0x00454637 File Offset: 0x00452837
		internal static bool IsModernTeamSiteHomePage(SPListItem listItem)
		{
			return SPClientSidePrefetchDataGeneratorFactory.IsDefaultHomePage(listItem) && (SPContext.Current.Web.WebTemplateId == 64 || SPContext.Current.Web.WebTemplateConfiguration == "STS#3");
		}

		// Token: 0x0600AC38 RID: 44088 RVA: 0x00454671 File Offset: 0x00452871
		private static bool IsCommunicationHomePage(SPListItem listItem)
		{
			return SPClientSidePrefetchDataGeneratorFactory.IsDefaultHomePage(listItem) && SPContext.Current.Web.WebTemplateId == 68;
		}

		// Token: 0x0600AC39 RID: 44089 RVA: 0x00454690 File Offset: 0x00452890
		private static void GetPrefetchDataGeneratorsForDefaultContent(SPListItem currentListItem, IDictionary<string, SPClientSidePrefetchDataGenerator> prefetchDataGenerators)
		{
			if (SPClientSidePrefetchDataGeneratorFactory.IsModernTeamSiteHomePage(currentListItem))
			{
				SPClientSidePrefetchDataGeneratorFactory.GetPrefetchDataGeneratorsForTeamSiteHomePage(currentListItem, prefetchDataGenerators);
				return;
			}
			if (SPClientSidePrefetchDataGeneratorFactory.IsCommunicationHomePage(currentListItem))
			{
				SPClientSidePrefetchDataGeneratorFactory.GetPrefetchDataGeneratorsForCommunicationHomePage(prefetchDataGenerators);
			}
		}

		// Token: 0x0600AC3A RID: 44090 RVA: 0x004546B0 File Offset: 0x004528B0
		internal static IList<SPClientSidePrefetchDataGenerator> GetPrefetchDataGenerators(SPListItem currentListItem, IDictionary<string, SPClientSideComponentManifest> webPartManifests)
		{
			Dictionary<string, SPClientSidePrefetchDataGenerator> dictionary = new Dictionary<string, SPClientSidePrefetchDataGenerator>();
			SPClientSidePrefetchDataGeneratorFactory.GetPrefetchDataGenerators(currentListItem, webPartManifests, dictionary);
			return dictionary.Values.ToList<SPClientSidePrefetchDataGenerator>();
		}

		// Token: 0x0600AC3B RID: 44091 RVA: 0x004546D8 File Offset: 0x004528D8
		private static void GetPrefetchDataGenerators(SPListItem currentListItem, IDictionary<string, SPClientSideComponentManifest> webPartManifests, IDictionary<string, SPClientSidePrefetchDataGenerator> prefetchDataGenerators)
		{
			if (webPartManifests.Count != 0)
			{
				ULS.SendTraceTag(20531019U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSidePrefetchDatatGeneratorFactory::GetPrefecthDataGenerators : Adding prefetch data generators based on component manifests.");
				foreach (string text in SPClientSidePrefetchDataGeneratorFactory.SupportedPrefetchDataGenerators.Keys)
				{
					try
					{
						if (webPartManifests.ContainsKey(text) && !prefetchDataGenerators.ContainsKey(text))
						{
							prefetchDataGenerators.Add(text, SPClientSidePrefetchDataGeneratorFactory.SupportedPrefetchDataGenerators[text]);
						}
					}
					catch (Exception ex)
					{
						ULS.SendExceptionTag(20531020U, ULSCat.msoulscat_WSS_General, ex, "SPClientSidePrefetchDatatGeneratorFactory::GetPrefecthDataGenerators : Exception occurred. Ex = " + ex.Message, new object[0]);
					}
				}
				if (currentListItem != null)
				{
					SPClientSidePrefetchDataGeneratorFactory.GetPrefetchDataGeneratorsForSitePage(currentListItem, prefetchDataGenerators);
				}
			}
			else if (currentListItem != null)
			{
				ULS.SendTraceTag(20531021U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSidePrefetchDatatGeneratorFactory::GetPrefecthDataGenerators : Adding prefetch data generators based on layout.");
				string text2 = currentListItem["CanvasContent1"] as string;
				if (string.IsNullOrWhiteSpace(text2) && SPClientSidePrefetchDataGeneratorFactory.IsSitePage(currentListItem))
				{
					SPClientSidePrefetchDataGeneratorFactory.GetPrefetchDataGeneratorsForDefaultContent(currentListItem, prefetchDataGenerators);
				}
			}
			if (SPContext.Current != null && currentListItem != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexCommentsPrefetch))
			{
				SPClientSidePrefetchDataGeneratorFactory.GetPrefetchDataGeneratorsForComments(currentListItem, prefetchDataGenerators);
			}
		}

		// Token: 0x0600AC3C RID: 44092 RVA: 0x00454814 File Offset: 0x00452A14
		private static void GetPrefetchDataGeneratorsForHomePage(IDictionary<string, SPClientSidePrefetchDataGenerator> prefetchDataGenerators)
		{
			ULS.SendTraceTag(20531022U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSidePrefetchDatatGeneratorFactory::GetPrefetchDataGeneratorsForHomePage : Adding default prefetch data generators.");
			prefetchDataGenerators.Add(SPClientSideNewsPrefetchDataGenerator.ManifestAlias, new SPClientSideNewsPrefetchDataGenerator());
		}

		// Token: 0x0600AC3D RID: 44093 RVA: 0x0045483C File Offset: 0x00452A3C
		private static void GetPrefetchDataGeneratorsForSitePage(SPListItem currentListItem, IDictionary<string, SPClientSidePrefetchDataGenerator> prefetchDataGenerators)
		{
			ULS.SendTraceTag(20832913U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSidePrefetchDatatGeneratorFactory::GetPrefetchDataGeneratorsForSitePage : Adding prefetch data generator for web part caching.");
			if (currentListItem != null)
			{
				prefetchDataGenerators.Add(SPClientSideWebPartCachePrefetchDataGenerator.ManifestAlias, new SPClientSideWebPartCachePrefetchDataGenerator(currentListItem));
			}
		}

		// Token: 0x0600AC3E RID: 44094 RVA: 0x00454868 File Offset: 0x00452A68
		private static void GetPrefetchDataGeneratorsForComments(SPListItem currentListItem, IDictionary<string, SPClientSidePrefetchDataGenerator> prefetchDataGenerators)
		{
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042308U), ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSidePrefetchDatatGeneratorFactory::GetPrefetchDataGeneratorsForComments : Adding prefetch data generator for comments.");
			if (currentListItem != null)
			{
				prefetchDataGenerators.Add(SPClientSideCommentsPrefetchDataGenerator.ManifestAlias, new SPClientSideCommentsPrefetchDataGenerator(new CommentsDataProvider(currentListItem)));
			}
		}

		// Token: 0x0600AC3F RID: 44095 RVA: 0x0045489E File Offset: 0x00452A9E
		private static void GetPrefetchDataGeneratorsForMediaServiceOauthToken(IDictionary<string, SPClientSidePrefetchDataGenerator> prefetchDataGenerators)
		{
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042309U), ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPClientSidePrefetchDatatGeneratorFactory::GetPrefetchDataGeneratorsForMediaServiceOauthToken : Adding prefetch data generator for media service oauth token.");
		}

		// Token: 0x0600AC40 RID: 44096 RVA: 0x004548BB File Offset: 0x00452ABB
		private static bool IsGroupHomePageUrl(SPListItem listItem)
		{
			return listItem.File != null && listItem.File.FullUrl.EndsWith("SitePages/Home.aspx", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600AC41 RID: 44097 RVA: 0x004548E0 File Offset: 0x00452AE0
		private static bool IsSitePage(SPListItem listItem)
		{
			return listItem.ContentTypeId.IsChildOf(SitePagesFeatureReceiver.SitePageContentTypeId) && listItem.Fields.ContainsField("CanvasContent1");
		}

		// Token: 0x040062D0 RID: 25296
		private const string CanvasContentFieldName = "CanvasContent1";

		// Token: 0x040062D1 RID: 25297
		private const string HomepageUrl = "SitePages/Home.aspx";

		// Token: 0x040062D2 RID: 25298
		public static readonly string DefaultCanvasContentVersionKey = "DefaultCanvasContentVersion";

		// Token: 0x040062D3 RID: 25299
		public static readonly string TeamSiteHomepageV2ContentVersion = "2.0";

		// Token: 0x040062D4 RID: 25300
		public static readonly string TeamSiteHomepageV2_1ContentVersion = "2.1";

		// Token: 0x040062D5 RID: 25301
		public static readonly Guid TeamsiteHomePageV2KillSwitch = new Guid("{CC5294D1-2551-4503-921B-7CF6845C9BE2}");

		// Token: 0x040062D6 RID: 25302
		private static readonly Guid TeamsiteHomePagePreloadSiteActivityKillSwitch = new Guid("{730D3D06-0586-4565-9F06-7CEE1407AAE6}");

		// Token: 0x040062D7 RID: 25303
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

		// Token: 0x040062D8 RID: 25304
		private static readonly Guid defaultDesignPackageId = new Guid("00000000-0000-0000-0000-000000000000");

		// Token: 0x040062D9 RID: 25305
		private static readonly Guid reportDesignPackageId = new Guid("96c933ac-3698-44c7-9f4a-5fd17d71af9e");

		// Token: 0x040062DA RID: 25306
		private static readonly Guid portfolioDesignPackageId = new Guid("6142d2a0-63a5-4ba0-aede-d9fefca2c767");
	}
}
