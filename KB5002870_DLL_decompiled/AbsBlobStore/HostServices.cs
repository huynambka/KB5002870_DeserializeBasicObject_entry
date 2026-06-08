using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AbsBlobStore.AllMetrics;

namespace AbsBlobStore;

public abstract class HostServices
{
	public const string EscalationSiteIdProperty = "SiteId";

	internal const int LargestMemoryBuffer = 64320;

	internal TimeSpan TimeToWaitBetweenAlerts = new TimeSpan(2, 0, 0);

	private static readonly ConcurrentDictionary<string, DateTime> AlertLastFiredTimeDictionary = new ConcurrentDictionary<string, DateTime>();

	private int _primaryKeyVaultDelay;

	private int _secondaryKeyVaultDelay = 2000;

	private AbsHostRuntimeReadOnlyConfig _hostRuntimeConfig;

	private readonly object _syncRoot = new object();

	public static HostServices Singleton { get; set; }

	public virtual bool IsAbsBlobCacheEnabled => false;

	public virtual bool UseAzureClientSDK => true;

	public virtual int AlternateCredsExpiryDaysThreshold => 10;

	public virtual byte[] HostRuntimeConfigLocatorBytes => null;

	public virtual TimeSpan TenantKeyCacheTime => TimeSpan.FromHours(4.0);

	public virtual TimeSpan TenantKeyRefreshTime => TimeSpan.FromSeconds(TenantKeyCacheTime.TotalSeconds / 2.0);

	public virtual TimeSpan SiteKeyConfigCacheTime => TimeSpan.FromHours(1.0);

	internal virtual int PrimaryKeyVaultDelay
	{
		get
		{
			return _primaryKeyVaultDelay;
		}
		set
		{
			_primaryKeyVaultDelay = value;
		}
	}

	internal virtual int SecondaryKeyVaultDelay
	{
		get
		{
			return _secondaryKeyVaultDelay;
		}
		set
		{
			_secondaryKeyVaultDelay = value;
		}
	}

	public virtual AbsContainerPoolPair GetHostContainers()
	{
		return null;
	}

	public virtual bool TryPutAbsBlobCache(string cacheEntryKey, long contentLength)
	{
		return false;
	}

	public virtual SPAbsBlobCacheData GetAbsBlobCacheObject(string cacheEntryKey)
	{
		return null;
	}

	public virtual bool IsLoggingLevelEnabled(Log.Level level)
	{
		if (Debugger.IsAttached)
		{
			return level <= Log.Level.Verbose;
		}
		return false;
	}

	public virtual void WriteToCounter(ErrorCodes counterKey, long increment)
	{
		if (increment > 0)
		{
			WriteToLog(Log.Level.VerboseEx, string.Format(CultureInfo.InvariantCulture, "{0} += {1}", new object[2] { counterKey, increment }));
		}
	}

	public virtual void WriteToLog(Log.Level level, string message)
	{
		WriteToLogTag(0u, level, message);
	}

	public virtual void WriteToLogTag(uint tagId, Log.Level level, string message)
	{
		WriteToLogTag(tagId, Log.Tag.BlobStore, level, message);
	}

	public virtual void WriteToLogTag(uint tagId, Log.Tag tag, Log.Level level, string message)
	{
		if (Debugger.IsAttached)
		{
			switch (level)
			{
			}
		}
	}

	public virtual Guid StartLoggingCorrelationId(Guid id)
	{
		return id;
	}

	public virtual void EndLoggingCorrelationId()
	{
	}

	public void RaiseEscalation(string absAlertTypeId, string alertTitle, string alertDescription)
	{
		RaiseEscalation(absAlertTypeId, alertTitle, alertDescription, null);
	}

	public void RaiseEscalation(string absAlertTypeId, string alertTitle, string alertDescription, Dictionary<string, string> alertProperties)
	{
		RaiseEscalation(absAlertTypeId, alertTitle, alertDescription, alertProperties, throwException: true);
	}

	public void RaiseEscalation(string absAlertTypeId, string alertTitle, string alertDescription, Dictionary<string, string> alertProperties, bool throwException)
	{
		RaiseEscalation(absAlertTypeId, alertTitle, alertDescription, null, alertProperties, throwException);
	}

	public virtual void RaiseEscalation(string absAlertTypeId, string alertTitle, string alertDescription, string alertSuppressionKey, Dictionary<string, string> alertProperties, bool throwException)
	{
		string message = string.Format(CultureInfo.InvariantCulture, "[AlertTypeId={0}] [AlertTitle={1}] [Description={2}] [AlertSuppressionKey={3}] [Properties={4}]", absAlertTypeId, alertTitle, alertDescription, alertSuppressionKey, (alertProperties == null) ? null : string.Join(";", alertProperties.Select((KeyValuePair<string, string> kp) => kp.Key + ":" + kp.Value)));
		Log.WriteTag(36282712u, Log.Tag.BlobStore, Log.Level.Critical, message);
		if (throwException)
		{
			throw new InvalidOperationException(message);
		}
	}

	public abstract Stream AllocateTemporaryStream(int initialCapacity);

	public abstract Stream AllocateTemporaryStream(int initialCapacity, DisposalEscrow disposalEscrow);

	public virtual bool IsKillSwitchActivated(Guid killSwitchId, string lastModifiedDate, string label)
	{
		return false;
	}

	public AbsHostRuntimeReadOnlyConfig GetAbsRuntimeConfig(Guid requestId)
	{
		return GetAbsRuntimeConfig(requestId, forceRefresh: false);
	}

	public AbsHostRuntimeReadOnlyConfig GetAbsRuntimeConfig(Guid requestId, bool forceRefresh)
	{
		if (_hostRuntimeConfig != null && !forceRefresh)
		{
			return _hostRuntimeConfig;
		}
		byte[] hostRuntimeConfigLocatorBytes = HostRuntimeConfigLocatorBytes;
		lock (_syncRoot)
		{
			if (hostRuntimeConfigLocatorBytes == null)
			{
				_hostRuntimeConfig = null;
				return null;
			}
			if (_hostRuntimeConfig != null && !forceRefresh)
			{
				return _hostRuntimeConfig;
			}
			_hostRuntimeConfig = AbsHostRuntimeReadOnlyConfig.GetConfig(hostRuntimeConfigLocatorBytes, requestId);
		}
		return _hostRuntimeConfig;
	}

	public virtual AbsConfigBlobLocator<SiteKeyConfig> GetAbsSiteKeyConfigLocator(string partitionId)
	{
		return null;
	}

	public virtual bool PutAbsSiteKeyConfigLocator(string partitionId, AbsConfigBlobLocator<SiteKeyConfig> absSiteKeyConfigLocator, AbsConfigBlobLocator<SiteKeyConfig> oldAbsSiteKeyConfigLocator, Guid tenantKeyId, Guid? oldTenantKeyId)
	{
		return false;
	}

	public virtual void WriteConciseLog(HostRequestMetrics metrics)
	{
		WriteConciseLogTag(0u, metrics);
	}

	public virtual void WriteConciseLogTag(uint tagId, HostRequestMetrics metrics)
	{
		WriteToLogTag(tagId, Log.Level.Info, string.Format(CultureInfo.InvariantCulture, "AbsConcise: {0}", new object[1] { metrics }));
	}

	public virtual void WriteMetricDataPerformanceCounter(MetricsType metricType, long value, long threshold)
	{
	}

	public virtual Task VerifyKeyAttributesAsync(string siteId, Uri customerKeyUri, Guid requestId)
	{
		throw new NotImplementedException();
	}

	public virtual Task<TenantKeyData> EncryptTenantKeyAsync(Guid requestId, string siteId, Uri customerKeyUri, TenantKeyData unencryptedTenantKey, CancellationToken cancellationToken)
	{
		throw new NotImplementedException();
	}

	public virtual Task<TenantKeyData> DecryptTenantKeyAsync(Guid requestId, string siteId, Uri customerKeyUri, TenantKeyData encryptedTenantKey, CancellationToken cancellationToken)
	{
		throw new NotImplementedException();
	}

	public bool ShouldAlert(string alertTypeId)
	{
		if (AlertLastFiredTimeDictionary.TryGetValue(alertTypeId, out var value))
		{
			DateTime utcNow = DateTime.UtcNow;
			if (utcNow - value < TimeToWaitBetweenAlerts)
			{
				return false;
			}
			AlertLastFiredTimeDictionary.TryUpdate(alertTypeId, DateTime.UtcNow, value);
		}
		else
		{
			AlertLastFiredTimeDictionary.TryAdd(alertTypeId, DateTime.UtcNow);
		}
		return true;
	}

	public virtual void ScheduleBlobsForDeletion(List<AbsBlobInfo> blobsToDelete)
	{
	}
}
