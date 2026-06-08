using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using AbsBlobStore.AzureStorage;
using Microsoft.Azure.Storage;
using Microsoft.Azure.Storage.Auth;
using Microsoft.Azure.Storage.Blob;
using Microsoft.Azure.Storage.Queue;
using Microsoft.Azure.Storage.Queue.Protocol;

namespace AbsBlobStore.Migration;

public class SasProvisioning
{
	private const int c_sasStartDaysBuffer = 2;

	private const int c_metaSasExpiryDays = 42;

	internal const string QueuePolicyId = "Fq1";

	private readonly int _primaryFarmSubId;

	private readonly int _drFarmSubId;

	private readonly IList<StorageAccountPair> _accounts;

	private readonly IList<MigrationStorageAccountInfo> _primaryAccounts;

	private static readonly JavaScriptSerializer _serializer = new JavaScriptSerializer();

	public static readonly Regex MigrationStorageAccountNamePattern = new Regex("spo[a-z0-9]{3}[a-z0-9]{3}m[\\d]{3}[a-z0-9]+");

	public SasProvisioning(IList<StorageAccountPair> accounts, int primaryFarmSubId, int drFarmSubId)
	{
		if (primaryFarmSubId <= 0)
		{
			throw new ArgumentOutOfRangeException("primaryFarmSubId");
		}
		if (drFarmSubId <= 0)
		{
			throw new ArgumentOutOfRangeException("drFarmSubId");
		}
		if (accounts == null || accounts.Count == 0)
		{
			throw new ArgumentNullException("accounts");
		}
		if (accounts.Any((StorageAccountPair pair) => !MigrationStorageAccountNamePattern.IsMatch(pair.Primary.ProvAccountName)) || accounts.Any((StorageAccountPair pair) => !MigrationStorageAccountNamePattern.IsMatch(pair.Primary.SasAccountName)) || accounts.Any((StorageAccountPair pair) => !MigrationStorageAccountNamePattern.IsMatch(pair.DR.ProvAccountName)) || accounts.Any((StorageAccountPair pair) => !MigrationStorageAccountNamePattern.IsMatch(pair.DR.SasAccountName)))
		{
			throw new ArgumentException("Storage accounts are not for migration workload", "accounts");
		}
		_primaryFarmSubId = primaryFarmSubId;
		_drFarmSubId = drFarmSubId;
		_accounts = accounts;
		_primaryAccounts = accounts.Select((StorageAccountPair pair) => pair.Primary).ToList();
	}

	public IList<Uri> VerifySasContainers(DateTime month, int containerSASBlobsPerDay, int queueSASBlobsPerDay, int maxMissingBlobCount)
	{
		ref DateTime reference = ref month;
		reference = new DateTime(month.Year, month.Month, 1, 0, 0, 0, DateTimeKind.Utc);
		int numDays = DateTime.DaysInMonth(month.Year, month.Month);
		ConcurrentBag<Uri> missingBlobs = new ConcurrentBag<Uri>();
		Parallel.ForEach(_primaryAccounts, delegate(MigrationStorageAccountInfo account)
		{
			CloudBlobContainer sasContainer = GetSasContainer(account, ProvisionedResourceType.MigrationContainers, month, _primaryFarmSubId);
			CloudBlobContainer sasContainer2 = GetSasContainer(account, ProvisionedResourceType.JobQueue, month, _primaryFarmSubId);
			for (int i = 1; i <= numDays; i = checked(i + 1))
			{
				DateTime date = new DateTime(month.Year, month.Month, i, 0, 0, 0);
				IEnumerable<Uri> missingSASBlobUris = GetMissingSASBlobUris(sasContainer, date, containerSASBlobsPerDay);
				IEnumerable<Uri> missingSASBlobUris2 = GetMissingSASBlobUris(sasContainer2, date, queueSASBlobsPerDay);
				foreach (Uri item in missingSASBlobUris.Union(missingSASBlobUris2))
				{
					if (missingBlobs.Count < maxMissingBlobCount)
					{
						missingBlobs.Add(item);
					}
				}
			}
		});
		return missingBlobs.OrderBy((Uri uri) => uri.AbsoluteUri).ToArray();
	}

	public int GetProvisionedContainerCount(DateTime day, int maxContainerCountCutoff)
	{
		day = day.Date;
		int[] containerCounts = new int[_primaryAccounts.Count];
		Parallel.For(0, _primaryAccounts.Count, checked(delegate(int accIndex)
		{
			//IL_0061: Expected O, but got Unknown
			MigrationStorageAccountInfo migrationStorageAccountInfo = _primaryAccounts[accIndex];
			containerCounts[accIndex] = 0;
			try
			{
				string resourceDatePrefix = MigProvUtils.GetResourceDatePrefix(ProvisionResourcePrefixType.FileContainer, _primaryFarmSubId, day);
				containerCounts[accIndex] += GetAllocatedContainerCount(migrationStorageAccountInfo, resourceDatePrefix, maxContainerCountCutoff);
			}
			catch (StorageException ex)
			{
				StorageException ex2 = ex;
				Log.WriteTag(19218526u, Log.Tag.Migration, Log.Level.Error, "Could not retrieve count for containers provisioned in [ProvAccount={0}], [Day={1:g}], Error: {2}", migrationStorageAccountInfo.ProvAccountName, day, ex2);
			}
		}));
		return containerCounts.Sum();
	}

	public int GetProvisionedQueueCount(DateTime day, int maxQueueCountCutoff)
	{
		day = day.Date;
		int[] queueCounts = new int[_primaryAccounts.Count];
		Parallel.For(0, _primaryAccounts.Count, delegate(int accIndex)
		{
			//IL_0048: Expected O, but got Unknown
			MigrationStorageAccountInfo migrationStorageAccountInfo = _primaryAccounts[accIndex];
			try
			{
				string resourceDatePrefix = MigProvUtils.GetResourceDatePrefix(ProvisionResourcePrefixType.JobQueue, _primaryFarmSubId, day);
				queueCounts[accIndex] = GetAllocatedQueueCount(migrationStorageAccountInfo, resourceDatePrefix, maxQueueCountCutoff);
			}
			catch (StorageException ex)
			{
				StorageException ex2 = ex;
				Log.WriteTag(19218527u, Log.Tag.Migration, Log.Level.Error, "Could not retrieve count for queues provisioned in [ProvAccount={0}], [Day={1:g}], Error: {2}", migrationStorageAccountInfo.ProvAccountName, day, ex2);
			}
		});
		return queueCounts.Sum();
	}

	public IList<ProvisionedContainerMetrics> GetProvisionedContainerMetrics(DateTime day, ulong maxSizeCutoff, ulong maxBlobCountCutoff, int maxContainerCountCutoff)
	{
		day = day.Date;
		List<IList<ProvisionedContainerMetrics>> metrics = new List<IList<ProvisionedContainerMetrics>>();
		for (int i = 0; i < _primaryAccounts.Count; i = checked(i + 1))
		{
			metrics.Add(new List<ProvisionedContainerMetrics>());
		}
		Parallel.For(0, _primaryAccounts.Count, delegate(int accIndex)
		{
			//IL_0085: Expected O, but got Unknown
			MigrationStorageAccountInfo migrationStorageAccountInfo = _primaryAccounts[accIndex];
			try
			{
				IList<ProvisionedContainerMetrics> provisionedContainerMetrics = GetProvisionedContainerMetrics(migrationStorageAccountInfo, ProvisionResourcePrefixType.FileContainer, day, maxSizeCutoff, maxBlobCountCutoff, maxContainerCountCutoff);
				metrics[accIndex].AddRange(provisionedContainerMetrics);
				IList<ProvisionedContainerMetrics> provisionedContainerMetrics2 = GetProvisionedContainerMetrics(migrationStorageAccountInfo, ProvisionResourcePrefixType.MetadataContainer, day, maxSizeCutoff, maxBlobCountCutoff, maxContainerCountCutoff);
				metrics[accIndex].AddRange(provisionedContainerMetrics2);
			}
			catch (StorageException ex)
			{
				StorageException ex2 = ex;
				Log.WriteTag(19218528u, Log.Tag.Migration, Log.Level.Error, "Could not retrieve metrics for containers provisioned in [ProvAccount={0}], [Day={1:g}], Error: {2}", migrationStorageAccountInfo.ProvAccountName, day, ex2);
			}
		});
		return metrics.SelectMany((IList<ProvisionedContainerMetrics> m) => m).ToList();
	}

	public void CreateAndPopulateSasContainers(DateTime month, bool forceRefresh, int containerSASBlobsPerDay, int queueSASBlobsPerDay, int sasPackagesPerBlob)
	{
		month = new DateTime(month.Year, month.Month, 1, 0, 0, 0, DateTimeKind.Utc);
		CreateSasContainers(month);
		PopulateSasContainers(month, forceRefresh, containerSASBlobsPerDay, queueSASBlobsPerDay, sasPackagesPerBlob);
	}

	internal void CreateSasContainers(DateTime month)
	{
		ref DateTime reference = ref month;
		reference = new DateTime(month.Year, month.Month, 1, 0, 0, 0, DateTimeKind.Utc);
		Parallel.ForEach(_primaryAccounts, delegate(MigrationStorageAccountInfo info)
		{
			//IL_0029: Expected O, but got Unknown
			try
			{
				CreateSasContainer(info, ProvisionedResourceType.MigrationContainers, month);
				CreateSasContainer(info, ProvisionedResourceType.JobQueue, month);
			}
			catch (StorageException ex)
			{
				StorageException ex2 = ex;
				Log.WriteTag(17962051u, Log.Tag.Migration, Log.Level.Error, "Could not create SASContainers in SasAccount: {0}, month: {1}, ex: {2}", info.SasAccountName, month, ex2);
				throw;
			}
		});
	}

	internal void PopulateSasContainers(DateTime month, bool forceRefresh, int containerSASBlobsPerDay, int queueSASBlobsPerDay, int sasPackagesPerBlob)
	{
		int numDays = DateTime.DaysInMonth(month.Year, month.Month);
		Parallel.ForEach(_primaryAccounts, checked(delegate(MigrationStorageAccountInfo account)
		{
			CloudBlobContainer sasContainer = GetSasContainer(account, ProvisionedResourceType.MigrationContainers, month, _primaryFarmSubId);
			CloudBlobContainer sasContainer2 = GetSasContainer(account, ProvisionedResourceType.JobQueue, month, _primaryFarmSubId);
			for (int i = 1; i <= numDays; i++)
			{
				DateTime date = new DateTime(month.Year, month.Month, i, 0, 0, 0);
				List<Task> list = new List<Task>();
				for (int j = 0; j < containerSASBlobsPerDay; j++)
				{
					list.Add(PushSas(account, j, date, ProvisionedResourceType.MigrationContainers, sasContainer, forceRefresh, sasPackagesPerBlob));
				}
				for (int k = 0; k < queueSASBlobsPerDay; k++)
				{
					list.Add(PushSas(account, k, date, ProvisionedResourceType.JobQueue, sasContainer2, forceRefresh, sasPackagesPerBlob));
				}
				Task.WaitAll(list.ToArray());
			}
		}));
	}

	public Uri GenerateDebugQueue(DateTime monthStart, int expiryDays)
	{
		string debugQueueName = MigProvUtils.GetDebugQueueName(_primaryFarmSubId);
		return GenerateConfigQueue(debugQueueName, monthStart, expiryDays);
	}

	public Uri GenerateJobQueue(DateTime monthStart, int expiryDays)
	{
		string jobQueueName = MigProvUtils.GetJobQueueName(_primaryFarmSubId);
		return GenerateConfigQueue(jobQueueName, monthStart, expiryDays);
	}

	private Uri GenerateConfigQueue(string queueName, DateTime monthStart, int expiryDays)
	{
		//IL_0050: Expected O, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		monthStart = new DateTime(monthStart.Year, monthStart.Month, 1, 0, 0, 0, DateTimeKind.Utc);
		MigrationStorageAccountInfo migrationStorageAccountInfo = _primaryAccounts[0];
		CloudQueueClient val = QueueAccountExtensions.CreateCloudQueueClient(migrationStorageAccountInfo.SasAccount);
		CloudQueue queueReference = val.GetQueueReference(queueName);
		try
		{
			if (!queueReference.Exists((QueueRequestOptions)null, (OperationContext)null))
			{
				queueReference.Create((QueueRequestOptions)null, (OperationContext)null);
			}
		}
		catch (StorageException ex)
		{
			StorageException ex2 = ex;
			if (ex2.RequestInformation == null || ex2.RequestInformation.HttpStatusCode != 409)
			{
				throw;
			}
		}
		QueuePermissions val2 = queueReference.GetPermissions((QueueRequestOptions)null, (OperationContext)null);
		if (val2 == null)
		{
			val2 = new QueuePermissions();
		}
		if (!val2.SharedAccessPolicies.ContainsKey("Fq1"))
		{
			SharedAccessQueuePolicy val3 = new SharedAccessQueuePolicy();
			val3.Permissions = (SharedAccessQueuePermissions)15;
			SharedAccessQueuePolicy val4 = val3;
			val2.SharedAccessPolicies["Fq1"] = val4;
			queueReference.SetPermissions(val2, (QueueRequestOptions)null, (OperationContext)null);
		}
		SharedAccessQueuePolicy val5 = new SharedAccessQueuePolicy();
		val5.SharedAccessStartTime = monthStart.AddDays(-2.0);
		val5.SharedAccessExpiryTime = monthStart.AddDays(expiryDays);
		string sharedAccessSignature = queueReference.GetSharedAccessSignature(val5, "Fq1");
		return new StorageCredentials(sharedAccessSignature).TransformUri(queueReference.Uri);
	}

	public MigrationProvisioningPool GenerateMigrationProvisioningPool(DateTime month, bool verifySASPool)
	{
		month = new DateTime(month.Year, month.Month, 1, 0, 0, 0, DateTimeKind.Utc);
		MigrationProvisioningPool migrationProvisioningPool = new MigrationProvisioningPool();
		migrationProvisioningPool.Id = MigProvUtils.GetPoolId(month);
		migrationProvisioningPool.ResourcePools = new Dictionary<ProvisionedResourceType, ProvisioningResourcePool>
		{
			{
				ProvisionedResourceType.MigrationContainers,
				GenerateProvisioningResourcePool(month, ProvisionedResourceType.MigrationContainers, verifySASPool)
			},
			{
				ProvisionedResourceType.JobQueue,
				GenerateProvisioningResourcePool(month, ProvisionedResourceType.JobQueue, verifySASPool)
			}
		};
		return migrationProvisioningPool;
	}

	private ProvisioningResourcePool GenerateProvisioningResourcePool(DateTime month, ProvisionedResourceType type, bool verifySASPool)
	{
		IList<ProvisioningSASContainerPair> containerPairs = _accounts.Select((StorageAccountPair saPair) => new ProvisioningSASContainerPair
		{
			Primary = GetSASContainerInfo(month, type, saPair.Primary, _primaryFarmSubId, verifySASPool),
			DR = GetSASContainerInfo(month, type, saPair.DR, _drFarmSubId, verifySASContainer: false)
		}).ToList();
		return new ProvisioningResourcePool(type, containerPairs);
	}

	private ProvisioningSASContainerInfo GetSASContainerInfo(DateTime month, ProvisionedResourceType type, MigrationStorageAccountInfo account, int farmId, bool verifySASContainer)
	{
		//IL_0098: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		Dictionary<ProvisionedPermissionType, Uri> dictionary = new Dictionary<ProvisionedPermissionType, Uri>();
		dictionary.Add(ProvisionedPermissionType.ResourceCreation, GenerateCreationSAS(month, type, account));
		dictionary.Add(ProvisionedPermissionType.MetadataRead, GenerateMetadataReadSAS(month, type, account));
		dictionary.Add(ProvisionedPermissionType.SASRead, GenerateSASReadSAS(month, type, account, farmId));
		Dictionary<ProvisionedPermissionType, Uri> dictionary2 = dictionary;
		if (type == ProvisionedResourceType.JobQueue)
		{
			dictionary2.Add(ProvisionedPermissionType.AddReadProcessMessage, GenerateAddReadProcessMessageSAS(month, account));
		}
		if (verifySASContainer)
		{
			Uri uri = dictionary2[ProvisionedPermissionType.SASRead];
			CloudBlobContainer val = new CloudBlobContainer(uri);
			string resourceKey = MigProvUtils.GetResourceKey(month, 0);
			CloudBlockBlob blockBlobReference = val.GetBlockBlobReference(resourceKey);
			bool flag = false;
			Exception innerException = null;
			try
			{
				flag = !((CloudBlob)blockBlobReference).Exists((BlobRequestOptions)null, (OperationContext)null);
			}
			catch (StorageException ex)
			{
				StorageException ex2 = ex;
				innerException = (Exception)(object)ex2;
				flag = true;
			}
			if (flag)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Trying to get SASContainerInfo of non-existing SAS container [Container={0}]", new object[1] { uri.ForLog() }), innerException);
			}
		}
		return new ProvisioningSASContainerInfo(dictionary2);
	}

	private Uri GenerateCreationSAS(DateTimeOffset date, ProvisionedResourceType type, MigrationStorageAccountInfo account)
	{
		switch (type)
		{
		case ProvisionedResourceType.MigrationContainers:
		{
			string sharedAccessSignature2 = AccountSasHelper.GetSharedAccessSignature(account.ProvAccountName, account.GetProvAccountKey(), new SharedAccessAccountPolicy
			{
				Permissions = (SharedAccessAccountPermissions.Create | SharedAccessAccountPermissions.Write),
				Services = SharedAccessAccountServices.Blob,
				ResourceTypes = SharedAccessAccountResourceTypes.Container,
				Protocols = SharedAccessProtocol.HttpsOnly,
				SharedAccessStartTime = date.AddDays(-2.0),
				SharedAccessExpiryTime = date.AddMonths(1).AddDays(2.0)
			});
			return MigProvUtils.GetAccountSasUri(account.AzureServiceType, ProvisionedResourceType.MigrationContainers, account.ProvAccountName, sharedAccessSignature2);
		}
		case ProvisionedResourceType.JobQueue:
		{
			string sharedAccessSignature = AccountSasHelper.GetSharedAccessSignature(account.ProvAccountName, account.GetProvAccountKey(), new SharedAccessAccountPolicy
			{
				Permissions = (SharedAccessAccountPermissions.Create | SharedAccessAccountPermissions.Write),
				Services = SharedAccessAccountServices.Queue,
				ResourceTypes = SharedAccessAccountResourceTypes.Container,
				Protocols = SharedAccessProtocol.HttpsOnly,
				SharedAccessStartTime = date.AddDays(-2.0),
				SharedAccessExpiryTime = date.AddMonths(1).AddDays(2.0)
			});
			return MigProvUtils.GetAccountSasUri(account.AzureServiceType, ProvisionedResourceType.JobQueue, account.ProvAccountName, sharedAccessSignature);
		}
		default:
			throw new ArgumentOutOfRangeException("type");
		}
	}

	private Uri GenerateMetadataReadSAS(DateTimeOffset date, ProvisionedResourceType type, MigrationStorageAccountInfo account)
	{
		switch (type)
		{
		case ProvisionedResourceType.MigrationContainers:
		{
			string sharedAccessSignature2 = AccountSasHelper.GetSharedAccessSignature(account.ProvAccountName, account.GetProvAccountKey(), new SharedAccessAccountPolicy
			{
				Permissions = SharedAccessAccountPermissions.Read,
				Services = SharedAccessAccountServices.Blob,
				ResourceTypes = SharedAccessAccountResourceTypes.Container,
				Protocols = SharedAccessProtocol.HttpsOnly,
				SharedAccessStartTime = date.AddDays(-2.0),
				SharedAccessExpiryTime = date.AddDays(42.0)
			});
			return MigProvUtils.GetAccountSasUri(account.AzureServiceType, ProvisionedResourceType.MigrationContainers, account.ProvAccountName, sharedAccessSignature2);
		}
		case ProvisionedResourceType.JobQueue:
		{
			string sharedAccessSignature = AccountSasHelper.GetSharedAccessSignature(account.ProvAccountName, account.GetProvAccountKey(), new SharedAccessAccountPolicy
			{
				Permissions = SharedAccessAccountPermissions.Read,
				Services = SharedAccessAccountServices.Queue,
				ResourceTypes = SharedAccessAccountResourceTypes.Container,
				Protocols = SharedAccessProtocol.HttpsOnly,
				SharedAccessStartTime = date.AddDays(-2.0),
				SharedAccessExpiryTime = date.AddDays(42.0)
			});
			return MigProvUtils.GetAccountSasUri(account.AzureServiceType, ProvisionedResourceType.JobQueue, account.ProvAccountName, sharedAccessSignature);
		}
		default:
			throw new ArgumentOutOfRangeException("type");
		}
	}

	private Uri GenerateAddReadProcessMessageSAS(DateTime month, MigrationStorageAccountInfo account)
	{
		string sharedAccessSignature = AccountSasHelper.GetSharedAccessSignature(account.ProvAccountName, account.GetProvAccountKey(), new SharedAccessAccountPolicy
		{
			Permissions = (SharedAccessAccountPermissions.Read | SharedAccessAccountPermissions.Add | SharedAccessAccountPermissions.ProcessMessages),
			Services = SharedAccessAccountServices.Queue,
			ResourceTypes = SharedAccessAccountResourceTypes.Object,
			Protocols = SharedAccessProtocol.HttpsOnly,
			SharedAccessStartTime = month.AddDays(-2.0),
			SharedAccessExpiryTime = month.AddDays(42.0)
		});
		return MigProvUtils.GetAccountSasUri(account.AzureServiceType, ProvisionedResourceType.JobQueue, account.ProvAccountName, sharedAccessSignature);
	}

	private Uri GenerateSASReadSAS(DateTime date, ProvisionedResourceType type, MigrationStorageAccountInfo account, int farmId)
	{
		CloudBlobContainer sasContainer = GetSasContainer(account, type, date, farmId);
		string sharedAccessSignature = sasContainer.GetSharedAccessSignature((SharedAccessBlobPolicy)null, "C97A5AED-EA6B-44B0-B9A7-25AFB3006F1F");
		UriBuilder uriBuilder = new UriBuilder(sasContainer.Uri);
		uriBuilder.Query = sharedAccessSignature.TrimStart('?');
		return uriBuilder.Uri;
	}

	private string GetSerializedSasInfo(ProvisionedResourceType type, MigrationStorageAccountInfo account, DateTime date, int sasPackagesPerBlob)
	{
		checked
		{
			switch (type)
			{
			case ProvisionedResourceType.MigrationContainers:
			{
				List<ProvisionedMigrationContainersInfo> list2 = new List<ProvisionedMigrationContainersInfo>();
				for (int j = 0; j < sasPackagesPerBlob; j++)
				{
					ResourceSaSInfo dataContainer = GenerateContainerInfo(account, ProvisionResourcePrefixType.FileContainer, date);
					ResourceSaSInfo metadataContainer = GenerateContainerInfo(account, ProvisionResourcePrefixType.MetadataContainer, date);
					ProvisionedMigrationContainersInfo item2 = new ProvisionedMigrationContainersInfo(dataContainer, metadataContainer);
					list2.Add(item2);
				}
				return _serializer.Serialize(list2);
			}
			case ProvisionedResourceType.JobQueue:
			{
				List<ProvisionedMigrationQueueInfo> list = new List<ProvisionedMigrationQueueInfo>();
				for (int i = 0; i < sasPackagesPerBlob; i++)
				{
					ResourceSaSInfo jobQueue = GenerateQueueInfo(account, ProvisionResourcePrefixType.JobQueue, date);
					ProvisionedMigrationQueueInfo item = new ProvisionedMigrationQueueInfo(jobQueue);
					list.Add(item);
				}
				return _serializer.Serialize(list);
			}
			default:
				Log.WriteTag(17962053u, Log.Tag.Migration, Log.Level.Warning, "Unhandled case to GetSerializedSasInfo");
				return string.Empty;
			}
		}
	}

	private async Task PushSas(MigrationStorageAccountInfo account, int sasNumber, DateTime date, ProvisionedResourceType type, CloudBlobContainer container, bool forceRefresh, int sasPackagesPerBlob)
	{
		for (int i = 0; i < 5; i = checked(i + 1))
		{
			try
			{
				string sasKey = MigProvUtils.GetResourceKey(date, sasNumber);
				CloudBlockBlob sasBlob = container.GetBlockBlobReference(sasKey);
				string content = GetSerializedSasInfo(type, account, date, sasPackagesPerBlob);
				string sasBlobName = ((CloudBlob)sasBlob).Name.Replace('/', '|');
				if (forceRefresh)
				{
					Log.WriteTag(18625873u, Log.Tag.Migration, Log.Level.Info, "Overwriting SAS [blob={0}] in [container={1}]", sasBlobName, container.Uri.ForLog());
					await sasBlob.UploadTextAsync(content).ConfigureAwait(continueOnCapturedContext: false);
					break;
				}
				try
				{
					Log.WriteTag(18625874u, Log.Tag.Migration, Log.Level.Info, "Uploading SAS [blob={0}] in [container={1}]", sasBlobName, container.Uri.ForLog());
					await sasBlob.UploadTextAsync(content, (Encoding)null, AccessCondition.GenerateIfNoneMatchCondition("*"), (BlobRequestOptions)null, (OperationContext)null).ConfigureAwait(continueOnCapturedContext: false);
					break;
				}
				catch (StorageException ex)
				{
					StorageException e = ex;
					if (MigProvUtils.IsStorageConflictException((Exception)(object)e))
					{
						Log.WriteTag(18625875u, Log.Tag.Migration, Log.Level.Info, "SAS [blob={0}] in [container={1}] exists, skipping", sasBlobName, container.Uri.ForLog());
						break;
					}
					throw;
				}
			}
			catch (StorageException ex2)
			{
				StorageException ex3 = ex2;
				Log.WriteTag(17962054u, Log.Tag.Migration, Log.Level.Warning, "Could not write SAS [blobNumber={0}] in [container={1}], [day={2}]. Error : {3}", sasNumber, container.Uri.ForLog(), date.Day, ex3);
			}
		}
	}

	private ResourceSaSInfo GenerateContainerInfo(MigrationStorageAccountInfo account, ProvisionResourcePrefixType prefix, DateTimeOffset date)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		string text = MigProvUtils.GenerateResourceName(prefix, _primaryFarmSubId, date.UtcDateTime);
		CloudBlobContainer containerReference = BlobAccountExtensions.CreateCloudBlobClient(account.ProvAccount).GetContainerReference(text);
		SharedAccessBlobPolicy val = new SharedAccessBlobPolicy();
		val.SharedAccessStartTime = date.AddDays(-1.0);
		val.SharedAccessExpiryTime = date.AddDays(4.0);
		val.Permissions = (SharedAccessBlobPermissions)3;
		string sharedAccessSignature = containerReference.GetSharedAccessSignature(val);
		return new ResourceSaSInfo(account.ProvAccountName, text, sharedAccessSignature);
	}

	private ResourceSaSInfo GenerateQueueInfo(MigrationStorageAccountInfo account, ProvisionResourcePrefixType prefix, DateTimeOffset date)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		string text = MigProvUtils.GenerateResourceName(prefix, _primaryFarmSubId, date.UtcDateTime);
		CloudQueue queueReference = QueueAccountExtensions.CreateCloudQueueClient(account.ProvAccount).GetQueueReference(text);
		SharedAccessQueuePolicy val = new SharedAccessQueuePolicy();
		val.SharedAccessStartTime = date.AddDays(-1.0);
		val.SharedAccessExpiryTime = date.AddDays(21.0);
		val.Permissions = (SharedAccessQueuePermissions)11;
		SharedAccessQueuePolicy val2 = val;
		string sharedAccessSignature = queueReference.GetSharedAccessSignature(val2);
		return new ResourceSaSInfo(account.ProvAccountName, text, sharedAccessSignature);
	}

	public void DeleteAllocatedContainersForDate(DateTime provisioningDate, bool actuallyDeleteContainers)
	{
		DeleteAllocatedContainersForDate(provisioningDate, DateTime.UtcNow.Date, actuallyDeleteContainers);
	}

	internal void DeleteAllocatedContainersForDate(DateTime provisioningDate, DateTime deletionExecutionDate, bool actuallyDeleteContainers)
	{
		string fileContainerPrefix = MigProvUtils.GetResourceDatePrefix(ProvisionResourcePrefixType.FileContainer, _primaryFarmSubId, provisioningDate);
		string metadataContainerPrefix = MigProvUtils.GetResourceDatePrefix(ProvisionResourcePrefixType.MetadataContainer, _primaryFarmSubId, provisioningDate);
		Parallel.ForEach(_primaryAccounts, delegate(MigrationStorageAccountInfo account)
		{
			DeleteAllocatedContainers(account, fileContainerPrefix, deletionExecutionDate, actuallyDeleteContainers);
			DeleteAllocatedContainers(account, metadataContainerPrefix, deletionExecutionDate, actuallyDeleteContainers);
		});
	}

	public void DeleteAllocatedQueuesForDate(DateTime provisioningDate, bool actuallyDeleteQueues)
	{
		DeleteAllocatedQueuesForDate(provisioningDate, DateTime.UtcNow.Date, actuallyDeleteQueues);
	}

	internal void DeleteAllocatedQueuesForDate(DateTime provisioningDate, DateTime deletionExecutionDate, bool actuallyDeleteQueues)
	{
		string queuePrefix = MigProvUtils.GetResourceDatePrefix(ProvisionResourcePrefixType.JobQueue, _primaryFarmSubId, provisioningDate);
		Parallel.ForEach(_primaryAccounts, delegate(MigrationStorageAccountInfo account)
		{
			DeleteAllocatedQueues(account, queuePrefix, deletionExecutionDate, actuallyDeleteQueues);
		});
	}

	private void DeleteAllocatedContainers(MigrationStorageAccountInfo account, string containerPrefix, DateTime deletionExecutionDate, bool actuallyDeleteContainers)
	{
		//IL_01e5: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		if (string.IsNullOrWhiteSpace(containerPrefix))
		{
			throw new ArgumentException("containerPrefix can not be empty", "containerPrefix");
		}
		string resourcePrefix = MigProvUtils.GetResourcePrefix(ProvisionResourcePrefixType.FileContainer, _primaryFarmSubId);
		string resourcePrefix2 = MigProvUtils.GetResourcePrefix(ProvisionResourcePrefixType.MetadataContainer, _primaryFarmSubId);
		BlobContinuationToken val = new BlobContinuationToken();
		DateTime date = deletionExecutionDate.AddDays(-8.0).Date;
		List<Exception> list = new List<Exception>();
		do
		{
			ContainerResultSegment val2 = BlobAccountExtensions.CreateCloudBlobClient(account.ProvAccount).ListContainersSegmented(containerPrefix, val);
			val = val2.ContinuationToken;
			foreach (CloudBlobContainer result in val2.Results)
			{
				try
				{
					ProvisionResourcePrefixType resourceType;
					if (result.Name.StartsWith(resourcePrefix, StringComparison.OrdinalIgnoreCase))
					{
						resourceType = ProvisionResourcePrefixType.FileContainer;
					}
					else
					{
						if (!result.Name.StartsWith(resourcePrefix2, StringComparison.OrdinalIgnoreCase))
						{
							throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Trying to delete non-provisioned [Container={0}]", new object[1] { result.Uri.ForLog() }));
						}
						resourceType = ProvisionResourcePrefixType.MetadataContainer;
					}
					DateTime provisioningDate = MigProvUtils.GetProvisioningDate(result.Name, _primaryFarmSubId, resourceType);
					result.FetchAttributes((AccessCondition)null, (BlobRequestOptions)null, (OperationContext)null);
					DateTime dateTime = DateTime.Parse(result.Metadata["ProvisionedTimestamp"], CultureInfo.InvariantCulture);
					if (provisioningDate < date && dateTime < date)
					{
						if (actuallyDeleteContainers)
						{
							result.Delete((AccessCondition)null, (BlobRequestOptions)null, (OperationContext)null);
							Log.WriteTag(19137601u, Log.Tag.Migration, Log.Level.Info, "Deleted [Container={0}]", result.Uri.ForLog());
						}
						else
						{
							Log.WriteTag(18475012u, Log.Tag.Migration, Log.Level.Info, "Will delete [Container={0}]", result.Uri.ForLog());
						}
						continue;
					}
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Trying to delete live container [Container={0}]", new object[1] { result.Uri.ForLog() }));
				}
				catch (InvalidOperationException item)
				{
					list.Add(item);
				}
				catch (StorageException ex)
				{
					StorageException item2 = ex;
					list.Add((Exception)(object)item2);
				}
			}
		}
		while (val != null);
		if (list.Count != 0)
		{
			throw new AggregateException("Exceptions during allocated container deletion", list);
		}
	}

	private void DeleteAllocatedQueues(MigrationStorageAccountInfo account, string queuePrefix, DateTime deletionExecutionDate, bool actuallyDeleteQueues)
	{
		//IL_01be: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		if (string.IsNullOrWhiteSpace(queuePrefix))
		{
			throw new ArgumentException("queuePrefix can not be empty", "queuePrefix");
		}
		string resourcePrefix = MigProvUtils.GetResourcePrefix(ProvisionResourcePrefixType.JobQueue, _primaryFarmSubId);
		QueueContinuationToken val = new QueueContinuationToken();
		DateTime date = deletionExecutionDate.AddDays(-42.0).Date;
		List<Exception> list = new List<Exception>();
		do
		{
			QueueResultSegment val2 = QueueAccountExtensions.CreateCloudQueueClient(account.ProvAccount).ListQueuesSegmented(queuePrefix, val);
			val = val2.ContinuationToken;
			foreach (CloudQueue result in val2.Results)
			{
				try
				{
					if (result.Name.StartsWith(resourcePrefix, StringComparison.OrdinalIgnoreCase))
					{
						ProvisionResourcePrefixType resourceType = ProvisionResourcePrefixType.JobQueue;
						DateTime provisioningDate = MigProvUtils.GetProvisioningDate(result.Name, _primaryFarmSubId, resourceType);
						result.FetchAttributes((QueueRequestOptions)null, (OperationContext)null);
						DateTime dateTime = DateTime.Parse(result.Metadata["ProvisionedTimestamp"], CultureInfo.InvariantCulture);
						if (provisioningDate < date && dateTime < date)
						{
							if (actuallyDeleteQueues)
							{
								result.Delete((QueueRequestOptions)null, (OperationContext)null);
								Log.WriteTag(19137602u, Log.Tag.Migration, Log.Level.Info, "Deleted [Queue={0}]", result.Uri.ForLog());
							}
							else
							{
								Log.WriteTag(18475013u, Log.Tag.Migration, Log.Level.Info, "Will delete [Queue={0}]", result.Uri.ForLog());
							}
							continue;
						}
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Trying to delete live [Queue={0}]", new object[1] { result.Uri.ForLog() }));
					}
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Trying to delete non-provisioned [Queue={0}]", new object[1] { result.Uri.ForLog() }));
				}
				catch (InvalidOperationException item)
				{
					list.Add(item);
				}
				catch (StorageException ex)
				{
					StorageException item2 = ex;
					list.Add((Exception)(object)item2);
				}
			}
		}
		while (val != null);
		if (list.Count != 0)
		{
			throw new AggregateException("Exceptions during allocated queue deletion", list);
		}
	}

	private CloudBlobContainer GetSasContainer(MigrationStorageAccountInfo info, ProvisionedResourceType type, DateTime month, int farmId)
	{
		string sasContainerName = MigProvUtils.GetSasContainerName(type, farmId, month);
		return BlobAccountExtensions.CreateCloudBlobClient(info.SasAccount).GetContainerReference(sasContainerName);
	}

	private int GetAllocatedContainerCount(MigrationStorageAccountInfo account, string containerPrefix, int maxContainerCountCutoff)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		BlobContinuationToken val = new BlobContinuationToken();
		int num = 0;
		do
		{
			ContainerResultSegment val2 = BlobAccountExtensions.CreateCloudBlobClient(account.ProvAccount).ListContainersSegmented(containerPrefix, (ContainerListingDetails)0, (int?)maxContainerCountCutoff, val, (BlobRequestOptions)null, (OperationContext)null);
			val = val2.ContinuationToken;
			num = checked(num + val2.Results.Count());
			if (num >= maxContainerCountCutoff)
			{
				num = maxContainerCountCutoff;
				Log.WriteTag(19218529u, Log.Tag.Migration, Log.Level.Warning, "[Account={0}][ContainerPrefix={1}] is over the limits", account.ProvAccountName, containerPrefix);
				break;
			}
		}
		while (val != null);
		return num;
	}

	private int GetAllocatedQueueCount(MigrationStorageAccountInfo account, string queuePrefix, int maxQueueCountCutoff)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		QueueContinuationToken val = new QueueContinuationToken();
		int num = 0;
		do
		{
			QueueResultSegment val2 = QueueAccountExtensions.CreateCloudQueueClient(account.ProvAccount).ListQueuesSegmented(queuePrefix, (QueueListingDetails)0, (int?)maxQueueCountCutoff, val, (QueueRequestOptions)null, (OperationContext)null);
			val = val2.ContinuationToken;
			num = checked(num + val2.Results.Count());
			if (num >= maxQueueCountCutoff)
			{
				num = maxQueueCountCutoff;
				Log.WriteTag(19218530u, Log.Tag.Migration, Log.Level.Warning, "[Account={0}][QueuePrefix={1}] is over the limits", account.ProvAccountName, queuePrefix);
				break;
			}
		}
		while (val != null);
		return num;
	}

	private IList<CloudBlobContainer> GetAllocatedContainers(MigrationStorageAccountInfo account, string containerPrefix, int maxContainerCountCutoff)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		List<CloudBlobContainer> list = new List<CloudBlobContainer>();
		BlobContinuationToken val = new BlobContinuationToken();
		do
		{
			ContainerResultSegment val2 = BlobAccountExtensions.CreateCloudBlobClient(account.ProvAccount).ListContainersSegmented(containerPrefix, (ContainerListingDetails)1, (int?)maxContainerCountCutoff, val, (BlobRequestOptions)null, (OperationContext)null);
			val = val2.ContinuationToken;
			foreach (CloudBlobContainer result in val2.Results)
			{
				list.Add(result);
				if (list.Count >= maxContainerCountCutoff)
				{
					Log.WriteTag(19218531u, Log.Tag.Migration, Log.Level.Warning, "[Account={0}][ContainerPrefix={1}] is over the limits", account.ProvAccountName, containerPrefix);
					val = null;
					break;
				}
			}
		}
		while (val != null);
		return list;
	}

	internal void CreateSasContainer(MigrationStorageAccountInfo account, ProvisionedResourceType type, DateTime month)
	{
		//IL_0073: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		CloudBlobContainer sasContainer = GetSasContainer(account, type, month, _primaryFarmSubId);
		BlobContainerPermissions val = null;
		try
		{
			Log.WriteTag(18625876u, Log.Tag.Migration, Log.Level.Info, "Trying to create SAS container [{0}]", sasContainer.Uri.ForLog());
			sasContainer.Create((BlobRequestOptions)null, (OperationContext)null);
			Log.WriteTag(18625877u, Log.Tag.Migration, Log.Level.Info, "Created SAS container [{0}]", sasContainer.Uri.ForLog());
		}
		catch (StorageException ex)
		{
			StorageException e = ex;
			if (!MigProvUtils.IsStorageConflictException((Exception)(object)e))
			{
				throw;
			}
		}
		val = sasContainer.GetPermissions((AccessCondition)null, (BlobRequestOptions)null, (OperationContext)null);
		if (val == null)
		{
			val = new BlobContainerPermissions();
		}
		if (!val.SharedAccessPolicies.ContainsKey("C97A5AED-EA6B-44B0-B9A7-25AFB3006F1F"))
		{
			Log.WriteTag(18625878u, Log.Tag.Migration, Log.Level.Info, "Adding policy on SAS container [{0}]", sasContainer.Uri.ForLog());
			SharedAccessBlobPolicies sharedAccessPolicies = val.SharedAccessPolicies;
			SharedAccessBlobPolicy val2 = new SharedAccessBlobPolicy();
			val2.Permissions = (SharedAccessBlobPermissions)1;
			val2.SharedAccessStartTime = month.AddDays(-2.0);
			val2.SharedAccessExpiryTime = month.AddMonths(1).AddDays(2.0);
			sharedAccessPolicies.Add("C97A5AED-EA6B-44B0-B9A7-25AFB3006F1F", val2);
			sasContainer.SetPermissions(val, (AccessCondition)null, (BlobRequestOptions)null, (OperationContext)null);
		}
	}

	private IList<ProvisionedContainerMetrics> GetProvisionedContainerMetrics(MigrationStorageAccountInfo info, ProvisionResourcePrefixType type, DateTime day, ulong maxSizeCutoff, ulong maxBlobCountCutoff, int maxContainerCountCutoff)
	{
		ConcurrentBag<ProvisionedContainerMetrics> results = new ConcurrentBag<ProvisionedContainerMetrics>();
		string resourceDatePrefix = MigProvUtils.GetResourceDatePrefix(type, _primaryFarmSubId, day);
		IList<CloudBlobContainer> allocatedContainers = GetAllocatedContainers(info, resourceDatePrefix, maxContainerCountCutoff);
		Parallel.ForEach(allocatedContainers, checked(delegate(CloudBlobContainer container)
		{
			//IL_023f: Expected O, but got Unknown
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Expected O, but got Unknown
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				container.FetchAttributes((AccessCondition)null, (BlobRequestOptions)null, (OperationContext)null);
				DateTime provisionedTimestamp = day;
				if (container.Metadata.ContainsKey("ProvisionedTimestamp"))
				{
					provisionedTimestamp = DateTime.Parse(container.Metadata["ProvisionedTimestamp"], CultureInfo.InvariantCulture);
				}
				else
				{
					Log.WriteTag(19218560u, Log.Tag.Migration, Log.Level.Warning, "[Container={0}] is missing provisioning timestamp", container.Uri.ForLog());
				}
				Guid tenantId = Guid.Empty;
				if (container.Metadata.ContainsKey("TenantID"))
				{
					tenantId = Guid.Parse(container.Metadata["TenantID"]);
				}
				else
				{
					Log.WriteTag(19218561u, Log.Tag.Migration, Log.Level.Warning, "[Container={0}] is missing TenantId", container.Uri.ForLog());
				}
				ulong num = 0uL;
				ulong num2 = 0uL;
				BlobContinuationToken val = new BlobContinuationToken();
				do
				{
					BlobResultSegment val2 = container.ListBlobsSegmented(val);
					val = val2.ContinuationToken;
					foreach (IListBlobItem result in val2.Results)
					{
						if (!result.Uri.AbsoluteUri.Contains("96c0f515-3d72-4ffc-b4dc-6f8873828662"))
						{
							num += (ulong)((ICloudBlob)result).Properties.Length;
							num2++;
							if (num >= maxSizeCutoff)
							{
								num = maxSizeCutoff;
								Log.WriteTag(19218562u, Log.Tag.Migration, Log.Level.Warning, "[Container={0}] has more than {1} bytes", container.Uri.ForLog(), maxSizeCutoff);
								val = null;
								break;
							}
							if (num2 >= maxBlobCountCutoff)
							{
								num2 = maxBlobCountCutoff;
								Log.WriteTag(19218563u, Log.Tag.Migration, Log.Level.Warning, "[Container={0}] has more than {1} blobs", container.Uri.ForLog(), maxBlobCountCutoff);
								val = null;
								break;
							}
						}
					}
				}
				while (val != null);
				results.Add(new ProvisionedContainerMetrics
				{
					ContainerPath = container.Uri.ForLog(),
					FilledSizeInBytes = num,
					BlobCount = num2,
					ProvisionedTimestamp = provisionedTimestamp,
					TenantId = tenantId
				});
			}
			catch (StorageException ex)
			{
				StorageException ex2 = ex;
				Log.WriteTag(19218564u, Log.Tag.Migration, Log.Level.Error, "Could not get metrics for [Container={0}]. Error : {1}", container.Uri.ForLog(), ex2);
			}
		}));
		return results.ToList();
	}

	private static IEnumerable<Uri> GetMissingSASBlobUris(CloudBlobContainer container, DateTime date, int sasBlobCount)
	{
		List<Uri> list = new List<Uri>();
		for (int i = 0; i < sasBlobCount; i = checked(i + 1))
		{
			string resourceKey = MigProvUtils.GetResourceKey(date, i);
			CloudBlockBlob blockBlobReference = container.GetBlockBlobReference(resourceKey);
			if (!((CloudBlob)blockBlobReference).Exists((BlobRequestOptions)null, (OperationContext)null))
			{
				list.Add(((CloudBlob)blockBlobReference).Uri);
			}
		}
		return list;
	}
}
