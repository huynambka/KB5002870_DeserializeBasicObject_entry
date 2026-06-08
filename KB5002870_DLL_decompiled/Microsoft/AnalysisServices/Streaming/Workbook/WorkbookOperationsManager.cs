using System;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.Caching;
using System.Security.Principal;
using System.Threading;
using System.Web;
using Microsoft.AnalysisServices.Streaming.Azure;

namespace Microsoft.AnalysisServices.Streaming.Workbook;

public static class WorkbookOperationsManager
{
	private const int c_savebackStatusPollingIntervalMilliseconds = 5000;

	private const int c_savebackStatusMaxPollingTimeSeconds = 1200;

	private const string c_largeWorkbooksCacheName = "LargeWorkbooksCache";

	private const int c_largeWorkbooksCacheItemExpireDurationInHours = 1;

	private const int c_largeWorkbooksCacheSizeLimitMB = 10;

	private const string c_largeWorkbooksCacheFormat = "LargeWorkbooksLicense-{0}-{1}";

	private static readonly NameValueCollection largeWorkbooksCacheSettings = new NameValueCollection(1) { 
	{
		"cacheMemoryLimitMegabytes",
		Convert.ToString(10, CultureInfo.InvariantCulture)
	} };

	private static readonly TimeSpan largeWorkbooksCacheDuration = TimeSpan.FromHours(1.0);

	private static readonly MemoryCache largeWorkbooksCache = new MemoryCache("LargeWorkbooksCache", largeWorkbooksCacheSettings);

	public static IShadowWorkbook GetShadowWorkbook(string tenantId, string workbookLocation, string etag, long maxWorkbookSizeBytes, Guid correlationId)
	{
		LogWarning(correlationId, "Start GetShadowWorkbook tenantID={0}, ETAG={1}, Max Size={2}bytes", tenantId, etag, maxWorkbookSizeBytes);
		if (string.IsNullOrWhiteSpace(tenantId))
		{
			LogError(correlationId, "GetShadowWorkbook: TenantId is null");
			return null;
		}
		try
		{
			Uri fixedClusterForTenant = ClusterMapper.GetFixedClusterForTenant(tenantId, null, ClusterEndpoint.SharepointIntegrationService);
			LogInformation(correlationId, "Cluster determined GetShadowWorkbook tenantID={0}, ETAG={1}, Cluster=[{2}]", tenantId, etag, fixedClusterForTenant);
			if (fixedClusterForTenant == null)
			{
				return null;
			}
			return new ShadowWorkbook(fixedClusterForTenant, workbookLocation, etag, maxWorkbookSizeBytes, correlationId);
		}
		catch (InvalidOperationException ex)
		{
			LogError(correlationId, "GetShadowWorkbook: Exception {0}", ex.Message);
		}
		return null;
	}

	public static IBIAzureOperationResult UploadModellessWorkbook(string puid, string tenantId, string workbookLocation, string uiCultureName, string etag, string clonedDatabaseLocation, Guid correlationId, Stream workbookStream)
	{
		return UploadModellessWorkbookInternal(puid, tenantId, workbookLocation, uiCultureName, etag, clonedDatabaseLocation, correlationId, SharepointService.DocumentUploadDestinations.SPO, workbookStream);
	}

	public static bool IsUserLicensedLargeWorkbooks(string tenantId, string puid, Guid correlationId)
	{
		if (!object.Equals(correlationId, Guid.Empty))
		{
			Trace.CorrelationManager.ActivityId = correlationId;
		}
		LogInformation(correlationId, "WorkbookOperationsManager.IsUserLicensedLargeWorkbooks: Start TenantID={0}", tenantId);
		if (string.IsNullOrWhiteSpace(puid) || string.IsNullOrWhiteSpace(tenantId))
		{
			LogInformation(correlationId, "WorkbookOperationsManager.IsUserLicensedLargeWorkbooks: Skipping BI license check due to insufficient data. TenantID={0}", tenantId);
			return false;
		}
		string largeWorkbooksCacheKey = GetLargeWorkbooksCacheKey(tenantId, puid);
		if (largeWorkbooksCache.Get(largeWorkbooksCacheKey) != null)
		{
			LogInformation(correlationId, "WorkbookOperationsManager.IsUserLicensedLargeWorkbooks: User license found in the cache. TenantID={0}", tenantId);
			return true;
		}
		ManagementService managementService;
		try
		{
			Uri fixedClusterForTenant = ClusterMapper.GetFixedClusterForTenant(tenantId, null, ClusterEndpoint.Management);
			if (fixedClusterForTenant == null)
			{
				LogError(correlationId, "Failed to resolve hosting cluster for tenant {0} and endpoint type {1}", tenantId, ClusterEndpoint.Management.ToString());
				return false;
			}
			managementService = new ManagementService(fixedClusterForTenant);
		}
		catch (BaseStreamingException ex)
		{
			LogError(correlationId, "Failed to resolve hosting cluster for tenant {0} and endpoint type {1}. Exception: {2}", tenantId, ClusterEndpoint.Management.ToString(), ex);
			return false;
		}
		bool isUserLicensedLargeWorkbooks = managementService.GetIsUserLicensedLargeWorkbooks(tenantId, puid);
		LogInformation(correlationId, "WorkbookOperationsManager.IsUserLicensedLargeWorkbooks: TenantID={0}, completed successfully. Outcome = {1}", tenantId, isUserLicensedLargeWorkbooks);
		if (isUserLicensedLargeWorkbooks)
		{
			largeWorkbooksCache.Add(largeWorkbooksCacheKey, largeWorkbooksCacheKey, GetLargeWorkbooksCacheExpirationTime());
		}
		return isUserLicensedLargeWorkbooks;
	}

	internal static IBIAzureOperationResult UploadModellessWorkbookInternal(string puid, string tenantId, string workbookLocation, string uiCultureName, string etag, string clonedDatabaseLocation, Guid correlationId, SharepointService.DocumentUploadDestinations destination, Stream workbookStream)
	{
		EnsureArgument(!string.IsNullOrWhiteSpace(puid), "puid cannot be empty");
		EnsureArgument(!string.IsNullOrWhiteSpace(tenantId), "tenantId cannot be empty");
		EnsureArgument(!string.IsNullOrWhiteSpace(workbookLocation), "workbookLocation cannot be empty");
		EnsureArgument(!string.IsNullOrWhiteSpace(etag), "etag cannot be empty");
		EnsureArgument(!string.IsNullOrWhiteSpace(clonedDatabaseLocation), "clonedDatabaseLocation cannot be empty");
		EnsureArgument(workbookStream != null, "workbookStream cannot be null");
		LogInformation(correlationId, "Start UploadModellessWorkbook TenantID={0}, UI Culture Name={1}, ETAG={2}", tenantId, uiCultureName, etag);
		if (!object.Equals(correlationId, Guid.Empty))
		{
			Trace.CorrelationManager.ActivityId = correlationId;
		}
		Uri uri = new Uri(clonedDatabaseLocation);
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(uri.Query);
		string text = nameValueCollection["vs"];
		string text2 = nameValueCollection["db"];
		if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(text2))
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The cloned database Uri:{0} must contain the \"vs\" and \"db\" query parameters", new object[1] { uri }));
		}
		Uri endpoint = ClusterMapper.GetEndpoint(uri, ClusterEndpoint.Root);
		ManagementService managementService;
		try
		{
			Uri fixedClusterForTenant = ClusterMapper.GetFixedClusterForTenant(tenantId, null, ClusterEndpoint.Management);
			if (fixedClusterForTenant != null)
			{
				managementService = new ManagementService(fixedClusterForTenant);
			}
			else
			{
				LogInformation(correlationId, "Failed to resolve hosting cluster for tenant {0} and endpoint type {1} - using provided clone database location {2}", tenantId, ClusterEndpoint.Management.ToString(), endpoint.AbsoluteUri);
				managementService = new ManagementService(endpoint);
			}
		}
		catch (BaseStreamingException ex)
		{
			LogError(correlationId, "Failed to resolve hosting cluster for tenant {0} and endpoint type {1} - using provided clone database location {2}. Exception: {3}", tenantId, ClusterEndpoint.Management.ToString(), endpoint.AbsoluteUri, ex);
			managementService = new ManagementService(endpoint);
		}
		managementService.TryGetStreamedDatabaseAccessToken(text, text2, new GenericIdentity(string.Format(CultureInfo.InvariantCulture, "ECS-{0}", new object[1] { ServerPool.ServiceId })), BIServiceType.SPIntegrationConsume, DatabaseAccess.ReadWrite, out var asdbAccessToken);
		SharepointService sharepointService;
		try
		{
			Uri fixedClusterForTenant2 = ClusterMapper.GetFixedClusterForTenant(tenantId, null, ClusterEndpoint.SharepointIntegrationService);
			if (fixedClusterForTenant2 != null)
			{
				sharepointService = new SharepointService(fixedClusterForTenant2, asdbAccessToken);
			}
			else
			{
				LogInformation(correlationId, "Failed to resolve hosting cluster for tenant {0} and endpoint type {1} - using provided clone database location {2}", tenantId, ClusterEndpoint.SharepointIntegrationService.ToString(), endpoint.AbsoluteUri);
				sharepointService = new SharepointService(endpoint, asdbAccessToken);
			}
		}
		catch (BaseStreamingException ex2)
		{
			LogError(correlationId, "Failed to resolve hosting cluster for tenant {0} and endpoint type {1} - using provided clone database location {2}. Exception: {3}", tenantId, ClusterEndpoint.SharepointIntegrationService.ToString(), endpoint.AbsoluteUri, ex2);
			sharepointService = new SharepointService(endpoint, asdbAccessToken);
		}
		string deferredOperationToken = null;
		IBIAzureOperationResult iBIAzureOperationResult = sharepointService.UploadModellessWorkbook(puid, tenantId, workbookLocation, uiCultureName, etag, text, text2, destination, workbookStream, out deferredOperationToken);
		if (iBIAzureOperationResult.Success)
		{
			LogInformation(correlationId, "End UploadModellessWorkbook ETAG={0}, Deferred Operation Token={1}", etag, deferredOperationToken);
			DateTime now = DateTime.Now;
			iBIAzureOperationResult = sharepointService.GetDeferredUploadStatus(text, text2, deferredOperationToken, out var savebackStatus);
			int num = 0;
			while (iBIAzureOperationResult.Success && savebackStatus == SharepointService.DeferredSavebackOperationStatus.InProgress && (DateTime.Now - now).TotalSeconds < 1200.0)
			{
				LogInformation(correlationId, "UploadModellessWorkbook ETAG={0}, In Progress, attempt={1}", etag, num);
				Thread.Sleep(5000);
				iBIAzureOperationResult = sharepointService.GetDeferredUploadStatus(text, text2, deferredOperationToken, out savebackStatus);
				num++;
			}
			if (!iBIAzureOperationResult.Success)
			{
				LogError(correlationId, "Failed to retrieve deferred saveback status for ETAG={0}", etag);
				return iBIAzureOperationResult;
			}
			if (savebackStatus != SharepointService.DeferredSavebackOperationStatus.Completed)
			{
				LogError(correlationId, "Deferred saveback failed for ETAG={0}, status={1}", etag, savebackStatus);
				return new BIAzureOperationResult(success: false);
			}
			LogInformation(correlationId, "UploadModellessWorkbook ETAG={0} completed successfully", etag);
			return iBIAzureOperationResult;
		}
		LogError(correlationId, "UploadModellessWorkbook ETAG={0} failed, result: {1}", etag, iBIAzureOperationResult);
		return iBIAzureOperationResult;
	}

	private static string GetLargeWorkbooksCacheKey(string tenantId, string puid)
	{
		return string.Format(CultureInfo.InvariantCulture, "LargeWorkbooksLicense-{0}-{1}", new object[2] { tenantId, puid });
	}

	private static DateTime GetLargeWorkbooksCacheExpirationTime()
	{
		return DateTime.UtcNow + largeWorkbooksCacheDuration;
	}

	private static void LogInformation(Guid correlationId, string messageFormat, params object[] formatParameters)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0} :", new object[1] { correlationId });
		messageFormat = text + messageFormat;
		ServerPool.Diagnostics.LogInformation(messageFormat, formatParameters);
	}

	private static void LogError(Guid correlationId, string messageFormat, params object[] formatParameters)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0} :", new object[1] { correlationId });
		messageFormat = text + messageFormat;
		ServerPool.Diagnostics.LogError(messageFormat, formatParameters);
	}

	private static void LogWarning(Guid correlationId, string messageFormat, params object[] formatParameters)
	{
		string text = string.Format(CultureInfo.InvariantCulture, "{0} :", new object[1] { correlationId });
		messageFormat = text + messageFormat;
		ServerPool.Diagnostics.LogWarning(messageFormat, formatParameters);
	}

	private static void EnsureArgument(bool condition, string message)
	{
		if (!condition)
		{
			throw new ArgumentException(message);
		}
	}
}
