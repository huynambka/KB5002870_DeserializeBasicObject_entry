using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.ApplicationServer.Caching;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.DistributedCaching.Utilities;

namespace Microsoft.Office.Server.DistributedCaching;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
internal abstract class SPDistributedCache
{
	private string _name;

	private TimeSpan _timeToLive;

	private bool _encryptData;

	private byte[] _secretKey;

	private SPDistributedCacheContainerType _containerType;

	private bool _isDedicatedCache;

	private DataCache _dataCachePointer;

	internal abstract Type ClassType { get; }

	internal virtual string AdditionalMarker => "";

	protected SPDistributedCache(string name, TimeSpan timeToLive, SPDistributedCacheContainerType containerType, bool encryptData)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException("name is null or empty.");
		}
		if (timeToLive <= TimeSpan.Zero)
		{
			throw new ArgumentException("timeToLive is null or invalid.");
		}
		_name = name;
		_timeToLive = timeToLive;
		_encryptData = encryptData;
		_containerType = containerType;
		SPDistributedCachePointerWrapper sPDistributedCachePointerWrapper = new SPDistributedCachePointerWrapper(containerType);
		_dataCachePointer = sPDistributedCachePointerWrapper.DataCachePointer;
		if (IsSharedCacheContainer())
		{
			_isDedicatedCache = false;
		}
		else
		{
			_isDedicatedCache = true;
		}
		SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(7611868u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPDistributedCachePointerWrapper::InitializeDataCacheFactory - SPDistributedCacheClusterInfoManager is null.");
			throw new InvalidOperationException("SPDistributedCacheClusterInfoManager is null.");
		}
		SPDistributedCacheClusterInfo sPDistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
		if ((SPPersistedObject)(object)sPDistributedCacheClusterInfo == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(7611869u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPDistributedCacheClusterInfo is null.");
			throw new InvalidOperationException("SPDistributedCacheClusterInfo is null.");
		}
		if (sPDistributedCacheClusterInfo.IsDataCacheSecurityEnabled)
		{
			_encryptData = encryptData;
		}
		else
		{
			_encryptData = true;
		}
		if (sPDistributedCacheClusterInfo.SecretKey != null)
		{
			_secretKey = sPDistributedCacheClusterInfo.SecretKey;
			ULS.SendTraceTag(7611870u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "SPDistributedCache is using SPSecureCredentials.");
		}
		else
		{
			_secretKey = ((SPPersistedObject)SPFarm.Local).Id.ToByteArray();
			ULS.SendTraceTag(7611871u, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "SPDistributedCache is *NOT* using SPSecureCredentials.");
		}
	}

	internal virtual SPDataCacheItemVersion Add(string key, object value)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		string text = AugmentKey(key);
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.Add(text, (object)array, _timeToLive);
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "Add", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "Add", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "Add", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual SPDataCacheItemVersion Add(string key, object value, TimeSpan itemTTL)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		if (itemTTL <= TimeSpan.Zero)
		{
			throw new ArgumentException("itemTTL is null or invalid.");
		}
		string text = AugmentKey(key);
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.Add(text, (object)array, itemTTL);
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "Add", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "Add", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "Add", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual bool IsInCache(string key)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		string text = AugmentKey(key);
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			object obj = _dataCachePointer.Get(text);
			byte[] array = obj as byte[];
			SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, (array != null) ? array.Length : 0, (CacheOperation)((array == null) ? 2 : 0), "IsInCache", val);
			return obj != null;
		}
		catch (Exception ex)
		{
			SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, 0, (CacheOperation)4, "IsInCache", 1, 0, val, ex.ToString());
			throw SPDistributedCacheUtils.HandleException(ex, "IsInCache", _isDedicatedCache ? _name : ClassType.FullName);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual SPDataCacheItemVersion Put(string key, object value)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		string text = AugmentKey(key);
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.Put(text, (object)array, _timeToLive);
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "Put", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "Put", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "Put", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual SPDataCacheItemVersion Put(string key, object value, TimeSpan itemTTL)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		if (itemTTL <= TimeSpan.Zero)
		{
			throw new ArgumentException("itemTTL is null or invalid.");
		}
		string text = AugmentKey(key);
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.Put(text, (object)array, itemTTL);
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "Put", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "Put", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "Put", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual SPDataCacheItemVersion Put(string key, object value, SPDataCacheItemVersion oldVersion)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		string text = AugmentKey(key);
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.Put(text, (object)array, oldVersion.SPCacheItemVersion, _timeToLive);
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "Put", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "Put", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "Put", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual SPDataCacheItemVersion Put(string key, object value, SPDataCacheItemVersion oldVersion, TimeSpan itemTTL)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		if (itemTTL <= TimeSpan.Zero)
		{
			throw new ArgumentException("itemTTL is null or invalid.");
		}
		string text = AugmentKey(key);
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.Put(text, (object)array, oldVersion.SPCacheItemVersion, itemTTL);
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "Put", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "Put", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "Put", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual T GetObject<T>(string key)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		string text = AugmentKey(key);
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			object obj = _dataCachePointer.Get(text);
			if (obj == null)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, 0, (CacheOperation)2, "GetObject", val);
				return default(T);
			}
			SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, ((byte[])obj).Length, (CacheOperation)0, "GetObject", val);
			return SPDistributedCacheUtils.PostProcessData<T>(_secretKey, obj, _encryptData);
		}
		catch (Exception ex)
		{
			SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, 0, (CacheOperation)3, "GetObject", 1, 0, val, ex.ToString());
			throw SPDistributedCacheUtils.HandleException(ex, "GetObject", _isDedicatedCache ? _name : ClassType.FullName);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual T GetObject<T>(string key, out SPDataCacheItemVersion cacheItemVersion)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		string text = AugmentKey(key);
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			DataCacheItemVersion val2 = default(DataCacheItemVersion);
			object obj = _dataCachePointer.Get(text, ref val2);
			cacheItemVersion = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
			if (obj == null)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, 0, (CacheOperation)2, "GetObject", val);
				return default(T);
			}
			SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, ((byte[])obj).Length, (CacheOperation)0, "GetObject", val);
			return SPDistributedCacheUtils.PostProcessData<T>(_secretKey, obj, _encryptData);
		}
		catch (Exception ex)
		{
			SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, 0, (CacheOperation)3, "GetObject", 1, 0, val, ex.ToString());
			throw SPDistributedCacheUtils.HandleException(ex, "GetObject", _isDedicatedCache ? _name : ClassType.FullName);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual bool Remove(string key)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		string text = AugmentKey(key);
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, 0, (CacheOperation)1, "Remove", val);
			return _dataCachePointer.Remove(text);
		}
		catch (Exception ex)
		{
			SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, 0, (CacheOperation)4, "Remove", 1, 0, val, ex.ToString());
			throw SPDistributedCacheUtils.HandleException(ex, "Remove", _isDedicatedCache ? _name : ClassType.FullName);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual T GetAndLock<T>(string key, TimeSpan timeout, out SPDataCacheLockHandle spLockHandle)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (timeout <= TimeSpan.Zero)
		{
			throw new ArgumentException("timeout is null or invalid.");
		}
		string text = AugmentKey(key);
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			DataCacheLockHandle dataCacheLockHandle = default(DataCacheLockHandle);
			object andLock = _dataCachePointer.GetAndLock(text, timeout, ref dataCacheLockHandle);
			spLockHandle = new SPDataCacheLockHandle(dataCacheLockHandle);
			if (andLock == null)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, 0, (CacheOperation)2, "GetAndLock", val);
				return default(T);
			}
			SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, ((byte[])andLock).Length, (CacheOperation)0, "GetAndLock", val);
			return SPDistributedCacheUtils.PostProcessData<T>(_secretKey, andLock, _encryptData);
		}
		catch (Exception ex)
		{
			SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, 0, (CacheOperation)3, "GetAndLock", val);
			throw SPDistributedCacheUtils.HandleException(ex, "GetAndLock", _isDedicatedCache ? _name : ClassType.FullName);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual T GetAndLock<T>(string key, TimeSpan timeout, out SPDataCacheLockHandle spLockHandle, bool forceLock)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (timeout <= TimeSpan.Zero)
		{
			throw new ArgumentException("timeout is null or invalid.");
		}
		string text = AugmentKey(key);
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			DataCacheLockHandle dataCacheLockHandle = default(DataCacheLockHandle);
			object andLock = _dataCachePointer.GetAndLock(text, timeout, ref dataCacheLockHandle, forceLock);
			spLockHandle = new SPDataCacheLockHandle(dataCacheLockHandle);
			if (andLock == null)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, 0, (CacheOperation)2, "GetAndLock", val);
				return default(T);
			}
			SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, ((byte[])andLock).Length, (CacheOperation)0, "GetAndLock", val);
			return SPDistributedCacheUtils.PostProcessData<T>(_secretKey, andLock, _encryptData);
		}
		catch (Exception ex)
		{
			SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, 0, (CacheOperation)3, "GetAndLock", 1, 0, val, ex.ToString());
			throw SPDistributedCacheUtils.HandleException(ex, "GetAndLock", _isDedicatedCache ? _name : ClassType.FullName);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual SPDataCacheItemVersion PutAndUnlock(string key, object value, SPDataCacheLockHandle spLockHandle)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		if (spLockHandle == null)
		{
			throw new ArgumentException("spLockHandle is null.");
		}
		string text = AugmentKey(key);
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.PutAndUnlock(text, (object)array, spLockHandle.SPCacheLockHandle, _timeToLive);
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "PutAndUnlock", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "PutAndUnlock", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "PutAndUnlock", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual SPDataCacheItemVersion PutAndUnlock(string key, object value, SPDataCacheLockHandle spLockHandle, TimeSpan itemTTL)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		if (spLockHandle == null)
		{
			throw new ArgumentException("spLockHandle is null.");
		}
		if (itemTTL <= TimeSpan.Zero)
		{
			throw new ArgumentException("itemTTL is null or invalid.");
		}
		string text = AugmentKey(key);
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.PutAndUnlock(text, (object)array, spLockHandle.SPCacheLockHandle, itemTTL);
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "PutAndUnlock", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "PutAndUnlock", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "PutAndUnlock", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual void ResetObjectTimeout(string key, TimeSpan newTimeout)
	{
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (newTimeout <= TimeSpan.Zero)
		{
			throw new ArgumentException("newTimeout is null or invalid.");
		}
		string text = AugmentKey(key);
		try
		{
			_dataCachePointer.ResetObjectTimeout(text, newTimeout);
		}
		catch (Exception ex)
		{
			throw SPDistributedCacheUtils.HandleException(ex, "ResetObjectTimeout", _isDedicatedCache ? _name : ClassType.FullName);
		}
	}

	internal virtual IEnumerable<KeyValuePair<string, T>> BulkGet<T>(IEnumerable<string> keys)
	{
		if (keys == null)
		{
			throw new ArgumentException("keys is null.");
		}
		if (keys.Count() == 0)
		{
			return null;
		}
		List<string> list = new List<string>();
		foreach (string key in keys)
		{
			list.Add(AugmentKey(key));
		}
		try
		{
			SPDistibutedCacheBulkGetHelper<T> sPDistibutedCacheBulkGetHelper = new SPDistibutedCacheBulkGetHelper<T>(_secretKey, _encryptData, _dataCachePointer, _isDedicatedCache ? _name : ClassType.FullName);
			return sPDistibutedCacheBulkGetHelper.BulkGet(keys.ToList(), list);
		}
		catch (Exception ex)
		{
			throw SPDistributedCacheUtils.HandleException(ex, "BulkGet", _isDedicatedCache ? _name : ClassType.FullName);
		}
	}

	internal virtual bool CreateRegion(string regionName)
	{
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		try
		{
			return _dataCachePointer.CreateRegion(AugmentRegionName(regionName));
		}
		catch (Exception ex)
		{
			throw SPDistributedCacheUtils.HandleException(ex, "CreateRegion", _isDedicatedCache ? _name : ClassType.FullName);
		}
	}

	internal virtual bool RemoveRegion(string regionName)
	{
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		try
		{
			return _dataCachePointer.RemoveRegion(AugmentRegionName(regionName));
		}
		catch (Exception ex)
		{
			throw SPDistributedCacheUtils.HandleException(ex, "RemoveRegion", _isDedicatedCache ? _name : ClassType.FullName);
		}
	}

	internal virtual void ClearRegion(string regionName)
	{
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		try
		{
			_dataCachePointer.ClearRegion(AugmentRegionName(regionName));
		}
		catch (Exception ex)
		{
			throw SPDistributedCacheUtils.HandleException(ex, "ClearRegion", _isDedicatedCache ? _name : ClassType.FullName);
		}
	}

	internal virtual SPDataCacheItemVersion Add(string key, object value, string regionName)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.Add(key, (object)array, _timeToLive, AugmentRegionName(regionName));
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "Add", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "Add", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "Add", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual SPDataCacheItemVersion Add(string key, object value, TimeSpan itemTTL, string regionName)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		if (itemTTL <= TimeSpan.Zero)
		{
			throw new ArgumentException("itemTTL is null or invalid.");
		}
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.Add(key, (object)array, _timeToLive, AugmentRegionName(regionName));
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "Add", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "Add", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "Add", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual SPDataCacheItemVersion Add(string key, object value, IEnumerable<string> tags, string regionName)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		if (tags == null)
		{
			throw new ArgumentException("tags is null.");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.Add(key, (object)array, _timeToLive, GetDataCacheTags(tags), AugmentRegionName(regionName));
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "Add", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "Add", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "Add", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual SPDataCacheItemVersion Add(string key, object value, TimeSpan itemTTL, IEnumerable<string> tags, string regionName)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		if (itemTTL <= TimeSpan.Zero)
		{
			throw new ArgumentException("itemTTL is null or invalid.");
		}
		if (tags == null)
		{
			throw new ArgumentException("tags is null.");
		}
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.Add(key, (object)array, itemTTL, GetDataCacheTags(tags), AugmentRegionName(regionName));
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "Add", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "Add", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "Add", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual SPDataCacheItemVersion Put(string key, object value, string regionName)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.Put(key, (object)array, _timeToLive, AugmentRegionName(regionName));
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "Put", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "Put", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "Put", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual SPDataCacheItemVersion Put(string key, object value, SPDataCacheItemVersion oldVersion, string regionName)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.Put(key, (object)array, oldVersion.SPCacheItemVersion, _timeToLive, AugmentRegionName(regionName));
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "Put", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "Put", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "Put", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual SPDataCacheItemVersion Put(string key, object value, TimeSpan itemTTL, string regionName)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		if (itemTTL <= TimeSpan.Zero)
		{
			throw new ArgumentException("itemTTL is null or invalid.");
		}
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.Put(key, (object)array, itemTTL, AugmentRegionName(regionName));
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "Put", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "Put", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "Put", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual SPDataCacheItemVersion Put(string key, object value, SPDataCacheItemVersion oldVersion, TimeSpan itemTTL, string regionName)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		if (itemTTL <= TimeSpan.Zero)
		{
			throw new ArgumentException("itemTTL is null or invalid.");
		}
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.Put(key, (object)array, oldVersion.SPCacheItemVersion, itemTTL, AugmentRegionName(regionName));
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "Put", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "Put", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "Put", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual SPDataCacheItemVersion Put(string key, object value, IEnumerable<string> tags, string regionName)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		if (tags == null)
		{
			throw new ArgumentException("tags is null.");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.Put(key, (object)array, _timeToLive, GetDataCacheTags(tags), AugmentRegionName(regionName));
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "Put", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "Put", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "Put", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual SPDataCacheItemVersion Put(string key, object value, SPDataCacheItemVersion oldVersion, IEnumerable<string> tags, string regionName)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		if (tags == null)
		{
			throw new ArgumentException("tags is null.");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.Put(key, (object)array, oldVersion.SPCacheItemVersion, _timeToLive, GetDataCacheTags(tags), AugmentRegionName(regionName));
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "Put", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "Put", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "Put", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual SPDataCacheItemVersion Put(string key, object value, TimeSpan itemTTL, IEnumerable<string> tags, string regionName)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		if (itemTTL <= TimeSpan.Zero)
		{
			throw new ArgumentException("itemTTL is null or invalid.");
		}
		if (tags == null)
		{
			throw new ArgumentException("tags is null.");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.Put(key, (object)array, itemTTL, GetDataCacheTags(tags), AugmentRegionName(regionName));
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "Put", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "Put", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "Put", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual SPDataCacheItemVersion Put(string key, object value, SPDataCacheItemVersion oldVersion, TimeSpan itemTTL, IEnumerable<string> tags, string regionName)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		if (itemTTL <= TimeSpan.Zero)
		{
			throw new ArgumentException("itemTTL is null or invalid.");
		}
		if (tags == null)
		{
			throw new ArgumentException("tags is null.");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.Put(key, (object)array, oldVersion.SPCacheItemVersion, itemTTL, GetDataCacheTags(tags), AugmentRegionName(regionName));
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "Put", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "Put", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "Put", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual T GetObject<T>(string key, string regionName)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			object obj = _dataCachePointer.Get(key, AugmentRegionName(regionName));
			if (obj == null)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, 0, (CacheOperation)2, "GetObject", val);
				return default(T);
			}
			SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, ((byte[])obj).Length, (CacheOperation)0, "GetObject", val);
			return SPDistributedCacheUtils.PostProcessData<T>(_secretKey, obj, _encryptData);
		}
		catch (Exception ex)
		{
			SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, 0, (CacheOperation)3, "GetObject", 1, 0, val, ex.ToString());
			throw SPDistributedCacheUtils.HandleException(ex, "GetObject", _isDedicatedCache ? _name : ClassType.FullName);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual T GetObject<T>(string key, out SPDataCacheItemVersion cacheItemVersion, string regionName)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			DataCacheItemVersion val2 = default(DataCacheItemVersion);
			object obj = _dataCachePointer.Get(key, ref val2, AugmentRegionName(regionName));
			cacheItemVersion = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
			if (obj == null)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, 0, (CacheOperation)2, "GetObject", val);
				return default(T);
			}
			SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, ((byte[])obj).Length, (CacheOperation)0, "GetObject", val);
			return SPDistributedCacheUtils.PostProcessData<T>(_secretKey, obj, _encryptData);
		}
		catch (Exception ex)
		{
			SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, 0, (CacheOperation)3, "GetObject", 1, 0, val, ex.ToString());
			throw SPDistributedCacheUtils.HandleException(ex, "GetObject", _isDedicatedCache ? _name : ClassType.FullName);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual T GetAndLock<T>(string key, TimeSpan timeout, out SPDataCacheLockHandle spLockHandle, string regionName)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		if (timeout <= TimeSpan.Zero)
		{
			throw new ArgumentException("timeout is null or invalid.");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			DataCacheLockHandle dataCacheLockHandle = default(DataCacheLockHandle);
			object andLock = _dataCachePointer.GetAndLock(key, timeout, ref dataCacheLockHandle, AugmentRegionName(regionName));
			spLockHandle = new SPDataCacheLockHandle(dataCacheLockHandle);
			if (andLock == null)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, 0, (CacheOperation)2, "GetAndLock", val);
				return default(T);
			}
			SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, ((byte[])andLock).Length, (CacheOperation)0, "GetAndLock", val);
			return SPDistributedCacheUtils.PostProcessData<T>(_secretKey, andLock, _encryptData);
		}
		catch (Exception ex)
		{
			SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, 0, (CacheOperation)3, "GetAndLock", 1, 0, val, ex.ToString());
			throw SPDistributedCacheUtils.HandleException(ex, "GetObject", _isDedicatedCache ? _name : ClassType.FullName);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual T GetAndLock<T>(string key, TimeSpan timeout, out SPDataCacheLockHandle spLockHandle, string regionName, bool forceLock)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (timeout <= TimeSpan.Zero)
		{
			throw new ArgumentException("timeout is null or invalid.");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			DataCacheLockHandle dataCacheLockHandle = default(DataCacheLockHandle);
			object andLock = _dataCachePointer.GetAndLock(key, timeout, ref dataCacheLockHandle, AugmentRegionName(regionName), forceLock);
			spLockHandle = new SPDataCacheLockHandle(dataCacheLockHandle);
			if (andLock == null)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, 0, (CacheOperation)2, "GetAndLock", val);
				return default(T);
			}
			SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, ((byte[])andLock).Length, (CacheOperation)0, "GetAndLock", val);
			return SPDistributedCacheUtils.PostProcessData<T>(_secretKey, andLock, _encryptData);
		}
		catch (Exception ex)
		{
			SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, 0, (CacheOperation)3, "GetAndLock", 1, 0, val, ex.ToString());
			throw SPDistributedCacheUtils.HandleException(ex, "GetAndLock", _isDedicatedCache ? _name : ClassType.FullName);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual SPDataCacheItemVersion PutAndUnlock(string key, object value, SPDataCacheLockHandle spLockHandle, string regionName)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		if (spLockHandle == null)
		{
			throw new ArgumentException("spLockHandle is null or invalid.");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.PutAndUnlock(key, (object)array, spLockHandle.SPCacheLockHandle, _timeToLive, AugmentRegionName(regionName));
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "PutAndUnlock", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "PutAndUnlock", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "PutAndUnlock", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual SPDataCacheItemVersion PutAndUnlock(string key, object value, SPDataCacheLockHandle spLockHandle, IEnumerable<string> tags, string regionName)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		if (spLockHandle == null)
		{
			throw new ArgumentException("spLockHandle is null or invalid.");
		}
		if (tags == null)
		{
			throw new ArgumentException("tags is null.");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.PutAndUnlock(key, (object)array, spLockHandle.SPCacheLockHandle, _timeToLive, GetDataCacheTags(tags), AugmentRegionName(regionName));
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "PutAndUnlock", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "PutAndUnlock", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "PutAndUnlock", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual SPDataCacheItemVersion PutAndUnlock(string key, object value, SPDataCacheLockHandle spLockHandle, TimeSpan itemTTL, string regionName)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		if (spLockHandle == null)
		{
			throw new ArgumentException("spLockHandle is null or invalid.");
		}
		if (itemTTL <= TimeSpan.Zero)
		{
			throw new ArgumentException("itemTTL is null or invalid.");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.PutAndUnlock(key, (object)array, spLockHandle.SPCacheLockHandle, itemTTL, AugmentRegionName(regionName));
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "PutAndUnlock", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "PutAndUnlock", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "PutAndUnlock", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual SPDataCacheItemVersion PutAndUnlock(string key, object value, SPDataCacheLockHandle spLockHandle, TimeSpan itemTTL, IEnumerable<string> tags, string regionName)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (value == null)
		{
			throw new ArgumentException("value is null.");
		}
		if (!SPDistributedCacheUtils.IsSerializable(value))
		{
			throw new SPDistributedCachedObjectNotSerializableException("value is not serializable.");
		}
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		if (spLockHandle == null)
		{
			throw new ArgumentException("spLockHandle is null or invalid.");
		}
		if (itemTTL <= TimeSpan.Zero)
		{
			throw new ArgumentException("itemTTL is null or invalid.");
		}
		if (tags == null)
		{
			throw new ArgumentException("tags is null.");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			byte[] array = SPDistributedCacheUtils.PreProcessData(_secretKey, value, _encryptData);
			try
			{
				DataCacheItemVersion val2 = _dataCachePointer.PutAndUnlock(key, (object)array, spLockHandle.SPCacheLockHandle, itemTTL, GetDataCacheTags(tags), AugmentRegionName(regionName));
				SPDataCacheItemVersion result = ((val2 == (DataCacheItemVersion)null) ? null : new SPDataCacheItemVersion(val2));
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)1, "PutAndUnlock", val);
				return result;
			}
			catch (Exception ex)
			{
				SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, array.Length, (CacheOperation)4, "PutAndUnlock", 1, 0, val, ex.ToString());
				throw SPDistributedCacheUtils.HandleException(ex, "PutAndUnlock", _isDedicatedCache ? _name : ClassType.FullName);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual void ResetObjectTimeout(string key, TimeSpan newTimeout, string regionName)
	{
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		if (newTimeout <= TimeSpan.Zero)
		{
			throw new ArgumentException("newTimeout is null or invalid.");
		}
		try
		{
			_dataCachePointer.ResetObjectTimeout(key, newTimeout, AugmentRegionName(regionName));
		}
		catch (Exception ex)
		{
			throw SPDistributedCacheUtils.HandleException(ex, "ResetObjectTimeout", _isDedicatedCache ? _name : ClassType.FullName);
		}
	}

	internal virtual bool Remove(string key, string regionName)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("key is null or empty.");
		}
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		try
		{
			SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, 0, (CacheOperation)1, "Remove", val);
			return _dataCachePointer.Remove(key, AugmentRegionName(regionName));
		}
		catch (Exception ex)
		{
			SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, key, 0, (CacheOperation)4, "Remove", 1, 0, val, ex.ToString());
			throw SPDistributedCacheUtils.HandleException(ex, "Remove", _isDedicatedCache ? _name : ClassType.FullName);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal virtual IEnumerable<KeyValuePair<string, T>> BulkGet<T>(IEnumerable<string> keys, string regionName)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		if (keys == null)
		{
			throw new ArgumentException("keys is null.");
		}
		int num = keys.Count();
		if (num == 0)
		{
			return null;
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		checked
		{
			try
			{
				int num2 = 0;
				int num3 = 0;
				try
				{
					IEnumerable<KeyValuePair<string, object>> enumerable = _dataCachePointer.BulkGet(keys, AugmentRegionName(regionName));
					if (enumerable == null || enumerable.Count() == 0)
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, string.Empty, 0, (CacheOperation)2, "BulkGet", num, 0, val);
					}
					else
					{
						foreach (KeyValuePair<string, object> item in enumerable)
						{
							if (item.Value is byte[] array)
							{
								num3++;
								num2 += array.Length;
							}
						}
						SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, string.Empty, num2, (CacheOperation)0, "BulkGet", num, num3, val);
					}
					return SPDistributedCacheUtils.PostProcessBulkData<T>(_secretKey, enumerable, _encryptData);
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, string.Empty, 0, (CacheOperation)3, "BulkGet", num, 0, val, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "BulkGet", _isDedicatedCache ? _name : ClassType.FullName);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	internal virtual IEnumerable<KeyValuePair<string, T>> GetObjectsInRegion<T>(string regionName)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		checked
		{
			try
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				try
				{
					Dictionary<string, T> dictionary = new Dictionary<string, T>();
					IEnumerable<KeyValuePair<string, object>> objectsInRegion = _dataCachePointer.GetObjectsInRegion(AugmentRegionName(regionName));
					if (objectsInRegion == null)
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, regionName, 0, (CacheOperation)2, "GetObjectsInRegion", 1, 0, val);
					}
					else
					{
						foreach (KeyValuePair<string, object> item in objectsInRegion)
						{
							num3++;
							if (item.Value is byte[] array)
							{
								num2++;
								num += array.Length;
								if (!dictionary.ContainsKey(item.Key))
								{
									dictionary.Add(item.Key, SPDistributedCacheUtils.PostProcessData<T>(_secretKey, item.Value, _encryptData));
								}
							}
						}
						SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, regionName, num, (CacheOperation)0, "GetObjectsInRegion", num3, num2, val);
					}
					return dictionary;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, regionName, 0, (CacheOperation)3, "GetObjectsInRegion", 0, 0, val, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "GetObjectsInRegion", _isDedicatedCache ? _name : ClassType.FullName);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	internal virtual IEnumerable<KeyValuePair<string, T>> GetObjectsByAnyTag<T>(IEnumerable<string> tags, string regionName, int numberOfObjectsRequestedPerTag)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		if (numberOfObjectsRequestedPerTag == 0)
		{
			throw new ArgumentException("numberOfObjectsRequestedPerTag can not be 0.");
		}
		if (numberOfObjectsRequestedPerTag <= -1)
		{
			return GetObjectsByAnyTag<T>(tags, regionName);
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		checked
		{
			try
			{
				int num = 0;
				int num2 = 0;
				Dictionary<string, T> dictionary = null;
				try
				{
					IEnumerable<KeyValuePair<string, object>> objectsByAnyTag = _dataCachePointer.GetObjectsByAnyTag(GetDataCacheTags(tags), AugmentRegionName(regionName));
					if (objectsByAnyTag == null)
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, string.Empty, 0, (CacheOperation)2, "GetObjectsByAnyTag", 1, 0, val);
					}
					else
					{
						dictionary = new Dictionary<string, T>();
						int num3 = 0;
						foreach (KeyValuePair<string, object> item in objectsByAnyTag)
						{
							if (num3 >= numberOfObjectsRequestedPerTag)
							{
								break;
							}
							num3++;
							if (item.Value is byte[] array)
							{
								num2++;
								num += array.Length;
								if (!dictionary.ContainsKey(item.Key))
								{
									dictionary.Add(item.Key, SPDistributedCacheUtils.PostProcessData<T>(_secretKey, item.Value, _encryptData));
								}
							}
						}
						SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, string.Empty, num, (CacheOperation)0, "GetObjectsByAnyTag", numberOfObjectsRequestedPerTag, num2, val);
					}
					return dictionary;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, string.Empty, 0, (CacheOperation)3, "GetObjectsByAnyTag", 1, 0, val, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "GetObjectsInRegion", _isDedicatedCache ? _name : ClassType.FullName);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	internal virtual IEnumerable<KeyValuePair<string, T>> GetObjectsByAnyTag<T>(IEnumerable<string> tags, string regionName)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		if (string.IsNullOrEmpty(regionName))
		{
			throw new ArgumentException("regionName is null or empty.");
		}
		if (tags == null)
		{
			throw new ArgumentException("tags is null .");
		}
		SPDistributedCacheTelemetryData val = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled());
		checked
		{
			try
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				try
				{
					Dictionary<string, T> dictionary = new Dictionary<string, T>();
					IEnumerable<KeyValuePair<string, object>> objectsByAnyTag = _dataCachePointer.GetObjectsByAnyTag(GetDataCacheTags(tags), AugmentRegionName(regionName));
					if (objectsByAnyTag == null)
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, string.Empty, 0, (CacheOperation)2, "GetObjectsByAnyTag", 1, 0, val);
					}
					else
					{
						foreach (KeyValuePair<string, object> item in objectsByAnyTag)
						{
							num3++;
							if (item.Value is byte[] array)
							{
								num2++;
								num += array.Length;
								if (!dictionary.ContainsKey(item.Key))
								{
									dictionary.Add(item.Key, SPDistributedCacheUtils.PostProcessData<T>(_secretKey, item.Value, _encryptData));
								}
							}
						}
						SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, string.Empty, num, (CacheOperation)0, "GetObjectsByAnyTag", num3, num2, val);
					}
					return dictionary;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(_isDedicatedCache ? _name : ClassType.FullName, string.Empty, 0, (CacheOperation)3, "GetObjectsByAnyTag", 1, 0, val, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "GetObjectsInRegion", _isDedicatedCache ? _name : ClassType.FullName);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	internal virtual IEnumerable<SPDistributedCachedObjectsByTagsInRegion<T>> GetObjectsByAnyTag<T>(IEnumerable<SPDistributedCacheTagsRegionPair> tagsInRegion, int numberOfObjectsRequestedPerTag)
	{
		if (numberOfObjectsRequestedPerTag == 0)
		{
			throw new ArgumentException("numberOfObjectsRequestedPerTag can not be 0.");
		}
		if (numberOfObjectsRequestedPerTag <= -1)
		{
			return GetObjectsByAnyTag<T>(tagsInRegion);
		}
		List<SPDistributedCacheTagsRegionPair> list = new List<SPDistributedCacheTagsRegionPair>();
		foreach (SPDistributedCacheTagsRegionPair item in tagsInRegion)
		{
			item.AugmentedRegion = AugmentRegionName(item.Region);
			list.Add(item);
		}
		try
		{
			SPDistibutedCacheBulkGetHelper<T> sPDistibutedCacheBulkGetHelper = new SPDistibutedCacheBulkGetHelper<T>(_secretKey, _encryptData, _dataCachePointer, _isDedicatedCache ? _name : ClassType.FullName);
			return sPDistibutedCacheBulkGetHelper.BulkGetByAnyTag(list, numberOfObjectsRequestedPerTag, typeof(T));
		}
		catch (Exception ex)
		{
			throw SPDistributedCacheUtils.HandleException(ex, "GetObjectsByAnyTag", _isDedicatedCache ? _name : ClassType.FullName);
		}
	}

	internal virtual IEnumerable<SPDistributedCachedObjectsByTagsInRegion<T>> GetObjectsByAnyTag<T>(IEnumerable<SPDistributedCacheTagsRegionPair> tagsInRegion)
	{
		if (tagsInRegion == null || tagsInRegion.Count() == 0)
		{
			throw new ArgumentException("tagsInRegion is null or empty.");
		}
		List<SPDistributedCacheTagsRegionPair> list = new List<SPDistributedCacheTagsRegionPair>();
		foreach (SPDistributedCacheTagsRegionPair item in tagsInRegion)
		{
			item.AugmentedRegion = AugmentRegionName(item.Region);
			list.Add(item);
		}
		try
		{
			SPDistibutedCacheBulkGetHelper<T> sPDistibutedCacheBulkGetHelper = new SPDistibutedCacheBulkGetHelper<T>(_secretKey, _encryptData, _dataCachePointer, _isDedicatedCache ? _name : ClassType.FullName);
			return sPDistibutedCacheBulkGetHelper.BulkGetByAnyTag(list);
		}
		catch (Exception ex)
		{
			throw SPDistributedCacheUtils.HandleException(ex, "GetObjectsByAnyTag", _isDedicatedCache ? _name : ClassType.FullName);
		}
	}

	private bool IsSharedCacheContainer()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)_containerType == 0;
	}

	private string AugmentKey(string key)
	{
		if (string.IsNullOrEmpty(AdditionalMarker))
		{
			if (IsSharedCacheContainer())
			{
				return ClassType.FullName + "_" + key;
			}
			return key;
		}
		if (IsSharedCacheContainer())
		{
			return ClassType.FullName + "_" + key + "_" + AdditionalMarker;
		}
		return key + "_" + AdditionalMarker;
	}

	private string AugmentRegionName(string regionName)
	{
		if (IsSharedCacheContainer())
		{
			return ClassType.Name + "_" + regionName;
		}
		return regionName;
	}

	private IEnumerable<DataCacheTag> GetDataCacheTags(IEnumerable<string> tags)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		List<DataCacheTag> list = new List<DataCacheTag>();
		foreach (string tag in tags)
		{
			list.Add(new DataCacheTag(tag));
		}
		return list;
	}
}
