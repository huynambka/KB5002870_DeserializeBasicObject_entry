using System;
using System.Security.Cryptography;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing;

internal sealed class SPShareTokenHandler
{
	private const int TokenLength = 17;

	private const int Base64AlignLength = 4;

	internal static string AcquireToken()
	{
		byte[] rawToken = AcquireTokenAsBytes();
		return ToUrlSafeBase64String(rawToken);
	}

	internal static byte[] AcquireTokenAsBytes()
	{
		try
		{
			using RNGCryptoServiceProvider rNGCryptoServiceProvider = new RNGCryptoServiceProvider();
			byte[] array = new byte[17];
			rNGCryptoServiceProvider.GetBytes(array);
			array[0] = 1;
			return array;
		}
		catch (CryptographicException ex)
		{
			ULS.SendExceptionTag(20502353u, ULSCat.msoulscat_WSS_Auth, ex, "SPShareTokenInfo.AcquireTokenAsBytes: CryptographicException while creating token.");
			throw;
		}
	}

	internal static SPShareTokenInfo ValidateToken(string token)
	{
		SPArgumentHelper.LogAndThrowOnEmpty(0u, ULSCat.msoulscat_WSS_Auth, "token", token);
		byte[] token2;
		try
		{
			token2 = FromUrlSafeBase64String(token);
		}
		catch (FormatException ex)
		{
			ULS.SendExceptionTag(20502354u, ULSCat.msoulscat_WSS_Auth, ex, "SPShareTokenInfo: ValidateToken: FormatException while converting from base64.");
			throw new InvalidOperationException();
		}
		return ValidateToken(token2);
	}

	internal static SPShareTokenInfo ValidateToken(byte[] token)
	{
		SPArgumentHelper.LogAndThrowOnNull(0u, ULSCat.msoulscat_WSS_Auth, "token", token);
		SPShareTokenInfo sPShareTokenInfo = null;
		if (token.Length != 17)
		{
			ULS.SendTraceTag(20502355u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "SPShareTokenHandler.ValidateToken: Invalid token, wrong length. Length: '{0}', ExpectedLength: '{1}'.", token.Length, 17);
			throw new InvalidOperationException();
		}
		byte b = token[0];
		if (b == 1)
		{
			SPShareTokenInfo sPShareTokenInfo2 = new SPShareTokenInfo();
			sPShareTokenInfo2.Type = SPShareTokenType.CryptoRandom16;
			sPShareTokenInfo2.Bytes = token;
			return sPShareTokenInfo2;
		}
		ULS.SendTraceTag(20502356u, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "SPShareTokenInfo: ValidateToken: Invalid token, unsupported version: '{0}'.", token[0]);
		throw new InvalidOperationException();
	}

	private static string ToUrlSafeBase64String(byte[] rawToken)
	{
		SPArgumentHelper.LogAndThrowOnNullOrEmpty(0u, ULSCat.msoulscat_WSS_Auth, "rawToken", rawToken);
		string text = Convert.ToBase64String(rawToken);
		text = text.Replace("+", "-");
		text = text.Replace("/", "_");
		return text.Replace("=", string.Empty);
	}

	private static byte[] FromUrlSafeBase64String(string token)
	{
		SPArgumentHelper.LogAndThrowOnEmpty(0u, ULSCat.msoulscat_WSS_Auth, "token", token);
		int num = (4 - token.Length % 4) % 4;
		token = token.Replace("-", "+");
		token = token.Replace("_", "/");
		token = token.PadRight(token.Length + num, '=');
		return Convert.FromBase64String(token);
	}
}
