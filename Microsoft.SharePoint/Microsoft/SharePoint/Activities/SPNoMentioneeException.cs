using System;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000256 RID: 598
	internal class SPNoMentioneeException : SPException
	{
		// Token: 0x06001ED6 RID: 7894 RVA: 0x001D1E01 File Offset: 0x001D0001
		internal SPNoMentioneeException()
			: this("Attempted to insert AtMention activity without mentionee.")
		{
		}

		// Token: 0x06001ED7 RID: 7895 RVA: 0x001D1E0E File Offset: 0x001D000E
		internal SPNoMentioneeException(string message)
			: base(message)
		{
		}

		// Token: 0x04001543 RID: 5443
		private const string DefaultErrorMessage = "Attempted to insert AtMention activity without mentionee.";
	}
}
