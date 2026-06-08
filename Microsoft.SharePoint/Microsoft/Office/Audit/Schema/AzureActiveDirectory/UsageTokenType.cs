using System;

namespace Microsoft.Office.Audit.Schema.AzureActiveDirectory
{
	// Token: 0x020002DD RID: 733
	[Flags]
	public enum UsageTokenType
	{
		// Token: 0x0400184C RID: 6220
		None = 0,
		// Token: 0x0400184D RID: 6221
		AuthCode = 1,
		// Token: 0x0400184E RID: 6222
		IdToken = 2,
		// Token: 0x0400184F RID: 6223
		Jwt = 4,
		// Token: 0x04001850 RID: 6224
		Password = 8,
		// Token: 0x04001851 RID: 6225
		RefreshToken = 16,
		// Token: 0x04001852 RID: 6226
		Saml11 = 32,
		// Token: 0x04001853 RID: 6227
		Saml20 = 64,
		// Token: 0x04001854 RID: 6228
		Session = 128,
		// Token: 0x04001855 RID: 6229
		JwtBearer = 256,
		// Token: 0x04001856 RID: 6230
		NewGenerationCredentials = 512,
		// Token: 0x04001857 RID: 6231
		CompactTicket = 1024,
		// Token: 0x04001858 RID: 6232
		OfficeS2SAuthCode = 2048,
		// Token: 0x04001859 RID: 6233
		OrgIdDaToken = 4096,
		// Token: 0x0400185A RID: 6234
		UserCode = 8192
	}
}
