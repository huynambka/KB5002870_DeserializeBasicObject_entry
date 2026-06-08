using System;
using System.Collections.Generic;
using System.Linq;
using AngleSharp.Dom;
using AngleSharp.Dom.Html;
using AngleSharp.Parser.Html;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.Internal.SitePages;

public class SitePageAlternativeUrlMap
{
	private const string UserPhotoKey = "UserPhotoAspx";

	private const string MediaTAThumbnailUrlKey = "MediaTAThumbnailUrl";

	private const string MediaTAThumbnailPathTemplateKey = "MediaTAThumbnailPathUrl";

	private const string MediaTAThumbnailGuidTemplateKey = "MediaTAThumbnailGuidUrl";

	private const string GetPreviewPathTemplateKey = "GetPreviewPathUrl";

	private const string GetPreviewGuidTemplateKey = "GetPreviewGuidUrl";

	private Dictionary<string, string> alternativeUrlMap = new Dictionary<string, string>();

	private HtmlParser htmlParser = new HtmlParser();

	public Dictionary<string, string> Map => alternativeUrlMap;

	public SitePageAlternativeUrlMap()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		AddUserPhotoAlternativeUrl();
		AddMediaTATemplateUrl();
		AddImagePreviewUrlTemplates();
	}

	public void AddJson(string json)
	{
		if (string.IsNullOrWhiteSpace(json))
		{
			ULS.SendTraceTag(21518402u, ULSCat.msoulscat_WSS_CDN, ULSTraceLevel.Monitorable, "SitePageAlternativeUrlMap::AddJson - input is empty, skipping");
			return;
		}
		IEnumerable<string> enumerable = from s in ((JToken)JArray.Parse(json)).SelectTokens("$..htmlProperties")
			select (string)s;
		foreach (string item in enumerable)
		{
			AddHtml(item);
		}
	}

	public void AddHtml(string html)
	{
		IHtmlDocument val = htmlParser.Parse(html);
		IEnumerable<string> first = from m2 in (IEnumerable<IElement>)((IDocument)val).All
			where string.Compare(m2.TagName, "img", StringComparison.InvariantCultureIgnoreCase) == 0 && m2.HasAttribute("src")
			select m2.GetAttribute("src");
		IEnumerable<string> second = from m2 in (IEnumerable<IElement>)((IDocument)val).All
			where string.Compare(m2.TagName, "link", StringComparison.InvariantCultureIgnoreCase) == 0 && m2.HasAttribute("href")
			select m2.GetAttribute("href");
		foreach (string item in first.Concat(second))
		{
			AddUrl(item);
		}
	}

	internal void AddUrl(string encodedUrl, MediaServiceItemData mediaServiceItemData = null)
	{
	}

	private void AddUserPhotoAlternativeUrl()
	{
	}

	private void AddImagePreviewUrlTemplates()
	{
	}

	private void AddMediaTATemplateUrl()
	{
		VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.UseMediaThumbnailService);
	}
}
