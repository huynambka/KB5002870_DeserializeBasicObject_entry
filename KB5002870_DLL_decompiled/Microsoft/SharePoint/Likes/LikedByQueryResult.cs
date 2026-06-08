using System.Collections.Generic;

namespace Microsoft.SharePoint.Likes;

internal class LikedByQueryResult
{
	internal List<SPLikeInformation> LikesInfo { get; set; }

	internal string SkipToken { get; set; }

	internal long? TotalCount { get; set; }

	internal bool? IsLikedByUser { get; set; }

	internal LikedByQueryResult()
	{
		TotalCount = null;
		SkipToken = null;
		LikesInfo = new List<SPLikeInformation>();
	}
}
