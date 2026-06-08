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

namespace Microsoft.SharePoint;

internal class SPWnsAuthorizationTokenProvider : ISPWnsAuthTokenProvider
{
	[DataContract]
	private class OAuthToken
	{
		[DataMember(Name = "access_token")]
		public string AccessToken { get; set; }

		[DataMember(Name = "token_type")]
		public string TokenType { get; set; }
	}

	private const int c_AuthTimeout = 10000;

	private static string s_strToken;

	private static ISPReaderWriterLock s_tokenLock = SPReaderWriterLock.Create("Wns AuthToken Lock", ULSCat.msoulscat_WSS_Alerts, 10000, LockRecursionPolicy.NoRecursion, 5000);

	private SPWnsConfigurationSettingsProvider m_wnsSettingsProvider;

	internal SPWnsAuthorizationTokenProvider(SPWnsConfigurationSettingsProvider settingsProvider)
	{
		if (settingsProvider == null)
		{
			throw new ArgumentNullException("settingsProvider");
		}
		m_wnsSettingsProvider = settingsProvider;
	}

	private OAuthToken GetOAuthTokenFromJson(string jsonString)
	{
		using MemoryStream stream = new MemoryStream(Encoding.Unicode.GetBytes(jsonString));
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(OAuthToken));
		return (OAuthToken)dataContractJsonSerializer.ReadObject(stream);
	}

	private string CreateAuthorizationToken()
	{
		string result = null;
		using (new SPMonitoredScope("Create Wns AuthToken", 10000u))
		{
			try
			{
				ISPWnsConfigurationSettings settings = m_wnsSettingsProvider.Settings;
				string data = string.Format(CultureInfo.InvariantCulture, "grant_type=client_credentials&client_id={0}&scope={1}", new object[2]
				{
					SPEncode.UrlEncode(settings.ClientIdInternal),
					SPEncode.UrlEncode(settings.ChannelScopeInternal)
				});
				string text = null;
				using (SPHttpWebClient sPHttpWebClient = new SPHttpWebClient())
				{
					sPHttpWebClient.ClientCertificate = settings.Certificate;
					sPHttpWebClient.Timeout = 10000;
					sPHttpWebClient.CachePolicy = new RequestCachePolicy(RequestCacheLevel.NoCacheNoStore);
					sPHttpWebClient.Headers.Add(HttpRequestHeader.ContentType, "application/x-www-form-urlencoded");
					text = sPHttpWebClient.UploadString(settings.AuthTokenUrlInternal, data);
				}
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new InvalidOperationException("Missing or incorrect token response");
				}
				OAuthToken oAuthTokenFromJson = GetOAuthTokenFromJson(text);
				if (oAuthTokenFromJson == null || string.IsNullOrWhiteSpace(oAuthTokenFromJson.AccessToken) || string.IsNullOrWhiteSpace(oAuthTokenFromJson.TokenType) || !StringComparer.OrdinalIgnoreCase.Equals("Bearer", oAuthTokenFromJson.TokenType))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Missing or incorrect token type {0}", new object[1] { (oAuthTokenFromJson != null && oAuthTokenFromJson.TokenType != null) ? oAuthTokenFromJson.TokenType : "NULL" }));
				}
				result = oAuthTokenFromJson.AccessToken;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4478726u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.High, "Error fetching Wns authorization token. {0}", ex);
			}
		}
		return result;
	}

	public string GetAuthorizationToken()
	{
		string text = null;
		using (s_tokenLock.AcquireReaderLock())
		{
			text = s_strToken;
		}
		if (text == null)
		{
			using (s_tokenLock.AcquireWriterLock())
			{
				if (s_strToken == null)
				{
					s_strToken = CreateAuthorizationToken();
				}
				text = s_strToken;
			}
		}
		return text;
	}

	public void ClearAuthorizationToken(string strTokenToClear)
	{
		bool flag = false;
		ULS.SendTraceTag(4478727u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Medium, "Clearing Wns auth token.");
		using (s_tokenLock.AcquireReaderLock())
		{
			if (s_strToken != null && StringComparer.OrdinalIgnoreCase.Equals(s_strToken, strTokenToClear))
			{
				flag = true;
			}
		}
		if (flag)
		{
			using (s_tokenLock.AcquireWriterLock())
			{
				s_strToken = null;
			}
		}
	}
}
