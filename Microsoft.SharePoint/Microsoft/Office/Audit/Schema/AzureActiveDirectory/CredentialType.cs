using System;

namespace Microsoft.Office.Audit.Schema.AzureActiveDirectory
{
	// Token: 0x020002D9 RID: 729
	public enum CredentialType
	{
		// Token: 0x04001824 RID: 6180
		Other = -1,
		// Token: 0x04001825 RID: 6181
		Password,
		// Token: 0x04001826 RID: 6182
		MobilePhone,
		// Token: 0x04001827 RID: 6183
		SecretQuestion,
		// Token: 0x04001828 RID: 6184
		SecurePin,
		// Token: 0x04001829 RID: 6185
		SecurePinReset,
		// Token: 0x0400182A RID: 6186
		EasyID = 11,
		// Token: 0x0400182B RID: 6187
		PasswordIndexCredentialType = 14,
		// Token: 0x0400182C RID: 6188
		Device = 16,
		// Token: 0x0400182D RID: 6189
		ForeignRealmIndex
	}
}
