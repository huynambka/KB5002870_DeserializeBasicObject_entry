using System;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Runtime.Serialization.Json;
using System.ServiceModel;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

public sealed class PolicySyncClientProxy : IPolicySyncWebserviceClient, IDisposable
{
	private sealed class EmptyResultType
	{
	}

	private const string GetChangesApiName = "GetChanges";

	private const string PublishStatusApiName = "PublishStatus";

	private const string PublishMonitoringStatusApiName = "PublishMonitoringStatus";

	private readonly HttpClient httpClient;

	private readonly HttpSessionConfig sessionConfig = new HttpSessionConfig();

	private readonly string partnerName;

	private Uri syncEndpointBaseUri;

	private Uri getChangesUri;

	private Uri publishStatusUri;

	private Uri publishMonitoringStatusUri;

	private Guid currentTenantId;

	private ConfigurationObjectType currentObjectType;

	private bool disposed;

	internal PolicySyncClientProxy(EndpointAddress endpointAddress, ICredentials credentials, string partnerName, ExecutionLog logProvider, bool enableGzipCompression)
	{
		string text = endpointAddress.Uri.AbsoluteUri.TrimEnd('/') + '/';
		if (text.EndsWith("/soap/"))
		{
			int length = text.Length - "soap/".Length;
			text = text.Substring(0, length);
		}
		this.partnerName = partnerName;
		httpClient = new HttpClient(logProvider);
		sessionConfig.ContentType = "application/json";
		sessionConfig.Accept = "application/json";
		sessionConfig.Method = "POST";
		sessionConfig.Headers = new WebHeaderCollection();
		sessionConfig.ReadWebExceptionResponseStream = true;
		sessionConfig.MaximumResponseBodyLength = 26214400L;
		if (enableGzipCompression)
		{
			sessionConfig.Headers["Accept-Encoding"] = "gzip";
		}
		if (credentials != null)
		{
			sessionConfig.Credentials = credentials;
			sessionConfig.Headers["Authorization"] = "Bearer";
			sessionConfig.PreAuthenticate = true;
		}
		UpdateLastKnownGoodUris(new Uri(text));
	}

	public static PolicySyncClientProxy Create(EndpointAddress endpointAddress, ICredentials credentials, string partnerName, ExecutionLog logProvider, bool enableGzipCompression)
	{
		ArgumentValidator.ThrowIfNull("endpointAddress", endpointAddress);
		ArgumentValidator.ThrowIfNullOrEmpty("partnerName", partnerName);
		ArgumentValidator.ThrowIfNull("credentials", credentials);
		return new PolicySyncClientProxy(endpointAddress, credentials, partnerName, logProvider, enableGzipCompression);
	}

	public PolicyChange GetSingleTenantChanges(TenantCookie tenantCookie)
	{
		ArgumentValidator.ThrowIfNull("tenantCookie", tenantCookie);
		PolicyChange result = null;
		CallWithRequestCleanupWrapper(delegate
		{
			SetRequestPayload(typeof(GetChangesRequest), CreateGetChangesRequest(tenantCookie));
			ICancelableAsyncResult cancelableAsyncResult = httpClient.BeginDownload(getChangesUri, sessionConfig, null, null);
			cancelableAsyncResult.AsyncWaitHandle.WaitOne();
			PolicyChangeBatch policyChangeBatch = ProcessDownload<PolicyChangeBatch>(cancelableAsyncResult);
			result = GetPolicyChangeFromBatch(tenantCookie.TenantId, policyChangeBatch);
		});
		return result;
	}

	public IAsyncResult BeginGetSingleTenantChanges(TenantCookie tenantCookie, AsyncCallback userCallback, object stateObject)
	{
		ArgumentValidator.ThrowIfNull("tenantCookie", tenantCookie);
		ArgumentValidator.ThrowIfNull("userCallback must not be null. if calling in synchronous fashion, use GetSingleTenantChanges API instead", userCallback);
		SetRequestPayload(typeof(GetChangesRequest), CreateGetChangesRequest(tenantCookie));
		currentTenantId = tenantCookie.TenantId;
		return httpClient.BeginDownload(getChangesUri, sessionConfig, userCallback, stateObject);
	}

	public PolicyChange EndGetSingleTenantChanges(IAsyncResult asyncResult)
	{
		ICancelableAsyncResult cancelableAsyncResult = asyncResult as ICancelableAsyncResult;
		ArgumentValidator.ThrowIfNull("asyncResult must not be null and must be ICancelableAsyncResult type", asyncResult);
		PolicyChange result = null;
		CallWithRequestCleanupWrapper(delegate
		{
			Guid tenantId = currentTenantId;
			PolicyChangeBatch policyChangeBatch = ProcessDownload<PolicyChangeBatch>(cancelableAsyncResult);
			result = GetPolicyChangeFromBatch(tenantId, policyChangeBatch);
		});
		return result;
	}

	public PolicyChangeBatch GetChanges(GetChangesRequest request)
	{
		ArgumentValidator.ThrowIfNull("request", request);
		PolicyChangeBatch result = null;
		CallWithRequestCleanupWrapper(delegate
		{
			SetRequestPayload(typeof(GetChangesRequest), request);
			ICancelableAsyncResult cancelableAsyncResult = httpClient.BeginDownload(getChangesUri, sessionConfig, null, null);
			cancelableAsyncResult.AsyncWaitHandle.WaitOne();
			result = ProcessDownload<PolicyChangeBatch>(cancelableAsyncResult);
		});
		return result;
	}

	public IAsyncResult BeginGetChanges(GetChangesRequest request, AsyncCallback userCallback, object stateObject)
	{
		ArgumentValidator.ThrowIfNull("request", request);
		ArgumentValidator.ThrowIfNull("userCallback must not be null. if calling in synchronous fashion, use GetChanges API instead", userCallback);
		SetRequestPayload(typeof(GetChangesRequest), request);
		return httpClient.BeginDownload(getChangesUri, sessionConfig, userCallback, stateObject);
	}

	public PolicyChangeBatch EndGetChanges(IAsyncResult asyncResult)
	{
		ICancelableAsyncResult cancelableAsyncResult = asyncResult as ICancelableAsyncResult;
		ArgumentValidator.ThrowIfNull("asyncResult must not be null and must be ICancelableAsyncResult type", asyncResult);
		PolicyChangeBatch result = null;
		CallWithRequestCleanupWrapper(delegate
		{
			result = ProcessDownload<PolicyChangeBatch>(cancelableAsyncResult);
		});
		return result;
	}

	public PolicyConfigurationBase GetObject(SyncCallerContext callerContext, Guid tenantId, ConfigurationObjectType objectType, Guid objectId, bool includeDeletedObjects)
	{
		ArgumentValidator.ThrowIfNull("callerContext", callerContext);
		ArgumentValidator.ThrowIfNull("objectType", objectType);
		Uri getObjectUri = GetObjectRequestUri(tenantId, objectType, objectId, includeDeletedObjects);
		GetObjectRequest request = new GetObjectRequest
		{
			callerContext = SyncCallerContext.Create(partnerName)
		};
		PolicyConfigurationBase getResult = null;
		CallWithRequestCleanupWrapper(delegate
		{
			SetRequestPayload(typeof(GetObjectRequest), request);
			ICancelableAsyncResult cancelableAsyncResult = httpClient.BeginDownload(getObjectUri, sessionConfig, null, null);
			cancelableAsyncResult.AsyncWaitHandle.WaitOne();
			getResult = ParseGetObjectResult(objectType, cancelableAsyncResult);
		});
		return getResult;
	}

	public IAsyncResult BeginGetObject(SyncCallerContext callerContext, Guid tenantId, ConfigurationObjectType objectType, Guid objectId, bool includeDeletedObjects, AsyncCallback userCallback, object stateObject)
	{
		ArgumentValidator.ThrowIfNull("callerContext", callerContext);
		ArgumentValidator.ThrowIfNull("objectType", objectType);
		Uri objectRequestUri = GetObjectRequestUri(tenantId, objectType, objectId, includeDeletedObjects);
		GetObjectRequest getObjectRequest = new GetObjectRequest();
		getObjectRequest.callerContext = SyncCallerContext.Create(partnerName);
		GetObjectRequest request = getObjectRequest;
		SetRequestPayload(typeof(GetObjectRequest), request);
		currentObjectType = objectType;
		return httpClient.BeginDownload(objectRequestUri, sessionConfig, userCallback, stateObject);
	}

	public PolicyConfigurationBase EndGetObject(IAsyncResult asyncResult)
	{
		ICancelableAsyncResult cancelableAsyncResult = asyncResult as ICancelableAsyncResult;
		ArgumentValidator.ThrowIfNull("asyncResult must not be null and must be ICancelableAsyncResult type", asyncResult);
		PolicyConfigurationBase getResult = null;
		CallWithRequestCleanupWrapper(delegate
		{
			getResult = ParseGetObjectResult(currentObjectType, cancelableAsyncResult);
		});
		return getResult;
	}

	public void PublishStatus(PublishStatusRequest request)
	{
		ArgumentValidator.ThrowIfNull("request", request);
		CallWithRequestCleanupWrapper(delegate
		{
			SetRequestPayload(typeof(PublishStatusRequest), request);
			ICancelableAsyncResult cancelableAsyncResult = httpClient.BeginDownload(publishStatusUri, sessionConfig, null, null);
			cancelableAsyncResult.AsyncWaitHandle.WaitOne();
			ProcessDownload<EmptyResultType>(cancelableAsyncResult);
		});
	}

	public IAsyncResult BeginPublishStatus(PublishStatusRequest request, AsyncCallback userCallback, object stateObject)
	{
		ArgumentValidator.ThrowIfNull("request", request);
		ArgumentValidator.ThrowIfNull("userCallback must not be null. if calling in sync fashion, use PublishStatus API instead", userCallback);
		SetRequestPayload(typeof(PublishStatusRequest), request);
		return httpClient.BeginDownload(publishStatusUri, sessionConfig, userCallback, stateObject);
	}

	public void EndPublishStatus(IAsyncResult asyncResult)
	{
		ICancelableAsyncResult cancelableAsyncResult = asyncResult as ICancelableAsyncResult;
		ArgumentValidator.ThrowIfNull("asyncResult must not be null and must be ICancelableAsyncResult type", asyncResult);
		CallWithRequestCleanupWrapper(delegate
		{
			ProcessDownload<EmptyResultType>(cancelableAsyncResult);
		});
	}

	public void PublishMonitoringStatus(PublishMonitoringStatusRequest request)
	{
		ArgumentValidator.ThrowIfNull("request", request);
		CallWithRequestCleanupWrapper(delegate
		{
			SetRequestPayload(typeof(PublishMonitoringStatusRequest), request);
			ICancelableAsyncResult cancelableAsyncResult = httpClient.BeginDownload(publishMonitoringStatusUri, sessionConfig, null, null);
			cancelableAsyncResult.AsyncWaitHandle.WaitOne();
			ProcessDownload<EmptyResultType>(cancelableAsyncResult);
		});
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	internal void UpdateLastKnownGoodUris(Uri requestUri)
	{
		string text = requestUri.AbsoluteUri.TrimEnd('/') + '/';
		int num = text.LastIndexOf("GetChanges");
		if (num < 0)
		{
			num = text.LastIndexOf("PublishStatus");
			if (num < 0)
			{
				num = text.LastIndexOf("PublishMonitoringStatus");
			}
		}
		if (num >= 0)
		{
			text = text.Substring(0, num);
		}
		syncEndpointBaseUri = new Uri(text);
		getChangesUri = new Uri(syncEndpointBaseUri, "GetChanges");
		publishStatusUri = new Uri(syncEndpointBaseUri, "PublishStatus");
		publishMonitoringStatusUri = new Uri(syncEndpointBaseUri, "PublishMonitoringStatus");
	}

	private static T DeserializeResult<T>(Stream resultStream)
	{
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(T));
		return (T)dataContractJsonSerializer.ReadObject(resultStream);
	}

	private static void ProcessFailedDownload(DownloadResult downloadResult)
	{
		if (downloadResult.StatusCode == HttpStatusCode.BadRequest && downloadResult.ResponseStream != null)
		{
			SyncAgentExceptionBase syncAgentExceptionBase = null;
			try
			{
				PolicySyncTransientFaultResult policySyncTransientFaultResult = DeserializeResult<PolicySyncTransientFaultResult>(downloadResult.ResponseStream);
				if (policySyncTransientFaultResult != null && policySyncTransientFaultResult.Detail != null)
				{
					syncAgentExceptionBase = new SyncAgentTransientException(policySyncTransientFaultResult.Detail.Message, policySyncTransientFaultResult.Detail.IsPerObjectException);
				}
			}
			catch (Exception)
			{
				try
				{
					downloadResult.ResponseStream.Position = 0L;
					PolicySyncPermanentFaultResult policySyncPermanentFaultResult = DeserializeResult<PolicySyncPermanentFaultResult>(downloadResult.ResponseStream);
					if (policySyncPermanentFaultResult != null && policySyncPermanentFaultResult.Detail != null)
					{
						syncAgentExceptionBase = new SyncAgentPermanentException(policySyncPermanentFaultResult.Detail.Message, policySyncPermanentFaultResult.Detail.IsPerObjectException);
					}
				}
				catch (Exception)
				{
				}
			}
			if (syncAgentExceptionBase != null)
			{
				throw syncAgentExceptionBase;
			}
		}
		if (downloadResult.IsRetryable)
		{
			throw new SyncAgentTransientException(downloadResult.Exception.Message, downloadResult.Exception, isPerObjectException: false);
		}
		throw new SyncAgentPermanentException(downloadResult.Exception.Message, downloadResult.Exception, isPerObjectException: false);
	}

	private PolicyChange GetPolicyChangeFromBatch(Guid tenantId, PolicyChangeBatch policyChangeBatch)
	{
		PolicyChange policyChange = null;
		if (policyChangeBatch != null)
		{
			policyChange = new PolicyChange();
			policyChange.Changes = policyChangeBatch.Changes;
			TenantCookie tenantCookie = null;
			if (policyChangeBatch.NewCookies != null)
			{
				policyChangeBatch.NewCookies.TryGetCookie(tenantId, out tenantCookie);
			}
			policyChange.NewCookie = tenantCookie;
			policyChange.LastKnownGoodEndpointUri = syncEndpointBaseUri;
		}
		return policyChange;
	}

	private void Dispose(bool disposing)
	{
		if (disposed && disposing && httpClient != null)
		{
			httpClient.Dispose();
		}
		disposed = true;
	}

	private T ProcessDownload<T>(ICancelableAsyncResult asyncResult)
	{
		T result = default(T);
		DownloadResult downloadResult = null;
		try
		{
			downloadResult = httpClient.EndDownload(asyncResult);
			if (downloadResult.IsSucceeded)
			{
				result = ProcessSuccessfulDownload<T>(downloadResult);
				UpdateLastKnownGoodUris(downloadResult.LastKnownRequestedUri);
			}
			else
			{
				ProcessFailedDownload(downloadResult);
			}
		}
		finally
		{
			if (downloadResult != null && downloadResult.ResponseStream != null)
			{
				downloadResult.ResponseStream.Dispose();
				downloadResult.ResponseStream = null;
			}
		}
		return result;
	}

	private T ProcessSuccessfulDownload<T>(DownloadResult downloadResult)
	{
		T result = default(T);
		if (typeof(T) == typeof(EmptyResultType))
		{
			return result;
		}
		string text = downloadResult.ResponseHeaders[HttpResponseHeader.ContentType];
		if (string.IsNullOrEmpty(text) || text.IndexOfAny("application/json".ToCharArray()) == -1)
		{
			throw new SyncAgentPermanentException(string.Format(CultureInfo.InvariantCulture, "Expect the returned content type header to be 'application/json' but got {0} instead", new object[1] { text }));
		}
		if (downloadResult.ResponseStream == null || downloadResult.ResponseStream.Length == 0)
		{
			throw new SyncAgentPermanentException("Unexpected response stream being empty");
		}
		downloadResult.ResponseStream.Position = 0L;
		string text2 = downloadResult.ResponseHeaders[HttpResponseHeader.ContentEncoding];
		if (!string.IsNullOrEmpty(text2) && text2.Equals("gzip", StringComparison.OrdinalIgnoreCase))
		{
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (GZipStream gZipStream = new GZipStream(downloadResult.ResponseStream, CompressionMode.Decompress, leaveOpen: true))
				{
					byte[] array = new byte[4096];
					while (true)
					{
						int num = gZipStream.Read(array, 0, array.Length);
						if (num == 0)
						{
							break;
						}
						memoryStream.Write(array, 0, num);
					}
				}
				memoryStream.Flush();
				memoryStream.Position = 0L;
				return DeserializeResult<T>(memoryStream);
			}
		}
		return DeserializeResult<T>(downloadResult.ResponseStream);
	}

	private void CallWithRequestCleanupWrapper(Action action)
	{
		try
		{
			action();
		}
		finally
		{
			if (sessionConfig.RequestStream != null)
			{
				sessionConfig.RequestStream.Dispose();
				sessionConfig.RequestStream = null;
			}
			currentTenantId = Guid.Empty;
		}
	}

	private void SetRequestPayload(Type requestType, object request)
	{
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(requestType);
		MemoryStream memoryStream = new MemoryStream();
		dataContractJsonSerializer.WriteObject(memoryStream, request);
		memoryStream.Flush();
		memoryStream.Position = 0L;
		sessionConfig.RequestStream = memoryStream;
	}

	private GetChangesRequest CreateGetChangesRequest(TenantCookie tenantCookie)
	{
		TenantCookieCollection tenantCookieCollection = new TenantCookieCollection(tenantCookie.Workload, tenantCookie.ObjectType);
		tenantCookieCollection[tenantCookie.TenantId] = tenantCookie;
		GetChangesRequest getChangesRequest = new GetChangesRequest();
		getChangesRequest.CallerContext = SyncCallerContext.Create(partnerName);
		getChangesRequest.TenantCookies = tenantCookieCollection;
		return getChangesRequest;
	}

	private Uri GetObjectRequestUri(Guid tenantId, ConfigurationObjectType objectType, Guid objectId, bool includeDeletedObjects)
	{
		string relativeUri = $"GetObject?tenantId={tenantId}&objectType={objectType}&objectId={objectId}&includeDeletedObjects={includeDeletedObjects}";
		return new Uri(syncEndpointBaseUri, relativeUri);
	}

	private PolicyConfigurationBase ParseGetObjectResult(ConfigurationObjectType objectType, ICancelableAsyncResult asyncResult)
	{
		PolicyConfigurationBase result = null;
		switch (objectType)
		{
		case ConfigurationObjectType.Policy:
		{
			GetObjectResultForPolicy getObjectResultForPolicy = ProcessDownload<GetObjectResultForPolicy>(asyncResult);
			result = getObjectResultForPolicy.GetObjectResult;
			break;
		}
		case ConfigurationObjectType.Rule:
		{
			GetObjectResultForRule getObjectResultForRule = ProcessDownload<GetObjectResultForRule>(asyncResult);
			result = getObjectResultForRule.GetObjectResult;
			break;
		}
		case ConfigurationObjectType.Binding:
		{
			GetObjectResultForBinding getObjectResultForBinding = ProcessDownload<GetObjectResultForBinding>(asyncResult);
			result = getObjectResultForBinding.GetObjectResult;
			break;
		}
		case ConfigurationObjectType.Association:
		{
			GetObjectResultForAssociation getObjectResultForAssociation = ProcessDownload<GetObjectResultForAssociation>(asyncResult);
			result = getObjectResultForAssociation.GetObjectResult;
			break;
		}
		}
		return result;
	}
}
