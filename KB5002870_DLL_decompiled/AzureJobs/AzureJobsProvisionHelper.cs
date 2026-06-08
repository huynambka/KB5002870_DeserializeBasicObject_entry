using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AzureJobs.Configuration;
using AzureJobs.Logging;
using AzureJobs.Messaging;
using Microsoft.Azure.Storage.Blob;
using Microsoft.Azure.Storage.Queue;

namespace AzureJobs;

public class AzureJobsProvisionHelper
{
	private const string c_ResourcePrefix = "gapi";

	private const string c_ResourceSeparator = "-";

	private const int c_SasStartPadding = 2;

	public static readonly Regex AzureJobsRegex = new Regex("spo[a-z0-9]{3}[a-z0-9]{3}g[\\d]{3}[a-z0-9]+");

	private IAzureJobsLog _azureJobsLog;

	private Func<AzureJobsStorageAccount, IQueueProvisionHelper> _queueProvisionHelperFactory;

	public AzureJobsProvisionHelper(IAzureJobsLog azureJobsLog, Func<AzureJobsStorageAccount, IQueueProvisionHelper> queueProvisionHelperFactory)
	{
		if (azureJobsLog == null)
		{
			throw new ArgumentNullException("azureJobsLog");
		}
		if (queueProvisionHelperFactory == null)
		{
			throw new ArgumentNullException("queueProvisionHelperFactory");
		}
		_azureJobsLog = azureJobsLog;
		_queueProvisionHelperFactory = queueProvisionHelperFactory;
	}

	public async Task<IEnumerable<AzureMessageProviderConfig>> CreateProvidersForProducerAsync(IEnumerable<AzureJobsStorageAccountPair> storagePairs, string providerName, int providersPerAccount, MessageProviderSettings settings, AzureJobsRequestInfo requestInfo, DateTime sasStartDate, int sasExpiryDays)
	{
		DateTime monthStart = new DateTime(sasStartDate.Year, sasStartDate.Month, 1, 0, 0, 0, DateTimeKind.Utc);
		SharedAccessBlobPolicy val = new SharedAccessBlobPolicy();
		val.SharedAccessStartTime = monthStart.AddDays(-2.0);
		val.SharedAccessExpiryTime = monthStart.AddDays(sasExpiryDays);
		val.Permissions = (SharedAccessBlobPermissions)2;
		SharedAccessBlobPolicy blobPolicy = val;
		SharedAccessQueuePolicy val2 = new SharedAccessQueuePolicy();
		val2.SharedAccessStartTime = monthStart.AddDays(-2.0);
		val2.SharedAccessExpiryTime = monthStart.AddDays(sasExpiryDays);
		val2.Permissions = (SharedAccessQueuePermissions)2;
		SharedAccessQueuePolicy queuePolicy = val2;
		SharedAccessBlobPolicy poisonBlobPolicy = new SharedAccessBlobPolicy();
		SharedAccessQueuePolicy poisonQueuePolicy = new SharedAccessQueuePolicy();
		return await CreateProvidersAsync(storagePairs, providerName, providersPerAccount, queuePolicy, blobPolicy, poisonQueuePolicy, poisonBlobPolicy, settings, requestInfo);
	}

	public async Task<IEnumerable<AzureMessageProviderConfig>> CreateProvidersForConsumerAsync(IEnumerable<AzureJobsStorageAccountPair> storagePairs, string providerName, int providersPerAccount, MessageProviderSettings settings, AzureJobsRequestInfo requestInfo, DateTime sasStartDate, int sasExpiryDays)
	{
		DateTime monthStart = new DateTime(sasStartDate.Year, sasStartDate.Month, 1, 0, 0, 0, DateTimeKind.Utc);
		SharedAccessBlobPolicy val = new SharedAccessBlobPolicy();
		val.SharedAccessStartTime = monthStart.AddDays(-2.0);
		val.SharedAccessExpiryTime = monthStart.AddDays(sasExpiryDays);
		val.Permissions = (SharedAccessBlobPermissions)3;
		SharedAccessBlobPolicy blobPolicy = val;
		SharedAccessQueuePolicy val2 = new SharedAccessQueuePolicy();
		val2.SharedAccessStartTime = monthStart.AddDays(-2.0);
		val2.SharedAccessExpiryTime = monthStart.AddDays(sasExpiryDays);
		val2.Permissions = (SharedAccessQueuePermissions)15;
		SharedAccessQueuePolicy queuePolicy = val2;
		SharedAccessBlobPolicy val3 = new SharedAccessBlobPolicy();
		val3.SharedAccessStartTime = monthStart.AddDays(-2.0);
		val3.SharedAccessExpiryTime = monthStart.AddDays(sasExpiryDays);
		val3.Permissions = (SharedAccessBlobPermissions)2;
		SharedAccessBlobPolicy poisonBlobPolicy = val3;
		SharedAccessQueuePolicy val4 = new SharedAccessQueuePolicy();
		val4.SharedAccessStartTime = monthStart.AddDays(-2.0);
		val4.SharedAccessExpiryTime = monthStart.AddDays(sasExpiryDays);
		val4.Permissions = (SharedAccessQueuePermissions)2;
		SharedAccessQueuePolicy poisonQueuePolicy = val4;
		return await CreateProvidersAsync(storagePairs, providerName, providersPerAccount, queuePolicy, blobPolicy, poisonQueuePolicy, poisonBlobPolicy, settings, requestInfo);
	}

	public async Task<IEnumerable<AzureMessageProviderConfig>> CreateProvidersForMonitorAsync(IEnumerable<AzureJobsStorageAccountPair> storagePairs, string providerName, int providersPerAccount, MessageProviderSettings settings, AzureJobsRequestInfo requestInfo, DateTime sasStartDate, int sasExpiryDays)
	{
		DateTime monthStart = new DateTime(sasStartDate.Year, sasStartDate.Month, 1, 0, 0, 0, DateTimeKind.Utc);
		SharedAccessBlobPolicy blobPolicy = new SharedAccessBlobPolicy();
		SharedAccessQueuePolicy val = new SharedAccessQueuePolicy();
		val.SharedAccessStartTime = monthStart.AddDays(-2.0);
		val.SharedAccessExpiryTime = monthStart.AddDays(sasExpiryDays);
		val.Permissions = (SharedAccessQueuePermissions)1;
		SharedAccessQueuePolicy queuePolicy = val;
		SharedAccessBlobPolicy poisonBlobPolicy = new SharedAccessBlobPolicy();
		SharedAccessQueuePolicy val2 = new SharedAccessQueuePolicy();
		val2.SharedAccessStartTime = monthStart.AddDays(-2.0);
		val2.SharedAccessExpiryTime = monthStart.AddDays(sasExpiryDays);
		val2.Permissions = (SharedAccessQueuePermissions)1;
		SharedAccessQueuePolicy poisonQueuePolicy = val2;
		return await CreateProvidersAsync(storagePairs, providerName, providersPerAccount, queuePolicy, blobPolicy, poisonQueuePolicy, poisonBlobPolicy, settings, requestInfo);
	}

	public async Task<IDictionary<AzureJobsStorageAccountPair, IEnumerable<IMessageProvider>>> CreateFullyPrivilegedProvidersAsync(IEnumerable<AzureJobsStorageAccountPair> storagePairs, string providerName, int providersPerAccount)
	{
		Dictionary<AzureJobsStorageAccountPair, IEnumerable<IMessageProvider>> messageProviders = new Dictionary<AzureJobsStorageAccountPair, IEnumerable<IMessageProvider>>();
		foreach (AzureJobsStorageAccountPair accountPair in storagePairs)
		{
			List<IMessageProvider> providers = new List<IMessageProvider>();
			_azureJobsLog.LogInformational(string.Format(CultureInfo.InvariantCulture, "[Starting Fully Privileged Prov] [StorageAccount={0}] [ProviderName={1}] [ProvidersPerAccount={2}]", new object[3]
			{
				accountPair.PrimaryAccount.Name,
				providerName,
				providersPerAccount
			}));
			IQueueProvisionHelper queueProvisionHelper = _queueProvisionHelperFactory(accountPair.PrimaryAccount);
			for (int i = 0; i < providersPerAccount; i = checked(i + 1))
			{
				string resourceName = GetResourceName(providerName, i);
				IMessageProvider messageProvider = await queueProvisionHelper.CreateMessageProviderAsync(resourceName);
				if (messageProvider != null)
				{
					providers.Add(messageProvider);
				}
			}
			messageProviders.Add(accountPair, providers);
		}
		return messageProviders;
	}

	private async Task<IEnumerable<AzureMessageProviderConfig>> CreateProvidersAsync(IEnumerable<AzureJobsStorageAccountPair> storagePairs, string providerName, int providersPerAccount, SharedAccessQueuePolicy queuePolicy, SharedAccessBlobPolicy blobPolicy, SharedAccessQueuePolicy poisonQueuePolicy, SharedAccessBlobPolicy poisonBlobPolicy, MessageProviderSettings settings, AzureJobsRequestInfo requestInfo)
	{
		Stopwatch watch = Stopwatch.StartNew();
		List<Task<AzureMessageProviderConfig>> provisioningTasks = new List<Task<AzureMessageProviderConfig>>();
		foreach (AzureJobsStorageAccountPair storagePair in storagePairs)
		{
			_azureJobsLog.LogInformational(string.Format(CultureInfo.InvariantCulture, "[Starting Prov] [StorageAccount={0}] [ProviderName={1}] [ProvidersPerAccount={2}] {3}", storagePair.PrimaryAccount.Name, providerName, providersPerAccount, requestInfo));
			for (int i = 0; i < providersPerAccount; i = checked(i + 1))
			{
				string resourceName = GetResourceName(string.Join("-", "p", providerName), i);
				string resourceName2 = GetResourceName(string.Join("-", "w", providerName), i);
				provisioningTasks.Add(GetProviderConfigs(storagePair.PrimaryAccount, resourceName2, resourceName, queuePolicy, blobPolicy, poisonQueuePolicy, poisonBlobPolicy, settings));
			}
		}
		AzureMessageProviderConfig[] configs = await Task.WhenAll(provisioningTasks);
		List<AzureMessageProviderConfig> validatedConfigs = new List<AzureMessageProviderConfig>(configs.Length);
		AzureMessageProviderConfig[] array = configs;
		foreach (AzureMessageProviderConfig azureMessageProviderConfig in array)
		{
			if (azureMessageProviderConfig.ContainerUri != null && azureMessageProviderConfig.PoisonContainerUri != null && azureMessageProviderConfig.PoisonQueueUri != null && azureMessageProviderConfig.QueueUri != null)
			{
				_azureJobsLog.LogInformational(string.Format(CultureInfo.InvariantCulture, "[GAPI Provisioning Success] [QueueUri={0}] [ContainerUri={1}] [PoisonQueueUri={2}] [PoisonContainerUri={3}] {4}", azureMessageProviderConfig.QueueUri.AbsolutePath, azureMessageProviderConfig.ContainerUri.AbsolutePath, azureMessageProviderConfig.PoisonQueueUri.AbsolutePath, azureMessageProviderConfig.PoisonContainerUri.AbsolutePath, requestInfo));
				validatedConfigs.Add(azureMessageProviderConfig);
			}
		}
		watch.Stop();
		AzureJobsLog.LogInformational("[Provisioning Metric] Provisioning took {0} ms. {1}", watch.ElapsedMilliseconds, requestInfo);
		return validatedConfigs;
	}

	private async Task<AzureMessageProviderConfig> GetProviderConfigs(AzureJobsStorageAccount primaryAccount, string workResourceName, string poisonResourceName, SharedAccessQueuePolicy queuePolicy, SharedAccessBlobPolicy blobPolicy, SharedAccessQueuePolicy poisonQueuePolicy, SharedAccessBlobPolicy poisonBlobPolicy, MessageProviderSettings settings)
	{
		IQueueProvisionHelper queueProvisionHelper = _queueProvisionHelperFactory(primaryAccount);
		return new AzureMessageProviderConfig(await queueProvisionHelper.ProvisionQueueAndGenerateSasAsync(workResourceName, queuePolicy), await queueProvisionHelper.ProvisionContainerAndGenerateSasAsync(workResourceName, blobPolicy), await queueProvisionHelper.ProvisionQueueAndGenerateSasAsync(poisonResourceName, poisonQueuePolicy), await queueProvisionHelper.ProvisionContainerAndGenerateSasAsync(poisonResourceName, poisonBlobPolicy), settings);
	}

	private static string GetResourceName(string providerName, int number)
	{
		return string.Join("-", "gapi", providerName, number);
	}
}
