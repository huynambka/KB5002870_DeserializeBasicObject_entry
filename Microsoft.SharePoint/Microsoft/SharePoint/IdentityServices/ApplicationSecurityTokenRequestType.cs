using System;

namespace Microsoft.SharePoint.IdentityServices
{
	// Token: 0x02001B08 RID: 6920
	internal static class ApplicationSecurityTokenRequestType
	{
		// Token: 0x0400B6B8 RID: 46776
		internal const string ApplicationToken = "application/issue";

		// Token: 0x0400B6B9 RID: 46777
		internal const string DelegationToken = "delegation/issue";

		// Token: 0x0400B6BA RID: 46778
		internal const string AuthenticatorToken = "authenticator/issue";

		// Token: 0x0400B6BB RID: 46779
		internal const string LoopbackToken = "loopback/issue";

		// Token: 0x0400B6BC RID: 46780
		internal const string AppPlusUserWopiToken = "appplususerwopi/issue";

		// Token: 0x0400B6BD RID: 46781
		internal const string AppOnlyWopiToken = "apponlywopi/issue";

		// Token: 0x0400B6BE RID: 46782
		internal const string ImpersonationToken = "impersonation/issue";

		// Token: 0x0400B6BF RID: 46783
		internal const string PreAuthWopiToken = "preauthwopi/issue";

		// Token: 0x0400B6C0 RID: 46784
		internal const string ProofToken = "proof/issue";

		// Token: 0x0400B6C1 RID: 46785
		internal const string EstsToken = "ests/issue";

		// Token: 0x0400B6C2 RID: 46786
		internal const string CrossTenantToken = "crosstenant/issue";

		// Token: 0x0400B6C3 RID: 46787
		internal const string AssertionToken = "assertion/issue";
	}
}
