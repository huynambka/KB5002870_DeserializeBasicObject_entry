using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001745 RID: 5957
	internal sealed class WebPushRequestFactory
	{
		// Token: 0x0600F68C RID: 63116 RVA: 0x0060530C File Offset: 0x0060350C
		internal WebPushRequestFactory(ISPWnsConfigurationSettingsProvider settingsProvider)
		{
			this.m_settingsProvider = settingsProvider;
			this.m_keyCache = new Dictionary<string, ECDsaCng>();
		}

		// Token: 0x0600F68D RID: 63117 RVA: 0x00605328 File Offset: 0x00603528
		internal HttpWebRequest CreateWebRequest(WnsWebRequestTaskContext wnr)
		{
			Uri uri = new Uri(wnr.WnsChannel);
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(uri);
			httpWebRequest.Method = "POST";
			if (string.IsNullOrEmpty(wnr.WebPushAppServerPublicKey))
			{
				throw new ArgumentException("WebPushAppServerPublicKey is not set", "wnr");
			}
			ECDsaCng cachedKey = this.GetCachedKey(wnr.WebPushAppServerPublicKey);
			if (cachedKey == null)
			{
				throw new InvalidOperationException("WebPushAppServerPublicKey does not have a corresponding private key");
			}
			DateTime utcNow = DateTime.UtcNow;
			DateTime dateTime = utcNow.AddHours(12.0);
			string text = this.GenerateJwtToken(uri, utcNow, dateTime, cachedKey);
			httpWebRequest.Headers.Add("Authorization", "WebPush " + text);
			httpWebRequest.Headers.Add("TTL", Convert.ToString(EpochTime.GetIntDate(dateTime)));
			httpWebRequest.Headers.Add("Crypto-Key", "p256ecdsa=" + wnr.WebPushAppServerPublicKey);
			if (WnsRequestFactory.KillNewConnectionsForRetry)
			{
				httpWebRequest.KeepAlive = true;
			}
			else
			{
				httpWebRequest.KeepAlive = wnr.ConnectionFailureRetryCount == 0U;
			}
			WnsRequestFactory.ConfigureServicePointSettings(httpWebRequest);
			return httpWebRequest;
		}

		// Token: 0x0600F68E RID: 63118 RVA: 0x00605434 File Offset: 0x00603634
		internal void LogRequestHeaders(HttpWebRequest request)
		{
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			string text = request.Headers["TTL"];
			string text2 = request.Headers["Crypto-Key"];
			string text3 = request.Headers["Authorization"];
			if (text3 == null || !text3.StartsWith("WebPush "))
			{
				ULS.SendTraceTag(25216022U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Authorization header is missing or does not start with 'WebPush '.");
			}
			if (text2 == null || !text2.StartsWith("p256ecdsa="))
			{
				ULS.SendTraceTag(25216023U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Crypto-Key header is missing or does not start with 'p256ecdsa='.");
			}
			JwtSecurityToken jwtSecurityToken = new JwtSecurityToken(text3.Substring("WebPush ".Length));
			string text4 = jwtSecurityToken.EncodedHeader + "." + jwtSecurityToken.EncodedPayload;
			byte[] bytes = Encoding.UTF8.GetBytes(text4);
			bool flag = false;
			string text5 = text2.Substring("p256ecdsa=".Length);
			byte[] array = SPBase64UrlEncoder.DecodeBytes(text5);
			try
			{
				using (CngKey cngKey = WebPushRequestFactory.ImportCngKeyFromPublicKey(array))
				{
					using (ECDsaCng ecdsaCng = new ECDsaCng(cngKey))
					{
						string rawSignature = jwtSecurityToken.RawSignature;
						if (!string.IsNullOrEmpty(rawSignature))
						{
							byte[] array2 = SPBase64UrlEncoder.DecodeBytes(rawSignature);
							flag = ecdsaCng.VerifyData(bytes, array2);
						}
						else
						{
							ULS.SendTraceTag(25216024U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "WebPush Request - Signature is missing in JwtToken.");
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25252296U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "WebPush Signature Validation failed - {0}", new object[] { ex.ToString() });
			}
			ULS.SendTraceTag(25216025U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "WebPush Request Headers - [TTL={0}][Crypto-Key={1}][JwtToken={2}][JwtSignatureValid={3}].", new object[]
			{
				text ?? string.Empty,
				text2 ?? string.Empty,
				text4,
				flag
			});
		}

		// Token: 0x0600F68F RID: 63119 RVA: 0x0060563C File Offset: 0x0060383C
		private string GenerateJwtToken(Uri webpushChannelUri, DateTime creationTime, DateTime expirationTime, ECDsaCng ecdsacng)
		{
			string leftPart = webpushChannelUri.GetLeftPart(UriPartial.Authority);
			JwtPayload jwtPayload = new JwtPayload("http://sharepoint", leftPart, new List<Claim>(new Claim[]
			{
				new Claim("sub", "http://sharepoint")
			}), new DateTime?(creationTime), new DateTime?(expirationTime));
			JwtHeader jwtHeader = new JwtHeader();
			jwtHeader["alg"] = "ES256";
			jwtHeader["typ"] = "JWT";
			JwtSecurityToken jwtSecurityToken = new JwtSecurityToken(jwtHeader, jwtPayload);
			string text = string.Format("{0}.{1}", jwtSecurityToken.EncodedHeader, jwtSecurityToken.EncodedPayload);
			string text2 = SPBase64UrlEncoder.Encode(ecdsacng.SignData(Encoding.UTF8.GetBytes(text)));
			return string.Format("{0}.{1}", text, text2);
		}

		// Token: 0x0600F690 RID: 63120 RVA: 0x006056FC File Offset: 0x006038FC
		private ECDsaCng GetKey(string publicKey)
		{
			string webPushAppServerKey = this.m_settingsProvider.Settings.GetWebPushAppServerKey(publicKey);
			if (webPushAppServerKey == null)
			{
				return null;
			}
			byte[] array = SPBase64UrlEncoder.DecodeBytes(webPushAppServerKey);
			ECDsaCng ecdsaCng;
			using (CngKey cngKey = CngKey.Import(array, CngKeyBlobFormat.EccPrivateBlob))
			{
				ecdsaCng = new ECDsaCng(cngKey);
			}
			return ecdsaCng;
		}

		// Token: 0x0600F691 RID: 63121 RVA: 0x00605758 File Offset: 0x00603958
		private ECDsaCng GetCachedKey(string publicKey)
		{
			if (!this.m_keyCache.ContainsKey(publicKey))
			{
				lock (this)
				{
					if (!this.m_keyCache.ContainsKey(publicKey))
					{
						ECDsaCng key = this.GetKey(publicKey);
						if (key != null)
						{
							this.m_keyCache[publicKey] = key;
						}
					}
				}
			}
			return this.m_keyCache[publicKey];
		}

		// Token: 0x0600F692 RID: 63122 RVA: 0x006057D0 File Offset: 0x006039D0
		private static CngKey ImportCngKeyFromPublicKey(byte[] userKey)
		{
			byte[] array = WebPushRequestFactory.EcdsaKeyType.Concat<byte>(WebPushRequestFactory.EccKeyLength).Concat<byte>(userKey.Skip<byte>(1)).ToArray<byte>();
			return CngKey.Import(array, CngKeyBlobFormat.EccPublicBlob);
		}

		// Token: 0x0600F693 RID: 63123 RVA: 0x00605814 File Offset: 0x00603A14
		// Note: this type is marked as 'beforefieldinit'.
		static WebPushRequestFactory()
		{
			byte[] array = new byte[4];
			array[0] = 32;
			WebPushRequestFactory.EccKeyLength = array;
		}

		// Token: 0x04009931 RID: 39217
		private const int TTL_HOURS = 12;

		// Token: 0x04009932 RID: 39218
		private const string Issuer = "http://sharepoint";

		// Token: 0x04009933 RID: 39219
		private const string AuthZHeaderWebPushPrefix = "WebPush ";

		// Token: 0x04009934 RID: 39220
		private const string CryptoKeyHeader = "Crypto-Key";

		// Token: 0x04009935 RID: 39221
		private const string TtlHeader = "TTL";

		// Token: 0x04009936 RID: 39222
		private const string AuthorizationHeader = "Authorization";

		// Token: 0x04009937 RID: 39223
		private const string P256ECDSAKeyName = "p256ecdsa=";

		// Token: 0x04009938 RID: 39224
		private ISPWnsConfigurationSettingsProvider m_settingsProvider;

		// Token: 0x04009939 RID: 39225
		private Dictionary<string, ECDsaCng> m_keyCache;

		// Token: 0x0400993A RID: 39226
		private static readonly byte[] EcdsaKeyType = new byte[] { 69, 67, 83, 49 };

		// Token: 0x0400993B RID: 39227
		private static readonly byte[] EccKeyLength;
	}
}
