using System;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x02001005 RID: 4101
	internal static class SPLoopbackTokenConstants
	{
		// Token: 0x04005FFA RID: 24570
		public const string ProofTokenHeader = "X-PROOF_TOKEN";

		// Token: 0x04005FFB RID: 24571
		public const string UserIdServerVariableName = "LoopbackUserId";

		// Token: 0x04005FFC RID: 24572
		public static readonly TimeSpan TimestampMaximumSkew = new TimeSpan(0, 20, 0);
	}
}
