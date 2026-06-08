using System;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001EAF RID: 7855
	internal static class SPShareTokenConverter
	{
		// Token: 0x06013721 RID: 79649 RVA: 0x0077CD34 File Offset: 0x0077AF34
		internal static byte[] GetAuthKeyBytesFromString(string authKey)
		{
			return SPShareTokenConverter.FromUrlSafeBase64String(authKey);
		}

		// Token: 0x06013722 RID: 79650 RVA: 0x0077CD4C File Offset: 0x0077AF4C
		internal static string GetAuthKeyStringFromBytes(byte[] authKeyBytes)
		{
			return SPShareTokenConverter.ToUrlSafeBase64String(authKeyBytes);
		}

		// Token: 0x06013723 RID: 79651 RVA: 0x0077CD64 File Offset: 0x0077AF64
		internal static string GetShareToken(SPSharedObjectType objectType, Guid objectUniqueId, string authKey)
		{
			byte[] array = SPShareTokenConverter.FromUrlSafeBase64String(authKey);
			return SPShareTokenConverter.GetShareToken(objectType, objectUniqueId, array);
		}

		// Token: 0x06013724 RID: 79652 RVA: 0x0077CD80 File Offset: 0x0077AF80
		internal static string GetShareToken(SPSharedObjectType objectType, Guid objectUniqueId, byte[] authKeyBytes)
		{
			byte[] array = objectUniqueId.ToByteArray();
			if (authKeyBytes.Length != 17)
			{
				ULS.SendTraceTag(20509889U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareTokenConverter.GetValuesFromShareToken: authKeyBytes is invalid");
				return null;
			}
			int num = 1 + array.Length + authKeyBytes.Length;
			byte[] array2 = new byte[num];
			int num2 = 0;
			byte b = 16;
			byte b2 = (byte)objectType;
			array2[num2++] = b | b2;
			array.CopyTo(array2, num2);
			num2 += array.Length;
			authKeyBytes.CopyTo(array2, num2);
			return SPShareTokenConverter.ToUrlSafeBase64String(array2);
		}

		// Token: 0x06013725 RID: 79653 RVA: 0x0077CDFC File Offset: 0x0077AFFC
		internal static bool GetValuesFromShareToken(string shareToken, out SPSharedObjectType objectType, out Guid objectUniqueId, out string authKey)
		{
			objectType = SPSharedObjectType.Unknown;
			objectUniqueId = Guid.Empty;
			authKey = string.Empty;
			byte[] array = null;
			if (SPShareTokenConverter.GetValuesFromShareToken(shareToken, out objectType, out objectUniqueId, out array))
			{
				authKey = SPShareTokenConverter.ToUrlSafeBase64String(array);
				return true;
			}
			return false;
		}

		// Token: 0x06013726 RID: 79654 RVA: 0x0077CE38 File Offset: 0x0077B038
		internal static bool GetValuesFromShareToken(string shareToken, out SPSharedObjectType objectType, out Guid objectUniqueId, out byte[] authKeyBytes)
		{
			objectType = SPSharedObjectType.Unknown;
			objectUniqueId = Guid.Empty;
			authKeyBytes = null;
			byte[] array = SPShareTokenConverter.FromUrlSafeBase64String(shareToken);
			int num = 1;
			int num2 = 16;
			int num3 = 17;
			if (array.Length != num + num2 + num3)
			{
				ULS.SendTraceTag(20509890U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareTokenConverter.GetValuesFromShareToken: share token has incorrect length");
				return false;
			}
			int num4 = 0;
			byte b = array[num4] & 240;
			if (b != 16)
			{
				ULS.SendTraceTag(20509891U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPShareTokenConverter.GetValuesFromShareToken: share token has unknown version");
				return false;
			}
			byte b2 = array[num4] & 15;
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

		// Token: 0x06013727 RID: 79655 RVA: 0x0077CF08 File Offset: 0x0077B108
		private static string ToUrlSafeBase64String(byte[] rawBytes)
		{
			if (rawBytes == null || rawBytes.Length == 0)
			{
				throw new ArgumentNullException("rawBytes");
			}
			string text = Convert.ToBase64String(rawBytes);
			return text.Replace("+", "-").Replace("/", "_").Replace("=", string.Empty);
		}

		// Token: 0x06013728 RID: 79656 RVA: 0x0077CF60 File Offset: 0x0077B160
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

		// Token: 0x0400CAD9 RID: 51929
		private const int AuthKeyLengthInToken = 17;

		// Token: 0x0400CADA RID: 51930
		private const int Base64AlignLength = 4;
	}
}
