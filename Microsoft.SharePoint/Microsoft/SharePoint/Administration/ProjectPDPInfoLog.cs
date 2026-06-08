using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000050 RID: 80
	internal class ProjectPDPInfoLog : SPSimpleUsageEvent
	{
		// Token: 0x06000345 RID: 837 RVA: 0x00076828 File Offset: 0x00074A28
		public ProjectPDPInfoLog(Guid pSiteId, Guid pWebId, Guid pProjectId, Guid pPDPId, string pPDPName, string pPDPWebPartId, string pPDPWebPartTypeName, bool pIsProjectWebPart, string pSiteUrl, int pPDPFieldCount)
		{
			this.SiteId = pSiteId;
			this.WebId = pWebId;
			this.ProjectId = pProjectId;
			this.PDPId = pPDPId;
			this.PDPName = pPDPName;
			this.PDPWebPartId = pPDPWebPartId;
			this.PDPWebPartTypeName = pPDPWebPartTypeName;
			this.IsProjectWebPart = pIsProjectWebPart;
			this.SiteUrl = pSiteUrl;
			this.PDPFieldCount = pPDPFieldCount;
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00076888 File Offset: 0x00074A88
		internal ProjectPDPInfoLog()
		{
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000347 RID: 839 RVA: 0x00076890 File Offset: 0x00074A90
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "SiteId", this.SiteId },
					{ "WebId", this.WebId },
					{ "ProjectId", this.ProjectId },
					{ "PDPId", this.PDPId },
					{ "PDPName", this.PDPName },
					{ "PDPWebPartId", this.PDPWebPartId },
					{ "PDPWebPartTypeName", this.PDPWebPartTypeName },
					{ "IsProjectWebPart", this.IsProjectWebPart },
					{ "SiteUrl", this.SiteUrl },
					{ "PDPFieldCount", this.PDPFieldCount }
				};
			}
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0007696C File Offset: 0x00074B6C
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("ProjectPDPInfoLog", this.PropertyDictionary);
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00076980 File Offset: 0x00074B80
		public static void WriteLog(Guid pSiteId, Guid pWebId, Guid pProjectId, Guid pPDPId, string pPDPName, string pPDPWebPartId, string pPDPWebPartTypeName, bool pIsProjectWebPart, string pSiteUrl, int pPDPFieldCount)
		{
			SPSimpleUsageEventLog.WriteLog("ProjectPDPInfoLog", new Dictionary<string, object>
			{
				{ "SiteId", pSiteId },
				{ "WebId", pWebId },
				{ "ProjectId", pProjectId },
				{ "PDPId", pPDPId },
				{ "PDPName", pPDPName },
				{ "PDPWebPartId", pPDPWebPartId },
				{ "PDPWebPartTypeName", pPDPWebPartTypeName },
				{ "IsProjectWebPart", pIsProjectWebPart },
				{ "SiteUrl", pSiteUrl },
				{ "PDPFieldCount", pPDPFieldCount }
			});
		}

		// Token: 0x0400015F RID: 351
		internal Guid SiteId;

		// Token: 0x04000160 RID: 352
		internal Guid WebId;

		// Token: 0x04000161 RID: 353
		internal Guid ProjectId;

		// Token: 0x04000162 RID: 354
		internal Guid PDPId;

		// Token: 0x04000163 RID: 355
		internal string PDPName;

		// Token: 0x04000164 RID: 356
		internal string PDPWebPartId;

		// Token: 0x04000165 RID: 357
		internal string PDPWebPartTypeName;

		// Token: 0x04000166 RID: 358
		internal bool IsProjectWebPart;

		// Token: 0x04000167 RID: 359
		internal string SiteUrl;

		// Token: 0x04000168 RID: 360
		internal int PDPFieldCount;
	}
}
