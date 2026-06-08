using System;
using System.Security.Cryptography;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001B82 RID: 7042
	internal sealed class SPShareTokenHandler
	{
		// Token: 0x060118AA RID: 71850 RVA: 0x006CEBC8 File Offset: 0x006CCDC8
		internal static string AcquireToken()
		{
			byte[] array = SPShareTokenHandler.AcquireTokenAsBytes();
			return SPShareTokenHandler.ToUrlSafeBase64String(array);
		}

		// Token: 0x060118AB RID: 71851 RVA: 0x006CEBE4 File Offset: 0x006CCDE4
		internal static byte[] AcquireTokenAsBytes()
		{
			byte[] array2;
			try
			{
				using (RNGCryptoServiceProvider rngcryptoServiceProvider = new RNGCryptoServiceProvider())
				{
					byte[] array = new byte[17];
					rngcryptoServiceProvider.GetBytes(array);
					array[0] = 1;
					array2 = array;
				}
			}
			catch (CryptographicException ex)
			{
				ULS.SendExceptionTag(20502353U, ULSCat.msoulscat_WSS_Auth, ex, "SPShareTokenInfo.AcquireTokenAsBytes: CryptographicException while creating token.", new object[0]);
				throw;
			}
			return array2;
		}

		// Token: 0x060118AC RID: 71852 RVA: 0x006CEC54 File Offset: 0x006CCE54
		internal static SPShareTokenInfo ValidateToken(string token)
		{
			SPArgumentHelper.LogAndThrowOnEmpty(0U, ULSCat.msoulscat_WSS_Auth, "token", token);
			byte[] array;
			try
			{
				array = SPShareTokenHandler.FromUrlSafeBase64String(token);
			}
			catch (FormatException ex)
			{
				ULS.SendExceptionTag(20502354U, ULSCat.msoulscat_WSS_Auth, ex, "SPShareTokenInfo: ValidateToken: FormatException while converting from base64.", new object[0]);
				throw new InvalidOperationException();
			}
			return SPShareTokenHandler.ValidateToken(array);
		}

		// Token: 0x060118AD RID: 71853 RVA: 0x006CECB4 File Offset: 0x006CCEB4
		internal static SPShareTokenInfo ValidateToken(byte[] token)
		{
			SPArgumentHelper.LogAndThrowOnNull(0U, ULSCat.msoulscat_WSS_Auth, "token", token);
			if (token.Length != 17)
			{
				ULS.SendTraceTag(20502355U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "SPShareTokenHandler.ValidateToken: Invalid token, wrong length. Length: '{0}', ExpectedLength: '{1}'.", new object[] { token.Length, 17 });
				throw new InvalidOperationException();
			}
			byte b = token[0];
			if (b == 1)
			{
				return new SPShareTokenInfo
				{
					Type = SPShareTokenType.CryptoRandom16,
					Bytes = token
				};
			}
			ULS.SendTraceTag(20502356U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "SPShareTokenInfo: ValidateToken: Invalid token, unsupported version: '{0}'.", new object[] { token[0] });
			throw new InvalidOperationException();
		}

		// Token: 0x060118AE RID: 71854 RVA: 0x006CED68 File Offset: 0x006CCF68
		private static string ToUrlSafeBase64String(byte[] rawToken)
		{
			SPArgumentHelper.LogAndThrowOnNullOrEmpty<byte>(0U, ULSCat.msoulscat_WSS_Auth, "rawToken", rawToken);
			string text = Convert.ToBase64String(rawToken);
			text = text.Replace("+", "-");
			text = text.Replace("/", "_");
			return text.Replace("=", string.Empty);
		}

		// Token: 0x060118AF RID: 71855 RVA: 0x006CEDC4 File Offset: 0x006CCFC4
		private static byte[] FromUrlSafeBase64String(string token)
		{
			SPArgumentHelper.LogAndThrowOnEmpty(0U, ULSCat.msoulscat_WSS_Auth, "token", token);
			int num = (4 - token.Length % 4) % 4;
			token = token.Replace("-", "+");
			token = token.Replace("_", "/");
			token = token.PadRight(token.Length + num, '=');
			return Convert.FromBase64String(token);
		}

		// Token: 0x0400B8A8 RID: 47272
		private const int TokenLength = 17;

		// Token: 0x0400B8A9 RID: 47273
		private const int Base64AlignLength = 4;
	}
}
