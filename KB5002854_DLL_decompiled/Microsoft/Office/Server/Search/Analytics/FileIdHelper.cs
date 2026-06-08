using System;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Microsoft.Office.Server.Search.Analytics;

internal static class FileIdHelper
{
	private const int SizeOfGuid = 16;

	private const int CompositeIdLength = 34;

	private const int CompositeIdPrefixLength = 2;

	private const string CompositeIdPrefixV1 = "01";

	private const char Base64PadCharacter = '=';

	private const char Base64Character62 = '+';

	private const char Base64Character63 = '/';

	private const char Base64UrlCharacter62 = '-';

	private const char Base64UrlCharacter63 = '_';

	private const string DoubleBase64PadCharacter = "==";

	private const char DriveCompositeIdSeparator = ',';

	internal static string EncodeFileId(Guid siteId, Guid webId, Guid docId)
	{
		byte[] array = ComputeHashFromSiteIdWebId(siteId, webId);
		byte[] array2 = new byte[20];
		array.CopyTo(array2, 0);
		docId.ToByteArray().CopyTo(array2, 4);
		return "01" + Base32Encoding.ConvertToBase32(array2);
	}

	internal static Guid DecodeFileId(string id)
	{
		if (string.IsNullOrEmpty(id) || id.Length > 34)
		{
			return Guid.Empty;
		}
		string text = id.Substring(2, 32);
		byte[] source = Base32Encoding.ConvertFromBase32(text.ToUpperInvariant()).ToArray();
		return new Guid(source.Skip(4).Take(16).ToArray());
	}

	internal static string EncodeDriveId(Guid siteId, Guid webId, Guid docLibId)
	{
		string[] value = new string[3]
		{
			siteId.ToString(),
			webId.ToString(),
			docLibId.ToString()
		};
		string value2 = string.Join(','.ToString(CultureInfo.InvariantCulture), value);
		return Base64UrlEncode(value2);
	}

	internal static string[] DecodeDriveId(string id)
	{
		string text = Base64UrlDecode(id);
		string[] array = text.Split(',');
		if (array.Length != 3)
		{
			return null;
		}
		if (!Guid.TryParse(array[0], out var result))
		{
			return null;
		}
		if (!Guid.TryParse(array[1], out var result2))
		{
			return null;
		}
		if (!Guid.TryParse(array[2], out var result3))
		{
			return null;
		}
		return new string[3]
		{
			result.ToString(),
			result2.ToString(),
			result3.ToString()
		};
	}

	internal static string TrimBraces(string id)
	{
		return id.Replace("{", string.Empty).Replace("}", string.Empty);
	}

	internal static string Base64UrlEncode(string value)
	{
		string text = Convert.ToBase64String(Encoding.UTF8.GetBytes(value));
		text = text.Split('=')[0];
		text = text.Replace('+', '-');
		return text.Replace('/', '_');
	}

	private static string Base64UrlDecode(string value)
	{
		return Encoding.UTF8.GetString(FromBase64UrlEncodeString(value));
	}

	private static byte[] FromBase64UrlEncodeString(string value)
	{
		string text = value;
		text = text.Replace('-', '+');
		text = text.Replace('_', '/');
		switch (text.Length % 4)
		{
		case 2:
			text += "==";
			break;
		case 3:
			text += '=';
			break;
		}
		return Convert.FromBase64String(text);
	}

	private static uint ComputeHash(byte[] bytes)
	{
		uint num = 0u;
		using SHA256 sHA = SHA256.Create();
		byte[] array = sHA.ComputeHash(bytes);
		for (int i = 0; i < 4; i++)
		{
			num <<= 8;
			num |= array[i];
		}
		return num;
	}

	private static byte[] ComputeHashFromSiteIdWebId(Guid siteId, Guid webId)
	{
		byte[] array = new byte[32];
		siteId.ToByteArray().CopyTo(array, 0);
		webId.ToByteArray().CopyTo(array, 16);
		uint value = ComputeHash(array);
		return BitConverter.GetBytes(value);
	}
}
