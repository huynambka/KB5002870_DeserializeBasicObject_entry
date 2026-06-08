using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200173C RID: 5948
	internal class SPWnsAuthorizationTokenProvider : ISPWnsAuthTokenProvider
	{
		// Token: 0x0600F63E RID: 63038 RVA: 0x00603D1E File Offset: 0x00601F1E
		internal SPWnsAuthorizationTokenProvider(SPWnsConfigurationSettingsProvider settingsProvider)
		{
			if (settingsProvider == null)
			{
				throw new ArgumentNullException("settingsProvider");
			}
			this.m_wnsSettingsProvider = settingsProvider;
		}

		// Token: 0x0600F63F RID: 63039 RVA: 0x00603D3C File Offset: 0x00601F3C
		private SPWnsAuthorizationTokenProvider.OAuthToken GetOAuthTokenFromJson(string jsonString)
		{
			SPWnsAuthorizationTokenProvider.OAuthToken oauthToken2;
			using (MemoryStream memoryStream = new MemoryStream(Encoding.Unicode.GetBytes(jsonString)))
			{
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(SPWnsAuthorizationTokenProvider.OAuthToken));
				SPWnsAuthorizationTokenProvider.OAuthToken oauthToken = (SPWnsAuthorizationTokenProvider.OAuthToken)dataContractJsonSerializer.ReadObject(memoryStream);
				oauthToken2 = oauthToken;
			}
			return oauthToken2;
		}

		// Token: 0x0600F640 RID: 63040 RVA: 0x00603D98 File Offset: 0x00601F98
		private string CreateAuthorizationToken()
		{
			string text = null;
			using (new SPMonitoredScope("Create Wns AuthToken", 10000U, new ISPScopedPerformanceMonitor[0]))
			{
				try
				{
					ISPWnsConfigurationSettings settings = this.m_wnsSettingsProvider.Settings;
					string text2 = string.Format(CultureInfo.InvariantCulture, "grant_type=client_credentials&client_id={0}&scope={1}", new object[]
					{
						SPEncode.UrlEncode(settings.ClientIdInternal),
						SPEncode.UrlEncode(settings.ChannelScopeInternal)
					});
					string text3 = null;
					using (SPHttpWebClient sphttpWebClient = new SPHttpWebClient())
					{
						sphttpWebClient.ClientCertificate = settings.Certificate;
						sphttpWebClient.Timeout = 10000;
						sphttpWebClient.CachePolicy = new RequestCachePolicy(RequestCacheLevel.NoCacheNoStore);
						sphttpWebClient.Headers.Add(HttpRequestHeader.ContentType, "application/x-www-form-urlencoded");
						text3 = sphttpWebClient.UploadString(settings.AuthTokenUrlInternal, text2);
					}
					if (string.IsNullOrWhiteSpace(text3))
					{
						throw new InvalidOperationException("Missing or incorrect token response");
					}
					SPWnsAuthorizationTokenProvider.OAuthToken oauthTokenFromJson = this.GetOAuthTokenFromJson(text3);
					if (oauthTokenFromJson == null || string.IsNullOrWhiteSpace(oauthTokenFromJson.AccessToken) || string.IsNullOrWhiteSpace(oauthTokenFromJson.TokenType) || !StringComparer.OrdinalIgnoreCase.Equals("Bearer", oauthTokenFromJson.TokenType))
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Missing or incorrect token type {0}", new object[] { (oauthTokenFromJson != null && oauthTokenFromJson.TokenType != null) ? oauthTokenFromJson.TokenType : "NULL" }));
					}
					text = oauthTokenFromJson.AccessToken;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4478726U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Error fetching Wns authorization token. {0}", new object[] { ex });
				}
			}
			return text;
		}

		// Token: 0x0600F641 RID: 63041 RVA: 0x00603F84 File Offset: 0x00602184
		public string GetAuthorizationToken()
		{
			string text = null;
			using (SPWnsAuthorizationTokenProvider.s_tokenLock.AcquireReaderLock())
			{
				text = SPWnsAuthorizationTokenProvider.s_strToken;
			}
			if (text == null)
			{
				using (SPWnsAuthorizationTokenProvider.s_tokenLock.AcquireWriterLock())
				{
					if (SPWnsAuthorizationTokenProvider.s_strToken == null)
					{
						SPWnsAuthorizationTokenProvider.s_strToken = this.CreateAuthorizationToken();
					}
					text = SPWnsAuthorizationTokenProvider.s_strToken;
				}
			}
			return text;
		}

		// Token: 0x0600F642 RID: 63042 RVA: 0x00604000 File Offset: 0x00602200
		public void ClearAuthorizationToken(string strTokenToClear)
		{
			bool flag = false;
			ULS.SendTraceTag(4478727U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Clearing Wns auth token.");
			using (SPWnsAuthorizationTokenProvider.s_tokenLock.AcquireReaderLock())
			{
				if (SPWnsAuthorizationTokenProvider.s_strToken != null && StringComparer.OrdinalIgnoreCase.Equals(SPWnsAuthorizationTokenProvider.s_strToken, strTokenToClear))
				{
					flag = true;
				}
			}
			if (flag)
			{
				using (SPWnsAuthorizationTokenProvider.s_tokenLock.AcquireWriterLock())
				{
					SPWnsAuthorizationTokenProvider.s_strToken = null;
				}
			}
		}

		// Token: 0x04009909 RID: 39177
		private const int c_AuthTimeout = 10000;

		// Token: 0x0400990A RID: 39178
		private static string s_strToken;

		// Token: 0x0400990B RID: 39179
		private static ISPReaderWriterLock s_tokenLock = SPReaderWriterLock.Create("Wns AuthToken Lock", ULSCat.msoulscat_WSS_Alerts, 10000, LockRecursionPolicy.NoRecursion, 5000);

		// Token: 0x0400990C RID: 39180
		private SPWnsConfigurationSettingsProvider m_wnsSettingsProvider;

		// Token: 0x0200173D RID: 5949
		[DataContract]
		private class OAuthToken
		{
			// Token: 0x17004C06 RID: 19462
			// (get) Token: 0x0600F644 RID: 63044 RVA: 0x006040B5 File Offset: 0x006022B5
			// (set) Token: 0x0600F645 RID: 63045 RVA: 0x006040BD File Offset: 0x006022BD
			[DataMember(Name = "access_token")]
			public string AccessToken { get; set; }

			// Token: 0x17004C07 RID: 19463
			// (get) Token: 0x0600F646 RID: 63046 RVA: 0x006040C6 File Offset: 0x006022C6
			// (set) Token: 0x0600F647 RID: 63047 RVA: 0x006040CE File Offset: 0x006022CE
			[DataMember(Name = "token_type")]
			public string TokenType { get; set; }
		}
	}
}
