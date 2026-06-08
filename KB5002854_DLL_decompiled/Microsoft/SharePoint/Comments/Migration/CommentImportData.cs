using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Comments.Migration;

internal class CommentImportData
{
	internal int Id { get; set; }

	internal int ParentId { get; set; }

	internal byte[] Data { get; set; }

	internal int UserId { get; set; }

	internal DateTime CreatedDate { get; set; }

	internal DateTime LatestReplyDate { get; set; }

	internal int UIVersion { get; set; }

	internal int ReplyCount { get; set; }

	internal int LikeCount { get; set; }

	internal string Location { get; set; }

	internal int? ModifiedBy { get; set; }

	internal DateTime? ModifiedDate { get; set; }

	internal List<SPCommentList.LikeData> LikedByData { get; set; }
}
