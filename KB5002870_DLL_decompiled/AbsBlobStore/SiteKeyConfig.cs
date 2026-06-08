using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using AbsBlobStore.SerializationElements;
using AbsBlobStore.SerializationElements.AbsCrypto;

namespace AbsBlobStore;

public class SiteKeyConfig : AbsConfig, IEquatable<SiteKeyConfig>
{
	public const string SiteKeyConfigPartition = "f33a4ad3-0462-40c0-8020-efe35fcb622c";

	internal const int MaxSiteKeyInfoCount = 10;

	private IList<SiteKeyInfo> _siteKeyInfos = new List<SiteKeyInfo>();

	private ConcurrentDictionary<string, SiteKeyInfo> _siteKeyInfoDict = new ConcurrentDictionary<string, SiteKeyInfo>();

	private ConcurrentDictionary<string, SiteKeyData> _siteKeyDataDict = new ConcurrentDictionary<string, SiteKeyData>();

	private static readonly IdNamespace IdNamespace = new IdNamespace
	{
		{
			typeof(SiteKeyConfigElement),
			1
		},
		{
			typeof(SiteKeyInfoElement),
			2
		},
		{
			typeof(AbsConfigBlobLocatorElement),
			3
		},
		{
			typeof(SiteKeyDataElement),
			4
		},
		{
			typeof(TenantKeyDataElement),
			5
		},
		{
			typeof(DecryptionInfoElement),
			6
		},
		{
			typeof(RecoveryKeyDataElement),
			7
		},
		{
			typeof(UnencryptedRecoveredTenantKeyDataElement),
			8
		},
		{
			typeof(EncryptedRecoveredTenantKeyDataElement),
			9
		}
	};

	public string SiteId { get; private set; }

	public AbsConfigBlobLocator<SiteKeyConfig> Previous { get; private set; }

	internal override string Partition => "f33a4ad3-0462-40c0-8020-efe35fcb622c/" + SiteId;

	public int SiteKeyInfoCount => _siteKeyInfos.Count;

	public IEnumerable<string> SiteKeyIDs
	{
		get
		{
			if (_siteKeyDataDict != null)
			{
				return _siteKeyDataDict.Keys;
			}
			return Enumerable.Empty<string>();
		}
	}

	public SiteKeyConfig()
	{
	}

	public SiteKeyData GetCurrentSiteKeyData(Guid requestId)
	{
		SiteKeyInfo currentSiteKeyInfo = GetCurrentSiteKeyInfo();
		return GetSiteKeyData(requestId, currentSiteKeyInfo);
	}

	public SiteKeyData GetSiteKeyData(Guid requestId, string siteKeyId)
	{
		SiteKeyInfo siteKeyInfo = GetSiteKeyInfo(siteKeyId);
		if (siteKeyInfo == null)
		{
			return null;
		}
		return GetSiteKeyData(requestId, siteKeyInfo);
	}

	internal SiteKeyConfig(Guid requestId, string siteId, SiteKeyInfo siteKeyInfo)
		: this(requestId, siteId, siteKeyInfo, null)
	{
	}

	internal SiteKeyConfig(Guid requestId, string siteId, SiteKeyInfo siteKeyInfo, AbsConfigBlobLocator<SiteKeyConfig> previous)
	{
		SiteId = siteId;
		BuildSiteKeyMappings(requestId, new List<SiteKeyInfo> { siteKeyInfo });
		Previous = previous;
	}

	internal void AddSiteKeyInfos(SiteKeyConfig oldConfig)
	{
		if (SiteId != oldConfig.SiteId)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Can't add SiteKeyInfo from [OtherSite={0}] to SiteKeyConfig for [Site={1}]", new object[2] { oldConfig.SiteId, SiteId }));
		}
		if (oldConfig.SiteKeyInfoCount >= 10)
		{
			Log.WriteTag(20026905u, Log.Tag.SiteKeyStore, Log.Level.Info, "[Site={0}] [SiteKeyInfoCount={1}] has crossed max MaxSiteKeyInfoCount. Will fetch only {2} recent entries", oldConfig.SiteId, oldConfig.SiteKeyInfoCount, 10);
		}
		foreach (SiteKeyInfo item in oldConfig._siteKeyInfos.Take(9))
		{
			SiteKeyInfo value = null;
			_siteKeyInfoDict.TryGetValue(item.SiteKeyId, out value);
			if (value != null)
			{
				if (!value.Equals(item))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not add same [SiteKeyId={0}] in SiteKeyConfig for [SiteId={1}]", new object[2] { item.SiteKeyId, SiteId }));
				}
				continue;
			}
			_siteKeyInfos.Add(item);
			if (!_siteKeyInfoDict.TryAdd(item.SiteKeyId, item))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not add same [SiteKeyId={0}] in SiteKeyConfig for [SiteId={1}] SiteKeyInfo", new object[2] { item.SiteKeyId, SiteId }));
			}
			SiteKeyData value2 = null;
			if (oldConfig._siteKeyDataDict.TryGetValue(item.SiteKeyId, out value2) && !_siteKeyDataDict.TryAdd(item.SiteKeyId, value2))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not add same [SiteKeyId={0}] in SiteKeyConfig for [SiteId={1}] SiteKeyData", new object[2] { item.SiteKeyId, SiteId }));
			}
		}
	}

	internal SiteKeyInfo GetSiteKeyInfo(string siteKeyId)
	{
		if (_siteKeyInfos.Count == 0)
		{
			throw new InvalidOperationException("No site key infos available");
		}
		SiteKeyInfo value = null;
		_siteKeyInfoDict.TryGetValue(siteKeyId, out value);
		return value;
	}

	internal SiteKeyInfo GetCurrentSiteKeyInfo()
	{
		if (_siteKeyInfos.Count == 0)
		{
			throw new InvalidOperationException("No site key infos available");
		}
		return _siteKeyInfos[0];
	}

	private SiteKeyData GetSiteKeyData(Guid requestId, SiteKeyInfo info)
	{
		if (!_siteKeyDataDict.ContainsKey(info.SiteKeyId))
		{
			_siteKeyDataDict.TryAdd(info.SiteKeyId, DecryptSiteKeyInfo(requestId, info));
		}
		return _siteKeyDataDict[info.SiteKeyId];
	}

	internal override void Deserialize(Guid requestId, Stream stream)
	{
		using (new PushIdNamespace(IdNamespace))
		{
			SiteKeyConfigElement siteKeyConfigElement = Serialization.ReadElement<SiteKeyConfigElement>(stream, 0uL);
			SiteId = siteKeyConfigElement.SiteId;
			List<SiteKeyInfo> list = new List<SiteKeyInfo>();
			foreach (SerializationElement child in siteKeyConfigElement.Children)
			{
				if (child is SiteKeyInfoElement siteKeyInfoElement)
				{
					list.Add(DeserializeSiteKeyInfo(siteKeyInfoElement));
				}
				else if (child is AbsConfigBlobLocatorElement absConfigBlobLocatorElement)
				{
					Previous = new AbsConfigBlobLocator<SiteKeyConfig>(absConfigBlobLocatorElement.Partition, absConfigBlobLocatorElement.AbsId, null, absConfigBlobLocatorElement.AbsInfo);
				}
			}
			BuildSiteKeyMappings(requestId, list);
		}
	}

	private void BuildSiteKeyMappings(Guid requestId, IList<SiteKeyInfo> siteKeyInfos)
	{
		Log.WriteTag(21803525u, Log.Tag.BlobStore, Log.Level.Info, "Building SiteKeyMappings for [SiteId={0}] [SiteKeyInfosCount={1}]", SiteId, siteKeyInfos.Count);
		_siteKeyDataDict.Clear();
		_siteKeyInfoDict.Clear();
		_siteKeyInfos.Clear();
		foreach (SiteKeyInfo siteKeyInfo in siteKeyInfos)
		{
			_siteKeyInfos.Add(siteKeyInfo);
			Log.WriteTag(21803526u, Log.Tag.BlobStore, Log.Level.Info, "Trying to decrypt SiteKeyInfo [SiteId={0}] [SiteKeyInfo={1}]", SiteId, siteKeyInfo.ForLog());
			if (!_siteKeyInfoDict.TryAdd(siteKeyInfo.SiteKeyId, siteKeyInfo))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not add same [SiteKeyId={0}] in SiteKeyConfig for [SiteId={1}] SiteKeyInfo", new object[2] { siteKeyInfo.SiteKeyId, SiteId }));
			}
			Log.WriteTag(21803527u, Log.Tag.BlobStore, Log.Level.Info, "Added SiteKeyInfo [SiteId={0}] [SiteKeyInfo={1}]", SiteId, siteKeyInfo.ForLog());
			SiteKeyData siteKeyData = null;
			try
			{
				siteKeyData = DecryptSiteKeyInfo(requestId, siteKeyInfo);
			}
			catch (Exception ex)
			{
				Log.WriteTag(24654555u, Log.Tag.BlobStore, Log.Level.Critical, "Error: {0}", ex);
				continue;
			}
			if (siteKeyData != null)
			{
				if (!_siteKeyDataDict.TryAdd(siteKeyInfo.SiteKeyId, siteKeyData))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not add same [SiteKeyId={0}] in SiteKeyConfig for [SiteId={1}] SiteKeyData", new object[2] { siteKeyInfo.SiteKeyId, SiteId }));
				}
				Log.WriteTag(24654556u, Log.Tag.BlobStore, Log.Level.Info, "Added SiteKeyData for [SiteId={0}] [SiteKeyInfo={1}]", SiteId, siteKeyInfo.ForLog());
			}
		}
	}

	internal bool HasAllIds(IEnumerable<char> requiredSiteKeyIds)
	{
		foreach (char requiredSiteKeyId in requiredSiteKeyIds)
		{
			if (!_siteKeyDataDict.ContainsKey(requiredSiteKeyId.ToString(CultureInfo.InvariantCulture)))
			{
				Log.WriteTag(20735644u, Log.Tag.BlobStore, Log.Level.Info, "[SiteKeyId={0}] is missing for [SiteId={1}]", requiredSiteKeyId, SiteId);
				return false;
			}
		}
		return true;
	}

	internal override Stream Serialize()
	{
		using (new PushIdNamespace(IdNamespace))
		{
			MemoryStream memoryStream = new MemoryStream();
			SerializationWriter serializationWriter = new SerializationWriter(memoryStream);
			SiteKeyConfigElement siteKeyConfigElement = new SiteKeyConfigElement();
			siteKeyConfigElement.SiteId = SiteId;
			SiteKeyConfigElement element = siteKeyConfigElement;
			serializationWriter.WriteStart(element);
			if (_siteKeyInfos != null)
			{
				foreach (SiteKeyInfo siteKeyInfo in _siteKeyInfos)
				{
					SerializeSiteKeyInfo(serializationWriter, siteKeyInfo);
				}
			}
			if (Previous != null)
			{
				AbsConfigBlobLocatorElement absConfigBlobLocatorElement = new AbsConfigBlobLocatorElement();
				absConfigBlobLocatorElement.Partition = Previous.Partition;
				absConfigBlobLocatorElement.AbsId = Previous.AbsId;
				absConfigBlobLocatorElement.AbsInfo = Previous.AbsInfo;
				AbsConfigBlobLocatorElement element2 = absConfigBlobLocatorElement;
				serializationWriter.Write(element2);
			}
			serializationWriter.WriteEnd(element);
			serializationWriter.Flush();
			memoryStream.Seek(0L, SeekOrigin.Begin);
			return memoryStream;
		}
	}

	internal void UpdateTenantKey(Guid requestId, TenantKeyInfo funSiteTenantKeyInfo)
	{
		if (_siteKeyInfos.Count == 0)
		{
			return;
		}
		Log.WriteTag(22614595u, Log.Tag.SiteKeyStore, Log.Level.Info, "Trying to update [SiteId={0}] with [NewTenantKey={1}]", SiteId, funSiteTenantKeyInfo.ForLog());
		TenantKeyInfo tenantKeyInfo = _siteKeyInfos.First().TenantKeyInfo;
		RecoveredTenantKeyInfo recoveredTenantKeyInfo = funSiteTenantKeyInfo.RecoveredTenantKeyInfo;
		TenantKeyData oldTenantKeyData = GetOldTenantKeyData(tenantKeyInfo, recoveredTenantKeyInfo, SiteId, requestId);
		TenantKeyOperationResult result = TenantKeyCache.GetDecryptedTenantKeyAsync(requestId, SiteId, funSiteTenantKeyInfo).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
			.GetResult();
		if (result.Output == null || !result.IsSuccess)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not decrypt new tenant key using TenantKeyInfo [TenantKeyId={0}]", new object[1] { funSiteTenantKeyInfo.KeyId }));
		}
		TenantKeyData output = result.Output;
		if (funSiteTenantKeyInfo.RecoveredTenantKeyInfo is EncryptedRecoveredTenantKey)
		{
			funSiteTenantKeyInfo.RecoveredTenantKeyInfo = null;
		}
		foreach (SiteKeyInfo siteKeyInfo in _siteKeyInfos)
		{
			siteKeyInfo.UpdateTenantKey(oldTenantKeyData, output, funSiteTenantKeyInfo);
		}
		Log.WriteTag(22614596u, Log.Tag.SiteKeyStore, Log.Level.Info, "Updated [SiteId={0}] [OldTenantKeyId={1}] [NewTenantKeyId={2}]", SiteId, oldTenantKeyData.KeyId, output.KeyId);
	}

	internal static TenantKeyData GetOldTenantKeyData(TenantKeyInfo oldTenantKeyInfo, RecoveredTenantKeyInfo recoveredFunSiteTenantKeyInfo, string siteId, Guid requestId)
	{
		if (oldTenantKeyInfo.RecoveredTenantKeyInfo != null && oldTenantKeyInfo.RecoveredTenantKeyInfo is UnencryptedRecoveredTenantKey unencryptedRecoveredTenantKey)
		{
			return unencryptedRecoveredTenantKey.Key;
		}
		if (recoveredFunSiteTenantKeyInfo != null)
		{
			if (recoveredFunSiteTenantKeyInfo is UnencryptedRecoveredTenantKey unencryptedRecoveredTenantKey2)
			{
				return unencryptedRecoveredTenantKey2.Key;
			}
			oldTenantKeyInfo = (recoveredFunSiteTenantKeyInfo as EncryptedRecoveredTenantKey).Info;
		}
		TenantKeyOperationResult result = TenantKeyCache.GetDecryptedTenantKeyAsync(requestId, siteId, oldTenantKeyInfo).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
			.GetResult();
		if (result.Output == null || !result.IsSuccess)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not decrypt old tenant key using TenantKeyInfo [TenantKeyId={0}]", new object[1] { oldTenantKeyInfo.KeyId }));
		}
		return result.Output;
	}

	private static void SerializeSiteKeyInfo(SerializationWriter writer, SiteKeyInfo siteKeyInfo)
	{
		SiteKeyInfoElement element = new SiteKeyInfoElement();
		writer.WriteStart(element);
		SerializeTenantKeyData(writer, TenantKeyType.Primary, siteKeyInfo.CustomerPrimaryKeyUri, siteKeyInfo.EncryptedTenantKeyPrimary);
		SerializeTenantKeyData(writer, TenantKeyType.Secondary, siteKeyInfo.CustomerSecondaryKeyUri, siteKeyInfo.EncryptedTenantKeySecondary);
		if (siteKeyInfo.TenantKeyInfo.RecoveryKeyInfo != null)
		{
			SerializeRecoveryKeyData(writer, siteKeyInfo.TenantKeyInfo.RecoveryKeyInfo);
		}
		if (siteKeyInfo.TenantKeyInfo.RecoveredTenantKeyInfo != null)
		{
			SerializeRecoveredTenantKeyInfo(writer, siteKeyInfo.TenantKeyInfo.RecoveredTenantKeyInfo);
		}
		SerializeSiteKeyData(writer, siteKeyInfo.EncryptedSiteKey);
		writer.WriteEnd(element);
	}

	private static SiteKeyInfo DeserializeSiteKeyInfo(SiteKeyInfoElement siteKeyInfoElement)
	{
		SiteKeyData encryptedSiteKey = null;
		TenantKeyData encryptedTenantKeyPrimary = null;
		Uri customerPrimaryKeyVaultUri = null;
		TenantKeyData encryptedTenantKeySecondary = null;
		Uri customerSecondaryKeyVaultUri = null;
		RecoveryKeyInfo recoveryKeyInfo = null;
		RecoveredTenantKeyInfo recoveredOldTenantKeyInfo = null;
		checked
		{
			foreach (SerializationElement child in siteKeyInfoElement.Children)
			{
				if (child is SiteKeyDataElement siteKeyDataElement)
				{
					encryptedSiteKey = DeserializeSiteKeyData(siteKeyDataElement);
				}
				else if (child is TenantKeyDataElement tenantKeyDataElement)
				{
					if ((int)tenantKeyDataElement.CustomerKeyType == 1)
					{
						encryptedTenantKeyPrimary = DeserializeTenantKeyData(tenantKeyDataElement);
						customerPrimaryKeyVaultUri = new Uri(tenantKeyDataElement.CustomerKeyUri);
					}
					else if ((int)tenantKeyDataElement.CustomerKeyType == 2)
					{
						encryptedTenantKeySecondary = DeserializeTenantKeyData(tenantKeyDataElement);
						customerSecondaryKeyVaultUri = new Uri(tenantKeyDataElement.CustomerKeyUri);
					}
				}
				else if (child is RecoveryKeyDataElement recoveryKeyDataElement)
				{
					TenantKeyData encryptedTenantKeyRecovery = DeserializeRecoveryKeyData(recoveryKeyDataElement);
					string recoveryKeyId = recoveryKeyDataElement.RecoveryKeyId;
					recoveryKeyInfo = new RecoveryKeyInfo(recoveryKeyId, encryptedTenantKeyRecovery);
				}
				else if (child is UnencryptedRecoveredTenantKeyDataElement unencryptedRecoveredTenantKeyDataElement)
				{
					recoveredOldTenantKeyInfo = DeserializeUnencryptedRecoveredTenantKeyData(unencryptedRecoveredTenantKeyDataElement);
				}
				else if (child is EncryptedRecoveredTenantKeyDataElement encryptedRecoveredTenantKeyDataElement)
				{
					recoveredOldTenantKeyInfo = DeserializeEncryptedRecoveredTenantKeyData(encryptedRecoveredTenantKeyDataElement);
				}
			}
			return new SiteKeyInfo(customerPrimaryKeyVaultUri, customerSecondaryKeyVaultUri, encryptedTenantKeyPrimary, encryptedTenantKeySecondary, recoveryKeyInfo, encryptedSiteKey, recoveredOldTenantKeyInfo);
		}
	}

	private static void SerializeSiteKeyData(SerializationWriter writer, SiteKeyData sitekeyData)
	{
		SiteKeyDataElement siteKeyDataElement = new SiteKeyDataElement();
		siteKeyDataElement.KeyId = sitekeyData.KeyId;
		siteKeyDataElement.KEY = sitekeyData.KeyValue.KEY;
		siteKeyDataElement.IV = sitekeyData.KeyValue.IV;
		SiteKeyDataElement element = siteKeyDataElement;
		writer.Write(element);
	}

	private static void SerializeTenantKeyData(SerializationWriter writer, TenantKeyType keyType, Uri customerKeyUri, TenantKeyData tenantKeyData)
	{
		TenantKeyDataElement tenantKeyDataElement = new TenantKeyDataElement();
		tenantKeyDataElement.CustomerKeyType = checked((uint)keyType);
		tenantKeyDataElement.CustomerKeyUri = customerKeyUri.AbsoluteUri;
		tenantKeyDataElement.KeyId = tenantKeyData.KeyIdString;
		tenantKeyDataElement.KEY = tenantKeyData.KeyValue.KEY;
		tenantKeyDataElement.IV = tenantKeyData.KeyValue.IV;
		TenantKeyDataElement element = tenantKeyDataElement;
		writer.Write(element);
	}

	internal static void SerializeRecoveryKeyData(SerializationWriter writer, RecoveryKeyInfo recoveryKeyInfo)
	{
		RecoveryKeyDataElement recoveryKeyDataElement = new RecoveryKeyDataElement();
		recoveryKeyDataElement.RecoveryKeyId = recoveryKeyInfo.RecoveryKeyId;
		recoveryKeyDataElement.TenantKeyId = recoveryKeyInfo.EncryptedTenantKeyRecovery.KeyId.ToString("D");
		recoveryKeyDataElement.KEY = recoveryKeyInfo.EncryptedTenantKeyRecovery.KeyValue.KEY;
		recoveryKeyDataElement.IV = recoveryKeyInfo.EncryptedTenantKeyRecovery.KeyValue.IV;
		RecoveryKeyDataElement element = recoveryKeyDataElement;
		writer.Write(element);
	}

	private static void SerializeRecoveredTenantKeyInfo(SerializationWriter writer, RecoveredTenantKeyInfo recoveredTenantKeyInfo)
	{
		if (recoveredTenantKeyInfo is EncryptedRecoveredTenantKey encryptedRecoveredTenantKey)
		{
			SerializeEncryptedRecoveredTenantKeyData(writer, encryptedRecoveredTenantKey);
			return;
		}
		UnencryptedRecoveredTenantKey unencryptedRecoveredTenantKey = recoveredTenantKeyInfo as UnencryptedRecoveredTenantKey;
		SerializeUnencryptedRecoveredTenantKeyData(writer, unencryptedRecoveredTenantKey);
	}

	internal static void SerializeUnencryptedRecoveredTenantKeyData(SerializationWriter writer, UnencryptedRecoveredTenantKey unencryptedRecoveredTenantKey)
	{
		UnencryptedRecoveredTenantKeyDataElement unencryptedRecoveredTenantKeyDataElement = new UnencryptedRecoveredTenantKeyDataElement();
		unencryptedRecoveredTenantKeyDataElement.RecoveryKeyId = unencryptedRecoveredTenantKey.RecoveryKeyId;
		UnencryptedRecoveredTenantKeyDataElement element = unencryptedRecoveredTenantKeyDataElement;
		writer.WriteStart(element);
		TenantKeyData key = unencryptedRecoveredTenantKey.Key;
		SiteKeyDataElement siteKeyDataElement = new SiteKeyDataElement();
		siteKeyDataElement.KeyId = key.KeyId.ToString("D");
		siteKeyDataElement.KEY = key.KeyValue.KEY;
		siteKeyDataElement.IV = key.KeyValue.IV;
		SiteKeyDataElement element2 = siteKeyDataElement;
		writer.Write(element2);
		writer.WriteEnd(element);
	}

	private static void SerializeEncryptedRecoveredTenantKeyData(SerializationWriter writer, EncryptedRecoveredTenantKey encryptedRecoveredTenantKey)
	{
		EncryptedRecoveredTenantKeyDataElement encryptedRecoveredTenantKeyDataElement = new EncryptedRecoveredTenantKeyDataElement();
		encryptedRecoveredTenantKeyDataElement.RecoveryKeyId = encryptedRecoveredTenantKey.RecoveryKeyId;
		EncryptedRecoveredTenantKeyDataElement element = encryptedRecoveredTenantKeyDataElement;
		writer.WriteStart(element);
		TenantKeyInfo info = encryptedRecoveredTenantKey.Info;
		SerializeTenantKeyData(writer, TenantKeyType.Primary, info.CustomerPrimaryKeyUri, info.EncryptedTenantKeyPrimary);
		SerializeTenantKeyData(writer, TenantKeyType.Secondary, info.CustomerSecondaryKeyUri, info.EncryptedTenantKeySecondary);
		writer.WriteEnd(element);
	}

	private static SiteKeyData DeserializeSiteKeyData(SiteKeyDataElement siteKeyDataElement)
	{
		ValidateKeyData(siteKeyDataElement.KeyId, siteKeyDataElement.KEY, siteKeyDataElement.IV, "SiteKeyData");
		return new SiteKeyData(siteKeyDataElement.KeyId, new DecryptionInfo(siteKeyDataElement.KEY, siteKeyDataElement.IV));
	}

	private static TenantKeyData DeserializeTenantKeyData(TenantKeyDataElement tenantKeyDataElement)
	{
		ValidateKeyData(tenantKeyDataElement.KeyId, tenantKeyDataElement.KEY, tenantKeyDataElement.IV, "TenantKeyData");
		return new TenantKeyData(Guid.Parse(tenantKeyDataElement.KeyId), new DecryptionInfo(tenantKeyDataElement.KEY, tenantKeyDataElement.IV));
	}

	internal static TenantKeyData DeserializeRecoveryKeyData(RecoveryKeyDataElement recoveryKeyDataElement)
	{
		if (string.IsNullOrWhiteSpace(recoveryKeyDataElement.RecoveryKeyId))
		{
			throw new InvalidOperationException("RecoveryKeyId missing for RecoveryKeyData");
		}
		ValidateKeyData(recoveryKeyDataElement.TenantKeyId, recoveryKeyDataElement.KEY, recoveryKeyDataElement.IV, "RecoveryKeyData");
		return new TenantKeyData(Guid.Parse(recoveryKeyDataElement.TenantKeyId), new DecryptionInfo(recoveryKeyDataElement.KEY, recoveryKeyDataElement.IV));
	}

	internal static UnencryptedRecoveredTenantKey DeserializeUnencryptedRecoveredTenantKeyData(UnencryptedRecoveredTenantKeyDataElement unencryptedRecoveredTenantKeyDataElement)
	{
		foreach (SerializationElement child in unencryptedRecoveredTenantKeyDataElement.Children)
		{
			if (child is SiteKeyDataElement siteKeyDataElement)
			{
				TenantKeyData recoveredTenantKey = new TenantKeyData(Guid.Parse(siteKeyDataElement.KeyId), new DecryptionInfo(siteKeyDataElement.KEY, siteKeyDataElement.IV));
				return new UnencryptedRecoveredTenantKey(unencryptedRecoveredTenantKeyDataElement.RecoveryKeyId, recoveredTenantKey);
			}
		}
		return null;
	}

	private static EncryptedRecoveredTenantKey DeserializeEncryptedRecoveredTenantKeyData(EncryptedRecoveredTenantKeyDataElement encryptedRecoveredTenantKeyDataElement)
	{
		TenantKeyData tenantKeyData = null;
		Uri uri = null;
		TenantKeyData tenantKeyData2 = null;
		Uri uri2 = null;
		checked
		{
			foreach (SerializationElement child in encryptedRecoveredTenantKeyDataElement.Children)
			{
				if (child is TenantKeyDataElement tenantKeyDataElement)
				{
					if ((int)tenantKeyDataElement.CustomerKeyType == 1)
					{
						tenantKeyData = DeserializeTenantKeyData(tenantKeyDataElement);
						uri = new Uri(tenantKeyDataElement.CustomerKeyUri);
					}
					else if ((int)tenantKeyDataElement.CustomerKeyType == 2)
					{
						tenantKeyData2 = DeserializeTenantKeyData(tenantKeyDataElement);
						uri2 = new Uri(tenantKeyDataElement.CustomerKeyUri);
					}
				}
			}
			if (tenantKeyData != null && tenantKeyData2 != null && uri != null && uri2 != null)
			{
				TenantKeyInfo encryptedRecoveredTenantKeyInfo = new TenantKeyInfo(uri, uri2, tenantKeyData, tenantKeyData2, null, null);
				return new EncryptedRecoveredTenantKey(encryptedRecoveredTenantKeyDataElement.RecoveryKeyId, encryptedRecoveredTenantKeyInfo);
			}
			return null;
		}
	}

	private static void ValidateKeyData(string keyId, byte[] key, byte[] iv, string elementName)
	{
		if (string.IsNullOrWhiteSpace(keyId))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "KeyId missing for {0}", new object[1] { elementName }));
		}
		if (key == null || iv == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Encryption Key or IV missing for {0}", new object[1] { elementName }));
		}
	}

	private SiteKeyData DecryptSiteKeyInfo(Guid requestId, SiteKeyInfo siteKeyInfo)
	{
		TenantKeyOperationResult result = TenantKeyCache.GetDecryptedTenantKeyAsync(requestId, SiteId, siteKeyInfo.TenantKeyInfo).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
			.GetResult();
		if (result.Output == null || !result.IsSuccess)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not decrypt SiteKeyConfig [SiteKeyId={0}] [CustomerPrimaryKeyrUri={1}] [CustomerSecondaryKeyUri={2}] [TenantKeyId={3}]", siteKeyInfo.SiteKeyId, siteKeyInfo.CustomerPrimaryKeyUri, siteKeyInfo.CustomerSecondaryKeyUri, siteKeyInfo.TenantKeyId));
		}
		TenantKeyData output = result.Output;
		return output.Decrypt(siteKeyInfo.EncryptedSiteKey);
	}

	public bool Equals(SiteKeyConfig other)
	{
		if (other != null && SiteId == other.SiteId)
		{
			return _siteKeyInfos.SequenceEqual(other._siteKeyInfos);
		}
		return false;
	}
}
