using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using Microsoft.IdentityModel.S2S.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.MicroService;

internal static class PushChannelManager
{
	internal class RegisterResponse
	{
		public string Token { get; set; }

		public string ServerUrl { get; set; }

		public string WebhookUrl { get; set; }
	}

	private const string correlationIdHeaderName = "X-CorrelationId";

	private const string registerUrlFormat = "{0}/notifications/register";

	private const int RequestTimeoutInMs = 5000;

	public const string MicroServiceName = "push";

	private static readonly string[] PushChannelUrls = new string[11]
	{
		"-pushd.svc.ms", "-pushb.svc.ms", "-pushs.svc.ms", "-pushp.svc.ms", ".pushd.svc.ms", ".pushb.svc.ms", ".pushs.svc.ms", ".pushp.svc.ms", ".pushchannel.cloudapp.net", ".pushchanneldf.cloudapp.net",
		".pushchanneltst.cloudapp.net"
	};

	internal static string ServiceHostUrl
	{
		get
		{
			try
			{
				List<string> serviceEndpointUrlWithCookie = MicroServiceUtilities.GetServiceEndpointUrlWithCookie("push");
				if (serviceEndpointUrlWithCookie != null && serviceEndpointUrlWithCookie.Count > 0)
				{
					return serviceEndpointUrlWithCookie[0];
				}
				ULS.SendTraceTag(20456537u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "No PushChannel service host url was returened, use the default one");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20456538u, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "Failed to get PushChannel service host url: {0}", ex);
			}
			return DefaultServiceHostUrl;
		}
	}

	internal static string ServiceHostDnsUrl => ServiceHostUrl.Replace("-", ".");

	private static string DefaultServiceHostUrl
	{
		get
		{
			string sharePointEnvironment = MicroServiceUtilities.GetSharePointEnvironment();
			if (sharePointEnvironment.Length == 0)
			{
				return "https://centralus0-pushd.svc.ms";
			}
			switch (sharePointEnvironment)
			{
			case "test":
			case "edog":
				return "https://centralus0-pushd.svc.ms";
			case "spdf":
				return "https://northcentralus1-pushs.svc.ms";
			case "prodbubble":
				return "https://northcentralus1-pushb.svc.ms";
			default:
				return "https://northcentralus1-pushp.svc.ms";
			}
		}
	}

	public static bool IsPushChannelUrl(string url)
	{
		if (!Uri.TryCreate(url, UriKind.Absolute, out var result))
		{
			return false;
		}
		return IsPushChannelHost(result.Host);
	}

	private static bool IsRequestToPushChannel(HttpWebRequest request)
	{
		return IsPushChannelHost(request.Host);
	}

	private static bool IsPushChannelHost(string host)
	{
		return PushChannelUrls.FirstOrDefault((string url) => host.EndsWith(url)) != null;
	}

	public static RegisterResponse Register()
	{
		ULS.SendTraceTag(25236128u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Registering with PushChannel");
		WebResponse webResponse = null;
		try
		{
			Uri requestUri = new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/notifications/register", new object[1] { ServiceHostDnsUrl }));
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUri);
			httpWebRequest.Method = "GET";
			httpWebRequest.Timeout = 5000;
			AddAuthenticationToPushChannelRequest(httpWebRequest);
			webResponse = httpWebRequest.GetResponse();
			using StreamReader streamReader = new StreamReader(((HttpWebResponse)webResponse).GetResponseStream());
			string text = streamReader.ReadToEnd();
			return JsonConvert.DeserializeObject<RegisterResponse>(text);
		}
		catch (Exception ex)
		{
			if (ex is WebException ex2)
			{
				webResponse = ex2.Response;
			}
			ULS.SendTraceTag(25236129u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to register with PushChannel: {0}", ex.ToString());
		}
		finally
		{
			webResponse?.Dispose();
		}
		return null;
	}

	public static bool IsNotificationUrlValid(string notificationUrl)
	{
		ULS.SendTraceTag(25236130u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Validating a PushChannel notification url");
		WebResponse webResponse = null;
		try
		{
			Uri requestUri = new Uri(notificationUrl);
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(requestUri);
			httpWebRequest.Method = "HEAD";
			httpWebRequest.Timeout = 5000;
			webResponse = httpWebRequest.GetResponse();
			HttpStatusCode statusCode = ((HttpWebResponse)webResponse).StatusCode;
			ULS.SendTraceTag(25236131u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "PushChannel notification url status code: {0}", statusCode.ToString());
			if (statusCode == HttpStatusCode.OK)
			{
				return true;
			}
		}
		catch (Exception ex)
		{
			if (ex is WebException ex2)
			{
				webResponse = ex2.Response;
			}
			ULS.SendTraceTag(25236160u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to validate PushChannel notification url: {0}", ex.ToString());
		}
		finally
		{
			webResponse?.Dispose();
		}
		return false;
	}

	public static bool AddAuthenticationIfPushChannelRequest(HttpWebRequest request)
	{
		if (IsRequestToPushChannel(request))
		{
			ULS.SendTraceTag(22085859u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding authentication to the PushChannel request");
			AddAuthenticationToPushChannelRequest(request);
			return true;
		}
		return false;
	}

	private static void AddAuthenticationToPushChannelRequest(HttpWebRequest request)
	{
		MicroServiceUtilities.AddAuthentication(request);
		Guid guid = ULS.CorrelationGetVisibleID();
		if (guid != Guid.Empty)
		{
			request.Headers.Add("X-CorrelationId", guid.ToString());
		}
		if (request.Credentials is SPOAuth2BearerCredentials sPOAuth2BearerCredentials)
		{
			ULS.SendTraceTag(22085888u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Pre authenticating the PushChannel request");
			try
			{
				string bearerToken = sPOAuth2BearerCredentials.GetBearerToken(new HttpAuthenticationChallenge[1]
				{
					new HttpAuthenticationChallenge("Bearer")
				}, request);
				if (!string.IsNullOrEmpty(bearerToken))
				{
					string value = OAuth2ProtectedResourceUtility.WriteAuthorizationHeader(bearerToken);
					request.Credentials = null;
					request.Headers.Set(HttpRequestHeader.Authorization, value);
				}
				else
				{
					ULS.SendTraceTag(22085889u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Received empty bearer token");
				}
				return;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(22085890u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to retrieve bearer token for request: {0}", ex.ToString());
				return;
			}
		}
		ULS.SendTraceTag(22085891u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to pre authenticate the PushChannel request. Invalid Credentials object");
	}
}
