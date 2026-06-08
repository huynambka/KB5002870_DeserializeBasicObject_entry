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

namespace Microsoft.SharePoint.MicroService
{
	// Token: 0x02001D1A RID: 7450
	internal static class PushChannelManager
	{
		// Token: 0x1700596E RID: 22894
		// (get) Token: 0x060126CA RID: 75466 RVA: 0x007130FC File Offset: 0x007112FC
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
					ULS.SendTraceTag(20456537U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "No PushChannel service host url was returened, use the default one");
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20456538U, ULSCat.msoulscat_WSS_MicroServices, ULSTraceLevel.High, "Failed to get PushChannel service host url: {0}", new object[] { ex });
				}
				return PushChannelManager.DefaultServiceHostUrl;
			}
		}

		// Token: 0x1700596F RID: 22895
		// (get) Token: 0x060126CB RID: 75467 RVA: 0x00713180 File Offset: 0x00711380
		internal static string ServiceHostDnsUrl
		{
			get
			{
				return PushChannelManager.ServiceHostUrl.Replace("-", ".");
			}
		}

		// Token: 0x17005970 RID: 22896
		// (get) Token: 0x060126CC RID: 75468 RVA: 0x00713198 File Offset: 0x00711398
		private static string DefaultServiceHostUrl
		{
			get
			{
				string sharePointEnvironment = MicroServiceUtilities.GetSharePointEnvironment();
				if (sharePointEnvironment.Length == 0)
				{
					return "https://centralus0-pushd.svc.ms";
				}
				string text;
				if ((text = sharePointEnvironment) != null)
				{
					if (text == "test" || text == "edog")
					{
						return "https://centralus0-pushd.svc.ms";
					}
					if (text == "spdf")
					{
						return "https://northcentralus1-pushs.svc.ms";
					}
					if (text == "prodbubble")
					{
						return "https://northcentralus1-pushb.svc.ms";
					}
				}
				return "https://northcentralus1-pushp.svc.ms";
			}
		}

		// Token: 0x060126CD RID: 75469 RVA: 0x0071320C File Offset: 0x0071140C
		public static bool IsPushChannelUrl(string url)
		{
			Uri uri;
			return Uri.TryCreate(url, UriKind.Absolute, out uri) && PushChannelManager.IsPushChannelHost(uri.Host);
		}

		// Token: 0x060126CE RID: 75470 RVA: 0x00713231 File Offset: 0x00711431
		private static bool IsRequestToPushChannel(HttpWebRequest request)
		{
			return PushChannelManager.IsPushChannelHost(request.Host);
		}

		// Token: 0x060126CF RID: 75471 RVA: 0x00713254 File Offset: 0x00711454
		private static bool IsPushChannelHost(string host)
		{
			return PushChannelManager.PushChannelUrls.FirstOrDefault<string>((string url) => host.EndsWith(url)) != null;
		}

		// Token: 0x060126D0 RID: 75472 RVA: 0x0071328C File Offset: 0x0071148C
		public static PushChannelManager.RegisterResponse Register()
		{
			ULS.SendTraceTag(25236128U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Registering with PushChannel");
			WebResponse webResponse = null;
			try
			{
				Uri uri = new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/notifications/register", new object[] { PushChannelManager.ServiceHostDnsUrl }));
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(uri);
				httpWebRequest.Method = "GET";
				httpWebRequest.Timeout = 5000;
				PushChannelManager.AddAuthenticationToPushChannelRequest(httpWebRequest);
				webResponse = httpWebRequest.GetResponse();
				using (StreamReader streamReader = new StreamReader(((HttpWebResponse)webResponse).GetResponseStream()))
				{
					string text = streamReader.ReadToEnd();
					return JsonConvert.DeserializeObject<PushChannelManager.RegisterResponse>(text);
				}
			}
			catch (Exception ex)
			{
				WebException ex2 = ex as WebException;
				if (ex2 != null)
				{
					webResponse = ex2.Response;
				}
				ULS.SendTraceTag(25236129U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to register with PushChannel: {0}", new object[] { ex.ToString() });
			}
			finally
			{
				if (webResponse != null)
				{
					webResponse.Dispose();
				}
			}
			return null;
		}

		// Token: 0x060126D1 RID: 75473 RVA: 0x007133B4 File Offset: 0x007115B4
		public static bool IsNotificationUrlValid(string notificationUrl)
		{
			ULS.SendTraceTag(25236130U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Validating a PushChannel notification url");
			WebResponse webResponse = null;
			try
			{
				Uri uri = new Uri(notificationUrl);
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(uri);
				httpWebRequest.Method = "HEAD";
				httpWebRequest.Timeout = 5000;
				webResponse = httpWebRequest.GetResponse();
				HttpStatusCode statusCode = ((HttpWebResponse)webResponse).StatusCode;
				ULS.SendTraceTag(25236131U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "PushChannel notification url status code: {0}", new object[] { statusCode.ToString() });
				if (statusCode == HttpStatusCode.OK)
				{
					return true;
				}
			}
			catch (Exception ex)
			{
				WebException ex2 = ex as WebException;
				if (ex2 != null)
				{
					webResponse = ex2.Response;
				}
				ULS.SendTraceTag(25236160U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to validate PushChannel notification url: {0}", new object[] { ex.ToString() });
			}
			finally
			{
				if (webResponse != null)
				{
					webResponse.Dispose();
				}
			}
			return false;
		}

		// Token: 0x060126D2 RID: 75474 RVA: 0x007134C4 File Offset: 0x007116C4
		public static bool AddAuthenticationIfPushChannelRequest(HttpWebRequest request)
		{
			if (PushChannelManager.IsRequestToPushChannel(request))
			{
				ULS.SendTraceTag(22085859U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Adding authentication to the PushChannel request");
				PushChannelManager.AddAuthenticationToPushChannelRequest(request);
				return true;
			}
			return false;
		}

		// Token: 0x060126D3 RID: 75475 RVA: 0x007134F0 File Offset: 0x007116F0
		private static void AddAuthenticationToPushChannelRequest(HttpWebRequest request)
		{
			MicroServiceUtilities.AddAuthentication(request);
			Guid guid = ULS.CorrelationGetVisibleID();
			if (guid != Guid.Empty)
			{
				request.Headers.Add("X-CorrelationId", guid.ToString());
			}
			SPOAuth2BearerCredentials spoauth2BearerCredentials = request.Credentials as SPOAuth2BearerCredentials;
			if (spoauth2BearerCredentials != null)
			{
				ULS.SendTraceTag(22085888U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Pre authenticating the PushChannel request");
				try
				{
					string bearerToken = spoauth2BearerCredentials.GetBearerToken(new HttpAuthenticationChallenge[]
					{
						new HttpAuthenticationChallenge("Bearer")
					}, request);
					if (!string.IsNullOrEmpty(bearerToken))
					{
						string text = OAuth2ProtectedResourceUtility.WriteAuthorizationHeader(bearerToken);
						request.Credentials = null;
						request.Headers.Set(HttpRequestHeader.Authorization, text);
					}
					else
					{
						ULS.SendTraceTag(22085889U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Received empty bearer token");
					}
					return;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(22085890U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to retrieve bearer token for request: {0}", new object[] { ex.ToString() });
					return;
				}
			}
			ULS.SendTraceTag(22085891U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Failed to pre authenticate the PushChannel request. Invalid Credentials object");
		}

		// Token: 0x0400C27E RID: 49790
		private const string correlationIdHeaderName = "X-CorrelationId";

		// Token: 0x0400C27F RID: 49791
		private const string registerUrlFormat = "{0}/notifications/register";

		// Token: 0x0400C280 RID: 49792
		private const int RequestTimeoutInMs = 5000;

		// Token: 0x0400C281 RID: 49793
		public const string MicroServiceName = "push";

		// Token: 0x0400C282 RID: 49794
		private static readonly string[] PushChannelUrls = new string[]
		{
			"-pushd.svc.ms", "-pushb.svc.ms", "-pushs.svc.ms", "-pushp.svc.ms", ".pushd.svc.ms", ".pushb.svc.ms", ".pushs.svc.ms", ".pushp.svc.ms", ".pushchannel.cloudapp.net", ".pushchanneldf.cloudapp.net",
			".pushchanneltst.cloudapp.net"
		};

		// Token: 0x02001D1B RID: 7451
		internal class RegisterResponse
		{
			// Token: 0x17005971 RID: 22897
			// (get) Token: 0x060126D5 RID: 75477 RVA: 0x00713685 File Offset: 0x00711885
			// (set) Token: 0x060126D6 RID: 75478 RVA: 0x0071368D File Offset: 0x0071188D
			public string Token { get; set; }

			// Token: 0x17005972 RID: 22898
			// (get) Token: 0x060126D7 RID: 75479 RVA: 0x00713696 File Offset: 0x00711896
			// (set) Token: 0x060126D8 RID: 75480 RVA: 0x0071369E File Offset: 0x0071189E
			public string ServerUrl { get; set; }

			// Token: 0x17005973 RID: 22899
			// (get) Token: 0x060126D9 RID: 75481 RVA: 0x007136A7 File Offset: 0x007118A7
			// (set) Token: 0x060126DA RID: 75482 RVA: 0x007136AF File Offset: 0x007118AF
			public string WebhookUrl { get; set; }
		}
	}
}
