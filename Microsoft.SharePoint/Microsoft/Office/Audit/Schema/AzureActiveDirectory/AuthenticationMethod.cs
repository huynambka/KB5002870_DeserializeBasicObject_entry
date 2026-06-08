using System;

namespace Microsoft.Office.Audit.Schema.AzureActiveDirectory
{
	// Token: 0x020002DB RID: 731
	public enum AuthenticationMethod
	{
		// Token: 0x04001834 RID: 6196
		Min,
		// Token: 0x04001835 RID: 6197
		Password,
		// Token: 0x04001836 RID: 6198
		Digest,
		// Token: 0x04001837 RID: 6199
		ProxyAuth,
		// Token: 0x04001838 RID: 6200
		InfoCard,
		// Token: 0x04001839 RID: 6201
		DAToken,
		// Token: 0x0400183A RID: 6202
		Sha1RememberMyPassword,
		// Token: 0x0400183B RID: 6203
		LMPasswordHash,
		// Token: 0x0400183C RID: 6204
		ADFSFederatedToken,
		// Token: 0x0400183D RID: 6205
		EID,
		// Token: 0x0400183E RID: 6206
		DeviceID,
		// Token: 0x0400183F RID: 6207
		MD5,
		// Token: 0x04001840 RID: 6208
		EncProxyPasswordHash,
		// Token: 0x04001841 RID: 6209
		LWAFederation,
		// Token: 0x04001842 RID: 6210
		SHA1HashedPassword,
		// Token: 0x04001843 RID: 6211
		SecurePin,
		// Token: 0x04001844 RID: 6212
		SecurePinReset,
		// Token: 0x04001845 RID: 6213
		SAML20PostSimpleSign,
		// Token: 0x04001846 RID: 6214
		SAML20Post,
		// Token: 0x04001847 RID: 6215
		OneTimeCode
	}
}
