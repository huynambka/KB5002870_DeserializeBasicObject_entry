using System;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

internal class ServiceToServiceMsaOAuthRequest : IServiceToServiceMsaOAuthRequest
{
	private const string UserAgent = "MSWAC";

	private const int MaxResponseLength = 65536;

	private readonly string _endPointUrl;

	private readonly string _siteId;

	private readonly string _authPolicy;

	private readonly string _authScope;

	private readonly X509Certificate2 _certificate;

	private const int TimeoutMilliseconds = 5000;

	private const int ThresholdForExpiredToken = 30;

	internal ServiceToServiceMsaOAuthRequest(X509Certificate2 cert, string endPointUrl, string siteId, string authPolicy, string authScope)
	{
		_certificate = cert;
		_endPointUrl = endPointUrl;
		_siteId = siteId;
		_authPolicy = authPolicy;
		_authScope = authScope;
	}

	internal HttpRequestAsync CreateOauthRequest(MemoryStream requestStream, MemoryStream responseStream)
	{
		HttpRequestAsync httpRequestAsync = null;
		HttpRequestAsync httpRequestAsync2 = null;
		try
		{
			httpRequestAsync = new HttpRequestAsync(_endPointUrl, "POST", new HttpRequestAsyncLogPrefix(HttpRequestCaller.S2SAuth, "CreateOauthRequest"), null, null, null, null, null, "MSWAC", requestStream, checked((int)requestStream.Length), responseStream, 65536, 5000);
			httpRequestAsync.ClientCertificate = _certificate;
			httpRequestAsync.ContentType = "application/x-www-form-urlencoded";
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

	internal static MemoryStream CreateRequestStream(string siteId, string authScope, string authPolicy)
	{
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(string.Empty);
		nameValueCollection.Add("grant_type", "client_credentials");
		nameValueCollection.Add("client_id", siteId);
		nameValueCollection.Add("scope", $"{authScope}::{authPolicy}");
		return new MemoryStream(Encoding.UTF8.GetBytes(nameValueCollection.ToString()));
	}

	public async Task<S2SAuthToken> ExecuteRequest()
	{
		Log.TraceTag(8241755u, (LogCategory)840, Log.Level.Info, "Executing OAuth request");
		using MemoryStream responseStream = new MemoryStream();
		using (MemoryStream requestStream = CreateRequestStream(_siteId, _authScope, _authPolicy))
		{
			using HttpRequestAsync oAuthRequest = CreateOauthRequest(requestStream, responseStream);
			try
			{
				HttpRequestAsyncResult httpRequestAsyncResult = await oAuthRequest.StartAsTask(null);
				responseStream.Seek(0L, SeekOrigin.Begin);
				if (httpRequestAsyncResult.StatusCode != HttpStatusCode.OK)
				{
					Log.TraceTag(8241756u, (LogCategory)840, Log.Level.Warning, "Request failed: {0}", httpRequestAsyncResult.StatusCode);
					return null;
				}
				Log.TraceTag(8241757u, (LogCategory)840, Log.Level.Info, "Request to get oauth succeeded");
			}
			catch (Exception ex)
			{
				ExceptionReporting.ReportExceptionTag(8241758u, (LogCategory)840, ex, "Request to get access token failed");
				if (ExceptionUtils.IsFatalException(ex))
				{
					throw;
				}
				return null;
			}
			finally
			{
				oAuthRequest?.Dispose();
			}
		}
		return DeserializeResponse(responseStream);
	}

	internal static S2SAuthToken DeserializeResponse(Stream responseStream)
	{
		try
		{
			OAuthResponse oAuthResponse = (OAuthResponse)new DataContractJsonSerializer(typeof(OAuthResponse)).ReadObject(responseStream);
			if (oAuthResponse.AccessToken == null || oAuthResponse.ExpiresIn == 0)
			{
				Log.TraceTag(8241759u, (LogCategory)840, Log.Level.Error, "We got an invalid token AccessToken:{0} ExpiresIn:{1}", oAuthResponse.AccessToken, oAuthResponse.ExpiresIn);
				return null;
			}
			if (oAuthResponse.TokenType == null || string.Compare(oAuthResponse.TokenType, "bearer", StringComparison.OrdinalIgnoreCase) != 0)
			{
				Log.TraceTag(8241760u, (LogCategory)840, Log.Level.Error, "We were expecting a bearer token but got {0}", oAuthResponse.TokenType);
				return null;
			}
			int num = checked(oAuthResponse.ExpiresIn - 30);
			if (num < 0)
			{
				Log.TraceTag(8241761u, (LogCategory)840, Log.Level.Error, "Don't expect the access token to have a negative expiry");
			}
			return new S2SAuthToken(oAuthResponse.AccessToken, DateTime.UtcNow.Add(new TimeSpan(0, 0, num)));
		}
		catch (Exception ex)
		{
			responseStream.Seek(0L, SeekOrigin.Begin);
			string firstXCharsOfStream = StringUtils.GetFirstXCharsOfStream(responseStream, 150);
			ExceptionReporting.ReportExceptionTag(8241762u, (LogCategory)840, ex, "Fatal Exception when de-serializing oauth response: {0}", firstXCharsOfStream);
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			return null;
		}
	}
}
