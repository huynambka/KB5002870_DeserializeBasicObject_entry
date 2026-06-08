using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Likes;

[ClientCallableType(Name = "likedByInformation", ServerTypeId = "D0A2024E-2CD7-4B35-815C-2E4E6C9A11D2", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal class LikedByInformation
{
	[ClientCallableProperty(Name = "likeCount")]
	internal long LikeCount { get; set; }

	[ClientCallableProperty(Name = "isLikedByUser")]
	internal bool IsLikedByUser { get; set; }

	[ClientCallableProperty(Name = "likedBy")]
	internal LikeEntitySet LikedBy { get; set; }

	internal LikedByInformation(ILikeableItem item, LikedByQueryResult likedByQueryResult)
	{
		LikedBy = new LikeEntitySet(item, likedByQueryResult);
		LikeCount = likedByQueryResult.TotalCount ?? 0;
		IsLikedByUser = likedByQueryResult.IsLikedByUser ?? false;
	}
}
