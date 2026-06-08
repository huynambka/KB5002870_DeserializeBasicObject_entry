using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.PageInstrumentation
{
	// Token: 0x020038CD RID: 14541
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class PageImpression
	{
		// Token: 0x1700A92F RID: 43311
		// (get) Token: 0x06021AE3 RID: 137955 RVA: 0x00BBE269 File Offset: 0x00BBC469
		public Guid PageCorrelationId
		{
			get
			{
				return ULS.CorrelationGetVisibleID();
			}
		}

		// Token: 0x1700A930 RID: 43312
		// (get) Token: 0x06021AE4 RID: 137956 RVA: 0x00BBE270 File Offset: 0x00BBC470
		// (set) Token: 0x06021AE5 RID: 137957 RVA: 0x00BBE278 File Offset: 0x00BBC478
		public Guid BasePageCorrelationId { get; protected set; }

		// Token: 0x1700A931 RID: 43313
		// (get) Token: 0x06021AE6 RID: 137958 RVA: 0x00BBE281 File Offset: 0x00BBC481
		// (set) Token: 0x06021AE7 RID: 137959 RVA: 0x00BBE289 File Offset: 0x00BBC489
		public string ServerUrl { get; set; }

		// Token: 0x1700A932 RID: 43314
		// (get) Token: 0x06021AE8 RID: 137960 RVA: 0x00BBE292 File Offset: 0x00BBC492
		// (set) Token: 0x06021AE9 RID: 137961 RVA: 0x00BBE29A File Offset: 0x00BBC49A
		public string DocumentPath { get; set; }

		// Token: 0x1700A933 RID: 43315
		// (get) Token: 0x06021AEA RID: 137962 RVA: 0x00BBE2A3 File Offset: 0x00BBC4A3
		// (set) Token: 0x06021AEB RID: 137963 RVA: 0x00BBE2AB File Offset: 0x00BBC4AB
		public Guid SessionId { get; set; }

		// Token: 0x1700A934 RID: 43316
		// (get) Token: 0x06021AEC RID: 137964 RVA: 0x00BBE2B4 File Offset: 0x00BBC4B4
		// (set) Token: 0x06021AED RID: 137965 RVA: 0x00BBE2BC File Offset: 0x00BBC4BC
		public Guid SiteId { get; set; }

		// Token: 0x1700A935 RID: 43317
		// (get) Token: 0x06021AEE RID: 137966 RVA: 0x00BBE2C5 File Offset: 0x00BBC4C5
		// (set) Token: 0x06021AEF RID: 137967 RVA: 0x00BBE2CD File Offset: 0x00BBC4CD
		public Guid WebId { get; set; }

		// Token: 0x1700A936 RID: 43318
		// (get) Token: 0x06021AF0 RID: 137968 RVA: 0x00BBE2D6 File Offset: 0x00BBC4D6
		// (set) Token: 0x06021AF1 RID: 137969 RVA: 0x00BBE2DE File Offset: 0x00BBC4DE
		public DateTime AccessTime { get; set; }

		// Token: 0x1700A937 RID: 43319
		// (get) Token: 0x06021AF2 RID: 137970 RVA: 0x00BBE2E7 File Offset: 0x00BBC4E7
		public List<PageImpressionWebPart> WebParts
		{
			get
			{
				if (this.webParts == null)
				{
					this.webParts = new List<PageImpressionWebPart>();
				}
				return this.webParts;
			}
		}

		// Token: 0x06021AF3 RID: 137971 RVA: 0x00BBE302 File Offset: 0x00BBC502
		internal PageImpression(PageImpressionManager mgr)
		{
			this.piMgr = mgr;
			this.AccessTime = DateTime.UtcNow;
			this.BasePageCorrelationId = ULS.CorrelationGetVisibleID();
		}

		// Token: 0x06021AF4 RID: 137972 RVA: 0x00BBE327 File Offset: 0x00BBC527
		internal PageImpression(PageImpressionManager mgr, Guid basePageCorrelationId)
		{
			this.piMgr = mgr;
			this.BasePageCorrelationId = basePageCorrelationId;
			this.AccessTime = DateTime.UtcNow;
		}

		// Token: 0x06021AF5 RID: 137973 RVA: 0x00BBE348 File Offset: 0x00BBC548
		public bool IsPaging()
		{
			return !object.Equals(this.BasePageCorrelationId, this.PageCorrelationId);
		}

		// Token: 0x06021AF6 RID: 137974 RVA: 0x00BBE368 File Offset: 0x00BBC568
		public bool IsLoggingNeeded()
		{
			return this.WebParts.Count > 0;
		}

		// Token: 0x06021AF7 RID: 137975 RVA: 0x00BBE378 File Offset: 0x00BBC578
		public PageImpressionWebPart AddWebPart(string Id, string webPartType)
		{
			PageImpressionWebPart pageImpressionWebPart = this.piMgr.CreateWebPart(Id, webPartType);
			this.WebParts.Add(pageImpressionWebPart);
			return pageImpressionWebPart;
		}

		// Token: 0x06021AF8 RID: 137976 RVA: 0x00BBE3A0 File Offset: 0x00BBC5A0
		public void WriteUsage()
		{
		}

		// Token: 0x0401B164 RID: 110948
		private PageImpressionManager piMgr;

		// Token: 0x0401B165 RID: 110949
		private List<PageImpressionWebPart> webParts;
	}
}
