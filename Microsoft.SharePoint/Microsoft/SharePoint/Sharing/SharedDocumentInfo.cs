using System;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.MicroService.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E42 RID: 7746
	[ClientCallableType(Name = "SharedDocumentInfo", ServerTypeId = "{69B0B2DD-3D9B-4657-A913-20B3FB8A33F2}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal sealed class SharedDocumentInfo
	{
		// Token: 0x060131BA RID: 78266 RVA: 0x0075C8BC File Offset: 0x0075AABC
		internal SharedDocumentInfo(SPListItem listItem)
		{
			if (listItem == null)
			{
				throw new ArgumentNullException("listItem");
			}
			SPList parentList = listItem.ParentList;
			SPWeb parentWeb = parentList.ParentWeb;
			SPSite site = parentWeb.Site;
			this.m_webUrl = parentWeb.Url;
			this.SiteId = site.SiteId;
			this.SiteUrl = site.Url;
			this.WebId = parentWeb.ID;
			this.ListId = parentList.ID;
			this.SetSharedDocumentInfoFromListItem(parentWeb, listItem);
		}

		// Token: 0x17005C34 RID: 23604
		// (get) Token: 0x060131BB RID: 78267 RVA: 0x0075C938 File Offset: 0x0075AB38
		private MediaTAUrlGenerator UrlGenerator
		{
			get
			{
				if (this.m_generator == null)
				{
					string leftPart = new Uri(this.m_webUrl).GetLeftPart(UriPartial.Authority);
					this.m_generator = new MediaTAUrlGenerator(this.WebId, this.SiteId, leftPart, this.ListId, this.UniqueId, this.Extension, SPFileLevel.Published, 1033U, true);
				}
				return this.m_generator;
			}
		}

		// Token: 0x17005C35 RID: 23605
		// (get) Token: 0x060131BC RID: 78268 RVA: 0x0075C996 File Offset: 0x0075AB96
		// (set) Token: 0x060131BD RID: 78269 RVA: 0x0075C99E File Offset: 0x0075AB9E
		[ClientCallable]
		public Principal Author { get; set; }

		// Token: 0x17005C36 RID: 23606
		// (get) Token: 0x060131BE RID: 78270 RVA: 0x0075C9A7 File Offset: 0x0075ABA7
		// (set) Token: 0x060131BF RID: 78271 RVA: 0x0075C9AF File Offset: 0x0075ABAF
		[ClientCallable]
		public SPContentTypeId ContentTypeId { get; set; }

		// Token: 0x17005C37 RID: 23607
		// (get) Token: 0x060131C0 RID: 78272 RVA: 0x0075C9B8 File Offset: 0x0075ABB8
		// (set) Token: 0x060131C1 RID: 78273 RVA: 0x0075C9C0 File Offset: 0x0075ABC0
		[ClientCallable]
		public Principal Editor { get; set; }

		// Token: 0x17005C38 RID: 23608
		// (get) Token: 0x060131C2 RID: 78274 RVA: 0x0075C9C9 File Offset: 0x0075ABC9
		// (set) Token: 0x060131C3 RID: 78275 RVA: 0x0075C9D1 File Offset: 0x0075ABD1
		[ClientCallable]
		public string Extension { get; set; }

		// Token: 0x17005C39 RID: 23609
		// (get) Token: 0x060131C4 RID: 78276 RVA: 0x0075C9DA File Offset: 0x0075ABDA
		// (set) Token: 0x060131C5 RID: 78277 RVA: 0x0075C9E2 File Offset: 0x0075ABE2
		[ClientCallable]
		public string FileLeafRef { get; set; }

		// Token: 0x17005C3A RID: 23610
		// (get) Token: 0x060131C6 RID: 78278 RVA: 0x0075C9EB File Offset: 0x0075ABEB
		// (set) Token: 0x060131C7 RID: 78279 RVA: 0x0075C9F3 File Offset: 0x0075ABF3
		[ClientCallable]
		public string FileRef { get; set; }

		// Token: 0x17005C3B RID: 23611
		// (get) Token: 0x060131C8 RID: 78280 RVA: 0x0075C9FC File Offset: 0x0075ABFC
		// (set) Token: 0x060131C9 RID: 78281 RVA: 0x0075CA04 File Offset: 0x0075AC04
		[ClientCallable]
		public bool IsContainer { get; set; }

		// Token: 0x17005C3C RID: 23612
		// (get) Token: 0x060131CA RID: 78282 RVA: 0x0075CA0D File Offset: 0x0075AC0D
		// (set) Token: 0x060131CB RID: 78283 RVA: 0x0075CA15 File Offset: 0x0075AC15
		[ClientCallable]
		public Guid ListId { get; set; }

		// Token: 0x17005C3D RID: 23613
		// (get) Token: 0x060131CC RID: 78284 RVA: 0x0075CA1E File Offset: 0x0075AC1E
		// (set) Token: 0x060131CD RID: 78285 RVA: 0x0075CA26 File Offset: 0x0075AC26
		[ClientCallable]
		public int ListItemId { get; set; }

		// Token: 0x17005C3E RID: 23614
		// (get) Token: 0x060131CE RID: 78286 RVA: 0x0075CA2F File Offset: 0x0075AC2F
		// (set) Token: 0x060131CF RID: 78287 RVA: 0x0075CA37 File Offset: 0x0075AC37
		[ClientCallable]
		public DateTime Modified { get; set; }

		// Token: 0x17005C3F RID: 23615
		// (get) Token: 0x060131D0 RID: 78288 RVA: 0x0075CA40 File Offset: 0x0075AC40
		// (set) Token: 0x060131D1 RID: 78289 RVA: 0x0075CA48 File Offset: 0x0075AC48
		[ClientCallable]
		public string ProgId { get; set; }

		// Token: 0x17005C40 RID: 23616
		// (get) Token: 0x060131D2 RID: 78290 RVA: 0x0075CA51 File Offset: 0x0075AC51
		// (set) Token: 0x060131D3 RID: 78291 RVA: 0x0075CA59 File Offset: 0x0075AC59
		[ClientCallable]
		public string ServerRedirectedUrl { get; set; }

		// Token: 0x17005C41 RID: 23617
		// (get) Token: 0x060131D4 RID: 78292 RVA: 0x0075CA62 File Offset: 0x0075AC62
		// (set) Token: 0x060131D5 RID: 78293 RVA: 0x0075CA6A File Offset: 0x0075AC6A
		[ClientCallable]
		public string ServerRedirectedEmbedUrl { get; set; }

		// Token: 0x17005C42 RID: 23618
		// (get) Token: 0x060131D6 RID: 78294 RVA: 0x0075CA73 File Offset: 0x0075AC73
		// (set) Token: 0x060131D7 RID: 78295 RVA: 0x0075CA7B File Offset: 0x0075AC7B
		[ClientCallable]
		public string ServerRedirectedPreviewUrl { get; set; }

		// Token: 0x17005C43 RID: 23619
		// (get) Token: 0x060131D8 RID: 78296 RVA: 0x0075CA84 File Offset: 0x0075AC84
		// (set) Token: 0x060131D9 RID: 78297 RVA: 0x0075CA8C File Offset: 0x0075AC8C
		[ClientCallable]
		public Guid SiteId { get; set; }

		// Token: 0x17005C44 RID: 23620
		// (get) Token: 0x060131DA RID: 78298 RVA: 0x0075CA95 File Offset: 0x0075AC95
		// (set) Token: 0x060131DB RID: 78299 RVA: 0x0075CA9D File Offset: 0x0075AC9D
		[ClientCallable]
		public string SiteUrl { get; set; }

		// Token: 0x17005C45 RID: 23621
		// (get) Token: 0x060131DC RID: 78300 RVA: 0x0075CAA6 File Offset: 0x0075ACA6
		// (set) Token: 0x060131DD RID: 78301 RVA: 0x0075CAAE File Offset: 0x0075ACAE
		[ClientCallable]
		public string Title { get; set; }

		// Token: 0x17005C46 RID: 23622
		// (get) Token: 0x060131DE RID: 78302 RVA: 0x0075CAB7 File Offset: 0x0075ACB7
		// (set) Token: 0x060131DF RID: 78303 RVA: 0x0075CABF File Offset: 0x0075ACBF
		[ClientCallable]
		public Guid UniqueId { get; set; }

		// Token: 0x17005C47 RID: 23623
		// (get) Token: 0x060131E0 RID: 78304 RVA: 0x0075CAC8 File Offset: 0x0075ACC8
		// (set) Token: 0x060131E1 RID: 78305 RVA: 0x0075CAD0 File Offset: 0x0075ACD0
		[ClientCallable]
		public string UrlPath { get; set; }

		// Token: 0x17005C48 RID: 23624
		// (get) Token: 0x060131E2 RID: 78306 RVA: 0x0075CAD9 File Offset: 0x0075ACD9
		// (set) Token: 0x060131E3 RID: 78307 RVA: 0x0075CAE1 File Offset: 0x0075ACE1
		[ClientCallable]
		public Guid WebId { get; set; }

		// Token: 0x17005C49 RID: 23625
		// (get) Token: 0x060131E4 RID: 78308 RVA: 0x0075CAEA File Offset: 0x0075ACEA
		// (set) Token: 0x060131E5 RID: 78309 RVA: 0x0075CAF2 File Offset: 0x0075ACF2
		[ClientCallable]
		public string LinkingUrl { get; set; }

		// Token: 0x17005C4A RID: 23626
		// (get) Token: 0x060131E6 RID: 78310 RVA: 0x0075CAFB File Offset: 0x0075ACFB
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		public string MediaBaseUrl
		{
			get
			{
				return MediaTAUrlGenerator.MediaBaseUrl;
			}
		}

		// Token: 0x17005C4B RID: 23627
		// (get) Token: 0x060131E7 RID: 78311 RVA: 0x0075CB02 File Offset: 0x0075AD02
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		public string SpResourceUrl
		{
			get
			{
				return this.UrlGenerator.SpResourceUrl;
			}
		}

		// Token: 0x17005C4C RID: 23628
		// (get) Token: 0x060131E8 RID: 78312 RVA: 0x0075CB0F File Offset: 0x0075AD0F
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		public string CallerStack
		{
			get
			{
				return this.UrlGenerator.CallerStack;
			}
		}

		// Token: 0x17005C4D RID: 23629
		// (get) Token: 0x060131E9 RID: 78313 RVA: 0x0075CB1C File Offset: 0x0075AD1C
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		public string ThumbnailUrl
		{
			get
			{
				return this.UrlGenerator.GenerateThumbnailUrl(true, null, null);
			}
		}

		// Token: 0x17005C4E RID: 23630
		// (get) Token: 0x060131EA RID: 78314 RVA: 0x0075CB47 File Offset: 0x0075AD47
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		public string VideoManifestUrl
		{
			get
			{
				return this.UrlGenerator.GenerateVideoManifestUrl(true, null, null);
			}
		}

		// Token: 0x17005C4F RID: 23631
		// (get) Token: 0x060131EB RID: 78315 RVA: 0x0075CB57 File Offset: 0x0075AD57
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		public string PdfConversionUrl
		{
			get
			{
				return this.UrlGenerator.GeneratePdfConversionUrl(true);
			}
		}

		// Token: 0x17005C50 RID: 23632
		// (get) Token: 0x060131EC RID: 78316 RVA: 0x0075CB65 File Offset: 0x0075AD65
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		public string OfficeBundleGetFragment
		{
			get
			{
				return this.UrlGenerator.GenerateOfficeBundleGetFragmentUrl(true);
			}
		}

		// Token: 0x17005C51 RID: 23633
		// (get) Token: 0x060131ED RID: 78317 RVA: 0x0075CB73 File Offset: 0x0075AD73
		[ClientCallableProperty(ExcludeFromDefaultRetrieve = true, IsBeta = true)]
		public string OfficeBundleGenerate
		{
			get
			{
				return this.UrlGenerator.GenerateOfficeBundleGenerateUrl(true);
			}
		}

		// Token: 0x060131EE RID: 78318 RVA: 0x0075CB84 File Offset: 0x0075AD84
		private void SetSharedDocumentInfoFromListItem(SPWeb web, SPListItem listItem)
		{
			if (web == null || listItem == null)
			{
				return;
			}
			this.ContentTypeId = (SPContentTypeId)listItem.GetValue("ContentTypeId", false);
			this.ListItemId = Convert.ToInt32(listItem.GetValue("ID", false));
			this.UniqueId = (Guid)listItem.GetValue("UniqueId", false);
			this.FileLeafRef = (string)listItem.GetValue("FileLeafRef", false);
			this.FileRef = (string)listItem.GetValue("FileRef", false);
			this.Extension = (string)listItem.GetValue("File_x0020_Type", false);
			this.ProgId = (string)listItem.GetValue("ProgId", false);
			string text = (string)listItem.GetValue("FSObjType", false);
			this.IsContainer = text != null && text == "1" && string.IsNullOrWhiteSpace(this.ProgId);
			this.UrlPath = (string)listItem.GetValue("ServerUrl", false);
			this.Title = (string)listItem.GetValue("Title", false);
			try
			{
				this.Modified = DateTime.Parse((string)listItem["Last_x0020_Modified"]);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22688596U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SharedDocumentInfo.SetSharedDocumentInfoFromListItem: Failed to get last modified date time for Site: {0}, Web: {1}, List: {2}, Document: {3}. Exception: {4}", new object[]
				{
					this.SiteId.ToString("D"),
					this.WebId.ToString("D"),
					this.ListId.ToString("D"),
					this.UniqueId.ToString("D"),
					ex.ToString()
				});
			}
			try
			{
				if (listItem["Author"] != null)
				{
					object obj = listItem["Author"];
					SPFieldUserValue spfieldUserValue = new SPFieldUserValue(web, (string)obj);
					this.Author = new Principal(spfieldUserValue.User);
				}
				if (listItem["Editor"] != null)
				{
					object obj2 = listItem["Editor"];
					SPFieldUserValue spfieldUserValue2 = new SPFieldUserValue(web, (string)obj2);
					this.Editor = new Principal(spfieldUserValue2.User);
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(22688597U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SharedDocumentInfo.SetSharedDocumentInfoFromListItem: Failed to get author and editor for Site: {0}, Web: {1}, List: {2}, Document: {3}. Exception: {4}", new object[]
				{
					this.SiteId.ToString("D"),
					this.WebId.ToString("D"),
					this.ListId.ToString("D"),
					this.UniqueId.ToString("D"),
					ex2.ToString()
				});
			}
			if (!string.IsNullOrEmpty(this.Extension) && string.IsNullOrWhiteSpace(this.ProgId))
			{
				this.ProgId = SPUtility.HtmlTransProgID(this.Extension);
			}
			this.ServerRedirectedUrl = listItem.ServerRedirectedUrl;
			this.ServerRedirectedEmbedUrl = listItem.ServerRedirectedEmbedUrl;
			this.ServerRedirectedPreviewUrl = listItem.ServerRedirectedPreviewUrl;
			this.LinkingUrl = listItem.LinkingUrl;
		}

		// Token: 0x0400C80B RID: 51211
		private MediaTAUrlGenerator m_generator;

		// Token: 0x0400C80C RID: 51212
		private string m_webUrl;
	}
}
