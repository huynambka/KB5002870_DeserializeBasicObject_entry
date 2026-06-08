using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Internal.SitePages;

internal static class SitePageContentBuilder
{
	private const string CanvasContentFieldName = "CanvasContent1";

	private const string LayoutContentFieldName = "LayoutWebpartsContent";

	public static bool TryBuildSitePageContent(SPListItem listItem, out SitePageContent sitePageContent)
	{
		sitePageContent = null;
		bool result = false;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SitePageContentBuilder.TryBuildSitePageContent", TaggingUtilities.ReserveTag(20517719u), TaggingUtilities.ReserveTag(20517720u), TaggingUtilities.ReserveTag(20517721u));
		try
		{
			if (!IsSitePageContent(listItem))
			{
				ULS.SendTraceTag(20517722u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Skipping as item is not of supported type.");
				sPReliabilityMonitor.Success();
				return result;
			}
			sitePageContent = new SitePageContent();
			string empty = string.Empty;
			int num = 0;
			if (SPContext.Current != null && SPContext.Current.ListItem != null && SPContext.Current.ListItem["GUID"] != null && listItem["GUID"] != null && SPContext.Current.ListItem["GUID"] == listItem["GUID"])
			{
				num = SPContext.Current.ItemVersion;
			}
			if (num == 0)
			{
				if (listItem.Fields.ContainsField("LayoutWebpartsContent"))
				{
					string layoutWebpartsContent = SerializeCanvasContent(listItem["LayoutWebpartsContent"] as string);
					sitePageContent.LayoutWebpartsContent = layoutWebpartsContent;
				}
				empty = listItem["CanvasContent1"] as string;
			}
			else
			{
				if (listItem.Fields.ContainsField("LayoutWebpartsContent"))
				{
					string layoutWebpartsContent2 = SerializeCanvasContent(listItem.Versions.GetVersionFromID(num)["LayoutWebpartsContent"] as string);
					sitePageContent.LayoutWebpartsContent = layoutWebpartsContent2;
				}
				empty = listItem.Versions.GetVersionFromID(num)["CanvasContent1"] as string;
			}
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CanvasJsonTransport))
			{
				string canvasContent = SerializeCanvasContent(empty);
				sitePageContent.CanvasContent1 = canvasContent;
			}
			SitePageAlternativeUrlMap sitePageAlternativeUrlMap = new SitePageAlternativeUrlMap();
			sitePageAlternativeUrlMap.AddJson(sitePageContent.LayoutWebpartsContent);
			if (!string.IsNullOrWhiteSpace(sitePageContent.CanvasContent1))
			{
				sitePageAlternativeUrlMap.AddJson(sitePageContent.CanvasContent1);
			}
			else
			{
				sitePageAlternativeUrlMap.AddHtml(empty);
			}
			sitePageContent.AlternativeUrlMap = sitePageAlternativeUrlMap.Map;
			sPReliabilityMonitor.Success();
			result = true;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20517723u, ULSCat.msoulscat_WSS_General, ex, "SitePageContentBuilder.TryBuildSitePageContent failed to build site page content.");
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20517724u), ex);
		}
		return result;
	}

	private static bool IsSitePageContent(SPListItem listItem)
	{
		return listItem?.ContentTypeId.IsChildOf(SitePagesFeatureReceiver.SitePageContentTypeId) ?? false;
	}

	private static string SerializeCanvasContent(string canvasContent)
	{
		if (string.IsNullOrEmpty(canvasContent))
		{
			return string.Empty;
		}
		return ContentSerializer.ToJson(canvasContent);
	}
}
