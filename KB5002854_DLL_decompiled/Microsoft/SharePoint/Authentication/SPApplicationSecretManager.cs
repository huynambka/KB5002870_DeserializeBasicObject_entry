using System;
using System.Security;
using System.Security.Cryptography;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Authentication;

internal static class SPApplicationSecretManager
{
	internal const int DefaultSecretLength = 32;

	internal static SecureString GenerateSecret(int length)
	{
		using RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create();
		byte[] array = new byte[length];
		randomNumberGenerator.GetBytes(array);
		string strIn = Convert.ToBase64String(array);
		return SPSecureString.FromString(strIn);
	}
}
