using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using AbsBlobStore.SerializationElements;

namespace AbsBlobStore;

public class AbsConfigBlobLocator<T> : IEquatable<AbsConfigBlobLocator<T>> where T : AbsConfig, new()
{
	internal const int ContainerIndex = 0;

	internal string AbsId;

	internal byte[] AbsInfo;

	internal string Partition;

	internal string Type;

	private BlobStore _configStore;

	private BlobStore _alternateCredStore;

	private static readonly IdNamespace IdNamespace = new IdNamespace { 
	{
		typeof(AbsConfigBlobLocatorElement),
		1
	} };

	public string AbsLocatorId { get; private set; }

	internal Uri PrimaryReadUri { get; private set; }

	internal Uri DRReadUri { get; private set; }

	internal BlobStore ConfigStore
	{
		get
		{
			return _configStore;
		}
		set
		{
			_configStore = value;
			if (value == null)
			{
				PrimaryReadUri = null;
				DRReadUri = null;
			}
		}
	}

	internal AbsConfigBlobLocator(string partitionKey, string absId, string absLocatorId, byte[] absInfo)
		: this(partitionKey, absId, absLocatorId, absInfo, (Uri)null, (Uri)null)
	{
	}

	internal AbsConfigBlobLocator(string partitionKey, string absId, string absLocatorId, byte[] absInfo, Uri primaryReadUri, Uri drReadUri)
	{
		if (string.IsNullOrEmpty(absId))
		{
			throw new ArgumentNullException("absId");
		}
		if (absInfo == null || absInfo.Length == 0)
		{
			throw new ArgumentNullException("absInfo");
		}
		Partition = partitionKey;
		AbsId = absId;
		AbsLocatorId = absLocatorId;
		AbsInfo = absInfo;
		Type = typeof(T).FullName;
		PrimaryReadUri = primaryReadUri;
		DRReadUri = drReadUri;
		if (primaryReadUri != null && drReadUri != null)
		{
			ConfigStore = GetBlobStoreFromUris(primaryReadUri, drReadUri);
		}
	}

	private static BlobStore GetBlobStoreFromUris(Uri primaryReadUri, Uri drReadUri)
	{
		GeoAndManagementInfo geoAndManagementInfo = new GeoAndManagementInfo();
		geoAndManagementInfo.ServiceType = Utils.GetAbsServiceTypeFromUri(primaryReadUri);
		GeoAndManagementInfo geoAndManagementInfo2 = geoAndManagementInfo;
		AbsContainerPoolPair hostContainerPools = new AbsContainerPoolPair(new AbsContainerPool(geoAndManagementInfo2, new List<AbsContainer> { Utils.GetHostContainer(primaryReadUri) }), new AbsContainerPool(geoAndManagementInfo2, new List<AbsContainer> { Utils.GetHostContainer(drReadUri) }));
		return BlobStoreUtils.CreateBlobStore(hostContainerPools);
	}

	public T GetConfig(Guid requestId)
	{
		if (ConfigStore == null)
		{
			throw new InvalidOperationException("ConfigStore is null, can not load config blob");
		}
		return GetConfig(ConfigStore, requestId);
	}

	public T GetConfig(BlobStore store, Guid requestId)
	{
		if (store == null)
		{
			throw new ArgumentNullException("store");
		}
		List<BlobStore> list = new List<BlobStore>();
		list.Add(store);
		List<BlobStore> list2 = list;
		if (_alternateCredStore != null)
		{
			list2.Add(_alternateCredStore);
		}
		AbsBlobInfo absBlobInfo = null;
		foreach (BlobStore item in list2)
		{
			bool tryLoadingAltCredUsingAccountSas = !HostServices.Singleton.IsKillSwitchActivated(RequestConditions.UseAccountSASKillSwitch, "2/23/2018", "SNAP_Abs_TryUsingAccountSAS") && typeof(T) != typeof(AbsHostRuntimeReadOnlyConfig) && typeof(T) != typeof(AbsStorageAccountPoolConfig);
			RequestConditions requestConditions = new RequestConditions();
			requestConditions.UseSiteKeyData = false;
			requestConditions.TryLoadingAltCredUsingAccountSas = tryLoadingAltCredUsingAccountSas;
			RequestInfo requestInfo = new RequestInfo(requestConditions, requestId);
			using MemoryStream data = new MemoryStream();
			using MemoryStream absInfoStream = new MemoryStream(AbsInfo);
			absBlobInfo = AbsBlobInfo.ForGet(AbsId, absInfoStream, data, AbsLocatorId, null, null);
			item.GetBlobs(Partition, absBlobInfo, requestInfo);
			if (absBlobInfo.Result.ErrorCode == ErrorCodes.Nil)
			{
				T result = new T();
				result.Deserialize(requestId, absBlobInfo.Data);
				return result;
			}
		}
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not get [Type={0}] config blob from [Blob={1}] [ErrCode={2}]", new object[3]
		{
			typeof(T),
			absBlobInfo.ExtendedInfoForLog,
			absBlobInfo.Result.ErrorCode
		}), absBlobInfo.Result.Exception);
	}

	public bool Equals(AbsConfigBlobLocator<T> other)
	{
		if (AbsInfo.SequenceEqual(other.AbsInfo) && AbsId == other.AbsId)
		{
			if (!((PrimaryReadUri == null) & (DRReadUri == null)) || !(other.PrimaryReadUri == null) || !(other.DRReadUri == null))
			{
				if (PrimaryReadUri.GetLeftPart(UriPartial.Path) == other.PrimaryReadUri.GetLeftPart(UriPartial.Path))
				{
					return DRReadUri.GetLeftPart(UriPartial.Path).Equals(other.DRReadUri.GetLeftPart(UriPartial.Path));
				}
				return false;
			}
			return true;
		}
		return false;
	}

	public static AbsConfigBlobLocator<T> Write(BlobStore store, T config, Guid requestId)
	{
		return Write(store, config, persistConfigReadSAS: false, compressConfig: false, requestId);
	}

	public static AbsConfigBlobLocator<T> Write(BlobStore store, T config, bool persistConfigReadSAS, bool compressConfig, Guid requestId)
	{
		using Stream data = config.Serialize();
		AbsBlobInfo absBlobInfo = AbsBlobInfo.ForWrite(data);
		Utils.ResetStream(absBlobInfo.Data);
		CompressionInfo compressionInfo = (compressConfig ? new CompressionInfo(CompressionInfo.CompressionType.ZLib, 0u) : null);
		absBlobInfo.AbsInfo = new AbsInfo(config.Partition, 0, Rand.RandomValue<Guid>(new object[0]).ToString("D"), new DecryptionInfo(), null, compressionInfo);
		RequestConditions requestConditions = new RequestConditions();
		requestConditions.UseSiteKeyData = false;
		RequestInfo requestInfo = new RequestInfo(requestConditions, requestId);
		if (compressConfig)
		{
			requestInfo.RequestConditions.CompressionType = compressionInfo.Type.Value;
			requestInfo.RequestConditions.CompressionLevel = compressionInfo.Level.Value;
		}
		store.BlobContainerGroups[0].WriteBlobAsync(absBlobInfo.AbsInfo, absBlobInfo.Data, absBlobInfo.Result, requestInfo).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
			.GetResult();
		if (absBlobInfo.Result.ErrorCode != ErrorCodes.Nil)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not write config blob [Type={0}] to [Partition={1}]", new object[2]
			{
				typeof(T),
				config.Partition
			}), absBlobInfo.Result.Exception);
		}
		absBlobInfo.AbsLocatorId = store.GetLocatorId(absBlobInfo.AbsInfo);
		if (persistConfigReadSAS)
		{
			return new AbsConfigBlobLocator<T>(config.Partition, absBlobInfo.AbsId, absBlobInfo.AbsLocatorId, absBlobInfo.AbsInfoStream.ToArray(), store.BlobContainerGroups[0].NearContainer.GetReadSasUri(), store.BlobContainerGroups[0].FarContainer.GetReadSasUri());
		}
		return new AbsConfigBlobLocator<T>(config.Partition, absBlobInfo.AbsId, absBlobInfo.AbsLocatorId, absBlobInfo.AbsInfoStream.ToArray());
	}

	public static AbsConfigBlobLocator<T> Deserialize(byte[] locatorBytes)
	{
		return Deserialize(locatorBytes, null, null, null);
	}

	public static AbsConfigBlobLocator<T> Deserialize(byte[] locatorBytes, string absLocatorId, IList<Uri> alternateDRReadCredentials, IList<Uri> alternatePrimaryReadCredentials)
	{
		using MemoryStream stream = new MemoryStream(locatorBytes);
		AbsConfigBlobLocator<T> absConfigBlobLocator = Deserialize(stream);
		absConfigBlobLocator.AbsLocatorId = absLocatorId;
		Uri uri = null;
		Uri uri2 = null;
		if (alternateDRReadCredentials != null && alternateDRReadCredentials.Count > 0)
		{
			uri2 = alternateDRReadCredentials[0];
		}
		if (alternatePrimaryReadCredentials != null && alternatePrimaryReadCredentials.Count > 0)
		{
			uri = alternatePrimaryReadCredentials[0];
		}
		if (uri != null && uri2 != null)
		{
			absConfigBlobLocator._alternateCredStore = GetBlobStoreFromUris(uri, uri2);
		}
		else if (uri != null)
		{
			absConfigBlobLocator._alternateCredStore = GetBlobStoreFromUris(uri, uri);
		}
		else if (uri2 != null)
		{
			absConfigBlobLocator._alternateCredStore = GetBlobStoreFromUris(uri2, uri2);
		}
		return absConfigBlobLocator;
	}

	public static AbsConfigBlobLocator<T> Deserialize(Stream stream)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			AbsConfigBlobLocatorElement absConfigBlobLocatorElement = Serialization.ReadElement<AbsConfigBlobLocatorElement>(stream, 0uL);
			return new AbsConfigBlobLocator<T>(absConfigBlobLocatorElement.Partition, absConfigBlobLocatorElement.AbsId, null, absConfigBlobLocatorElement.AbsInfo, string.IsNullOrWhiteSpace(absConfigBlobLocatorElement.PrimaryReadUri) ? null : new Uri(absConfigBlobLocatorElement.PrimaryReadUri), string.IsNullOrWhiteSpace(absConfigBlobLocatorElement.DRReadUri) ? null : new Uri(absConfigBlobLocatorElement.DRReadUri));
		}
	}

	public byte[] SerializeToByteArray()
	{
		using MemoryStream memoryStream = Serialize();
		return memoryStream.ToArray();
	}

	public MemoryStream Serialize()
	{
		using (new PushIdNamespace(IdNamespace))
		{
			MemoryStream memoryStream = new MemoryStream();
			SerializationWriter serializationWriter = new SerializationWriter(memoryStream);
			AbsConfigBlobLocatorElement absConfigBlobLocatorElement = new AbsConfigBlobLocatorElement();
			absConfigBlobLocatorElement.Partition = Partition;
			absConfigBlobLocatorElement.AbsId = AbsId;
			absConfigBlobLocatorElement.AbsInfo = AbsInfo;
			absConfigBlobLocatorElement.Type = Type;
			absConfigBlobLocatorElement.PrimaryReadUri = ((PrimaryReadUri == null) ? null : PrimaryReadUri.AbsoluteUri);
			absConfigBlobLocatorElement.DRReadUri = ((DRReadUri == null) ? null : DRReadUri.AbsoluteUri);
			AbsConfigBlobLocatorElement element = absConfigBlobLocatorElement;
			serializationWriter.Write(element);
			serializationWriter.Flush();
			memoryStream.Seek(0L, SeekOrigin.Begin);
			return memoryStream;
		}
	}
}
