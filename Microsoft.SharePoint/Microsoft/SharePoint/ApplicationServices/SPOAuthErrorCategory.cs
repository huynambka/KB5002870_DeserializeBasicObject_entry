using System;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x0200100D RID: 4109
	internal static class SPOAuthErrorCategory
	{
		// Token: 0x04006019 RID: 24601
		public const string InvalidRequest = "invalid_request";

		// Token: 0x0400601A RID: 24602
		public const string InvalidClient = "invalid_client";

		// Token: 0x0400601B RID: 24603
		public const string InvalidGrant = "invalid_grant";

		// Token: 0x0400601C RID: 24604
		public const string UnauthorizedClient = "unauthorized_client";

		// Token: 0x0400601D RID: 24605
		public const string UnauthorizedGrantType = "unsupported_grant_type";

		// Token: 0x0400601E RID: 24606
		public const string InvalidScope = "invalid_scope";

		// Token: 0x0400601F RID: 24607
		public const string PolicyEnforced = "policy_enforced";
	}
}
