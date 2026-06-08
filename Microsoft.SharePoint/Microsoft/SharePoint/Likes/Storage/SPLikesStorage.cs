using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Comments;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.UserActions;

namespace Microsoft.SharePoint.Likes.Storage
{
	// Token: 0x02001C8E RID: 7310
	internal class SPLikesStorage : ISPLikeableItemLikesStorage
	{
		// Token: 0x0601210E RID: 73998 RVA: 0x006F36C8 File Offset: 0x006F18C8
		internal SPLikesStorage(ILikeableItem item)
		{
			this.LikeableItem = item;
			if (this.LikeableItem.ItemType == LikeableItemType.Comment)
			{
				this.Storage = new SPUserActionsStorage(this.LikeableItem as SPComment);
				return;
			}
			this.Storage = new SPUserActionsStorage(this.LikeableItem.ListItem);
		}

		// Token: 0x170057E6 RID: 22502
		// (get) Token: 0x0601210F RID: 73999 RVA: 0x006F371C File Offset: 0x006F191C
		// (set) Token: 0x06012110 RID: 74000 RVA: 0x006F3724 File Offset: 0x006F1924
		private ILikeableItem LikeableItem { get; set; }

		// Token: 0x170057E7 RID: 22503
		// (get) Token: 0x06012111 RID: 74001 RVA: 0x006F372D File Offset: 0x006F192D
		private SPWeb Web
		{
			get
			{
				return this.LikeableItem.ListItem.Web;
			}
		}

		// Token: 0x170057E8 RID: 22504
		// (get) Token: 0x06012112 RID: 74002 RVA: 0x006F373F File Offset: 0x006F193F
		// (set) Token: 0x06012113 RID: 74003 RVA: 0x006F3747 File Offset: 0x006F1947
		private SPUserActionsStorage Storage { get; set; }

		// Token: 0x06012114 RID: 74004 RVA: 0x006F3750 File Offset: 0x006F1950
		LikedByQueryResult ISPLikeableItemLikesStorage.GetLikedBy(LikedByQuery query)
		{
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			int num = query.RowLimit ?? 200;
			SPUserActionQuery spuserActionQuery = new SPUserActionQuery
			{
				Type = SPUserActionType.Like,
				Limit = num,
				SkipToken = query.SkipToken,
				SortType = SPUserActionQuerySortType.Time
			};
			SPUserActionQueryResult userActions = this.Storage.GetUserActions(spuserActionQuery);
			LikedByQueryResult likedByQueryResult = new LikedByQueryResult();
			likedByQueryResult.SkipToken = userActions.SkipToken;
			likedByQueryResult.TotalCount = new long?((long)this.LikeableItem.LikeCount);
			int? num2 = null;
			if (query.User != null)
			{
				num2 = new int?(query.User.ID);
			}
			likedByQueryResult.LikesInfo = new List<SPLikeInformation>(userActions.UserActions.Count);
			foreach (SPUserAction spuserAction in userActions.UserActions)
			{
				likedByQueryResult.LikesInfo.Add(new SPLikeInformation(spuserAction.Principal, spuserAction.Time));
				if (num2 != null && spuserAction.Principal.PrincipalId == num2)
				{
					likedByQueryResult.IsLikedByUser = new bool?(true);
				}
			}
			if (num2 != null && likedByQueryResult.IsLikedByUser == null)
			{
				if (!string.IsNullOrWhiteSpace(likedByQueryResult.SkipToken))
				{
					SPUserAction userAction = this.Storage.GetUserAction(SPUserActionType.Like, num2.Value);
					likedByQueryResult.IsLikedByUser = new bool?(userAction != null);
				}
				else
				{
					likedByQueryResult.IsLikedByUser = new bool?(false);
				}
			}
			return likedByQueryResult;
		}

		// Token: 0x06012115 RID: 74005 RVA: 0x006F3924 File Offset: 0x006F1B24
		bool ISPLikeableItemLikesStorage.LikeItem(SPUser user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			if (this.LikeableItem.LikeCount >= 500)
			{
				throw new SPLikeException("Item has reached the maximum number of likes.", SPLikeErrorCode.LikeLimitExceeded);
			}
			bool flag = true;
			try
			{
				SPUserActionInformation spuserActionInformation = new SPUserActionInformation(user)
				{
					Type = SPUserActionType.Like
				};
				this.Storage.AddUserAction(spuserActionInformation);
			}
			catch (SPUserActionException ex)
			{
				ULS.SendTraceTag(25215009U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Like: SiteId {0}. DocId {1}. UserId {2}. Exception: {3}.", new object[]
				{
					this.Web.Site.ID,
					this.LikeableItem.ListItem.UniqueId,
					user.ID,
					ex
				});
				if (ex.ErrorCode != SPUserActionErrorCode.DuplicateAction)
				{
					throw;
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x06012116 RID: 74006 RVA: 0x006F3A08 File Offset: 0x006F1C08
		bool ISPLikeableItemLikesStorage.UnlikeItem(SPUser user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			bool flag = false;
			SPUserActionInformation spuserActionInformation = new SPUserActionInformation(user)
			{
				Type = SPUserActionType.Like
			};
			try
			{
				this.Storage.DeleteUserAction(spuserActionInformation);
				flag = true;
			}
			catch (SPUserActionException ex)
			{
				if (ex.ErrorCode != SPUserActionErrorCode.ActionNotFound)
				{
					throw;
				}
				flag = false;
			}
			return flag;
		}

		// Token: 0x0400BC98 RID: 48280
		private const int DefaultNumberOfLikes = 200;

		// Token: 0x0400BC99 RID: 48281
		private const int MaxLikeCount = 500;
	}
}
