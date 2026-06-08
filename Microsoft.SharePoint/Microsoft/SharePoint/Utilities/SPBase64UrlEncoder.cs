using System;
using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FCC RID: 8140
	internal static class SPBase64UrlEncoder
	{
		// Token: 0x06014121 RID: 82209 RVA: 0x007C66AC File Offset: 0x007C48AC
		public static string Encode(byte[] arg)
		{
			if (arg == null)
			{
				throw new ArgumentNullException("arg");
			}
			string text = Convert.ToBase64String(arg).Split(new char[] { SPBase64UrlEncoder.Base64PadCharacter })[0];
			return text.Replace(SPBase64UrlEncoder.Base64Character62, SPBase64UrlEncoder.Base64UrlCharacter62).Replace(SPBase64UrlEncoder.Base64Character63, SPBase64UrlEncoder.Base64UrlCharacter63);
		}

		// Token: 0x06014122 RID: 82210 RVA: 0x007C6704 File Offset: 0x007C4904
		public static string Encode(string arg)
		{
			if (string.IsNullOrWhiteSpace(arg))
			{
				throw new ArgumentNullException("arg");
			}
			return SPBase64UrlEncoder.Encode(SPBase64UrlEncoder.TextEncoding.GetBytes(arg));
		}

		// Token: 0x06014123 RID: 82211 RVA: 0x007C672C File Offset: 0x007C492C
		public static byte[] DecodeBytes(string arg)
		{
			string text = arg.Replace(SPBase64UrlEncoder.Base64UrlCharacter62, SPBase64UrlEncoder.Base64Character62);
			text = text.Replace(SPBase64UrlEncoder.Base64UrlCharacter63, SPBase64UrlEncoder.Base64Character63);
			switch (text.Length % 4)
			{
			case 0:
				goto IL_0072;
			case 2:
				text += SPBase64UrlEncoder.DoubleBase64PadCharacter;
				goto IL_0072;
			case 3:
				text += SPBase64UrlEncoder.Base64PadCharacter;
				goto IL_0072;
			}
			throw new ArgumentException("Illegal base64url string!", arg);
			IL_0072:
			return Convert.FromBase64String(text);
		}

		// Token: 0x06014124 RID: 82212 RVA: 0x007C67B1 File Offset: 0x007C49B1
		public static string Decode(string arg)
		{
			return SPBase64UrlEncoder.TextEncoding.GetString(SPBase64UrlEncoder.DecodeBytes(arg));
		}

		// Token: 0x0400D245 RID: 53829
		private static char Base64Character62 = '+';

		// Token: 0x0400D246 RID: 53830
		private static char Base64Character63 = '/';

		// Token: 0x0400D247 RID: 53831
		private static char Base64PadCharacter = '=';

		// Token: 0x0400D248 RID: 53832
		private static char Base64UrlCharacter62 = '-';

		// Token: 0x0400D249 RID: 53833
		private static char Base64UrlCharacter63 = '_';

		// Token: 0x0400D24A RID: 53834
		private static string DoubleBase64PadCharacter = string.Format(CultureInfo.InvariantCulture, "{0}{0}", new object[] { SPBase64UrlEncoder.Base64PadCharacter });

		// Token: 0x0400D24B RID: 53835
		public static Encoding TextEncoding = Encoding.UTF8;
	}
}
