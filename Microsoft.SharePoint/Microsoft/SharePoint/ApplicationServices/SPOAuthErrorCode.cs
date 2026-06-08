using System;

namespace Microsoft.SharePoint.ApplicationServices
{
	// Token: 0x0200100E RID: 4110
	internal enum SPOAuthErrorCode
	{
		// Token: 0x04006021 RID: 24609
		None,
		// Token: 0x04006022 RID: 24610
		SslIsRequired = 3000000,
		// Token: 0x04006023 RID: 24611
		InvalidToken,
		// Token: 0x04006024 RID: 24612
		ExpiredToken,
		// Token: 0x04006025 RID: 24613
		InvalidAudienceUri,
		// Token: 0x04006026 RID: 24614
		InvalidSignature = 3000006,
		// Token: 0x04006027 RID: 24615
		InternalErrorOccured,
		// Token: 0x04006028 RID: 24616
		MissingTrustedForDelegationClaim = 3000010,
		// Token: 0x04006029 RID: 24617
		IssuerNameAndNameIdMismatch,
		// Token: 0x0400602A RID: 24618
		GenericException = 3001000,
		// Token: 0x0400602B RID: 24619
		NoUserFound,
		// Token: 0x0400602C RID: 24620
		MultipleUsersFound,
		// Token: 0x0400602D RID: 24621
		InvalidScope,
		// Token: 0x0400602E RID: 24622
		InvalidRole,
		// Token: 0x0400602F RID: 24623
		PolicyEnforced,
		// Token: 0x04006030 RID: 24624
		MissingAlgorithm = 3005004
	}
}
