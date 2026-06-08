using System;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.Utilities;

internal static class SPBase64UrlEncoder
{
	private static char Base64Character62 = '+';

	private static char Base64Character63 = '/';

	private static char Base64PadCharacter = '=';

	private static char Base64UrlCharacter62 = '-';

	private static char Base64UrlCharacter63 = '_';

	private static string DoubleBase64PadCharacter = string.Format(CultureInfo.InvariantCulture, "{0}{0}", new object[1] { Base64PadCharacter });

	public static Encoding TextEncoding = Encoding.UTF8;

	public static string Encode(byte[] arg)
	{
		if (arg == null)
		{
			throw new ArgumentNullException("arg");
		}
		string text = Convert.ToBase64String(arg).Split(Base64PadCharacter)[0];
		return text.Replace(Base64Character62, Base64UrlCharacter62).Replace(Base64Character63, Base64UrlCharacter63);
	}

	public static string Encode(string arg)
	{
		if (string.IsNullOrWhiteSpace(arg))
		{
			throw new ArgumentNullException("arg");
		}
		return Encode(TextEncoding.GetBytes(arg));
	}

	public static byte[] DecodeBytes(string arg)
	{
		string text = arg;
		text = text.Replace(Base64UrlCharacter62, Base64Character62);
		text = text.Replace(Base64UrlCharacter63, Base64Character63);
		switch (text.Length % 4)
		{
		case 2:
			text += DoubleBase64PadCharacter;
			break;
		case 3:
			text += Base64PadCharacter;
			break;
		default:
			throw new ArgumentException("Illegal base64url string!", arg);
		case 0:
			break;
		}
		return Convert.FromBase64String(text);
	}

	public static string Decode(string arg)
	{
		return TextEncoding.GetString(DecodeBytes(arg));
	}
}
