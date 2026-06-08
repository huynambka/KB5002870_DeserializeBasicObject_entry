using System;
using System.Security;
using System.Security.Cryptography;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Authentication
{
	// Token: 0x0200102D RID: 4141
	internal static class SPApplicationSecretManager
	{
		// Token: 0x0600A743 RID: 42819 RVA: 0x0043C000 File Offset: 0x0043A200
		internal static SecureString GenerateSecret(int length)
		{
			SecureString secureString;
			using (RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create())
			{
				byte[] array = new byte[length];
				randomNumberGenerator.GetBytes(array);
				string text = Convert.ToBase64String(array);
				secureString = SPSecureString.FromString(text);
			}
			return secureString;
		}

		// Token: 0x040060AE RID: 24750
		internal const int DefaultSecretLength = 32;
	}
}
