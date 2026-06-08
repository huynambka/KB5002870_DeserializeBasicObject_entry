using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Likes;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Comments;

internal class SPComment : SPLikeableItem
{
	private SPCommentCollection replies;

	private SPComment parent;

	private int likeCount;

	private Uri uri;

	internal string Id { get; private set; }

	internal string Text { get; set; }

	internal SPPrincipalInfo OwnerInfo { get; private set; }

	internal SPListItem CommentedItem { get; private set; }

	internal DateTime CreatedDate { get; private set; }

	internal DateTime LatestReplyDate { get; private set; }

	internal string ParentId { get; private set; }

	internal bool IsReply { get; private set; }

	internal int ReplyCount { get; private set; }

	internal IList<string> RecentReplyIds { get; private set; }

	internal bool IsLikedByUser { get; private set; }

	internal SPCommentCollection Replies
	{
		get
		{
			if (replies == null && ReplyResult != null)
			{
				replies = new SPCommentCollection(ReplyResult);
			}
			return replies;
		}
	}

	internal SPComment Parent
	{
		get
		{
			if (parent == null && IsReply)
			{
				using ISPCommentStorage iSPCommentStorage = SPCommentStorageFactory.GetCommentStorage(CommentedItem);
				parent = iSPCommentStorage.GetComment(CommentedItem, int.Parse(ParentId, CultureInfo.InvariantCulture));
			}
			return parent;
		}
	}

	internal Uri Uri
	{
		get
		{
			if (uri == null && CommentedItem.ParentList.BaseTemplate == SPListTemplateType.WebPageLibrary)
			{
				SPResourcePath sPResourcePath = CommentedItem.Web.Site.MakeFullUrl(CommentedItem.Path);
				UriBuilder uriBuilder = new UriBuilder(sPResourcePath.ToUri());
				if (IsReply)
				{
					uriBuilder.Fragment = string.Format(CultureInfo.InvariantCulture, "comment={0}&parentComment={1}", new object[2] { Id, ParentId });
				}
				else
				{
					uriBuilder.Fragment = string.Format(CultureInfo.InvariantCulture, "comment={0}", new object[1] { Id });
				}
				uri = uriBuilder.Uri;
			}
			return uri;
		}
	}

	internal SPPrincipalInfo ModifiedBy { get; private set; }

	internal DateTime? ModifiedDate { get; private set; }

	internal int UIVersion { get; private set; }

	internal string Location { get; private set; }

	public override SPListItem ListItem => CommentedItem;

	public override LikeableItemType ItemType => LikeableItemType.Comment;

	public override int LikeCount => likeCount;

	internal CommentQueryResult ReplyResult { get; set; }

	internal LikedByQueryResult LikedByResult { get; set; }

	internal List<SPCommentList.LikeData> LikedByData { get; set; }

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
		Id = id;
		CommentedItem = commentedItem;
		Text = text;
		OwnerInfo = ownerInfo;
		ParentId = parentId;
		IsReply = isReply;
		ReplyCount = replyCount;
		RecentReplyIds = recentReplyIds;
		CreatedDate = createdDate;
		LatestReplyDate = latestReplyDate;
		this.likeCount = likeCount;
		parent = parentComment;
	}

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
		Id = commentInfo.Id.ToString();
		CommentedItem = commentedItem;
		Text = commentInfo.Text;
		OwnerInfo = commentInfo.OwnerInfo;
		ParentId = commentInfo.ParentId.ToString();
		IsReply = commentInfo.IsReply;
		ReplyCount = commentInfo.ReplyCount;
		CreatedDate = commentInfo.CreatedDate;
		LatestReplyDate = commentInfo.LatestReplyDate;
		ModifiedBy = commentInfo.ModifiedBy;
		ModifiedDate = commentInfo.ModifiedDate;
		likeCount = commentInfo.LikeCount;
		UIVersion = commentInfo.UIVersion;
		Location = commentInfo.Location;
		IsLikedByUser = commentInfo.IsLikedByUser;
		LikedByData = commentInfo.LikedByData;
		RecentReplyIds = commentInfo.RecentReplyIds;
		parent = commentInfo.ParentComment;
	}

	internal bool CommentBelongsToItem(SPListItem commentedItem)
	{
		if (commentedItem == null)
		{
			return false;
		}
		if (commentedItem.Web.ID == CommentedItem.Web.ID && commentedItem.ParentList.ID == CommentedItem.ParentList.ID)
		{
			return commentedItem.ID == CommentedItem.ID;
		}
		return false;
	}

	public override LikedByQueryResult GetLikedBy(LikedByQuery query)
	{
		if (LikedByResult != null)
		{
			return LikedByResult;
		}
		return base.GetLikedBy(query);
	}

	public override bool Like()
	{
		bool flag = base.Like();
		if (flag)
		{
			likeCount++;
		}
		return flag;
	}

	public override bool Unlike()
	{
		bool flag = base.Unlike();
		if (flag)
		{
			likeCount--;
		}
		return flag;
	}

	internal SPCommentCollection GetReplies(CommentQuery query)
	{
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		CommentQuery commentQuery = query.Copy();
		commentQuery.GetReplies = true;
		commentQuery.CommentId = Id;
		return new SPCommentCollection(CommentedItem, commentQuery);
	}

	internal void Delete()
	{
		SPUser sPUser = ((CommentedItem.Web != null && CommentedItem.Web.CurrentUser != null) ? CommentedItem.Web.CurrentUser : null);
		if (sPUser == null || (sPUser.ID != OwnerInfo.PrincipalId && !CommentedItem.DoesUserHavePermissions(sPUser, SPBasePermissions.EditListItems)) || sPUser.IsShareByLinkGuestUser)
		{
			throw new UnauthorizedAccessException();
		}
		using ISPCommentStorage iSPCommentStorage = SPCommentStorageFactory.GetCommentStorage(CommentedItem);
		iSPCommentStorage.DeleteComment(this);
	}

	internal void Save()
	{
		using ISPCommentStorage iSPCommentStorage = SPCommentStorageFactory.GetCommentStorage(CommentedItem);
		iSPCommentStorage.SaveComment(this);
	}
}
