using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using AbsBlobStore;
using AbsBlobStore.AllMetrics;
using AbsBlobStore.Migration;
using AzureJobs.Configuration;
using AzureJobs.Logging;
using AzureJobs.Messaging;
using AzureJobs.Processor;
using AzureJobs.RemoteFunctions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Utilities;

internal sealed class AbsHostServices : AbsBlobStore.HostServices
{
	private const int MaxProvisioningAttempts = 10;

	internal const string SiteSubscriptionReadyForBringYourOwnKeyPropertyName = "ReadyForBringYourOwnKey";

	private static readonly Lazy<AbsHostServices> _lazy;

	private byte[] _hostRuntimeConfigBytes;

	private static bool s_AbsStoreIsCurrent;

	private static readonly SPReaderWriterLock s_AbsStoreLock;

	private static volatile BlobStore s_AbsStore;

	private static readonly Guid s_useFunSiteOAuthKillSwitch;

	private static readonly Guid s_IgnoreFunSiteFetchIssueKillSwitch;

	private static object _syncRoot;

	private AbsContainerPoolPair m_HostContainerPools;

	public static readonly Regex RegexAccountNameParser;

	public static AbsHostServices Instance => _lazy.Value;

	public sealed override bool IsAbsBlobCacheEnabled
	{
		get
		{
			if (!IsKillSwitchActivated(Utils.KillSwitchBlobCacheMetrics, "2/12/2018", "Abs_BlobCacheMetrics"))
			{
				return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnableAbsBlobCaching);
			}
			return false;
		}
	}

	public override bool UseAzureClientSDK => !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.UseAzureBlobStoreRESTApi);

	public string CurrentLocatorFilter => string.Format(CultureInfo.InvariantCulture, "___{0}{1}%", new object[2]
	{
		";",
		GetCurrentContentAbsStore().LocatorPrefix
	});

	public override byte[] HostRuntimeConfigLocatorBytes
	{
		get
		{
			if (_hostRuntimeConfigBytes != null)
			{
				return _hostRuntimeConfigBytes;
			}
			byte[] localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue<byte[]>(SPAzureBlobRuntimeConfigLocatorBase.RegKeyLocation, "AzureBlobRuntimeConfigLocatorEx", null);
			if (localMachineRegistryValue != null)
			{
				_hostRuntimeConfigBytes = Utils.GetDecryptedHostRuntimeConfigLocatorBytesForODB(localMachineRegistryValue);
			}
			return _hostRuntimeConfigBytes;
		}
	}

	static AbsHostServices()
	{
		_lazy = new Lazy<AbsHostServices>(() => new AbsHostServices());
		s_AbsStoreLock = new SPReaderWriterLock("AbsHostServices");
		s_useFunSiteOAuthKillSwitch = new Guid("012dbe21-a3fb-46b6-8306-0e8cda7e8676");
		s_IgnoreFunSiteFetchIssueKillSwitch = new Guid("cade2c6b-318c-4bfc-b581-8c3ab0e8fd7e");
		_syncRoot = new object();
		RegexAccountNameParser = new Regex("([a-z]+)(\\d+)([a-z]+)");
		AbsBlobStore.HostServices.Singleton = Instance;
	}

	private AbsHostServices()
	{
	}

	public override bool IsKillSwitchActivated(Guid killSwitchId, string lastModifiedDate, string label)
	{
		return SPKillSwitch.IsActivated(killSwitchId, lastModifiedDate, label);
	}

	private ULSTraceLevel UlsFromAbsBlobStoreLevel(Log.Level level)
	{
		switch (level)
		{
		case Log.Level.Critical:
			return ULSTraceLevel.Unexpected;
		case Log.Level.Error:
		case Log.Level.Warning:
			return ULSTraceLevel.Monitorable;
		case Log.Level.Info:
			return ULSTraceLevel.Medium;
		case Log.Level.Verbose:
			return ULSTraceLevel.Verbose;
		case Log.Level.VerboseEx:
			return ULSTraceLevel.VerboseEx;
		case Log.Level.Max:
			return ULSTraceLevel.VerboseEx;
		default:
			return ULSTraceLevel.High;
		}
	}

	public override bool IsLoggingLevelEnabled(Log.Level level)
	{
		return ULS.ShouldTrace(ULSCat.msoulscat_WSS_Abs, UlsFromAbsBlobStoreLevel(level));
	}

	public sealed override void WriteToCounter(ErrorCodes counterKey, long increment)
	{
		if (increment > 0)
		{
			switch (counterKey)
			{
			case ErrorCodes.NearBlobRequestThrottle:
				ULS.PerfmonIncrement(PCID.ABSNearBlobRequestThrottle, increment);
				break;
			case ErrorCodes.FarBlobRequestThrottle:
				ULS.PerfmonIncrement(PCID.ABSFarBlobRequestThrottle, increment);
				break;
			case ErrorCodes.NearAzureStorageServiceGenericError:
			case ErrorCodes.FarAzureStorageServiceGenericError:
				ULS.PerfmonIncrement(PCID.ABSAzStorServiceError, increment);
				break;
			case ErrorCodes.AlternateCredentialsMissing:
				break;
			}
		}
	}

	public sealed override void WriteToLog(Log.Level level, string message)
	{
		WriteToLogTag(5628233u, Log.Tag.BlobStore, level, message);
	}

	public sealed override void WriteToLogTag(uint tagId, Log.Tag tag, Log.Level level, string message)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("|");
		stringBuilder.Append(message);
		ULSCat categoryID = ULSCat.msoulscat_WSS_Abs;
		if (tag == Log.Tag.Migration)
		{
			categoryID = ULSCat.msoulscat_WSS_Migration;
		}
		ULS.SendTraceTag(tagId, categoryID, UlsFromAbsBlobStoreLevel(level), stringBuilder.ToString());
	}

	public override void WriteConciseLogTag(uint tagId, HostRequestMetrics metrics)
	{
		try
		{
			WriteToLogTag(tagId, Log.Level.Info, string.Format(CultureInfo.InvariantCulture, "AbsConcise: {0}", new object[1] { metrics }));
			if (metrics.GetBlobsCount == 0 && metrics.WriteBlobsCount == 0 && metrics.DeleteBlobsCount == 0)
			{
				return;
			}
			ABSConciseLog aBSConciseLog = new ABSConciseLog(metrics.PartitionKey, metrics.GetBlobsElapsedTime, metrics.WriteBlobsElapsedTime, metrics.GetBlobsExecutionTime, metrics.WriteBlobsExecutionTime, metrics.GetBlobsCPUCycles, metrics.WriteBlobsCPUCycles, metrics.EncryptionTime, metrics.EncryptionCycles, metrics.DecryptionTime, metrics.DecryptionCycles, metrics.GetBlobsCount, metrics.GetBlobsSuccessCount, metrics.WriteBlobsCount, metrics.WriteBlobsSuccessCount, metrics.GetBlobsBytesSuccess, metrics.WriteBlobsBytesSuccess, metrics.TotalCancelledReadCount, metrics.CancelledNearReadCount, metrics.DeleteBlobsElapsedTime, metrics.DeleteBlobsCount, metrics.DeleteBlobsSuccessCount, metrics.GetDeletedBlobsCount, metrics.GetBlobGroupsCount, metrics.GetBlobGroupsSuccessCount, metrics.WriteBlobGroupsCount, metrics.WriteBlobGroupsSuccessCount, metrics.ApplySiteKeyForGetBlobExecutionTime, metrics.ApplySiteKeyForWriteBlobExecutionTime, metrics.SiteKeyConfigLoadTimeForGetBlob, metrics.SiteKeyConfigLoadTimeForWriteBlob, metrics.WriteFarBlobsExecutionTime, metrics.GetBlobsAwaitTime, metrics.WriteBlobsAwaitTime, metrics.GetBlobsFirstByteTime, metrics.WriteBlobsFirstByteTime, metrics.ValidateBlobGroupsCount, metrics.ValidateBlobGroupsSuccessCount, metrics.ValidateBlobsElapsedTime, metrics.DeleteBlobScheduledCount);
			aBSConciseLog.WriteLog();
			if (!IsKillSwitchActivated(Utils.KillSwitchBlobCacheMetrics, "2/12/2018", "Abs_BlobCacheMetrics") && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EnableAbsBlobCacheLogging) && metrics.BlobsCacheMetrics != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				int num = 0;
				foreach (KeyValuePair<string, AbsBlobsCacheTimer.AbsBlobsCacheMetrics> blobsCacheMetric in metrics.BlobsCacheMetrics)
				{
					if (num > 3000)
					{
						stringBuilder.Append("Data Logging Limit Reached");
						break;
					}
					stringBuilder.Append(Utils.GetShortIdForLog(blobsCacheMetric.Key));
					stringBuilder.Append(',');
					stringBuilder.Append(blobsCacheMetric.Value.CacheHit);
					stringBuilder.Append(',');
					stringBuilder.Append(blobsCacheMetric.Value.CacheGetRequestCancelled);
					stringBuilder.Append(',');
					stringBuilder.Append(blobsCacheMetric.Value.SizeInBytes);
					stringBuilder.Append(',');
					stringBuilder.Append(blobsCacheMetric.Value.CacheRTT);
					stringBuilder.Append(';');
					num++;
				}
				ULS.SendTraceTag(36542482u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "{0}", stringBuilder.ToString());
			}
			if (metrics.GetBlobsElapsedTime > 0)
			{
				ULS.PerfmonIncrement(PCID.ABSBlobsReadBytesPerSecond, 1000 * metrics.GetBlobsBytesSuccess / metrics.GetBlobsElapsedTime);
			}
			if (metrics.WriteBlobsElapsedTime > 0)
			{
				ULS.PerfmonIncrement(PCID.ABSBlobsWriteBytesPerSecond, 1000 * metrics.WriteBlobsBytesSuccess / metrics.WriteBlobsElapsedTime);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(5826079u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "There was an exception thrown when trying to log ABS Concise Log, {0}", ex);
		}
	}

	public override void WriteMetricDataPerformanceCounter(MetricsType metricType, long value, long threshold)
	{
		if (value > threshold)
		{
			switch (metricType)
			{
			case MetricsType.GetBlobsExecution:
				ULS.PerfmonIncrement(PCID.ABSBlobReadsOverPerfThreshold, 1L);
				break;
			case MetricsType.WriteBlobsExecution:
				ULS.PerfmonIncrement(PCID.ABSBlobWritesOverPerfThreshold, 1L);
				break;
			case MetricsType.GetBlobsElapsed:
				break;
			}
		}
		else
		{
			switch (metricType)
			{
			case MetricsType.GetBlobsExecution:
				ULS.PerfmonIncrement(PCID.ABSBlobReadsUnderPerfThreshold, 1L);
				break;
			case MetricsType.WriteBlobsExecution:
				ULS.PerfmonIncrement(PCID.ABSBlobWritesUnderPerfThreshold, 1L);
				break;
			case MetricsType.GetBlobsElapsed:
				break;
			}
		}
	}

	public override Guid StartLoggingCorrelationId(Guid id)
	{
		if (ULS.CorrelationGetVisibleID() == Guid.Empty)
		{
			ULS.CorrelationStart(id);
			return id;
		}
		return Guid.Empty;
	}

	public override void EndLoggingCorrelationId()
	{
		ULS.CorrelationEnd();
	}

	public override Stream AllocateTemporaryStream(int initialCapacity)
	{
		return SPUtility.CreateCoordinatedStreamBuffer(initialCapacity);
	}

	public override Stream AllocateTemporaryStream(int initialCapacity, DisposalEscrow disposalEscrow)
	{
		Stream stream = AllocateTemporaryStream(initialCapacity);
		if (disposalEscrow != null)
		{
			disposalEscrow.Add(stream);
		}
		else if (PushDisposalEscrow.Current != null)
		{
			PushDisposalEscrow.Current.Add(stream);
		}
		return stream;
	}

	internal static BlobStore GetCurrentContentAbsStore()
	{
		try
		{
			using (s_AbsStoreLock.AcquireReaderLock())
			{
				if (s_AbsStoreIsCurrent)
				{
					return s_AbsStore;
				}
				lock (_syncRoot)
				{
					if (s_AbsStoreIsCurrent)
					{
						return s_AbsStore;
					}
					s_AbsStore = CreateAbsStoreUsingRuntimeConfig(ULS.CorrelationGetVisibleID());
					s_AbsStoreIsCurrent = true;
					try
					{
						MigrationConfig migrationConfig = GetMigrationConfig();
						string poolId = MigProvUtils.GetPoolId(DateTime.UtcNow.Date.AddMonths(1));
						if (!migrationConfig.ProvisioningPools.ContainsKey(poolId))
						{
							throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Will run out of provisioning pools soon. Should have the next month pool {0}", new object[1] { poolId }));
						}
					}
					catch (InvalidOperationException ex)
					{
						string text = string.Format(CultureInfo.InvariantCulture, "Error loading migration config : {0}", new object[1] { ex });
						ULS.SendTraceTag(18903327u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, text);
						AbsBlobStore.HostServices.Singleton.RaiseEscalation("SpoMigrationConfigUnavailable", "MigrationConfigUnavailable", "Migration config is not configured properly for this farm. Make sure Abs runtime config is deployed." + text);
					}
				}
			}
			ULS.SendTraceTag(6608340u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Successfully updated the ABS blob store.");
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(4989889u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "Error getting the current ABS blob store. {0}", ex2);
		}
		return s_AbsStore;
	}

	private static BlobStore CreateAbsStoreUsingRuntimeConfig(Guid requestId)
	{
		try
		{
			BlobStore result = BlobStoreUtils.CreateBlobStoreUsingRuntimeConfig(requestId);
			ULS.SendTraceTag(22333460u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Verbose, "Created ABS blob store using runtime config. Verifying pool.");
			AbsContainerPoolPair storagePool = Instance.GetAbsRuntimeConfig(requestId).StoragePool;
			if (!Instance.ValidatePoolSize(storagePool))
			{
				return null;
			}
			Instance.m_HostContainerPools = storagePool;
			Instance.UpdateCredentialPerformanceCounter();
			ULS.SendTraceTag(22333461u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Pool verified, using ABS blob store from runtime config");
			return result;
		}
		catch (Exception ex)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Could not get ABS blob store from runtime config. Error: {0}", new object[1] { ex });
			if (ex is OutOfMemoryException || (ex.InnerException != null && ex.InnerException is OutOfMemoryException))
			{
				ULS.SendTraceTag(22333462u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, text);
			}
			else
			{
				ULS.SendTraceTag(36790538u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, text);
				AbsBlobStore.HostServices.Singleton.RaiseEscalation("AbsStoreUnavailable", "AbsStoreUnavailable", text);
			}
		}
		return null;
	}

	internal RequestConditions GetRequestConditions()
	{
		return null;
	}

	private bool ValidatePoolSize(AbsContainerPoolPair storagePool)
	{
		if (m_HostContainerPools == null)
		{
			return true;
		}
		int num = m_HostContainerPools.PrimaryPool.Containers.Count();
		int num2 = storagePool.PrimaryPool.Containers.Count();
		if (num2 >= num)
		{
			return true;
		}
		string text = string.Format(CultureInfo.InvariantCulture, "Invalid cred configuration [NewStoragePoolSize={0}] is less than [CurrentPoolSize={1}]", new object[2] { num2, num });
		ULS.SendTraceTag(22333463u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, text);
		RaiseEscalation("AbsCredentialsInvalidPoolSize", "AbsCredentialsInvalidPoolSize", text);
		return false;
	}

	internal static AbsMetricsProvider CreateAbsMetricsProvider(Guid requestId, string partionKey)
	{
		return new AbsMetricsProvider(requestId, partionKey);
	}

	public override AbsContainerPoolPair GetHostContainers()
	{
		return m_HostContainerPools;
	}

	internal void OnCredentialChanged(string name)
	{
		try
		{
			using (s_AbsStoreLock.AcquireWriterLock())
			{
				s_AbsStoreIsCurrent = false;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4989890u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "An error occured during AbsHostServices::OnCredentialChanged. The following information was provided with this error: {0}", ex.Message);
		}
	}

	internal void OnConfigChanged(byte[] locatorBytes)
	{
		_hostRuntimeConfigBytes = locatorBytes;
		OnCredentialChanged(null);
	}

	private void UpdateCredentialPerformanceCounter()
	{
		try
		{
			if (SPSecurity.CurrentProcessIsWebServer())
			{
				double num = Math.Min(GetMinHoursUntilExpiration(m_HostContainerPools.PrimaryPool), GetMinHoursUntilExpiration(m_HostContainerPools.DRPool));
				double num2 = 96.0;
				double num3 = 240.0;
				double num4 = 480.0;
				num2 -= (double)(SPServer.Local.EncodedServerId % 24);
				num3 -= (double)(SPServer.Local.EncodedServerId % 24);
				num4 -= (double)(SPServer.Local.EncodedServerId % 24);
				if (num < num2)
				{
					RaiseEscalation("AzureBlobSASFourDaysLeft", "There are less than 4 days left on the SAS in a Content Farm.", "You should call Push-AbsRuntimeConfig for this farm, and soon.");
				}
				else if (num < num3)
				{
					RaiseEscalation("AzureBlobSASTenDaysLeft", "There are less than 10 days left on the SAS in a Content Farm.", "You should call Push-AbsRuntimeConfig for this farm, and soon.");
				}
				else if (num < num4)
				{
					RaiseEscalation("AzureBlobSASTwentyDaysLeft", "There are less than 20 days left on the SAS in a Content Farm.", "You should call Push-AbsRuntimeConfig for this farm, and soon.");
				}
				ULS.PerfmonSet(PCID.ABSBlobTimeUntilExpirationHours, Convert.ToInt64(num));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7484353u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "An Exception was thrown when updating the Performance counter on SAS Expiration {0}", ex);
		}
	}

	public override void RaiseEscalation(string absAlertTypeId, string alertTitle, string alertDescription, string alertSuppressionKey, Dictionary<string, string> alertProperties, bool throwException)
	{
		try
		{
			Guid correlationId = ULS.CorrelationGetVisibleID();
			Task.Run(delegate
			{
				try
				{
					if (!ShouldAlert(absAlertTypeId))
					{
						return;
					}
					if (alertProperties == null)
					{
						alertProperties = new Dictionary<string, string>();
					}
					alertProperties["Escalation_ULSCorrelationId"] = correlationId.ToString();
					string value = null;
					try
					{
						if (alertProperties.TryGetValue("SiteId", out value) && Guid.TryParse(value, out var result))
						{
							if (!SPKillSwitch.IsActivated(new Guid("B1459F28-7D50-4503-80E3-DF90C9678539"), "04/10/2018", "SNAP_Add_SiteStateToEscalation"))
							{
								Dictionary<string, string> databaseAlertPropertiesForSiteId = GetDatabaseAlertPropertiesForSiteId(result);
								if (databaseAlertPropertiesForSiteId != null && databaseAlertPropertiesForSiteId.Count > 0)
								{
									foreach (KeyValuePair<string, string> item in databaseAlertPropertiesForSiteId)
									{
										alertProperties[item.Key] = item.Value;
									}
									return;
								}
							}
							else
							{
								SPContentDatabase sPDatabaseFromSiteId = GetSPDatabaseFromSiteId(result);
								alertProperties["DatabaseName"] = ((sPDatabaseFromSiteId == null) ? "Unknown" : sPDatabaseFromSiteId.Name);
							}
						}
					}
					finally
					{
						SPOSmartMonitoring.CreateAlert("Microsoft.Online.SharePoint.SmartMonitor.Monitors." + absAlertTypeId, alertTitle, alertDescription, alertSuppressionKey, alertProperties);
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(8980626u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "An Exception was thrown when raising escalation [AlertTypeId={0}] [AlertTitle={1}] {2}", absAlertTypeId, alertTitle, ex2);
				}
			}).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8980625u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "An Exception was thrown when creating thread for raising escalation [AlertTypeId={0}] [AlertTitle={1}] {2}", absAlertTypeId, alertTitle, ex);
		}
	}

	private double GetMinHoursUntilExpiration(AbsContainerPool pool)
	{
		double num = double.MaxValue;
		DateTime utcNow = DateTime.UtcNow;
		foreach (AbsContainer container in pool.Containers)
		{
			DateTime readExpiration = container.ReadExpiration;
			DateTime writeExpiration = container.WriteExpiration;
			string text = container.Uri.ForLog();
			ULS.SendTraceTag(7484354u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Currently for the container: {0} , Expiration Dates are Read: {1} and Write: {2}", text, readExpiration, writeExpiration);
			if ((readExpiration - utcNow).TotalHours < num)
			{
				num = (readExpiration - utcNow).TotalHours;
			}
			if ((writeExpiration - utcNow).TotalHours < num)
			{
				num = (writeExpiration - utcNow).TotalHours;
			}
		}
		return num;
	}

	internal static SPProvisionedMigrationContainersInfo GetContainer(Guid tenantID)
	{
		MigrationConfig migrationConfig = GetMigrationConfig();
		MigrationProvisioning migrationProvisioning = new MigrationProvisioning(migrationConfig, tenantID);
		ProvisionedMigrationContainersInfo provisionedMigrationContainersInfo = migrationProvisioning.ProvisionContainer(DateTime.UtcNow, 10);
		if (provisionedMigrationContainersInfo == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not allocate containers after {0} attempts", new object[1] { 10 }));
		}
		SPProvisionedMigrationContainersInfo sPProvisionedMigrationContainersInfo = new SPProvisionedMigrationContainersInfo();
		sPProvisionedMigrationContainersInfo.DataContainerUri = MigProvUtils.GetResourceSasUri(migrationConfig.AzureServiceType, ProvisionedResourceType.MigrationContainers, provisionedMigrationContainersInfo.DataContainer.AccountName, provisionedMigrationContainersInfo.DataContainer.ResourceName, provisionedMigrationContainersInfo.DataContainer.SasToken);
		sPProvisionedMigrationContainersInfo.MetadataContainerUri = MigProvUtils.GetResourceSasUri(migrationConfig.AzureServiceType, ProvisionedResourceType.MigrationContainers, provisionedMigrationContainersInfo.MetadataContainer.AccountName, provisionedMigrationContainersInfo.MetadataContainer.ResourceName, provisionedMigrationContainersInfo.MetadataContainer.SasToken);
		sPProvisionedMigrationContainersInfo.EncryptionKey = provisionedMigrationContainersInfo.EncryptionKey;
		return sPProvisionedMigrationContainersInfo;
	}

	internal static SPProvisionedMigrationQueueInfo GetQueue(Guid tenantID)
	{
		MigrationConfig migrationConfig = GetMigrationConfig();
		MigrationProvisioning migrationProvisioning = new MigrationProvisioning(migrationConfig, tenantID);
		ProvisionedMigrationQueueInfo provisionedMigrationQueueInfo = migrationProvisioning.ProvisionQueue(DateTime.UtcNow, 10);
		if (provisionedMigrationQueueInfo == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not allocate queue after {0} attempts", new object[1] { 10 }));
		}
		SPProvisionedMigrationQueueInfo sPProvisionedMigrationQueueInfo = new SPProvisionedMigrationQueueInfo();
		sPProvisionedMigrationQueueInfo.JobQueueUri = MigProvUtils.GetResourceSasUri(migrationConfig.AzureServiceType, ProvisionedResourceType.JobQueue, provisionedMigrationQueueInfo.JobQueue.AccountName, provisionedMigrationQueueInfo.JobQueue.ResourceName, provisionedMigrationQueueInfo.JobQueue.SasToken);
		return sPProvisionedMigrationQueueInfo;
	}

	internal static SPOResourceMetadataResult CheckSPOResourceMetadata(Guid tenantID, Uri contentSas, Uri metadataSas, byte[] key, Uri queueSas, DateTime month)
	{
		try
		{
			MigrationConfig migrationConfig = GetMigrationConfig();
			return MigProvUtils.CheckSPOResourceMetadata(tenantID, contentSas, metadataSas, key, queueSas, migrationConfig, month);
		}
		catch (InvalidOperationException ex)
		{
			ULS.SendTraceTag(17962062u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "Could not get MigrationConfig to check SPOResource metadata. Error: {0}", ex);
			return SPOResourceMetadataResult.None;
		}
	}

	private static ICredentials GetOAuthCredentialsForKeyVault(Guid siteId)
	{
		throw new InvalidOperationException();
	}

	internal static SPCustomerKeyStatusInfo InitializeTenantForBringYourOwnKey(Guid siteSubscriptionId, SPCustomerKeyInfo keyInfo)
	{
		if (keyInfo == null)
		{
			throw new ArgumentNullException("keyInfo");
		}
		ValidateVaultParams(keyInfo.PrimaryKeyVault, "PrimaryKeyVault");
		ValidateVaultParams(keyInfo.SecondaryKeyVault, "SecondaryKeyVault");
		try
		{
			Guid fundamentalSiteId = GetFundamentalSiteIdFromSiteSubscriptionId(siteSubscriptionId);
			if (Instance.IsSiteBYOKEnabled(fundamentalSiteId))
			{
				throw new SPException("Customer already onboarded for 'bring your own key' feature.");
			}
			string text = fundamentalSiteId.ToString("D");
			GetOAuthCredentialsForKeyVault(fundamentalSiteId);
			TenantKeyOperationErrorCode tenantKeyOperationErrorCode = TenantKeyOperationErrorCode.Unknown;
			TenantKeyOperationErrorCode tenantKeyOperationErrorCode2 = TenantKeyOperationErrorCode.Unknown;
			Guid requestId = ULS.CorrelationGetVisibleID();
			Uri azureKeyVaultUri = GetAzureKeyVaultUri(keyInfo.PrimaryKeyVault, requestId);
			Uri azureKeyVaultUri2 = GetAzureKeyVaultUri(keyInfo.SecondaryKeyVault, requestId);
			using (AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider())
			{
				DecryptionInfo key = new DecryptionInfo(aesCryptoServiceProvider.Key, aesCryptoServiceProvider.IV);
				Tuple<TenantKeyOperationErrorCode, TenantKeyOperationErrorCode> result = SiteKeyStore.VerifyKeyVaultUrisAsync(requestId, text, azureKeyVaultUri, azureKeyVaultUri2, key).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
					.GetResult();
				tenantKeyOperationErrorCode = result.Item1;
				tenantKeyOperationErrorCode2 = result.Item2;
			}
			if (tenantKeyOperationErrorCode == TenantKeyOperationErrorCode.Nil && tenantKeyOperationErrorCode2 == TenantKeyOperationErrorCode.Nil)
			{
				ULS.SendTraceTag(21283794u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Verified KeyVault Uris for [Tenant={0}] [FundamentalSite={1}]", siteSubscriptionId, fundamentalSiteId);
				BlobStore currentContentAbsStore = GetCurrentContentAbsStore();
				if (currentContentAbsStore == null)
				{
					throw new InvalidOperationException("Abs store not available");
				}
				using SPSite funSite = new SPSite(fundamentalSiteId, SPUserToken.SystemAccount);
				if (Instance.IsSiteBYOKEnabled(fundamentalSiteId))
				{
					throw new SPException("Customer already onboarded for 'bring your own key' feature.");
				}
				TenantKeyInfo tenantKeyInfo = null;
				try
				{
					tenantKeyInfo = currentContentAbsStore.SiteKeyStore.InitializeTenant(text, azureKeyVaultUri, azureKeyVaultUri2, requestId);
				}
				catch (TenantKeyOperationException ex)
				{
					HandleTenantKeyException(ex.ErrorCode, keyInfo.PrimaryKeyVault);
				}
				SPCustomerKeyStatusInfo sPCustomerKeyStatusInfo = new SPCustomerKeyStatusInfo();
				sPCustomerKeyStatusInfo.PrimaryKeyVaultUri = azureKeyVaultUri;
				sPCustomerKeyStatusInfo.SecondaryKeyVaultUri = azureKeyVaultUri2;
				sPCustomerKeyStatusInfo.Status = SPCustomerKeyStatus.Registering;
				sPCustomerKeyStatusInfo.RecoveryEnabled = tenantKeyInfo.HasRecoveryKey;
				SPCustomerKeyStatusInfo result2 = sPCustomerKeyStatusInfo;
				if (IsCustomerKeyEncryptionInProgress(funSite))
				{
					throw new SPException("Only one key vault update can be in progress at a time. Please wait until the current update is complete, and try again.");
				}
				Guid workItemId = Guid.Empty;
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using SPSite sPSite = new SPSite(fundamentalSiteId, SPUserToken.SystemAccount);
					workItemId = sPSite.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow, SPOnboardTenantForBringYourOwnKeyJobDefinition.JobWorkItemType, SPOnboardTenantForBringYourOwnKeyJobDefinition.OnboardWorkItemSubType, fundamentalSiteId, Guid.Empty, 1, fSetWebId: true, Guid.Empty, Guid.Empty, sPSite.RootWeb.CurrentUser.ID, null, null, Guid.Empty, useExponentialRetryBackOff: true);
				});
				if (workItemId == Guid.Empty)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not create BYOK onboarding WorkItem for [Tenant={0}] [FundamentalSite={1}]", new object[2] { siteSubscriptionId, fundamentalSiteId }));
				}
				ULS.SendTraceTag(22836195u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "BYOK onboarding [WorkItem={0}] created for [Tenant={1}] [FundamentalSite={2}]", workItemId, siteSubscriptionId, fundamentalSiteId);
				return result2;
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "Could not verify KeyVault Uris for [Tenant={0}] [FundamentalSite={1}] [PrimaryResult={2}] [SecondaryResult={3}]", siteSubscriptionId, fundamentalSiteId, tenantKeyOperationErrorCode, tenantKeyOperationErrorCode2);
			ULS.SendTraceTag(23410755u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text2);
			HandleTenantKeyException(tenantKeyOperationErrorCode, keyInfo.PrimaryKeyVault);
			HandleTenantKeyException(tenantKeyOperationErrorCode2, keyInfo.SecondaryKeyVault);
			throw new InvalidOperationException(text2);
		}
		catch (Exception ex2)
		{
			string text3 = string.Format(CultureInfo.InvariantCulture, "Could not initialize BYOK for [Tenant={0}]. [Error={1}]", new object[2] { siteSubscriptionId, ex2 });
			ULS.SendTraceTag(21283795u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text3);
			Instance.RaiseEscalation("AbsInitializeTenantForBringYourOwnKeyFailed", "Initialzing BringYourOwnKey for tenant failed", text3, new Dictionary<string, string> { 
			{
				"SiteSubscriptionId",
				siteSubscriptionId.ToString()
			} });
			if (ex2 is SPException)
			{
				throw ex2;
			}
			throw new SPException("Unknown error during customer controlled key tenant onboarding");
		}
	}

	private static void HandleTenantKeyException(TenantKeyOperationErrorCode errCode, SPCustomerKeyVaultInfo keyVaultInfo)
	{
		switch (errCode)
		{
		case TenantKeyOperationErrorCode.NotFound:
			throw new SPException(string.Format(CultureInfo.InvariantCulture, "[Vault={0}][Key={1}][Version={2}] does not exist. Please check the KeyVault information and try again.", new object[3] { keyVaultInfo.VaultName, keyVaultInfo.KeyName, keyVaultInfo.KeyVersion }));
		case TenantKeyOperationErrorCode.Forbidden:
			throw new SPException(string.Format(CultureInfo.InvariantCulture, "The application 'Office365 SharePoint Online' does not have permissions to wrap, unwrap or get key information from the [Vault={0}] provided. Please contact your KeyVault Administrator to correct this issue.", new object[1] { keyVaultInfo.VaultName }));
		case TenantKeyOperationErrorCode.ServiceUnavailable:
			throw new SPException(string.Format(CultureInfo.InvariantCulture, "[Vault={0}] unavailable, Please try again later", new object[1] { keyVaultInfo.VaultName }));
		case TenantKeyOperationErrorCode.Incompatible:
			throw new SPException(string.Format(CultureInfo.InvariantCulture, "[Vault={0}][Key={1}][Version={2}] is incompatible, Please make sure the Azure subscription has DoNotCancel enabled and vault has Soft-Delete enabled", new object[3] { keyVaultInfo.VaultName, keyVaultInfo.KeyName, keyVaultInfo.KeyVersion }));
		case TenantKeyOperationErrorCode.DuplicatePrimaryUri:
			throw new SPException(string.Format(CultureInfo.InvariantCulture, "[Vault={0}][Key={1}][Version={2}] is already in use as Primary KeyUri", new object[3] { keyVaultInfo.VaultName, keyVaultInfo.KeyName, keyVaultInfo.KeyVersion }));
		case TenantKeyOperationErrorCode.DuplicateSecondaryUri:
			throw new SPException(string.Format(CultureInfo.InvariantCulture, "[Vault={0}][Key={1}][Version={2}] is already in use as Secondary KeyUri", new object[3] { keyVaultInfo.VaultName, keyVaultInfo.KeyName, keyVaultInfo.KeyVersion }));
		case TenantKeyOperationErrorCode.SamePrimarySecondaryUri:
			throw new SPException(string.Format(CultureInfo.InvariantCulture, "Using same [Vault={0}] for both Primary and Secondary KeyUri is not allowed", new object[1] { keyVaultInfo.VaultName }));
		case TenantKeyOperationErrorCode.NotInRecoveryMode:
			throw new SPException(string.Format(CultureInfo.InvariantCulture, "Tenant is not in recovery mode, recovering to new KeyVaults is not supported"));
		case TenantKeyOperationErrorCode.InRecoveryMode:
			throw new SPException(string.Format(CultureInfo.InvariantCulture, "Tenant is in recovery mode, rolling only Primary/Secondary to new KeyVault is not supported. You need to restore Tenant to two new KeyVaults first."));
		}
	}

	private static void ValidateVaultParams(SPCustomerKeyVaultInfo keyVaultInfo, string vaultParamName)
	{
		string message = string.Format(CultureInfo.InvariantCulture, "{0} parameters are invalid", new object[1] { vaultParamName });
		if (keyVaultInfo == null)
		{
			throw new ArgumentNullException("keyVaultInfo", message);
		}
		if (string.IsNullOrWhiteSpace(keyVaultInfo.VaultName) || string.IsNullOrWhiteSpace(keyVaultInfo.KeyName) || Guid.Empty == keyVaultInfo.KeyVersion)
		{
			throw new ArgumentException(message, "keyVaultInfo");
		}
	}

	internal static SPCustomerKeyStatusInfo RollTenantBringYourOwnKey(Guid siteSubscriptionId, SPCustomerKeyVaultInfo keyVaultInfo, SPCustomerKeyVaultKeyType keyType)
	{
		TenantKeyType tenantKeyType = GetTenantKeyType(keyType);
		try
		{
			Guid fundamentalSiteIdFromSiteSubscriptionId = GetFundamentalSiteIdFromSiteSubscriptionId(siteSubscriptionId);
			if (!Instance.IsSiteBYOKEnabled(fundamentalSiteIdFromSiteSubscriptionId))
			{
				throw new SPException("Customer is not onboarded for 'bring your own key' feature.");
			}
			string text = fundamentalSiteIdFromSiteSubscriptionId.ToString("D");
			GetOAuthCredentialsForKeyVault(fundamentalSiteIdFromSiteSubscriptionId);
			TenantKeyOperationErrorCode tenantKeyOperationErrorCode = TenantKeyOperationErrorCode.Unknown;
			Guid requestId = ULS.CorrelationGetVisibleID();
			Uri azureKeyVaultUri = GetAzureKeyVaultUri(keyVaultInfo, requestId);
			using (AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider())
			{
				DecryptionInfo key = new DecryptionInfo(aesCryptoServiceProvider.Key, aesCryptoServiceProvider.IV);
				tenantKeyOperationErrorCode = SiteKeyStore.VerifyKeyVaultUriAsync(requestId, text, azureKeyVaultUri, key).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
					.GetResult();
			}
			if (tenantKeyOperationErrorCode == TenantKeyOperationErrorCode.Nil)
			{
				ULS.SendTraceTag(22857699u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Verified KeyVault Uri for [Tenant={0}] [FundamentalSite={1}] for roll", siteSubscriptionId, fundamentalSiteIdFromSiteSubscriptionId);
				BlobStore currentContentAbsStore = GetCurrentContentAbsStore();
				if (currentContentAbsStore == null)
				{
					throw new InvalidOperationException("Abs store not available");
				}
				using SPSite sPSite = new SPSite(fundamentalSiteIdFromSiteSubscriptionId, SPUserToken.SystemAccount);
				if (IsCustomerKeyEncryptionInProgress(sPSite))
				{
					throw new SPException("Only one key vault update can be in progress at a time. Please wait until the current update is complete, and try again.");
				}
				TenantKeyInfo tenantKeyInfo = null;
				try
				{
					tenantKeyInfo = currentContentAbsStore.SiteKeyStore.RollTenantKey(text, tenantKeyType, azureKeyVaultUri, requestId);
				}
				catch (TenantKeyOperationException ex)
				{
					HandleTenantKeyException(ex.ErrorCode, keyVaultInfo);
				}
				CreateTenantKeyUpdateWorkItem(sPSite.ID);
				SPCustomerKeyStatusInfo sPCustomerKeyStatusInfo = new SPCustomerKeyStatusInfo();
				sPCustomerKeyStatusInfo.PrimaryKeyVaultUri = tenantKeyInfo.CustomerPrimaryKeyUri;
				sPCustomerKeyStatusInfo.SecondaryKeyVaultUri = tenantKeyInfo.CustomerSecondaryKeyUri;
				sPCustomerKeyStatusInfo.Status = SPCustomerKeyStatus.Rolling;
				sPCustomerKeyStatusInfo.RecoveryEnabled = tenantKeyInfo.HasRecoveryKey;
				return sPCustomerKeyStatusInfo;
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "Could not verify KeyVault Uri for [Tenant={0}] [FundamentalSite={1}] for roll. [VerificationResult={2}]", new object[3] { siteSubscriptionId, fundamentalSiteIdFromSiteSubscriptionId, tenantKeyOperationErrorCode });
			ULS.SendTraceTag(23410756u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text2);
			HandleTenantKeyException(tenantKeyOperationErrorCode, keyVaultInfo);
			throw new InvalidOperationException(text2);
		}
		catch (Exception ex2)
		{
			string text3 = string.Format(CultureInfo.InvariantCulture, "Could not roll tenant key for [Tenant={0}]. [Error={1}]", new object[2] { siteSubscriptionId, ex2 });
			ULS.SendTraceTag(22857729u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text3);
			Instance.RaiseEscalation("AbsRollTenantBringYourOwnKeyFailed", "Rolling BringYourOwnKey for tenant failed", text3, new Dictionary<string, string> { 
			{
				"SiteSubscriptionId",
				siteSubscriptionId.ToString()
			} });
			if (ex2 is SPException)
			{
				throw ex2;
			}
			throw new SPException("Unknown error during customer controlled key roll");
		}
	}

	internal static bool UpdateBringYourOwnKeySitesWithLatestTenantKey(Guid siteSubscriptionId)
	{
		if (siteSubscriptionId == Guid.Empty)
		{
			throw new ArgumentException("siteSubscriptionId is empty", "siteSubscriptionId");
		}
		Guid fundamentalSiteIdFromSiteSubscriptionId = GetFundamentalSiteIdFromSiteSubscriptionId(siteSubscriptionId);
		if (!Instance.IsSiteBYOKEnabled(fundamentalSiteIdFromSiteSubscriptionId))
		{
			throw new SPException("Customer is not onboarded for 'bring your own key' feature.");
		}
		using SPSite sPSite = new SPSite(fundamentalSiteIdFromSiteSubscriptionId, SPUserToken.SystemAccount);
		if (IsCustomerKeyEncryptionInProgress(sPSite))
		{
			throw new SPException("Only one key vault update can be in progress at a time. Please wait until the current update is complete, and try again.");
		}
		Guid guid = CreateTenantKeyUpdateWorkItem(sPSite.ID);
		return guid != Guid.Empty;
	}

	private static Guid CreateTenantKeyUpdateWorkItem(Guid fundamentalSiteId)
	{
		Guid workItemId = Guid.Empty;
		Guid siteSubscriptionId = Guid.Empty;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(fundamentalSiteId, SPUserToken.SystemAccount);
			siteSubscriptionId = sPSite.SafeSubScriptionId;
			workItemId = sPSite.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow, SPOnboardTenantForBringYourOwnKeyJobDefinition.JobWorkItemType, SPOnboardTenantForBringYourOwnKeyJobDefinition.RollWorkItemSubType, sPSite.ID, Guid.Empty, 1, fSetWebId: true, Guid.Empty, Guid.Empty, sPSite.RootWeb.CurrentUser.ID, null, null, Guid.Empty, useExponentialRetryBackOff: true);
		});
		if (workItemId == Guid.Empty)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not create BYOK tenant key roll WorkItem for [Tenant={0}] [FundamentalSite={1}]", new object[2] { siteSubscriptionId, fundamentalSiteId }));
		}
		ULS.SendTraceTag(22857728u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "BYOK roll tenant key [WorkItem={0}] created for [Tenant={1}] [FundamentalSite={2}]", workItemId, siteSubscriptionId, fundamentalSiteId);
		return workItemId;
	}

	internal static string GetTenantKeyInfoForRecovery(Guid siteSubscriptionId)
	{
		BlobStore currentContentAbsStore = GetCurrentContentAbsStore();
		if (currentContentAbsStore == null)
		{
			throw new InvalidOperationException("Abs store not available");
		}
		Guid fundamentalSiteIdFromSiteSubscriptionId = GetFundamentalSiteIdFromSiteSubscriptionId(siteSubscriptionId);
		if (!Instance.IsSiteBYOKEnabled(fundamentalSiteIdFromSiteSubscriptionId))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[SpSiteSubscription={0}] is not BYOK enabled", new object[1] { siteSubscriptionId }));
		}
		return currentContentAbsStore.SiteKeyStore.GetTenantKeyInfoForRecovery(fundamentalSiteIdFromSiteSubscriptionId.ToString("D"), ULS.CorrelationGetVisibleID());
	}

	internal static SPCustomerKeyStatusInfo RecoverTenantToNewKeyVaults(Guid siteSubscriptionId, SPCustomerKeyInfo keyInfo)
	{
		if (keyInfo == null)
		{
			throw new ArgumentNullException("keyInfo");
		}
		ValidateVaultParams(keyInfo.PrimaryKeyVault, "NewPrimaryKeyVault");
		ValidateVaultParams(keyInfo.SecondaryKeyVault, "NewSecondaryKeyVault");
		try
		{
			BlobStore currentContentAbsStore = GetCurrentContentAbsStore();
			if (currentContentAbsStore == null)
			{
				throw new InvalidOperationException("Abs store not available");
			}
			Guid fundamentalSiteIdFromSiteSubscriptionId = GetFundamentalSiteIdFromSiteSubscriptionId(siteSubscriptionId);
			if (!Instance.IsSiteBYOKEnabled(fundamentalSiteIdFromSiteSubscriptionId))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[SpSiteSubscription={0}] is not BYOK enabled", new object[1] { siteSubscriptionId }));
			}
			string text = fundamentalSiteIdFromSiteSubscriptionId.ToString("D");
			GetOAuthCredentialsForKeyVault(fundamentalSiteIdFromSiteSubscriptionId);
			TenantKeyOperationErrorCode tenantKeyOperationErrorCode = TenantKeyOperationErrorCode.Unknown;
			TenantKeyOperationErrorCode tenantKeyOperationErrorCode2 = TenantKeyOperationErrorCode.Unknown;
			Guid requestId = ULS.CorrelationGetVisibleID();
			Uri azureKeyVaultUri = GetAzureKeyVaultUri(keyInfo.PrimaryKeyVault, requestId);
			Uri azureKeyVaultUri2 = GetAzureKeyVaultUri(keyInfo.SecondaryKeyVault, requestId);
			using (AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider())
			{
				DecryptionInfo key = new DecryptionInfo(aesCryptoServiceProvider.Key, aesCryptoServiceProvider.IV);
				Tuple<TenantKeyOperationErrorCode, TenantKeyOperationErrorCode> result = SiteKeyStore.VerifyKeyVaultUrisAsync(requestId, text, azureKeyVaultUri, azureKeyVaultUri2, key).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
					.GetResult();
				tenantKeyOperationErrorCode = result.Item1;
				tenantKeyOperationErrorCode2 = result.Item2;
			}
			if (tenantKeyOperationErrorCode == TenantKeyOperationErrorCode.Nil && tenantKeyOperationErrorCode2 == TenantKeyOperationErrorCode.Nil)
			{
				ULS.SendTraceTag(24786519u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Verified new KeyVault Uris for [Tenant={0}] [FundamentalSite={1}] for recovery", siteSubscriptionId, fundamentalSiteIdFromSiteSubscriptionId);
				using SPSite funSite = new SPSite(fundamentalSiteIdFromSiteSubscriptionId, SPUserToken.SystemAccount);
				if (IsCustomerKeyEncryptionInProgress(funSite))
				{
					throw new SPException("Only one key vault update can be in progress at a time. Please wait until the current update is complete, and try again.");
				}
				TenantKeyInfo tenantKeyInfo = null;
				try
				{
					tenantKeyInfo = currentContentAbsStore.SiteKeyStore.RecoverTenantToNewKeyVaults(text, azureKeyVaultUri, azureKeyVaultUri2, requestId);
				}
				catch (TenantKeyOperationException ex)
				{
					HandleTenantKeyException(ex.ErrorCode, keyInfo.PrimaryKeyVault);
					HandleTenantKeyException(ex.ErrorCode, keyInfo.SecondaryKeyVault);
				}
				Guid guid = CreateTenantKeyUpdateWorkItem(fundamentalSiteIdFromSiteSubscriptionId);
				if (guid == Guid.Empty)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not create BYOK tenant key recovery-roll WorkItem for [Tenant={0}] [FundamentalSite={1}]", new object[2] { siteSubscriptionId, fundamentalSiteIdFromSiteSubscriptionId }));
				}
				ULS.SendTraceTag(24786521u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "BYOK recovery onboard tenant key [WorkItem={0}] created for [Tenant={1}] [FundamentalSite={2}]", guid, siteSubscriptionId, fundamentalSiteIdFromSiteSubscriptionId);
				SPCustomerKeyStatusInfo sPCustomerKeyStatusInfo = new SPCustomerKeyStatusInfo();
				sPCustomerKeyStatusInfo.PrimaryKeyVaultUri = tenantKeyInfo.CustomerPrimaryKeyUri;
				sPCustomerKeyStatusInfo.SecondaryKeyVaultUri = tenantKeyInfo.CustomerSecondaryKeyUri;
				sPCustomerKeyStatusInfo.Status = SPCustomerKeyStatus.Recovering;
				sPCustomerKeyStatusInfo.RecoveryEnabled = tenantKeyInfo.HasRecoveryKey;
				return sPCustomerKeyStatusInfo;
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "Could not verify New KeyVault Uris for [Tenant={0}] [FundamentalSite={1}] [PrimaryResult={2}] [SecondaryResult={3}] for recovery", siteSubscriptionId, fundamentalSiteIdFromSiteSubscriptionId, tenantKeyOperationErrorCode, tenantKeyOperationErrorCode2);
			ULS.SendTraceTag(24786520u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text2);
			HandleTenantKeyException(tenantKeyOperationErrorCode, keyInfo.PrimaryKeyVault);
			HandleTenantKeyException(tenantKeyOperationErrorCode2, keyInfo.SecondaryKeyVault);
			throw new InvalidOperationException(text2);
		}
		catch (Exception ex2)
		{
			string text3 = string.Format(CultureInfo.InvariantCulture, "Could not onboard recovered BYOK tenant key to new vaults for [Tenant={0}]. [Error={1}]", new object[2] { siteSubscriptionId, ex2 });
			ULS.SendTraceTag(24786522u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text3);
			Instance.RaiseEscalation("AbsOnboardRecoveredTenantBringYourOwnKeyFailed", "Onboarding recovered BringYourOwnKey for tenant failed", text3, new Dictionary<string, string> { 
			{
				"SiteSubscriptionId",
				siteSubscriptionId.ToString()
			} });
			if (ex2 is SPException)
			{
				throw ex2;
			}
			throw new SPException("Unknown error during customer controlled key onboarding after tenant key recovery");
		}
	}

	internal static SPCustomerKeyStatusInfo RecoverTenantToOldTenantKey(Guid siteSubscriptionId, string serializedRecoveredOldTenantKeyInfo)
	{
		if (string.IsNullOrWhiteSpace(serializedRecoveredOldTenantKeyInfo))
		{
			throw new ArgumentNullException("serializedRecoveredOldTenantKeyInfo");
		}
		try
		{
			BlobStore currentContentAbsStore = GetCurrentContentAbsStore();
			if (currentContentAbsStore == null)
			{
				throw new InvalidOperationException("Abs store not available");
			}
			Guid fundamentalSiteIdFromSiteSubscriptionId = GetFundamentalSiteIdFromSiteSubscriptionId(siteSubscriptionId);
			if (!Instance.IsSiteBYOKEnabled(fundamentalSiteIdFromSiteSubscriptionId))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[SpSiteSubscription={0}] is not BYOK enabled", new object[1] { siteSubscriptionId }));
			}
			using SPSite funSite = new SPSite(fundamentalSiteIdFromSiteSubscriptionId, SPUserToken.SystemAccount);
			if (IsCustomerKeyEncryptionInProgress(funSite))
			{
				throw new SPException("Only one key vault update can be in progress at a time. Please wait until the current update is complete, and try again.");
			}
			TenantKeyInfo tenantKeyInfo = currentContentAbsStore.SiteKeyStore.RecoverTenantToOldTenantKey(fundamentalSiteIdFromSiteSubscriptionId.ToString("D"), serializedRecoveredOldTenantKeyInfo, ULS.CorrelationGetVisibleID());
			Guid guid = CreateTenantKeyUpdateWorkItem(fundamentalSiteIdFromSiteSubscriptionId);
			if (guid == Guid.Empty)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not create BYOK tenant key RecoveryToOld WorkItem for [Tenant={0}] [FundamentalSite={1}]", new object[2] { siteSubscriptionId, fundamentalSiteIdFromSiteSubscriptionId }));
			}
			ULS.SendTraceTag(24786523u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "BYOK RecoveryToOld tenant key [WorkItem={0}] created for [Tenant={1}] [FundamentalSite={2}]", guid, siteSubscriptionId, fundamentalSiteIdFromSiteSubscriptionId);
			SPCustomerKeyStatusInfo sPCustomerKeyStatusInfo = new SPCustomerKeyStatusInfo();
			sPCustomerKeyStatusInfo.PrimaryKeyVaultUri = tenantKeyInfo.CustomerPrimaryKeyUri;
			sPCustomerKeyStatusInfo.SecondaryKeyVaultUri = tenantKeyInfo.CustomerSecondaryKeyUri;
			sPCustomerKeyStatusInfo.Status = SPCustomerKeyStatus.Recovering;
			sPCustomerKeyStatusInfo.RecoveryEnabled = tenantKeyInfo.HasRecoveryKey;
			return sPCustomerKeyStatusInfo;
		}
		catch (Exception ex)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Could not recover BYOK tenant key for [Tenant={0}]. [Error={1}]", new object[2] { siteSubscriptionId, ex });
			ULS.SendTraceTag(24786524u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text);
			Instance.RaiseEscalation("AbsRecoverTenantBringYourOwnKeyFailed", "Recovering BringYourOwnKey for tenant failed", text, new Dictionary<string, string> { 
			{
				"SiteSubscriptionId",
				siteSubscriptionId.ToString()
			} });
			if (ex is SPException)
			{
				throw;
			}
			throw new SPException("Unknown error during customer controlled key tenant key recovery");
		}
	}

	internal static SPCustomerKeyStatusInfo GetBringYourOwnKeyTenantStatus(Guid siteSubscriptionId)
	{
		try
		{
			Guid fundamentalSiteIdFromSiteSubscriptionId = GetFundamentalSiteIdFromSiteSubscriptionId(siteSubscriptionId);
			return GetBringYourOwnKeySiteStatus(fundamentalSiteIdFromSiteSubscriptionId);
		}
		catch (Exception ex)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Could not get key status for [Tenant={0}]. [Error={1}]", new object[2] { siteSubscriptionId, ex });
			ULS.SendTraceTag(23410757u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text);
			Instance.RaiseEscalation("AbsTenantBringYourOwnKeyStatusFailed", "BringYourOwnKey status retrieval for tenant failed", text, new Dictionary<string, string> { 
			{
				"SiteSubscriptionId",
				siteSubscriptionId.ToString()
			} });
			if (ex is SPException)
			{
				throw ex;
			}
			throw new SPException("Unknown error during customer controlled key status retrieval");
		}
	}

	internal static SPCustomerKeyStatusInfo GetBringYourOwnKeySiteStatus(Guid siteId)
	{
		try
		{
			return GetBringYourOwnKeyStatus(siteId);
		}
		catch (Exception ex)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Could not get key status for [Site={0}]. [Error={1}]", new object[2] { siteId, ex });
			ULS.SendTraceTag(23410758u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text);
			Instance.RaiseEscalation("AbsTenantBringYourOwnKeyStatusFailed", "BringYourOwnKey status retrieval for site failed", text, new Dictionary<string, string> { 
			{
				"SiteId",
				siteId.ToString()
			} });
			if (ex is SPException)
			{
				throw ex;
			}
			throw new SPException("Unknown error during customer controlled key status retrieval");
		}
	}

	private static SPCustomerKeyStatusInfo GetBringYourOwnKeyStatus(Guid siteId)
	{
		BlobStore currentContentAbsStore = GetCurrentContentAbsStore();
		if (currentContentAbsStore == null)
		{
			throw new InvalidOperationException("Abs store not available");
		}
		if (!Instance.IsSiteBYOKEnabled(siteId))
		{
			SPCustomerKeyStatusInfo sPCustomerKeyStatusInfo = new SPCustomerKeyStatusInfo();
			sPCustomerKeyStatusInfo.PrimaryKeyVaultUri = null;
			sPCustomerKeyStatusInfo.SecondaryKeyVaultUri = null;
			sPCustomerKeyStatusInfo.Status = SPCustomerKeyStatus.Unregistered;
			sPCustomerKeyStatusInfo.RecoveryEnabled = false;
			return sPCustomerKeyStatusInfo;
		}
		TenantKeyInfo tenantKeyStatus = currentContentAbsStore.SiteKeyStore.GetTenantKeyStatus(siteId.ToString("D"), ULS.CorrelationGetVisibleID());
		using SPSite funSite = new SPSite(siteId, SPUserToken.SystemAccount);
		bool flag = false;
		SPCustomerKeyStatus status;
		if (tenantKeyStatus.IsInRecovery)
		{
			status = SPCustomerKeyStatus.Recovering;
		}
		else if (!IsCustomerKeyEncryptionInProgress(funSite))
		{
			status = SPCustomerKeyStatus.Registered;
			flag = true;
		}
		else if (tenantKeyStatus.IsInOnboardingAfterRecovery)
		{
			status = SPCustomerKeyStatus.Recovering;
			flag = true;
		}
		else
		{
			status = SPCustomerKeyStatus.Registering;
			flag = true;
		}
		Uri primaryKeyVaultUri = null;
		Uri secondaryKeyVaultUri = null;
		if (flag)
		{
			primaryKeyVaultUri = tenantKeyStatus.CustomerPrimaryKeyUri;
			secondaryKeyVaultUri = tenantKeyStatus.CustomerSecondaryKeyUri;
		}
		SPCustomerKeyStatusInfo sPCustomerKeyStatusInfo2 = new SPCustomerKeyStatusInfo();
		sPCustomerKeyStatusInfo2.PrimaryKeyVaultUri = primaryKeyVaultUri;
		sPCustomerKeyStatusInfo2.SecondaryKeyVaultUri = secondaryKeyVaultUri;
		sPCustomerKeyStatusInfo2.Status = status;
		sPCustomerKeyStatusInfo2.RecoveryEnabled = tenantKeyStatus.HasRecoveryKey;
		return sPCustomerKeyStatusInfo2;
	}

	private static TenantKeyType GetTenantKeyType(SPCustomerKeyVaultKeyType keyType)
	{
		return keyType switch
		{
			SPCustomerKeyVaultKeyType.Primary => TenantKeyType.Primary, 
			SPCustomerKeyVaultKeyType.Secondary => TenantKeyType.Secondary, 
			_ => throw new ArgumentException("Unsupported keyType", "keyType"), 
		};
	}

	private static bool IsCustomerKeyEncryptionInProgress(SPSite funSite)
	{
		return SPWorkItemCollection.DoesUserHaveWorkItems(funSite.RootWeb.CurrentUser.ID, funSite.ID, funSite.ContentDatabase, SPOnboardTenantForBringYourOwnKeyJobDefinition.JobWorkItemType, SPOnboardSiteForBringYourOwnKeyJobDefinition.JobWorkItemType);
	}

	private static Uri GetAzureKeyVaultUri(SPCustomerKeyVaultInfo keyVaultInfo, Guid requestId)
	{
		if (keyVaultInfo == null)
		{
			throw new ArgumentNullException("keyVaultInfo");
		}
		AbsHostRuntimeReadOnlyConfig absRuntimeConfig = Instance.GetAbsRuntimeConfig(requestId);
		if (absRuntimeConfig == null)
		{
			throw new InvalidOperationException("AbsServiceType not available, no runtime config found");
		}
		AbsServiceType serviceType = absRuntimeConfig.GeoAndManagementInfo.ServiceType;
		return Utils.GetAzureKeyVaultUri(serviceType, keyVaultInfo.VaultName, keyVaultInfo.KeyName, keyVaultInfo.KeyVersion);
	}

	internal static void InitializeSiteForBringYourOwnKey(Guid siteSubscriptionId, Guid siteId)
	{
		try
		{
			Guid fundamentalSiteIdFromSiteSubscriptionId;
			try
			{
				fundamentalSiteIdFromSiteSubscriptionId = GetFundamentalSiteIdFromSiteSubscriptionId(siteSubscriptionId);
			}
			catch (Exception ex)
			{
				if (!SPKillSwitch.IsActivated(s_IgnoreFunSiteFetchIssueKillSwitch, "01/08/2018", "SNAP_Abs_IgnoreFunSiteFetchIssue"))
				{
					ULS.SendTraceTag(34632414u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "New site creation: Could not get fundamental site for Tenant [SiteSubscription={0}]. Error {1}", siteSubscriptionId, ex);
					return;
				}
				throw;
			}
			if (!Instance.IsSiteBYOKEnabled(fundamentalSiteIdFromSiteSubscriptionId))
			{
				ULS.SendTraceTag(22930972u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "New site creation: BringYourOwnKey is not enabled for Tenant [FunSiteId={0}] [SiteSubscription={1}]", fundamentalSiteIdFromSiteSubscriptionId, siteSubscriptionId);
				return;
			}
			BlobStore currentContentAbsStore = GetCurrentContentAbsStore();
			if (currentContentAbsStore == null)
			{
				ULS.SendTraceTag(22930971u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "New site creation: [SiteId={0}] [SiteSubscription={1}] can not be onboarded for BringYourOwnKey feature without Abs store", siteId, siteSubscriptionId);
				return;
			}
			using SPSite funSite = new SPSite(fundamentalSiteIdFromSiteSubscriptionId, SPUserToken.SystemAccount);
			SPOnboardSiteForBringYourOwnKeyJobDefinition.CreateSiteOnboardingWorkItem(funSite, siteId);
		}
		catch (Exception ex2)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Could not schedule onboarding workitem for [SiteId={0}] [SiteSubscription={1}]. Error {2}", new object[3] { siteId, siteSubscriptionId, ex2 });
			ULS.SendTraceTag(22930973u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, text);
			Instance.RaiseEscalation("AbsInitializeSiteForBringYourOwnKeyFailed", "Initialzing BringYourOwnKey for site failed", text, new Dictionary<string, string>
			{
				{
					"SiteSubscriptionId",
					siteSubscriptionId.ToString()
				},
				{
					"SiteId",
					siteId.ToString()
				}
			});
		}
	}

	internal static SPCustomerKeyStatusInfo OnboardSiteForBringYourOwnKey(Guid siteId)
	{
		try
		{
			BlobStore currentContentAbsStore = GetCurrentContentAbsStore();
			if (currentContentAbsStore == null)
			{
				throw new InvalidOperationException("Abs store not available");
			}
			Guid fundamentalSiteId = GetFundamentalSiteId(siteId);
			if (fundamentalSiteId == Guid.Empty)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not get FundamentalSiteId for [SiteId={0}]", new object[1] { siteId }));
			}
			string text = fundamentalSiteId.ToString("D");
			Guid requestId = ULS.CorrelationGetVisibleID();
			if (Instance.IsSiteBYOKEnabled(siteId))
			{
				throw new SPException("Site already onboarded for 'bring your own key' feature.");
			}
			currentContentAbsStore.SiteKeyStore.InitializeSite(text, siteId.ToString("D"), requestId);
			TenantKeyInfo tenantKeyStatus = currentContentAbsStore.SiteKeyStore.GetTenantKeyStatus(text, requestId);
			using SPSite funSite = new SPSite(fundamentalSiteId, SPUserToken.SystemAccount);
			SPCustomerKeyStatusInfo sPCustomerKeyStatusInfo = new SPCustomerKeyStatusInfo();
			sPCustomerKeyStatusInfo.PrimaryKeyVaultUri = tenantKeyStatus.CustomerPrimaryKeyUri;
			sPCustomerKeyStatusInfo.SecondaryKeyVaultUri = tenantKeyStatus.CustomerSecondaryKeyUri;
			sPCustomerKeyStatusInfo.Status = (IsCustomerKeyEncryptionInProgress(funSite) ? SPCustomerKeyStatus.Registering : SPCustomerKeyStatus.Registered);
			sPCustomerKeyStatusInfo.RecoveryEnabled = tenantKeyStatus.HasRecoveryKey;
			return sPCustomerKeyStatusInfo;
		}
		catch (Exception ex)
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "Could not initialize BYOK for [SiteId={0}]. [Error={1}]", new object[2] { siteId, ex });
			ULS.SendTraceTag(21803530u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text2);
			Instance.RaiseEscalation("AbsInitializeSiteForBringYourOwnKeyFailed", "Initialzing BringYourOwnKey for site failed", text2, new Dictionary<string, string> { 
			{
				"SiteId",
				siteId.ToString()
			} });
			if (ex is SPException)
			{
				throw;
			}
			throw new SPException("Unknown error during customer controlled key site onboarding");
		}
	}

	internal static Guid GetFundamentalSiteId(Guid siteId)
	{
		Tuple<Guid, Guid> databaseSpSiteSubscriptionForSiteId = GetDatabaseSpSiteSubscriptionForSiteId(siteId);
		if (databaseSpSiteSubscriptionForSiteId == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not get FundamentalSiteId for [SiteId={0}]", new object[1] { siteId }));
		}
		return GetFundamentalSiteIdFromSiteSubscriptionId(databaseSpSiteSubscriptionForSiteId.Item2);
	}

	internal static bool IsSiteSubscriptionReadyForBringYourOwnKey(Guid siteSubscriptionId)
	{
		bool propertyValue = false;
		SPTenantStore sPTenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(siteSubscriptionId, useTenantStoreCache: true);
		if (sPTenantStore == null || sPTenantStore.SiteSubscription == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not get SiteSubscription for [SiteSubscriptionId={0}]", new object[1] { siteSubscriptionId }));
		}
		if (!SPSiteSubscriptionPropertyHelper.GetSiteSubscriptionProperty(sPTenantStore.SiteSubscription, "ReadyForBringYourOwnKey", out propertyValue, true))
		{
			propertyValue = false;
		}
		return propertyValue;
	}

	internal static void SetSiteSubscriptionReadyForBringYourOwnKey(Guid siteSubscriptionId, bool enabled)
	{
		SPTenantStore sPTenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(siteSubscriptionId, useTenantStoreCache: true);
		if (sPTenantStore == null || sPTenantStore.SiteSubscription == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not get SiteSubscription for [SiteSubscriptionId={0}]", new object[1] { siteSubscriptionId }));
		}
		SPSiteSubscriptionPropertyHelper.SetSiteSubscriptionProperty(sPTenantStore.SiteSubscription, "ReadyForBringYourOwnKey", enabled);
	}

	private static Guid GetFundamentalSiteIdFromSiteSubscriptionId(Guid siteSubscriptionId)
	{
		SPTenantStore sPTenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(siteSubscriptionId, useTenantStoreCache: true);
		if (sPTenantStore == null || sPTenantStore.FundamentalSite == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not get FundamentalSite from tenant store for [SiteSubscriptionId={0}]", new object[1] { siteSubscriptionId }));
		}
		return sPTenantStore.FundamentalSite.ID;
	}

	private static MigrationConfig GetMigrationConfig()
	{
		AbsHostRuntimeReadOnlyConfig absRuntimeConfig = Instance.GetAbsRuntimeConfig(ULS.CorrelationGetVisibleID());
		string text = null;
		if (absRuntimeConfig == null)
		{
			text = "Could not get runtime config";
		}
		else if (absRuntimeConfig.MigrationConfig == null)
		{
			text = "Could not get migration config";
		}
		else if (absRuntimeConfig.MigrationConfig.ProvisioningPools == null || absRuntimeConfig.MigrationConfig.ProvisioningPools.Count == 0)
		{
			text = "Could not get provisioning pools";
		}
		else if (!absRuntimeConfig.MigrationConfig.ProvisioningPools.ContainsKey(MigProvUtils.GetPoolId(DateTime.UtcNow.Date)))
		{
			text = "Current month provisioning pool is unavailable";
		}
		else if (absRuntimeConfig.MigrationConfig.ProvisioningPools.Any((KeyValuePair<string, MigrationProvisioningPool> p) => p.Value.ResourcePools == null || p.Value.ResourcePools.Count == 0 || p.Value.ResourcePools.Any((KeyValuePair<ProvisionedResourceType, ProvisioningResourcePool> rp) => rp.Value.ContainerPairs == null || rp.Value.ContainerPairs.Count == 0)))
		{
			text = "Could not get resource pools";
		}
		if (text != null)
		{
			throw new InvalidOperationException(text);
		}
		return absRuntimeConfig.MigrationConfig;
	}

	public static Tuple<List<Uri>, List<Uri>> GetTemporaryReadCredentialsFromDatabase(string partitionId, string locatorId)
	{
		SPContentDatabase sPDatabaseFromSiteId = GetSPDatabaseFromSiteId(Guid.Parse(partitionId));
		if (sPDatabaseFromSiteId == null)
		{
			ULS.SendTraceTag(24487179u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Could not find database for [SiteId={0}]", partitionId);
			return null;
		}
		return GetTemporaryReadCredentialsFromDatabase(sPDatabaseFromSiteId, partitionId, locatorId);
	}

	public static Tuple<List<Uri>, List<Uri>> GetTemporaryReadCredentialsFromDatabase(SPContentDatabase database, string partitionId, string locatorId)
	{
		try
		{
			List<List<Uri>> absAlternateCredentialsUris = database.GetAbsAlternateCredentialsUris(locatorId);
			if (absAlternateCredentialsUris != null && absAlternateCredentialsUris.Count > 0)
			{
				List<Uri> item = absAlternateCredentialsUris[0];
				List<Uri> item2 = ((absAlternateCredentialsUris.Count >= 2) ? absAlternateCredentialsUris[1] : null);
				return new Tuple<List<Uri>, List<Uri>>(item, item2);
			}
			List<Uri> list = database.ReadAbsCredentialsUrisBySiteId(partitionId);
			if (list != null && list.Count > 0)
			{
				return new Tuple<List<Uri>, List<Uri>>(list, null);
			}
			ULS.SendTraceTag(24687234u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Could not find any matching locator-based or site-based creds for [SiteId={0}] [AbsLocator={1}]. Returning null", partitionId, locatorId);
			return new Tuple<List<Uri>, List<Uri>>(null, null);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18617435u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Failed to get the read credentials from database {0}", ex);
		}
		return new Tuple<List<Uri>, List<Uri>>(null, null);
	}

	internal static SPContentDatabase GetSPDatabaseFromSiteId(Guid siteId)
	{
		return GetSPDatabaseFromSiteId(siteId, null);
	}

	internal static SPContentDatabase GetSPDatabaseFromSiteId(Guid siteId, SPContentDatabase hintDb)
	{
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		Tuple<Guid, Guid> databaseSpSiteSubscriptionForSiteId = GetDatabaseSpSiteSubscriptionForSiteId(siteId);
		if (databaseSpSiteSubscriptionForSiteId == null)
		{
			return null;
		}
		Guid item = databaseSpSiteSubscriptionForSiteId.Item1;
		if (hintDb != null && hintDb.Id == item)
		{
			return hintDb;
		}
		SPContentDatabase sPContentDatabase = localOrThrow.GetObject(item) as SPContentDatabase;
		if (sPContentDatabase == null)
		{
			ULS.SendTraceTag(18617434u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Unable to find a content database with [DatabaseId={0}] for [SiteId={1}]", item, siteId);
			return null;
		}
		return sPContentDatabase;
	}

	private static Tuple<Guid, Guid> GetDatabaseSpSiteSubscriptionForSiteId(Guid siteId)
	{
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		SPSiteLookupInfo sPSiteLookupInfo = SPSiteCache.LookupById(siteId, localOrThrow);
		if (sPSiteLookupInfo != null)
		{
			return new Tuple<Guid, Guid>(sPSiteLookupInfo.DatabaseId, sPSiteLookupInfo.SiteSubscriptionId);
		}
		ULS.SendTraceTag(22836224u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Could not get [SiteId={0}] from SPSiteCache lookup. Attempting to get it from DeletedSites", siteId);
		if (!(SPConfigurationDatabase.Local.SiteLookupProvider is ISPSiteLookupProviderRecycleBin iSPSiteLookupProviderRecycleBin))
		{
			ULS.SendTraceTag(22836225u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "ISPSiteLookupProviderRecycleBin is not available in the current farm.");
			return null;
		}
		foreach (SPWebApplication webApplication in SPWebService.ContentService.WebApplications)
		{
			ArrayList arrayList = iSPSiteLookupProviderRecycleBin.LookupDeletedSitesBySiteId(webApplication, siteId, 1);
			if (arrayList != null && arrayList.Count == 1)
			{
				SPDeletedSiteLookupInfo sPDeletedSiteLookupInfo = arrayList[0] as SPDeletedSiteLookupInfo;
				return new Tuple<Guid, Guid>(sPDeletedSiteLookupInfo.DatabaseId, sPDeletedSiteLookupInfo.SiteSubscriptionId);
			}
		}
		ULS.SendTraceTag(22836226u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Could not find [SiteId={0}] in deleted sites", siteId);
		return null;
	}

	private static Dictionary<string, string> GetDatabaseAlertPropertiesForSiteId(Guid siteId)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary["DatabaseName"] = "Unknown";
		bool flag = false;
		SPSiteLookupInfo sPSiteLookupInfo = SPSiteCache.LookupById(siteId, SPFarm.Local);
		if (sPSiteLookupInfo != null)
		{
			Guid databaseId = sPSiteLookupInfo.DatabaseId;
			SPContentDatabase sPContentDatabase = SPFarm.Local.GetObject(databaseId) as SPContentDatabase;
			if (sPContentDatabase != null)
			{
				dictionary["DatabaseName"] = sPContentDatabase.Name;
				dictionary["SiteState"] = "ContentDB";
				dictionary["SiteSubscriptionId"] = sPSiteLookupInfo.SiteSubscriptionId.ToString();
				return dictionary;
			}
		}
		if (SPConfigurationDatabase.Local.SiteLookupProvider is ISPSiteLookupProviderRecycleBin iSPSiteLookupProviderRecycleBin)
		{
			foreach (SPWebApplication webApplication in SPWebService.ContentService.WebApplications)
			{
				ArrayList arrayList = iSPSiteLookupProviderRecycleBin.LookupDeletedSitesBySiteId(webApplication, siteId, 1);
				if (arrayList != null && arrayList.Count > 0 && arrayList[0] is SPDeletedSiteLookupInfo sPDeletedSiteLookupInfo)
				{
					if (flag)
					{
						dictionary["SiteState"] = "Moved/Deleted";
					}
					else
					{
						dictionary["SiteState"] = "Deleted";
					}
					dictionary["DeletionDate"] = sPDeletedSiteLookupInfo.DeletionTime.ToString();
					dictionary["SiteSubscriptionId"] = sPDeletedSiteLookupInfo.SiteSubscriptionId.ToString();
					break;
				}
			}
		}
		return dictionary;
	}

	internal bool IsSiteBYOKEnabled(Guid siteId)
	{
		return null != GetAbsSiteKeyConfigLocator(siteId.ToString());
	}

	public override AbsConfigBlobLocator<SiteKeyConfig> GetAbsSiteKeyConfigLocator(string partitionId)
	{
		try
		{
			ULS.SendTraceTag(21803531u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Trying to get SiteKeyConfigLocator for [Partition={0}]", partitionId);
			SPContentDatabase sPDatabaseFromSiteId = GetSPDatabaseFromSiteId(Guid.Parse(partitionId));
			if (sPDatabaseFromSiteId == null)
			{
				ULS.SendTraceTag(20834189u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Unable to get database for [SiteId={0}]", partitionId);
				return null;
			}
			using SqlCommand command = (SqlCommand)SPStoredProceduresContent.proc_GetAbsSiteKeyConfigLocator(Guid.Parse(partitionId));
			using SqlDataReader sqlDataReader = sPDatabaseFromSiteId.SqlSession.ExecuteReader(command);
			if (!sqlDataReader.Read())
			{
				ULS.SendTraceTag(25274017u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Unable to read site key config row for [Site={0}] in [Database={1}]", partitionId, sPDatabaseFromSiteId.Name);
				return null;
			}
			if (sqlDataReader["AbsSiteKeyConfigLocator"] == DBNull.Value)
			{
				ULS.SendTraceTag(20834188u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "'AbsSiteKeyConfigLocator' is NULL for [Site={0}] in [Database={1}]", partitionId, sPDatabaseFromSiteId.Name);
				return null;
			}
			byte[] locatorBytes = (byte[])sqlDataReader["AbsSiteKeyConfigLocator"];
			if (!sPDatabaseFromSiteId.SupportsNewSiteKeyLocatorSprocs)
			{
				ULS.SendTraceTag(25274018u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "Database doesn't support AbsSiteKeyLocatorLocationId field. Returning SiteKeyConfigLocator based on ONLY locatorBytes for [Site={0}] in [Database={1}]", partitionId, sPDatabaseFromSiteId.Name);
				return AbsConfigBlobLocator<SiteKeyConfig>.Deserialize(locatorBytes);
			}
			if (sqlDataReader["AbsSiteKeyLocatorLocationId"] == DBNull.Value)
			{
				ULS.SendTraceTag(25274019u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Monitorable, "'AbsSiteKeyLocatorLocationId' field is NULL for SiteKeyConfigLocator for [Site={0}] in [Database={1}], returning SiteKeyConfigLocator based on ONLY locatorBytes", partitionId, sPDatabaseFromSiteId.Name);
				return AbsConfigBlobLocator<SiteKeyConfig>.Deserialize(locatorBytes);
			}
			string text = (string)sqlDataReader["AbsSiteKeyLocatorLocationId"];
			List<Uri> alternateDRReadCredentials = null;
			List<Uri> alternatePrimaryReadCredentials = null;
			BlobStore currentContentAbsStore = GetCurrentContentAbsStore();
			if (!string.IsNullOrWhiteSpace(text) && !currentContentAbsStore.IsLocatorInStore(text))
			{
				Tuple<List<Uri>, List<Uri>> temporaryReadCredentialsFromDatabase = GetTemporaryReadCredentialsFromDatabase(sPDatabaseFromSiteId, partitionId, text);
				alternateDRReadCredentials = temporaryReadCredentialsFromDatabase.Item1;
				alternatePrimaryReadCredentials = temporaryReadCredentialsFromDatabase.Item2;
			}
			return AbsConfigBlobLocator<SiteKeyConfig>.Deserialize(locatorBytes, text, alternateDRReadCredentials, alternatePrimaryReadCredentials);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21803532u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "Could not load SiteKeyConfigLocator for [SiteId={0}]. Exception : {1}", partitionId, ex);
		}
		return null;
	}

	public override bool PutAbsSiteKeyConfigLocator(string partitionId, AbsConfigBlobLocator<SiteKeyConfig> newAbsSiteKeyConfigLocator, AbsConfigBlobLocator<SiteKeyConfig> oldAbsSiteKeyConfigLocator, Guid newTenantKeyId, Guid? oldTenantKeyId)
	{
		SPContentDatabase sPDatabaseFromSiteId = GetSPDatabaseFromSiteId(Guid.Parse(partitionId));
		if (sPDatabaseFromSiteId == null)
		{
			return false;
		}
		byte[] oldAbsSiteKeyConfigLocator2 = oldAbsSiteKeyConfigLocator?.SerializeToByteArray();
		if (sPDatabaseFromSiteId.SupportsNewSiteKeyLocatorSprocs)
		{
			ULS.SendTraceTag(25274048u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Database supports TenantKeyAndLocatorId , so using the new sproc. On database [{0}]", sPDatabaseFromSiteId.Name);
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_PutAbsSiteKeyConfigLocatorWithTenantKeyAndLocatorId(Guid.Parse(partitionId), newAbsSiteKeyConfigLocator.SerializeToByteArray(), oldAbsSiteKeyConfigLocator2, newTenantKeyId, oldTenantKeyId, newAbsSiteKeyConfigLocator.AbsLocatorId);
			sPDatabaseFromSiteId.SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (sPSqlCommand.ReturnValue == 0)
			{
				ULS.SendTraceTag(25274049u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Successfully updated the AbsSiteKeyConfigLocator using proc_PutAbsSiteKeyConfigLocatorWithTenantKeyAndLocatorId for [SiteId={0}] in [Database={1}]. [OldTenantKeyId={2}] [NewTenantKeyId={3}]", partitionId, sPDatabaseFromSiteId.Name, oldTenantKeyId, newTenantKeyId);
				return true;
			}
			ULS.SendTraceTag(20834190u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Failed to update the AbsSiteKeyConfigLocator for [SiteId={0}] in [Database={1}] with [ReturnValue={2}]. [OldTenantKeyId={3}] [NewTenantKeyId={4}]", partitionId, sPDatabaseFromSiteId.Name, sPSqlCommand.ReturnValue, oldTenantKeyId, newTenantKeyId);
		}
		else if (sPDatabaseFromSiteId.SupportsTenantKeyId)
		{
			ULS.SendTraceTag(22344395u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Database supports only TenantKeyId, so using the old sproc. On database [{0}]", sPDatabaseFromSiteId.Name);
			using SPSqlCommand sPSqlCommand2 = SPStoredProceduresContent.proc_PutAbsSiteKeyConfigLocatorWithTenantKey(Guid.Parse(partitionId), newAbsSiteKeyConfigLocator.SerializeToByteArray(), oldAbsSiteKeyConfigLocator2, newTenantKeyId, oldTenantKeyId);
			sPDatabaseFromSiteId.SqlSession.ExecuteNonQuery(sPSqlCommand2);
			if (sPSqlCommand2.ReturnValue == 0)
			{
				ULS.SendTraceTag(25274050u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "Successfully updated the AbsSiteKeyConfigLocator using proc_PutAbsSiteKeyConfigLocatorWithTenantKey for [SiteId={0}] in [Database={1}]. [OldTenantKeyId={2}] [NewTenantKeyId={3}]", partitionId, sPDatabaseFromSiteId.Name, oldTenantKeyId, newTenantKeyId);
				return true;
			}
			ULS.SendTraceTag(25274051u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Failed to update the AbsSiteKeyConfigLocator for [SiteId={0}] in [Database={1}] with [ReturnValue={2}]. [OldTenantKeyId={3}] [NewTenantKeyId={4}]", partitionId, sPDatabaseFromSiteId.Name, sPSqlCommand2.ReturnValue, oldTenantKeyId, newTenantKeyId);
		}
		else
		{
			ULS.SendTraceTag(22344396u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Unexpected, "[Database={0}] doesn't support TenantKeyId, can't update AbsSiteKeyConfigLocator for [SiteId={1}]", sPDatabaseFromSiteId.Name, partitionId);
		}
		return false;
	}

	public override async Task VerifyKeyAttributesAsync(string siteId, Uri customerKeyUri, Guid requestId)
	{
		using (Log.LogContext.Create(requestId))
		{
			ICredentials credentials = GetOAuthCredentialsForKeyVault(Guid.Parse(siteId));
			await SiteKeyStore.VerifyKeyAttributesAsync(customerKeyUri, credentials, CancellationToken.None, requestId).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	public override async Task<TenantKeyData> EncryptTenantKeyAsync(Guid requestId, string siteId, Uri customerKeyUri, TenantKeyData unencryptedTenantKey, CancellationToken cancellationToken)
	{
		using (Log.LogContext.Create(requestId))
		{
			ICredentials credentials = GetOAuthCredentialsForKeyVault(Guid.Parse(siteId));
			string key = SPHttpUtility.Base64UrlEncode(unencryptedTenantKey.KeyValue.KEY);
			string encryptedTenantKey = await SiteKeyStore.EncryptKeyUsingVaultAsync(customerKeyUri, credentials, key, cancellationToken, requestId).ConfigureAwait(continueOnCapturedContext: false);
			AbsBlobStore.HostServices.Singleton.StartLoggingCorrelationId(requestId);
			if (string.IsNullOrWhiteSpace(encryptedTenantKey))
			{
				ULS.SendTraceTag(21803533u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Could not encrypt [TenantKeyId={0}] using [CustomerKeyUri={1}]", unencryptedTenantKey.KeyId, customerKeyUri);
				return null;
			}
			try
			{
				byte[] key2 = SPHttpUtility.FromBase64UrlEncodeString(encryptedTenantKey);
				return new TenantKeyData(unencryptedTenantKey.KeyId, new DecryptionInfo(key2, unencryptedTenantKey.KeyValue.IV));
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(21803534u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Invalid encrypted key returned for [TenantKeyId={0}] using [CustomerKeyUri={1}]. Error: {2}", unencryptedTenantKey.KeyId, customerKeyUri, ex);
				return null;
			}
		}
	}

	public override async Task<TenantKeyData> DecryptTenantKeyAsync(Guid requestId, string siteId, Uri customerKeyUri, TenantKeyData encryptedTenantKey, CancellationToken cancellationToken)
	{
		using (Log.LogContext.Create(requestId))
		{
			ICredentials credentials = GetOAuthCredentialsForKeyVault(Guid.Parse(siteId));
			string key = SPHttpUtility.Base64UrlEncode(encryptedTenantKey.KeyValue.KEY);
			string decryptedTenantKey = await SiteKeyStore.DecryptKeyUsingVaultAsync(customerKeyUri, credentials, key, cancellationToken, requestId).ConfigureAwait(continueOnCapturedContext: false);
			AbsBlobStore.HostServices.Singleton.StartLoggingCorrelationId(requestId);
			if (string.IsNullOrWhiteSpace(decryptedTenantKey))
			{
				ULS.SendTraceTag(21803535u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Could not decrypt [TenantKeyId={0}] using [CustomerKeyUri={1}]", encryptedTenantKey.KeyId, customerKeyUri);
				return null;
			}
			try
			{
				byte[] key2 = SPHttpUtility.FromBase64UrlEncodeString(decryptedTenantKey);
				return new TenantKeyData(encryptedTenantKey.KeyId, new DecryptionInfo(key2, encryptedTenantKey.KeyValue.IV));
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(21803536u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Invalid decrypted key returned for [TenantKeyId={0}] using [CustomerKeyUri={1}]. Error: {2}", encryptedTenantKey.KeyId, customerKeyUri, ex);
				return null;
			}
		}
	}

	public override void ScheduleBlobsForDeletion(List<AbsBlobInfo> blobsToDelete)
	{
		if (IsKillSwitchActivated(BlobStore.DeleteFailedBlobsKillSwitch, "12/12/2017", "Abs_DeleteFailedBlobWrites"))
		{
			return;
		}
		using (new SPMonitoredScope("AbsHostServices.ScheduleBlobsForDeletion", 500u))
		{
			if (blobsToDelete == null)
			{
				throw new ArgumentNullException("blobsToDelete");
			}
			if (blobsToDelete.Count == 0)
			{
				return;
			}
			AbsBlobInfo absBlobInfo = blobsToDelete[0];
			if (absBlobInfo == null)
			{
				return;
			}
			string partition = absBlobInfo.Partition;
			SPContentDatabase sPDatabaseFromSiteId = GetSPDatabaseFromSiteId(Guid.Parse(partition));
			if (sPDatabaseFromSiteId == null || !sPDatabaseFromSiteId.SupportsAddOrphanDeletedAbsBlobs)
			{
				return;
			}
			SPStoredProceduresContent.tvpDeletedDocStreamsInfo OrphanBlobs;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_AddOrphanAbsBlobsToDeletedAbsBlobs(out OrphanBlobs);
			foreach (AbsBlobInfo item in blobsToDelete)
			{
				if (!string.Equals(partition, item.Partition, StringComparison.InvariantCultureIgnoreCase))
				{
					string text = "Blobs to delete must be from the same partition";
					ULS.SendTraceTag(34710720u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, text);
					throw new ArgumentException(text);
				}
				OrphanBlobs.Add(null, Guid.Parse(item.Partition), Guid.Empty, Guid.Parse(item.AbsId), new byte[0], 0L, PartitionDefinition.PreviewAlloc.SqlId, (int)(item.CompressionType.HasValue ? item.CompressionType.Value : CompressionInfo.CompressionType.None), item.AbsLocatorId);
			}
			try
			{
				sPDatabaseFromSiteId.SqlSession.ExecuteNonQuery(sPSqlCommand);
			}
			catch (InvalidOperationException ex)
			{
				ULS.SendTraceTag(34710721u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.High, "Failed to add orphan ABS blobs to the deleted blobs table with exception message: '{0}'", ex.Message);
			}
		}
	}

	internal static bool AddAzureJobFunctions(string contentDBName, Guid correlationId, AzureJobsConfig azureJobsConfig, int batchSize, List<RemoteFunction> remoteFunctions)
	{
		return AddAzureJobFunctions(contentDBName, correlationId, azureJobsConfig, batchSize, remoteFunctions, null);
	}

	internal static bool AddAzureJobFunctions(string contentDBName, Guid correlationId, AzureJobsConfig azureJobsConfig, int batchSize, List<RemoteFunction> remoteFunctions, TimeSpan? initialVisibilityDelay)
	{
		if (azureJobsConfig == null)
		{
			throw new ArgumentNullException("azureJobsConfig");
		}
		if (remoteFunctions.Count == 0)
		{
			return true;
		}
		if (AzureJobsLog.Log == null)
		{
			AzureJobsLog.Log = new ABSBlobStoreLog();
		}
		BatchConfiguration batchConfiguration = new BatchConfiguration();
		batchConfiguration.MaximumRemoteFunctionExecutionTime = TimeSpan.FromHours(0.75);
		batchConfiguration.MaximumRemoteFunctionsPerBatch = batchSize;
		batchConfiguration.ClientSettings = new Dictionary<string, string>();
		batchConfiguration.ClientSettings["MachineName"] = Environment.MachineName;
		batchConfiguration.ClientSettings["ProcessName"] = Process.GetCurrentProcess().ProcessName;
		batchConfiguration.ClientSettings["ULSCorrelationId"] = correlationId.ToString("D");
		batchConfiguration.ClientSettings["DatabaseName"] = contentDBName;
		batchConfiguration.ClientSettings["Timestamp"] = DateTime.UtcNow.ToString(CultureInfo.InvariantCulture);
		IAzureJobsProcessor azureJobsProcessor = new DefaultAzureJobsProcessor(azureJobsConfig.Providers.Select((AzureMessageProviderConfig c) => c.Provider), azureJobsConfig.Providers.Select((AzureMessageProviderConfig c) => c.PoisonProvider), 3, TimeSpan.FromSeconds(30.0), null);
		bool result = azureJobsProcessor.AddFunctionsAsync(correlationId.ToString("D"), remoteFunctions, batchConfiguration, new AzureJobsRequestInfo(CancellationToken.None, correlationId, initialVisibilityDelay)).Result;
		ULS.SendTraceTag(36471705u, ULSCat.msoulscat_WSS_Abs, ULSTraceLevel.Medium, "AzureJob invoked with result = {0}", result);
		return result;
	}
}
