using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Vroom.Helpers;

public abstract class GenericAnalyticsHttpClient : IAnalyticsHttpClient
{
	private const string DefaultUserAgentTemplate = "LokiServer";

	private const string RoutingHintHeaderName = "X-AnchorMailbox";

	protected readonly ProviderAuthenticationData ProviderAuthenticationData;

	private static readonly TimeSpan ConnectionLeaseTimeout = TimeSpan.FromMinutes(1.0);

	private static readonly TimeSpan TimerQueueInterval = TimeSpan.FromMilliseconds(200.0);

	private static readonly TimeSpan InboundRequestTimeout = TimeSpan.FromSeconds(30.0);

	private static readonly TimeSpan OutboundRequestTimeout = TimeSpan.FromSeconds(30.0);

	private static readonly TimeSpan TcpMaxIdleTime = TimeSpan.FromSeconds(50.0);

	private static readonly TimeSpan DefaultKeepAliveTimeout = TimeSpan.FromMinutes(3.0);

	private static readonly TimeSpan DefaultKeepAliveInterval = TimeSpan.FromSeconds(1.0);

	private static readonly object Locker = new object();

	private static readonly TimerManager<CancellationTokenSource> CancellationTimerQueue = new TimerManager<CancellationTokenSource>(delegate(CancellationTokenSource cts)
	{
		cts.Cancel();
	}, OutboundRequestTimeout, TimerQueueInterval);

	private static HttpClient httpClient;

	public virtual string WorkloadName => "Generic";

	protected virtual IHttpErrorHandler ErrorHandler => null;

	protected GenericAnalyticsHttpClient(ProviderAuthenticationData providerAuthenticationData)
	{
		ProviderAuthenticationData = providerAuthenticationData;
	}

	public virtual IDictionary<string, string> GetMonitoringProperties(HttpResponseMessage response)
	{
		string value = null;
		if (response.Content != null && response.Content.Headers != null && response.Content.Headers.ContentLength.HasValue)
		{
			value = response.Content.Headers.ContentLength.ToString();
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("Workload", WorkloadName);
		dictionary.Add("ExternalCorrelationId", response.GetHeaderValue("request-id"));
		dictionary.Add("StatusCode", ((int)response.StatusCode).ToString());
		dictionary.Add("Method", response.RequestMessage.Method.Method);
		dictionary.Add("CalculatedBETarget", response.GetHeaderValue("X-CalculatedBETarget"));
		dictionary.Add("RateLimitLimit", response.GetHeaderValue("Rate-Limit-Limit"));
		dictionary.Add("RateLimitRemaining", response.GetHeaderValue("Rate-Limit-Remaining"));
		dictionary.Add("RateLimitReset", response.GetHeaderValue("Rate-Limit-Reset"));
		dictionary.Add("PlainOutboundRequestDurationMS", response.GetHeaderValue("X-OutboundRequestDuration"));
		dictionary.Add("WebServer", response.GetHeaderValue("Server"));
		dictionary.Add("ResponseSizeBytes", value);
		return dictionary;
	}

	public virtual Task<HttpResponseMessage> SendAsync(Request request, CancellationToken cancellationToken = default(CancellationToken))
	{
		HttpClient client = GetHttpClient(request);
		return InternalSendAsync(client, request, cancellationToken);
	}

	protected virtual HttpClient GetHttpClient(Request request)
	{
		if (httpClient == null)
		{
			lock (Locker)
			{
				if (httpClient == null)
				{
					httpClient = CreateHttpClient(request);
				}
			}
		}
		return httpClient;
	}

	protected HttpClient CreateHttpClient(Request request, HttpMessageHandler handler = null)
	{
		HttpMessageHandler handler2 = handler ?? CreateHttpMessageHandler();
		HttpClient httpClient = new HttpClient(handler2);
		httpClient.Timeout = Timeout.InfiniteTimeSpan;
		httpClient.DefaultRequestHeaders.Add("Connection", "Keep-Alive");
		httpClient.DefaultRequestHeaders.Add("Keep-Alive", "timeout=" + DefaultKeepAliveTimeout.TotalSeconds);
		httpClient.DefaultRequestHeaders.Add("Keep-Alive", "interval=" + DefaultKeepAliveInterval.TotalSeconds);
		httpClient.DefaultRequestHeaders.ExpectContinue = false;
		ServicePoint servicePoint = ServicePointManager.FindServicePoint(request.Uri);
		servicePoint.ConnectionLeaseTimeout = (int)ConnectionLeaseTimeout.TotalMilliseconds;
		servicePoint.MaxIdleTime = (int)TcpMaxIdleTime.TotalMilliseconds;
		return httpClient;
	}

	protected virtual HttpRequestMessage SetRoutingHints(HttpRequestMessage requestMessage, Request request)
	{
		if (request.DataProvider == DataProvider.SubstrateOrgPartition)
		{
			requestMessage.Headers.Add("X-AnchorMailbox", request.TargetMailboxSmtp);
			return requestMessage;
		}
		if (!string.IsNullOrEmpty(request.TargetMailboxOid))
		{
			requestMessage.Headers.Add("X-AnchorMailbox", "Oid:" + request.TargetMailboxOid);
		}
		else if (!string.IsNullOrEmpty(request.TargetMailboxSmtp) && EmailValidator.ValidSmtpInput(request.TargetMailboxSmtp))
		{
			requestMessage.Headers.Add("X-AnchorMailbox", "Smtp:" + request.TargetMailboxSmtp);
		}
		else if (request.TargetTenantId != Guid.Empty)
		{
			requestMessage.Headers.Add("X-AnchorMailbox", "tid:" + request.TargetTenantId.ToString());
		}
		return requestMessage;
	}

	protected static WebRequestHandler CreateHttpMessageHandler()
	{
		WebRequestHandler webRequestHandler = new WebRequestHandler();
		webRequestHandler.AllowAutoRedirect = false;
		webRequestHandler.UseCookies = false;
		webRequestHandler.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate;
		return webRequestHandler;
	}

	protected virtual void SetAuthenticationToken(HttpRequestMessage requestMessage)
	{
		if (ProviderAuthenticationData == null)
		{
			throw new AnalyticsWebRequestException(string.Empty, new ErrorCode("NullProviderAuthenticationData"), HttpStatusCode.Unauthorized);
		}
		if (ProviderAuthenticationData.AuthType == AuthenticationType.Bearer)
		{
			string value = null;
			if (ProviderAuthenticationData.TokenData != null)
			{
				value = ProviderAuthenticationData.TokenData.ProviderToken;
			}
			if (string.IsNullOrWhiteSpace(value))
			{
				throw new ArgumentException("AccessToken is null or empty");
			}
			if (ProviderAuthenticationData.TokenData.TokenType == TokenType.AppAssertedPopToken)
			{
				requestMessage.Headers.Authorization = new AuthenticationHeaderValue("MSAuth1.0", $"popToken=\"{ProviderAuthenticationData.TokenData.ProviderToken}\", type=\"AT_POP\"");
			}
			else
			{
				requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ProviderAuthenticationData.TokenData.ProviderToken);
			}
			KeyValuePair<string, string> nonceHeader = ProviderAuthenticationData.TokenData.NonceHeader;
			if (nonceHeader.Key != null)
			{
				requestMessage.Headers.Add(nonceHeader.Key, nonceHeader.Value);
			}
		}
	}

	private HttpRequestMessage CreateRequestMessage(Request request)
	{
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(request.Method, request.Uri);
		try
		{
			SetAuthenticationToken(httpRequestMessage);
			SetRoutingHints(httpRequestMessage, request);
			if (!string.IsNullOrEmpty(request.QueryTemplate))
			{
				httpRequestMessage.Properties.Add("QueryType", request.QueryTemplate);
			}
			if (request.ScenarioTags != null && request.ScenarioTags.Length > 0)
			{
				httpRequestMessage.Headers.Add("ScenarioTag", string.Join("_", request.ScenarioTags));
			}
			if (string.IsNullOrWhiteSpace(request.UserAgent) || !httpRequestMessage.Headers.UserAgent.TryParseAdd(request.UserAgent))
			{
				httpRequestMessage.Headers.UserAgent.Add(new ProductInfoHeaderValue("LokiServer", ProductVersion.Get()));
			}
			if (!httpRequestMessage.Headers.Accept.TryParseAdd(request.Accept))
			{
				httpRequestMessage.Headers.Add("Accept", "application/json");
			}
			if (request.Method != HttpMethod.Get)
			{
				if (!string.IsNullOrEmpty(request.Body))
				{
					HttpContent httpContent = new StringContent(request.Body, Encoding.UTF8);
					httpContent.Headers.ContentType = MediaTypeHeaderValue.Parse(request.ContentType ?? "application/json");
					httpRequestMessage.Content = httpContent;
				}
				else if (request.BinaryBody != null)
				{
					HttpContent httpContent = new ByteArrayContent(request.BinaryBody);
					httpContent.Headers.ContentType = MediaTypeHeaderValue.Parse(request.ContentType ?? "application/octet-stream");
					httpRequestMessage.Content = httpContent;
				}
			}
			if (request.ExtraHeaders != null)
			{
				foreach (KeyValuePair<string, string> extraHeader in request.ExtraHeaders)
				{
					httpRequestMessage.Headers.Add(extraHeader.Key, extraHeader.Value);
				}
			}
			if (request.ExtraCookies != null)
			{
				string text = string.Join(";", request.ExtraCookies.Select((KeyValuePair<string, string> x) => x.Key + "=" + x.Value));
				if (httpRequestMessage.Headers.TryGetValues("Cookie", out var values))
				{
					text = string.Join(";", values, text);
					if (httpRequestMessage.Headers.Remove("Cookie"))
					{
						httpRequestMessage.Headers.Add("Cookie", text);
					}
				}
				else
				{
					httpRequestMessage.Headers.Add("Cookie", text);
				}
			}
			return httpRequestMessage;
		}
		catch (Exception)
		{
			httpRequestMessage.Dispose();
			throw;
		}
	}

	private async Task<HttpResponseMessage> InternalSendAsync(HttpClient client, Request request, CancellationToken cancellationToken)
	{
		HttpResponseMessage response = null;
		try
		{
			using HttpRequestMessage requestMessage = CreateRequestMessage(request);
			if (cancellationToken == CancellationToken.None)
			{
				CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
				CancellationTimerQueue.Add(cancellationTokenSource, CalculateRequestTimeout());
				cancellationToken = cancellationTokenSource.Token;
			}
			Stopwatch requestDurationStopwatch = Stopwatch.StartNew();
			response = await client.SendAsync(requestMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			long plainRequestDurationInMs = requestDurationStopwatch.ElapsedMilliseconds;
			response.Headers.Add("X-OutboundRequestDuration", plainRequestDurationInMs.ToString());
			if (response.IsSuccessStatusCode)
			{
				return response;
			}
			IDictionary<string, string> monitoringProperties = GetMonitoringProperties(response);
			if (ErrorHandler != null)
			{
				AnalyticsWebRequestException exception = await ErrorHandler.CreateAnalyticsException(response, request, monitoringProperties).ConfigureAwait(continueOnCapturedContext: false);
				if (exception != null)
				{
					response.Dispose();
					throw exception;
				}
			}
			HttpStatusCode statusCode = response.StatusCode;
			response.Dispose();
			throw new AnalyticsWebRequestException("Request failed.", statusCode)
			{
				ExpectedError = false,
				ErrorCode = statusCode.ToString(),
				MonitoringProperties = monitoringProperties
			};
		}
		catch (OperationCanceledException exception2)
		{
			AnalyticsException ex = HandleOperationCanceledException(exception2);
			response?.Dispose();
			throw ex;
		}
		catch (AnalyticsWebRequestException)
		{
			throw;
		}
		catch (HttpRequestException exception3)
		{
			AnalyticsException ex3 = HandleHttpRequestException(exception3);
			response?.Dispose();
			throw ex3;
		}
		catch (Exception exception4)
		{
			AnalyticsException ex4 = HandleGenericException(exception4);
			response?.Dispose();
			throw ex4;
		}
	}

	private TimeSpan CalculateRequestTimeout()
	{
		if (Debugger.IsAttached)
		{
			return OutboundRequestTimeout;
		}
		return OutboundRequestTimeout;
	}

	private static AnalyticsWebRequestException HandleOperationCanceledException(OperationCanceledException exception)
	{
		bool isCancellationRequested = exception.CancellationToken.IsCancellationRequested;
		string errorCode = (isCancellationRequested ? "OperationCanceled" : "OperationCanceled_Timeout");
		AnalyticsWebRequestException ex = new AnalyticsWebRequestException(exception.Message);
		ex.ErrorCode = errorCode;
		ex.ExpectedError = isCancellationRequested;
		return ex;
	}

	private static AnalyticsWebRequestException HandleGenericException(Exception exception)
	{
		Exception ex = exception.InnerException ?? exception;
		AnalyticsWebRequestException ex2 = new AnalyticsWebRequestException(ex.Message);
		ex2.ErrorCode = ex.GetType().Name;
		return ex2;
	}

	private static AnalyticsWebRequestException HandleHttpRequestException(HttpRequestException exception)
	{
		if (exception.InnerException is WebException exception2)
		{
			return HandleWebException(exception2);
		}
		return HandleGenericException(exception);
	}

	private static AnalyticsWebRequestException HandleHttpWebResponse(WebException exception, HttpWebResponse response)
	{
		string message = string.Concat("External endpoint returned '", response.StatusCode, "'.");
		string errorCode = exception.Status.ToString();
		AnalyticsWebRequestException ex = new AnalyticsWebRequestException(message, response.StatusCode);
		ex.ErrorCode = errorCode;
		ex.ExpectedError = response.StatusCode < HttpStatusCode.InternalServerError;
		ex.MonitoringProperties = new Dictionary<string, string>
		{
			{
				"ExternalCorrelationId",
				response.Headers["request-id"]
			},
			{
				"StatusCode",
				response.StatusCode.ToString()
			},
			{ "Method", response.Method },
			{
				"CalculatedBETarget",
				response.Headers["X-CalculatedBETarget"]
			}
		};
		return ex;
	}

	private static AnalyticsWebRequestException HandleSocketException(SocketException socketException)
	{
		string text = socketException.SocketErrorCode.ToString();
		string message = "Socket error occured '" + text + "'.";
		AnalyticsWebRequestException ex = new AnalyticsWebRequestException(message);
		ex.ErrorCode = text;
		ex.MonitoringProperties = new Dictionary<string, string>
		{
			{
				"NativeErrorCode",
				socketException.NativeErrorCode.ToString(CultureInfo.InvariantCulture)
			},
			{
				"SocketErrorCode",
				socketException.SocketErrorCode.ToString()
			}
		};
		return ex;
	}

	private static AnalyticsWebRequestException HandleWebException(WebException exception)
	{
		if (exception.InnerException is SocketException socketException)
		{
			return HandleSocketException(socketException);
		}
		if (exception.Status == WebExceptionStatus.ProtocolError && exception.Response is HttpWebResponse response)
		{
			return HandleHttpWebResponse(exception, response);
		}
		string text = exception.Status.ToString();
		AnalyticsWebRequestException ex = new AnalyticsWebRequestException(exception.Message);
		ex.ErrorCode = text;
		ex.MonitoringProperties = new Dictionary<string, string> { { "Status", text } };
		return ex;
	}
}
