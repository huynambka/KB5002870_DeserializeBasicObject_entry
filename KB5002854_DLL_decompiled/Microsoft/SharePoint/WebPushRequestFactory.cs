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

namespace Microsoft.SharePoint;

internal sealed class WebPushRequestFactory
{
	private const int TTL_HOURS = 12;

	private const string Issuer = "http://sharepoint";

	private const string AuthZHeaderWebPushPrefix = "WebPush ";

	private const string CryptoKeyHeader = "Crypto-Key";

	private const string TtlHeader = "TTL";

	private const string AuthorizationHeader = "Authorization";

	private const string P256ECDSAKeyName = "p256ecdsa=";

	private ISPWnsConfigurationSettingsProvider m_settingsProvider;

	private Dictionary<string, ECDsaCng> m_keyCache;

	private static readonly byte[] EcdsaKeyType = new byte[4] { 69, 67, 83, 49 };

	private static readonly byte[] EccKeyLength = new byte[4] { 32, 0, 0, 0 };

	internal WebPushRequestFactory(ISPWnsConfigurationSettingsProvider settingsProvider)
	{
		m_settingsProvider = settingsProvider;
		m_keyCache = new Dictionary<string, ECDsaCng>();
	}

	internal HttpWebRequest CreateWebRequest(WnsWebRequestTaskContext wnr)
	{
		Uri uri = new Uri(wnr.WnsChannel);
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(uri);
		httpWebRequest.Method = "POST";
		if (string.IsNullOrEmpty(wnr.WebPushAppServerPublicKey))
		{
			throw new ArgumentException("WebPushAppServerPublicKey is not set", "wnr");
		}
		ECDsaCng cachedKey = GetCachedKey(wnr.WebPushAppServerPublicKey);
		if (cachedKey == null)
		{
			throw new InvalidOperationException("WebPushAppServerPublicKey does not have a corresponding private key");
		}
		DateTime utcNow = DateTime.UtcNow;
		DateTime dateTime = utcNow.AddHours(12.0);
		string text = GenerateJwtToken(uri, utcNow, dateTime, cachedKey);
		httpWebRequest.Headers.Add("Authorization", "WebPush " + text);
		httpWebRequest.Headers.Add("TTL", Convert.ToString(EpochTime.GetIntDate(dateTime)));
		httpWebRequest.Headers.Add("Crypto-Key", "p256ecdsa=" + wnr.WebPushAppServerPublicKey);
		if (WnsRequestFactory.KillNewConnectionsForRetry)
		{
			httpWebRequest.KeepAlive = true;
		}
		else
		{
			httpWebRequest.KeepAlive = wnr.ConnectionFailureRetryCount == 0;
		}
		WnsRequestFactory.ConfigureServicePointSettings(httpWebRequest);
		return httpWebRequest;
	}

	internal void LogRequestHeaders(HttpWebRequest request)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		if (request == null)
		{
			throw new ArgumentNullException("request");
		}
		string text = request.Headers["TTL"];
		string text2 = request.Headers["Crypto-Key"];
		string text3 = request.Headers["Authorization"];
		if (text3 == null || !text3.StartsWith("WebPush "))
		{
			ULS.SendTraceTag(25216022u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Authorization header is missing or does not start with 'WebPush '.");
		}
		if (text2 == null || !text2.StartsWith("p256ecdsa="))
		{
			ULS.SendTraceTag(25216023u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Crypto-Key header is missing or does not start with 'p256ecdsa='.");
		}
		JwtSecurityToken val = new JwtSecurityToken(text3.Substring("WebPush ".Length));
		string text4 = val.EncodedHeader + "." + val.EncodedPayload;
		byte[] bytes = Encoding.UTF8.GetBytes(text4);
		bool flag = false;
		string arg = text2.Substring("p256ecdsa=".Length);
		byte[] userKey = SPBase64UrlEncoder.DecodeBytes(arg);
		try
		{
			using CngKey key = ImportCngKeyFromPublicKey(userKey);
			using ECDsaCng eCDsaCng = new ECDsaCng(key);
			string rawSignature = val.RawSignature;
			if (!string.IsNullOrEmpty(rawSignature))
			{
				byte[] signature = SPBase64UrlEncoder.DecodeBytes(rawSignature);
				flag = eCDsaCng.VerifyData(bytes, signature);
			}
			else
			{
				ULS.SendTraceTag(25216024u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "WebPush Request - Signature is missing in JwtToken.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(25252296u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "WebPush Signature Validation failed - {0}", ex.ToString());
		}
		ULS.SendTraceTag(25216025u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "WebPush Request Headers - [TTL={0}][Crypto-Key={1}][JwtToken={2}][JwtSignatureValid={3}].", text ?? string.Empty, text2 ?? string.Empty, text4, flag);
	}

	private string GenerateJwtToken(Uri webpushChannelUri, DateTime creationTime, DateTime expirationTime, ECDsaCng ecdsacng)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		string leftPart = webpushChannelUri.GetLeftPart(UriPartial.Authority);
		JwtPayload val = new JwtPayload("http://sharepoint", leftPart, (IEnumerable<Claim>)new List<Claim>(new Claim[1]
		{
			new Claim("sub", "http://sharepoint")
		}), (DateTime?)creationTime, (DateTime?)expirationTime);
		JwtHeader val2 = new JwtHeader();
		((Dictionary<string, object>)(object)val2)["alg"] = "ES256";
		((Dictionary<string, object>)(object)val2)["typ"] = "JWT";
		JwtSecurityToken val3 = new JwtSecurityToken(val2, val);
		string text = $"{val3.EncodedHeader}.{val3.EncodedPayload}";
		string arg = SPBase64UrlEncoder.Encode(ecdsacng.SignData(Encoding.UTF8.GetBytes(text)));
		return $"{text}.{arg}";
	}

	private ECDsaCng GetKey(string publicKey)
	{
		string webPushAppServerKey = m_settingsProvider.Settings.GetWebPushAppServerKey(publicKey);
		if (webPushAppServerKey == null)
		{
			return null;
		}
		byte[] keyBlob = SPBase64UrlEncoder.DecodeBytes(webPushAppServerKey);
		using CngKey key = CngKey.Import(keyBlob, CngKeyBlobFormat.EccPrivateBlob);
		return new ECDsaCng(key);
	}

	private ECDsaCng GetCachedKey(string publicKey)
	{
		if (!m_keyCache.ContainsKey(publicKey))
		{
			lock (this)
			{
				if (!m_keyCache.ContainsKey(publicKey))
				{
					ECDsaCng key = GetKey(publicKey);
					if (key != null)
					{
						m_keyCache[publicKey] = key;
					}
				}
			}
		}
		return m_keyCache[publicKey];
	}

	private static CngKey ImportCngKeyFromPublicKey(byte[] userKey)
	{
		byte[] keyBlob = EcdsaKeyType.Concat(EccKeyLength).Concat(userKey.Skip(1)).ToArray();
		return CngKey.Import(keyBlob, CngKeyBlobFormat.EccPublicBlob);
	}
}
