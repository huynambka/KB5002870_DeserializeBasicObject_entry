using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using AbsBlobStore.AzureStorage;
using AbsBlobStore.Migration;
using AbsBlobStore.SerializationElements;
using AzureJobs.Configuration;

namespace AbsBlobStore;

public class AbsHostRuntimeReadOnlyConfig : AbsConfig, IEquatable<AbsHostRuntimeReadOnlyConfig>
{
	public const string ConfigPartitionId = "7f93c8e1-9f55-4039-91d4-5d112bcb537b";

	private const string c_accountSASLocatorCacheSeparator = "_";

	public Dictionary<string, ulong> CapacityMetrics;

	private Uri _migrationDebugQueue;

	private Uri _migrationJobQueue;

	public AzureJobsConfig AzureJobsConfig;

	public GeoAndManagementInfo GeoAndManagementInfo;

	public MigrationConfig MigrationConfig;

	public AbsFastWriteQueueConfig AbsFastWriteQueueConfig;

	public IReadOnlyCollection<string> BlockedStorageAccounts;

	private AbsContainerPoolPair _storagePool;

	public RecoveryKeyConfig RecoveryKeyConfig;

	private Dictionary<string, AbsConfigBlobLocator<AbsStorageAccountPoolConfig>> _accountReadSASPools = new Dictionary<string, AbsConfigBlobLocator<AbsStorageAccountPoolConfig>>();

	private object _accountSASConfigCacheLock = new object();

	private ConcurrentDictionary<string, AbsStorageAccountPoolConfig> _accountSASConfigCache = new ConcurrentDictionary<string, AbsStorageAccountPoolConfig>();

	private object _accountReadSasCacheLock = new object();

	private ConcurrentDictionary<string, Tuple<Uri, Uri>> _accountReadSasCache = new ConcurrentDictionary<string, Tuple<Uri, Uri>>();

	private bool? _usingSecondaryKeyForCreds = null;

	private object _logObject;

	public static readonly Guid s_throwOutOfMemExInConfigReadKillSwitch = new Guid("1cde7d2b-3e8f-43e2-9507-57a71cdc31a5");

	private static readonly IdNamespace IdNamespace = new IdNamespace
	{
		{
			typeof(AbsHostRuntimeReadOnlyConfigElement),
			1
		},
		{
			typeof(BlobCapacityMetricsElement),
			3
		},
		{
			typeof(MigrationDebugQueueElement),
			4
		},
		{
			typeof(GeoAndManagementInfoElement),
			5
		},
		{
			typeof(HostContainerElement),
			6
		},
		{
			typeof(HostContainerPoolElement),
			7
		},
		{
			typeof(HostContainerPoolPairElement),
			8
		},
		{
			typeof(ProvisionedResourceCredentialsElement),
			9
		},
		{
			typeof(ProvisioningSASContainerInfoElement),
			10
		},
		{
			typeof(ProvisioningSASContainerPairElement),
			11
		},
		{
			typeof(ProvisioningResourcePoolElement),
			12
		},
		{
			typeof(MigrationProvisioningPoolElement),
			13
		},
		{
			typeof(MigrationConfigElement),
			14
		},
		{
			typeof(MigrationJobQueueElement),
			15
		},
		{
			typeof(BlockedStorageAccountElement),
			16
		},
		{
			typeof(AbsFastWriteQueueConfigElement),
			17
		},
		{
			typeof(AbsFastWriteSASQueueCredentialPairElement),
			18
		},
		{
			typeof(AbsFastWriteCredentialsElement),
			19
		},
		{
			typeof(AzureJobsConfigElement),
			20
		},
		{
			typeof(AzureJobsProviderElement),
			21
		},
		{
			typeof(RecoveryKeyConfigElement),
			22
		},
		{
			typeof(AzureJobsMessageProviderSettingsElement),
			23
		},
		{
			typeof(AbsStorageAccountPoolConfigElement),
			24
		}
	};

	public Uri MigrationDebugQueue
	{
		get
		{
			if (MigrationConfig != null && MigrationConfig.DebugQueue != null)
			{
				return MigrationConfig.DebugQueue;
			}
			return _migrationDebugQueue;
		}
		set
		{
			_migrationDebugQueue = value;
		}
	}

	public Uri MigrationJobQueue
	{
		get
		{
			if (MigrationConfig != null && MigrationConfig.JobQueue != null)
			{
				return MigrationConfig.JobQueue;
			}
			return _migrationJobQueue;
		}
		set
		{
			_migrationJobQueue = value;
		}
	}

	public AbsContainerPoolPair StoragePool
	{
		get
		{
			return _storagePool;
		}
		set
		{
			if (_storagePool != null)
			{
				BlobStore.ValidateAbsContainerPool(_storagePool.PrimaryPool);
				BlobStore.ValidateAbsContainerPool(_storagePool.DRPool);
			}
			_storagePool = value;
		}
	}

	public IEnumerable<string> AccountSASPoolNames
	{
		get
		{
			if (_accountReadSASPools != null)
			{
				return _accountReadSASPools.Keys.OrderBy((string locatorPrefix) => locatorPrefix);
			}
			return null;
		}
	}

	internal bool UsingSecondaryKeyForCreds
	{
		get
		{
			if (!_usingSecondaryKeyForCreds.HasValue)
			{
				if (StoragePool == null || StoragePool.PrimaryPool == null || StoragePool.DRPool == null || !StoragePool.PrimaryPool.Containers.Any() || !StoragePool.DRPool.Containers.Any())
				{
					_usingSecondaryKeyForCreds = false;
				}
				else
				{
					AbsContainer absContainer = StoragePool.PrimaryPool.Containers.First();
					_usingSecondaryKeyForCreds = absContainer.UsingSecondaryKeyForSas;
				}
			}
			return _usingSecondaryKeyForCreds.Value;
		}
	}

	public object LogObject => _logObject ?? (_logObject = new
	{
		GeoAndManagementInfo = ((GeoAndManagementInfo == null) ? null : GeoAndManagementInfo.LogObject),
		StoragePool = ((StoragePool == null) ? null : new
		{
			Primary = StoragePool.PrimaryPool.LogObject,
			DR = StoragePool.DRPool.LogObject
		}),
		CapacityMetrics = ((CapacityMetrics == null) ? null : CapacityMetrics.Select((KeyValuePair<string, ulong> capMat) => new
		{
			Account = capMat.Key,
			FilledSizeInBytes = capMat.Value
		}).ToList()),
		BlockedStorageAccounts = BlockedStorageAccounts,
		MigrationConfig = ((MigrationConfig == null) ? null : MigrationConfig.LogObject),
		MigrationDebugQueue = ((MigrationDebugQueue == null) ? null : MigrationDebugQueue.ForLog()),
		MigrationJobQueue = ((MigrationJobQueue == null) ? null : MigrationJobQueue.ForLog()),
		RecoveryKeyConfig = ((RecoveryKeyConfig == null) ? null : RecoveryKeyConfig.LogObject),
		IsUsingSecondaryKeyForCreds = UsingSecondaryKeyForCreds,
		AzureJobsConfig = ((AzureJobsConfig == null) ? null : AzureJobsConfig.LogObject),
		AccountReadSASPools = AccountSASPoolNames.ToList()
	});

	internal override string Partition => "7f93c8e1-9f55-4039-91d4-5d112bcb537b";

	internal Tuple<Uri, Uri> GetAccountReadSASs(string absLocatorId, int storageAccountIndex, Guid requestId)
	{
		string key = string.Join("_", absLocatorId, AbsInfo.GetAccountIndexLocator(storageAccountIndex));
		if (!_accountReadSasCache.TryGetValue(key, out var value))
		{
			lock (_accountReadSasCacheLock)
			{
				if (!_accountReadSasCache.TryGetValue(key, out value))
				{
					AbsLocator absLocator = new AbsLocator(absLocatorId);
					if (absLocator.Populated && !string.IsNullOrWhiteSpace(absLocator.StorageAccountPoolLocator1) && !string.IsNullOrWhiteSpace(absLocator.StorageAccountPoolLocator2))
					{
						Uri accountReadSAS = GetAccountReadSAS(absLocator.StorageAccountPoolLocator1, storageAccountIndex, absLocator.ContainerName1, requestId);
						Uri accountReadSAS2 = GetAccountReadSAS(absLocator.StorageAccountPoolLocator2, storageAccountIndex, absLocator.ContainerName2, requestId);
						value = new Tuple<Uri, Uri>(accountReadSAS, accountReadSAS2);
					}
					if (value != null && value.Item1 != null && value.Item2 != null)
					{
						_accountReadSasCache.TryAdd(key, value);
					}
				}
			}
		}
		return value;
	}

	private Uri GetAccountReadSAS(string storageAccountPoolLocator, int storageAccountIndex, string containerName, Guid requestId)
	{
		try
		{
			if (_accountReadSASPools.Count == 0)
			{
				throw new InvalidOperationException("No Account ReadSAS pools available");
			}
			AbsStorageAccountPoolConfig value = null;
			if (!_accountSASConfigCache.TryGetValue(storageAccountPoolLocator, out value))
			{
				lock (_accountSASConfigCacheLock)
				{
					if (!_accountSASConfigCache.TryGetValue(storageAccountPoolLocator, out value))
					{
						AbsConfigBlobLocator<AbsStorageAccountPoolConfig> value2 = null;
						_accountReadSASPools.TryGetValue(storageAccountPoolLocator, out value2);
						if (value2 == null)
						{
							throw new InvalidOperationException("No Account ReadSAS pool config locator available");
						}
						value = value2.GetConfig(requestId);
						if (value == null)
						{
							throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not get Account ReadSAS pool config using [LocatorAbsId={0}] [LocatorAbsLocatorId={1}]", new object[2] { value2.AbsId, value2.AbsLocatorId }));
						}
						_accountSASConfigCache.TryAdd(storageAccountPoolLocator, value);
					}
				}
			}
			AbsStorageAccountCredPool credPool = value.StorageAccountPool.GetCredPool(SharedAccessAccountPolicy.AccountSASBlobReadPolicy);
			if (credPool == null)
			{
				throw new InvalidOperationException("Could not get Account ReadSAS policy pool");
			}
			AbsStorageAccountCred absStorageAccountCred = credPool[storageAccountIndex];
			if (absStorageAccountCred == null)
			{
				throw new InvalidOperationException("Could not get Account ReadSAS policy creds for AccountName");
			}
			return absStorageAccountCred.GetSasUri(containerName);
		}
		catch (Exception ex)
		{
			Log.WriteTag(34436616u, Log.Tag.Config, Log.Level.Error, "Failed to get AccountReadSAS from runtime config: [StorageAccountPoolLocator={0}] [AccountIndex={1}] [ContainerName={2}] {3}", storageAccountPoolLocator, storageAccountIndex, containerName, ex);
		}
		return null;
	}

	public void UpdateAccountSASBlobReadConfigs(BlobStore configStore, IEnumerable<AbsStorageAccountPoolConfig> accountSASConfigs, Guid requestId)
	{
		new List<string>();
		foreach (AbsStorageAccountPoolConfig accountSASConfig in accountSASConfigs)
		{
			string poolLocatorPrefix = accountSASConfig.StorageAccountPool.PoolLocatorPrefix;
			AbsStorageAccountCredPool credPool = accountSASConfig.StorageAccountPool.GetCredPool(SharedAccessAccountPolicy.AccountSASBlobReadPolicy);
			if (credPool == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "[ConfigPool={0}] doesn't container credPool for AccountSASBlobReadPolicy", new object[1] { poolLocatorPrefix }), "accountSASConfigs");
			}
			AbsStorageAccountPoolConfig config = new AbsStorageAccountPoolConfig(new AbsStorageAccountPool(accountSASConfig.StorageAccountPool.GeoAndManagementInfo, new AbsStorageAccountCredPool[1] { credPool }));
			AbsConfigBlobLocator<AbsStorageAccountPoolConfig> value = AbsConfigBlobLocator<AbsStorageAccountPoolConfig>.Write(configStore, config, persistConfigReadSAS: true, compressConfig: true, requestId);
			_accountReadSASPools[poolLocatorPrefix] = value;
		}
	}

	internal static AbsHostRuntimeReadOnlyConfig GetConfig(byte[] locatorBytes, Guid requestId)
	{
		using (MemoryStream stream = new MemoryStream(locatorBytes))
		{
			try
			{
				AbsConfigBlobLocator<AbsHostRuntimeReadOnlyConfig> absConfigBlobLocator = AbsConfigBlobLocator<AbsHostRuntimeReadOnlyConfig>.Deserialize(stream);
				return absConfigBlobLocator.GetConfig(requestId);
			}
			catch (Exception ex)
			{
				Log.WriteTag(20715095u, Log.Tag.Config, Log.Level.Critical, "Failed to get AbsRuntime readonly config: {0}", ex);
				if (!HostServices.Singleton.IsKillSwitchActivated(s_throwOutOfMemExInConfigReadKillSwitch, "04/09/2018", "SNAP_Abs_BubbleUpOutOfMemoryEx") && (ex is OutOfMemoryException || (ex.InnerException != null && ex.InnerException is OutOfMemoryException)))
				{
					throw;
				}
			}
		}
		return null;
	}

	internal override void Deserialize(Guid requestId, Stream stream)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			AbsHostRuntimeReadOnlyConfigElement absHostRuntimeReadOnlyConfigElement = Serialization.ReadElement<AbsHostRuntimeReadOnlyConfigElement>(stream, 0uL);
			Dictionary<string, ulong> dictionary = new Dictionary<string, ulong>();
			Uri migrationDebugQueue = null;
			Uri migrationJobQueue = null;
			GeoAndManagementInfo geoAndManagementInfo = null;
			MigrationConfig migrationConfig = null;
			AzureJobsConfig azureJobsConfig = null;
			AbsFastWriteQueueConfig absFastWriteQueueConfig = null;
			List<string> list = new List<string>();
			RecoveryKeyConfig recoveryKeyConfig = null;
			Dictionary<string, AbsConfigBlobLocator<AbsStorageAccountPoolConfig>> dictionary2 = new Dictionary<string, AbsConfigBlobLocator<AbsStorageAccountPoolConfig>>();
			foreach (SerializationElement child in absHostRuntimeReadOnlyConfigElement.Children)
			{
				if (child is HostContainerPoolPairElement storagePoolElement)
				{
					StoragePool = Deserialize(storagePoolElement);
				}
				if (child is BlobCapacityMetricsElement blobCapacityMetricsElement)
				{
					dictionary.Add(blobCapacityMetricsElement.Host, blobCapacityMetricsElement.Capacity);
				}
				else if (child is MigrationDebugQueueElement migrationDebugQueueElement)
				{
					if (!string.IsNullOrWhiteSpace(migrationDebugQueueElement.SasUri))
					{
						migrationDebugQueue = new Uri(migrationDebugQueueElement.SasUri);
					}
				}
				else if (child is MigrationJobQueueElement migrationJobQueueElement)
				{
					if (!string.IsNullOrWhiteSpace(migrationJobQueueElement.SasUri))
					{
						migrationJobQueue = new Uri(migrationJobQueueElement.SasUri);
					}
				}
				else if (child is GeoAndManagementInfoElement geoAndManagementInfoElement)
				{
					GeoAndManagementInfo geoAndManagementInfo2 = new GeoAndManagementInfo();
					geoAndManagementInfo2.GeoRegion = geoAndManagementInfoElement.GeoRegion;
					geoAndManagementInfo2.ServiceType = (AbsServiceType)geoAndManagementInfoElement.ServiceType;
					geoAndManagementInfo = geoAndManagementInfo2;
				}
				else if (child is MigrationConfigElement migrationConfigElement)
				{
					migrationConfig = DeserializeMigrationConfig(migrationConfigElement);
				}
				else if (child is AzureJobsConfigElement element)
				{
					azureJobsConfig = AzureJobsConfig.Deserialize(element);
				}
				else if (child is AbsFastWriteQueueConfigElement absFastWriteQueueConfigElement)
				{
					absFastWriteQueueConfig = DeserializeAbsQueueConfig(absFastWriteQueueConfigElement);
				}
				else if (child is BlockedStorageAccountElement blockedStorageAccountElement)
				{
					list.Add(blockedStorageAccountElement.Name);
				}
				else if (child is RecoveryKeyConfigElement recoveryKeyConfigElement)
				{
					recoveryKeyConfig = new RecoveryKeyConfig(recoveryKeyConfigElement.KeyId, recoveryKeyConfigElement.RecoveryKey);
				}
				else if (child is AbsStorageAccountPoolConfigElement absStorageAccountPoolConfigElement)
				{
					AbsConfigBlobLocator<AbsStorageAccountPoolConfig> value = AbsConfigBlobLocator<AbsStorageAccountPoolConfig>.Deserialize(absStorageAccountPoolConfigElement.ConfigLocatorBytes);
					dictionary2.Add(absStorageAccountPoolConfigElement.PoolLocatorPrefix, value);
				}
			}
			CapacityMetrics = dictionary;
			_migrationDebugQueue = migrationDebugQueue;
			_migrationJobQueue = migrationJobQueue;
			GeoAndManagementInfo = geoAndManagementInfo;
			MigrationConfig = migrationConfig;
			AzureJobsConfig = azureJobsConfig;
			AbsFastWriteQueueConfig = absFastWriteQueueConfig;
			BlockedStorageAccounts = list;
			RecoveryKeyConfig = recoveryKeyConfig;
			_accountReadSASPools = dictionary2;
		}
	}

	private AbsContainerPoolPair Deserialize(HostContainerPoolPairElement storagePoolElement)
	{
		AbsContainerPool primaryPool = null;
		AbsContainerPool drPool = null;
		foreach (SerializationElement child in storagePoolElement.Children)
		{
			HostContainerPoolElement hostContainerPoolElement = child as HostContainerPoolElement;
			IList<AbsContainer> containers = Deserialize(hostContainerPoolElement);
			GeoAndManagementInfo geoAndManagementInfo = new GeoAndManagementInfo();
			geoAndManagementInfo.GeoRegion = hostContainerPoolElement.GeoRegion;
			geoAndManagementInfo.ServiceType = (AbsServiceType)hostContainerPoolElement.ServiceType;
			GeoAndManagementInfo geoAndManagementInfo2 = geoAndManagementInfo;
			AbsContainerPool absContainerPool = new AbsContainerPool(geoAndManagementInfo2, containers);
			if (Convert.ToBoolean(hostContainerPoolElement.IsPrimaryPool))
			{
				primaryPool = absContainerPool;
			}
			else
			{
				drPool = absContainerPool;
			}
		}
		return new AbsContainerPoolPair(primaryPool, drPool);
	}

	private IList<AbsContainer> Deserialize(HostContainerPoolElement containerPoolElement)
	{
		List<AbsContainer> list = new List<AbsContainer>();
		foreach (SerializationElement child in containerPoolElement.Children)
		{
			HostContainerElement hostContainerElement = child as HostContainerElement;
			AbsContainer item = new AbsContainer(new Uri(hostContainerElement.Uri), hostContainerElement.PrimaryReadCred, hostContainerElement.SecondaryReadCred, hostContainerElement.PrimaryWriteCred, hostContainerElement.SecondaryWriteCred);
			list.Add(item);
		}
		return list;
	}

	internal override Stream Serialize()
	{
		using (new PushIdNamespace(IdNamespace))
		{
			MemoryStream memoryStream = new MemoryStream();
			SerializationWriter serializationWriter = new SerializationWriter(memoryStream);
			AbsHostRuntimeReadOnlyConfigElement element = new AbsHostRuntimeReadOnlyConfigElement();
			serializationWriter.WriteStart(element);
			if (StoragePool != null)
			{
				HostContainerPoolPairElement element2 = new HostContainerPoolPairElement();
				serializationWriter.WriteStart(element2);
				SerializeHostContainerPool(serializationWriter, StoragePool.PrimaryPool, isPrimary: true);
				SerializeHostContainerPool(serializationWriter, StoragePool.DRPool, isPrimary: false);
				serializationWriter.WriteEnd(element2);
			}
			if (CapacityMetrics != null)
			{
				foreach (KeyValuePair<string, ulong> capacityMetric in CapacityMetrics)
				{
					BlobCapacityMetricsElement blobCapacityMetricsElement = new BlobCapacityMetricsElement();
					blobCapacityMetricsElement.Host = capacityMetric.Key;
					blobCapacityMetricsElement.Capacity = capacityMetric.Value;
					BlobCapacityMetricsElement element3 = blobCapacityMetricsElement;
					serializationWriter.Write(element3);
				}
			}
			if (MigrationDebugQueue != null)
			{
				MigrationDebugQueueElement migrationDebugQueueElement = new MigrationDebugQueueElement();
				migrationDebugQueueElement.SasUri = MigrationDebugQueue.AbsoluteUri;
				MigrationDebugQueueElement element4 = migrationDebugQueueElement;
				serializationWriter.Write(element4);
			}
			if (MigrationJobQueue != null)
			{
				MigrationJobQueueElement migrationJobQueueElement = new MigrationJobQueueElement();
				migrationJobQueueElement.SasUri = MigrationJobQueue.AbsoluteUri;
				MigrationJobQueueElement element5 = migrationJobQueueElement;
				serializationWriter.Write(element5);
			}
			GeoAndManagementInfoElement geoAndManagementInfoElement = new GeoAndManagementInfoElement();
			geoAndManagementInfoElement.GeoRegion = GeoAndManagementInfo.GeoRegion;
			geoAndManagementInfoElement.ServiceType = (uint)GeoAndManagementInfo.ServiceType;
			GeoAndManagementInfoElement element6 = geoAndManagementInfoElement;
			serializationWriter.Write(element6);
			if (MigrationConfig != null)
			{
				SerializeMigrationConfig(serializationWriter, MigrationConfig);
			}
			if (AzureJobsConfig != null)
			{
				AzureJobsConfig.Serialize(serializationWriter);
			}
			if (AbsFastWriteQueueConfig != null)
			{
				SerializeAbsFastWriteQueueConfig(serializationWriter, AbsFastWriteQueueConfig);
			}
			if (BlockedStorageAccounts != null)
			{
				foreach (string blockedStorageAccount in BlockedStorageAccounts)
				{
					BlockedStorageAccountElement blockedStorageAccountElement = new BlockedStorageAccountElement();
					blockedStorageAccountElement.Name = blockedStorageAccount;
					BlockedStorageAccountElement element7 = blockedStorageAccountElement;
					serializationWriter.Write(element7);
				}
			}
			if (RecoveryKeyConfig != null)
			{
				SerializeRecoverKeyConfig(serializationWriter, RecoveryKeyConfig);
			}
			if (_accountReadSASPools != null && _accountReadSASPools.Count != 0)
			{
				foreach (KeyValuePair<string, AbsConfigBlobLocator<AbsStorageAccountPoolConfig>> accountReadSASPool in _accountReadSASPools)
				{
					AbsStorageAccountPoolConfigElement absStorageAccountPoolConfigElement = new AbsStorageAccountPoolConfigElement();
					absStorageAccountPoolConfigElement.PoolLocatorPrefix = accountReadSASPool.Key;
					absStorageAccountPoolConfigElement.ConfigLocatorBytes = accountReadSASPool.Value.SerializeToByteArray();
					AbsStorageAccountPoolConfigElement element8 = absStorageAccountPoolConfigElement;
					serializationWriter.Write(element8);
				}
			}
			serializationWriter.WriteEnd(element);
			serializationWriter.Flush();
			memoryStream.Seek(0L, SeekOrigin.Begin);
			return memoryStream;
		}
	}

	private static void SerializeRecoverKeyConfig(SerializationWriter writer, RecoveryKeyConfig recoveryKeyConfig)
	{
		RecoveryKeyConfigElement recoveryKeyConfigElement = new RecoveryKeyConfigElement();
		recoveryKeyConfigElement.KeyId = recoveryKeyConfig.KeyId;
		recoveryKeyConfigElement.RecoveryKey = recoveryKeyConfig.RecoveryKey;
		RecoveryKeyConfigElement element = recoveryKeyConfigElement;
		writer.Write(element);
	}

	private static void SerializeHostContainerPool(SerializationWriter writer, AbsContainerPool containerPool, bool isPrimary)
	{
		HostContainerPoolElement hostContainerPoolElement = new HostContainerPoolElement();
		hostContainerPoolElement.IsPrimaryPool = Convert.ToUInt32(isPrimary);
		hostContainerPoolElement.GeoRegion = containerPool.GeoAndManagementInfo.GeoRegion;
		hostContainerPoolElement.ServiceType = (uint)containerPool.GeoAndManagementInfo.ServiceType;
		HostContainerPoolElement element = hostContainerPoolElement;
		writer.WriteStart(element);
		foreach (AbsContainer container in containerPool.Containers)
		{
			HostContainerElement hostContainerElement = new HostContainerElement();
			hostContainerElement.Uri = container.Uri.AbsoluteUri;
			hostContainerElement.PrimaryReadCred = container.PrimaryReadCred;
			hostContainerElement.SecondaryReadCred = container.SecondaryReadCred;
			hostContainerElement.PrimaryWriteCred = container.PrimaryWriteCred;
			hostContainerElement.SecondaryWriteCred = container.SecondaryWriteCred;
			HostContainerElement element2 = hostContainerElement;
			writer.Write(element2);
		}
		writer.WriteEnd(element);
	}

	private static void SerializeMigrationConfig(SerializationWriter writer, MigrationConfig migrationConfig)
	{
		MigrationConfigElement migrationConfigElement = new MigrationConfigElement();
		checked
		{
			migrationConfigElement.ContainerSASBlobsToUsePerDay = (uint)migrationConfig.ContainerSASBlobsToUsePerDay;
			migrationConfigElement.QueueSASBlobsToUsePerDay = (uint)migrationConfig.QueueSASBlobsToUsePerDay;
			MigrationConfigElement element = migrationConfigElement;
			writer.WriteStart(element);
			foreach (MigrationProvisioningPool value in migrationConfig.ProvisioningPools.Values)
			{
				SerializeMigrationProvisioningPool(writer, value);
			}
			if (migrationConfig.DebugQueue != null)
			{
				MigrationDebugQueueElement migrationDebugQueueElement = new MigrationDebugQueueElement();
				migrationDebugQueueElement.SasUri = migrationConfig.DebugQueue.AbsoluteUri;
				MigrationDebugQueueElement element2 = migrationDebugQueueElement;
				writer.Write(element2);
			}
			if (migrationConfig.JobQueue != null)
			{
				MigrationJobQueueElement migrationJobQueueElement = new MigrationJobQueueElement();
				migrationJobQueueElement.SasUri = migrationConfig.JobQueue.AbsoluteUri;
				MigrationJobQueueElement element3 = migrationJobQueueElement;
				writer.Write(element3);
			}
			if (migrationConfig.CapacityMetrics != null)
			{
				foreach (KeyValuePair<string, ulong> capacityMetric in migrationConfig.CapacityMetrics)
				{
					BlobCapacityMetricsElement blobCapacityMetricsElement = new BlobCapacityMetricsElement();
					blobCapacityMetricsElement.Host = capacityMetric.Key;
					blobCapacityMetricsElement.Capacity = capacityMetric.Value;
					BlobCapacityMetricsElement element4 = blobCapacityMetricsElement;
					writer.Write(element4);
				}
			}
			writer.WriteEnd(element);
		}
	}

	private static void SerializeAbsFastWriteQueueConfig(SerializationWriter writer, AbsFastWriteQueueConfig absFastWriteQueueConfig)
	{
		AbsFastWriteQueueConfigElement absFastWriteQueueConfigElement = new AbsFastWriteQueueConfigElement();
		checked
		{
			absFastWriteQueueConfigElement.MaxQueueSize = (uint)absFastWriteQueueConfig.MaxQueueSize;
			absFastWriteQueueConfigElement.QueueQueryIntervalInSeconds = (uint)absFastWriteQueueConfig.QueueQueryInterval.TotalSeconds;
			AbsFastWriteQueueConfigElement element = absFastWriteQueueConfigElement;
			writer.WriteStart(element);
			foreach (AbsFastWriteSasQueueCredentialPair fastWritePutQueueMessageCredentialsPair in absFastWriteQueueConfig.FastWritePutQueueMessageCredentialsPairs)
			{
				SerializeAbsFastWriteSASQueuePair(writer, fastWritePutQueueMessageCredentialsPair, isReadOnly: false);
			}
			foreach (AbsFastWriteSasQueueCredentialPair fastWriteGetQueueMessageCredentialsPair in absFastWriteQueueConfig.FastWriteGetQueueMessageCredentialsPairs)
			{
				SerializeAbsFastWriteSASQueuePair(writer, fastWriteGetQueueMessageCredentialsPair, isReadOnly: true);
			}
			writer.WriteEnd(element);
		}
	}

	private static MigrationConfig DeserializeMigrationConfig(MigrationConfigElement migrationConfigElement)
	{
		checked
		{
			int containerSASBlobsToUsePerDay = (int)migrationConfigElement.ContainerSASBlobsToUsePerDay;
			int queueSASBlobsToUsePerDay = (int)migrationConfigElement.QueueSASBlobsToUsePerDay;
			Dictionary<string, MigrationProvisioningPool> dictionary = new Dictionary<string, MigrationProvisioningPool>();
			Uri migrationDebugQueue = null;
			Uri migrationJobQueue = null;
			Dictionary<string, ulong> dictionary2 = new Dictionary<string, ulong>();
			foreach (SerializationElement child in migrationConfigElement.Children)
			{
				if (child is MigrationProvisioningPoolElement poolElement)
				{
					MigrationProvisioningPool migrationProvisioningPool = DeserializeMigrationProvisioningPool(poolElement);
					dictionary[migrationProvisioningPool.Id] = migrationProvisioningPool;
				}
				else if (child is MigrationDebugQueueElement migrationDebugQueueElement)
				{
					migrationDebugQueue = new Uri(migrationDebugQueueElement.SasUri);
				}
				else if (child is MigrationJobQueueElement migrationJobQueueElement)
				{
					migrationJobQueue = new Uri(migrationJobQueueElement.SasUri);
				}
				else if (child is BlobCapacityMetricsElement blobCapacityMetricsElement)
				{
					dictionary2.Add(blobCapacityMetricsElement.Host, blobCapacityMetricsElement.Capacity);
				}
			}
			return new MigrationConfig(containerSASBlobsToUsePerDay, queueSASBlobsToUsePerDay, dictionary, migrationDebugQueue, migrationJobQueue, dictionary2);
		}
	}

	private static AbsFastWriteQueueConfig DeserializeAbsQueueConfig(AbsFastWriteQueueConfigElement absFastWriteQueueConfigElement)
	{
		List<AbsFastWriteSasQueueCredentialPair> list = new List<AbsFastWriteSasQueueCredentialPair>();
		List<AbsFastWriteSasQueueCredentialPair> list2 = new List<AbsFastWriteSasQueueCredentialPair>();
		int maxQueueSize = checked((int)absFastWriteQueueConfigElement.MaxQueueSize);
		TimeSpan queueQueryInterval = TimeSpan.FromSeconds(absFastWriteQueueConfigElement.QueueQueryIntervalInSeconds);
		foreach (SerializationElement child in absFastWriteQueueConfigElement.Children)
		{
			if (!(child is AbsFastWriteCredentialsElement absFastWriteCredentialsElement))
			{
				continue;
			}
			AbsFastWriteSasQueueCredentialPair item = new AbsFastWriteSasQueueCredentialPair();
			foreach (SerializationElement child2 in child.Children)
			{
				if (child2 is AbsFastWriteSASQueueCredentialPairElement absFastWriteSASQueueCredentialPairElement)
				{
					AbsFastWriteSasQueueCredentialPair absFastWriteSasQueueCredentialPair = new AbsFastWriteSasQueueCredentialPair();
					absFastWriteSasQueueCredentialPair.PrimarySASUri = new Uri(absFastWriteSASQueueCredentialPairElement.Primary);
					absFastWriteSasQueueCredentialPair.SecondarySASUri = new Uri(absFastWriteSASQueueCredentialPairElement.Secondary);
					item = absFastWriteSasQueueCredentialPair;
				}
			}
			if (absFastWriteCredentialsElement.IsReadOnly == 1)
			{
				list2.Add(item);
			}
			else
			{
				list.Add(item);
			}
		}
		return new AbsFastWriteQueueConfig(maxQueueSize, queueQueryInterval, list, list2);
	}

	private static void SerializeMigrationProvisioningPool(SerializationWriter writer, MigrationProvisioningPool pool)
	{
		MigrationProvisioningPoolElement migrationProvisioningPoolElement = new MigrationProvisioningPoolElement();
		migrationProvisioningPoolElement.Id = pool.Id;
		MigrationProvisioningPoolElement element = migrationProvisioningPoolElement;
		writer.WriteStart(element);
		foreach (ProvisioningResourcePool value in pool.ResourcePools.Values)
		{
			SerializeProvisioningResourcePool(writer, value);
		}
		writer.WriteEnd(element);
	}

	private static void SerializeAbsFastWriteSASQueuePair(SerializationWriter writer, AbsFastWriteSasQueueCredentialPair credentialPair, bool isReadOnly)
	{
		AbsFastWriteCredentialsElement absFastWriteCredentialsElement = new AbsFastWriteCredentialsElement();
		absFastWriteCredentialsElement.IsReadOnly = (isReadOnly ? 1u : 0u);
		writer.WriteStart(absFastWriteCredentialsElement);
		AbsFastWriteSASQueueCredentialPairElement absFastWriteSASQueueCredentialPairElement = new AbsFastWriteSASQueueCredentialPairElement();
		absFastWriteSASQueueCredentialPairElement.Primary = credentialPair.PrimarySASUri.AbsoluteUri;
		absFastWriteSASQueueCredentialPairElement.Secondary = credentialPair.SecondarySASUri.AbsoluteUri;
		AbsFastWriteSASQueueCredentialPairElement element = absFastWriteSASQueueCredentialPairElement;
		writer.Write(element);
		writer.WriteEnd(absFastWriteCredentialsElement);
	}

	private static MigrationProvisioningPool DeserializeMigrationProvisioningPool(MigrationProvisioningPoolElement poolElement)
	{
		MigrationProvisioningPool migrationProvisioningPool = new MigrationProvisioningPool();
		migrationProvisioningPool.Id = poolElement.Id;
		migrationProvisioningPool.ResourcePools = new Dictionary<ProvisionedResourceType, ProvisioningResourcePool>();
		MigrationProvisioningPool migrationProvisioningPool2 = migrationProvisioningPool;
		foreach (SerializationElement child in poolElement.Children)
		{
			ProvisioningResourcePool provisioningResourcePool = DeserializeProvisioningResourcePool(child as ProvisioningResourcePoolElement);
			migrationProvisioningPool2.ResourcePools[provisioningResourcePool.ResourceType] = provisioningResourcePool;
		}
		return migrationProvisioningPool2;
	}

	private static void SerializeProvisioningResourcePool(SerializationWriter writer, ProvisioningResourcePool resourcePool)
	{
		ProvisioningResourcePoolElement provisioningResourcePoolElement = new ProvisioningResourcePoolElement();
		provisioningResourcePoolElement.ProvisionedResourceType = checked((uint)resourcePool.ResourceType);
		ProvisioningResourcePoolElement element = provisioningResourcePoolElement;
		writer.WriteStart(element);
		foreach (ProvisioningSASContainerPair containerPair in resourcePool.ContainerPairs)
		{
			SerializeProvisioningSASContainerPair(writer, containerPair);
		}
		writer.WriteEnd(element);
	}

	private static ProvisioningResourcePool DeserializeProvisioningResourcePool(ProvisioningResourcePoolElement resourcePoolElement)
	{
		List<ProvisioningSASContainerPair> list = new List<ProvisioningSASContainerPair>();
		foreach (SerializationElement child in resourcePoolElement.Children)
		{
			list.Add(DeserializeProvisioningSASContainerPair(child as ProvisioningSASContainerPairElement));
		}
		return new ProvisioningResourcePool((ProvisionedResourceType)checked((int)resourcePoolElement.ProvisionedResourceType), list);
	}

	private static void SerializeProvisioningSASContainerPair(SerializationWriter writer, ProvisioningSASContainerPair containerPair)
	{
		ProvisioningSASContainerPairElement element = new ProvisioningSASContainerPairElement();
		writer.WriteStart(element);
		SerializeProvisioningSASContainer(writer, containerPair.Primary, isPrimaryPool: true);
		SerializeProvisioningSASContainer(writer, containerPair.DR, isPrimaryPool: false);
		writer.WriteEnd(element);
	}

	private static ProvisioningSASContainerPair DeserializeProvisioningSASContainerPair(ProvisioningSASContainerPairElement containerPairElement)
	{
		ProvisioningSASContainerPair provisioningSASContainerPair = new ProvisioningSASContainerPair();
		foreach (SerializationElement child in containerPairElement.Children)
		{
			ProvisioningSASContainerInfoElement provisioningSASContainerInfoElement = child as ProvisioningSASContainerInfoElement;
			ProvisioningSASContainerInfo provisioningSASContainerInfo = DeserializeProvisioningSASContainer(provisioningSASContainerInfoElement);
			if (Convert.ToBoolean(provisioningSASContainerInfoElement.IsPrimaryPool))
			{
				provisioningSASContainerPair.Primary = provisioningSASContainerInfo;
			}
			else
			{
				provisioningSASContainerPair.DR = provisioningSASContainerInfo;
			}
		}
		return provisioningSASContainerPair;
	}

	private static void SerializeProvisioningSASContainer(SerializationWriter writer, ProvisioningSASContainerInfo container, bool isPrimaryPool)
	{
		ProvisioningSASContainerInfoElement provisioningSASContainerInfoElement = new ProvisioningSASContainerInfoElement();
		provisioningSASContainerInfoElement.IsPrimaryPool = (isPrimaryPool ? 1u : 0u);
		ProvisioningSASContainerInfoElement element = provisioningSASContainerInfoElement;
		writer.WriteStart(element);
		foreach (KeyValuePair<ProvisionedPermissionType, Uri> credential in container.Credentials)
		{
			writer.Write(new ProvisionedResourceCredentialsElement
			{
				ProvisionedPermissionType = checked((uint)credential.Key),
				Credential = credential.Value.AbsoluteUri
			});
		}
		writer.WriteEnd(element);
	}

	private static ProvisioningSASContainerInfo DeserializeProvisioningSASContainer(ProvisioningSASContainerInfoElement containerElement)
	{
		Dictionary<ProvisionedPermissionType, Uri> dictionary = new Dictionary<ProvisionedPermissionType, Uri>();
		foreach (SerializationElement child in containerElement.Children)
		{
			ProvisionedResourceCredentialsElement provisionedResourceCredentialsElement = child as ProvisionedResourceCredentialsElement;
			dictionary[(ProvisionedPermissionType)checked((int)provisionedResourceCredentialsElement.ProvisionedPermissionType)] = new Uri(provisionedResourceCredentialsElement.Credential);
		}
		return new ProvisioningSASContainerInfo(dictionary);
	}

	public bool Equals(AbsHostRuntimeReadOnlyConfig other)
	{
		if (other != null && ((StoragePool == null && other.StoragePool == null) || (StoragePool.PrimaryPool.Equals(other.StoragePool.PrimaryPool) && StoragePool.DRPool.Equals(other.StoragePool.DRPool))) && ((CapacityMetrics == null && other.CapacityMetrics == null) || CapacityMetrics.SequenceEqual(other.CapacityMetrics)) && GeoAndManagementInfo.Equals(other.GeoAndManagementInfo) && ((MigrationConfig == null && other.MigrationConfig == null) || MigrationConfig.Equals(other.MigrationConfig)) && MigrationDebugQueue == other.MigrationDebugQueue && MigrationJobQueue == other.MigrationJobQueue && ((AzureJobsConfig == null && other.AzureJobsConfig == null) || AzureJobsConfig.Equals(other.AzureJobsConfig)) && ((_accountReadSASPools == null && other._accountReadSASPools == null) || _accountReadSASPools.All((KeyValuePair<string, AbsConfigBlobLocator<AbsStorageAccountPoolConfig>> kp) => kp.Value.Equals(other._accountReadSASPools[kp.Key]))))
		{
			if (RecoveryKeyConfig != null || other.RecoveryKeyConfig != null)
			{
				return RecoveryKeyConfig.Equals(other.RecoveryKeyConfig);
			}
			return true;
		}
		return false;
	}
}
