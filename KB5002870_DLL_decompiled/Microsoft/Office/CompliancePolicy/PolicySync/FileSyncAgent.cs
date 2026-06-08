using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.CompliancePolicy.Monitor;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

public sealed class FileSyncAgent
{
	private const string SyncFileDefaultOperationName = "SyncFile";

	private static readonly Dictionary<ConfigurationObjectType, SyncFileType> ConfigurationObjectToSyncFileTypeMap = new Dictionary<ConfigurationObjectType, SyncFileType>
	{
		{
			ConfigurationObjectType.TenantPolicyConfig,
			SyncFileType.TenantUnifiedPolicySetting
		},
		{
			ConfigurationObjectType.CustomClassification,
			SyncFileType.TenantDlpSensitiveInformationType
		},
		{
			ConfigurationObjectType.AuditAlertConfig,
			SyncFileType.TenantAuditAlertPolicy
		}
	};

	private readonly IFileSyncStoreFacade fileSyncStore;

	private readonly FileSyncClient fileSyncWsClient;

	private readonly ExecutionLog logProvider;

	private readonly IMonitoringNotification monitor;

	private readonly PerfCounterProvider perfCounterProvider;

	private readonly string fileSyncDiagnosticHeader;

	public FileSyncAgent(IFileSyncStoreFacade fileSyncStore, FileSyncClient fileSyncWsClient, ExecutionLog logProvider, PerfCounterProvider perfCounterProvider, IMonitoringNotification monitor)
		: this(fileSyncStore, fileSyncWsClient, logProvider, perfCounterProvider, monitor, null)
	{
	}

	public FileSyncAgent(IFileSyncStoreFacade fileSyncStore, FileSyncClient fileSyncWsClient, ExecutionLog logProvider, PerfCounterProvider perfCounterProvider, IMonitoringNotification monitor, string fileSyncDiagnosticHeader)
	{
		ArgumentValidator.ThrowIfNull("fileSyncStore", fileSyncStore);
		ArgumentValidator.ThrowIfNull("fileSyncWsClient", fileSyncWsClient);
		ArgumentValidator.ThrowIfNull("logProvider", logProvider);
		ArgumentValidator.ThrowIfNull("perfCounterProvider", perfCounterProvider);
		ArgumentValidator.ThrowIfNull("monitor", monitor);
		this.fileSyncStore = fileSyncStore;
		this.fileSyncWsClient = fileSyncWsClient;
		this.logProvider = logProvider;
		this.perfCounterProvider = perfCounterProvider;
		this.monitor = monitor;
		this.fileSyncDiagnosticHeader = fileSyncDiagnosticHeader;
	}

	public async Task RunFileSyncAsync(ConfigurationObjectType syncType, string syncSvcUrl, TenantInfo tenantInfo)
	{
		ArgumentValidator.ThrowIfNull("syncType", syncType);
		ArgumentValidator.ThrowIfNullOrEmpty("syncSvcUrl", syncSvcUrl);
		ArgumentValidator.ThrowIfNull("tenantInfo", tenantInfo);
		perfCounterProvider.Increment("Attempted Sync Calls Per Second");
		Exception executionException = null;
		logProvider.LogInformation("UnifiedPolicyFileSyncAgent", tenantInfo.TenantId.ToString(), null, string.Format(CultureInfo.InvariantCulture, "RunFileSync Invoked for syncType-{0}", new object[1] { syncType }));
		using FileSyncOptics syncStatistics = new FileSyncOptics(logProvider);
		syncStatistics.SyncType = syncType;
		syncStatistics.TenantIdString = tenantInfo.TenantId.ToString();
		syncStatistics.IsSyncSuccessful = false;
		tenantInfo.LastAttemptedSyncUTC = DateTime.UtcNow;
		try
		{
			string preferredSyncSvcUrl = (string.IsNullOrEmpty(tenantInfo.SyncSvcUrl) ? syncSvcUrl : tenantInfo.SyncSvcUrl);
			IFileSyncResponse fileSyncResponse = await InvokeWebServiceAsync(syncType, preferredSyncSvcUrl, tenantInfo, syncStatistics);
			if (fileSyncResponse.ResponseType == FileSyncResponseType.Failed && !string.Equals(preferredSyncSvcUrl, syncSvcUrl, StringComparison.OrdinalIgnoreCase))
			{
				fileSyncResponse = await InvokeWebServiceAsync(syncType, syncSvcUrl, tenantInfo, syncStatistics);
			}
			ActOnResponse(fileSyncResponse, syncType, tenantInfo, syncStatistics);
			syncStatistics.IsSyncSuccessful = true;
		}
		catch (SyncAgentExceptionBase syncAgentExceptionBase)
		{
			executionException = (syncStatistics.ErrorType = syncAgentExceptionBase);
			throw;
		}
		catch (AggregateException ex2)
		{
			executionException = ex2.Flatten();
			syncStatistics.ErrorType = ex2;
			throw;
		}
		catch (GrayException ex3)
		{
			executionException = ex3;
			syncStatistics.ErrorType = ex3;
			throw new SyncAgentPermanentException(ex3.Message, ex3);
		}
		catch (Exception ex4)
		{
			executionException = (syncStatistics.ErrorType = ex4);
			throw;
		}
		finally
		{
			perfCounterProvider.Increment("Completed Sync Calls Per Second");
			logProvider.LogInformation("UnifiedPolicyFileSyncAgent", tenantInfo.TenantId.ToString(), null, string.Format(CultureInfo.InvariantCulture, "RunFileSync exiting for syncType-{0}", new object[1] { syncType }));
			if (executionException != null)
			{
				LogErrorHelper(tenantInfo.TenantId.ToString(), executionException);
				tenantInfo.LastErrorTimeUTC = DateTime.UtcNow;
				tenantInfo.LastErrors = new string[1] { executionException.ToLogString() };
			}
		}
	}

	private static string GetDetailedHttpResponseString(IFileSyncResponse fileSyncResponse)
	{
		int num = 0;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(fileSyncResponse.ToLogString());
		foreach (IHttpResponseData individualHttpResponse in fileSyncResponse.IndividualHttpResponses)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "Retry={0} Message={1}", new object[2]
			{
				++num,
				individualHttpResponse.ToLogString()
			}));
		}
		return stringBuilder.ToString();
	}

	private static string ExtractExistingFileIdFromTenantInfo(ConfigurationObjectType syncType, TenantInfo tenantInfo)
	{
		string result = string.Empty;
		SyncInfo value = null;
		if (tenantInfo.SyncInfoTable != null)
		{
			tenantInfo.SyncInfoTable.TryGetValue(syncType, out value);
		}
		if (value != null)
		{
			byte[] currentSyncCookie = value.CurrentSyncCookie;
			if (currentSyncCookie != null)
			{
				result = Encoding.UTF8.GetString(currentSyncCookie);
			}
		}
		return result;
	}

	private static bool ShouldRetry(HttpResponseData fileSyncWSResponse)
	{
		if (fileSyncWSResponse.FileSyncException != null && fileSyncWSResponse.FileSyncException is WebException)
		{
			return true;
		}
		if (fileSyncWSResponse.FileSyncException == null)
		{
			switch (fileSyncWSResponse.Status)
			{
			case HttpStatusCode.MovedPermanently:
			case HttpStatusCode.BadRequest:
			case HttpStatusCode.Unauthorized:
			case HttpStatusCode.Forbidden:
			case HttpStatusCode.NotFound:
			case HttpStatusCode.InternalServerError:
				return true;
			}
		}
		return false;
	}

	private static void UpdateSyncStateWithSuccess(TenantInfo tenantInfo)
	{
		tenantInfo.LastSuccessfulSyncUTC = DateTime.UtcNow;
		tenantInfo.LastErrors = null;
		tenantInfo.LastErrorTimeUTC = null;
	}

	private async Task<IFileSyncResponse> InvokeWebServiceAsync(ConfigurationObjectType syncType, string syncSvcUrl, TenantInfo tenantInfo, FileSyncOptics syncStatistics)
	{
		perfCounterProvider.Increment("Web Service Sync Calls Attempted");
		try
		{
			string existingFileId = ExtractExistingFileIdFromTenantInfo(syncType, tenantInfo);
			if (ConfigurationObjectToSyncFileTypeMap.ContainsKey(syncType))
			{
				SyncFileType syncFileType = ConfigurationObjectToSyncFileTypeMap[syncType];
				string clientCorrelationId = Guid.NewGuid().ToString();
				Uri syncServiceUriForFileSync = new Uri(syncSvcUrl);
				UriBuilder uriBuilder = new UriBuilder(syncServiceUriForFileSync);
				string uriBuilderBasePath = uriBuilder.Path.TrimEnd('/');
				if (!uriBuilderBasePath.EndsWith("SyncFile", StringComparison.InvariantCultureIgnoreCase))
				{
					uriBuilder.Path = uriBuilderBasePath + "/SyncFile";
				}
				PolicyFileSyncRequest policyFileSyncRequest = new PolicyFileSyncRequest("UnifiedPolicyFileSyncAgent", fileSyncDiagnosticHeader, clientCorrelationId, tenantInfo.TenantId, syncFileType, uriBuilder.Uri, existingFileId);
				IFileSyncResponse fileSyncResponse = await fileSyncWsClient.GetAsync(policyFileSyncRequest, default(CancellationToken), logProvider, ShouldRetry);
				syncStatistics.WebServiceLatency = fileSyncResponse.Latency;
				UpdateAverageLatencyPerfCounter("Web Service Call Latency in Ticks", fileSyncResponse.Latency, "Web Service Call Latency in Ticks Base");
				if (fileSyncResponse.ResponseType == FileSyncResponseType.Failed || fileSyncResponse.ResponseType == FileSyncResponseType.AuthFailed || fileSyncResponse.ResponseType == FileSyncResponseType.InvalidFile || fileSyncResponse.ResponseType == FileSyncResponseType.OperationCancelled || fileSyncResponse.ResponseType == FileSyncResponseType.TenantNotFound)
				{
					perfCounterProvider.Increment("Web Service Sync Calls Failed");
				}
				syncStatistics.SyncSvcUrl = ((fileSyncResponse.NewSyncSvcUrl != null) ? fileSyncResponse.NewSyncSvcUrl.ToString() : syncSvcUrl);
				return fileSyncResponse;
			}
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Unsupported sync type {0} supplied.", new object[1] { syncType }));
		}
		catch (FileSyncClientException ex)
		{
			perfCounterProvider.Increment("Web Service Sync Calls Failed");
			throw new SyncAgentTransientException(ex.Message, ex);
		}
		catch (Exception ex2)
		{
			perfCounterProvider.Increment("Web Service Sync Calls Failed");
			throw new SyncAgentPermanentException(ex2.Message, ex2);
		}
	}

	private SyncFileContent CreateSyncFileContentObjectFromRawResponseContent(ISyncFileEnvelope syncFileEnvelope, string wsResponseString)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(wsResponseString))
			{
				throw new SyncAgentTransientException("Unexpected null or empty response returned from web service.");
			}
			XDocument xDocument = XDocument.Parse(wsResponseString);
			if (xDocument.Root == null)
			{
				throw new SyncAgentTransientException("Response XML is not in the correct format.");
			}
			XNamespace defaultNamespace = xDocument.Root.GetDefaultNamespace();
			XNamespace xNamespace = "http://schemas.microsoft.com/office/2011/mce";
			switch (syncFileEnvelope.FileType)
			{
			case SyncFileType.TenantDlpSensitiveInformationType:
			{
				List<string> contentBlobs2 = (from rp in xDocument.Descendants(xNamespace + "RulePackage")
					select rp.ToString()).ToList();
				return new SyncFileContent(ConfigurationObjectType.CustomClassification, syncFileEnvelope.FileId, syncFileEnvelope.TimeStamp, contentBlobs2);
			}
			case SyncFileType.TenantUnifiedPolicySetting:
			{
				List<string> contentBlobs3 = (from rp in xDocument.Descendants(defaultNamespace + "Content")
					select rp.ToString()).ToList();
				return new SyncFileContent(ConfigurationObjectType.TenantPolicyConfig, syncFileEnvelope.FileId, syncFileEnvelope.TimeStamp, contentBlobs3);
			}
			case SyncFileType.TenantAuditAlertPolicy:
			{
				List<string> contentBlobs = (from rp in xDocument.Descendants(defaultNamespace + "Content")
					select rp.ToString()).ToList();
				return new SyncFileContent(ConfigurationObjectType.AuditAlertConfig, syncFileEnvelope.FileId, syncFileEnvelope.TimeStamp, contentBlobs);
			}
			default:
				throw new SyncAgentPermanentException(string.Format(CultureInfo.InvariantCulture, "SyncFile Envelope FileType is unknown. [FileType:{0}, FileId:{1}, TenantId:{2}, TimeStamp:{3}]", syncFileEnvelope.FileType, syncFileEnvelope.FileId, syncFileEnvelope.TenantId, syncFileEnvelope.TimeStamp));
			}
		}
		catch (XmlException innerException)
		{
			throw new SyncAgentTransientException(string.Format(CultureInfo.InvariantCulture, "Xml Exception whe parsing response content., Xml={0}", new object[1] { wsResponseString }), innerException);
		}
	}

	private void ActOnResponse(IFileSyncResponse fileSyncResponse, ConfigurationObjectType syncType, TenantInfo tenantInfo, FileSyncOptics syncStatistics)
	{
		DateTime utcNow = DateTime.UtcNow;
		if (fileSyncResponse.NewSyncSvcUrl != null && !string.IsNullOrWhiteSpace(fileSyncResponse.NewSyncSvcUrl.ToString()))
		{
			tenantInfo.SyncSvcUrl = fileSyncResponse.NewSyncSvcUrl.GetLeftPart(UriPartial.Path);
		}
		logProvider.LogInformation("UnifiedPolicyFileSyncAgent", tenantInfo.TenantId.ToString(), null, string.Format(CultureInfo.InvariantCulture, "FileSyncResponseType '{0}' is received for processing", new object[1] { fileSyncResponse.ResponseType }));
		switch (fileSyncResponse.ResponseType)
		{
		case FileSyncResponseType.InvalidFile:
			throw new SyncAgentPermanentException(fileSyncResponse.FileParseException.Message, fileSyncResponse.FileParseException);
		case FileSyncResponseType.TenantNotFound:
			throw new SyncAgentPermanentException(string.Format(CultureInfo.InvariantCulture, "FileSyncClient failed with status TenantNotFound for tenant with id: {0}. Detailed Log Status is: {1}", new object[2]
			{
				tenantInfo.TenantId,
				GetDetailedHttpResponseString(fileSyncResponse)
			}));
		case FileSyncResponseType.OperationCancelled:
			PublishMonitoringEventsForWebServiceFailureResult(fileSyncResponse, tenantInfo.TenantId);
			perfCounterProvider.Increment("Web Service Sync Calls Failed");
			throw new SyncAgentNetworkFailureException(string.Format(CultureInfo.InvariantCulture, "FileSyncClient failed with status Failed. Detailed Log Status is: {0}", new object[1] { GetDetailedHttpResponseString(fileSyncResponse) }));
		case FileSyncResponseType.Failed:
			PublishMonitoringEventsForWebServiceFailureResult(fileSyncResponse, tenantInfo.TenantId);
			perfCounterProvider.Increment("Web Service Sync Calls Failed");
			throw new SyncAgentTransientException(string.Format(CultureInfo.InvariantCulture, "FileSyncClient failed with status Failed. Detailed Log Status is: {0}", new object[1] { GetDetailedHttpResponseString(fileSyncResponse) }));
		case FileSyncResponseType.AuthFailed:
			PublishMonitoringEventsForWebServiceFailureResult(fileSyncResponse, tenantInfo.TenantId);
			perfCounterProvider.Increment("Web Service Sync Calls Failed");
			throw new SyncAgentAuthenticationFailureException(string.Format(CultureInfo.InvariantCulture, "FileSyncClient failed with status AuthFailed. Detailed Log Status is: {0}", new object[1] { GetDetailedHttpResponseString(fileSyncResponse) }));
		case FileSyncResponseType.FileNotModified:
			UpdateSyncStateWithSuccess(tenantInfo);
			logProvider.LogInformation("UnifiedPolicyFileSyncAgent", tenantInfo.TenantId.ToString(), null, string.Format(CultureInfo.InvariantCulture, "Existing content not modified for syncType-{0}.", new object[1] { syncType }));
			perfCounterProvider.Increment("Web Service Sync Calls Succeeded");
			break;
		case FileSyncResponseType.FileNotFound:
			logProvider.LogInformation("UnifiedPolicyFileSyncAgent", tenantInfo.TenantId.ToString(), null, string.Format(CultureInfo.InvariantCulture, "No Content received. Erasing existing content(if available) for syncType-{0}.", new object[1] { syncType }));
			EraseExistingContent(syncType, tenantInfo);
			logProvider.LogInformation("UnifiedPolicyFileSyncAgent", tenantInfo.TenantId.ToString(), null, string.Format(CultureInfo.InvariantCulture, "Existing content deleted(as needed) for syncType-{0}.", new object[1] { syncType }));
			UpdateAverageLatencyPerfCounter("Data Persisting Call Latency in Ticks", DateTime.UtcNow - utcNow, "Data Persisting Call Latency in Ticks Base");
			syncStatistics.DataPersistenceLatency = DateTime.UtcNow - utcNow;
			UpdateSyncStateWithSuccess(tenantInfo);
			perfCounterProvider.Increment("Web Service Sync Calls Succeeded");
			break;
		case FileSyncResponseType.NewFileAvailable:
			if (fileSyncResponse.Envelope == null)
			{
				throw new SyncAgentTransientException(string.Format(CultureInfo.InvariantCulture, "Unexpected null response content from web service. Detailed status is: {0}", new object[1] { GetDetailedHttpResponseString(fileSyncResponse) }));
			}
			if (string.IsNullOrWhiteSpace(fileSyncResponse.Content))
			{
				throw new SyncAgentTransientException(string.Format(CultureInfo.InvariantCulture, "Unexpected empty envelope (response with No Content Blobs) received from web service. Detailed status is: {0}", new object[1] { GetDetailedHttpResponseString(fileSyncResponse) }));
			}
			PersistSyncContent(fileSyncResponse.Envelope, fileSyncResponse.Content, syncType, tenantInfo);
			logProvider.LogInformation("UnifiedPolicyFileSyncAgent", tenantInfo.TenantId.ToString(), null, string.Format(CultureInfo.InvariantCulture, "Content saved/updated for syncType-{0}.", new object[1] { syncType }));
			UpdateAverageLatencyPerfCounter("Data Persisting Call Latency in Ticks", DateTime.UtcNow - utcNow, "Data Persisting Call Latency in Ticks Base");
			syncStatistics.DataPersistenceLatency = DateTime.UtcNow - utcNow;
			UpdateSyncStateWithSuccess(tenantInfo);
			perfCounterProvider.Increment("Web Service Sync Calls Succeeded");
			break;
		default:
			logProvider.LogWarnining("UnifiedPolicyFileSyncAgent", tenantInfo.TenantId.ToString(), null, string.Format(CultureInfo.InvariantCulture, "FileSyncResponseType '{0}' is not handled in processing the response.", new object[1] { fileSyncResponse.ResponseType }));
			break;
		}
	}

	private void PublishMonitoringEventsForWebServiceFailureResult(IFileSyncResponse fileSyncResponse, Guid tenantGuid)
	{
		IHttpResponseData httpResponseData = fileSyncResponse.IndividualHttpResponses.LastOrDefault();
		if (httpResponseData != null && (httpResponseData.Status == HttpStatusCode.Unauthorized || httpResponseData.Status == HttpStatusCode.Forbidden))
		{
			monitor.PublishEvent("UnifiedPolicySync.FileSyncAuthError", tenantGuid.ToString(), string.Format(CultureInfo.InvariantCulture, "Timestamp={0};FileSyncResponse:{1};Http Response Message:{2}", new object[3]
			{
				DateTime.UtcNow,
				fileSyncResponse.ToLogString(),
				httpResponseData.ToLogString()
			}), null);
		}
	}

	private void UpdateAverageLatencyPerfCounter(string counterName, TimeSpan latency, string counterBaseName)
	{
		long value = perfCounterProvider.GetValue(counterName);
		long value2 = perfCounterProvider.GetValue(counterBaseName);
		if (value2 < 1000)
		{
			perfCounterProvider.IncrementBy(counterName, latency.Ticks, counterBaseName);
			return;
		}
		perfCounterProvider.IncrementBy(counterName, latency.Ticks - value / 1000);
		perfCounterProvider.IncrementBy(counterBaseName, 1000 - value2);
	}

	private void EraseExistingContent(ConfigurationObjectType syncType, TenantInfo tenantInfo)
	{
		logProvider.LogInformation("UnifiedPolicyFileSyncAgent", tenantInfo.TenantId.ToString(), null, string.Format(CultureInfo.InvariantCulture, "Request to erase existing content received for SyncType {0}.", new object[1] { syncType }));
		perfCounterProvider.Increment("Data Persisting Calls Attempted");
		if (syncType switch
		{
			ConfigurationObjectType.CustomClassification => fileSyncStore.DeleteExistingCustomClassifications(tenantInfo.TenantId), 
			ConfigurationObjectType.TenantPolicyConfig => fileSyncStore.DeleteExistingTenantPolicyConfig(tenantInfo.TenantId), 
			ConfigurationObjectType.AuditAlertConfig => fileSyncStore.DeleteExistingFullContentConfig(tenantInfo.TenantId), 
			_ => throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Sync type must be either CustomClassification, TenantPolicyConfig or AuditAlertConfig. Sync type specified is: {0}", new object[1] { syncType })), 
		})
		{
			perfCounterProvider.Increment("Data Persisting Calls Succeeded");
			tenantInfo.SyncInfoTable[syncType].PreviousSyncCookie = tenantInfo.SyncInfoTable[syncType].CurrentSyncCookie;
			tenantInfo.SyncInfoTable[syncType].CurrentSyncCookie = null;
			UpdateSyncStateWithSuccess(tenantInfo);
		}
		else
		{
			perfCounterProvider.Increment("Data Persisting Calls Failed");
		}
	}

	private void PersistSyncContent(ISyncFileEnvelope syncFileEnvelop, string webServiceResponseString, ConfigurationObjectType syncType, TenantInfo tenantInfo)
	{
		SyncFileContent syncFileContent = CreateSyncFileContentObjectFromRawResponseContent(syncFileEnvelop, webServiceResponseString);
		perfCounterProvider.Increment("Data Persisting Calls Attempted");
		if (syncType switch
		{
			ConfigurationObjectType.CustomClassification => fileSyncStore.SaveCustomClassifications(tenantInfo.TenantId, new CustomClassificationsConfig(syncFileContent)), 
			ConfigurationObjectType.TenantPolicyConfig => fileSyncStore.SaveTenantPolicyConfig(tenantInfo.TenantId, new TenantPolicyConfig(syncFileContent)), 
			ConfigurationObjectType.AuditAlertConfig => fileSyncStore.SaveFullContentConfig(tenantInfo.TenantId, new FullContentConfig(syncFileContent)), 
			_ => throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Sync type must be either CustomClassification, TenantPolicyConfig or AuditAlertConfig. Sync type specified is: {0}", new object[1] { syncType })), 
		})
		{
			perfCounterProvider.Increment("Data Persisting Calls Succeeded");
			tenantInfo.SyncInfoTable[syncType].PreviousSyncCookie = tenantInfo.SyncInfoTable[syncType].CurrentSyncCookie;
			tenantInfo.SyncInfoTable[syncType].CurrentSyncCookie = Encoding.UTF8.GetBytes(syncFileContent.FIleId);
			UpdateSyncStateWithSuccess(tenantInfo);
		}
		else
		{
			perfCounterProvider.Increment("Data Persisting Calls Failed");
		}
	}

	private void LogErrorHelper(string tenantId, Exception exception)
	{
		string contextData = exception.ToLogString();
		LogErrorHelper(tenantId, exception, contextData);
	}

	private void LogErrorHelper(string tenantId, Exception exception, string contextData)
	{
		if (exception != null)
		{
			logProvider.LogError("UnifiedPolicyFileSyncAgent", tenantId ?? string.Empty, null, exception, contextData);
			monitor.PublishEvent("UnifiedPolicySync.FileSyncOtherError", tenantId ?? string.Empty, "UnifiedPolicySync.FileSyncOtherError", exception);
		}
	}
}
