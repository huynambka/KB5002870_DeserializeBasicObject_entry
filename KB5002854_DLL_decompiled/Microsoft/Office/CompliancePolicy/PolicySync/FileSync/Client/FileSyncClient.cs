using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;

public class FileSyncClient : IDisposable
{
	private const int DefaultHttpTimeoutSeconds = 30;

	private static readonly string OAuthTokenPlaceholder = "OAuthPlaceholder";

	private readonly bool shouldDisposeHttpMessageHandler;

	private readonly ICredentials credentials;

	private HttpMessageHandler httpMessageHandler;

	private TimeSpan httpTimeout;

	public FileSyncClient()
	{
		shouldDisposeHttpMessageHandler = true;
		credentials = null;
	}

	public FileSyncClient(HttpMessageHandler httpMessageHandler)
		: this(httpMessageHandler, TimeSpan.FromSeconds(30.0))
	{
	}

	public FileSyncClient(HttpMessageHandler httpMessageHandler, TimeSpan httpTimeout)
	{
		this.httpMessageHandler = httpMessageHandler;
		shouldDisposeHttpMessageHandler = httpMessageHandler == null;
		credentials = null;
		this.httpTimeout = httpTimeout;
	}

	public FileSyncClient(ICredentials credentials)
		: this(credentials, TimeSpan.FromSeconds(30.0))
	{
	}

	public FileSyncClient(ICredentials credentials, TimeSpan httpTimeout)
	{
		shouldDisposeHttpMessageHandler = true;
		this.credentials = credentials;
		this.httpTimeout = httpTimeout;
	}

	public async Task<IFileSyncResponse> GetAsync(string oAuthToken, IFileSyncRequest fileSyncRequest, CancellationToken cancellationToken, ExecutionLog executionLog)
	{
		ArgumentValidator.ThrowIfNullOrWhiteSpace("oAuthToken", oAuthToken);
		return await GetFileSyncResponseInternalAsync(oAuthToken, fileSyncRequest, cancellationToken, executionLog, HttpResponseData.ShouldRetry);
	}

	public async Task<IFileSyncResponse> GetAsync(string oAuthToken, IFileSyncRequest fileSyncRequest, CancellationToken cancellationToken, ExecutionLog executionLog, Func<HttpResponseData, bool> shouldRetryFunc)
	{
		ArgumentValidator.ThrowIfNullOrWhiteSpace("oAuthToken", oAuthToken);
		return await GetFileSyncResponseInternalAsync(oAuthToken, fileSyncRequest, cancellationToken, executionLog, shouldRetryFunc);
	}

	public async Task<IFileSyncResponse> GetAsync(IFileSyncRequest fileSyncRequest, CancellationToken cancellationToken, ExecutionLog executionLog, Func<HttpResponseData, bool> shouldRetryFunc)
	{
		return await GetFileSyncResponseInternalAsync(OAuthTokenPlaceholder, fileSyncRequest, cancellationToken, executionLog, shouldRetryFunc);
	}

	public async Task<IFileSyncResponse> GetAsync(IFileSyncRequest fileSyncRequest, CancellationToken cancellationToken, ExecutionLog executionLog)
	{
		return await GetFileSyncResponseInternalAsync(OAuthTokenPlaceholder, fileSyncRequest, cancellationToken, executionLog, HttpResponseData.ShouldRetry);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	internal void InitializeActiveHttpMessageHandler(ExecutionLogger logger)
	{
		if (httpMessageHandler == null)
		{
			logger.LogData(LogLevel.Information, "Creating default handler because no custom httpMessageHandler is supplied.");
			httpMessageHandler = new HttpClientHandler
			{
				AllowAutoRedirect = false,
				PreAuthenticate = false,
				Credentials = credentials
			};
		}
	}

	internal async Task<IEnumerable<HttpResponseData>> GetResponseWithRetriesAsync(HttpRequestData requestData, CancellationToken cancellationToken, ExecutionLogger logger, Func<HttpResponseData, bool> shouldRetryFunc)
	{
		return await AsyncRetry.RunWithRetriesAsync(requestData, GetResponseAsync, shouldRetryFunc, null, cancellationToken, logger);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && httpMessageHandler != null && shouldDisposeHttpMessageHandler)
		{
			httpMessageHandler.Dispose();
			httpMessageHandler = null;
		}
	}

	private async Task<IFileSyncResponse> GetFileSyncResponseInternalAsync(string oAuthToken, IFileSyncRequest fileSyncRequest, CancellationToken cancellationToken, ExecutionLog executionLog, Func<HttpResponseData, bool> shouldRetryFunc)
	{
		ArgumentValidator.ThrowIfNull("fileSyncRequest", fileSyncRequest);
		ArgumentValidator.ThrowIfNull("fileSyncRequest.ApplicationUserAgent", fileSyncRequest.ApplicationUserAgent);
		ArgumentValidator.ThrowIfNull("fileSyncRequest.ClientCorrelationId", fileSyncRequest.ClientCorrelationId);
		ArgumentValidator.ThrowIfEmpty("fileSyncRequest.TenantId", fileSyncRequest.TenantId);
		ArgumentValidator.ThrowIfNull("fileSyncRequest.SyncSvcUrl", fileSyncRequest.SyncSvcUrl);
		ExecutionLogger logger = new ExecutionLogger(executionLog, fileSyncRequest);
		logger.StartStage(ProcessingStage.RequestReceived, Extensions.ToLogString(oAuthToken, fileSyncRequest, cancellationToken, enableRetry: true));
		string userAgent = $"FileSyncClient-{fileSyncRequest.ApplicationUserAgent}/{CommonUtility.GetAssemblyFileVersion()}";
		logger.EndStageAndTransitionToStage($"UpdatedUserAgent: {userAgent}", ProcessingStage.GetMessageHandler);
		InitializeActiveHttpMessageHandler(logger);
		logger.EndStageAndTransitionToStage(string.Empty, ProcessingStage.BuildUrl);
		Uri fileSyncUrl = UrlManager.GetFileSyncUrl(fileSyncRequest);
		logger.EndStageAndTransitionToStage(fileSyncUrl.ToString(), ProcessingStage.InvokeAsyncRetries);
		IEnumerable<IHttpResponseData> responses = await GetResponseWithRetriesAsync(new HttpRequestData
		{
			RequestUri = fileSyncUrl,
			Token = oAuthToken,
			UserAgent = userAgent,
			FileSyncDiagnosticsHeader = fileSyncRequest.FileSyncDiagnosticsHeader,
			ClientCorrelationId = fileSyncRequest.ClientCorrelationId
		}, cancellationToken, logger, shouldRetryFunc);
		logger.EndStageAndTransitionToStage(string.Empty, ProcessingStage.SendingResponse);
		IFileSyncResponse fileSyncResponse = new FileSyncResponse(responses);
		logger.EndStage(fileSyncResponse.ToLogString());
		return fileSyncResponse;
	}

	private async Task<HttpResponseData> GetResponseAsync(HttpRequestData data, CancellationToken cancellationToken, ExecutionLogger logger, HttpResponseData previousResponseData = null)
	{
		ArgumentValidator.ThrowIfNull("data", data);
		ArgumentValidator.ThrowIfNull("data.RequestUri", data.RequestUri);
		ArgumentValidator.ThrowIfNullOrWhiteSpace("data.Token", data.Token);
		ArgumentValidator.ThrowIfNullOrWhiteSpace("data.UserAgent", data.UserAgent);
		ArgumentValidator.ThrowIfNullOrWhiteSpace("data.ClientCorrelationId", data.ClientCorrelationId);
		if (previousResponseData != null && previousResponseData.SyncSvcUrl != null)
		{
			logger.LogData(LogLevel.Information, $"Using the new syncsvcurl: {previousResponseData.SyncSvcUrl}.");
			data.RequestUri = previousResponseData.SyncSvcUrl;
		}
		using System.Net.Http.HttpClient client = new System.Net.Http.HttpClient(httpMessageHandler, disposeHandler: false);
		client.Timeout = httpTimeout;
		client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
		using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, data.RequestUri);
		request.Headers.Add("X-Office-Session", data.ClientCorrelationId);
		if (!string.IsNullOrWhiteSpace(data.FileSyncDiagnosticsHeader))
		{
			request.Headers.Add("FileSyncDiagnostics", data.FileSyncDiagnosticsHeader);
		}
		request.Headers.UserAgent.ParseAdd(data.UserAgent);
		string authToken = (data.Token.Equals(OAuthTokenPlaceholder, StringComparison.InvariantCultureIgnoreCase) ? "Bearer" : $"Bearer {data.Token}");
		request.Headers.Add(HttpRequestHeader.Authorization.ToString(), authToken);
		HttpResponseData responseData = new HttpResponseData
		{
			Status = HttpStatusCode.OK,
			StartTimeUtc = DateTime.UtcNow
		};
		logger.LogData(LogLevel.Information, "Calling Sync Svc async.");
		HttpResponseMessage responseMessage = null;
		try
		{
			responseMessage = await client.SendAsync(request, HttpCompletionOption.ResponseContentRead, cancellationToken);
			logger.LogData(LogLevel.Information, "Sync Svc returned async.");
			responseData.ResponseContent = ((responseMessage.Content != null) ? (await responseMessage.Content.ReadAsStringAsync()) : string.Empty);
			responseData.Status = responseMessage.StatusCode;
			responseData.SyncSvcUrl = responseMessage.Headers.Location;
			responseData.ResponseHeaders = responseMessage.Headers.ToString();
			responseData.ReasonPhrase = responseMessage.ReasonPhrase;
			responseData.EndTimeUtc = DateTime.UtcNow;
			return responseData;
		}
		catch (Exception ex)
		{
			if (ex is WebException || ex is OperationCanceledException || ex is AggregateException || (ex.InnerException != null && ex.InnerException is WebException))
			{
				logger.LogData(LogLevel.Error, $"Sync Svc call throw exception: {ex.ToLogString()}.");
				responseData.FileSyncException = ex;
				responseData.EndTimeUtc = DateTime.UtcNow;
				return responseData;
			}
			throw;
		}
		finally
		{
			responseMessage?.Dispose();
		}
	}
}
