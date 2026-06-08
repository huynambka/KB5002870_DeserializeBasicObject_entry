using System;
using System.Collections.Generic;
using System.Data.Services.Client;
using System.Diagnostics;
using System.IdentityModel.Tokens;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Clients.ActiveDirectory;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Analytics;

internal static class SpoToOlsAuthentication
{
	private class ExchangeOnlineDomainUriLock
	{
	}

	internal const int MillisecondsToWaitInSemaphoreQueue = 300000;

	internal const string OfficeGraphActionsBehavior = "OfficeGraphActions";

	internal const string OfficeGraphActionsV2Behavior = "OfficeGraphActionsv2";

	internal const string OlsPreferenceAppliedHeader = "Preference-Applied";

	private const string OlsPreferHeader = "Prefer";

	private const string OlsPreferHeaderValueAncient = "exchange.behavior=\"OfficeGraphActions\"";

	private const string OlsPreferHeaderValue = "exchange.behavior=\"OfficeGraphActions,EhamJitProvisioning\"";

	private const string OlsPreferHeaderValueV2 = "exchange.behavior=\"OfficeGraphActions,OfficeGraphActionsv2,EhamJitProvisioning\"";

	private static readonly Guid S2OEhamJitProvisioningKillSwitch = new Guid("671c5bb3-fdae-4e88-949c-9d9c8d27d311");

	private static readonly Guid StaticExchangeOnlineDomainKillSwitch = new Guid("CE7B5FFA-D87F-4E9D-815B-793E03832A4E");

	private static readonly Guid OfficeGraphActionsV2KillSwitch = new Guid("9a1cf1af-51e1-4db8-9bc6-a17139c3a32a");

	internal static readonly string EdogOfficeGraphCertThumbprint = "2A36772D5C0456716B4A0D1997EF90316CBA2A1A";

	internal static readonly string OfficeGraphCertThumbprintKey = "Certificate_OfficeGraph_PrimaryCertThumbprint";

	internal static readonly string ExchangeOnlineDomainKey = "ExternalService_ExchangeOnlineDomain";

	internal static readonly string ExchangeOnlineDomainFallbackUrl = "https://sdfpilot.outlook.com";

	internal static readonly string AadAuthorityInstanceUriKey = "Security_AadAuthorityInstanceUrl";

	internal static readonly string AadAuthorityInstanceFallbackUrl = "https://login.windows-ppe.net";

	internal static readonly string ClientId = "b4114287-89e4-4209-bd99-b7d4919bcf64";

	internal static readonly string OfficeDelveAppId = "b4114287-89e4-4209-bd99-b7d4919bcf64";

	internal static readonly string OfficeGraphAppId = "ba23cd2a-306c-48f2-9d62-d3ecd372dfe4";

	internal static readonly string ExoScopes = "Files.ReadWrite.All Privilege.SkipClientAccessRules";

	internal static readonly string NewExoScopes = "Files.ReadWrite.All Privilege.SkipClientAccessRules";

	internal static readonly int MaxAttempts = 2;

	internal static int PostToOlsTimeoutSeconds = 30;

	internal static readonly int MaxConnectionIdleTimeMs = 60000;

	internal static HttpClient PostToOlsHttpClient;

	private static readonly ExchangeOnlineDomainUriLock ExchangeOnlineDomainUriLockInstance = new ExchangeOnlineDomainUriLock();

	private static Uri exchangeOnlineDomainUri;

	private static object lockObj = new object();

	private static Uri ExchangeOnlineDomainUri
	{
		get
		{
			lock (ExchangeOnlineDomainUriLockInstance)
			{
				return exchangeOnlineDomainUri;
			}
		}
		set
		{
			lock (ExchangeOnlineDomainUriLockInstance)
			{
				exchangeOnlineDomainUri = value;
			}
		}
	}

	private static string GetClientAppId()
	{
		return OfficeGraphAppId;
	}

	internal static string GetCertificateThumbprint()
	{
		SPFarm local = SPFarm.Local;
		if (!((SPPersistedObject)(object)local != (SPPersistedObject)null))
		{
			return null;
		}
		return local.InitializationSettings.GetValue<string>(OfficeGraphCertThumbprintKey);
	}

	internal static Uri GetExchangeOnlineDomainUri(out bool isFallback)
	{
		isFallback = false;
		Uri uri = ExchangeOnlineDomainUri;
		if (uri != null)
		{
			return uri;
		}
		SPFarm local = SPFarm.Local;
		string value = local.InitializationSettings.GetValue<string>(ExchangeOnlineDomainKey);
		try
		{
			Uri uri2 = new UriBuilder("https", value).Uri;
			if (SPKillSwitch.IsActivated(StaticExchangeOnlineDomainKillSwitch, "2017-09-15", "SPOOLS"))
			{
				return uri2;
			}
			ExchangeOnlineDomainUri = uri2;
			return uri2;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9315273u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "[S2O] ExchangeOnlineDomain URI parsing failed for retrieved setting: '{0}'. Using fallback URI '{1}'. Exception '{2}'.", value, ExchangeOnlineDomainFallbackUrl, ex);
		}
		isFallback = true;
		return new Uri(ExchangeOnlineDomainFallbackUrl);
	}

	internal static Uri GetAadUri(out bool isFallback)
	{
		isFallback = false;
		SPFarm local = SPFarm.Local;
		string value = local.InitializationSettings.GetValue<string>(AadAuthorityInstanceUriKey);
		try
		{
			return new Uri(value);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9315274u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "[S2O] AAD URI parsing failed for retrieved setting: '{0}'. Using fallback URI '{1}'. Exception '{2}'.", value, AadAuthorityInstanceFallbackUrl, ex);
		}
		isFallback = true;
		return new Uri(AadAuthorityInstanceFallbackUrl);
	}

	internal static X509Certificate2 GetCertificate(string certificateThumbprint)
	{
		X509Store x509Store = new X509Store(StoreName.My, StoreLocation.LocalMachine);
		try
		{
			x509Store.Open(OpenFlags.ReadOnly);
			X509Certificate2Collection x509Certificate2Collection = x509Store.Certificates.Find(X509FindType.FindByThumbprint, certificateThumbprint, validOnly: false);
			return (x509Certificate2Collection.Count == 0) ? null : x509Certificate2Collection[0];
		}
		finally
		{
			x509Store.Close();
		}
	}

	internal static async Task<Tuple<AppTokenInfo, int>> GetAppTokenWithRetriesAsync(string authorityUrl, X509Certificate2 certificate, Uri azureActiveDirectoryUri, Uri resourceUri, int baselineDelayMs, Guid correlationId)
	{
		return await InvokeOperationWithRetry(async () => await GetAppTokenAsync(authorityUrl, certificate, azureActiveDirectoryUri, resourceUri, correlationId), "GetAppTokenAsync", baselineDelayMs, MaxAttempts, correlationId).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal static async Task<AppTokenInfo> GetAppTokenAsync(string authorityUrl, X509Certificate2 certificate, Uri azureActiveDirectoryUri, Uri resourceUri, Guid correlationId)
	{
		Uri authority = (string.IsNullOrEmpty(authorityUrl) ? new Uri(azureActiveDirectoryUri, "common") : new Uri(azureActiveDirectoryUri, authorityUrl));
		AuthenticationContext authenticationContext = new AuthenticationContext(authority.ToString(), true);
		if (certificate == null)
		{
			ULS.SendTraceTag(17957903u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "[S2O] Certificate not found");
			throw new CertificateNotFoundException();
		}
		ClientAssertionCertificate cac = new ClientAssertionCertificate(GetClientAppId(), certificate);
		authenticationContext.CorrelationId = correlationId;
		try
		{
			AuthenticationResult authenticationResult = null;
			try
			{
				authenticationResult = await authenticationContext.AcquireTokenAsync(resourceUri.ToString(), cac).ConfigureAwait(continueOnCapturedContext: false);
			}
			finally
			{
				if (ULS.CorrelationGetVisibleID() != correlationId)
				{
					ULS.CorrelationCloseExistingAndStartNew(correlationId);
				}
			}
			if (authenticationResult == null)
			{
				ULS.SendTraceTag(17957904u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0}, {1}", "[S2O] Failed to retrieve app token from AD", "Null Authentication Result.");
				throw new UnableToRetrieveAppTokenException(string.Format("{0}, {1}", "[S2O] Failed to retrieve app token from AD", "Null Authentication Result."));
			}
			return new AppTokenInfo
			{
				AppToken = authenticationResult.AccessToken,
				ExpiresOn = authenticationResult.ExpiresOn,
				CreatedTime = DateTimeOffset.UtcNow
			};
		}
		catch (AdalServiceException ex)
		{
			AdalServiceException ex2 = ex;
			ULS.SendTraceTag(17957905u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} (AdalServiceException) ErrorCode:{1} StatusCode:{2} Tenant:{3} Exception: {4}", "[S2O] Failed to retrieve app token from AD", ((AdalException)ex2).ErrorCode, ex2.StatusCode, authorityUrl, ex2);
			throw new UnableToRetrieveAppTokenException((Exception)(object)ex2);
		}
		catch (AdalException ex3)
		{
			AdalException ex4 = ex3;
			ULS.SendTraceTag(17957906u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} (AdalException) ErrorCode:{1} Tenant:{2} Message:{3} ", "[S2O] Failed to retrieve app token from AD", ex4.ErrorCode, authorityUrl, ((Exception)(object)ex4).Message);
			throw new UnableToRetrieveAppTokenException((Exception)(object)ex4);
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(17957907u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "{0} ({1}) Tenant:{2} Message:{3}", "[S2O] Failed to retrieve app token from AD", ex5.GetType(), authorityUrl, ex5.Message);
			throw new UnableToRetrieveAppTokenException(ex5);
		}
	}

	internal static string MintOuterToken(string smtpAddress, string scopes, string actorToken, IClaimsProvider claimsProvider)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		JwtSecurityToken val = new JwtSecurityToken(actorToken);
		string text = val.Audiences.FirstOrDefault();
		string value = val.Claims.Single((Claim a) => a.Type == "appid").Value;
		string value2 = val.Claims.Single((Claim a) => a.Type == "tid").Value;
		string text2 = value + "@" + value2;
		claimsProvider.Initialize(value, value2, actorToken, scopes, smtpAddress);
		IEnumerable<Claim> claims = claimsProvider.GetClaims();
		JwtSecurityToken token = new JwtSecurityToken(text2, text, claims, (DateTime?)DateTime.UtcNow, (DateTime?)DateTime.UtcNow.AddHours(1.0), (SigningCredentials)null);
		return ((SecurityTokenHandler)new JwtSecurityTokenHandler()).WriteToken((SecurityToken)(object)token);
	}

	internal static async Task<HttpResponseMessage> MakeHttpPostRequestAsync(string token, Uri exchangeBaseAddressUri, string relativeAddress, string data, Guid correlationId)
	{
		lock (lockObj)
		{
			if (PostToOlsHttpClient == null)
			{
				PostToOlsHttpClient = InitHttpClient(exchangeBaseAddressUri, PostToOlsTimeoutSeconds);
			}
		}
		using StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "relativeAddress")
		{
			Content = content
		};
		request.RequestUri = new Uri(relativeAddress, UriKind.Relative);
		request.Method = HttpMethod.Post;
		request.Headers.Add("client-request-id", correlationId.ToString());
		request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
		EnsureMaxTcpConnectionsLimit(exchangeBaseAddressUri);
		HttpResponseMessage responseMessage = await PostToOlsHttpClient.SendAsync(request).ConfigureAwait(continueOnCapturedContext: false);
		if (responseMessage.IsSuccessStatusCode)
		{
			return responseMessage;
		}
		if (ULS.CorrelationGetVisibleID() != correlationId)
		{
			ULS.CorrelationCloseExistingAndStartNew(correlationId);
		}
		OlsDebuggingInfo olsDebugInfo = OlsDebuggingInfo.GetDebuggingInfoFromHttpResponse(responseMessage);
		ULS.SendTraceTag(9315275u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "[S2O] EchoSignalsToOls - MakeHttpPostRequestAsync failed with StatusCode {0}; ReasonPhrase: {1}; olsDebugInfo: {2}", responseMessage.StatusCode, responseMessage.ReasonPhrase, olsDebugInfo);
		if (responseMessage.Content != null)
		{
			responseMessage.Content.Dispose();
		}
		throw new PostToOlsException(responseMessage.StatusCode, olsDebugInfo);
	}

	internal static async Task<PostHttpResult> PostAsync(string token, Uri exchangeBaseAddressUri, string relativeAddress, string data, Guid correlationId)
	{
		lock (lockObj)
		{
			if (PostToOlsHttpClient == null)
			{
				PostToOlsHttpClient = InitHttpClient(exchangeBaseAddressUri, PostToOlsTimeoutSeconds);
			}
		}
		using StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "relativeAddress")
		{
			Content = content
		};
		request.RequestUri = new Uri(relativeAddress, UriKind.Relative);
		request.Method = HttpMethod.Post;
		request.Headers.Add("User-Agent", "SignalsToOls");
		request.Headers.Add("client-request-id", correlationId.ToString());
		request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
		EnsureMaxTcpConnectionsLimit(exchangeBaseAddressUri);
		HttpResponseMessage responseMessage = await PostToOlsHttpClient.SendAsync(request).ConfigureAwait(continueOnCapturedContext: false);
		string responseBody = null;
		if (responseMessage.Content != null)
		{
			responseBody = await responseMessage.Content.ReadAsStringAsync();
		}
		PostHttpResult postResult = new PostHttpResult(responseMessage.Headers, responseBody, responseMessage.IsSuccessStatusCode, responseMessage.StatusCode);
		if (responseMessage.Content != null)
		{
			responseMessage.Content.Dispose();
		}
		return postResult;
	}

	internal static HttpClient InitHttpClient(Uri baseAddressUri, int timeout)
	{
		HttpClient httpClient = new HttpClient();
		httpClient.BaseAddress = baseAddressUri;
		httpClient.Timeout = TimeSpan.FromSeconds(timeout);
		int num = EnsureMaxTcpConnectionsLimit(baseAddressUri);
		httpClient.DefaultRequestHeaders.Clear();
		httpClient.DefaultRequestHeaders.Add("return-client-request-id", "true");
		httpClient.DefaultRequestHeaders.Add("Prefer", (!SPKillSwitch.IsActivated(OfficeGraphActionsV2KillSwitch, "4/24/2017", "FAST_S2O_OfficeGraphActionsV2_Behavior")) ? "exchange.behavior=\"OfficeGraphActions,OfficeGraphActionsv2,EhamJitProvisioning\"" : (SPKillSwitch.IsActivated(S2OEhamJitProvisioningKillSwitch, "4/24/2017", "FAST_S2O_EhamJitProvisioning_Behavior") ? "exchange.behavior=\"OfficeGraphActions\"" : "exchange.behavior=\"OfficeGraphActions,EhamJitProvisioning\""));
		httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
		ULS.SendTraceTag(18354841u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Medium, "[S2O] EchoSignalsToOls - Initializing HttpClient with baseAddressUri = '{0}', maxTcpConnections = '{1}'.", baseAddressUri, num);
		return httpClient;
	}

	private static int EnsureMaxTcpConnectionsLimit(Uri baseAddressUri)
	{
		ServicePoint servicePoint = ServicePointManager.FindServicePoint(baseAddressUri);
		ThreadPool.GetMaxThreads(out var workerThreads, out var _);
		if (servicePoint.ConnectionLimit >= workerThreads)
		{
			return servicePoint.ConnectionLimit;
		}
		servicePoint.ConnectionLimit = workerThreads;
		servicePoint.MaxIdleTime = MaxConnectionIdleTimeMs;
		return servicePoint.ConnectionLimit;
	}

	internal static async Task<Tuple<PostResponse, int>> ConstructOuterTokenAndPostRequestAsync(TokenContext tokenContext, TenantTokenLruCache tenantTokenCache, Uri exchangeEndpointUri, string postRelativeUrl, string data, int baselineDelayMs, Guid correlationId, string scopesOverride = null)
	{
		return await InvokeOperationWithRetry(async delegate
		{
			string outerToken = await ConstructOuterTokenAsync(tenantTokenCache, tokenContext, correlationId, scopesOverride).ConfigureAwait(continueOnCapturedContext: false);
			if (ULS.CorrelationGetVisibleID() != correlationId)
			{
				ULS.CorrelationCloseExistingAndStartNew(correlationId);
			}
			if (outerToken == null)
			{
				return new PostResponse
				{
					OuterTokenSuccessfullyCreated = false,
					Message = null
				};
			}
			double schedulingTime = 0.0;
			Stopwatch timer = Stopwatch.StartNew();
			HttpResponseMessage responseMessage = await MakeHttpPostRequestAsync(outerToken, exchangeEndpointUri, postRelativeUrl, data, correlationId).ConfigureAwait(continueOnCapturedContext: false);
			double postToOlsTime = timer.ElapsedMilliseconds;
			timer.Stop();
			return new PostResponse
			{
				OuterTokenSuccessfullyCreated = true,
				TaskSchedulingTime = schedulingTime,
				PostToOlsTime = postToOlsTime,
				Message = responseMessage
			};
		}, "MakeHttpPostRequestAsync", baselineDelayMs, MaxAttempts, correlationId).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal static async Task<string> ConstructOuterTokenAsync(TenantTokenLruCache tenantTokenCache, TokenContext tokenContext, Guid correlationId, string scopesOverride = null)
	{
		if (tokenContext.AppToken.ExpiresOn < DateTime.UtcNow.AddMinutes(2.0))
		{
			TenantTokenLruCache.TenantTokenEntry tenantTokenEntry = tenantTokenCache.GetValue(tokenContext.TenantId);
			ULS.SendTraceTag(17409620u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "[S2O] Current token is about to expire. Try fetch from cache: {0}; Full cache dump {1}", (tenantTokenEntry == null) ? "null" : tenantTokenEntry.ExpiresOn.ToString(), tenantTokenCache.ToString());
			if (tenantTokenEntry != null && tenantTokenEntry.ExpiresOn > DateTime.UtcNow.AddMinutes(2.0))
			{
				tokenContext.AppToken = new AppTokenInfo
				{
					AppToken = tenantTokenEntry.Value,
					ExpiresOn = tenantTokenEntry.ExpiresOn
				};
				tokenContext.TokenReadFromCache = true;
			}
			else
			{
				ULS.SendTraceTag(17409621u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "[S2O] Current token is about to expire. Retrieve new one from AAD for tenant: {0}", tokenContext.TenantId);
				AppTokenInfo apptokenResult = await GetAppTokenAsync(tokenContext.AuthorityUrl, tokenContext.Certificate, tokenContext.AzureActiveDirectoryUri, tokenContext.ExchangeEndpointUri, tokenContext.CorrelationId);
				if (ULS.CorrelationGetVisibleID() != correlationId)
				{
					ULS.CorrelationCloseExistingAndStartNew(correlationId);
				}
				tokenContext.TokenReadFromCache = false;
				if (apptokenResult == null)
				{
					return null;
				}
				tokenContext.AppToken = apptokenResult;
			}
		}
		if (tokenContext.TokenReadFromCache)
		{
			ULS.SendTraceTag(17409622u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "[S2O] Current token was read from cache. Do not set value in cache for tenant: {0}", tokenContext.TenantId);
		}
		else
		{
			ULS.SendTraceTag(17409623u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "[S2O] Current token was read from AAD. Set value in cache for tenant: {0} Expiration: {1}", tokenContext.TenantId, tokenContext.AppToken.ExpiresOn);
			tenantTokenCache.Set(tokenContext.TenantId, tokenContext.AppToken.AppToken, tokenContext.AppToken.ExpiresOn);
		}
		return MintOuterToken(tokenContext.SmtpAddress.ToString(), scopesOverride ?? ExoScopes, tokenContext.AppToken.AppToken, new AppAssertedUserV1ClaimsProvider());
	}

	internal static async Task<Tuple<T, int>> InvokeOperationWithRetry<T>(Func<Task<T>> retriableOperation, string retriableOperationName, int baselineDelayMs, int maxRetryAttempts, Guid correlationId)
	{
		bool success = false;
		Random random = new Random();
		int attempt = 0;
		int num2 = default(int);
		while (!success)
		{
			int num;
			attempt = (num = attempt + 1);
			if (num > maxRetryAttempts)
			{
				break;
			}
			try
			{
				_ = num2;
				_ = 0;
				try
				{
					T result = await retriableOperation().ConfigureAwait(continueOnCapturedContext: false);
					success = true;
					return new Tuple<T, int>(result, attempt);
				}
				finally
				{
					if (ULS.CorrelationGetVisibleID() != correlationId)
					{
						ULS.CorrelationCloseExistingAndStartNew(correlationId);
					}
				}
			}
			catch (ThreadAbortException)
			{
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (Exception ex3)
			{
				if (attempt == maxRetryAttempts || !IsRetriableError(ex3))
				{
					ULS.SendTraceTag(9315276u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "[S2O] EchoSignalsToOls - Executing '{0}' - All retry attempts failed or non-retriable error. Attempts {2}. Exception {2}.", retriableOperationName, ex3, attempt);
					throw;
				}
				ULS.SendTraceTag(9315277u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.High, "[S2O] EchoSignalsToOls - Executing '{0}' - attempt '{1}' failed. Retrying. Exception '{2}'.", retriableOperationName, attempt, ex3);
			}
			int delayMs = baselineDelayMs + random.Next((int)((double)baselineDelayMs * 0.5), baselineDelayMs);
			await Task.Delay(delayMs).ConfigureAwait(continueOnCapturedContext: false);
			baselineDelayMs *= 2;
		}
		throw new InvalidOperationException("This should never be thrown.");
	}

	internal static bool IsRetriableError(Exception exception)
	{
		if (exception is MaxConcurrentRequestsException)
		{
			return false;
		}
		if (exception is TaskCanceledException)
		{
			return true;
		}
		if (exception is HttpRequestException)
		{
			return true;
		}
		HttpStatusCode? httpStatusCode = null;
		if (exception is PostToOlsException ex4)
		{
			if (ex4.OlsDebugInfo != null)
			{
				switch (ex4.OlsDebugInfo.OlsErrorCode)
				{
				case OlsCustomErrorCode.FeatureDisabled:
				case OlsCustomErrorCode.ProxyAddressNotFound:
				case OlsCustomErrorCode.SpoLogicalFileIdNotResolved:
				case OlsCustomErrorCode.EntityPostThrottled:
					return false;
				}
			}
			httpStatusCode = ex4.StatusCode;
		}
		if (!httpStatusCode.HasValue)
		{
			httpStatusCode = GetHttpStatusCodeFromException(exception);
		}
		if (!httpStatusCode.HasValue)
		{
			WebException ex5 = exception as WebException;
			if (ex5 != null || (ex5 = exception.InnerException as WebException) != null || (exception.InnerException != null && (ex5 = exception.InnerException.InnerException as WebException) != null))
			{
				ULS.SendTraceTag(18667025u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "[S2O] IsRetriableError - WebException Status '{0}'.", ex5.Status);
				if (!(ex5.Response is HttpWebResponse httpWebResponse))
				{
					if (ex5.Status != WebExceptionStatus.NameResolutionFailure && ex5.Status != WebExceptionStatus.ConnectFailure && ex5.Status != WebExceptionStatus.ProxyNameResolutionFailure && ex5.Status != WebExceptionStatus.Timeout)
					{
						return ex5.Status == WebExceptionStatus.RequestCanceled;
					}
					return true;
				}
				httpStatusCode = httpWebResponse.StatusCode;
				ULS.SendTraceTag(18667026u, ULSCat.msoulscat_SEARCH_Analytics, ULSTraceLevel.Verbose, "[S2O] IsRetriableError - WebException.Response httpStatusCode '{0}'.", httpStatusCode);
			}
		}
		if (httpStatusCode.HasValue)
		{
			if (HttpStatusCode.InternalServerError != httpStatusCode && HttpStatusCode.BadGateway != httpStatusCode && HttpStatusCode.ServiceUnavailable != httpStatusCode && HttpStatusCode.RequestTimeout != httpStatusCode && HttpStatusCode.GatewayTimeout != httpStatusCode && HttpStatusCode.Unauthorized != httpStatusCode)
			{
				return (HttpStatusCode)429 == httpStatusCode;
			}
			return true;
		}
		return false;
	}

	private static HttpStatusCode? GetHttpStatusCodeFromException(Exception exception)
	{
		if (exception is DataServiceRequestException ex)
		{
			return (HttpStatusCode)(ex.Response.FirstOrDefault()?.StatusCode ?? ex.Response.BatchStatusCode);
		}
		if (exception is DataServiceClientException ex2)
		{
			return (HttpStatusCode)ex2.StatusCode;
		}
		if (exception is DataServiceQueryException ex3)
		{
			return (HttpStatusCode)ex3.Response.StatusCode;
		}
		return null;
	}
}
