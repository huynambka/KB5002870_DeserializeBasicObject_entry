using System;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Office.Web.Common.Async;

namespace Microsoft.Office.Web.Common.Util;

public static class MarketingEmailUtils
{
	private const string ConfigSettingUrl = "WelcomeEmailPIMServiceUrl";

	private const string UserAgent = "MSWAC";

	private const int MaxResponseLength = 65536;

	private const int TimeoutMilliseconds = 5000;

	private const int NumberOfAttempts = 3;

	public static void SendWelcomeEmail(string puid, string cid, string locale, OfficeApplicationId applicationId, bool inFlight, string userEmail)
	{
		Log.TraceTag(5822474u, (LogCategory)851, Log.Level.Info, "WelcomeEmail: verifying the input values");
		if (string.IsNullOrEmpty(puid))
		{
			Log.TraceTag(5822475u, (LogCategory)851, Log.Level.Info, "WelcomeEmail: Empty PUID value");
			return;
		}
		if (string.IsNullOrEmpty(cid))
		{
			Log.TraceTag(5822476u, (LogCategory)851, Log.Level.Info, "WelcomeEmail: Empty CID value");
			return;
		}
		if (string.IsNullOrEmpty(locale))
		{
			Log.TraceTag(5822477u, (LogCategory)851, Log.Level.Info, "WelcomeEmail: Empty locale value");
			return;
		}
		if (string.IsNullOrEmpty(userEmail))
		{
			Log.TraceTag(5822478u, (LogCategory)851, Log.Level.Info, "WelcomeEmail: Empty user email address value");
			return;
		}
		Log.TraceTag(5822479u, (LogCategory)851, Log.Level.Info, "WelcomeEmail: calling the internal function on a seperate thread");
		AsyncCorrelationHelper.RunInBackground(delegate
		{
			SendWelcomeEmailInternal(puid, cid, locale, applicationId, inFlight, userEmail);
		});
	}

	private static async void SendWelcomeEmailInternal(string puid, string cid, string locale, OfficeApplicationId applicationId, bool inFlight, string userEmail)
	{
		Log.TraceTag(5822480u, (LogCategory)851, Log.Level.Info, "Sending information to PIM service. User CID: {0}, Locale: {1}, Application ID: {2}, Welcome email flight status: {3}", cid, locale, applicationId, inFlight);
		checked
		{
			using MemoryStream responseStream = new MemoryStream();
			using MemoryStream requestStream = WritePayloadToRequestStream(puid, cid, locale, applicationId, inFlight, userEmail);
			for (int attempt = 1; attempt <= 3; attempt++)
			{
				Log.TraceTag(6050377u, (LogCategory)851, Log.Level.Info, "Attempt to make request to marketing email service. Try number: {0}. ", attempt);
				if (attempt > 1)
				{
					requestStream.Seek(0L, SeekOrigin.Begin);
					int num = attempt * 1000;
					Log.TraceTag(6050378u, (LogCategory)851, Log.Level.Info, "This is a retry. We will wait for {0} milliseconds before making the request.", num);
					await Task.Delay(num);
				}
				using HttpRequestAsync marketingRequestAsync = CreateMarketingEmailRequest(requestStream, responseStream);
				if (await MakeRequest(marketingRequestAsync))
				{
					Log.TraceTag(6050379u, (LogCategory)851, Log.Level.Info, "Request to marketing email service succeeded!");
					break;
				}
				Log.TraceTag(6050380u, (LogCategory)851, Log.Level.Info, "Request failed. It was attempt number {0}. Retries remaining: {1}", attempt, 3 - attempt);
			}
		}
	}

	private static async Task<bool> MakeRequest(HttpRequestAsync marketingRequestAsync)
	{
		try
		{
			Log.TraceTag(6050381u, (LogCategory)851, Log.Level.Info, "Making request to marketing email service.");
			HttpRequestAsyncResult httpRequestAsyncResult = await marketingRequestAsync.StartAsTask(null);
			Log.TraceTag(6050382u, (LogCategory)851, Log.Level.Info, "Request to marketing email service returned with status code: {0}.", httpRequestAsyncResult.StatusCode);
			return httpRequestAsyncResult.StatusCode == HttpStatusCode.OK;
		}
		catch (Exception exception)
		{
			ExceptionReporting.ReportExceptionTag(6050383u, (LogCategory)851, exception, "Request to send marketing email service failed");
		}
		return false;
	}

	private static HttpRequestAsync CreateMarketingEmailRequest(MemoryStream requestStream, MemoryStream responseStream)
	{
		string clusterSpecificValue = Config.GetClusterSpecificValue<string>("WelcomeEmailPIMServiceUrl", null);
		if (string.IsNullOrEmpty(clusterSpecificValue))
		{
			Log.TraceTag(6050384u, (LogCategory)851, Log.Level.Warning, "The marketing service url for this config is empty or null.");
			return null;
		}
		Log.TraceTag(6050385u, (LogCategory)851, Log.Level.Info, "Creating request to url: {0}", clusterSpecificValue);
		X509Certificate2 certificate = CertificateManager.GetCertificate("WAC2MODPIMCert");
		if (certificate != null)
		{
			Log.TraceTag(6050386u, (LogCategory)851, Log.Level.Info, "Obtained certificate.");
			HttpRequestAsync httpRequestAsync = null;
			HttpRequestAsync httpRequestAsync2 = null;
			try
			{
				httpRequestAsync = new HttpRequestAsync(clusterSpecificValue, "POST", new HttpRequestAsyncLogPrefix(HttpRequestCaller.MarketingEmailService, "PostUserSession"), null, null, null, null, null, "MSWAC", requestStream, checked((int)requestStream.Length), responseStream, 65536, 5000);
				httpRequestAsync.ClientCertificate = certificate;
				httpRequestAsync.ContentType = "application/json";
				httpRequestAsync.CacheLevel = HttpRequestCacheLevel.NoCacheNoStore;
				httpRequestAsync2 = httpRequestAsync;
				httpRequestAsync = null;
				return httpRequestAsync2;
			}
			finally
			{
				httpRequestAsync?.Dispose();
			}
		}
		Log.TraceTag(6050387u, (LogCategory)851, Log.Level.Info, "Failed to obtain certificate");
		return null;
	}

	public static MemoryStream WritePayloadToRequestStream(string puid, string cid, string locale, OfficeApplicationId applicationId, bool inFlight, string userEmail)
	{
		WelcomeEmailRequest welcomeEmailRequest = new WelcomeEmailRequest
		{
			Application = applicationId.ToString(),
			Cid = cid,
			Email = userEmail,
			Flight = inFlight,
			Locale = locale,
			Puid = puid
		};
		return new MemoryStream(Encoding.UTF8.GetBytes(welcomeEmailRequest.Serialize()), writable: false);
	}
}
