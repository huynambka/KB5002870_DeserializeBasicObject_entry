using System;

namespace Microsoft.SharePoint.Likes
{
	// Token: 0x02001C8B RID: 7307
	internal class SPLikeException : Exception
	{
		// Token: 0x170057E3 RID: 22499
		// (get) Token: 0x06012106 RID: 73990 RVA: 0x006F366E File Offset: 0x006F186E
		// (set) Token: 0x06012107 RID: 73991 RVA: 0x006F3676 File Offset: 0x006F1876
		internal SPLikeErrorCode ErrorCode { get; private set; }

		// Token: 0x06012108 RID: 73992 RVA: 0x006F367F File Offset: 0x006F187F
		internal SPLikeException(string message, SPLikeErrorCode errorCode)
			: base(message)
		{
			this.ErrorCode = errorCode;
		}
	}
}
