using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MicroService.Internal
{
	// Token: 0x02001D10 RID: 7440
	internal class MediaTAUrlGenerator
	{
		// Token: 0x17005952 RID: 22866
		// (get) Token: 0x0601264C RID: 75340 RVA: 0x0070EFCA File Offset: 0x0070D1CA
		// (set) Token: 0x0601264D RID: 75341 RVA: 0x0070EFD2 File Offset: 0x0070D1D2
		internal SPWeb SpWeb { get; private set; }

		// Token: 0x17005953 RID: 22867
		// (get) Token: 0x0601264E RID: 75342 RVA: 0x0070EFDB File Offset: 0x0070D1DB
		// (set) Token: 0x0601264F RID: 75343 RVA: 0x0070EFE3 File Offset: 0x0070D1E3
		internal SPSite SpSite { get; private set; }

		// Token: 0x17005954 RID: 22868
		// (get) Token: 0x06012650 RID: 75344 RVA: 0x0070EFEC File Offset: 0x0070D1EC
		// (set) Token: 0x06012651 RID: 75345 RVA: 0x0070EFF4 File Offset: 0x0070D1F4
		internal SPListItem SpListItem { get; private set; }

		// Token: 0x17005955 RID: 22869
		// (get) Token: 0x06012652 RID: 75346 RVA: 0x0070EFFD File Offset: 0x0070D1FD
		// (set) Token: 0x06012653 RID: 75347 RVA: 0x0070F005 File Offset: 0x0070D205
		internal SPFileLevel SpListItemLevel { get; private set; }

		// Token: 0x17005956 RID: 22870
		// (get) Token: 0x06012654 RID: 75348 RVA: 0x0070F00E File Offset: 0x0070D20E
		// (set) Token: 0x06012655 RID: 75349 RVA: 0x0070F016 File Offset: 0x0070D216
		internal Guid SiteId { get; private set; }

		// Token: 0x17005957 RID: 22871
		// (get) Token: 0x06012656 RID: 75350 RVA: 0x0070F01F File Offset: 0x0070D21F
		// (set) Token: 0x06012657 RID: 75351 RVA: 0x0070F027 File Offset: 0x0070D227
		internal Guid WebId { get; private set; }

		// Token: 0x17005958 RID: 22872
		// (get) Token: 0x06012658 RID: 75352 RVA: 0x0070F030 File Offset: 0x0070D230
		// (set) Token: 0x06012659 RID: 75353 RVA: 0x0070F038 File Offset: 0x0070D238
		internal string SpServerHostUrl { get; private set; }

		// Token: 0x17005959 RID: 22873
		// (get) Token: 0x0601265A RID: 75354 RVA: 0x0070F041 File Offset: 0x0070D241
		// (set) Token: 0x0601265B RID: 75355 RVA: 0x0070F049 File Offset: 0x0070D249
		internal Guid ListId { get; private set; }

		// Token: 0x1700595A RID: 22874
		// (get) Token: 0x0601265C RID: 75356 RVA: 0x0070F052 File Offset: 0x0070D252
		// (set) Token: 0x0601265D RID: 75357 RVA: 0x0070F05A File Offset: 0x0070D25A
		internal Guid UniqueId { get; private set; }

		// Token: 0x1700595B RID: 22875
		// (get) Token: 0x0601265E RID: 75358 RVA: 0x0070F063 File Offset: 0x0070D263
		// (set) Token: 0x0601265F RID: 75359 RVA: 0x0070F06B File Offset: 0x0070D26B
		internal string FileType { get; private set; }

		// Token: 0x1700595C RID: 22876
		// (get) Token: 0x06012660 RID: 75360 RVA: 0x0070F074 File Offset: 0x0070D274
		// (set) Token: 0x06012661 RID: 75361 RVA: 0x0070F07C File Offset: 0x0070D27C
		internal uint Language { get; private set; }

		// Token: 0x06012662 RID: 75362 RVA: 0x0070F088 File Offset: 0x0070D288
		public MediaTAUrlGenerator(SPWeb spWeb, SPListItem spListItem, Guid uniqueId, string fileType, SPFileLevel itemLevel = SPFileLevel.Published)
		{
			if (spWeb == null)
			{
				throw new ArgumentNullException("spWeb");
			}
			if (spWeb.Site == null)
			{
				throw new ArgumentNullException("spWeb.Site");
			}
			if (spListItem == null)
			{
				throw new ArgumentNullException("spListItem");
			}
			if (spListItem.ParentList == null)
			{
				throw new ArgumentNullException("spListItem.ParentList");
			}
			this.SpWeb = spWeb;
			this.SpSite = spWeb.Site;
			this.SpListItem = spListItem;
			this.Initialize(spWeb.ID, spWeb.Site.ID, spWeb.Site.ServerUrl, spListItem.ParentList.ID, uniqueId, fileType, itemLevel, spWeb.Language, true);
		}

		// Token: 0x06012663 RID: 75363 RVA: 0x0070F130 File Offset: 0x0070D330
		public MediaTAUrlGenerator(SPWeb spWeb, string spServerHostUrl, Guid listId, Guid uniqueId, string fileType, SPFileLevel itemLevel = SPFileLevel.Published)
			: this(spWeb, spServerHostUrl, listId, uniqueId, fileType, itemLevel, false, string.Empty)
		{
		}

		// Token: 0x06012664 RID: 75364 RVA: 0x0070F154 File Offset: 0x0070D354
		public MediaTAUrlGenerator(SPWeb spWeb, string spServerHostUrl, Guid listId, Guid uniqueId, string fileType, SPFileLevel itemLevel, bool shouldPrefetchAndCacheSSR)
		{
			if (spWeb == null)
			{
				throw new ArgumentNullException("spWeb");
			}
			if (spWeb.Site == null)
			{
				throw new ArgumentNullException("spWeb.Site");
			}
			this.SpWeb = spWeb;
			this.SpSite = spWeb.Site;
			this.Initialize(spWeb.ID, spWeb.Site.ID, spServerHostUrl, listId, uniqueId, fileType, itemLevel, spWeb.Language, true, shouldPrefetchAndCacheSSR, string.Empty);
		}

		// Token: 0x06012665 RID: 75365 RVA: 0x0070F1C8 File Offset: 0x0070D3C8
		public MediaTAUrlGenerator(SPWeb spWeb, string spServerHostUrl, Guid listId, Guid uniqueId, string fileType, SPFileLevel itemLevel, bool shouldPrefetchAndCacheSSR, string prefetchAndCacheSSRCorrelationId)
		{
			if (spWeb == null)
			{
				throw new ArgumentNullException("spWeb");
			}
			if (spWeb.Site == null)
			{
				throw new ArgumentNullException("spWeb.Site");
			}
			this.SpWeb = spWeb;
			this.SpSite = spWeb.Site;
			this.Initialize(spWeb.ID, spWeb.Site.ID, spServerHostUrl, listId, uniqueId, fileType, itemLevel, spWeb.Language, true, shouldPrefetchAndCacheSSR, prefetchAndCacheSSRCorrelationId);
		}

		// Token: 0x06012666 RID: 75366 RVA: 0x0070F23C File Offset: 0x0070D43C
		public MediaTAUrlGenerator(Guid webId, Guid siteId, string spServerHostUrl, Guid listId, Guid uniqueId, string fileType, uint lcid, bool hasProofToken)
			: this(webId, siteId, spServerHostUrl, listId, uniqueId, fileType, SPFileLevel.Published, lcid, hasProofToken)
		{
		}

		// Token: 0x06012667 RID: 75367 RVA: 0x0070F260 File Offset: 0x0070D460
		public MediaTAUrlGenerator(Guid webId, Guid siteId, string spServerHostUrl, Guid listId, Guid uniqueId, string fileType, SPFileLevel itemLevel = SPFileLevel.Published, uint lcid = 1033U, bool hasProofToken = true)
		{
			if (string.IsNullOrEmpty(spServerHostUrl))
			{
				throw new ArgumentNullException("spServerHostUrl");
			}
			this.Initialize(webId, siteId, spServerHostUrl, listId, uniqueId, fileType, itemLevel, lcid, hasProofToken);
		}

		// Token: 0x06012668 RID: 75368 RVA: 0x0070F29C File Offset: 0x0070D49C
		private void Initialize(Guid webId, Guid siteId, string serverHostUrl, Guid listId, Guid itemUniqueId, string fileType, SPFileLevel itemLevel, uint lcid, bool hasProofToken)
		{
			this.Initialize(webId, siteId, serverHostUrl, listId, itemUniqueId, fileType, itemLevel, lcid, hasProofToken, false, string.Empty);
		}

		// Token: 0x06012669 RID: 75369 RVA: 0x0070F2C4 File Offset: 0x0070D4C4
		private void Initialize(Guid webId, Guid siteId, string serverHostUrl, Guid listId, Guid itemUniqueId, string fileType, SPFileLevel itemLevel, uint lcid, bool hasProofToken, bool shouldPrefetchAndCacheSSR, string prefetchAndCacheSSRCorrelationId)
		{
			this.WebId = webId;
			this.SiteId = siteId;
			this.SpServerHostUrl = serverHostUrl;
			this.ListId = listId;
			this.SpListItemLevel = itemLevel;
			this.UniqueId = itemUniqueId;
			this.FileType = MediaTAUrlGenerator.CheckFileType(fileType);
			this.Language = lcid;
			this._hasProofToken = hasProofToken;
			this._shouldPrefetchAndCacheSSR = shouldPrefetchAndCacheSSR;
			this._prefetchAndCacheSSRCorrelationId = prefetchAndCacheSSRCorrelationId;
		}

		// Token: 0x0601266A RID: 75370 RVA: 0x0070F32C File Offset: 0x0070D52C
		private static string CheckFileType(string fileType)
		{
			if (!string.IsNullOrEmpty(fileType))
			{
				return fileType.TrimStart(new char[] { '.' });
			}
			return fileType;
		}

		// Token: 0x0601266B RID: 75371 RVA: 0x0070F358 File Offset: 0x0070D558
		public string GenerateThumbnailUrl(bool generateUrlTemplate, int? width = null, int? height = null)
		{
			string text;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GenerateThumbnailUrl", TaggingUtilities.ReserveTag(18649989U), TaggingUtilities.ReserveTag(18649990U), TaggingUtilities.ReserveTag(18649991U), SPLogType.Engagement, null))
			{
				if (width != null != (height != null))
				{
					ArgumentException ex = new ArgumentException("Arguments 'width' and 'height' should either both be provided or both be null");
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw ex;
				}
				if (this.FileType == null || MediaTAUrlGenerator.ThumbnailTypesExclusionList.Contains(this.FileType))
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18649992U), string.Format(CultureInfo.InvariantCulture, "ThumbnailUrl not generated for file type '{0}' in exclusion list", new object[] { this.FileType }), null);
					text = null;
				}
				else
				{
					string text2 = this.GenerateMediaTAUrl("transform", "thumbnail", generateUrlTemplate);
					if (width != null && height != null)
					{
						text2 += string.Format(CultureInfo.InvariantCulture, "&{0}={1}&{2}={3}", new object[] { "width", width.Value, "height", height.Value });
					}
					ULS.SendTraceTag(18649993U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "ThumbnailUrl generated: {0}", new object[] { text2 });
					spreliabilityMonitor.Success(null);
					text = text2;
				}
			}
			return text;
		}

		// Token: 0x0601266C RID: 75372 RVA: 0x0070F4D8 File Offset: 0x0070D6D8
		public string GenerateVideoManifestUrl(bool generateUrlTemplate, string format = null, string template = null)
		{
			string text2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GenerateVideoManifestUrl", TaggingUtilities.ReserveTag(18649994U), TaggingUtilities.ReserveTag(18649995U), TaggingUtilities.ReserveTag(18649996U), SPLogType.Engagement, null))
			{
				if (this.FileType != null && MediaTAUrlGenerator.VideoMediaTypes.Contains(this.FileType))
				{
					string text = this.GenerateMediaTAUrl("transform", "videomanifest", generateUrlTemplate);
					if (!string.IsNullOrEmpty(format))
					{
						text = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}={3}", new object[]
						{
							text,
							(text.IndexOf("?", StringComparison.OrdinalIgnoreCase) >= 0) ? "&" : "?",
							"format",
							format
						});
					}
					if (!string.IsNullOrEmpty(template))
					{
						text = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}={3}", new object[]
						{
							text,
							(text.IndexOf("?", StringComparison.OrdinalIgnoreCase) >= 0) ? "&" : "?",
							"part",
							template
						});
					}
					ULS.SendTraceTag(18649997U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "VideoManifestUrl generated: {0}", new object[] { text });
					spreliabilityMonitor.Success(null);
					text2 = text;
				}
				else
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18649998U), string.Format(CultureInfo.InvariantCulture, "VideoManifestUrl not generated for non-video file type {0}", new object[] { this.FileType }), null);
					text2 = null;
				}
			}
			return text2;
		}

		// Token: 0x0601266D RID: 75373 RVA: 0x0070F674 File Offset: 0x0070D874
		public string GeneratePdfConversionUrl(bool generateUrlTemplate)
		{
			string text2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GeneratePdfConversionUrl", TaggingUtilities.ReserveTag(18649999U), TaggingUtilities.ReserveTag(18650000U), TaggingUtilities.ReserveTag(18650001U), SPLogType.Engagement, null))
			{
				if (this.FileType != null && MediaTAUrlGenerator.PdfConvertableTypes.Contains(this.FileType))
				{
					string text = this.GenerateMediaTAUrl("transform", "pdf", generateUrlTemplate);
					ULS.SendTraceTag(18650002U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "PdfConversionUrl generated: {0}", new object[] { text });
					spreliabilityMonitor.Success(null);
					text2 = text;
				}
				else
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18650003U), string.Format(CultureInfo.InvariantCulture, "PdfConversionUrl not supported for file type {0}", new object[] { this.FileType }), null);
					text2 = null;
				}
			}
			return text2;
		}

		// Token: 0x0601266E RID: 75374 RVA: 0x0070F758 File Offset: 0x0070D958
		public string GenerateOfficeBundleGetFragmentUrl(bool generateUrlTemplate)
		{
			string text2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GenerateOfficeBundleGetFragmentUrl", TaggingUtilities.ReserveTag(19747486U), TaggingUtilities.ReserveTag(19747487U), TaggingUtilities.ReserveTag(19747488U), SPLogType.Engagement, null))
			{
				if (this.FileType != null && MediaTAUrlGenerator.OfficeBundleTypes.Contains(this.FileType))
				{
					string text = this.GenerateMediaTAUrl("transform", "OfficeBundleFragment", generateUrlTemplate);
					ULS.SendTraceTag(19747489U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "OfficeBundleUrl generated: {0}", new object[] { text });
					spreliabilityMonitor.Success(null);
					text2 = text;
				}
				else
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19747490U), string.Format(CultureInfo.InvariantCulture, "OfficeBundleGetFragmentUrl not supported for file type {0}", new object[] { this.FileType }), null);
					text2 = null;
				}
			}
			return text2;
		}

		// Token: 0x0601266F RID: 75375 RVA: 0x0070F83C File Offset: 0x0070DA3C
		public string GenerateOfficeBundleGenerateUrl(bool generateUrlTemplate)
		{
			string text2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GenerateOfficeBundleGenerateUrl", TaggingUtilities.ReserveTag(19747491U), TaggingUtilities.ReserveTag(19747520U), TaggingUtilities.ReserveTag(19747521U), SPLogType.Engagement, null))
			{
				if (this.FileType != null && MediaTAUrlGenerator.OfficeBundleTypes.Contains(this.FileType))
				{
					string text = this.GenerateMediaTAUrl("transform", "OfficeBundle", generateUrlTemplate);
					ULS.SendTraceTag(19747522U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "OfficeBundleUrl generated: {0}", new object[] { text });
					spreliabilityMonitor.Success(null);
					text2 = text;
				}
				else
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19747523U), string.Format(CultureInfo.InvariantCulture, "GenerateOfficeBundleGenerateUrl not supported for file type {0}", new object[] { this.FileType }), null);
					text2 = null;
				}
			}
			return text2;
		}

		// Token: 0x06012670 RID: 75376 RVA: 0x0070F920 File Offset: 0x0070DB20
		public string GenerateExtendCacheExpirationUrl(bool generateUrlTemplate)
		{
			string text2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GenerateExtendCacheExpirationUrl", TaggingUtilities.ReserveTag(35143832U), TaggingUtilities.ReserveTag(35143833U), TaggingUtilities.ReserveTag(35143834U), SPLogType.Engagement, null))
			{
				if (this.FileType != null && MediaTAUrlGenerator.OfficeBundleTypes.Contains(this.FileType))
				{
					string text = this.GenerateMediaTAUrl("maintenance", "extendCacheExpiration", generateUrlTemplate);
					ULS.SendTraceTag(35143835U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "GenerateExtendCacheExpirationUrl generated: {0}", new object[] { text });
					spreliabilityMonitor.Success(null);
					text2 = text;
				}
				else
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(35143836U), string.Format(CultureInfo.InvariantCulture, "GenerateExtendCacheExpirationUrl not supported for file type {0}", new object[] { this.FileType }), null);
					text2 = null;
				}
			}
			return text2;
		}

		// Token: 0x06012671 RID: 75377 RVA: 0x0070FA04 File Offset: 0x0070DC04
		public bool HasMediaOperationUrl(string operationName)
		{
			bool flag = false;
			if (!string.IsNullOrEmpty(this.FileType) && operationName != null)
			{
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x601211d-1 == null)
				{
					<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x601211d-1 = new Dictionary<string, int>(7)
					{
						{ "thumbnail", 0 },
						{ "pdf", 1 },
						{ "videomanifest", 2 },
						{ "OfficeBundle", 3 },
						{ "bxf", 4 },
						{ "glb", 5 },
						{ "html", 6 }
					};
				}
				int num;
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x601211d-1.TryGetValue(operationName, out num))
				{
					switch (num)
					{
					case 0:
						flag = !MediaTAUrlGenerator.ThumbnailTypesExclusionList.Contains(this.FileType);
						break;
					case 1:
						flag = MediaTAUrlGenerator.PdfConvertableTypes.Contains(this.FileType);
						break;
					case 2:
						flag = MediaTAUrlGenerator.VideoMediaTypes.Contains(this.FileType);
						break;
					case 3:
						flag = MediaTAUrlGenerator.OfficeBundleTypes.Contains(this.FileType);
						break;
					case 4:
						flag = MediaTAUrlGenerator.BxfConvertableTypes.Contains(this.FileType);
						break;
					case 5:
						flag = MediaTAUrlGenerator.GlbConvertableTypes.Contains(this.FileType);
						break;
					case 6:
						flag = MediaTAUrlGenerator.HtmlConvertableTypes.Contains(this.FileType);
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x06012672 RID: 75378 RVA: 0x0070FB58 File Offset: 0x0070DD58
		public string GenerateMediaTAUrl(string action, string method, bool generateUrlTemplate)
		{
			if (this.FileType == null)
			{
				throw new InvalidOperationException("Cannot generate media TA url since fileType passed to MediaTAUrlGenerator constructor was null");
			}
			return MediaTAUrlGenerator.FormatMediaTAUrl(generateUrlTemplate ? "{.mediaBaseUrl}" : MediaTAUrlGenerator.MediaBaseUrl, action, method, this.MediaTAProvider, this.FileType, generateUrlTemplate ? "{.callerStack}" : (this.CallerStack ?? string.Empty), generateUrlTemplate ? "{.correlationId}" : (this.CorrelationId ?? string.Empty), generateUrlTemplate ? "{.spResourceUrl}" : SPHttpUtility.UrlKeyValueEncode(this.SpResourceUrl));
		}

		// Token: 0x06012673 RID: 75379 RVA: 0x0070FBE4 File Offset: 0x0070DDE4
		public static string GenerateMediaTAUrlTemplate(string action, string method)
		{
			string text = "url";
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MediaTAForThumbnailUseProofToken))
			{
				text = "spo";
			}
			string text2 = MediaTAUrlGenerator.FormatMediaTAUrl("{.mediaBaseUrl}", action, method, text, "{.fileType}", "{.callerStack}", null, "{.spItemUrl}");
			string text3 = "{.driveAccessToken}";
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MediaTAUseVroomV21))
			{
				text3 = "{.driveAccessTokenV21}";
			}
			return string.Format(CultureInfo.InvariantCulture, "{0}&{1}", new object[] { text2, text3 });
		}

		// Token: 0x06012674 RID: 75380 RVA: 0x0070FC7C File Offset: 0x0070DE7C
		private static string FormatMediaTAUrl(string baseUrl, string action, string method, string provider, string inputFormat, string callerStack, string correlationId, string docId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.IsNullOrEmpty(method) ? "{.method}" : SPHttpUtility.UrlKeyValueEncode(method));
			stringBuilder.Append("?");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("provider", provider));
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&{0}={1}", new object[] { "inputFormat", inputFormat });
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&{0}={1}", new object[] { "cs", callerStack });
			if (!string.IsNullOrEmpty(correlationId))
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&{0}={1}", new object[] { "correlationId", correlationId });
			}
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "&{0}={1}", new object[] { "docid", docId });
			return SPUrlUtility.CombineUrl(new string[]
			{
				baseUrl,
				SPHttpUtility.UrlKeyValueEncode(action),
				stringBuilder.ToString()
			});
		}

		// Token: 0x06012675 RID: 75381 RVA: 0x0070FD9C File Offset: 0x0070DF9C
		internal static Dictionary<string, string> GetListSchemaData(SPWeb web, Guid siteId, Guid listId, string spServerHostUrl)
		{
			if (web == null)
			{
				throw new ArgumentNullException("spWeb");
			}
			if (siteId == Guid.Empty)
			{
				throw new ArgumentNullException("siteId");
			}
			if (listId == Guid.Empty)
			{
				throw new ArgumentNullException("listId");
			}
			if (string.IsNullOrWhiteSpace(spServerHostUrl))
			{
				throw new ArgumentNullException("spServerHostUrl");
			}
			Guid id = web.ID;
			string text = FileServiceHelper.GenerateFileAccessUrl(spServerHostUrl, siteId, id, listId, null, false);
			Uri uri = new Uri(text);
			Uri uri2 = new Uri(uri.GetLeftPart(UriPartial.Authority));
			string text2 = FileServiceHelper.GenerateFileAccessUrl(spServerHostUrl, siteId, id, listId, null, true);
			Uri uri3 = new Uri(text2);
			Uri uri4 = new Uri(uri3.GetLeftPart(UriPartial.Authority));
			DateTime dateTime = DateTime.UtcNow.AddHours(6.0);
			string text3;
			string text4;
			if (MediaTAUrlGenerator.IsExpFeatureEnabled(ExpFeatureId.MediaTAUseHashedProofToken))
			{
				ULS.SendTraceTag(23868113U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Medium, "{0}: Setting mediaTA drive hashed token for the Url {1}", new object[] { "MediaTAUrlGenerator:GetListSchemaData", text });
				string hashedProofToken = ProofTokenUtility.GetHashedProofToken(web, uri, dateTime, true, false, false);
				text3 = string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[] { "access_token", hashedProofToken });
				string hashedProofToken2 = ProofTokenUtility.GetHashedProofToken(web, uri3, dateTime, true, false, false);
				text4 = string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[] { "access_token", hashedProofToken2 });
			}
			else
			{
				ULS.SendTraceTag(19796422U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.Verbose, "{0}: Setting mediaTA drive token for the Url {1}", new object[] { "MediaTAUrlGenerator:GetListSchemaData", text });
				string text5;
				string text6;
				ProofTokenUtility.GetAccessProofToken(uri, uri2, dateTime, out text5, out text6);
				text3 = string.Format(CultureInfo.InvariantCulture, "{0}={1}&{2}={3}", new object[] { "access_token", text6, "prooftoken", text5 });
				string text7;
				string text8;
				ProofTokenUtility.GetAccessProofToken(uri3, uri4, dateTime, out text7, out text8);
				text4 = string.Format(CultureInfo.InvariantCulture, "{0}={1}&{2}={3}", new object[] { "access_token", text8, "prooftoken", text7 });
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add(".driveAccessToken", text3);
			dictionary.Add(".driveUrl", text);
			if (!SPKillSwitch.IsActivated(MediaTAUrlGenerator.KillSwitchId_Version21DriveUrls, "05/11/2017", "Adds Vroom version 2.1 drive URL and access token"))
			{
				dictionary.Add(".driveAccessTokenV21", text4);
				dictionary.Add(".driveUrlV21", text2);
			}
			dictionary.Add(".mediaBaseUrl", MediaTAServiceManager.MediaTAServiceHostUrl);
			if (!SPKillSwitch.IsActivated(MediaTAUrlGenerator.KillSwitchId_AddMediaTAServiceUrlSecondary, "11/18/2017", "ODWeb_AddMediaTAServiceHostUrlSecondary"))
			{
				dictionary.Add(".mediaBaseUrlSecondary", MediaTAServiceManager.MediaTAServiceHostUrlSecondary);
			}
			dictionary.Add(".pushChannelBaseUrl", PushChannelManager.ServiceHostUrl);
			dictionary.Add(".callerStack", MicroServiceUtilities.GetCallerStack() ?? string.Empty);
			Guid guid = ULS.CorrelationGetVisibleID();
			dictionary.Add(".correlationId", (guid != Guid.Empty) ? guid.ToString() : string.Empty);
			dictionary.Add(".transformUrl", MediaTAUrlGenerator.GenerateMediaTAUrlTemplate("transform", string.Empty));
			dictionary.Add(".thumbnailUrl", MediaTAUrlGenerator.GenerateMediaTAUrlTemplate("transform", "thumbnail"));
			dictionary.Add(".videoManifestUrl", MediaTAUrlGenerator.GenerateMediaTAUrlTemplate("transform", "videomanifest"));
			dictionary.Add(".pdfConversionUrl", MediaTAUrlGenerator.GenerateMediaTAUrlTemplate("transform", "pdf"));
			dictionary.Add(".officeBundleGenerate", MediaTAUrlGenerator.GenerateMediaTAUrlTemplate("transform", "OfficeBundle"));
			dictionary.Add(".officeBundleGetFragment", MediaTAUrlGenerator.GenerateMediaTAUrlTemplate("transform", "OfficeBundleFragment"));
			return dictionary;
		}

		// Token: 0x06012676 RID: 75382 RVA: 0x00710170 File Offset: 0x0070E370
		public static string GetMediaBatchAnalysisUrl()
		{
			string text = MediaTAUrlGenerator.GenerateMediaTAActionUrl("/api/AnalyzeQueue", "AnalyzeBatch", false);
			if (!SPKillSwitch.IsActivated(new Guid("C6ED2909-80EE-4F18-9D75-7C527EB0AFD2"), "7/3/2017", "ODWeb_AppendCorrelationIdInMediaAnalysis"))
			{
				Guid guid = ULS.CorrelationGetVisibleID();
				return string.Format("{0}?{1}={2}", text, "correlationId", (guid != Guid.Empty) ? guid.ToString() : "");
			}
			return text;
		}

		// Token: 0x1700595D RID: 22877
		// (get) Token: 0x06012677 RID: 75383 RVA: 0x007101E2 File Offset: 0x0070E3E2
		public string CallerStack
		{
			get
			{
				return MicroServiceUtilities.GetCallerStack();
			}
		}

		// Token: 0x1700595E RID: 22878
		// (get) Token: 0x06012678 RID: 75384 RVA: 0x007101EC File Offset: 0x0070E3EC
		public string CorrelationId
		{
			get
			{
				Guid guid = ULS.CorrelationGetVisibleID();
				if (!(guid != Guid.Empty))
				{
					return null;
				}
				return guid.ToString();
			}
		}

		// Token: 0x1700595F RID: 22879
		// (get) Token: 0x06012679 RID: 75385 RVA: 0x0071021B File Offset: 0x0070E41B
		public static string MediaBaseUrl
		{
			get
			{
				return MediaTAServiceManager.MediaTAServiceHostUrl;
			}
		}

		// Token: 0x17005960 RID: 22880
		// (get) Token: 0x0601267A RID: 75386 RVA: 0x00710222 File Offset: 0x0070E422
		public static string MediaBaseUrlSecondary
		{
			get
			{
				return MediaTAServiceManager.MediaTAServiceHostUrlSecondary;
			}
		}

		// Token: 0x17005961 RID: 22881
		// (get) Token: 0x0601267B RID: 75387 RVA: 0x00710229 File Offset: 0x0070E429
		public string SpResourceUrl
		{
			get
			{
				if (this._spResourceUrl == null)
				{
					if (this.ResourceUrlType == MediaTAUrlGenerator.UrlType.Vroom && this._hasProofToken)
					{
						this._spResourceUrl = this.GetSpResourceUrlWithProofToken(false);
					}
					else
					{
						this._spResourceUrl = this.SpItemUrl;
					}
				}
				return this._spResourceUrl;
			}
		}

		// Token: 0x0601267C RID: 75388 RVA: 0x00710268 File Offset: 0x0070E468
		internal string GetSpResourceUrlWithProofToken(bool forWebUser = false)
		{
			if (forWebUser && this.SpWeb == null)
			{
				throw new InvalidOperationException("The SpWeb is null.");
			}
			UriBuilder uriBuilder = new UriBuilder(this.SpItemUrl);
			uriBuilder.Query = string.Empty;
			Uri uri = new Uri(uriBuilder.Uri.GetLeftPart(UriPartial.Authority));
			Uri uri2;
			if (this.SpWeb != null && MediaTAUrlGenerator.IsExpFeatureEnabled(ExpFeatureId.MediaTAUseHashedProofToken))
			{
				uri2 = ProofTokenUtility.AddHashedProofTokenToUri(this.SpWeb, uriBuilder.Uri, DateTime.UtcNow.AddHours(6.0), true, forWebUser);
			}
			else if (!ProofTokenUtility.TryAddProofTokenToSPUri(uriBuilder.Uri, uri, DateTime.UtcNow.AddHours(6.0), out uri2))
			{
				uri2 = uriBuilder.Uri;
			}
			UriBuilder uriBuilder2 = new UriBuilder(uri2);
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uriBuilder2.Query);
			nameValueCollection["version"] = SPHttpUtility.UrlKeyValueEncode(this.SpListItemLevel.ToString());
			if (this._shouldPrefetchAndCacheSSR)
			{
				if (SPKillSwitch.IsActivated(MediaTAUrlGenerator.KillSwitchId_UseHttpUtilityEncoding, "04/06/2017", "UseHttpUtilityEncoding"))
				{
					nameValueCollection["usecachedssr"] = SPHttpUtility.UrlKeyValueEncode("1");
				}
				else
				{
					nameValueCollection["usecachedssr"] = HttpUtility.UrlEncode("1");
				}
				if (!string.IsNullOrWhiteSpace(this._prefetchAndCacheSSRCorrelationId))
				{
					if (SPKillSwitch.IsActivated(MediaTAUrlGenerator.KillSwitchId_UseHttpUtilityEncoding, "04/06/2017", "UseHttpUtilityEncoding"))
					{
						nameValueCollection["prefetchSSRCorrelationId"] = SPHttpUtility.UrlKeyValueEncode(this._prefetchAndCacheSSRCorrelationId);
					}
					else
					{
						nameValueCollection["prefetchSSRCorrelationId"] = HttpUtility.UrlEncode(this._prefetchAndCacheSSRCorrelationId);
					}
				}
			}
			uriBuilder2.Query = nameValueCollection.ToString();
			return uriBuilder2.Uri.AbsoluteUri;
		}

		// Token: 0x17005962 RID: 22882
		// (get) Token: 0x0601267D RID: 75389 RVA: 0x0071041C File Offset: 0x0070E61C
		public string SpItemUrl
		{
			get
			{
				if (this._spItemUrl == null)
				{
					switch (this.ResourceUrlType)
					{
					case MediaTAUrlGenerator.UrlType.PreAuthorizedAccess:
						this._spItemUrl = SPShareByLinkImplementation.GetPreAuthorizedAccessUrl(this.SpWeb, this.SpListItem, false, this.UniqueId, TimeSpan.FromHours(6.0));
						break;
					case MediaTAUrlGenerator.UrlType.Vroom:
					{
						bool flag = false;
						if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MediaTAUseVroomV21))
						{
							flag = true;
						}
						string text = FileServiceHelper.GenerateFileAccessUrl(this.SpServerHostUrl, this.SiteId, this.WebId, this.ListId, new Guid?(this.UniqueId), flag);
						this._spItemUrl = new UriBuilder(text)
						{
							Query = SPHttpUtility.UrlKeyValueEncode("version", this.SpListItemLevel.ToString())
						}.Uri.OriginalString;
						break;
					}
					default:
						throw new ArgumentOutOfRangeException(null, "ResourceUrlType");
					}
				}
				return this._spItemUrl;
			}
		}

		// Token: 0x17005963 RID: 22883
		// (get) Token: 0x0601267E RID: 75390 RVA: 0x0071050C File Offset: 0x0070E70C
		private MediaTAUrlGenerator.UrlType ResourceUrlType
		{
			get
			{
				if (this._resourceUrlType == null)
				{
					this._resourceUrlType = new MediaTAUrlGenerator.UrlType?((VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MediaTAForThumbnailUseProofToken) || this.SpWeb == null || this.SpListItem == null) ? MediaTAUrlGenerator.UrlType.Vroom : MediaTAUrlGenerator.UrlType.PreAuthorizedAccess);
				}
				return this._resourceUrlType.Value;
			}
		}

		// Token: 0x0601267F RID: 75391 RVA: 0x00710564 File Offset: 0x0070E764
		private static string GenerateMediaTAActionUrl(string action, string method, bool generateTemplate)
		{
			string text = (generateTemplate ? "{.mediaBaseUrl}" : MediaTAServiceManager.MediaTAServiceHostUrl);
			if (MediaTAUrlGenerator.IsExpFeatureEnabled(ExpFeatureId.MediaTAHostBypassEdgeUrl))
			{
				text = text.Replace("-media", ".media");
			}
			return SPUrlUtility.CombineUrl(new string[]
			{
				text,
				action,
				string.IsNullOrEmpty(method) ? "{.method}" : SPHttpUtility.UrlKeyValueEncode(method)
			});
		}

		// Token: 0x17005964 RID: 22884
		// (get) Token: 0x06012680 RID: 75392 RVA: 0x007105CB File Offset: 0x0070E7CB
		private string MediaTAProvider
		{
			get
			{
				if (this.ResourceUrlType == MediaTAUrlGenerator.UrlType.Vroom)
				{
					return "spo";
				}
				return "url";
			}
		}

		// Token: 0x06012681 RID: 75393 RVA: 0x007105E1 File Offset: 0x0070E7E1
		private static bool IsExpFeatureEnabled(ExpFeatureId featureId)
		{
			if (SPContext.Current == null)
			{
				return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(featureId);
			}
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, featureId);
		}

		// Token: 0x0400C1E6 RID: 49638
		public const string ThumbnailUrlPropertyName = ".thumbnailUrl";

		// Token: 0x0400C1E7 RID: 49639
		public const string VideoManifestUrlPropertyName = ".videoManifestUrl";

		// Token: 0x0400C1E8 RID: 49640
		public const string PdfConversionUrlPropertyName = ".pdfConversionUrl";

		// Token: 0x0400C1E9 RID: 49641
		public const string OfficeBundleGetFragmentPropertyName = ".officeBundleGetFragment";

		// Token: 0x0400C1EA RID: 49642
		public const string OfficeBundleGeneratePropertyName = ".officeBundleGenerate";

		// Token: 0x0400C1EB RID: 49643
		public const string MediaBaseUrlPropertyName = ".mediaBaseUrl";

		// Token: 0x0400C1EC RID: 49644
		public const string MediaBaseUrlSecondaryPropertyName = ".mediaBaseUrlSecondary";

		// Token: 0x0400C1ED RID: 49645
		public const string PushChannelBaseUrlPropertyName = ".pushChannelBaseUrl";

		// Token: 0x0400C1EE RID: 49646
		public const string SpResourceUrlPropertyName = ".spResourceUrl";

		// Token: 0x0400C1EF RID: 49647
		public const string CallerStackPropertyName = ".callerStack";

		// Token: 0x0400C1F0 RID: 49648
		public const string CorrelationIdPropertyName = ".correlationId";

		// Token: 0x0400C1F1 RID: 49649
		public const string TransformUrlPropertyName = ".transformUrl";

		// Token: 0x0400C1F2 RID: 49650
		public const string SpItemUrlPropertyName = ".spItemUrl";

		// Token: 0x0400C1F3 RID: 49651
		public const string AccessTokenPropertyName = ".accessToken";

		// Token: 0x0400C1F4 RID: 49652
		public const string DriveAccessTokenPropertyName = ".driveAccessToken";

		// Token: 0x0400C1F5 RID: 49653
		public const string DriveUrlPropertyName = ".driveUrl";

		// Token: 0x0400C1F6 RID: 49654
		public const string DriveAccessTokenPropertyNameV21 = ".driveAccessTokenV21";

		// Token: 0x0400C1F7 RID: 49655
		public const string DriveUrlPropertyNameV21 = ".driveUrlV21";

		// Token: 0x0400C1F8 RID: 49656
		public const string InputFileTypePropertyName = ".fileType";

		// Token: 0x0400C1F9 RID: 49657
		public const string HasThumbnailUrlPropertyName = ".hasThumbnail";

		// Token: 0x0400C1FA RID: 49658
		public const string HasVideoManifestUrlPropertyName = ".hasVideoManifest";

		// Token: 0x0400C1FB RID: 49659
		public const string HasPdfConversionUrlPropertyName = ".hasPdf";

		// Token: 0x0400C1FC RID: 49660
		public const string HasOfficeBundleUrlPropertyName = ".hasOfficePreview";

		// Token: 0x0400C1FD RID: 49661
		public const string HasBxfUrlPropertyName = ".hasBxf";

		// Token: 0x0400C1FE RID: 49662
		public const string HasGlbUrlPropertyName = ".hasGlb";

		// Token: 0x0400C1FF RID: 49663
		public const string HasHtmlUrlPropertyName = ".hasHtml";

		// Token: 0x0400C200 RID: 49664
		public const string CtagPropertyName = ".ctag";

		// Token: 0x0400C201 RID: 49665
		internal const string MediaBaseUrlTemplate = "{.mediaBaseUrl}";

		// Token: 0x0400C202 RID: 49666
		internal const string ActionMethodTemplate = "{.method}";

		// Token: 0x0400C203 RID: 49667
		internal const string SpResourceUrlTemplate = "{.spResourceUrl}";

		// Token: 0x0400C204 RID: 49668
		internal const string CallerStackUrlTemplate = "{.callerStack}";

		// Token: 0x0400C205 RID: 49669
		internal const string CorrelationIdUrlTemplate = "{.correlationId}";

		// Token: 0x0400C206 RID: 49670
		internal const string SPItemUrlTemplate = "{.spItemUrl}";

		// Token: 0x0400C207 RID: 49671
		internal const string DriveAccessTokenTemplate = "{.driveAccessToken}";

		// Token: 0x0400C208 RID: 49672
		internal const string DriveAccessTokenV21Template = "{.driveAccessTokenV21}";

		// Token: 0x0400C209 RID: 49673
		internal const string InputFileTypeTemplate = "{.fileType}";

		// Token: 0x0400C20A RID: 49674
		internal const string TransformActionName = "transform";

		// Token: 0x0400C20B RID: 49675
		internal const string ThumbnailMethodName = "thumbnail";

		// Token: 0x0400C20C RID: 49676
		internal const string PdfConversionMethodName = "pdf";

		// Token: 0x0400C20D RID: 49677
		internal const string BxfMethodName = "bxf";

		// Token: 0x0400C20E RID: 49678
		internal const string GlbMethodName = "glb";

		// Token: 0x0400C20F RID: 49679
		internal const string HtmlMethodName = "html";

		// Token: 0x0400C210 RID: 49680
		internal const string OfficeBundleGetFragmentMethodName = "OfficeBundleFragment";

		// Token: 0x0400C211 RID: 49681
		internal const string OfficeBundleGenerateMethodName = "OfficeBundle";

		// Token: 0x0400C212 RID: 49682
		internal const string VideoManifestMethodName = "videomanifest";

		// Token: 0x0400C213 RID: 49683
		internal const string InputFormatQueryParamName = "inputFormat";

		// Token: 0x0400C214 RID: 49684
		internal const string CallerStackQueryParamName = "cs";

		// Token: 0x0400C215 RID: 49685
		internal const string CorrelationIdQueryParamName = "correlationId";

		// Token: 0x0400C216 RID: 49686
		internal const string SourceProviderQueryParamName = "provider";

		// Token: 0x0400C217 RID: 49687
		internal const string SpoProviderQueryParamValue = "spo";

		// Token: 0x0400C218 RID: 49688
		internal const string UrlProviderQueryParamValue = "url";

		// Token: 0x0400C219 RID: 49689
		internal const string DocIdParamName = "docid";

		// Token: 0x0400C21A RID: 49690
		internal const string FileLevelParamName = "version";

		// Token: 0x0400C21B RID: 49691
		internal const string WidthQueryParamName = "width";

		// Token: 0x0400C21C RID: 49692
		internal const string HeightQueryParamName = "height";

		// Token: 0x0400C21D RID: 49693
		internal const string AnalyzeQueueAPIActionName = "/api/AnalyzeQueue";

		// Token: 0x0400C21E RID: 49694
		internal const string AnalyzeMethodName = "Analyze";

		// Token: 0x0400C21F RID: 49695
		internal const string BatchAnalyzeMethodName = "AnalyzeBatch";

		// Token: 0x0400C220 RID: 49696
		internal const string AnalyzeProfileQueryParamName = "profile";

		// Token: 0x0400C221 RID: 49697
		internal const string LcidQueryParamName = "lcid";

		// Token: 0x0400C222 RID: 49698
		internal const string MaintenanceActionName = "maintenance";

		// Token: 0x0400C223 RID: 49699
		internal const string ExtendCacheMethodName = "extendCacheExpiration";

		// Token: 0x0400C224 RID: 49700
		internal const int MaxAnalysisBatchSize = 100;

		// Token: 0x0400C225 RID: 49701
		internal const int PreAuthorizedAccessUrlExpirationHours = 6;

		// Token: 0x0400C226 RID: 49702
		internal const int ProofTokenExpirationHours = 6;

		// Token: 0x0400C227 RID: 49703
		private static readonly Guid KillSwitchId_MediaTAUrlGeneratorAccessToken = new Guid("DA9FC453-81CE-4E6F-B45C-E031EFA84905");

		// Token: 0x0400C228 RID: 49704
		private static readonly Guid KillSwitchId_Version21DriveUrls = new Guid("5FACB5CB-D49C-4ADE-8AB2-336EA09BF126");

		// Token: 0x0400C229 RID: 49705
		private static readonly Guid KillSwitchId_AddMediaTAServiceUrlSecondary = new Guid("A0BAA20D-ECE6-4A41-A9BC-D59524DED16C");

		// Token: 0x0400C22A RID: 49706
		private static readonly Guid KillSwitchId_UseHttpUtilityEncoding = new Guid("4CD8EF98-0C8A-4563-A183-A092E8607EE2");

		// Token: 0x0400C22B RID: 49707
		internal static readonly HashSet<string> ThumbnailTypesExclusionList = new HashSet<string>(new string[]
		{
			"ade", "adp", "app", "application", "asp", "aspx", "bas", "cer", "chm", "com",
			"cpl", "crt", "csh", "der", "dll", "dot", "dotm", "dotx", "exe", "fxp",
			"gadget", "hlp", "hta", "inf", "ins", "isp", "its", "jse", "ksh", "lnk",
			"mad", "maf", "mag", "mam", "maq", "mar", "mas", "mat", "mau", "mav",
			"maw", "mda", "mdb", "mde", "mdt", "mdw", "mdz", "msc", "msh", "msh1",
			"msh2", "mshxml", "msh1xml", "msh2xml", "msi", "msp", "mst", "ods", "one", "onepkg",
			"onetoc", "onetoc2", "ops", "pcd", "pif", "plg", "prf", "prg", "pst", "reg",
			"scf", "scr", "sct", "shb", "shs", "ps1xml", "ps2", "ps2xml", "psc1", "psc2",
			"tmp", "url", "vbe", "vbs", "vsmacros", "vsw", "wav", "wpl", "ws", "wsc",
			"wsf", "wsh", "xls", "xlsm", "xlsx", "xnk", "zip"
		}, StringComparer.OrdinalIgnoreCase);

		// Token: 0x0400C22C RID: 49708
		internal static readonly HashSet<string> VideoMediaTypes = new HashSet<string>(new string[]
		{
			"mts", "m2ts", "mp4", "mov", "wmv", "avi", "asf", "m4v", "3gp", "3g2",
			"3gp2", "3gpp", "m1v", "ts", "mp4v", "ogg", "webm", "movie"
		}, StringComparer.OrdinalIgnoreCase);

		// Token: 0x0400C22D RID: 49709
		internal static readonly HashSet<string> PdfConvertableTypes = new HashSet<string>(new string[]
		{
			"csv", "doc", "docx", "eml", "epub", "htm", "html", "markdown", "md", "msg",
			"odp", "ods", "odt", "pot", "potm", "potx", "pps", "ppsx", "ppsxm", "ppt",
			"pptm", "pptx", "rtf", "tif", "tiff", "xls", "xlsm", "xlsx"
		}, StringComparer.OrdinalIgnoreCase);

		// Token: 0x0400C22E RID: 49710
		internal static readonly HashSet<string> OfficeBundleTypes = new HashSet<string>(new string[]
		{
			"doc", "docx", "ppt", "pptx", "odp", "pot", "potm", "potx", "pps", "ppsm",
			"ppsx", "pptm", "vsdx", "vsd", "vsdm", "xlsx", "xlsm", "xlsb"
		}, StringComparer.OrdinalIgnoreCase);

		// Token: 0x0400C22F RID: 49711
		internal static readonly HashSet<string> BxfConvertableTypes = new HashSet<string>(new string[] { "cool", "fbx", "glb", "obj", "ply", "stl", "3mf" }, StringComparer.OrdinalIgnoreCase);

		// Token: 0x0400C230 RID: 49712
		internal static readonly HashSet<string> GlbConvertableTypes = new HashSet<string>(new string[] { "cool", "fbx", "glb", "obj", "ply", "stl", "3mf" }, StringComparer.OrdinalIgnoreCase);

		// Token: 0x0400C231 RID: 49713
		internal static readonly HashSet<string> HtmlConvertableTypes = new HashSet<string>(new string[] { "eml", "htm", "md", "markdown", "msg" }, StringComparer.OrdinalIgnoreCase);

		// Token: 0x0400C232 RID: 49714
		internal static readonly HashSet<string> SupportedTypesForAnalysis = new HashSet<string>(new string[] { "docx", "jpeg", "jpg", "pptx" }, StringComparer.OrdinalIgnoreCase);

		// Token: 0x0400C233 RID: 49715
		private MediaTAUrlGenerator.UrlType? _resourceUrlType;

		// Token: 0x0400C234 RID: 49716
		private string _spResourceUrl;

		// Token: 0x0400C235 RID: 49717
		private string _spItemUrl;

		// Token: 0x0400C236 RID: 49718
		private bool _hasProofToken;

		// Token: 0x0400C237 RID: 49719
		private bool _shouldPrefetchAndCacheSSR;

		// Token: 0x0400C238 RID: 49720
		private string _prefetchAndCacheSSRCorrelationId;

		// Token: 0x02001D11 RID: 7441
		internal enum MediaAnalysisProfile
		{
			// Token: 0x0400C245 RID: 49733
			All,
			// Token: 0x0400C246 RID: 49734
			Spo,
			// Token: 0x0400C247 RID: 49735
			Url
		}

		// Token: 0x02001D12 RID: 7442
		private enum UrlType
		{
			// Token: 0x0400C249 RID: 49737
			PreAuthorizedAccess,
			// Token: 0x0400C24A RID: 49738
			Vroom
		}
	}
}
