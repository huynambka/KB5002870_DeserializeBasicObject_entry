using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Likes
{
	// Token: 0x02001C82 RID: 7298
	[ClientCallableType(Name = "likedByInformation", ServerTypeId = "D0A2024E-2CD7-4B35-815C-2E4E6C9A11D2", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal class LikedByInformation
	{
		// Token: 0x060120CE RID: 73934 RVA: 0x006F2B74 File Offset: 0x006F0D74
		internal LikedByInformation(ILikeableItem item, LikedByQueryResult likedByQueryResult)
		{
			this.LikedBy = new LikeEntitySet(item, likedByQueryResult);
			this.LikeCount = likedByQueryResult.TotalCount ?? 0L;
			this.IsLikedByUser = likedByQueryResult.IsLikedByUser ?? false;
		}

		// Token: 0x170057CE RID: 22478
		// (get) Token: 0x060120CF RID: 73935 RVA: 0x006F2BD5 File Offset: 0x006F0DD5
		// (set) Token: 0x060120D0 RID: 73936 RVA: 0x006F2BDD File Offset: 0x006F0DDD
		[ClientCallableProperty(Name = "likeCount")]
		internal long LikeCount { get; set; }

		// Token: 0x170057CF RID: 22479
		// (get) Token: 0x060120D1 RID: 73937 RVA: 0x006F2BE6 File Offset: 0x006F0DE6
		// (set) Token: 0x060120D2 RID: 73938 RVA: 0x006F2BEE File Offset: 0x006F0DEE
		[ClientCallableProperty(Name = "isLikedByUser")]
		internal bool IsLikedByUser { get; set; }

		// Token: 0x170057D0 RID: 22480
		// (get) Token: 0x060120D3 RID: 73939 RVA: 0x006F2BF7 File Offset: 0x006F0DF7
		// (set) Token: 0x060120D4 RID: 73940 RVA: 0x006F2BFF File Offset: 0x006F0DFF
		[ClientCallableProperty(Name = "likedBy")]
		internal LikeEntitySet LikedBy { get; set; }
	}
}
