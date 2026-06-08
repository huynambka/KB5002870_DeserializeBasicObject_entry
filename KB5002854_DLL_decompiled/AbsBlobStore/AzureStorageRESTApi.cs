using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Script.Serialization;
using Microsoft.Internal.Diagnostics;

namespace AbsBlobStore;

internal class AzureStorageRESTApi : IDisposable
{
	private class KeyVaultCryptoOperationResponse
	{
		public string kid { get; set; }

		public string value { get; set; }
	}

	private class KeyVaultGetKeyOperationResponse
	{
		public KeyAttributesResponse attributes { get; set; }
	}

	private class KeyAttributesResponse
	{
		internal const string ExpectedRecoveryLevel = "Recoverable+ProtectedSubscription";

		public string recoveryLevel { get; set; }

		public bool enabled { get; set; }

		internal bool HasValidRecoveryLevel()
		{
			return recoveryLevel == "Recoverable+ProtectedSubscription";
		}
	}

	private class NonDisposingStreamContent : StreamContent
	{
		public NonDisposingStreamContent(Stream stream)
			: base(stream)
		{
		}

		protected override void Dispose(bool disposing)
		{
		}
	}

	private const string KeyVaultApiVersion = "2016-10-01";

	private const string mediaJSONType = "application/json";

	private const int BlobOperationRetryCount = 3;

	private const int BlobOperationRetryBackoffInMilliseconds = 20;

	private const int KeyVaultOperationRetryCount = 5;

	public const string CreationTimeHeader = "CreationTime";

	private const string RequestIDHeader = "x-ms-client-request-id";

	private const string ContentMD5Header = "Content-MD5";

	private const string MetadataHeaderPrefix = "x-ms-meta-";

	private const string BlobTypeHeader = "x-ms-blob-type";

	private const string BlobType = "BlockBlob";

	private static readonly JavaScriptSerializer _serializer = new JavaScriptSerializer();

	private static readonly Lazy<AzureStorageRESTApi> _lazy = new Lazy<AzureStorageRESTApi>(() => new AzureStorageRESTApi());

	private HttpClient _httpClient;

	private WebRequestHandler _webRequestHandler;

	public static AzureStorageRESTApi Instance => _lazy.Value;

	private AzureStorageRESTApi()
	{
		_webRequestHandler = new WebRequestHandler();
		_webRequestHandler.AllowAutoRedirect = false;
		_webRequestHandler.ReadWriteTimeout = 500;
		_webRequestHandler.AllowPipelining = true;
		_httpClient = new HttpClient(_webRequestHandler);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			if (_httpClient != null)
			{
				_httpClient.Dispose();
				_httpClient = null;
			}
			if (_webRequestHandler != null)
			{
				_webRequestHandler.Dispose();
				_webRequestHandler = null;
			}
		}
	}

	public async Task VerifyKeyAttributesAsync(Uri keyUri, ICredentials credentials, CancellationToken cancellationToken, Guid requestID)
	{
		Uri uri = Utils.AddKeyVaultApiVersion(keyUri, string.Empty, "2016-10-01");
		uint tag = TaggingUtilities.ReserveTag(24700173u);
		using HttpClientHandler clientHandler = new HttpClientHandler();
		clientHandler.Credentials = credentials;
		clientHandler.PreAuthenticate = true;
		HttpClient client = new HttpClient(clientHandler);
		try
		{
			client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer");
			client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
			KeyVaultGetKeyOperationResponse keyInfo = null;
			await RetryOnExceptionAsync(async delegate
			{
				using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, uri);
				AddDefaultHeaders(request, requestID);
				using HttpResponseMessage response = await client.SendAsync(request, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
				if (response.IsSuccessStatusCode)
				{
					string result = await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
					keyInfo = _serializer.Deserialize<KeyVaultGetKeyOperationResponse>(result);
					return;
				}
				throw new HttpException(message: await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false) + string.Join("   ", response.Headers.Select((KeyValuePair<string, IEnumerable<string>> kp) => kp.Key + " = " + string.Join(",", (string[])kp.Value))), httpCode: (int)response.StatusCode);
			}, 5, cancellationToken, delegate(int i, Exception ex)
			{
				LogKeyVaultException(i, "GetKeyAttributes", uri, tag, ex);
			}).ConfigureAwait(continueOnCapturedContext: false);
			if (keyInfo == null || keyInfo.attributes == null)
			{
				throw new TenantKeyOperationException(TenantKeyOperationErrorCode.Incompatible, string.Format(CultureInfo.InvariantCulture, "Unable to obtain attributes for [Key={0}]", new object[1] { keyUri }));
			}
			if (!keyInfo.attributes.enabled)
			{
				throw new TenantKeyOperationException(TenantKeyOperationErrorCode.Incompatible, string.Format(CultureInfo.InvariantCulture, "[Key={0}] is not yet enabled", new object[1] { keyUri }));
			}
			AbsHostRuntimeReadOnlyConfig runtimeConfig = HostServices.Singleton.GetAbsRuntimeConfig(requestID);
			AbsServiceType serviceType = runtimeConfig.GeoAndManagementInfo.ServiceType;
			if (serviceType != AbsServiceType.Dogfood && !keyInfo.attributes.HasValidRecoveryLevel())
			{
				throw new TenantKeyOperationException(TenantKeyOperationErrorCode.Incompatible, string.Format(CultureInfo.InvariantCulture, "[Key={0}] has incompatible [RecoveryLevel={1}]", new object[2]
				{
					keyUri,
					keyInfo.attributes.recoveryLevel
				}));
			}
		}
		finally
		{
			if (client != null)
			{
				((IDisposable)client).Dispose();
			}
		}
	}

	internal async Task<string> EncryptKeyUsingVaultAsync(Uri keyUri, ICredentials credentials, string key, CancellationToken cancellationToken, Guid requestID)
	{
		uint tag = TaggingUtilities.ReserveTag(24654563u);
		return await PerformCryptoOperationUsingKeyVault(keyUri, credentials, key, "wrapkey", cancellationToken, tag, requestID).ConfigureAwait(continueOnCapturedContext: false);
	}

	internal async Task<string> DecryptKeyUsingVaultAsync(Uri keyUri, ICredentials credentials, string encryptedKey, CancellationToken cancellationToken, Guid requestID)
	{
		uint tag = TaggingUtilities.ReserveTag(24654592u);
		return await PerformCryptoOperationUsingKeyVault(keyUri, credentials, encryptedKey, "unwrapkey", cancellationToken, tag, requestID).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task<string> PerformCryptoOperationUsingKeyVault(Uri keyUri, ICredentials credentials, string value, string operation, CancellationToken cancellationToken, uint tag, Guid requestID)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			throw new TaskCanceledException(string.Format(CultureInfo.InvariantCulture, "Cancellation requested before performing [Operation={0}] with [KeyUri={1}]", new object[2] { operation, keyUri }));
		}
		string content = string.Format(CultureInfo.InvariantCulture, "{{\"alg\": \"RSA-OAEP\",\"value\": \"{0}\"}}", new object[1] { value });
		Uri uri = Utils.AddKeyVaultApiVersion(keyUri, operation, "2016-10-01");
		using HttpClientHandler clientHandler = new HttpClientHandler();
		clientHandler.Credentials = credentials;
		clientHandler.PreAuthenticate = true;
		HttpClient client = new HttpClient(clientHandler);
		try
		{
			client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer");
			client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
			string cryptoOutputKey = null;
			await RetryOnExceptionAsync(async delegate
			{
				using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, uri);
				AddDefaultHeaders(request, requestID);
				HttpContent httpContent = (request.Content = new StringContent(content, Encoding.UTF8, "application/json"));
				using (httpContent)
				{
					request.Headers.ExpectContinue = false;
					using HttpResponseMessage response = await client.SendAsync(request, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					if (response.IsSuccessStatusCode)
					{
						string result = await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false);
						cryptoOutputKey = _serializer.Deserialize<KeyVaultCryptoOperationResponse>(result).value;
						return;
					}
					throw new HttpException(message: await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false) + string.Join("   ", response.Headers.Select((KeyValuePair<string, IEnumerable<string>> kp) => kp.Key + " = " + string.Join(",", (string[])kp.Value))), httpCode: (int)response.StatusCode);
				}
			}, 5, cancellationToken, delegate(int i, Exception ex)
			{
				LogKeyVaultException(i, operation, uri, tag, ex);
			}).ConfigureAwait(continueOnCapturedContext: false);
			return cryptoOutputKey;
		}
		finally
		{
			if (client != null)
			{
				((IDisposable)client).Dispose();
			}
		}
	}

	private static void LogKeyVaultException(int attempt, string operation, Uri keyUri, uint tag, Exception ex)
	{
		HttpStatusCode? httpStatusCode = null;
		if (ex is HttpException ex2)
		{
			httpStatusCode = (HttpStatusCode)ex2.GetHttpCode();
		}
		Log.WriteTag(tag, Log.Tag.BlobStore, Log.Level.Warning, "[Attempt={0}] [Operation={1}] [KeyUri={2}] : [HttpErrorCode={3}] {4}", attempt, operation, keyUri, httpStatusCode, ex);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	public async Task GetBlobInfoAsync(AbsInfo absInfo, AzureCloudBlockBlob blobRef, Guid requestID, BlobOperationResult result, CancellationToken cancellationToken)
	{
		Uri uri = blobRef.GetBlobUriUsingSASToken();
		await RetryBlobOperationOnExceptionAsync(tag: TaggingUtilities.ReserveTag(24654593u), absInfo: absInfo, uri: uri, operationName: "GetBlobInfo", action: async delegate
		{
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Head, uri);
			AddDefaultHeaders(request, requestID);
			using HttpResponseMessage response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (response.IsSuccessStatusCode)
			{
				ExtractContentHeaders(response, blobRef);
				ExtractMetadataHeaders(response, blobRef);
				return;
			}
			throw new HttpException((int)response.StatusCode, response.ReasonPhrase);
		}, cancellationToken: cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task GetBlobAsync(AbsInfo absInfo, AzureCloudBlockBlob blobRef, Guid requestID, Stream target, BlobOperationResult result, CancellationToken cancellationToken)
	{
		Uri uri = blobRef.GetBlobUriUsingSASToken();
		await RetryBlobOperationOnExceptionAsync(tag: TaggingUtilities.ReserveTag(24654594u), absInfo: absInfo, uri: uri, operationName: "GetBlob", action: async delegate
		{
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, uri);
			AddDefaultHeaders(request, requestID);
			using HttpResponseMessage response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (response.IsSuccessStatusCode)
			{
				Utils.ResetStream(target);
				await response.Content.CopyToAsync(target).ConfigureAwait(continueOnCapturedContext: false);
				ExtractContentHeaders(response, blobRef);
				ExtractMetadataHeaders(response, blobRef);
				return;
			}
			throw new HttpException((int)response.StatusCode, response.ReasonPhrase);
		}, cancellationToken: cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task PutBlobAsync(AbsInfo absInfo, AzureCloudBlockBlob blobRef, Guid requestID, AzureAccessCondition condition, Stream source, CancellationToken cancellationToken)
	{
		Uri uri = blobRef.GetBlobUriUsingSASToken();
		await RetryBlobOperationOnExceptionAsync(tag: TaggingUtilities.ReserveTag(24654595u), absInfo: absInfo, uri: uri, operationName: "PutBlob", action: async delegate
		{
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, uri);
			AddDefaultHeaders(request, requestID);
			if (condition != null)
			{
				request.Headers.IfUnmodifiedSince = condition.IfNotModifiedSinceTime;
			}
			Utils.ResetStream(source);
			HttpContent httpContent = (request.Content = new NonDisposingStreamContent(source));
			using (httpContent)
			{
				if (blobRef.Metadata.ContainsKey("CreationTime"))
				{
					request.Headers.Add("x-ms-meta-CreationTime", blobRef.Metadata["CreationTime"]);
				}
				request.Headers.Add("x-ms-blob-type", "BlockBlob");
				request.Content.Headers.Add("Content-MD5", blobRef.ContentMD5);
				request.Headers.ExpectContinue = false;
				using HttpResponseMessage response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				if (response.IsSuccessStatusCode)
				{
					ExtractContentHeaders(response, blobRef);
					return;
				}
				throw new HttpException((int)response.StatusCode, response.ReasonPhrase);
			}
		}, cancellationToken: cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task SetMetadataAsync(AbsInfo absInfo, AzureCloudBlockBlob blobRef, Guid requestID)
	{
		Uri uri = new Uri(string.Concat(blobRef.GetBlobUriUsingSASToken(), "&comp=metadata"));
		await RetryBlobOperationOnExceptionAsync(tag: TaggingUtilities.ReserveTag(24654596u), absInfo: absInfo, uri: uri, operationName: "SetMetadata", action: async delegate
		{
			using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Put, uri);
			AddDefaultHeaders(request, requestID);
			AddMetadataHeaders(request, blobRef);
			using HttpResponseMessage response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(continueOnCapturedContext: false);
			if (response.IsSuccessStatusCode)
			{
				return;
			}
			throw new HttpException((int)response.StatusCode, response.ReasonPhrase);
		}, cancellationToken: CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static async Task RetryBlobOperationOnExceptionAsync(AbsInfo absInfo, Uri uri, string operationName, uint tag, Func<Task> action, CancellationToken cancellationToken)
	{
		await RetryOnExceptionAsync(action, 3, cancellationToken, delegate(int i, Exception ex)
		{
			LogBlobOperationException(i, operationName, uri, absInfo, tag, ex);
		}).ConfigureAwait(continueOnCapturedContext: false);
	}

	private static void LogBlobOperationException(int attempt, string operationName, Uri uri, AbsInfo absInfo, uint tag, Exception ex)
	{
		Log.WriteTag(tag, Log.Tag.BlobStore, Log.Level.Warning, "[Attempt={0}] [Operation={1}] [Container={2}] [Blob={3}] : {4}", checked(attempt + 1), operationName, uri.ForLog(), (absInfo == null) ? string.Empty : absInfo.ExtendedInfoForLog, ex);
	}

	private static async Task RetryOnExceptionAsync(Func<Task> action, int maxRetryCount, CancellationToken cancellationToken, Action<int, Exception> logAction)
	{
		checked
		{
			for (int i = 0; i < maxRetryCount; i++)
			{
				try
				{
					if (i > 0)
					{
						await Task.Delay(20 * i, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					}
					await action().ConfigureAwait(continueOnCapturedContext: false);
					break;
				}
				catch (Exception ex)
				{
					if (i == maxRetryCount - 1 || cancellationToken.IsCancellationRequested || !IsRetriableException(ex))
					{
						throw;
					}
					logAction(i, ex);
				}
			}
		}
	}

	private static bool IsRetriableException(Exception ex)
	{
		if (ex is HttpException ex2)
		{
			int httpCode = ex2.GetHttpCode();
			if (httpCode == 401 || httpCode == 403 || httpCode == 404 || httpCode == 412 || httpCode == 503 || httpCode == 400)
			{
				return false;
			}
		}
		return true;
	}

	private void AddMetadataHeaders(HttpRequestMessage request, AzureCloudBlockBlob blobRef)
	{
		if (blobRef.Metadata == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> metadatum in blobRef.Metadata)
		{
			request.Headers.Add("x-ms-meta-" + metadatum.Key, metadatum.Value);
		}
	}

	private static void AddDefaultHeaders(HttpRequestMessage request, Guid requestId)
	{
		request.Headers.Date = DateTimeOffset.UtcNow;
		request.Headers.Add("x-ms-client-request-id", requestId.ToString());
	}

	private static void ExtractContentHeaders(HttpResponseMessage response, AzureCloudBlockBlob blobRef)
	{
		response.Content.Headers.TryGetValues("Content-MD5", out var values);
		if (values != null)
		{
			blobRef.ContentMD5 = values.FirstOrDefault();
		}
		blobRef.ContentLength = response.Content.Headers.ContentLength;
		if (response.Content.Headers.LastModified.HasValue)
		{
			blobRef.LastModifiedTimeUtc = response.Content.Headers.LastModified.Value.UtcDateTime;
		}
	}

	private static void ExtractMetadataHeaders(HttpResponseMessage response, AzureCloudBlockBlob blobRef)
	{
		IEnumerable<string> values = null;
		response.Headers.TryGetValues("x-ms-meta-SoftDeleted", out values);
		if (values != null && values.Any())
		{
			blobRef.Metadata["SoftDeleted"] = values.First();
		}
		values = null;
		response.Headers.TryGetValues("x-ms-meta-CreationTime", out values);
		if (values != null && values.Any())
		{
			blobRef.Metadata["CreationTime"] = values.First();
		}
		values = null;
		response.Headers.TryGetValues("x-ms-meta-IncrementalDeletedDate", out values);
		if (values != null && values.Any())
		{
			blobRef.Metadata["IncrementalDeletedDate"] = values.First();
		}
		values = null;
		response.Headers.TryGetValues("x-ms-meta-IncrementalDeletedRequestId", out values);
		if (values != null && values.Any())
		{
			blobRef.Metadata["IncrementalDeletedRequestId"] = values.First();
		}
	}
}
