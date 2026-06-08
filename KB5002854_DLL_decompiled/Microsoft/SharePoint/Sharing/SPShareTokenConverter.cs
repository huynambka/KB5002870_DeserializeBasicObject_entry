using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing;

internal static class SPShareTokenConverter
{
	private const int AuthKeyLengthInToken = 17;

	private const int Base64AlignLength = 4;

	internal static byte[] GetAuthKeyBytesFromString(string authKey)
	{
		return FromUrlSafeBase64String(authKey);
	}

	internal static string GetAuthKeyStringFromBytes(byte[] authKeyBytes)
	{
		return ToUrlSafeBase64String(authKeyBytes);
	}

	internal static string GetShareToken(SPSharedObjectType objectType, Guid objectUniqueId, string authKey)
	{
		byte[] authKeyBytes = FromUrlSafeBase64String(authKey);
		return GetShareToken(objectType, objectUniqueId, authKeyBytes);
	}

	internal static string GetShareToken(SPSharedObjectType objectType, Guid objectUniqueId, byte[] authKeyBytes)
	{
		byte[] array = objectUniqueId.ToByteArray();
		if (authKeyBytes.Length != 17)
		{
			ULS.SendTraceTag(20509889u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareTokenConverter.GetValuesFromShareToken: authKeyBytes is invalid");
			return null;
		}
		int num = 1 + array.Length + authKeyBytes.Length;
		byte[] array2 = new byte[num];
		int num2 = 0;
		byte b = 16;
		byte b2 = (byte)objectType;
		array2[num2++] = (byte)(b | b2);
		array.CopyTo(array2, num2);
		num2 += array.Length;
		authKeyBytes.CopyTo(array2, num2);
		return ToUrlSafeBase64String(array2);
	}

	internal static bool GetValuesFromShareToken(string shareToken, out SPSharedObjectType objectType, out Guid objectUniqueId, out string authKey)
	{
		objectType = SPSharedObjectType.Unknown;
		objectUniqueId = Guid.Empty;
		authKey = string.Empty;
		byte[] authKeyBytes = null;
		if (GetValuesFromShareToken(shareToken, out objectType, out objectUniqueId, out authKeyBytes))
		{
			authKey = ToUrlSafeBase64String(authKeyBytes);
			return true;
		}
		return false;
	}

	internal static bool GetValuesFromShareToken(string shareToken, out SPSharedObjectType objectType, out Guid objectUniqueId, out byte[] authKeyBytes)
	{
		objectType = SPSharedObjectType.Unknown;
		objectUniqueId = Guid.Empty;
		authKeyBytes = null;
		byte[] array = FromUrlSafeBase64String(shareToken);
		int num = 1;
		int num2 = 16;
		int num3 = 17;
		if (array.Length != num + num2 + num3)
		{
			ULS.SendTraceTag(20509890u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareTokenConverter.GetValuesFromShareToken: share token has incorrect length");
			return false;
		}
		int num4 = 0;
		byte b = (byte)(array[num4] & 0xF0);
		if (b != 16)
		{
			ULS.SendTraceTag(20509891u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareTokenConverter.GetValuesFromShareToken: share token has unknown version");
			return false;
		}
		byte b2 = (byte)(array[num4] & 0xF);
		num4++;
		objectType = (SPSharedObjectType)b2;
		byte[] array2 = new byte[num2];
		Array.Copy(array, num4, array2, 0, num2);
		num4 += num2;
		objectUniqueId = new Guid(array2);
		authKeyBytes = new byte[num3];
		Array.Copy(array, num4, authKeyBytes, 0, num3);
		return true;
	}

	private static string ToUrlSafeBase64String(byte[] rawBytes)
	{
		if (rawBytes == null || rawBytes.Length == 0)
		{
			throw new ArgumentNullException("rawBytes");
		}
		string text = Convert.ToBase64String(rawBytes);
		return text.Replace("+", "-").Replace("/", "_").Replace("=", string.Empty);
	}

	private static byte[] FromUrlSafeBase64String(string token)
	{
		if (string.IsNullOrWhiteSpace(token))
		{
			throw new ArgumentNullException("token");
		}
		int num = (4 - token.Length % 4) % 4;
		token = token.Replace("-", "+").Replace("_", "/").PadRight(token.Length + num, '=');
		return Convert.FromBase64String(token);
	}
}
