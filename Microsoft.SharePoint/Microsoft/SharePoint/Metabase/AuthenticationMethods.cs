using System;

namespace Microsoft.SharePoint.Metabase
{
	// Token: 0x02002C2C RID: 11308
	[Flags]
	internal enum AuthenticationMethods
	{
		// Token: 0x04011F2D RID: 73517
		Undefined = 0,
		// Token: 0x04011F2E RID: 73518
		Anonymous = 1,
		// Token: 0x04011F2F RID: 73519
		Basic = 2,
		// Token: 0x04011F30 RID: 73520
		NTLM = 4,
		// Token: 0x04011F31 RID: 73521
		MD5 = 16,
		// Token: 0x04011F32 RID: 73522
		Passport = 64
	}
}
