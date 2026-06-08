using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Likes;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Comments;

internal class SPCommentInformation
{
	internal int Id { get; set; }

	internal string Text { get; set; }

	internal int OwnerId { get; set; }

	internal SPPrincipalInfo OwnerInfo { get; set; }

	internal SPListItem CommentedItem { get; set; }

	internal DateTime CreatedDate { get; set; }

	internal DateTime LatestReplyDate { get; set; }

	internal int ParentId { get; set; }

	internal bool IsReply { get; set; }

	internal int ReplyCount { get; set; }

	internal int? ModifiedByUserId { get; set; }

	internal SPPrincipalInfo ModifiedBy { get; set; }

	internal DateTime? ModifiedDate { get; set; }

	internal int UIVersion { get; set; }

	internal string Location { get; set; }

	internal int LikeCount { get; set; }

	internal bool IsLikedByUser { get; set; }

	internal IList<SPCommentInformation> Replies { get; set; }

	internal IList<SPLikeInformation> LikedBy { get; set; }

	internal List<SPCommentList.LikeData> LikedByData { get; set; }

	internal IList<string> RecentReplyIds { get; set; }

	internal SPComment ParentComment { get; set; }
}
