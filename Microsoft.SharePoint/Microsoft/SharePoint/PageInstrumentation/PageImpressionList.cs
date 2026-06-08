using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.PageInstrumentation
{
	// Token: 0x020038CF RID: 14543
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class PageImpressionList
	{
		// Token: 0x1700A93F RID: 43327
		// (get) Token: 0x06021B08 RID: 137992 RVA: 0x00BBE47C File Offset: 0x00BBC67C
		// (set) Token: 0x06021B09 RID: 137993 RVA: 0x00BBE484 File Offset: 0x00BBC684
		public int PageImpressionListIndex { get; protected set; }

		// Token: 0x1700A940 RID: 43328
		// (get) Token: 0x06021B0A RID: 137994 RVA: 0x00BBE48D File Offset: 0x00BBC68D
		// (set) Token: 0x06021B0B RID: 137995 RVA: 0x00BBE495 File Offset: 0x00BBC695
		public Guid Id { get; protected set; }

		// Token: 0x1700A941 RID: 43329
		// (get) Token: 0x06021B0C RID: 137996 RVA: 0x00BBE49E File Offset: 0x00BBC69E
		// (set) Token: 0x06021B0D RID: 137997 RVA: 0x00BBE4A6 File Offset: 0x00BBC6A6
		public int FirstItemIndex { get; set; }

		// Token: 0x1700A942 RID: 43330
		// (get) Token: 0x06021B0E RID: 137998 RVA: 0x00BBE4AF File Offset: 0x00BBC6AF
		// (set) Token: 0x06021B0F RID: 137999 RVA: 0x00BBE4B7 File Offset: 0x00BBC6B7
		public string ListType { get; set; }

		// Token: 0x1700A943 RID: 43331
		// (get) Token: 0x06021B10 RID: 138000 RVA: 0x00BBE4C0 File Offset: 0x00BBC6C0
		// (set) Token: 0x06021B11 RID: 138001 RVA: 0x00BBE4C8 File Offset: 0x00BBC6C8
		public Guid ViewId { get; set; }

		// Token: 0x1700A944 RID: 43332
		// (get) Token: 0x06021B12 RID: 138002 RVA: 0x00BBE4D1 File Offset: 0x00BBC6D1
		// (set) Token: 0x06021B13 RID: 138003 RVA: 0x00BBE4D9 File Offset: 0x00BBC6D9
		public string SortField { get; set; }

		// Token: 0x1700A945 RID: 43333
		// (get) Token: 0x06021B14 RID: 138004 RVA: 0x00BBE4E2 File Offset: 0x00BBC6E2
		// (set) Token: 0x06021B15 RID: 138005 RVA: 0x00BBE4EA File Offset: 0x00BBC6EA
		public string SortDirection { get; set; }

		// Token: 0x1700A946 RID: 43334
		// (get) Token: 0x06021B16 RID: 138006 RVA: 0x00BBE4F3 File Offset: 0x00BBC6F3
		public List<PageImpressionListItem> Items
		{
			get
			{
				if (this.listItems == null)
				{
					this.listItems = new List<PageImpressionListItem>();
				}
				return this.listItems;
			}
		}

		// Token: 0x1700A947 RID: 43335
		// (get) Token: 0x06021B17 RID: 138007 RVA: 0x00BBE50E File Offset: 0x00BBC70E
		// (set) Token: 0x06021B18 RID: 138008 RVA: 0x00BBE516 File Offset: 0x00BBC716
		internal bool TrackReferenceMapping { get; set; }

		// Token: 0x06021B19 RID: 138009 RVA: 0x00BBE51F File Offset: 0x00BBC71F
		internal PageImpressionList(PageImpressionManager mgr, Guid listId, int listIndex)
		{
			this.piMgr = mgr;
			this.PageImpressionListIndex = listIndex;
			this.Id = listId;
			this.ViewId = Guid.Empty;
		}

		// Token: 0x06021B1A RID: 138010 RVA: 0x00BBE548 File Offset: 0x00BBC748
		public PageImpressionListItem AddListItem()
		{
			PageImpressionListItem pageImpressionListItem = this.piMgr.CreateListItem(this.PageImpressionListIndex, this.Items.Count);
			this.Items.Add(pageImpressionListItem);
			return pageImpressionListItem;
		}

		// Token: 0x0401B175 RID: 110965
		public const string PageCorrelationIdFieldName = "piPC";

		// Token: 0x0401B176 RID: 110966
		private PageImpressionManager piMgr;

		// Token: 0x0401B177 RID: 110967
		private List<PageImpressionListItem> listItems;
	}
}
