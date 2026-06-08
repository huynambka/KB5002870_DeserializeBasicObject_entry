using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Likes;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Comments
{
	// Token: 0x0200116F RID: 4463
	internal class SPComment : SPLikeableItem
	{
		// Token: 0x0600B298 RID: 45720 RVA: 0x0047D1CC File Offset: 0x0047B3CC
		internal SPComment(SPListItem commentedItem, string id, string text, SPPrincipalInfo ownerInfo, string parentId, bool isReply, int replyCount, List<string> recentReplyIds, DateTime createdDate, DateTime latestReplyDate, int likeCount, SPComment parentComment)
		{
			if (commentedItem == null)
			{
				throw new ArgumentNullException("commentedItem");
			}
			if (id == null)
			{
				throw new ArgumentNullException("id");
			}
			if (ownerInfo == null)
			{
				throw new ArgumentNullException("ownerInfo");
			}
			if (recentReplyIds == null)
			{
				recentReplyIds = new List<string>();
			}
			this.Id = id;
			this.CommentedItem = commentedItem;
			this.Text = text;
			this.OwnerInfo = ownerInfo;
			this.ParentId = parentId;
			this.IsReply = isReply;
			this.ReplyCount = replyCount;
			this.RecentReplyIds = recentReplyIds;
			this.CreatedDate = createdDate;
			this.LatestReplyDate = latestReplyDate;
			this.likeCount = likeCount;
			this.parent = parentComment;
		}

		// Token: 0x0600B299 RID: 45721 RVA: 0x0047D274 File Offset: 0x0047B474
		internal SPComment(SPListItem commentedItem, SPCommentInformation commentInfo)
		{
			if (commentedItem == null)
			{
				throw new ArgumentNullException("item");
			}
			if (commentInfo == null)
			{
				throw new ArgumentNullException("commentInfo");
			}
			this.Id = commentInfo.Id.ToString();
			this.CommentedItem = commentedItem;
			this.Text = commentInfo.Text;
			this.OwnerInfo = commentInfo.OwnerInfo;
			this.ParentId = commentInfo.ParentId.ToString();
			this.IsReply = commentInfo.IsReply;
			this.ReplyCount = commentInfo.ReplyCount;
			this.CreatedDate = commentInfo.CreatedDate;
			this.LatestReplyDate = commentInfo.LatestReplyDate;
			this.ModifiedBy = commentInfo.ModifiedBy;
			this.ModifiedDate = commentInfo.ModifiedDate;
			this.likeCount = commentInfo.LikeCount;
			this.UIVersion = commentInfo.UIVersion;
			this.Location = commentInfo.Location;
			this.IsLikedByUser = commentInfo.IsLikedByUser;
			this.LikedByData = commentInfo.LikedByData;
			this.RecentReplyIds = commentInfo.RecentReplyIds;
			this.parent = commentInfo.ParentComment;
		}

		// Token: 0x0600B29A RID: 45722 RVA: 0x0047D388 File Offset: 0x0047B588
		internal bool CommentBelongsToItem(SPListItem commentedItem)
		{
			return commentedItem != null && (commentedItem.Web.ID == this.CommentedItem.Web.ID && commentedItem.ParentList.ID == this.CommentedItem.ParentList.ID) && commentedItem.ID == this.CommentedItem.ID;
		}

		// Token: 0x170035AC RID: 13740
		// (get) Token: 0x0600B29B RID: 45723 RVA: 0x0047D3F3 File Offset: 0x0047B5F3
		// (set) Token: 0x0600B29C RID: 45724 RVA: 0x0047D3FB File Offset: 0x0047B5FB
		internal string Id { get; private set; }

		// Token: 0x170035AD RID: 13741
		// (get) Token: 0x0600B29D RID: 45725 RVA: 0x0047D404 File Offset: 0x0047B604
		// (set) Token: 0x0600B29E RID: 45726 RVA: 0x0047D40C File Offset: 0x0047B60C
		internal string Text { get; set; }

		// Token: 0x170035AE RID: 13742
		// (get) Token: 0x0600B29F RID: 45727 RVA: 0x0047D415 File Offset: 0x0047B615
		// (set) Token: 0x0600B2A0 RID: 45728 RVA: 0x0047D41D File Offset: 0x0047B61D
		internal SPPrincipalInfo OwnerInfo { get; private set; }

		// Token: 0x170035AF RID: 13743
		// (get) Token: 0x0600B2A1 RID: 45729 RVA: 0x0047D426 File Offset: 0x0047B626
		// (set) Token: 0x0600B2A2 RID: 45730 RVA: 0x0047D42E File Offset: 0x0047B62E
		internal SPListItem CommentedItem { get; private set; }

		// Token: 0x170035B0 RID: 13744
		// (get) Token: 0x0600B2A3 RID: 45731 RVA: 0x0047D437 File Offset: 0x0047B637
		// (set) Token: 0x0600B2A4 RID: 45732 RVA: 0x0047D43F File Offset: 0x0047B63F
		internal DateTime CreatedDate { get; private set; }

		// Token: 0x170035B1 RID: 13745
		// (get) Token: 0x0600B2A5 RID: 45733 RVA: 0x0047D448 File Offset: 0x0047B648
		// (set) Token: 0x0600B2A6 RID: 45734 RVA: 0x0047D450 File Offset: 0x0047B650
		internal DateTime LatestReplyDate { get; private set; }

		// Token: 0x170035B2 RID: 13746
		// (get) Token: 0x0600B2A7 RID: 45735 RVA: 0x0047D459 File Offset: 0x0047B659
		// (set) Token: 0x0600B2A8 RID: 45736 RVA: 0x0047D461 File Offset: 0x0047B661
		internal string ParentId { get; private set; }

		// Token: 0x170035B3 RID: 13747
		// (get) Token: 0x0600B2A9 RID: 45737 RVA: 0x0047D46A File Offset: 0x0047B66A
		// (set) Token: 0x0600B2AA RID: 45738 RVA: 0x0047D472 File Offset: 0x0047B672
		internal bool IsReply { get; private set; }

		// Token: 0x170035B4 RID: 13748
		// (get) Token: 0x0600B2AB RID: 45739 RVA: 0x0047D47B File Offset: 0x0047B67B
		// (set) Token: 0x0600B2AC RID: 45740 RVA: 0x0047D483 File Offset: 0x0047B683
		internal int ReplyCount { get; private set; }

		// Token: 0x170035B5 RID: 13749
		// (get) Token: 0x0600B2AD RID: 45741 RVA: 0x0047D48C File Offset: 0x0047B68C
		// (set) Token: 0x0600B2AE RID: 45742 RVA: 0x0047D494 File Offset: 0x0047B694
		internal IList<string> RecentReplyIds { get; private set; }

		// Token: 0x170035B6 RID: 13750
		// (get) Token: 0x0600B2AF RID: 45743 RVA: 0x0047D49D File Offset: 0x0047B69D
		// (set) Token: 0x0600B2B0 RID: 45744 RVA: 0x0047D4A5 File Offset: 0x0047B6A5
		internal bool IsLikedByUser { get; private set; }

		// Token: 0x170035B7 RID: 13751
		// (get) Token: 0x0600B2B1 RID: 45745 RVA: 0x0047D4AE File Offset: 0x0047B6AE
		internal SPCommentCollection Replies
		{
			get
			{
				if (this.replies == null && this.ReplyResult != null)
				{
					this.replies = new SPCommentCollection(this.ReplyResult);
				}
				return this.replies;
			}
		}

		// Token: 0x170035B8 RID: 13752
		// (get) Token: 0x0600B2B2 RID: 45746 RVA: 0x0047D4D8 File Offset: 0x0047B6D8
		internal SPComment Parent
		{
			get
			{
				if (this.parent == null && this.IsReply)
				{
					using (ISPCommentStorage commentStorage = SPCommentStorageFactory.GetCommentStorage(this.CommentedItem))
					{
						this.parent = commentStorage.GetComment(this.CommentedItem, int.Parse(this.ParentId, CultureInfo.InvariantCulture));
					}
				}
				return this.parent;
			}
		}

		// Token: 0x170035B9 RID: 13753
		// (get) Token: 0x0600B2B3 RID: 45747 RVA: 0x0047D548 File Offset: 0x0047B748
		internal Uri Uri
		{
			get
			{
				if (this.uri == null && this.CommentedItem.ParentList.BaseTemplate == SPListTemplateType.WebPageLibrary)
				{
					SPResourcePath spresourcePath = this.CommentedItem.Web.Site.MakeFullUrl(this.CommentedItem.Path);
					UriBuilder uriBuilder = new UriBuilder(spresourcePath.ToUri());
					if (this.IsReply)
					{
						uriBuilder.Fragment = string.Format(CultureInfo.InvariantCulture, "comment={0}&parentComment={1}", new object[] { this.Id, this.ParentId });
					}
					else
					{
						uriBuilder.Fragment = string.Format(CultureInfo.InvariantCulture, "comment={0}", new object[] { this.Id });
					}
					this.uri = uriBuilder.Uri;
				}
				return this.uri;
			}
		}

		// Token: 0x170035BA RID: 13754
		// (get) Token: 0x0600B2B4 RID: 45748 RVA: 0x0047D61B File Offset: 0x0047B81B
		// (set) Token: 0x0600B2B5 RID: 45749 RVA: 0x0047D623 File Offset: 0x0047B823
		internal SPPrincipalInfo ModifiedBy { get; private set; }

		// Token: 0x170035BB RID: 13755
		// (get) Token: 0x0600B2B6 RID: 45750 RVA: 0x0047D62C File Offset: 0x0047B82C
		// (set) Token: 0x0600B2B7 RID: 45751 RVA: 0x0047D634 File Offset: 0x0047B834
		internal DateTime? ModifiedDate { get; private set; }

		// Token: 0x170035BC RID: 13756
		// (get) Token: 0x0600B2B8 RID: 45752 RVA: 0x0047D63D File Offset: 0x0047B83D
		// (set) Token: 0x0600B2B9 RID: 45753 RVA: 0x0047D645 File Offset: 0x0047B845
		internal int UIVersion { get; private set; }

		// Token: 0x170035BD RID: 13757
		// (get) Token: 0x0600B2BA RID: 45754 RVA: 0x0047D64E File Offset: 0x0047B84E
		// (set) Token: 0x0600B2BB RID: 45755 RVA: 0x0047D656 File Offset: 0x0047B856
		internal string Location { get; private set; }

		// Token: 0x170035BE RID: 13758
		// (get) Token: 0x0600B2BC RID: 45756 RVA: 0x0047D65F File Offset: 0x0047B85F
		public override SPListItem ListItem
		{
			get
			{
				return this.CommentedItem;
			}
		}

		// Token: 0x170035BF RID: 13759
		// (get) Token: 0x0600B2BD RID: 45757 RVA: 0x0047D667 File Offset: 0x0047B867
		public override LikeableItemType ItemType
		{
			get
			{
				return LikeableItemType.Comment;
			}
		}

		// Token: 0x170035C0 RID: 13760
		// (get) Token: 0x0600B2BE RID: 45758 RVA: 0x0047D66A File Offset: 0x0047B86A
		public override int LikeCount
		{
			get
			{
				return this.likeCount;
			}
		}

		// Token: 0x0600B2BF RID: 45759 RVA: 0x0047D672 File Offset: 0x0047B872
		public override LikedByQueryResult GetLikedBy(LikedByQuery query)
		{
			if (this.LikedByResult != null)
			{
				return this.LikedByResult;
			}
			return base.GetLikedBy(query);
		}

		// Token: 0x0600B2C0 RID: 45760 RVA: 0x0047D68C File Offset: 0x0047B88C
		public override bool Like()
		{
			bool flag = base.Like();
			if (flag)
			{
				this.likeCount++;
			}
			return flag;
		}

		// Token: 0x0600B2C1 RID: 45761 RVA: 0x0047D6B4 File Offset: 0x0047B8B4
		public override bool Unlike()
		{
			bool flag = base.Unlike();
			if (flag)
			{
				this.likeCount--;
			}
			return flag;
		}

		// Token: 0x0600B2C2 RID: 45762 RVA: 0x0047D6DC File Offset: 0x0047B8DC
		internal SPCommentCollection GetReplies(CommentQuery query)
		{
			if (query == null)
			{
				throw new ArgumentNullException("query");
			}
			CommentQuery commentQuery = query.Copy();
			commentQuery.GetReplies = true;
			commentQuery.CommentId = this.Id;
			return new SPCommentCollection(this.CommentedItem, commentQuery, null);
		}

		// Token: 0x170035C1 RID: 13761
		// (get) Token: 0x0600B2C3 RID: 45763 RVA: 0x0047D71E File Offset: 0x0047B91E
		// (set) Token: 0x0600B2C4 RID: 45764 RVA: 0x0047D726 File Offset: 0x0047B926
		internal CommentQueryResult ReplyResult { get; set; }

		// Token: 0x170035C2 RID: 13762
		// (get) Token: 0x0600B2C5 RID: 45765 RVA: 0x0047D72F File Offset: 0x0047B92F
		// (set) Token: 0x0600B2C6 RID: 45766 RVA: 0x0047D737 File Offset: 0x0047B937
		internal LikedByQueryResult LikedByResult { get; set; }

		// Token: 0x170035C3 RID: 13763
		// (get) Token: 0x0600B2C7 RID: 45767 RVA: 0x0047D740 File Offset: 0x0047B940
		// (set) Token: 0x0600B2C8 RID: 45768 RVA: 0x0047D748 File Offset: 0x0047B948
		internal List<SPCommentList.LikeData> LikedByData { get; set; }

		// Token: 0x0600B2C9 RID: 45769 RVA: 0x0047D754 File Offset: 0x0047B954
		internal void Delete()
		{
			SPUser spuser = ((this.CommentedItem.Web != null && this.CommentedItem.Web.CurrentUser != null) ? this.CommentedItem.Web.CurrentUser : null);
			if (spuser == null || (spuser.ID != this.OwnerInfo.PrincipalId && !this.CommentedItem.DoesUserHavePermissions(spuser, SPBasePermissions.EditListItems)) || spuser.IsShareByLinkGuestUser)
			{
				throw new UnauthorizedAccessException();
			}
			using (ISPCommentStorage commentStorage = SPCommentStorageFactory.GetCommentStorage(this.CommentedItem))
			{
				commentStorage.DeleteComment(this);
			}
		}

		// Token: 0x0600B2CA RID: 45770 RVA: 0x0047D7F8 File Offset: 0x0047B9F8
		internal void Save()
		{
			using (ISPCommentStorage commentStorage = SPCommentStorageFactory.GetCommentStorage(this.CommentedItem))
			{
				commentStorage.SaveComment(this);
			}
		}

		// Token: 0x04006613 RID: 26131
		private SPCommentCollection replies;

		// Token: 0x04006614 RID: 26132
		private SPComment parent;

		// Token: 0x04006615 RID: 26133
		private int likeCount;

		// Token: 0x04006616 RID: 26134
		private Uri uri;
	}
}
