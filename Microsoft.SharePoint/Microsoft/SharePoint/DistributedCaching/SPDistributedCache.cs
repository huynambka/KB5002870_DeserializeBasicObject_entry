using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.ApplicationServer.Caching;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.DistributedCaching.Utilities;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x020002A8 RID: 680
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	internal abstract class SPDistributedCache
	{
		// Token: 0x060021B5 RID: 8629 RVA: 0x001DCDC8 File Offset: 0x001DAFC8
		protected SPDistributedCache(string name, TimeSpan timeToLive, SPDistributedCacheContainerType containerType, bool encryptData)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentException("name is null or empty.");
			}
			if (timeToLive <= TimeSpan.Zero)
			{
				throw new ArgumentException("timeToLive is null or invalid.");
			}
			this._name = name;
			this._timeToLive = timeToLive;
			this._encryptData = encryptData;
			this._containerType = containerType;
			SPDistributedCachePointerWrapper spdistributedCachePointerWrapper = new SPDistributedCachePointerWrapper(containerType);
			this._dataCachePointer = spdistributedCachePointerWrapper.DataCachePointer;
			if (this.IsSharedCacheContainer())
			{
				this._isDedicatedCache = false;
			}
			else
			{
				this._isDedicatedCache = true;
			}
			SPDistributedCacheClusterInfoManager local = SPDistributedCacheClusterInfoManager.Local;
			if (local == null)
			{
				ULS.SendTraceTag(7611868U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPDistributedCachePointerWrapper::InitializeDataCacheFactory - SPDistributedCacheClusterInfoManager is null.");
				throw new InvalidOperationException("SPDistributedCacheClusterInfoManager is null.");
			}
			SPDistributedCacheClusterInfo spdistributedCacheClusterInfo = local.GetSPDistributedCacheClusterInfo(SPDistributedCacheClusterConfigHelper.SPDistributedCacheClusterName);
			if (spdistributedCacheClusterInfo == null)
			{
				ULS.SendTraceTag(7611869U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "SPDistributedCacheClusterInfo is null.");
				throw new InvalidOperationException("SPDistributedCacheClusterInfo is null.");
			}
			if (spdistributedCacheClusterInfo.IsDataCacheSecurityEnabled)
			{
				this._encryptData = encryptData;
			}
			else
			{
				this._encryptData = true;
			}
			if (spdistributedCacheClusterInfo.SecretKey != null)
			{
				this._secretKey = spdistributedCacheClusterInfo.SecretKey;
				ULS.SendTraceTag(7611870U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Verbose, "SPDistributedCache is using SPSecureCredentials.");
				return;
			}
			this._secretKey = SPFarm.Local.Id.ToByteArray();
			ULS.SendTraceTag(7611871U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.High, "SPDistributedCache is *NOT* using SPSecureCredentials.");
		}

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x060021B6 RID: 8630
		internal abstract Type ClassType { get; }

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x060021B7 RID: 8631 RVA: 0x001DCF26 File Offset: 0x001DB126
		internal virtual string AdditionalMarker
		{
			get
			{
				return "";
			}
		}

		// Token: 0x060021B8 RID: 8632 RVA: 0x001DCF30 File Offset: 0x001DB130
		internal virtual SPDataCacheItemVersion Add(string key, object value)
		{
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
			string text = this.AugmentKey(key);
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.Add(text, array, this._timeToLive);
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "Add", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "Add", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "Add", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021B9 RID: 8633 RVA: 0x001DD078 File Offset: 0x001DB278
		internal virtual SPDataCacheItemVersion Add(string key, object value, TimeSpan itemTTL)
		{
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
			string text = this.AugmentKey(key);
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.Add(text, array, itemTTL);
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "Add", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "Add", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "Add", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021BA RID: 8634 RVA: 0x001DD1D4 File Offset: 0x001DB3D4
		internal virtual bool IsInCache(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentException("key is null or empty.");
			}
			string text = this.AugmentKey(key);
			bool flag;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				try
				{
					object obj = this._dataCachePointer.Get(text);
					byte[] array = obj as byte[];
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, (array == null) ? 0 : array.Length, (array == null) ? CacheOperation.Miss : CacheOperation.Read, "IsInCache", spdistributedCacheTelemetryData);
					flag = obj != null;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, 0, CacheOperation.WriteFailure, "IsInCache", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "IsInCache", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return flag;
		}

		// Token: 0x060021BB RID: 8635 RVA: 0x001DD2E4 File Offset: 0x001DB4E4
		internal virtual SPDataCacheItemVersion Put(string key, object value)
		{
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
			string text = this.AugmentKey(key);
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.Put(text, array, this._timeToLive);
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "Put", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "Put", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "Put", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021BC RID: 8636 RVA: 0x001DD42C File Offset: 0x001DB62C
		internal virtual SPDataCacheItemVersion Put(string key, object value, TimeSpan itemTTL)
		{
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
			string text = this.AugmentKey(key);
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.Put(text, array, itemTTL);
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "Put", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "Put", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "Put", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021BD RID: 8637 RVA: 0x001DD588 File Offset: 0x001DB788
		internal virtual SPDataCacheItemVersion Put(string key, object value, SPDataCacheItemVersion oldVersion)
		{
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
			string text = this.AugmentKey(key);
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.Put(text, array, oldVersion.SPCacheItemVersion, this._timeToLive);
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "Put", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "Put", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "Put", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021BE RID: 8638 RVA: 0x001DD6D4 File Offset: 0x001DB8D4
		internal virtual SPDataCacheItemVersion Put(string key, object value, SPDataCacheItemVersion oldVersion, TimeSpan itemTTL)
		{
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
			string text = this.AugmentKey(key);
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.Put(text, array, oldVersion.SPCacheItemVersion, itemTTL);
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "Put", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "Put", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "Put", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021BF RID: 8639 RVA: 0x001DD838 File Offset: 0x001DBA38
		internal virtual T GetObject<T>(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentException("key is null or empty.");
			}
			string text = this.AugmentKey(key);
			T t;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				try
				{
					object obj = this._dataCachePointer.Get(text);
					if (obj == null)
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, 0, CacheOperation.Miss, "GetObject", spdistributedCacheTelemetryData);
						t = default(T);
					}
					else
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, ((byte[])obj).Length, CacheOperation.Read, "GetObject", spdistributedCacheTelemetryData);
						t = SPDistributedCacheUtils.PostProcessData<T>(this._secretKey, obj, this._encryptData);
					}
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, 0, CacheOperation.ReadFailure, "GetObject", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "GetObject", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return t;
		}

		// Token: 0x060021C0 RID: 8640 RVA: 0x001DD97C File Offset: 0x001DBB7C
		internal virtual T GetObject<T>(string key, out SPDataCacheItemVersion cacheItemVersion)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentException("key is null or empty.");
			}
			string text = this.AugmentKey(key);
			T t;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				try
				{
					DataCacheItemVersion dataCacheItemVersion;
					object obj = this._dataCachePointer.Get(text, out dataCacheItemVersion);
					cacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					if (obj == null)
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, 0, CacheOperation.Miss, "GetObject", spdistributedCacheTelemetryData);
						t = default(T);
					}
					else
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, ((byte[])obj).Length, CacheOperation.Read, "GetObject", spdistributedCacheTelemetryData);
						t = SPDistributedCacheUtils.PostProcessData<T>(this._secretKey, obj, this._encryptData);
					}
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, 0, CacheOperation.ReadFailure, "GetObject", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "GetObject", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return t;
		}

		// Token: 0x060021C1 RID: 8641 RVA: 0x001DDAF4 File Offset: 0x001DBCF4
		internal virtual bool Remove(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentException("key is null or empty.");
			}
			string text = this.AugmentKey(key);
			bool flag;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				try
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, 0, CacheOperation.Write, "Remove", spdistributedCacheTelemetryData);
					flag = this._dataCachePointer.Remove(text);
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, 0, CacheOperation.WriteFailure, "Remove", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "Remove", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return flag;
		}

		// Token: 0x060021C2 RID: 8642 RVA: 0x001DDBE0 File Offset: 0x001DBDE0
		internal virtual T GetAndLock<T>(string key, TimeSpan timeout, out SPDataCacheLockHandle spLockHandle)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentException("key is null or empty.");
			}
			if (timeout <= TimeSpan.Zero)
			{
				throw new ArgumentException("timeout is null or invalid.");
			}
			string text = this.AugmentKey(key);
			T t;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				try
				{
					DataCacheLockHandle dataCacheLockHandle;
					object andLock = this._dataCachePointer.GetAndLock(text, timeout, out dataCacheLockHandle);
					spLockHandle = new SPDataCacheLockHandle(dataCacheLockHandle);
					if (andLock == null)
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, 0, CacheOperation.Miss, "GetAndLock", spdistributedCacheTelemetryData);
						t = default(T);
					}
					else
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, ((byte[])andLock).Length, CacheOperation.Read, "GetAndLock", spdistributedCacheTelemetryData);
						t = SPDistributedCacheUtils.PostProcessData<T>(this._secretKey, andLock, this._encryptData);
					}
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, 0, CacheOperation.ReadFailure, "GetAndLock", spdistributedCacheTelemetryData);
					throw SPDistributedCacheUtils.HandleException(ex, "GetAndLock", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return t;
		}

		// Token: 0x060021C3 RID: 8643 RVA: 0x001DDD44 File Offset: 0x001DBF44
		internal virtual T GetAndLock<T>(string key, TimeSpan timeout, out SPDataCacheLockHandle spLockHandle, bool forceLock)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentException("key is null or empty.");
			}
			if (timeout <= TimeSpan.Zero)
			{
				throw new ArgumentException("timeout is null or invalid.");
			}
			string text = this.AugmentKey(key);
			T t;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				try
				{
					DataCacheLockHandle dataCacheLockHandle;
					object andLock = this._dataCachePointer.GetAndLock(text, timeout, out dataCacheLockHandle, forceLock);
					spLockHandle = new SPDataCacheLockHandle(dataCacheLockHandle);
					if (andLock == null)
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, 0, CacheOperation.Miss, "GetAndLock", spdistributedCacheTelemetryData);
						t = default(T);
					}
					else
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, ((byte[])andLock).Length, CacheOperation.Read, "GetAndLock", spdistributedCacheTelemetryData);
						t = SPDistributedCacheUtils.PostProcessData<T>(this._secretKey, andLock, this._encryptData);
					}
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, 0, CacheOperation.ReadFailure, "GetAndLock", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "GetAndLock", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return t;
		}

		// Token: 0x060021C4 RID: 8644 RVA: 0x001DDEB0 File Offset: 0x001DC0B0
		internal virtual SPDataCacheItemVersion PutAndUnlock(string key, object value, SPDataCacheLockHandle spLockHandle)
		{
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
			string text = this.AugmentKey(key);
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.PutAndUnlock(text, array, spLockHandle.SPCacheLockHandle, this._timeToLive);
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "PutAndUnlock", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "PutAndUnlock", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "PutAndUnlock", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021C5 RID: 8645 RVA: 0x001DE00C File Offset: 0x001DC20C
		internal virtual SPDataCacheItemVersion PutAndUnlock(string key, object value, SPDataCacheLockHandle spLockHandle, TimeSpan itemTTL)
		{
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
			string text = this.AugmentKey(key);
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.PutAndUnlock(text, array, spLockHandle.SPCacheLockHandle, itemTTL);
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "PutAndUnlock", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "PutAndUnlock", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "PutAndUnlock", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021C6 RID: 8646 RVA: 0x001DE17C File Offset: 0x001DC37C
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
			string text = this.AugmentKey(key);
			try
			{
				this._dataCachePointer.ResetObjectTimeout(text, newTimeout);
			}
			catch (Exception ex)
			{
				throw SPDistributedCacheUtils.HandleException(ex, "ResetObjectTimeout", this._isDedicatedCache ? this._name : this.ClassType.FullName);
			}
		}

		// Token: 0x060021C7 RID: 8647 RVA: 0x001DE204 File Offset: 0x001DC404
		internal virtual IEnumerable<KeyValuePair<string, T>> BulkGet<T>(IEnumerable<string> keys)
		{
			if (keys == null)
			{
				throw new ArgumentException("keys is null.");
			}
			if (keys.Count<string>() == 0)
			{
				return null;
			}
			List<string> list = new List<string>();
			foreach (string text in keys)
			{
				list.Add(this.AugmentKey(text));
			}
			IEnumerable<KeyValuePair<string, T>> enumerable;
			try
			{
				SPDistibutedCacheBulkGetHelper<T> spdistibutedCacheBulkGetHelper = new SPDistibutedCacheBulkGetHelper<T>(this._secretKey, this._encryptData, this._dataCachePointer, this._isDedicatedCache ? this._name : this.ClassType.FullName);
				enumerable = spdistibutedCacheBulkGetHelper.BulkGet(keys.ToList<string>(), list);
			}
			catch (Exception ex)
			{
				throw SPDistributedCacheUtils.HandleException(ex, "BulkGet", this._isDedicatedCache ? this._name : this.ClassType.FullName);
			}
			return enumerable;
		}

		// Token: 0x060021C8 RID: 8648 RVA: 0x001DE2F4 File Offset: 0x001DC4F4
		internal virtual bool CreateRegion(string regionName)
		{
			if (string.IsNullOrEmpty(regionName))
			{
				throw new ArgumentException("regionName is null or empty.");
			}
			bool flag;
			try
			{
				flag = this._dataCachePointer.CreateRegion(this.AugmentRegionName(regionName));
			}
			catch (Exception ex)
			{
				throw SPDistributedCacheUtils.HandleException(ex, "CreateRegion", this._isDedicatedCache ? this._name : this.ClassType.FullName);
			}
			return flag;
		}

		// Token: 0x060021C9 RID: 8649 RVA: 0x001DE364 File Offset: 0x001DC564
		internal virtual bool RemoveRegion(string regionName)
		{
			if (string.IsNullOrEmpty(regionName))
			{
				throw new ArgumentException("regionName is null or empty.");
			}
			bool flag;
			try
			{
				flag = this._dataCachePointer.RemoveRegion(this.AugmentRegionName(regionName));
			}
			catch (Exception ex)
			{
				throw SPDistributedCacheUtils.HandleException(ex, "RemoveRegion", this._isDedicatedCache ? this._name : this.ClassType.FullName);
			}
			return flag;
		}

		// Token: 0x060021CA RID: 8650 RVA: 0x001DE3D4 File Offset: 0x001DC5D4
		internal virtual void ClearRegion(string regionName)
		{
			if (string.IsNullOrEmpty(regionName))
			{
				throw new ArgumentException("regionName is null or empty.");
			}
			try
			{
				this._dataCachePointer.ClearRegion(this.AugmentRegionName(regionName));
			}
			catch (Exception ex)
			{
				throw SPDistributedCacheUtils.HandleException(ex, "ClearRegion", this._isDedicatedCache ? this._name : this.ClassType.FullName);
			}
		}

		// Token: 0x060021CB RID: 8651 RVA: 0x001DE440 File Offset: 0x001DC640
		internal virtual SPDataCacheItemVersion Add(string key, object value, string regionName)
		{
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
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.Add(key, array, this._timeToLive, this.AugmentRegionName(regionName));
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "Add", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "Add", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "Add", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021CC RID: 8652 RVA: 0x001DE598 File Offset: 0x001DC798
		internal virtual SPDataCacheItemVersion Add(string key, object value, TimeSpan itemTTL, string regionName)
		{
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
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.Add(key, array, this._timeToLive, this.AugmentRegionName(regionName));
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "Add", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "Add", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "Add", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021CD RID: 8653 RVA: 0x001DE708 File Offset: 0x001DC908
		internal virtual SPDataCacheItemVersion Add(string key, object value, IEnumerable<string> tags, string regionName)
		{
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
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.Add(key, array, this._timeToLive, this.GetDataCacheTags(tags), this.AugmentRegionName(regionName));
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "Add", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "Add", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "Add", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021CE RID: 8654 RVA: 0x001DE878 File Offset: 0x001DCA78
		internal virtual SPDataCacheItemVersion Add(string key, object value, TimeSpan itemTTL, IEnumerable<string> tags, string regionName)
		{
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
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.Add(key, array, itemTTL, this.GetDataCacheTags(tags), this.AugmentRegionName(regionName));
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "Add", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "Add", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "Add", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021CF RID: 8655 RVA: 0x001DE9FC File Offset: 0x001DCBFC
		internal virtual SPDataCacheItemVersion Put(string key, object value, string regionName)
		{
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
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.Put(key, array, this._timeToLive, this.AugmentRegionName(regionName));
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "Put", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "Put", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "Put", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021D0 RID: 8656 RVA: 0x001DEB54 File Offset: 0x001DCD54
		internal virtual SPDataCacheItemVersion Put(string key, object value, SPDataCacheItemVersion oldVersion, string regionName)
		{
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
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.Put(key, array, oldVersion.SPCacheItemVersion, this._timeToLive, this.AugmentRegionName(regionName));
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "Put", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "Put", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "Put", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021D1 RID: 8657 RVA: 0x001DECB4 File Offset: 0x001DCEB4
		internal virtual SPDataCacheItemVersion Put(string key, object value, TimeSpan itemTTL, string regionName)
		{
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
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.Put(key, array, itemTTL, this.AugmentRegionName(regionName));
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "Put", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "Put", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "Put", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021D2 RID: 8658 RVA: 0x001DEE20 File Offset: 0x001DD020
		internal virtual SPDataCacheItemVersion Put(string key, object value, SPDataCacheItemVersion oldVersion, TimeSpan itemTTL, string regionName)
		{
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
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.Put(key, array, oldVersion.SPCacheItemVersion, itemTTL, this.AugmentRegionName(regionName));
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "Put", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "Put", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "Put", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021D3 RID: 8659 RVA: 0x001DEF94 File Offset: 0x001DD194
		internal virtual SPDataCacheItemVersion Put(string key, object value, IEnumerable<string> tags, string regionName)
		{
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
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.Put(key, array, this._timeToLive, this.GetDataCacheTags(tags), this.AugmentRegionName(regionName));
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "Put", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "Put", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "Put", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021D4 RID: 8660 RVA: 0x001DF104 File Offset: 0x001DD304
		internal virtual SPDataCacheItemVersion Put(string key, object value, SPDataCacheItemVersion oldVersion, IEnumerable<string> tags, string regionName)
		{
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
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.Put(key, array, oldVersion.SPCacheItemVersion, this._timeToLive, this.GetDataCacheTags(tags), this.AugmentRegionName(regionName));
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "Put", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "Put", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "Put", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021D5 RID: 8661 RVA: 0x001DF27C File Offset: 0x001DD47C
		internal virtual SPDataCacheItemVersion Put(string key, object value, TimeSpan itemTTL, IEnumerable<string> tags, string regionName)
		{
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
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.Put(key, array, itemTTL, this.GetDataCacheTags(tags), this.AugmentRegionName(regionName));
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "Put", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "Put", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "Put", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021D6 RID: 8662 RVA: 0x001DF400 File Offset: 0x001DD600
		internal virtual SPDataCacheItemVersion Put(string key, object value, SPDataCacheItemVersion oldVersion, TimeSpan itemTTL, IEnumerable<string> tags, string regionName)
		{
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
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.Put(key, array, oldVersion.SPCacheItemVersion, itemTTL, this.GetDataCacheTags(tags), this.AugmentRegionName(regionName));
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "Put", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "Put", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "Put", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021D7 RID: 8663 RVA: 0x001DF58C File Offset: 0x001DD78C
		internal virtual T GetObject<T>(string key, string regionName)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentException("key is null or empty.");
			}
			if (string.IsNullOrEmpty(regionName))
			{
				throw new ArgumentException("regionName is null or empty.");
			}
			T t;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				try
				{
					object obj = this._dataCachePointer.Get(key, this.AugmentRegionName(regionName));
					if (obj == null)
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, 0, CacheOperation.Miss, "GetObject", spdistributedCacheTelemetryData);
						t = default(T);
					}
					else
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, ((byte[])obj).Length, CacheOperation.Read, "GetObject", spdistributedCacheTelemetryData);
						t = SPDistributedCacheUtils.PostProcessData<T>(this._secretKey, obj, this._encryptData);
					}
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, 0, CacheOperation.ReadFailure, "GetObject", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "GetObject", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return t;
		}

		// Token: 0x060021D8 RID: 8664 RVA: 0x001DF6E0 File Offset: 0x001DD8E0
		internal virtual T GetObject<T>(string key, out SPDataCacheItemVersion cacheItemVersion, string regionName)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentException("key is null or empty.");
			}
			if (string.IsNullOrEmpty(regionName))
			{
				throw new ArgumentException("regionName is null or empty.");
			}
			T t;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				try
				{
					DataCacheItemVersion dataCacheItemVersion;
					object obj = this._dataCachePointer.Get(key, out dataCacheItemVersion, this.AugmentRegionName(regionName));
					cacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					if (obj == null)
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, 0, CacheOperation.Miss, "GetObject", spdistributedCacheTelemetryData);
						t = default(T);
					}
					else
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, ((byte[])obj).Length, CacheOperation.Read, "GetObject", spdistributedCacheTelemetryData);
						t = SPDistributedCacheUtils.PostProcessData<T>(this._secretKey, obj, this._encryptData);
					}
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, 0, CacheOperation.ReadFailure, "GetObject", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "GetObject", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return t;
		}

		// Token: 0x060021D9 RID: 8665 RVA: 0x001DF864 File Offset: 0x001DDA64
		internal virtual T GetAndLock<T>(string key, TimeSpan timeout, out SPDataCacheLockHandle spLockHandle, string regionName)
		{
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
			T t;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				try
				{
					DataCacheLockHandle dataCacheLockHandle;
					object andLock = this._dataCachePointer.GetAndLock(key, timeout, out dataCacheLockHandle, this.AugmentRegionName(regionName));
					spLockHandle = new SPDataCacheLockHandle(dataCacheLockHandle);
					if (andLock == null)
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, 0, CacheOperation.Miss, "GetAndLock", spdistributedCacheTelemetryData);
						t = default(T);
					}
					else
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, ((byte[])andLock).Length, CacheOperation.Read, "GetAndLock", spdistributedCacheTelemetryData);
						t = SPDistributedCacheUtils.PostProcessData<T>(this._secretKey, andLock, this._encryptData);
					}
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, 0, CacheOperation.ReadFailure, "GetAndLock", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "GetObject", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return t;
		}

		// Token: 0x060021DA RID: 8666 RVA: 0x001DF9E0 File Offset: 0x001DDBE0
		internal virtual T GetAndLock<T>(string key, TimeSpan timeout, out SPDataCacheLockHandle spLockHandle, string regionName, bool forceLock)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentException("key is null or empty.");
			}
			if (timeout <= TimeSpan.Zero)
			{
				throw new ArgumentException("timeout is null or invalid.");
			}
			T t;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				try
				{
					DataCacheLockHandle dataCacheLockHandle;
					object andLock = this._dataCachePointer.GetAndLock(key, timeout, out dataCacheLockHandle, this.AugmentRegionName(regionName), forceLock);
					spLockHandle = new SPDataCacheLockHandle(dataCacheLockHandle);
					if (andLock == null)
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, 0, CacheOperation.Miss, "GetAndLock", spdistributedCacheTelemetryData);
						t = default(T);
					}
					else
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, ((byte[])andLock).Length, CacheOperation.Read, "GetAndLock", spdistributedCacheTelemetryData);
						t = SPDistributedCacheUtils.PostProcessData<T>(this._secretKey, andLock, this._encryptData);
					}
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, 0, CacheOperation.ReadFailure, "GetAndLock", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "GetAndLock", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return t;
		}

		// Token: 0x060021DB RID: 8667 RVA: 0x001DFB4C File Offset: 0x001DDD4C
		internal virtual SPDataCacheItemVersion PutAndUnlock(string key, object value, SPDataCacheLockHandle spLockHandle, string regionName)
		{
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
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.PutAndUnlock(key, array, spLockHandle.SPCacheLockHandle, this._timeToLive, this.AugmentRegionName(regionName));
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "PutAndUnlock", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "PutAndUnlock", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "PutAndUnlock", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021DC RID: 8668 RVA: 0x001DFCB8 File Offset: 0x001DDEB8
		internal virtual SPDataCacheItemVersion PutAndUnlock(string key, object value, SPDataCacheLockHandle spLockHandle, IEnumerable<string> tags, string regionName)
		{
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
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.PutAndUnlock(key, array, spLockHandle.SPCacheLockHandle, this._timeToLive, this.GetDataCacheTags(tags), this.AugmentRegionName(regionName));
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "PutAndUnlock", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "PutAndUnlock", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "PutAndUnlock", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021DD RID: 8669 RVA: 0x001DFE3C File Offset: 0x001DE03C
		internal virtual SPDataCacheItemVersion PutAndUnlock(string key, object value, SPDataCacheLockHandle spLockHandle, TimeSpan itemTTL, string regionName)
		{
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
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.PutAndUnlock(key, array, spLockHandle.SPCacheLockHandle, itemTTL, this.AugmentRegionName(regionName));
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "PutAndUnlock", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "PutAndUnlock", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "PutAndUnlock", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021DE RID: 8670 RVA: 0x001DFFC0 File Offset: 0x001DE1C0
		internal virtual SPDataCacheItemVersion PutAndUnlock(string key, object value, SPDataCacheLockHandle spLockHandle, TimeSpan itemTTL, IEnumerable<string> tags, string regionName)
		{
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
			SPDataCacheItemVersion spdataCacheItemVersion2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				byte[] array = SPDistributedCacheUtils.PreProcessData(this._secretKey, value, this._encryptData);
				try
				{
					DataCacheItemVersion dataCacheItemVersion = this._dataCachePointer.PutAndUnlock(key, array, spLockHandle.SPCacheLockHandle, itemTTL, this.GetDataCacheTags(tags), this.AugmentRegionName(regionName));
					SPDataCacheItemVersion spdataCacheItemVersion = ((dataCacheItemVersion == null) ? null : new SPDataCacheItemVersion(dataCacheItemVersion));
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.Write, "PutAndUnlock", spdistributedCacheTelemetryData);
					spdataCacheItemVersion2 = spdataCacheItemVersion;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, array.Length, CacheOperation.WriteFailure, "PutAndUnlock", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "PutAndUnlock", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return spdataCacheItemVersion2;
		}

		// Token: 0x060021DF RID: 8671 RVA: 0x001E0158 File Offset: 0x001DE358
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
				this._dataCachePointer.ResetObjectTimeout(key, newTimeout, this.AugmentRegionName(regionName));
			}
			catch (Exception ex)
			{
				throw SPDistributedCacheUtils.HandleException(ex, "ResetObjectTimeout", this._isDedicatedCache ? this._name : this.ClassType.FullName);
			}
		}

		// Token: 0x060021E0 RID: 8672 RVA: 0x001E01F4 File Offset: 0x001DE3F4
		internal virtual bool Remove(string key, string regionName)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentException("key is null or empty.");
			}
			if (string.IsNullOrEmpty(regionName))
			{
				throw new ArgumentException("regionName is null or empty.");
			}
			bool flag;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				try
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, 0, CacheOperation.Write, "Remove", spdistributedCacheTelemetryData);
					flag = this._dataCachePointer.Remove(key, this.AugmentRegionName(regionName));
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, key, 0, CacheOperation.WriteFailure, "Remove", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "Remove", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return flag;
		}

		// Token: 0x060021E1 RID: 8673 RVA: 0x001E02F4 File Offset: 0x001DE4F4
		internal virtual IEnumerable<KeyValuePair<string, T>> BulkGet<T>(IEnumerable<string> keys, string regionName)
		{
			if (string.IsNullOrEmpty(regionName))
			{
				throw new ArgumentException("regionName is null or empty.");
			}
			if (keys == null)
			{
				throw new ArgumentException("keys is null.");
			}
			int num = keys.Count<string>();
			if (num == 0)
			{
				return null;
			}
			IEnumerable<KeyValuePair<string, T>> enumerable2;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				int num2 = 0;
				int num3 = 0;
				try
				{
					IEnumerable<KeyValuePair<string, object>> enumerable = this._dataCachePointer.BulkGet(keys, this.AugmentRegionName(regionName));
					if (enumerable == null || enumerable.Count<KeyValuePair<string, object>>() == 0)
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, string.Empty, 0, CacheOperation.Miss, "BulkGet", num, 0, spdistributedCacheTelemetryData);
					}
					else
					{
						foreach (KeyValuePair<string, object> keyValuePair in enumerable)
						{
							byte[] array = keyValuePair.Value as byte[];
							if (array != null)
							{
								num3++;
								num2 += array.Length;
							}
						}
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, string.Empty, num2, CacheOperation.Read, "BulkGet", num, num3, spdistributedCacheTelemetryData);
					}
					enumerable2 = SPDistributedCacheUtils.PostProcessBulkData<T>(this._secretKey, enumerable, this._encryptData);
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, string.Empty, 0, CacheOperation.ReadFailure, "BulkGet", num, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "BulkGet", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return enumerable2;
		}

		// Token: 0x060021E2 RID: 8674 RVA: 0x001E04D8 File Offset: 0x001DE6D8
		internal virtual IEnumerable<KeyValuePair<string, T>> GetObjectsInRegion<T>(string regionName)
		{
			if (string.IsNullOrEmpty(regionName))
			{
				throw new ArgumentException("regionName is null or empty.");
			}
			IEnumerable<KeyValuePair<string, T>> enumerable;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				try
				{
					Dictionary<string, T> dictionary = new Dictionary<string, T>();
					IEnumerable<KeyValuePair<string, object>> objectsInRegion = this._dataCachePointer.GetObjectsInRegion(this.AugmentRegionName(regionName));
					if (objectsInRegion == null)
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, regionName, 0, CacheOperation.Miss, "GetObjectsInRegion", 1, 0, spdistributedCacheTelemetryData);
					}
					else
					{
						foreach (KeyValuePair<string, object> keyValuePair in objectsInRegion)
						{
							num3++;
							byte[] array = keyValuePair.Value as byte[];
							if (array != null)
							{
								num2++;
								num += array.Length;
								if (!dictionary.ContainsKey(keyValuePair.Key))
								{
									dictionary.Add(keyValuePair.Key, SPDistributedCacheUtils.PostProcessData<T>(this._secretKey, keyValuePair.Value, this._encryptData));
								}
							}
						}
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, regionName, num, CacheOperation.Read, "GetObjectsInRegion", num3, num2, spdistributedCacheTelemetryData);
					}
					enumerable = dictionary;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, regionName, 0, CacheOperation.ReadFailure, "GetObjectsInRegion", 0, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "GetObjectsInRegion", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return enumerable;
		}

		// Token: 0x060021E3 RID: 8675 RVA: 0x001E06C0 File Offset: 0x001DE8C0
		internal virtual IEnumerable<KeyValuePair<string, T>> GetObjectsByAnyTag<T>(IEnumerable<string> tags, string regionName, int numberOfObjectsRequestedPerTag)
		{
			if (numberOfObjectsRequestedPerTag == 0)
			{
				throw new ArgumentException("numberOfObjectsRequestedPerTag can not be 0.");
			}
			if (numberOfObjectsRequestedPerTag <= -1)
			{
				return this.GetObjectsByAnyTag<T>(tags, regionName);
			}
			IEnumerable<KeyValuePair<string, T>> enumerable;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				int num = 0;
				int num2 = 0;
				Dictionary<string, T> dictionary = null;
				try
				{
					IEnumerable<KeyValuePair<string, object>> objectsByAnyTag = this._dataCachePointer.GetObjectsByAnyTag(this.GetDataCacheTags(tags), this.AugmentRegionName(regionName));
					if (objectsByAnyTag == null)
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, string.Empty, 0, CacheOperation.Miss, "GetObjectsByAnyTag", 1, 0, spdistributedCacheTelemetryData);
					}
					else
					{
						dictionary = new Dictionary<string, T>();
						int num3 = 0;
						foreach (KeyValuePair<string, object> keyValuePair in objectsByAnyTag)
						{
							if (num3 >= numberOfObjectsRequestedPerTag)
							{
								break;
							}
							num3++;
							byte[] array = keyValuePair.Value as byte[];
							if (array != null)
							{
								num2++;
								num += array.Length;
								if (!dictionary.ContainsKey(keyValuePair.Key))
								{
									dictionary.Add(keyValuePair.Key, SPDistributedCacheUtils.PostProcessData<T>(this._secretKey, keyValuePair.Value, this._encryptData));
								}
							}
						}
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, string.Empty, num, CacheOperation.Read, "GetObjectsByAnyTag", numberOfObjectsRequestedPerTag, num2, spdistributedCacheTelemetryData);
					}
					enumerable = dictionary;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, string.Empty, 0, CacheOperation.ReadFailure, "GetObjectsByAnyTag", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "GetObjectsInRegion", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return enumerable;
		}

		// Token: 0x060021E4 RID: 8676 RVA: 0x001E08D0 File Offset: 0x001DEAD0
		internal virtual IEnumerable<KeyValuePair<string, T>> GetObjectsByAnyTag<T>(IEnumerable<string> tags, string regionName)
		{
			if (string.IsNullOrEmpty(regionName))
			{
				throw new ArgumentException("regionName is null or empty.");
			}
			if (tags == null)
			{
				throw new ArgumentException("tags is null .");
			}
			IEnumerable<KeyValuePair<string, T>> enumerable;
			using (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData = new SPDistributedCacheTelemetryData(SPDistributedCachePerfCounterHelper.IsDevdashEnabled()))
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				try
				{
					Dictionary<string, T> dictionary = new Dictionary<string, T>();
					IEnumerable<KeyValuePair<string, object>> objectsByAnyTag = this._dataCachePointer.GetObjectsByAnyTag(this.GetDataCacheTags(tags), this.AugmentRegionName(regionName));
					if (objectsByAnyTag == null)
					{
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, string.Empty, 0, CacheOperation.Miss, "GetObjectsByAnyTag", 1, 0, spdistributedCacheTelemetryData);
					}
					else
					{
						foreach (KeyValuePair<string, object> keyValuePair in objectsByAnyTag)
						{
							num3++;
							byte[] array = keyValuePair.Value as byte[];
							if (array != null)
							{
								num2++;
								num += array.Length;
								if (!dictionary.ContainsKey(keyValuePair.Key))
								{
									dictionary.Add(keyValuePair.Key, SPDistributedCacheUtils.PostProcessData<T>(this._secretKey, keyValuePair.Value, this._encryptData));
								}
							}
						}
						SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, string.Empty, num, CacheOperation.Read, "GetObjectsByAnyTag", num3, num2, spdistributedCacheTelemetryData);
					}
					enumerable = dictionary;
				}
				catch (Exception ex)
				{
					SPDistributedCachePerfCounterHelper.SetTelemetryData(this._isDedicatedCache ? this._name : this.ClassType.FullName, string.Empty, 0, CacheOperation.ReadFailure, "GetObjectsByAnyTag", 1, 0, spdistributedCacheTelemetryData, ex.ToString());
					throw SPDistributedCacheUtils.HandleException(ex, "GetObjectsInRegion", this._isDedicatedCache ? this._name : this.ClassType.FullName);
				}
			}
			return enumerable;
		}

		// Token: 0x060021E5 RID: 8677 RVA: 0x001E0AD8 File Offset: 0x001DECD8
		internal virtual IEnumerable<SPDistributedCachedObjectsByTagsInRegion<T>> GetObjectsByAnyTag<T>(IEnumerable<SPDistributedCacheTagsRegionPair> tagsInRegion, int numberOfObjectsRequestedPerTag)
		{
			if (numberOfObjectsRequestedPerTag == 0)
			{
				throw new ArgumentException("numberOfObjectsRequestedPerTag can not be 0.");
			}
			if (numberOfObjectsRequestedPerTag <= -1)
			{
				return this.GetObjectsByAnyTag<T>(tagsInRegion);
			}
			List<SPDistributedCacheTagsRegionPair> list = new List<SPDistributedCacheTagsRegionPair>();
			foreach (SPDistributedCacheTagsRegionPair spdistributedCacheTagsRegionPair in tagsInRegion)
			{
				spdistributedCacheTagsRegionPair.AugmentedRegion = this.AugmentRegionName(spdistributedCacheTagsRegionPair.Region);
				list.Add(spdistributedCacheTagsRegionPair);
			}
			IEnumerable<SPDistributedCachedObjectsByTagsInRegion<T>> enumerable;
			try
			{
				SPDistibutedCacheBulkGetHelper<T> spdistibutedCacheBulkGetHelper = new SPDistibutedCacheBulkGetHelper<T>(this._secretKey, this._encryptData, this._dataCachePointer, this._isDedicatedCache ? this._name : this.ClassType.FullName);
				enumerable = spdistibutedCacheBulkGetHelper.BulkGetByAnyTag(list, numberOfObjectsRequestedPerTag, typeof(T));
			}
			catch (Exception ex)
			{
				throw SPDistributedCacheUtils.HandleException(ex, "GetObjectsByAnyTag", this._isDedicatedCache ? this._name : this.ClassType.FullName);
			}
			return enumerable;
		}

		// Token: 0x060021E6 RID: 8678 RVA: 0x001E0BD8 File Offset: 0x001DEDD8
		internal virtual IEnumerable<SPDistributedCachedObjectsByTagsInRegion<T>> GetObjectsByAnyTag<T>(IEnumerable<SPDistributedCacheTagsRegionPair> tagsInRegion)
		{
			if (tagsInRegion == null || tagsInRegion.Count<SPDistributedCacheTagsRegionPair>() == 0)
			{
				throw new ArgumentException("tagsInRegion is null or empty.");
			}
			List<SPDistributedCacheTagsRegionPair> list = new List<SPDistributedCacheTagsRegionPair>();
			foreach (SPDistributedCacheTagsRegionPair spdistributedCacheTagsRegionPair in tagsInRegion)
			{
				spdistributedCacheTagsRegionPair.AugmentedRegion = this.AugmentRegionName(spdistributedCacheTagsRegionPair.Region);
				list.Add(spdistributedCacheTagsRegionPair);
			}
			IEnumerable<SPDistributedCachedObjectsByTagsInRegion<T>> enumerable;
			try
			{
				SPDistibutedCacheBulkGetHelper<T> spdistibutedCacheBulkGetHelper = new SPDistibutedCacheBulkGetHelper<T>(this._secretKey, this._encryptData, this._dataCachePointer, this._isDedicatedCache ? this._name : this.ClassType.FullName);
				enumerable = spdistibutedCacheBulkGetHelper.BulkGetByAnyTag(list);
			}
			catch (Exception ex)
			{
				throw SPDistributedCacheUtils.HandleException(ex, "GetObjectsByAnyTag", this._isDedicatedCache ? this._name : this.ClassType.FullName);
			}
			return enumerable;
		}

		// Token: 0x060021E7 RID: 8679 RVA: 0x001E0CC8 File Offset: 0x001DEEC8
		private bool IsSharedCacheContainer()
		{
			return this._containerType == SPDistributedCacheContainerType.DistributedDefaultCache;
		}

		// Token: 0x060021E8 RID: 8680 RVA: 0x001E0CD4 File Offset: 0x001DEED4
		private string AugmentKey(string key)
		{
			if (string.IsNullOrEmpty(this.AdditionalMarker))
			{
				if (this.IsSharedCacheContainer())
				{
					return this.ClassType.FullName + "_" + key;
				}
				return key;
			}
			else
			{
				if (this.IsSharedCacheContainer())
				{
					return string.Concat(new string[]
					{
						this.ClassType.FullName,
						"_",
						key,
						"_",
						this.AdditionalMarker
					});
				}
				return key + "_" + this.AdditionalMarker;
			}
		}

		// Token: 0x060021E9 RID: 8681 RVA: 0x001E0D61 File Offset: 0x001DEF61
		private string AugmentRegionName(string regionName)
		{
			if (this.IsSharedCacheContainer())
			{
				return this.ClassType.Name + "_" + regionName;
			}
			return regionName;
		}

		// Token: 0x060021EA RID: 8682 RVA: 0x001E0D84 File Offset: 0x001DEF84
		private IEnumerable<DataCacheTag> GetDataCacheTags(IEnumerable<string> tags)
		{
			List<DataCacheTag> list = new List<DataCacheTag>();
			foreach (string text in tags)
			{
				list.Add(new DataCacheTag(text));
			}
			return list;
		}

		// Token: 0x040016EA RID: 5866
		private string _name;

		// Token: 0x040016EB RID: 5867
		private TimeSpan _timeToLive;

		// Token: 0x040016EC RID: 5868
		private bool _encryptData;

		// Token: 0x040016ED RID: 5869
		private byte[] _secretKey;

		// Token: 0x040016EE RID: 5870
		private SPDistributedCacheContainerType _containerType;

		// Token: 0x040016EF RID: 5871
		private bool _isDedicatedCache;

		// Token: 0x040016F0 RID: 5872
		private DataCache _dataCachePointer;
	}
}
