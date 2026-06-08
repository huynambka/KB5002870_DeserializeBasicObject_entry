using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Internal.SitePages
{
	// Token: 0x02001EEF RID: 7919
	internal static class SitePageContentBuilder
	{
		// Token: 0x06013A44 RID: 80452 RVA: 0x0079EAF4 File Offset: 0x0079CCF4
		public static bool TryBuildSitePageContent(SPListItem listItem, out SitePageContent sitePageContent)
		{
			sitePageContent = null;
			bool flag = false;
			bool flag2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SitePageContentBuilder.TryBuildSitePageContent", TaggingUtilities.ReserveTag(20517719U), TaggingUtilities.ReserveTag(20517720U), TaggingUtilities.ReserveTag(20517721U), SPLogType.Engagement, null))
			{
				try
				{
					if (!SitePageContentBuilder.IsSitePageContent(listItem))
					{
						ULS.SendTraceTag(20517722U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Skipping as item is not of supported type.");
						spreliabilityMonitor.Success(null);
						return flag;
					}
					sitePageContent = new SitePageContent();
					string text = string.Empty;
					int num = 0;
					if (SPContext.Current != null && SPContext.Current.ListItem != null && SPContext.Current.ListItem["GUID"] != null && listItem["GUID"] != null && SPContext.Current.ListItem["GUID"] == listItem["GUID"])
					{
						num = SPContext.Current.ItemVersion;
					}
					if (num == 0)
					{
						if (listItem.Fields.ContainsField("LayoutWebpartsContent"))
						{
							string text2 = SitePageContentBuilder.SerializeCanvasContent(listItem["LayoutWebpartsContent"] as string);
							sitePageContent.LayoutWebpartsContent = text2;
						}
						text = listItem["CanvasContent1"] as string;
					}
					else
					{
						if (listItem.Fields.ContainsField("LayoutWebpartsContent"))
						{
							string text3 = SitePageContentBuilder.SerializeCanvasContent(listItem.Versions.GetVersionFromID(num)["LayoutWebpartsContent"] as string);
							sitePageContent.LayoutWebpartsContent = text3;
						}
						text = listItem.Versions.GetVersionFromID(num)["CanvasContent1"] as string;
					}
					if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CanvasJsonTransport))
					{
						string text4 = SitePageContentBuilder.SerializeCanvasContent(text);
						sitePageContent.CanvasContent1 = text4;
					}
					SitePageAlternativeUrlMap sitePageAlternativeUrlMap = new SitePageAlternativeUrlMap();
					sitePageAlternativeUrlMap.AddJson(sitePageContent.LayoutWebpartsContent);
					if (!string.IsNullOrWhiteSpace(sitePageContent.CanvasContent1))
					{
						sitePageAlternativeUrlMap.AddJson(sitePageContent.CanvasContent1);
					}
					else
					{
						sitePageAlternativeUrlMap.AddHtml(text);
					}
					sitePageContent.AlternativeUrlMap = sitePageAlternativeUrlMap.Map;
					spreliabilityMonitor.Success(null);
					flag = true;
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(20517723U, ULSCat.msoulscat_WSS_General, ex, "SitePageContentBuilder.TryBuildSitePageContent failed to build site page content.", new object[0]);
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20517724U), ex, null);
				}
				flag2 = flag;
			}
			return flag2;
		}

		// Token: 0x06013A45 RID: 80453 RVA: 0x0079ED60 File Offset: 0x0079CF60
		private static bool IsSitePageContent(SPListItem listItem)
		{
			return listItem != null && listItem.ContentTypeId.IsChildOf(SitePagesFeatureReceiver.SitePageContentTypeId);
		}

		// Token: 0x06013A46 RID: 80454 RVA: 0x0079ED85 File Offset: 0x0079CF85
		private static string SerializeCanvasContent(string canvasContent)
		{
			if (string.IsNullOrEmpty(canvasContent))
			{
				return string.Empty;
			}
			return ContentSerializer.ToJson(canvasContent);
		}

		// Token: 0x0400CCBF RID: 52415
		private const string CanvasContentFieldName = "CanvasContent1";

		// Token: 0x0400CCC0 RID: 52416
		private const string LayoutContentFieldName = "LayoutWebpartsContent";
	}
}
