using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal static class WebPushAppServerPublicKeyUtility
{
	[Obsolete("Please use SPBase64UrlEncoder.")]
	internal static class Base64UrlEncoder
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

	private static readonly Guid UseUnifiedBase64UrlEncoder = new Guid("A2B4BCA6-1306-4616-8367-3913CA9DAC20");

	public static string ToChannelCreateFormat(string webPushAppServerPublicKey)
	{
		if (string.IsNullOrEmpty(webPushAppServerPublicKey))
		{
			throw new ArgumentNullException("webPushAppServerPublicKey");
		}
		if (SPKillSwitch.IsActivated(UseUnifiedBase64UrlEncoder, "10/12/2017", "Unify the user of encoder."))
		{
			return Convert.ToBase64String(Base64UrlEncoder.DecodeBytes(webPushAppServerPublicKey));
		}
		return Convert.ToBase64String(SPBase64UrlEncoder.DecodeBytes(webPushAppServerPublicKey));
	}

	public static string FromChannelCreateFormat(string channelCreationFormatKey)
	{
		if (string.IsNullOrEmpty(channelCreationFormatKey))
		{
			throw new ArgumentNullException("channelCreationFormatKey");
		}
		if (SPKillSwitch.IsActivated(UseUnifiedBase64UrlEncoder, "10/12/2017", "Unify the user of encoder."))
		{
			return Base64UrlEncoder.Encode(Convert.FromBase64String(channelCreationFormatKey));
		}
		return SPBase64UrlEncoder.Encode(Convert.FromBase64String(channelCreationFormatKey));
	}
}
