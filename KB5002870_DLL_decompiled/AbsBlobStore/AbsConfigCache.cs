using System;
using System.Collections.Concurrent;
using System.IO;
using System.Text.RegularExpressions;

namespace AbsBlobStore;

public abstract class AbsConfigCache<T> where T : AbsConfig, new()
{
	private const string c_configKeySeparator = "_";

	private const string c_monthKeyFormat = "yyyyMM";

	private readonly IConfigLocatorPersistentStore<T> _poolStore;

	private ConcurrentDictionary<string, T> _poolCacheDict = new ConcurrentDictionary<string, T>();

	private readonly bool _allowConfigCreationOnFetchFailure;

	protected AbsConfigCache(IConfigLocatorPersistentStore<T> poolStore, bool allowConfigCreationOnFetchFailure)
	{
		_poolStore = poolStore;
		_allowConfigCreationOnFetchFailure = allowConfigCreationOnFetchFailure;
	}

	protected T GetAbsConfig(string containerName, DateTime month, string drContainerName, Guid requestId)
	{
		if (string.IsNullOrWhiteSpace(containerName))
		{
			throw new ArgumentNullException("containerName");
		}
		if (string.IsNullOrWhiteSpace(drContainerName))
		{
			throw new ArgumentNullException("drContainerName");
		}
		if (containerName.Equals(drContainerName, StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException("drContainerName can't be same as containerName", "drContainerName");
		}
		string configKey = GetConfigKey(containerName, month);
		T value = null;
		if (_poolCacheDict.TryGetValue(configKey, out value))
		{
			return value;
		}
		string storedConfigLocator = _poolStore.GetStoredConfigLocator(configKey);
		if (!string.IsNullOrWhiteSpace(storedConfigLocator))
		{
			try
			{
				using MemoryStream stream = new MemoryStream(Convert.FromBase64String(storedConfigLocator));
				AbsConfigBlobLocator<T> absConfigBlobLocator = AbsConfigBlobLocator<T>.Deserialize(stream);
				value = absConfigBlobLocator.GetConfig(requestId);
			}
			catch (Exception ex)
			{
				Log.WriteTag(25003552u, Log.Tag.Config, Log.Level.Critical, "Failed to get [ConfigType={0}] using locator from IConfigLocatorPersistentStore : {1}", typeof(T).Name, ex);
			}
		}
		if (value == null)
		{
			if (!_allowConfigCreationOnFetchFailure)
			{
				Log.WriteTag(36500686u, Log.Tag.Config, Log.Level.Warning, "Config creation is not allowed for [ConfigType={0}]", typeof(T).Name);
				return null;
			}
			value = _poolStore.CreateConfig(containerName, month);
			if (value != null)
			{
				AbsContainerPoolPair hostContainerPools = _poolStore.CreateConfigContainerPools(containerName, drContainerName, month);
				BlobStore store = BlobStoreUtils.CreateBlobStore(hostContainerPools);
				AbsConfigBlobLocator<T> absConfigBlobLocator2 = AbsConfigBlobLocator<T>.Write(store, value, persistConfigReadSAS: true, compressConfig: true, requestId);
				storedConfigLocator = Convert.ToBase64String(absConfigBlobLocator2.SerializeToByteArray());
				_poolStore.StoreConfigLocator(configKey, storedConfigLocator);
			}
		}
		if (value != null)
		{
			_poolCacheDict[configKey] = value;
		}
		return value;
	}

	protected bool RemoveStoredConfig(string containerName, DateTime month)
	{
		string configKey = GetConfigKey(containerName, month);
		_poolCacheDict.TryRemove(configKey, out var _);
		return _poolStore.RemoveStoredConfigLocator(configKey);
	}

	public bool RemoveAllStoredConfigLocators(DateTime month)
	{
		string pattern = string.Format("^{0}{1}.*{1}{2}$", _poolStore.ConfigLocatorKeyPrefix, "_", month.ToString("yyyyMM"));
		return _poolStore.RemoveAllStoredConfigLocators(new Regex(pattern));
	}

	public string GetConfigKey(string containerName, DateTime month)
	{
		return string.Join("_", _poolStore.ConfigLocatorKeyPrefix, containerName, month.ToString("yyyyMM"));
	}

	internal void InvalidateCachedConfig(string containerName, DateTime month)
	{
		string configKey = GetConfigKey(containerName, month);
		T value = null;
		_poolCacheDict.TryRemove(configKey, out value);
	}
}
