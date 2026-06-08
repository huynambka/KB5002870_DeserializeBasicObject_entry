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

namespace Microsoft.SharePoint.Internal.SitePages
{
	// Token: 0x02001EF2 RID: 7922
	public class SitePageAlternativeUrlMap
	{
		// Token: 0x06013A4F RID: 80463 RVA: 0x0079EEB8 File Offset: 0x0079D0B8
		public SitePageAlternativeUrlMap()
		{
			this.AddUserPhotoAlternativeUrl();
			this.AddMediaTATemplateUrl();
			this.AddImagePreviewUrlTemplates();
		}

		// Token: 0x06013A50 RID: 80464 RVA: 0x0079EEF0 File Offset: 0x0079D0F0
		public void AddJson(string json)
		{
			if (string.IsNullOrWhiteSpace(json))
			{
				ULS.SendTraceTag(21518402U, ULSCat.msoulscat_WSS_CDN, ULSTraceLevel.Monitorable, "SitePageAlternativeUrlMap::AddJson - input is empty, skipping");
				return;
			}
			IEnumerable<string> enumerable = from s in JArray.Parse(json).SelectTokens("$..htmlProperties")
				select (string)s;
			foreach (string text in enumerable)
			{
				this.AddHtml(text);
			}
		}

		// Token: 0x06013A51 RID: 80465 RVA: 0x0079EFEC File Offset: 0x0079D1EC
		public void AddHtml(string html)
		{
			IHtmlDocument htmlDocument = this.htmlParser.Parse(html);
			IEnumerable<string> enumerable = from m in htmlDocument.All
				where string.Compare(m.TagName, "img", StringComparison.InvariantCultureIgnoreCase) == 0 && m.HasAttribute("src")
				select m into m2
				select m2.GetAttribute("src");
			IEnumerable<string> enumerable2 = from m in htmlDocument.All
				where string.Compare(m.TagName, "link", StringComparison.InvariantCultureIgnoreCase) == 0 && m.HasAttribute("href")
				select m into m2
				select m2.GetAttribute("href");
			foreach (string text in enumerable.Concat<string>(enumerable2))
			{
				this.AddUrl(text, null);
			}
		}

		// Token: 0x06013A52 RID: 80466 RVA: 0x0079F0E4 File Offset: 0x0079D2E4
		internal void AddUrl(string encodedUrl, MediaServiceItemData mediaServiceItemData = null)
		{
		}

		// Token: 0x06013A53 RID: 80467 RVA: 0x0079F0E6 File Offset: 0x0079D2E6
		private void AddUserPhotoAlternativeUrl()
		{
		}

		// Token: 0x06013A54 RID: 80468 RVA: 0x0079F0E8 File Offset: 0x0079D2E8
		private void AddImagePreviewUrlTemplates()
		{
		}

		// Token: 0x06013A55 RID: 80469 RVA: 0x0079F0EA File Offset: 0x0079D2EA
		private void AddMediaTATemplateUrl()
		{
			VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.UseMediaThumbnailService);
		}

		// Token: 0x17005F0C RID: 24332
		// (get) Token: 0x06013A56 RID: 80470 RVA: 0x0079F0F9 File Offset: 0x0079D2F9
		public Dictionary<string, string> Map
		{
			get
			{
				return this.alternativeUrlMap;
			}
		}

		// Token: 0x0400CCC4 RID: 52420
		private const string UserPhotoKey = "UserPhotoAspx";

		// Token: 0x0400CCC5 RID: 52421
		private const string MediaTAThumbnailUrlKey = "MediaTAThumbnailUrl";

		// Token: 0x0400CCC6 RID: 52422
		private const string MediaTAThumbnailPathTemplateKey = "MediaTAThumbnailPathUrl";

		// Token: 0x0400CCC7 RID: 52423
		private const string MediaTAThumbnailGuidTemplateKey = "MediaTAThumbnailGuidUrl";

		// Token: 0x0400CCC8 RID: 52424
		private const string GetPreviewPathTemplateKey = "GetPreviewPathUrl";

		// Token: 0x0400CCC9 RID: 52425
		private const string GetPreviewGuidTemplateKey = "GetPreviewGuidUrl";

		// Token: 0x0400CCCA RID: 52426
		private Dictionary<string, string> alternativeUrlMap = new Dictionary<string, string>();

		// Token: 0x0400CCCB RID: 52427
		private HtmlParser htmlParser = new HtmlParser();
	}
}
