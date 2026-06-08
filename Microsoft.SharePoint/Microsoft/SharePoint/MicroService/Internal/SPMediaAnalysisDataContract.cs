using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Web;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MicroService.Internal
{
	// Token: 0x02001D0C RID: 7436
	internal sealed class SPMediaAnalysisDataContract
	{
		// Token: 0x0601261B RID: 75291 RVA: 0x0070E0E8 File Offset: 0x0070C2E8
		public SPMediaAnalysisDataContract(SPWeb web, Guid listId, Guid itemUniqueId, string originalUrl, SPFilePostProcessorWorkItemSourceAction sourceAction = SPFilePostProcessorWorkItemSourceAction.Unknown, SPFileLevel fileLevel = SPFileLevel.Published, uint lcid = 1033U)
		{
			if (web == null)
			{
				throw new ArgumentNullException("SPWeb");
			}
			if (web.Site == null)
			{
				throw new NotSupportedException("Web.Site cannot be null");
			}
			this.Initialize(web.ID, web.Site.ID, listId, itemUniqueId, web.Url, originalUrl, fileLevel, lcid, sourceAction);
		}

		// Token: 0x0601261C RID: 75292 RVA: 0x0070E144 File Offset: 0x0070C344
		public SPMediaAnalysisDataContract(Guid webId, Guid siteId, Guid listId, Guid listItemId, string webUrl, string originalUrl, SPFilePostProcessorWorkItemSourceAction sourceAction = SPFilePostProcessorWorkItemSourceAction.Unknown, SPFileLevel fileLevel = SPFileLevel.Published, uint lcid = 1033U)
		{
			this.Initialize(webId, siteId, listId, listItemId, webUrl, originalUrl, fileLevel, lcid, sourceAction);
		}

		// Token: 0x17005940 RID: 22848
		// (get) Token: 0x0601261D RID: 75293 RVA: 0x0070E16C File Offset: 0x0070C36C
		// (set) Token: 0x0601261E RID: 75294 RVA: 0x0070E174 File Offset: 0x0070C374
		[ScriptIgnore]
		public Guid WebId { get; private set; }

		// Token: 0x17005941 RID: 22849
		// (get) Token: 0x0601261F RID: 75295 RVA: 0x0070E17D File Offset: 0x0070C37D
		// (set) Token: 0x06012620 RID: 75296 RVA: 0x0070E185 File Offset: 0x0070C385
		[ScriptIgnore]
		public Guid SiteId { get; private set; }

		// Token: 0x17005942 RID: 22850
		// (get) Token: 0x06012621 RID: 75297 RVA: 0x0070E18E File Offset: 0x0070C38E
		// (set) Token: 0x06012622 RID: 75298 RVA: 0x0070E196 File Offset: 0x0070C396
		[ScriptIgnore]
		public Guid ListId { get; private set; }

		// Token: 0x17005943 RID: 22851
		// (get) Token: 0x06012623 RID: 75299 RVA: 0x0070E19F File Offset: 0x0070C39F
		// (set) Token: 0x06012624 RID: 75300 RVA: 0x0070E1A7 File Offset: 0x0070C3A7
		[ScriptIgnore]
		public Guid ItemUniqueId { get; private set; }

		// Token: 0x17005944 RID: 22852
		// (get) Token: 0x06012625 RID: 75301 RVA: 0x0070E1B0 File Offset: 0x0070C3B0
		public string Provider
		{
			get
			{
				return "spo";
			}
		}

		// Token: 0x17005945 RID: 22853
		// (get) Token: 0x06012626 RID: 75302 RVA: 0x0070E1B7 File Offset: 0x0070C3B7
		// (set) Token: 0x06012627 RID: 75303 RVA: 0x0070E1BF File Offset: 0x0070C3BF
		public string AnalysisProfile { get; private set; }

		// Token: 0x17005946 RID: 22854
		// (get) Token: 0x06012628 RID: 75304 RVA: 0x0070E1C8 File Offset: 0x0070C3C8
		// (set) Token: 0x06012629 RID: 75305 RVA: 0x0070E1D0 File Offset: 0x0070C3D0
		public string DocId { get; private set; }

		// Token: 0x17005947 RID: 22855
		// (get) Token: 0x0601262A RID: 75306 RVA: 0x0070E1D9 File Offset: 0x0070C3D9
		// (set) Token: 0x0601262B RID: 75307 RVA: 0x0070E1E1 File Offset: 0x0070C3E1
		public uint LocaleId { get; private set; }

		// Token: 0x17005948 RID: 22856
		// (get) Token: 0x0601262C RID: 75308 RVA: 0x0070E1EA File Offset: 0x0070C3EA
		// (set) Token: 0x0601262D RID: 75309 RVA: 0x0070E1F2 File Offset: 0x0070C3F2
		public string InputFormat { get; private set; }

		// Token: 0x17005949 RID: 22857
		// (get) Token: 0x0601262E RID: 75310 RVA: 0x0070E1FB File Offset: 0x0070C3FB
		// (set) Token: 0x0601262F RID: 75311 RVA: 0x0070E203 File Offset: 0x0070C403
		public string SPWebUrl { get; set; }

		// Token: 0x1700594A RID: 22858
		// (get) Token: 0x06012630 RID: 75312 RVA: 0x0070E20C File Offset: 0x0070C40C
		// (set) Token: 0x06012631 RID: 75313 RVA: 0x0070E214 File Offset: 0x0070C414
		public string ItemUrl { get; private set; }

		// Token: 0x1700594B RID: 22859
		// (get) Token: 0x06012632 RID: 75314 RVA: 0x0070E21D File Offset: 0x0070C41D
		// (set) Token: 0x06012633 RID: 75315 RVA: 0x0070E225 File Offset: 0x0070C425
		public Guid SharePointWorkItemId { get; set; }

		// Token: 0x1700594C RID: 22860
		// (get) Token: 0x06012634 RID: 75316 RVA: 0x0070E22E File Offset: 0x0070C42E
		// (set) Token: 0x06012635 RID: 75317 RVA: 0x0070E236 File Offset: 0x0070C436
		public Guid CorrelationId { get; set; }

		// Token: 0x1700594D RID: 22861
		// (get) Token: 0x06012636 RID: 75318 RVA: 0x0070E23F File Offset: 0x0070C43F
		// (set) Token: 0x06012637 RID: 75319 RVA: 0x0070E247 File Offset: 0x0070C447
		public string SourceAction { get; set; }

		// Token: 0x06012638 RID: 75320 RVA: 0x0070E250 File Offset: 0x0070C450
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "ItemUrl={0}; DocId={1}; Lcid={2}; profile={3}; sourceAction={4}", new object[] { this.ItemUrl, this.DocId, this.LocaleId, this.AnalysisProfile, this.SourceAction });
		}

		// Token: 0x06012639 RID: 75321 RVA: 0x0070E2A8 File Offset: 0x0070C4A8
		private void Initialize(Guid webId, Guid siteId, Guid listId, Guid itemUniqueId, string webUrl, string originalUrl, SPFileLevel fileLevel, uint lcid, SPFilePostProcessorWorkItemSourceAction sourceAction)
		{
			if (webId == Guid.Empty)
			{
				throw new ArgumentNullException("WebId");
			}
			if (siteId == Guid.Empty)
			{
				throw new ArgumentNullException("SiteId");
			}
			if (listId == Guid.Empty)
			{
				throw new ArgumentNullException("ListId");
			}
			if (itemUniqueId == Guid.Empty)
			{
				throw new ArgumentNullException("ItemUniqueId");
			}
			if (lcid <= 0U)
			{
				throw new ArgumentOutOfRangeException("Invalid Lcid");
			}
			this.WebId = webId;
			this.SiteId = siteId;
			this.ListId = listId;
			this.ItemUniqueId = itemUniqueId;
			this.LocaleId = lcid;
			this.AnalysisProfile = MediaTAUrlGenerator.MediaAnalysisProfile.Spo.ToString();
			if (string.IsNullOrEmpty(webUrl))
			{
				throw new ArgumentNullException("SPWebUrl");
			}
			if (string.IsNullOrEmpty(originalUrl))
			{
				throw new ArgumentNullException("originalUrl");
			}
			string extension = Path.GetExtension(originalUrl);
			if (!string.IsNullOrEmpty(extension) && extension.Length > 1)
			{
				this.InputFormat = extension.TrimStart(new char[] { '.' });
				this.ItemUrl = originalUrl;
				Uri uri = new Uri(webUrl);
				this.SPWebUrl = webUrl;
				string text = FileServiceHelper.GenerateFileAccessUrl(uri.GetLeftPart(UriPartial.Authority), siteId, webId, listId, new Guid?(itemUniqueId), false);
				UriBuilder uriBuilder = new UriBuilder(text);
				NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uriBuilder.Query);
				nameValueCollection["version"] = SPHttpUtility.UrlKeyValueEncode(fileLevel.ToString());
				uriBuilder.Query = nameValueCollection.ToString();
				this.DocId = uriBuilder.Uri.OriginalString;
				this.SharePointWorkItemId = Guid.Empty;
				this.SourceAction = ((sourceAction == SPFilePostProcessorWorkItemSourceAction.Unknown) ? "" : sourceAction.ToString());
				return;
			}
			throw new InvalidDataException("originalUrl");
		}
	}
}
