using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033A2 RID: 13218
	internal static class WebPushAppServerPublicKeyUtility
	{
		// Token: 0x0601EF46 RID: 126790 RVA: 0x00AABB88 File Offset: 0x00AA9D88
		public static string ToChannelCreateFormat(string webPushAppServerPublicKey)
		{
			if (string.IsNullOrEmpty(webPushAppServerPublicKey))
			{
				throw new ArgumentNullException("webPushAppServerPublicKey");
			}
			if (SPKillSwitch.IsActivated(WebPushAppServerPublicKeyUtility.UseUnifiedBase64UrlEncoder, "10/12/2017", "Unify the user of encoder."))
			{
				return Convert.ToBase64String(WebPushAppServerPublicKeyUtility.Base64UrlEncoder.DecodeBytes(webPushAppServerPublicKey));
			}
			return Convert.ToBase64String(SPBase64UrlEncoder.DecodeBytes(webPushAppServerPublicKey));
		}

		// Token: 0x0601EF47 RID: 126791 RVA: 0x00AABBD8 File Offset: 0x00AA9DD8
		public static string FromChannelCreateFormat(string channelCreationFormatKey)
		{
			if (string.IsNullOrEmpty(channelCreationFormatKey))
			{
				throw new ArgumentNullException("channelCreationFormatKey");
			}
			if (SPKillSwitch.IsActivated(WebPushAppServerPublicKeyUtility.UseUnifiedBase64UrlEncoder, "10/12/2017", "Unify the user of encoder."))
			{
				return WebPushAppServerPublicKeyUtility.Base64UrlEncoder.Encode(Convert.FromBase64String(channelCreationFormatKey));
			}
			return SPBase64UrlEncoder.Encode(Convert.FromBase64String(channelCreationFormatKey));
		}

		// Token: 0x040198DA RID: 104666
		private static readonly Guid UseUnifiedBase64UrlEncoder = new Guid("A2B4BCA6-1306-4616-8367-3913CA9DAC20");

		// Token: 0x020033A3 RID: 13219
		[Obsolete("Please use SPBase64UrlEncoder.")]
		internal static class Base64UrlEncoder
		{
			// Token: 0x0601EF49 RID: 126793 RVA: 0x00AABC38 File Offset: 0x00AA9E38
			public static string Encode(byte[] arg)
			{
				if (arg == null)
				{
					throw new ArgumentNullException("arg");
				}
				string text = Convert.ToBase64String(arg).Split(new char[] { WebPushAppServerPublicKeyUtility.Base64UrlEncoder.Base64PadCharacter })[0];
				return text.Replace(WebPushAppServerPublicKeyUtility.Base64UrlEncoder.Base64Character62, WebPushAppServerPublicKeyUtility.Base64UrlEncoder.Base64UrlCharacter62).Replace(WebPushAppServerPublicKeyUtility.Base64UrlEncoder.Base64Character63, WebPushAppServerPublicKeyUtility.Base64UrlEncoder.Base64UrlCharacter63);
			}

			// Token: 0x0601EF4A RID: 126794 RVA: 0x00AABC90 File Offset: 0x00AA9E90
			public static string Encode(string arg)
			{
				if (string.IsNullOrWhiteSpace(arg))
				{
					throw new ArgumentNullException("arg");
				}
				return WebPushAppServerPublicKeyUtility.Base64UrlEncoder.Encode(WebPushAppServerPublicKeyUtility.Base64UrlEncoder.TextEncoding.GetBytes(arg));
			}

			// Token: 0x0601EF4B RID: 126795 RVA: 0x00AABCB8 File Offset: 0x00AA9EB8
			public static byte[] DecodeBytes(string arg)
			{
				string text = arg.Replace(WebPushAppServerPublicKeyUtility.Base64UrlEncoder.Base64UrlCharacter62, WebPushAppServerPublicKeyUtility.Base64UrlEncoder.Base64Character62);
				text = text.Replace(WebPushAppServerPublicKeyUtility.Base64UrlEncoder.Base64UrlCharacter63, WebPushAppServerPublicKeyUtility.Base64UrlEncoder.Base64Character63);
				switch (text.Length % 4)
				{
				case 0:
					goto IL_0072;
				case 2:
					text += WebPushAppServerPublicKeyUtility.Base64UrlEncoder.DoubleBase64PadCharacter;
					goto IL_0072;
				case 3:
					text += WebPushAppServerPublicKeyUtility.Base64UrlEncoder.Base64PadCharacter;
					goto IL_0072;
				}
				throw new ArgumentException("Illegal base64url string!", arg);
				IL_0072:
				return Convert.FromBase64String(text);
			}

			// Token: 0x0601EF4C RID: 126796 RVA: 0x00AABD3D File Offset: 0x00AA9F3D
			public static string Decode(string arg)
			{
				return WebPushAppServerPublicKeyUtility.Base64UrlEncoder.TextEncoding.GetString(WebPushAppServerPublicKeyUtility.Base64UrlEncoder.DecodeBytes(arg));
			}

			// Token: 0x040198DB RID: 104667
			private static char Base64Character62 = '+';

			// Token: 0x040198DC RID: 104668
			private static char Base64Character63 = '/';

			// Token: 0x040198DD RID: 104669
			private static char Base64PadCharacter = '=';

			// Token: 0x040198DE RID: 104670
			private static char Base64UrlCharacter62 = '-';

			// Token: 0x040198DF RID: 104671
			private static char Base64UrlCharacter63 = '_';

			// Token: 0x040198E0 RID: 104672
			private static string DoubleBase64PadCharacter = string.Format(CultureInfo.InvariantCulture, "{0}{0}", new object[] { WebPushAppServerPublicKeyUtility.Base64UrlEncoder.Base64PadCharacter });

			// Token: 0x040198E1 RID: 104673
			public static Encoding TextEncoding = Encoding.UTF8;
		}
	}
}
