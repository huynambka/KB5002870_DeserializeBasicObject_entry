using System;

namespace Microsoft.Office.Audit.Schema.Monitoring
{
	// Token: 0x0200031A RID: 794
	[Flags]
	public enum UsageTokenType
	{
		// Token: 0x04001ADD RID: 6877
		None = 0,
		// Token: 0x04001ADE RID: 6878
		AuthCode = 1,
		// Token: 0x04001ADF RID: 6879
		IdToken = 2,
		// Token: 0x04001AE0 RID: 6880
		Jwt = 4,
		// Token: 0x04001AE1 RID: 6881
		Password = 8,
		// Token: 0x04001AE2 RID: 6882
		RefreshToken = 16,
		// Token: 0x04001AE3 RID: 6883
		Saml11 = 32,
		// Token: 0x04001AE4 RID: 6884
		Saml20 = 64,
		// Token: 0x04001AE5 RID: 6885
		Session = 128,
		// Token: 0x04001AE6 RID: 6886
		JwtBearer = 256,
		// Token: 0x04001AE7 RID: 6887
		NewGenerationCredentials = 512,
		// Token: 0x04001AE8 RID: 6888
		CompactTicket = 1024,
		// Token: 0x04001AE9 RID: 6889
		OfficeS2SAuthCode = 2048,
		// Token: 0x04001AEA RID: 6890
		OrgIdDaToken = 4096,
		// Token: 0x04001AEB RID: 6891
		UserCode = 8192
	}
}
