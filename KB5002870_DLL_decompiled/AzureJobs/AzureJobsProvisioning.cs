using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AzureJobs.Configuration;
using AzureJobs.Logging;
using AzureJobs.Messaging;
using Microsoft.Azure.Storage;
using Microsoft.Azure.Storage.Auth;
using Microsoft.Azure.Storage.Blob;
using Microsoft.Azure.Storage.Queue;

namespace AzureJobs;

public static class AzureJobsProvisioning
{
	private const string c_ResourcePrefix = "gapi";

	private const string c_ResourceSeparator = "-";

	private const int c_SasExpiryDays = 60;

	private const int c_SasStartPadding = 2;

	public static readonly Regex AzureJobsRegex = new Regex("spo[a-z0-9]{3}[a-z0-9]{3}g[\\d]{3}[a-z0-9]+");

	public static async Task<IEnumerable<AzureMessageProviderConfig>> CreateProvidersForProducerAsync(IEnumerable<AzureJobsStorageAccountPair> storagePairs, string providerName, int providersPerAccount, MessageProviderSettings settings, AzureJobsRequestInfo requestInfo)
	{
		SharedAccessBlobPolicy val = new SharedAccessBlobPolicy();
		val.SharedAccessStartTime = DateTimeOffset.UtcNow.AddDays(-2.0);
		val.SharedAccessExpiryTime = DateTimeOffset.UtcNow.AddDays(60.0);
		val.Permissions = (SharedAccessBlobPermissions)2;
		SharedAccessBlobPolicy blobPolicy = val;
		SharedAccessQueuePolicy val2 = new SharedAccessQueuePolicy();
		val2.SharedAccessStartTime = DateTimeOffset.UtcNow.AddDays(-2.0);
		val2.SharedAccessExpiryTime = DateTimeOffset.UtcNow.AddDays(60.0);
		val2.Permissions = (SharedAccessQueuePermissions)2;
		SharedAccessQueuePolicy queuePolicy = val2;
		SharedAccessBlobPolicy poisonBlobPolicy = new SharedAccessBlobPolicy();
		SharedAccessQueuePolicy poisonQueuePolicy = new SharedAccessQueuePolicy();
		return await CreateProvidersAsync(storagePairs, providerName, providersPerAccount, queuePolicy, blobPolicy, poisonQueuePolicy, poisonBlobPolicy, settings, requestInfo);
	}

	public static async Task<IEnumerable<AzureMessageProviderConfig>> CreateProvidersForConsumerAsync(IEnumerable<AzureJobsStorageAccountPair> storagePairs, string providerName, int providersPerAccount, MessageProviderSettings settings, AzureJobsRequestInfo requestInfo)
	{
		SharedAccessBlobPolicy val = new SharedAccessBlobPolicy();
		val.SharedAccessStartTime = DateTimeOffset.UtcNow.AddDays(-2.0);
		val.SharedAccessExpiryTime = DateTimeOffset.UtcNow.AddDays(60.0);
		val.Permissions = (SharedAccessBlobPermissions)3;
		SharedAccessBlobPolicy blobPolicy = val;
		SharedAccessQueuePolicy val2 = new SharedAccessQueuePolicy();
		val2.SharedAccessStartTime = DateTimeOffset.UtcNow.AddDays(-2.0);
		val2.SharedAccessExpiryTime = DateTimeOffset.UtcNow.AddDays(60.0);
		val2.Permissions = (SharedAccessQueuePermissions)15;
		SharedAccessQueuePolicy queuePolicy = val2;
		SharedAccessBlobPolicy val3 = new SharedAccessBlobPolicy();
		val3.SharedAccessStartTime = DateTimeOffset.UtcNow.AddDays(-2.0);
		val3.SharedAccessExpiryTime = DateTimeOffset.UtcNow.AddDays(60.0);
		val3.Permissions = (SharedAccessBlobPermissions)2;
		SharedAccessBlobPolicy poisonBlobPolicy = val3;
		SharedAccessQueuePolicy val4 = new SharedAccessQueuePolicy();
		val4.SharedAccessStartTime = DateTimeOffset.UtcNow.AddDays(-2.0);
		val4.SharedAccessExpiryTime = DateTimeOffset.UtcNow.AddDays(60.0);
		val4.Permissions = (SharedAccessQueuePermissions)2;
		SharedAccessQueuePolicy poisonQueuePolicy = val4;
		return await CreateProvidersAsync(storagePairs, providerName, providersPerAccount, queuePolicy, blobPolicy, poisonQueuePolicy, poisonBlobPolicy, settings, requestInfo);
	}

	public static async Task<IEnumerable<AzureMessageProviderConfig>> CreateProvidersForMonitorAsync(IEnumerable<AzureJobsStorageAccountPair> storagePairs, string providerName, int providersPerAccount, MessageProviderSettings settings, AzureJobsRequestInfo requestInfo)
	{
		SharedAccessBlobPolicy blobPolicy = new SharedAccessBlobPolicy();
		SharedAccessQueuePolicy val = new SharedAccessQueuePolicy();
		val.SharedAccessStartTime = DateTimeOffset.UtcNow.AddDays(-2.0);
		val.SharedAccessExpiryTime = DateTimeOffset.UtcNow.AddDays(60.0);
		val.Permissions = (SharedAccessQueuePermissions)1;
		SharedAccessQueuePolicy queuePolicy = val;
		SharedAccessBlobPolicy poisonBlobPolicy = new SharedAccessBlobPolicy();
		SharedAccessQueuePolicy val2 = new SharedAccessQueuePolicy();
		val2.SharedAccessStartTime = DateTimeOffset.UtcNow.AddDays(-2.0);
		val2.SharedAccessExpiryTime = DateTimeOffset.UtcNow.AddDays(60.0);
		val2.Permissions = (SharedAccessQueuePermissions)1;
		SharedAccessQueuePolicy poisonQueuePolicy = val2;
		return await CreateProvidersAsync(storagePairs, providerName, providersPerAccount, queuePolicy, blobPolicy, poisonQueuePolicy, poisonBlobPolicy, settings, requestInfo);
	}

	private static async Task<IEnumerable<AzureMessageProviderConfig>> CreateProvidersAsync(IEnumerable<AzureJobsStorageAccountPair> storagePairs, string providerName, int providersPerAccount, SharedAccessQueuePolicy queuePolicy, SharedAccessBlobPolicy blobPolicy, SharedAccessQueuePolicy poisonQueuePolicy, SharedAccessBlobPolicy poisonBlobPolicy, MessageProviderSettings settings, AzureJobsRequestInfo requestInfo)
	{
		Stopwatch watch = Stopwatch.StartNew();
		List<Task<AzureMessageProviderConfig>> provisioningTasks = new List<Task<AzureMessageProviderConfig>>();
		foreach (AzureJobsStorageAccountPair storagePair in storagePairs)
		{
			AzureJobsLog.LogInformational("[Starting Prov] [StorageAccount={0}] [ProviderName={1}] [ProvidersPerAccount={2}] {3}", storagePair.PrimaryAccount.Name, providerName, providersPerAccount, requestInfo);
			CloudStorageAccount primaryAccount = new CloudStorageAccount(new StorageCredentials(storagePair.PrimaryAccount.Name, storagePair.PrimaryAccount.Key), true);
			for (int i = 0; i < providersPerAccount; i = checked(i + 1))
			{
				string resourceName = GetResourceName(string.Join("-", "p", providerName), i);
				string resourceName2 = GetResourceName(string.Join("-", "w", providerName), i);
				provisioningTasks.Add(GetProviderConfigs(primaryAccount, resourceName2, resourceName, queuePolicy, blobPolicy, poisonQueuePolicy, poisonBlobPolicy, settings));
			}
		}
		AzureMessageProviderConfig[] configs = await Task.WhenAll(provisioningTasks);
		List<AzureMessageProviderConfig> validatedConfigs = new List<AzureMessageProviderConfig>();
		AzureMessageProviderConfig[] array = configs;
		foreach (AzureMessageProviderConfig azureMessageProviderConfig in array)
		{
			if (azureMessageProviderConfig.ContainerUri != null && azureMessageProviderConfig.PoisonContainerUri != null && azureMessageProviderConfig.PoisonQueueUri != null && azureMessageProviderConfig.QueueUri != null)
			{
				AzureJobsLog.LogInformational("[GAPI Provisioning Success] [QueueUri={0}] [ContainerUri={1}] [PoisonQueueUri={2}] [PoisonContainerUri={3}] {4}", azureMessageProviderConfig.QueueUri.AbsolutePath, azureMessageProviderConfig.ContainerUri.AbsolutePath, azureMessageProviderConfig.PoisonQueueUri.AbsolutePath, azureMessageProviderConfig.PoisonContainerUri.AbsolutePath, requestInfo);
				validatedConfigs.Add(azureMessageProviderConfig);
			}
		}
		watch.Stop();
		AzureJobsLog.LogInformational("[Provisioning Metric] Provisioning took {0} ms. {1}", watch.ElapsedMilliseconds, requestInfo);
		return validatedConfigs;
	}

	private static async Task<AzureMessageProviderConfig> GetProviderConfigs(CloudStorageAccount primaryAccount, string workResourceName, string poisonResourceName, SharedAccessQueuePolicy queuePolicy, SharedAccessBlobPolicy blobPolicy, SharedAccessQueuePolicy poisonQueuePolicy, SharedAccessBlobPolicy poisonBlobPolicy, MessageProviderSettings settings)
	{
		return new AzureMessageProviderConfig(await ProvisionQueueAndGenerateSasAsync(primaryAccount, workResourceName, queuePolicy), await ProvisionContainerAndGenerateSasAsync(primaryAccount, workResourceName, blobPolicy), await ProvisionQueueAndGenerateSasAsync(primaryAccount, poisonResourceName, poisonQueuePolicy), await ProvisionContainerAndGenerateSasAsync(primaryAccount, poisonResourceName, poisonBlobPolicy), settings);
	}

	private static async Task<Uri> ProvisionContainerAndGenerateSasAsync(CloudStorageAccount primaryAccount, string resourceName, SharedAccessBlobPolicy policy)
	{
		Uri primaryContainerUri = null;
		try
		{
			CloudBlobClient primaryBlobClient = BlobAccountExtensions.CreateCloudBlobClient(primaryAccount);
			CloudBlobContainer primaryProvisioningContainer = primaryBlobClient.GetContainerReference(resourceName);
			try
			{
				await primaryProvisioningContainer.CreateAsync().ConfigureAwait(continueOnCapturedContext: false);
				AzureJobsLog.LogInformational("[Provisioning Container] [ProviderName={0}] [AlreadyExists={1}]", resourceName, true);
			}
			catch (StorageException ex)
			{
				StorageException e = ex;
				if (IsStorageConflictException((Exception)(object)e))
				{
					AzureJobsLog.LogInformational("[Provisioning Container] [ProviderName={0}] [AlreadyExists={1}]", resourceName, true);
				}
			}
			UriBuilder builder = new UriBuilder(primaryProvisioningContainer.Uri)
			{
				Query = primaryProvisioningContainer.GetSharedAccessSignature(policy).TrimStart('?')
			};
			primaryContainerUri = builder.Uri;
		}
		catch (Exception exception)
		{
			AzureJobsLog.LogCritical("[GAPI Container Provisioning Failed] [BlobEndpoint={0}] [ResourceName={1}]", primaryAccount.BlobEndpoint, resourceName);
			AzureJobsLog.Log.LogException(exception);
		}
		return primaryContainerUri;
	}

	private static async Task<Uri> ProvisionQueueAndGenerateSasAsync(CloudStorageAccount primaryAccount, string resourceName, SharedAccessQueuePolicy policy)
	{
		Uri primaryQueueUri = null;
		try
		{
			CloudQueueClient primaryQueueClient = QueueAccountExtensions.CreateCloudQueueClient(primaryAccount);
			CloudQueue primaryProvisioningQueue = primaryQueueClient.GetQueueReference(resourceName);
			try
			{
				await primaryProvisioningQueue.CreateAsync();
				AzureJobsLog.LogInformational("[Provisioning Queue] [ProviderName={0}] [AlreadyExists={1}]", resourceName, false);
			}
			catch (StorageException ex)
			{
				StorageException e = ex;
				if (IsStorageConflictException((Exception)(object)e))
				{
					AzureJobsLog.LogInformational("[Provisioning Queue] [ProviderName={0}] [AlreadyExists={1}]", resourceName, true);
				}
			}
			UriBuilder builder = new UriBuilder(primaryProvisioningQueue.Uri)
			{
				Query = primaryProvisioningQueue.GetSharedAccessSignature(policy).TrimStart('?')
			};
			primaryQueueUri = builder.Uri;
		}
		catch (Exception exception)
		{
			AzureJobsLog.LogCritical("[GAPI Queue Provisioning Failed] [QueueEndpoint={0}] [ResourceName={1}]", primaryAccount.QueueEndpoint, resourceName);
			AzureJobsLog.Log.LogException(exception);
		}
		return primaryQueueUri;
	}

	public static IEnumerable<IMessageProvider> CreateFullyPrivilegedProviders(IEnumerable<AzureJobsStorageAccountPair> storagePairs, string providerName, int providersPerAccount)
	{
		//IL_00e8: Expected O, but got Unknown
		//IL_01c5: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		List<IMessageProvider> list = new List<IMessageProvider>();
		foreach (AzureJobsStorageAccountPair storagePair in storagePairs)
		{
			AzureJobsLog.Log.LogInformational(string.Format(CultureInfo.InvariantCulture, "[Starting Fully Privileged Prov] [StorageAccount={0}] [ProviderName={1}] [ProvidersPerAccount={2}]", new object[3]
			{
				storagePair.PrimaryAccount.Name,
				providerName,
				providersPerAccount
			}));
			CloudStorageAccount val = new CloudStorageAccount(new StorageCredentials(storagePair.PrimaryAccount.Name, storagePair.PrimaryAccount.Key), true);
			CloudQueue val2 = null;
			CloudBlobContainer val3 = null;
			for (int i = 0; i < providersPerAccount; i = checked(i + 1))
			{
				string resourceName = GetResourceName(providerName, i);
				try
				{
					CloudQueueClient val4 = QueueAccountExtensions.CreateCloudQueueClient(val);
					CloudQueue queueReference = val4.GetQueueReference(resourceName);
					try
					{
						queueReference.Create((QueueRequestOptions)null, (OperationContext)null);
						AzureJobsLog.Log.LogInformational(string.Format(CultureInfo.InvariantCulture, "[Provisioning Fully Privileged Queue] [ProviderName={0}] [AlreadyExists={1}]", new object[2] { resourceName, false }));
					}
					catch (StorageException ex)
					{
						StorageException e = ex;
						if (!IsStorageConflictException((Exception)(object)e))
						{
							throw;
						}
						AzureJobsLog.Log.LogInformational(string.Format(CultureInfo.InvariantCulture, "[Provisioning Fully Privileged Queue] [ProviderName={0}] [AlreadyExists={1}]", new object[2] { resourceName, true }));
					}
					val2 = queueReference;
				}
				catch (Exception exception)
				{
					AzureJobsLog.Log.LogCritical(string.Format(CultureInfo.InvariantCulture, "[GAPI Fully Privileged Queue Provisioning Failed] [QueueEndpoint={0}] [ResourceName={1}]", new object[2] { val.QueueEndpoint, resourceName }));
					AzureJobsLog.Log.LogException(exception);
				}
				try
				{
					CloudBlobClient val5 = BlobAccountExtensions.CreateCloudBlobClient(val);
					CloudBlobContainer containerReference = val5.GetContainerReference(resourceName);
					try
					{
						containerReference.Create((BlobRequestOptions)null, (OperationContext)null);
						AzureJobsLog.Log.LogInformational(string.Format(CultureInfo.InvariantCulture, "[Provisioning Fully Privileged Container] [ProviderName={0}] [AlreadyExists={1}]", new object[2] { resourceName, false }));
					}
					catch (StorageException ex2)
					{
						StorageException e2 = ex2;
						if (!IsStorageConflictException((Exception)(object)e2))
						{
							throw;
						}
						AzureJobsLog.Log.LogInformational(string.Format(CultureInfo.InvariantCulture, "[Provisioning Fully Privileged Container] [ProviderName={0}] [AlreadyExists={1}]", new object[2] { resourceName, true }));
					}
					val3 = containerReference;
				}
				catch (Exception exception2)
				{
					AzureJobsLog.Log.LogCritical(string.Format(CultureInfo.InvariantCulture, "[GAPI Fully Privileged Container Provisioning Failed] [BlobEndpoint={0}] [ResourceName={1}]", new object[2] { val.BlobEndpoint, resourceName }));
					AzureJobsLog.Log.LogException(exception2);
				}
				if (val2 != null && val3 != null)
				{
					AzureJobsLog.Log.LogInformational(string.Format(CultureInfo.InvariantCulture, "[GAPI Provisioning Success] [QueueUri={0}] [BlobUri={1}]", new object[2]
					{
						val2.Uri.AbsolutePath,
						val3.Uri.AbsolutePath
					}));
					list.Add(new AzureMessageProvider(val2, val3, new MessageProviderSettings
					{
						UseCompressionForSending = false
					}));
				}
			}
		}
		return list;
	}

	internal static bool IsStorageConflictException(Exception e)
	{
		StorageException ex = (StorageException)(object)((e is StorageException) ? e : null);
		if (ex != null && ((Exception)(object)ex).InnerException is WebException { Response: HttpWebResponse { StatusCode: HttpStatusCode.Conflict } })
		{
			return true;
		}
		return false;
	}

	private static string GetResourceName(string providerName, int number)
	{
		return string.Join("-", "gapi", providerName, number);
	}
}
