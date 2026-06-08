using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Web;

namespace Microsoft.AnalysisServices.Streaming.Azure;

public sealed class SharepointService
{
	[Flags]
	public enum ShadowWorkbookDownloadStatus
	{
		None = 0,
		PublishingInProgress = 1,
		TooLarge = 0x10,
		Published = 0x8000000
	}

	public enum DeferredSavebackOperationStatus
	{
		Failed,
		InProgress,
		Completed
	}

	public enum DocumentUploadDestinations
	{
		Void,
		SPO
	}

	private const string c_shadowWorkbookStatusHeaderName = "X-AS-ShadowWorkbookStatus";

	private const string c_asDiagnosticsHeaderName = "X-AS-Diagnostics";

	private const string c_etagHeaderName = "If-Match";

	private const int c_uploadWorkbookBufferSize = 32768;

	private const int c_downloadWorkbookBufferSize = 32768;

	private const int c_uploadWorkbookTimeout = 240000;

	private static readonly UriTemplate c_downloadWorkbookUriTemplate = new UriTemplate("shadowworkbooks/{etag}/?maxWorkbookSizeBytes={maxWorkbookSizeBytes}");

	private static readonly UriTemplate c_uploadModellessWorkbookUriTemplate = new UriTemplate("workbooks/{virtualServer}/{database}?workbookUrl={workbookUrl}&puid={puid}&tenantId={tenantId}&uiCultureName={uiCultureName}&operationMode=deferred&destination={destination}");

	private static readonly UriTemplate c_getDeferredSavebackStatusUriTemplate = new UriTemplate("workbooks/{virtualServer}/{database}?token={token}");

	private Uri sharepointServiceEndpoint;

	private RestClient restClient;

	private static readonly DataContractJsonSerializer s_stringSerializer = new DataContractJsonSerializer(typeof(string));

	public SharepointService(Uri clusterUri)
		: this(clusterUri, null)
	{
	}

	public SharepointService(Uri clusterUri, string asdbAccessToken)
	{
		string clientCertificateThumbprint = ServerPool.ClientCertificateThumbprint;
		sharepointServiceEndpoint = ClusterMapper.GetEndpoint(clusterUri, ClusterEndpoint.SharepointIntegrationService);
		restClient = new RestClient(clientCertificateThumbprint, asdbAccessToken);
	}

	public Stream DownloadShadowWorkbookIfExists(string workbookLocation, string etag, long maxWorkbookSizeBytes, out long workbookSize, out ShadowWorkbookDownloadStatus workbookStatus)
	{
		Uri uri = c_downloadWorkbookUriTemplate.BindByName(sharepointServiceEndpoint, new NameValueCollection
		{
			{
				"etag",
				HttpUtility.UrlEncode(HttpUtility.UrlEncode(etag))
			},
			{
				"maxWorkbookSizeBytes",
				maxWorkbookSizeBytes.ToString()
			}
		});
		ShadowWorkbookDownloadStatus parsedStatus = ShadowWorkbookDownloadStatus.None;
		Func<Uri, Stream> func = delegate(Uri uri2)
		{
			HttpWebRequest request = restClient.CreateGetRequest(uri2);
			HttpWebResponse response = AzureHttpUtility.GetResponse(request);
			string responseHeader = response.GetResponseHeader("X-AS-ShadowWorkbookStatus");
			if (string.IsNullOrWhiteSpace(responseHeader) || !Enum.TryParse<ShadowWorkbookDownloadStatus>(responseHeader, out parsedStatus))
			{
				throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "Header {0}='{1}' cannot be parsed as ShadowWorkbookDownloadStatus", new object[2] { "X-AS-ShadowWorkbookStatus", responseHeader }));
			}
			return (parsedStatus != ShadowWorkbookDownloadStatus.Published) ? null : response.GetResponseStream();
		};
		ServerPool.Diagnostics.LogInformation("Sending DownloadShadowWorkbookIfExists ETAG:{0}, URI {1}", etag, uri);
		Stream stream = restClient.HandleRequest(func, uri, "Failed to download shadow workbook", ignoreBadRequest: false);
		MemoryStream memoryStream = null;
		if (stream != null)
		{
			memoryStream = new MemoryStream();
			using (stream)
			{
				stream.CopyTo(memoryStream, 32768);
				memoryStream.Seek(0L, SeekOrigin.Begin);
			}
		}
		workbookSize = memoryStream?.Length ?? 0;
		workbookStatus = parsedStatus;
		ServerPool.Diagnostics.LogInformation("DownloadShadowWorkbookIfExists ETAG:{0} returned Status: {1} WB Size {2}", etag, parsedStatus, workbookSize);
		return memoryStream;
	}

	public IBIAzureOperationResult UploadModellessWorkbook(string puid, string tenantId, string workbookLocation, string uiCultureName, string etag, string virtualServer, string databaseName, DocumentUploadDestinations destination, Stream workbookStream, out string deferredOperationToken)
	{
		Uri uri = c_uploadModellessWorkbookUriTemplate.BindByName(sharepointServiceEndpoint, new NameValueCollection
		{
			{ "virtualServer", virtualServer },
			{ "database", databaseName },
			{ "workbookUrl", workbookLocation },
			{ "uiCultureName", uiCultureName },
			{ "puid", puid },
			{ "tenantId", tenantId },
			{
				"destination",
				destination.ToString()
			}
		});
		string token = null;
		deferredOperationToken = null;
		Func<Uri, IBIAzureOperationResult> func = (Uri uri2) => UploadModellessWorkbookImp(uri2, etag, workbookStream, out token);
		IBIAzureOperationResult result = null;
		try
		{
			if (workbookStream.CanSeek)
			{
				result = restClient.HandleRequest(func, uri, "Failed to upload model-less workbook", ignoreBadRequest: false);
			}
			else
			{
				ServerPool.Diagnostics.LogInformation("UploadModellessWorkbook: performing the request without retries since the workbook stream is not seekable");
				result = restClient.HandleRequest(func, uri, "Failed to upload model-less workbook", ignoreBadRequest: false, (WebException ex2) => false);
			}
			deferredOperationToken = token;
		}
		catch (BIAzureOperationException ex)
		{
			if (!TryGetOperationResultFromWebResponse(ex.HttpWebResponse, out result))
			{
				throw ex;
			}
		}
		return result;
	}

	public IBIAzureOperationResult GetDeferredUploadStatus(string virtualServer, string databaseName, string deferredOperationToken, out DeferredSavebackOperationStatus savebackStatus)
	{
		savebackStatus = DeferredSavebackOperationStatus.Failed;
		Uri uri = c_getDeferredSavebackStatusUriTemplate.BindByName(sharepointServiceEndpoint, new NameValueCollection
		{
			{ "virtualServer", virtualServer },
			{ "database", databaseName },
			{ "token", deferredOperationToken }
		});
		DeferredSavebackOperationStatus status = DeferredSavebackOperationStatus.Failed;
		Func<Uri, IBIAzureOperationResult> func = (Uri uri2) => GetDeferredSavebackStatusImp(uri2, out status);
		IBIAzureOperationResult result = null;
		try
		{
			result = restClient.HandleRequest(func, uri, "Failed to retrieve deferred saveback status", ignoreBadRequest: false);
			savebackStatus = status;
		}
		catch (BIAzureOperationException ex)
		{
			if (!TryGetOperationResultFromWebResponse(ex.HttpWebResponse, out result))
			{
				throw ex;
			}
		}
		return result;
	}

	private IBIAzureOperationResult UploadModellessWorkbookImp(Uri uri, string etag, Stream workbookStream, out string deferredOperationToken)
	{
		deferredOperationToken = null;
		if (workbookStream.CanSeek)
		{
			workbookStream.Seek(0L, SeekOrigin.Begin);
		}
		HttpWebRequest httpWebRequest = restClient.CreatePostRequest(uri);
		Database.ConfigureServicePoint(uri);
		httpWebRequest.Timeout = 240000;
		httpWebRequest.Headers.Add("If-Match", etag);
		httpWebRequest.SendChunked = true;
		using (Stream destination = httpWebRequest.GetRequestStream())
		{
			workbookStream.CopyTo(destination, 32768);
		}
		HttpWebResponse response = AzureHttpUtility.GetResponse(httpWebRequest);
		if (!TryGetOperationResultFromWebResponse(response, out var result))
		{
			throw new InvalidDataException("Unable to extract operation result from web response");
		}
		if (result.Success)
		{
			using (Stream stream = response.GetResponseStream())
			{
				deferredOperationToken = (string)s_stringSerializer.ReadObject(stream);
			}
			if (string.IsNullOrWhiteSpace(deferredOperationToken))
			{
				throw new InvalidDataException("Unable to extract deferred operation token from web response");
			}
		}
		return result;
	}

	private IBIAzureOperationResult GetDeferredSavebackStatusImp(Uri uri, out DeferredSavebackOperationStatus savebackStatus)
	{
		savebackStatus = DeferredSavebackOperationStatus.Failed;
		HttpWebRequest request = restClient.CreateGetRequest(uri);
		HttpWebResponse response = AzureHttpUtility.GetResponse(request);
		if (!TryGetOperationResultFromWebResponse(response, out var result))
		{
			throw new InvalidDataException("Unable to extract operation result from web response");
		}
		string value = null;
		if (result.Success)
		{
			using Stream stream = response.GetResponseStream();
			value = (string)s_stringSerializer.ReadObject(stream);
		}
		if (string.IsNullOrWhiteSpace(value) || !Enum.TryParse<DeferredSavebackOperationStatus>(value, ignoreCase: true, out savebackStatus))
		{
			throw new InvalidDataException("Unable to parse the status of the deferred saveback operation");
		}
		return result;
	}

	private bool TryGetOperationResultFromWebResponse(HttpWebResponse response, out IBIAzureOperationResult result)
	{
		result = null;
		if (response == null)
		{
			return false;
		}
		if (response.StatusCode == HttpStatusCode.OK)
		{
			result = new BIAzureOperationResult(success: true);
			return true;
		}
		string responseHeader = response.GetResponseHeader("X-AS-Diagnostics");
		if (!string.IsNullOrWhiteSpace(responseHeader))
		{
			result = new BIAzureOperationResult(responseHeader);
			return true;
		}
		ServerPool.Diagnostics.LogWarning(string.Format(CultureInfo.InvariantCulture, "The http response was unsuccessful (StatusCode = {0}) but the {1} header did not exist", new object[2]
		{
			response.StatusCode.ToString(),
			"X-AS-Diagnostics"
		}));
		return false;
	}
}
