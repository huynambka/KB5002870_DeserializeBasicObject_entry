using System;

namespace Microsoft.SharePoint.Comments
{
	// Token: 0x02001172 RID: 4466
	internal class SPCommentException : Exception
	{
		// Token: 0x170035D0 RID: 13776
		// (get) Token: 0x0600B2EC RID: 45804 RVA: 0x0047DF07 File Offset: 0x0047C107
		// (set) Token: 0x0600B2ED RID: 45805 RVA: 0x0047DF0F File Offset: 0x0047C10F
		internal SPCommentErrorCode ErrorCode { get; private set; }

		// Token: 0x0600B2EE RID: 45806 RVA: 0x0047DF18 File Offset: 0x0047C118
		internal SPCommentException(string message, SPCommentErrorCode errorCode)
			: base(message)
		{
			this.ErrorCode = errorCode;
		}
	}
}
