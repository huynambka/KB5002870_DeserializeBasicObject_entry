using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.PageInstrumentation
{
	// Token: 0x020038CE RID: 14542
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class PageImpressionWebPart
	{
		// Token: 0x1700A938 RID: 43320
		// (get) Token: 0x06021AF9 RID: 137977 RVA: 0x00BBE3A2 File Offset: 0x00BBC5A2
		// (set) Token: 0x06021AFA RID: 137978 RVA: 0x00BBE3AA File Offset: 0x00BBC5AA
		public int PageImpressionWebPartIndex { get; protected set; }

		// Token: 0x1700A939 RID: 43321
		// (get) Token: 0x06021AFB RID: 137979 RVA: 0x00BBE3B3 File Offset: 0x00BBC5B3
		// (set) Token: 0x06021AFC RID: 137980 RVA: 0x00BBE3BB File Offset: 0x00BBC5BB
		public string Id { get; protected set; }

		// Token: 0x1700A93A RID: 43322
		// (get) Token: 0x06021AFD RID: 137981 RVA: 0x00BBE3C4 File Offset: 0x00BBC5C4
		// (set) Token: 0x06021AFE RID: 137982 RVA: 0x00BBE3CC File Offset: 0x00BBC5CC
		public string WebPartType { get; set; }

		// Token: 0x1700A93B RID: 43323
		// (get) Token: 0x06021AFF RID: 137983 RVA: 0x00BBE3D5 File Offset: 0x00BBC5D5
		// (set) Token: 0x06021B00 RID: 137984 RVA: 0x00BBE3DD File Offset: 0x00BBC5DD
		public string ZoneId { get; set; }

		// Token: 0x1700A93C RID: 43324
		// (get) Token: 0x06021B01 RID: 137985 RVA: 0x00BBE3E6 File Offset: 0x00BBC5E6
		// (set) Token: 0x06021B02 RID: 137986 RVA: 0x00BBE3EE File Offset: 0x00BBC5EE
		public string ZoneDisplayTitle { get; set; }

		// Token: 0x1700A93D RID: 43325
		// (get) Token: 0x06021B03 RID: 137987 RVA: 0x00BBE3F7 File Offset: 0x00BBC5F7
		// (set) Token: 0x06021B04 RID: 137988 RVA: 0x00BBE3FF File Offset: 0x00BBC5FF
		public int ZoneIndex { get; set; }

		// Token: 0x1700A93E RID: 43326
		// (get) Token: 0x06021B05 RID: 137989 RVA: 0x00BBE408 File Offset: 0x00BBC608
		public List<PageImpressionList> Lists
		{
			get
			{
				if (this.lists == null)
				{
					this.lists = new List<PageImpressionList>();
				}
				return this.lists;
			}
		}

		// Token: 0x06021B06 RID: 137990 RVA: 0x00BBE423 File Offset: 0x00BBC623
		internal PageImpressionWebPart(PageImpressionManager mgr, string webPartId, string webPartType, int webPartIndex)
		{
			this.piMgr = mgr;
			this.PageImpressionWebPartIndex = webPartIndex;
			this.Id = webPartId;
			this.WebPartType = webPartType;
		}

		// Token: 0x06021B07 RID: 137991 RVA: 0x00BBE448 File Offset: 0x00BBC648
		public PageImpressionList AddList(Guid listId, bool trackReferenceToClickInfoMap)
		{
			PageImpressionList pageImpressionList = this.piMgr.CreateList(this.Id, listId);
			pageImpressionList.TrackReferenceMapping = trackReferenceToClickInfoMap;
			this.Lists.Add(pageImpressionList);
			return pageImpressionList;
		}

		// Token: 0x0401B16D RID: 110957
		private PageImpressionManager piMgr;

		// Token: 0x0401B16E RID: 110958
		private List<PageImpressionList> lists;
	}
}
