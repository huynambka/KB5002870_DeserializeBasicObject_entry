using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Likes
{
	// Token: 0x02001C8D RID: 7309
	internal class SPLikeInformation
	{
		// Token: 0x170057E4 RID: 22500
		// (get) Token: 0x06012109 RID: 73993 RVA: 0x006F368F File Offset: 0x006F188F
		// (set) Token: 0x0601210A RID: 73994 RVA: 0x006F3697 File Offset: 0x006F1897
		internal SPPrincipalInfo User { get; set; }

		// Token: 0x170057E5 RID: 22501
		// (get) Token: 0x0601210B RID: 73995 RVA: 0x006F36A0 File Offset: 0x006F18A0
		// (set) Token: 0x0601210C RID: 73996 RVA: 0x006F36A8 File Offset: 0x006F18A8
		internal DateTime DateTime { get; set; }

		// Token: 0x0601210D RID: 73997 RVA: 0x006F36B1 File Offset: 0x006F18B1
		internal SPLikeInformation(SPPrincipalInfo user, DateTime dateTime)
		{
			this.User = user;
			this.DateTime = dateTime;
		}
	}
}
