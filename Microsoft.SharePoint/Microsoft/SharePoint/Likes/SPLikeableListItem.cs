using System;

namespace Microsoft.SharePoint.Likes
{
	// Token: 0x02001C89 RID: 7305
	internal class SPLikeableListItem : SPLikeableItem
	{
		// Token: 0x06012100 RID: 73984 RVA: 0x006F3594 File Offset: 0x006F1794
		internal SPLikeableListItem(SPListItem listItem)
		{
			if (listItem == null)
			{
				throw new ArgumentNullException("listItem");
			}
			this.item = listItem;
		}

		// Token: 0x170057E0 RID: 22496
		// (get) Token: 0x06012101 RID: 73985 RVA: 0x006F35B1 File Offset: 0x006F17B1
		public override SPListItem ListItem
		{
			get
			{
				return this.item;
			}
		}

		// Token: 0x170057E1 RID: 22497
		// (get) Token: 0x06012102 RID: 73986 RVA: 0x006F35B9 File Offset: 0x006F17B9
		public override LikeableItemType ItemType
		{
			get
			{
				return LikeableItemType.ListItem;
			}
		}

		// Token: 0x170057E2 RID: 22498
		// (get) Token: 0x06012103 RID: 73987 RVA: 0x006F35BC File Offset: 0x006F17BC
		public override int LikeCount
		{
			get
			{
				return this.item.LikeCount;
			}
		}

		// Token: 0x0400BC92 RID: 48274
		private readonly SPListItem item;
	}
}
