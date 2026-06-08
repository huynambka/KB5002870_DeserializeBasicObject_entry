using System;

namespace Microsoft.SharePoint.Likes
{
	// Token: 0x0200116E RID: 4462
	internal abstract class SPLikeableItem : ILikeableItem
	{
		// Token: 0x170035A9 RID: 13737
		// (get) Token: 0x0600B290 RID: 45712
		public abstract SPListItem ListItem { get; }

		// Token: 0x170035AA RID: 13738
		// (get) Token: 0x0600B291 RID: 45713
		public abstract LikeableItemType ItemType { get; }

		// Token: 0x170035AB RID: 13739
		// (get) Token: 0x0600B292 RID: 45714
		public abstract int LikeCount { get; }

		// Token: 0x0600B293 RID: 45715 RVA: 0x0047D11C File Offset: 0x0047B31C
		public virtual LikedByQueryResult GetLikedBy(LikedByQuery query)
		{
			ISPLikeableItemLikesStorage likesStorage = SPLikeableItemLikesStorageFactory.GetLikesStorage(this);
			return likesStorage.GetLikedBy(query);
		}

		// Token: 0x0600B294 RID: 45716 RVA: 0x0047D137 File Offset: 0x0047B337
		public virtual bool Like()
		{
			return this.ToggleLikeStatus(true);
		}

		// Token: 0x0600B295 RID: 45717 RVA: 0x0047D140 File Offset: 0x0047B340
		public virtual bool Unlike()
		{
			return this.ToggleLikeStatus(false);
		}

		// Token: 0x0600B296 RID: 45718 RVA: 0x0047D14C File Offset: 0x0047B34C
		private bool ToggleLikeStatus(bool isLike)
		{
			if (this.ListItem.Web == null || this.ListItem.Web.CurrentUser == null || this.ListItem.Web.CurrentUser.IsShareByLinkGuestUser)
			{
				throw new UnauthorizedAccessException("Information for the current user is unavailable in the current context");
			}
			SPUser currentUser = this.ListItem.Web.CurrentUser;
			ISPLikeableItemLikesStorage likesStorage = SPLikeableItemLikesStorageFactory.GetLikesStorage(this);
			if (!isLike)
			{
				return likesStorage.UnlikeItem(currentUser);
			}
			return likesStorage.LikeItem(currentUser);
		}
	}
}
