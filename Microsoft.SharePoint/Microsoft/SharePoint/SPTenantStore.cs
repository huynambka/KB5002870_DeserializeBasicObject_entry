using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020016BB RID: 5819
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPTenantStore : IDisposable
	{
		// Token: 0x17004870 RID: 18544
		// (get) Token: 0x0600ECA8 RID: 60584 RVA: 0x005C9721 File Offset: 0x005C7921
		public Dictionary<string, object> CachedListProperties
		{
			get
			{
				return this.m_CachedListProperties;
			}
		}

		// Token: 0x0600ECA9 RID: 60585 RVA: 0x005C972C File Offset: 0x005C792C
		internal static bool ShouldUseTenantStoreCache(string methodName)
		{
			DateTime utcNow = DateTime.UtcNow;
			TimeSpan timeSpan = new TimeSpan(0, SPTenantStore.propertyCacheTTLInMin, 0);
			try
			{
				lock (SPTenantStore.lockTenantStoreCacheFlight)
				{
					if (utcNow.Subtract(timeSpan) > SPTenantStore.whenCheckedTenantStoreCacheFlight)
					{
						SPTenantStore.whenCheckedTenantStoreCacheFlight = utcNow;
						SPTenantStore.shouldUseTenantStoreCache = true;
						if (string.IsNullOrEmpty(SPTenantStore.s_currentMachineName) || string.IsNullOrEmpty(SPTenantStore.s_currentProcessName))
						{
							Process currentProcess = Process.GetCurrentProcess();
							SPTenantStore.s_currentMachineName = currentProcess.MachineName;
							SPTenantStore.s_currentProcessName = currentProcess.ProcessName;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18096274U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ShouldUseTenantStoreCache: Error checking flight: Reverting to 'false' - Exception: {0}", new object[] { ex.ToString() });
				SPTenantStore.shouldUseTenantStoreCache = false;
			}
			if (SPTenantStore.shouldUseTenantStoreCache)
			{
				ULS.SendTraceTag(18096275U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ShouldUseTenantStoreCache: Using Tenant Store Cache for method: {0}", new object[] { methodName });
			}
			return SPTenantStore.shouldUseTenantStoreCache;
		}

		// Token: 0x0600ECAA RID: 60586 RVA: 0x005C9844 File Offset: 0x005C7A44
		internal static void BackoffTenantStoreCacheIfNecessary(DateTime startTime, string methodName)
		{
			try
			{
				DateTime utcNow = DateTime.UtcNow;
				if (utcNow.AddSeconds((double)(-(double)SPTenantStore.MaxLatencyBeforeBackoffInSec)) > startTime)
				{
					lock (SPTenantStore.lockTenantStoreCacheFlight)
					{
						SPTenantStore.whenCheckedTenantStoreCacheFlight = utcNow.AddMinutes((double)(SPTenantStore.propertyCacheBackoffInMin - SPTenantStore.propertyCacheTTLInMin));
						SPTenantStore.shouldUseTenantStoreCache = false;
						TimeSpan timeSpan = utcNow - startTime;
						ULS.SendTraceTag(21897441U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "BackoffTenantStoreCacheIfNecessary: Temporarily backing off from Tenant Store Disk Cache after method: [{0}] for [{1}] minutes due to high cache latency [{2}] sec; startTime [{3}], endTime [{4}], StackTrace: [{5}]", new object[]
						{
							methodName,
							SPTenantStore.propertyCacheBackoffInMin,
							timeSpan.TotalSeconds,
							startTime,
							utcNow,
							SPTenantStore.GetStackTrace()
						});
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21897442U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "BackoffTenantStoreCacheIfNecessary: Error trying to backoff: maintaining status quo - Exception: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0600ECAB RID: 60587 RVA: 0x005C9960 File Offset: 0x005C7B60
		internal static void AddTenantStorePropertyUsageLog(Guid siteSubscriptionId, string propertyName, string currentValue, string targetValue, TenantStorePropertyOperationType operationType, TenantPropertyOperationTargetStore targetStore = TenantPropertyOperationTargetStore.FunSite)
		{
			if (string.IsNullOrEmpty(propertyName))
			{
				ULS.SendTraceTag(23950786U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPTenantStore.AddTenantStorePropertyUsageLog: propertyName is null, skip usage log.");
				return;
			}
			if (currentValue == null)
			{
				currentValue = "";
				ULS.SendTraceTag(23950787U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantStore.AddTenantStorePropertyUsageLog: currentValue is null, set it to empty.");
			}
			if (targetValue == null)
			{
				targetValue = "";
				ULS.SendTraceTag(23950788U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantStore.AddTenantStorePropertyUsageLog: targetValue is null, set it to empty.");
			}
			try
			{
				int num = -1;
				if (SPContext.IsCurrentContextInitialized)
				{
					SPWeb web = SPContext.Current.Web;
					if (web != null)
					{
						num = web.CurrentUser.ID;
					}
				}
				SiteSubscriptionPropertyUsageLog siteSubscriptionPropertyUsageLog = new SiteSubscriptionPropertyUsageLog((long)num, propertyName, currentValue, targetValue, SPSecurity.ProcessName, (long)SPSecurity.ProcessId, (int)operationType, (int)targetStore);
				SPSimpleUsageEventLog.WriteLog(siteSubscriptionPropertyUsageLog);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23950789U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPTenantStore.AddTenantStorePropertyUsageLog: error adding usage log, site subscription id:{0}, property name:{1}, old value:{2}, new value:{3}, action type:{4}, exception:{5}.", new object[]
				{
					siteSubscriptionId,
					propertyName,
					currentValue,
					targetValue,
					operationType,
					ex.ToString()
				});
			}
		}

		// Token: 0x17004871 RID: 18545
		// (get) Token: 0x0600ECAC RID: 60588 RVA: 0x005C9A74 File Offset: 0x005C7C74
		public bool IsCachedObject
		{
			get
			{
				return this.m_IsCachedObject;
			}
		}

		// Token: 0x0600ECAD RID: 60589 RVA: 0x005C9A7C File Offset: 0x005C7C7C
		internal void MarkNotCached()
		{
			this.m_IsCachedObject = false;
		}

		// Token: 0x0600ECAE RID: 60590 RVA: 0x005C9A88 File Offset: 0x005C7C88
		private static SPTenantStore LoadFromDBOrCache(Guid cacheKey, bool useTenantStoreCache, Guid companyId, Guid siteSubscriptionId, Guid siteID, string siteUrl, int freshnessDelayToleranceInMinutes)
		{
			ULS.SendTraceTag(18096276U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "LoadFromDBOrCache: Enter: cacheKey [{0}], useTenantStoreCache [{1}], siteID [{2}], siteUrl [{3}], freshnessDelay[{4}].", new object[]
			{
				cacheKey,
				useTenantStoreCache,
				siteID,
				string.IsNullOrEmpty(siteUrl) ? "<empty>" : siteUrl,
				freshnessDelayToleranceInMinutes
			});
			if (freshnessDelayToleranceInMinutes < SPTenantStore.propertyCacheMinTTLInMin || freshnessDelayToleranceInMinutes > SPTenantStore.propertyCacheMaxTTLInMin)
			{
				throw new ArgumentException(string.Concat(new object[]
				{
					"freshnessDelayToleranceInMinutes [",
					freshnessDelayToleranceInMinutes,
					"] must be between [",
					SPTenantStore.propertyCacheMinTTLInMin,
					"] and [",
					SPTenantStore.propertyCacheMaxTTLInMin,
					"]"
				}));
			}
			bool flag = !SPKillSwitch.IsActivated(SPTenantStore.UseTenantStoreDiskCacheKillSwitch, SPTenantStore.UseTenantStoreDiskCacheKillSwitchLastModifiedDate, SPTenantStore.UseTenantStoreDiskCacheKillSwitchLabel) && SPTenantStore.ShouldUseTenantStoreCache("LoadFromDBOrCache");
			bool flag2 = flag && freshnessDelayToleranceInMinutes >= SPTenantStore.propertyCacheTTLInMin;
			bool flag3 = false;
			DateTime utcNow = DateTime.UtcNow;
			bool flag4 = !SPKillSwitch.IsActivated(SPTenantStore.GranularLockTenantStoreCacheKillSwitch, SPTenantStore.GranularLockTenantStoreCacheKillSwitchLastModified, SPTenantStore.GranularLockTenantStoreCacheKillSwitchLabel);
			bool flag5 = false;
			if (!useTenantStoreCache && flag2)
			{
				try
				{
					if (flag3)
					{
						DateTime tenantStorePropertiesChanged = SPTenantStore.TenantStoreDiskCache.GetTenantStorePropertiesChanged(siteSubscriptionId, siteID, siteUrl);
						DateTime utcNow2 = DateTime.UtcNow;
						TimeSpan timeSpan = new TimeSpan(0, freshnessDelayToleranceInMinutes, 0);
						if (tenantStorePropertiesChanged <= utcNow2.Subtract(timeSpan))
						{
							if (SPTenantStore.cacheTenantStoreOnDisk == null)
							{
								lock (SPTenantStore.lockTenantStoreCache)
								{
									if (SPTenantStore.cacheTenantStoreOnDisk == null)
									{
										SPTenantStore.cacheTenantStoreOnDisk = new SPTenantStore.TenantStoreDiskCache();
									}
								}
							}
							SPTenantStore sptenantStore = SPTenantStore.cacheTenantStoreOnDisk.LoadFromFileSystemCache(cacheKey, useTenantStoreCache, companyId, siteSubscriptionId, siteID, siteUrl, freshnessDelayToleranceInMinutes);
							SPTenantStore.BackoffTenantStoreCacheIfNecessary(utcNow, "LoadFromDBOrCache - noMemCache");
							if (sptenantStore != null)
							{
								return sptenantStore;
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20301504U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "LoadFromDBOrCache: Could not perform optimization for non-cache access for cacheKey [{0)], reverting to DB Access. Exception: {1}", new object[]
					{
						cacheKey,
						ex.ToString()
					});
				}
			}
			SPTenantStore sptenantStore3;
			try
			{
				if (!useTenantStoreCache)
				{
					if (flag5 && SPTenantStore.cacheTenantStoreOnDisk == null)
					{
						lock (SPTenantStore.lockTenantStoreCache)
						{
							if (SPTenantStore.cacheTenantStoreOnDisk == null)
							{
								SPTenantStore.cacheTenantStoreOnDisk = new SPTenantStore.TenantStoreDiskCache();
							}
						}
					}
					SPTenantStore sptenantStore2 = new SPTenantStore(SPTenantStore.LoadSPSite(siteID, siteUrl), useTenantStoreCache);
					sptenantStore2.RefreshFundamentalSite(true, flag);
					if (flag5)
					{
						SPTenantStore.cacheTenantStoreOnDisk.WriteToFileSystemCache(cacheKey, sptenantStore2.m_fundamentalSitePropertyBag, sptenantStore2.CompanyId, sptenantStore2.SiteSubscriptionId, sptenantStore2.SiteId, sptenantStore2.DatabaseId);
					}
					sptenantStore3 = sptenantStore2;
				}
				else
				{
					Monitor.Enter(SPTenantStore.lockTenantStoreCache);
					try
					{
						if (flag && SPTenantStore.cacheTenantStoreOnDisk == null)
						{
							SPTenantStore.cacheTenantStoreOnDisk = new SPTenantStore.TenantStoreDiskCache();
						}
						SPTenantStore.TenantStoreCacheEntry tenantStoreCacheEntry = null;
						bool flag8 = SPTenantStore.cacheTenantStore.TryGetValue(cacheKey, out tenantStoreCacheEntry);
						if (flag8 && tenantStoreCacheEntry != null && tenantStoreCacheEntry.TenantStore != null)
						{
							ULS.SendTraceTag(18096277U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "LoadFromDBOrCache: Tenant Store Cache hit for cacheKey: {0}", new object[] { cacheKey });
							DateTime utcNow3 = DateTime.UtcNow;
							TimeSpan timeSpan2 = new TimeSpan(0, freshnessDelayToleranceInMinutes, 0);
							if (utcNow3.Subtract(timeSpan2) <= tenantStoreCacheEntry.TimeStamp)
							{
								ULS.SendTraceTag(18096278U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "LoadFromDBOrCache: Tenant Store Cache up to date for cacheKey: {0}", new object[] { cacheKey });
								sptenantStore3 = tenantStoreCacheEntry.TenantStore;
							}
							else
							{
								ULS.SendTraceTag(18096279U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "LoadFromDBOrCache: Tenant Store Cache expired for cacheKey: {0}", new object[] { cacheKey });
								if (flag4)
								{
									Monitor.Exit(SPTenantStore.lockTenantStoreCache);
								}
								if (flag2)
								{
									SPTenantStore sptenantStore4 = SPTenantStore.cacheTenantStoreOnDisk.LoadFromFileSystemCache(cacheKey, useTenantStoreCache, companyId, siteSubscriptionId, siteID, siteUrl, freshnessDelayToleranceInMinutes);
									SPTenantStore.BackoffTenantStoreCacheIfNecessary(utcNow, "LoadFromDBOrCache - existsInMemCache");
									if (sptenantStore4 != null)
									{
										if (flag4)
										{
											Monitor.Enter(SPTenantStore.lockTenantStoreCache);
										}
										if (SPTenantStore.cacheTenantStore.TryGetValue(cacheKey, out tenantStoreCacheEntry) && tenantStoreCacheEntry != null && tenantStoreCacheEntry.TenantStore != null)
										{
											tenantStoreCacheEntry.TenantStore.MarkNotCached();
											tenantStoreCacheEntry.TenantStore.Dispose();
											SPTenantStore.cacheTenantStore.Invalidate(cacheKey);
										}
										tenantStoreCacheEntry = new SPTenantStore.TenantStoreCacheEntry(sptenantStore4);
										SPTenantStore.cacheTenantStore.FindAndAddValue(cacheKey, tenantStoreCacheEntry);
										if (flag4)
										{
											Monitor.Exit(SPTenantStore.lockTenantStoreCache);
										}
										return sptenantStore4;
									}
								}
								SPTenantStore sptenantStore5 = new SPTenantStore(SPTenantStore.LoadSPSite(siteID, siteUrl), useTenantStoreCache);
								sptenantStore5.RefreshFundamentalSite(true, flag);
								if (flag4)
								{
									Monitor.Enter(SPTenantStore.lockTenantStoreCache);
								}
								if (SPTenantStore.cacheTenantStore.TryGetValue(cacheKey, out tenantStoreCacheEntry) && tenantStoreCacheEntry != null && tenantStoreCacheEntry.TenantStore != null)
								{
									tenantStoreCacheEntry.TenantStore.MarkNotCached();
									tenantStoreCacheEntry.TenantStore.Dispose();
									SPTenantStore.cacheTenantStore.Invalidate(cacheKey);
								}
								tenantStoreCacheEntry = new SPTenantStore.TenantStoreCacheEntry(sptenantStore5);
								SPTenantStore.cacheTenantStore.FindAndAddValue(cacheKey, tenantStoreCacheEntry);
								if (flag4)
								{
									Monitor.Exit(SPTenantStore.lockTenantStoreCache);
								}
								ULS.SendTraceTag(18096280U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "LoadFromDBOrCache: Tenant Store Cache reloaded with fresh data for cacheKey: {0}", new object[] { cacheKey });
								if (flag)
								{
									SPTenantStore.cacheTenantStoreOnDisk.WriteToFileSystemCache(cacheKey, sptenantStore5.m_fundamentalSitePropertyBag, sptenantStore5.CompanyId, sptenantStore5.SiteSubscriptionId, sptenantStore5.SiteId, sptenantStore5.DatabaseId);
								}
								sptenantStore3 = sptenantStore5;
							}
						}
						else
						{
							ULS.SendTraceTag(18096281U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "LoadFromDBOrCache: Tenant Store Cache miss for cacheKey: {0}", new object[] { cacheKey });
							if (flag4)
							{
								Monitor.Exit(SPTenantStore.lockTenantStoreCache);
							}
							if (flag2)
							{
								SPTenantStore sptenantStore6 = SPTenantStore.cacheTenantStoreOnDisk.LoadFromFileSystemCache(cacheKey, useTenantStoreCache, companyId, siteSubscriptionId, siteID, siteUrl, freshnessDelayToleranceInMinutes);
								SPTenantStore.BackoffTenantStoreCacheIfNecessary(utcNow, "LoadFromDBOrCache - notInMemCache");
								if (sptenantStore6 != null)
								{
									if (flag4)
									{
										Monitor.Enter(SPTenantStore.lockTenantStoreCache);
									}
									if (SPTenantStore.cacheTenantStore.TryGetValue(cacheKey, out tenantStoreCacheEntry) && tenantStoreCacheEntry != null && tenantStoreCacheEntry.TenantStore != null)
									{
										tenantStoreCacheEntry.TenantStore.MarkNotCached();
										tenantStoreCacheEntry.TenantStore.Dispose();
										SPTenantStore.cacheTenantStore.Invalidate(cacheKey);
									}
									tenantStoreCacheEntry = new SPTenantStore.TenantStoreCacheEntry(sptenantStore6);
									SPTenantStore.cacheTenantStore.FindAndAddValue(cacheKey, tenantStoreCacheEntry);
									if (flag4)
									{
										Monitor.Exit(SPTenantStore.lockTenantStoreCache);
									}
									return sptenantStore6;
								}
							}
							SPTenantStore sptenantStore7 = new SPTenantStore(SPTenantStore.LoadSPSite(siteID, siteUrl), useTenantStoreCache);
							sptenantStore7.RefreshFundamentalSite(true, flag);
							if (flag4)
							{
								Monitor.Enter(SPTenantStore.lockTenantStoreCache);
							}
							if (SPTenantStore.cacheTenantStore.TryGetValue(cacheKey, out tenantStoreCacheEntry) && tenantStoreCacheEntry != null && tenantStoreCacheEntry.TenantStore != null)
							{
								tenantStoreCacheEntry.TenantStore.MarkNotCached();
								tenantStoreCacheEntry.TenantStore.Dispose();
								SPTenantStore.cacheTenantStore.Invalidate(cacheKey);
							}
							tenantStoreCacheEntry = new SPTenantStore.TenantStoreCacheEntry(sptenantStore7);
							SPTenantStore.cacheTenantStore.FindAndAddValue(cacheKey, tenantStoreCacheEntry);
							if (flag4)
							{
								Monitor.Exit(SPTenantStore.lockTenantStoreCache);
							}
							ULS.SendTraceTag(18096282U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "LoadFromDBOrCache: Tenant Store Cache loaded with data for cacheKey: {0}", new object[] { cacheKey });
							if (flag)
							{
								SPTenantStore.cacheTenantStoreOnDisk.WriteToFileSystemCache(cacheKey, sptenantStore7.m_fundamentalSitePropertyBag, sptenantStore7.CompanyId, sptenantStore7.SiteSubscriptionId, sptenantStore7.SiteId, sptenantStore7.DatabaseId);
							}
							sptenantStore3 = sptenantStore7;
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(18096283U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "LoadFromDBOrCache: Reverting to not using the cache for cacheKey: {0}. Exception: {1}", new object[]
						{
							cacheKey,
							ex2.ToString()
						});
						sptenantStore3 = new SPTenantStore(SPTenantStore.LoadSPSite(siteID, siteUrl), false);
					}
				}
			}
			finally
			{
				try
				{
					Monitor.Exit(SPTenantStore.lockTenantStoreCache);
				}
				catch (SynchronizationLockException)
				{
				}
			}
			return sptenantStore3;
		}

		// Token: 0x0600ECAF RID: 60591 RVA: 0x005CA2A4 File Offset: 0x005C84A4
		[Obsolete("This method is deprecated and will shortly be removed from the SPTenantStore. Please use LoadFromSiteSubscriptionId(Guid siteSubscriptionId, bool useTenantStoreCache) instead. It is very likely you can use the cache which has a 15 min TTL.", false)]
		public static SPTenantStore LoadFromSiteSubscriptionId(Guid siteSubscriptionId)
		{
			if (siteSubscriptionId == Guid.Empty)
			{
				throw new ArgumentNullException("siteSubscriptionId");
			}
			return SPTenantStore.LoadFromSiteSubscriptionId(siteSubscriptionId, !SPKillSwitch.IsActivated(SPTenantStore.DefaultLoadTenantStoreWithCacheKillSwitch, SPTenantStore.DefaultLoadTenantStoreWithCacheKillSwitchLastModified, SPTenantStore.DefaultLoadTenantStoreWithCacheKillSwitchLabel));
		}

		// Token: 0x0600ECB0 RID: 60592 RVA: 0x005CA2DB File Offset: 0x005C84DB
		public static SPTenantStore LoadFromSiteSubscriptionId(Guid siteSubscriptionId, bool useTenantStoreCache)
		{
			if (siteSubscriptionId == Guid.Empty)
			{
				throw new ArgumentNullException("siteSubscriptionId");
			}
			return SPTenantStore.LoadFromSiteSubscriptionId(siteSubscriptionId, useTenantStoreCache, SPTenantStore.propertyCacheTTLInMin);
		}

		// Token: 0x0600ECB1 RID: 60593 RVA: 0x005CA301 File Offset: 0x005C8501
		public static SPTenantStore LoadFromSiteSubscriptionId(Guid siteSubscriptionId, bool useTenantStoreCache, int freshnessDelayToleranceInMinutes)
		{
			if (siteSubscriptionId == Guid.Empty)
			{
				throw new ArgumentNullException("siteSubscriptionId");
			}
			return SPTenantStore.LoadFromDBOrCache(siteSubscriptionId, useTenantStoreCache, Guid.Empty, siteSubscriptionId, Guid.Empty, SPTenantStore.GetFundamentalSiteUrl(siteSubscriptionId), freshnessDelayToleranceInMinutes);
		}

		// Token: 0x0600ECB2 RID: 60594 RVA: 0x005CA334 File Offset: 0x005C8534
		[Obsolete("This method is deprecated and will shortly be removed from the SPTenantStore. Please use TryLoadFromSiteSubscriptionId(Guid siteSubscriptionId, bool useTenantStoreCache) instead. It is very likely you can use the cache which has a 15 min TTL.", false)]
		public static SPTenantStore TryLoadFromSiteSubscriptionId(Guid siteSubscriptionId)
		{
			return SPTenantStore.TryLoadFromSiteSubscriptionId(siteSubscriptionId, !SPKillSwitch.IsActivated(SPTenantStore.DefaultLoadTenantStoreWithCacheKillSwitch, SPTenantStore.DefaultLoadTenantStoreWithCacheKillSwitchLastModified, SPTenantStore.DefaultLoadTenantStoreWithCacheKillSwitchLabel));
		}

		// Token: 0x0600ECB3 RID: 60595 RVA: 0x005CA353 File Offset: 0x005C8553
		public static SPTenantStore TryLoadFromSiteSubscriptionId(Guid siteSubscriptionId, bool useTenantStoreCache)
		{
			return SPTenantStore.TryLoadFromSiteSubscriptionId(siteSubscriptionId, useTenantStoreCache, SPTenantStore.propertyCacheTTLInMin);
		}

		// Token: 0x0600ECB4 RID: 60596 RVA: 0x005CA364 File Offset: 0x005C8564
		public static SPTenantStore TryLoadFromSiteSubscriptionId(Guid siteSubscriptionId, bool useTenantStoreCache, int freshnessDelayToleranceInMinutes)
		{
			SPTenantStore sptenantStore;
			try
			{
				sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(siteSubscriptionId, useTenantStoreCache, freshnessDelayToleranceInMinutes);
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(6838494U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SubscriptionId: {0}", new object[] { siteSubscriptionId });
				sptenantStore = null;
			}
			catch (DirectoryNotFoundException)
			{
				ULS.SendTraceTag(6838495U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SubscriptionId: {0}", new object[] { siteSubscriptionId });
				sptenantStore = null;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6838496U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SubscriptionId: {3}\nError when attempting to open SPTenantStore. {0}\n{1}\n{2}", new object[]
				{
					ex.GetType(),
					ex.Message,
					ex.StackTrace,
					siteSubscriptionId
				});
				sptenantStore = null;
			}
			return sptenantStore;
		}

		// Token: 0x0600ECB5 RID: 60597 RVA: 0x005CA450 File Offset: 0x005C8650
		[Obsolete("This method is deprecated and will shortly be removed from the SPTenantStore. Please use LoadFromCompanyId(Guid companyId, bool useTenantStoreCache) instead. It is very likely you can use the cache which has a 15 min TTL.", false)]
		public static SPTenantStore LoadFromCompanyId(Guid companyId)
		{
			if (companyId == Guid.Empty)
			{
				throw new ArgumentNullException("companyId");
			}
			return SPTenantStore.LoadFromCompanyId(companyId, !SPKillSwitch.IsActivated(SPTenantStore.DefaultLoadTenantStoreWithCacheKillSwitch, SPTenantStore.DefaultLoadTenantStoreWithCacheKillSwitchLastModified, SPTenantStore.DefaultLoadTenantStoreWithCacheKillSwitchLabel));
		}

		// Token: 0x0600ECB6 RID: 60598 RVA: 0x005CA487 File Offset: 0x005C8687
		public static SPTenantStore LoadFromCompanyId(Guid companyId, bool useTenantStoreCache)
		{
			if (companyId == Guid.Empty)
			{
				throw new ArgumentNullException("companyId");
			}
			return SPTenantStore.LoadFromCompanyId(companyId, useTenantStoreCache, SPTenantStore.propertyCacheTTLInMin);
		}

		// Token: 0x0600ECB7 RID: 60599 RVA: 0x005CA4AD File Offset: 0x005C86AD
		public static SPTenantStore LoadFromCompanyId(Guid companyId, bool useTenantStoreCache, int freshnessDelayToleranceInMinutes)
		{
			if (companyId == Guid.Empty)
			{
				throw new ArgumentNullException("companyId");
			}
			return SPTenantStore.LoadFromDBOrCache(companyId, useTenantStoreCache, companyId, Guid.Empty, Guid.Empty, SPTenantStore.GetFundamentalSiteUrl(companyId), freshnessDelayToleranceInMinutes);
		}

		// Token: 0x0600ECB8 RID: 60600 RVA: 0x005CA4E0 File Offset: 0x005C86E0
		[Obsolete("This method is deprecated and will shortly be removed from the SPTenantStore. Please use TryLoadFromCompanyId(Guid companyId, bool useTenantStoreCache) instead. It is very likely you can use the cache which has a 15 min TTL.", false)]
		public static SPTenantStore TryLoadFromCompanyId(Guid companyId)
		{
			return SPTenantStore.TryLoadFromCompanyId(companyId, !SPKillSwitch.IsActivated(SPTenantStore.DefaultLoadTenantStoreWithCacheKillSwitch, SPTenantStore.DefaultLoadTenantStoreWithCacheKillSwitchLastModified, SPTenantStore.DefaultLoadTenantStoreWithCacheKillSwitchLabel));
		}

		// Token: 0x0600ECB9 RID: 60601 RVA: 0x005CA4FF File Offset: 0x005C86FF
		public static SPTenantStore TryLoadFromCompanyId(Guid companyId, bool useTenantStoreCache)
		{
			return SPTenantStore.TryLoadFromCompanyId(companyId, useTenantStoreCache, SPTenantStore.propertyCacheTTLInMin);
		}

		// Token: 0x0600ECBA RID: 60602 RVA: 0x005CA510 File Offset: 0x005C8710
		public static SPTenantStore TryLoadFromCompanyId(Guid companyId, bool useTenantStoreCache, int freshnessDelayToleranceInMinutes)
		{
			SPTenantStore sptenantStore;
			try
			{
				sptenantStore = SPTenantStore.LoadFromCompanyId(companyId, useTenantStoreCache, freshnessDelayToleranceInMinutes);
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(6838497U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "File not found exception when attempting to open SPTenantStore from subscription");
				sptenantStore = null;
			}
			catch (DirectoryNotFoundException)
			{
				ULS.SendTraceTag(6838498U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Directory not found exception when attempting to open SPTenantStore from subscription");
				sptenantStore = null;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6838499U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Error when attempting to open SPTenantStore. {0}\n{1}\n{2}", new object[]
				{
					ex.GetType(),
					ex.Message,
					ex.StackTrace
				});
				sptenantStore = null;
			}
			return sptenantStore;
		}

		// Token: 0x0600ECBB RID: 60603 RVA: 0x005CA5C8 File Offset: 0x005C87C8
		[Obsolete("This method is deprecated and will shortly be removed from the SPTenantStore. Please use LoadFromWorkItem(SPWorkItem workItem, bool useTenantStoreCache) instead. It is very likely you can use the cache which has a 15 min TTL.", false)]
		public static SPTenantStore LoadFromWorkItem(SPWorkItem workItem)
		{
			if (workItem == null)
			{
				throw new ArgumentNullException("workItem");
			}
			return SPTenantStore.LoadFromWorkItem(workItem, false);
		}

		// Token: 0x0600ECBC RID: 60604 RVA: 0x005CA5DF File Offset: 0x005C87DF
		public static SPTenantStore LoadFromWorkItem(SPWorkItem workItem, bool useTenantStoreCache)
		{
			if (workItem == null)
			{
				throw new ArgumentNullException("workItem");
			}
			return SPTenantStore.LoadFromSiteId(workItem.SiteId, useTenantStoreCache);
		}

		// Token: 0x0600ECBD RID: 60605 RVA: 0x005CA5FB File Offset: 0x005C87FB
		[Obsolete("This method is deprecated and will shortly be removed from the SPTenantStore. Please use LoadFromSiteId(Guid siteId, bool useTenantStoreCache) instead. It is very likely you can use the cache which has a 15 min TTL.", false)]
		public static SPTenantStore LoadFromSiteId(Guid siteId)
		{
			if (siteId == Guid.Empty)
			{
				throw new ArgumentNullException("siteId");
			}
			return SPTenantStore.LoadFromSiteId(siteId, false);
		}

		// Token: 0x0600ECBE RID: 60606 RVA: 0x005CA61C File Offset: 0x005C881C
		public static SPTenantStore LoadFromSiteId(Guid siteId, bool useTenantStoreCache)
		{
			if (siteId == Guid.Empty)
			{
				throw new ArgumentNullException("siteId");
			}
			return SPTenantStore.LoadFromSiteId(siteId, useTenantStoreCache, SPTenantStore.propertyCacheTTLInMin);
		}

		// Token: 0x0600ECBF RID: 60607 RVA: 0x005CA642 File Offset: 0x005C8842
		public static SPTenantStore LoadFromSiteId(Guid siteId, bool useTenantStoreCache, int freshnessDelayToleranceInMinutes)
		{
			if (siteId == Guid.Empty)
			{
				throw new ArgumentNullException("siteId");
			}
			return SPTenantStore.LoadFromDBOrCache(siteId, useTenantStoreCache, Guid.Empty, Guid.Empty, siteId, null, freshnessDelayToleranceInMinutes);
		}

		// Token: 0x0600ECC0 RID: 60608 RVA: 0x005CA670 File Offset: 0x005C8870
		public static SPTenantStore CreateOrLoad(Guid companyId)
		{
			if (companyId == Guid.Empty)
			{
				throw new ArgumentNullException("companyId");
			}
			return SPTenantStore.CreateOrLoad(companyId, companyId);
		}

		// Token: 0x0600ECC1 RID: 60609 RVA: 0x005CA694 File Offset: 0x005C8894
		public static SPTenantStore CreateOrLoad(Guid companyId, Guid siteSubscriptionId)
		{
			if (companyId == Guid.Empty)
			{
				throw new ArgumentNullException("companyId");
			}
			if (siteSubscriptionId == Guid.Empty)
			{
				siteSubscriptionId = companyId;
			}
			bool flag = false;
			SPTenantStore sptenantStore = new SPTenantStore(SPTenantStore.EnsureSite(companyId, siteSubscriptionId, out flag), false);
			if (flag)
			{
				SPSiteSubscriptionPropertyCollection.SetDefaultSubscriptionSettings(sptenantStore);
			}
			return sptenantStore;
		}

		// Token: 0x0600ECC2 RID: 60610 RVA: 0x005CA6E8 File Offset: 0x005C88E8
		public static SPTenantStore CreateOrLoad(Guid companyId, Guid siteSubscriptionId, Guid databaseId)
		{
			if (companyId == Guid.Empty)
			{
				throw new ArgumentNullException("companyId");
			}
			ULS.SendTraceTag(20231813U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CreateOrLoad: Invoked with CompanyId - {0}, SiteSubscriptionId - {1}; DatabaseId - {2}", new object[] { companyId, siteSubscriptionId, databaseId });
			if (siteSubscriptionId == Guid.Empty)
			{
				siteSubscriptionId = companyId;
			}
			bool flag = false;
			SPTenantStore sptenantStore = new SPTenantStore(SPTenantStore.EnsureSite(companyId, siteSubscriptionId, databaseId, out flag), false);
			if (flag)
			{
				SPSiteSubscriptionPropertyCollection.SetDefaultSubscriptionSettings(sptenantStore);
			}
			return sptenantStore;
		}

		// Token: 0x0600ECC3 RID: 60611 RVA: 0x005CA774 File Offset: 0x005C8974
		internal static bool Exists(Guid companyId, string[] propertiesToCheck = null)
		{
			bool flag;
			using (SPTenantStore sptenantStore = SPTenantStore.TryLoadFromCompanyId(companyId, true, SPTenantStore.propertyCacheMaxTTLInMin))
			{
				if (sptenantStore == null)
				{
					flag = false;
				}
				else
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600ECC4 RID: 60612 RVA: 0x005CA7B4 File Offset: 0x005C89B4
		public void RefreshTenantStore()
		{
			this.RefreshFundamentalSite(true);
		}

		// Token: 0x0600ECC5 RID: 60613 RVA: 0x005CA7BD File Offset: 0x005C89BD
		private void RefreshFundamentalSite(bool force)
		{
			this.RefreshFundamentalSite(force, false);
		}

		// Token: 0x0600ECC6 RID: 60614 RVA: 0x005CA7C8 File Offset: 0x005C89C8
		private void RefreshFundamentalSite(bool force, bool refreshPropertyBag)
		{
			lock (this.m_lockTenantStoreRefresh)
			{
				if (force)
				{
					this.m_propertiesFresh = false;
				}
				if (this.m_fundamentalSite == null)
				{
					this.m_propertiesFresh = false;
				}
				if (!this.m_propertiesFresh)
				{
					if (this.m_companyId == Guid.Empty)
					{
						throw new InvalidOperationException("m_companyId");
					}
					if (this.m_siteSubscriptionId == Guid.Empty)
					{
						this.m_siteSubscriptionId = this.m_companyId;
					}
					if (this.m_fundamentalSite != null)
					{
						this.m_fundamentalSite.Dispose();
					}
					this.m_fundamentalSite = SPTenantStore.LoadSPSiteByUrl(SPTenantStore.GetFundamentalSiteUrl(this.m_companyId));
					this.m_fundamentalSitePropertyBag = null;
					if (refreshPropertyBag)
					{
						this.GetRootWebPropertiesFromFundamentalSite();
					}
					this.m_siteSubscriptionId = this.m_fundamentalSite.SiteSubscription.Id.Id;
					this.m_CachedListProperties.Clear();
					this.m_propertiesFresh = true;
				}
			}
		}

		// Token: 0x0600ECC7 RID: 60615 RVA: 0x005CA8CC File Offset: 0x005C8ACC
		private string GetFundamentalSiteAccessCategoryFromStackTrace(string stackTrace, out bool isBackgroundOperation)
		{
			isBackgroundOperation = false;
			string text = "FUNSITE_Unknown";
			if (string.IsNullOrEmpty(stackTrace))
			{
				return text;
			}
			try
			{
				if (SPTenantStore.s_currentProcessName.IndexOf("OWSTIMER", StringComparison.OrdinalIgnoreCase) >= 0 || SPTenantStore.s_currentMachineName.IndexOf("BOT", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					isBackgroundOperation = true;
				}
				if (stackTrace.Contains("ProcessWorkItems") || stackTrace.Contains("CreateTenantWorkflow") || stackTrace.Contains("GetWorkflowTasks") || stackTrace.Contains("ExecuteWorkflow") || stackTrace.Contains("ScheduleTenantWorkItem") || stackTrace.Contains("ExecuteWorkItem") || stackTrace.Contains("Execute @ Invoke @ Invoke") || stackTrace.Contains("InnerInvoke @ Execute @ RunInternal @ Run"))
				{
					text = "FUNSITE_WorkflowORTimer";
					isBackgroundOperation = true;
				}
				else if (stackTrace.Contains("RefreshFromAllContentDatabases"))
				{
					text = "FUNSITE_DiskCacheSeeding";
					isBackgroundOperation = true;
				}
				else if (stackTrace.Contains("TryGetStateFromTenantStore ") || stackTrace.Contains("GroupIdMigrationStateReader") || stackTrace.Contains("GetGroupIdState"))
				{
					text = "FUNSITE_TenantGroupMigration";
					isBackgroundOperation = true;
				}
				else
				{
					text = "FUNSITE_LiveAccess";
				}
			}
			catch (Exception)
			{
				text = "FUNSITE_Exception";
			}
			return text;
		}

		// Token: 0x0600ECC8 RID: 60616 RVA: 0x005CA9F4 File Offset: 0x005C8BF4
		private void GetRootWebPropertiesFromFundamentalSite()
		{
			string stackTrace = SPTenantStore.GetStackTrace(true);
			bool flag = false;
			string fundamentalSiteAccessCategoryFromStackTrace = this.GetFundamentalSiteAccessCategoryFromStackTrace(stackTrace, out flag);
			string text = (this.m_IsCachedObject ? ("SPTenantStore: GetRootWebPropertiesFromFundamentalSite of Category=[" + fundamentalSiteAccessCategoryFromStackTrace + "] invoked for cached Tenant=[{0}], CallStack=[{1}]") : ("SPTenantStore: GetRootWebPropertiesFromFundamentalSite of Category=[" + fundamentalSiteAccessCategoryFromStackTrace + "] invoked for uncached Tenant=[{0}], CallStack=[{1}]"));
			string text2 = string.Format(CultureInfo.InvariantCulture, text, new object[]
			{
				this.m_companyId.ToString(),
				stackTrace
			});
			if (this.m_IsCachedObject)
			{
				if (flag)
				{
					ULS.SendTraceTag(21553373U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text2);
				}
				else
				{
					ULS.SendTraceTag(21553374U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text2);
				}
			}
			else if (flag)
			{
				ULS.SendTraceTag(21553375U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text2);
			}
			else
			{
				ULS.SendTraceTag(4745409U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text2);
			}
			this.m_fundamentalSitePropertyBag = this.FundamentalSite.GetRootWebProperties();
		}

		// Token: 0x0600ECC9 RID: 60617 RVA: 0x005CAAE1 File Offset: 0x005C8CE1
		public SPTenantStore()
		{
		}

		// Token: 0x0600ECCA RID: 60618 RVA: 0x005CAB0C File Offset: 0x005C8D0C
		private SPTenantStore(SPSite fundamentalSite, bool isCachedObject)
		{
			if (fundamentalSite == null)
			{
				throw new ArgumentNullException("fundamentalSite");
			}
			if (fundamentalSite.PrimaryUri == null)
			{
				throw new ArgumentNullException("fundamentalSite#PrimaryUri");
			}
			string text = fundamentalSite.PrimaryUri.ToString();
			if (!text.StartsWith("http://FUNDAMENTAL_DONOTDELETE_", StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Fundamental site URL [URL={0}] does not match correct pattern [pattern={1}]", new object[] { text, "http://FUNDAMENTAL_DONOTDELETE_" }));
			}
			this.m_companyId = SPTenantStore.GetCompanyIdFromUrl(text);
			this.m_fundamentalSite = fundamentalSite;
			this.m_IsCachedObject = isCachedObject;
		}

		// Token: 0x0600ECCB RID: 60619 RVA: 0x005CABC4 File Offset: 0x005C8DC4
		private void ThrowIfNotCacheableFundamentalPropertyBag(Hashtable fundamentalPropertyBag, Guid companyId, Guid siteSubscriptionId, Guid siteId, out Guid storedCompanyId)
		{
			storedCompanyId = Guid.Empty;
			if (fundamentalPropertyBag == null || fundamentalPropertyBag.Keys == null || fundamentalPropertyBag.Keys.Count <= 0 || fundamentalPropertyBag.Values == null || fundamentalPropertyBag.Values.Count <= 0)
			{
				throw new ArgumentNullException("fundamentalPropertyBag");
			}
			string text = "AdOU".ToLowerInvariant();
			string text2 = SPTenantStore.GetPropertyNameFromPropertySetIdTypeIdVersion(SPTenantStore.DefaultPropertySetId, SPSiteSubscriptionSettingsObjectType.AdminProperties, SPTenantStore.DefaultVersion).ToLowerInvariant();
			string text3 = SPTenantStore.GetPropertyNameFromPropertySetIdTypeIdVersion(SPTenantStore.DefaultPropertySetId, SPSiteSubscriptionSettingsObjectType.Properties, SPTenantStore.DefaultVersion).ToLowerInvariant();
			if (!fundamentalPropertyBag.ContainsKey(text))
			{
				string text4 = string.Format("ThrowIfNotCacheableFundamentalPropertyBag for CompanyId {0}, SiteSubsId {1}, SiteId {2}: Property '{3}' is missing in the fundamentalPropertyBag, indicating this tenant may not be fully provisioned, so this cannot be used for caching!", new object[] { companyId, siteSubscriptionId, siteId, text });
				throw new ArgumentException(text4);
			}
			if (!fundamentalPropertyBag.ContainsKey(text2) || !fundamentalPropertyBag.ContainsKey(text3))
			{
				string text5 = string.Format("ThrowIfNotCacheableFundamentalPropertyBag for CompanyId {0}, SiteSubsId {1}, SiteId {2}: One or more of the SiteSubscriptionSettings properties ('{4}', '{5}') are missing in the fundamentalPropertyBag, indicating that subscription settings have not been migrated to TenantStore yet, so this cannot be used for caching!", new object[] { companyId, siteSubscriptionId, siteId, text, text2, text3 });
				ULS.SendTraceTag(20236313U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, text5);
			}
			if (companyId != Guid.Empty && companyId != storedCompanyId)
			{
				string text6 = string.Format("ThrowIfNotCacheableFundamentalPropertyBag for CompanyId {0}, SiteSubsId {1}, SiteId {2}: Tenant takeover detected: CompanyId stored in the property bag {0} does not match incoming CompanyId {1}", storedCompanyId, companyId);
				throw new ArgumentException(text6);
			}
		}

		// Token: 0x0600ECCC RID: 60620 RVA: 0x005CAD4C File Offset: 0x005C8F4C
		private SPTenantStore(Hashtable fundamentalPropertyBag, Guid companyId, Guid siteSubscriptionId, Guid siteId, Guid databaseId, bool isCachedObject)
		{
			if (fundamentalPropertyBag == null || fundamentalPropertyBag.Keys == null || fundamentalPropertyBag.Keys.Count <= 0 || fundamentalPropertyBag.Values == null || fundamentalPropertyBag.Values.Count <= 0)
			{
				throw new ArgumentNullException("fundamentalPropertyBag");
			}
			if (companyId == Guid.Empty && siteSubscriptionId == Guid.Empty && siteId == Guid.Empty)
			{
				throw new ArgumentException("At least ONE of companyId, siteSubscriptionId or siteId must be non-null");
			}
			Guid empty = Guid.Empty;
			this.ThrowIfNotCacheableFundamentalPropertyBag(fundamentalPropertyBag, companyId, siteSubscriptionId, siteId, out empty);
			this.m_fundamentalSitePropertyBag = fundamentalPropertyBag;
			this.m_companyId = empty;
			this.m_siteSubscriptionId = siteSubscriptionId;
			this.m_siteId = siteId;
			this.m_databaseId = databaseId;
			this.m_IsCachedObject = isCachedObject;
		}

		// Token: 0x0600ECCD RID: 60621 RVA: 0x005CAE30 File Offset: 0x005C9030
		private static Guid GetCompanyIdFromUrl(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				throw new ArgumentNullException("url");
			}
			if (!url.StartsWith("http://FUNDAMENTAL_DONOTDELETE_", StringComparison.OrdinalIgnoreCase))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Fundamental site URL [URL={0}] does not match correct pattern [pattern={1}]", new object[] { url, "http://FUNDAMENTAL_DONOTDELETE_" }));
			}
			return new Guid(url.TrimEnd(new char[] { '/' }).Substring("http://FUNDAMENTAL_DONOTDELETE_".Length));
		}

		// Token: 0x0600ECCE RID: 60622 RVA: 0x005CAEB0 File Offset: 0x005C90B0
		private static SPSite LoadSPSite(Guid siteId, string url)
		{
			if (siteId == Guid.Empty && string.IsNullOrEmpty(url))
			{
				throw new ArgumentException("At least one valid argument need to be specified.", "siteId_url");
			}
			SPSite spsite = (string.IsNullOrEmpty(url) ? new SPSite(siteId, SPUserToken.SystemAccount) : new SPSite(url, SPUserToken.SystemAccount));
			if (spsite != null && spsite.SiteSubscription == null)
			{
				SPSite.InvalidateCacheEntry(new Uri(spsite.Url), spsite.ID);
				spsite.Dispose();
				spsite = (string.IsNullOrEmpty(url) ? new SPSite(siteId, SPUserToken.SystemAccount) : new SPSite(url, SPUserToken.SystemAccount));
			}
			return spsite;
		}

		// Token: 0x0600ECCF RID: 60623 RVA: 0x005CAF4D File Offset: 0x005C914D
		private static SPSite LoadSPSiteByUrl(string url)
		{
			return SPTenantStore.LoadSPSite(Guid.Empty, url);
		}

		// Token: 0x0600ECD0 RID: 60624 RVA: 0x005CAF5A File Offset: 0x005C915A
		private static SPSite LoadSPSiteById(Guid Id)
		{
			return SPTenantStore.LoadSPSite(Id, string.Empty);
		}

		// Token: 0x0600ECD1 RID: 60625 RVA: 0x005CAF68 File Offset: 0x005C9168
		private static bool IsSiteProvisioned(string url)
		{
			if (!SPSite.Exists(new Uri(url), true))
			{
				return false;
			}
			bool flag;
			using (SPSite spsite = SPTenantStore.LoadSPSiteByUrl(url))
			{
				if (spsite == null || spsite.RootWeb == null)
				{
					flag = false;
				}
				else
				{
					flag = spsite.RootWeb.Provisioned;
				}
			}
			return flag;
		}

		// Token: 0x0600ECD2 RID: 60626 RVA: 0x005CAFC4 File Offset: 0x005C91C4
		private static SPSite EnsureSite(Guid companyId, Guid siteSubscriptionId, out bool isNewTenant)
		{
			SPTenantStore.SpoCommonHelper.ValidateGuidAgainstEmpty("companyId", companyId);
			SPTenantStore.SpoCommonHelper.ValidateGuidAgainstEmpty("siteSubscriptionId", siteSubscriptionId);
			SPWebApplication defaultWebApplicationOrThrow = SPTenantStore.GetDefaultWebApplicationOrThrow();
			string fundamentalSiteUrl = SPTenantStore.GetFundamentalSiteUrl(companyId);
			SPSite spsite = null;
			isNewTenant = false;
			if (SPTenantStore.IsSiteProvisioned(fundamentalSiteUrl))
			{
				SPTenantStore.SPODiagnosticsService.WriteTraceTag(4335045U, SPTenantStore.SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Medium, "Fundamental Site {0} fully created. Loading fundamental site...", new object[] { fundamentalSiteUrl });
				spsite = SPTenantStore.LoadSPSiteByUrl(fundamentalSiteUrl);
			}
			else
			{
				if (SPSite.Exists(new Uri(fundamentalSiteUrl)))
				{
					SPTenantStore.SPODiagnosticsService.WriteTraceTag(4335046U, SPTenantStore.SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.High, "Fundamental Site {0} partially created. Force deletion of the site.", new object[] { fundamentalSiteUrl });
					SPSite spsite2;
					spsite = (spsite2 = SPTenantStore.LoadSPSiteByUrl(fundamentalSiteUrl));
					try
					{
						spsite.ContentDatabase.ForceDeleteSite(spsite.ID, true, false);
					}
					finally
					{
						if (spsite2 != null)
						{
							((IDisposable)spsite2).Dispose();
						}
					}
				}
				SPSiteSubscription spsiteSubscription = SPSiteSubscription.Create(siteSubscriptionId);
				string name = WindowsIdentity.GetCurrent().Name;
				SPTenantStore.SPODiagnosticsService.WriteEventTag(3289U, SPTenantStore.SPODiagnosticsCategoryNames.TenantOM, EventSeverity.Information, "Creating Fundamental SiteCollection [SiteSubscriptionId={0}, Url={1}, Owner={2}].", new object[]
				{
					siteSubscriptionId,
					fundamentalSiteUrl,
					WindowsIdentity.GetCurrent().Name
				});
				SPSiteCollectionAddParameters spsiteCollectionAddParameters = new SPSiteCollectionAddParameters
				{
					CompatibilityLevel = 15,
					SiteSubscription = spsiteSubscription,
					SiteUrl = fundamentalSiteUrl,
					Title = "Fundamental Site for SharePoint Tenants.",
					Description = "This is the fundamental site for SharePoint Tenants.",
					LCID = 1033U,
					WebTemplate = "FunSite#0",
					OwnerEmail = name,
					OwnerLogin = name,
					OwnerName = name,
					SecondaryContactEmail = null,
					SecondaryContactLogin = null,
					SecondaryContactName = null,
					UseHostHeaderAsSiteName = true,
					CreateFromSiteMaster = true
				};
				SPTenantStore.OverrideCompatibilityRestriction(spsiteCollectionAddParameters);
				spsite = defaultWebApplicationOrThrow.Sites.Add(spsiteCollectionAddParameters);
				isNewTenant = true;
			}
			if (!spsite.RootWeb.Provisioned)
			{
				SPTenantStore.SPODiagnosticsService.WriteTraceTag(4048586U, SPTenantStore.SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Unexpected, "The FunSite {0} is partially provisioned.", new object[] { fundamentalSiteUrl });
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Failed to fully create funsite {0}.", new object[] { fundamentalSiteUrl }));
			}
			if (companyId.CompareTo(siteSubscriptionId) != 0)
			{
				spsite.SetUrl(new Uri(SPTenantStore.GetFundamentalSiteUrl(siteSubscriptionId)), SPUrlZone.Intranet);
			}
			foreach (object obj in spsite.AllWebs)
			{
				SPWeb spweb = (SPWeb)obj;
				SPTenantStore.SPODiagnosticsService.WriteTraceTag(4048587U, SPTenantStore.SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Verbose, "Setting the FunSite Web {0} as NoCrawl.", new object[] { spweb.ID });
				spweb.NoCrawl = true;
				spweb.Update();
				spweb.Dispose();
			}
			return spsite;
		}

		// Token: 0x0600ECD3 RID: 60627 RVA: 0x005CB2A0 File Offset: 0x005C94A0
		private static SPSite EnsureSite(Guid companyId, Guid siteSubscriptionId, Guid databaseId, out bool isNewTenant)
		{
			SPTenantStore.SpoCommonHelper.ValidateGuidAgainstEmpty("companyId", companyId);
			SPTenantStore.SpoCommonHelper.ValidateGuidAgainstEmpty("siteSubscriptionId", siteSubscriptionId);
			SPWebApplication defaultWebApplicationOrThrow = SPTenantStore.GetDefaultWebApplicationOrThrow();
			string fundamentalSiteUrl = SPTenantStore.GetFundamentalSiteUrl(companyId);
			SPSite spsite = null;
			isNewTenant = false;
			if (SPTenantStore.IsSiteProvisioned(fundamentalSiteUrl))
			{
				SPTenantStore.SPODiagnosticsService.WriteTraceTag(0U, SPTenantStore.SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Medium, "Fundamental Site {0} fully created. Loading fundamental site...", new object[] { fundamentalSiteUrl });
				spsite = SPTenantStore.LoadSPSiteByUrl(fundamentalSiteUrl);
			}
			else
			{
				if (SPSite.Exists(new Uri(fundamentalSiteUrl)))
				{
					SPTenantStore.SPODiagnosticsService.WriteTraceTag(0U, SPTenantStore.SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.High, "Fundamental Site {0} partially created. Force deletion of the site.", new object[] { fundamentalSiteUrl });
					SPSite spsite2;
					spsite = (spsite2 = SPTenantStore.LoadSPSiteByUrl(fundamentalSiteUrl));
					try
					{
						spsite.ContentDatabase.ForceDeleteSite(spsite.ID, true, false);
					}
					finally
					{
						if (spsite2 != null)
						{
							((IDisposable)spsite2).Dispose();
						}
					}
				}
				SPSiteSubscription spsiteSubscription = SPSiteSubscription.Create(siteSubscriptionId);
				string name = WindowsIdentity.GetCurrent().Name;
				SPTenantStore.SPODiagnosticsService.WriteEventTag(0U, SPTenantStore.SPODiagnosticsCategoryNames.TenantOM, EventSeverity.Information, "Creating Fundamental SiteCollection [SiteSubscriptionId={0}, Url={1}, Owner={2}, DatabaseId={3}].", new object[]
				{
					siteSubscriptionId,
					fundamentalSiteUrl,
					WindowsIdentity.GetCurrent().Name,
					databaseId
				});
				SPSiteCollectionAddParameters spsiteCollectionAddParameters = new SPSiteCollectionAddParameters
				{
					CompatibilityLevel = 15,
					SiteSubscription = spsiteSubscription,
					SiteUrl = fundamentalSiteUrl,
					Title = "Fundamental Site for SharePoint Tenants.",
					Description = "This is the fundamental site for SharePoint Tenants.",
					LCID = 1033U,
					WebTemplate = "FunSite#0",
					OwnerEmail = name,
					OwnerLogin = name,
					OwnerName = name,
					SecondaryContactEmail = null,
					SecondaryContactLogin = null,
					SecondaryContactName = null,
					UseHostHeaderAsSiteName = true,
					CreateFromSiteMaster = true,
					ContentDatabase = ((databaseId != Guid.Empty) ? (SPFarm.Local.GetObject(databaseId) as SPContentDatabase) : null)
				};
				SPTenantStore.OverrideCompatibilityRestriction(spsiteCollectionAddParameters);
				spsite = defaultWebApplicationOrThrow.Sites.Add(spsiteCollectionAddParameters);
				isNewTenant = true;
			}
			if (!spsite.RootWeb.Provisioned)
			{
				SPTenantStore.SPODiagnosticsService.WriteTraceTag(0U, SPTenantStore.SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Unexpected, "The FunSite {0} is partially provisioned.", new object[] { fundamentalSiteUrl });
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Failed to fully create funsite {0}.", new object[] { fundamentalSiteUrl }));
			}
			if (companyId.CompareTo(siteSubscriptionId) != 0)
			{
				spsite.SetUrl(new Uri(SPTenantStore.GetFundamentalSiteUrl(siteSubscriptionId)), SPUrlZone.Intranet);
			}
			foreach (object obj in spsite.AllWebs)
			{
				SPWeb spweb = (SPWeb)obj;
				SPTenantStore.SPODiagnosticsService.WriteTraceTag(0U, SPTenantStore.SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Verbose, "Setting the FunSite Web {0} as NoCrawl.", new object[] { spweb.ID });
				spweb.NoCrawl = true;
				spweb.Update();
				spweb.Dispose();
			}
			return spsite;
		}

		// Token: 0x0600ECD4 RID: 60628 RVA: 0x005CB59C File Offset: 0x005C979C
		public void EnsureSiteFeatureUpgraded(Guid featureId)
		{
			SPTenantStore.EnsureSiteFeatureUpgraded(this.FundamentalSite, featureId);
		}

		// Token: 0x0600ECD5 RID: 60629 RVA: 0x005CB5AC File Offset: 0x005C97AC
		internal static void EnsureSiteFeatureUpgraded(SPSite site, Guid featureId)
		{
			SPFeature spfeature = null;
			using (new SPMonitoredScope("SPTenantStore.EnsureSiteFeatureUpgraded: Fetch site root web and features.", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter()
			}))
			{
				SPWeb spweb;
				if (!SPCommonKillSwitches.IsOpenWebWithRelativeUrlKillSwitchActivated())
				{
					spweb = site.OpenWeb(site.ServerRelativeUrl, 512);
				}
				else
				{
					spweb = site.OpenWeb("/", 512);
				}
				SPTenantStore.SPODiagnosticsService.WriteTraceTag(TaggingUtilities.ReserveTag(8941964U), SPTenantStore.SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Medium, "Opened root web '{0}'.", new object[] { spweb.Url });
			}
			using (new SPMonitoredScope("SPTenantStore.EnsureSiteFeatureUpgraded: Checking if feature needs upgrade.", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter()
			}))
			{
				try
				{
					spfeature = site.Features[featureId];
					if (spfeature == null)
					{
						SPTenantStore.SPODiagnosticsService.WriteTraceTag(TaggingUtilities.ReserveTag(8941965U), SPTenantStore.SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Medium, "Feature '{0}' is not enabled on site '{1}.", new object[] { featureId, site.Url });
						return;
					}
					if (spfeature.Version.Equals(spfeature.Definition.Version))
					{
						SPTenantStore.SPODiagnosticsService.WriteTraceTag(TaggingUtilities.ReserveTag(8941966U), SPTenantStore.SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Medium, "Feature '{0}' is already upgraded on site '{1}.", new object[] { featureId, site.Url });
						return;
					}
				}
				catch (Exception ex)
				{
					SPTenantStore.SPODiagnosticsService.WriteTraceTag(TaggingUtilities.ReserveTag(8941968U), SPTenantStore.SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Unexpected, "Failed to retrieve feature {0} on site {1}. Ex: {2}", new object[]
					{
						featureId.ToString("D"),
						site.Url,
						ex
					});
					return;
				}
			}
			using (new SPMonitoredScope("SPTenantStore.EnsureSiteFeatureUpgraded: Upgrading feature.", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter()
			}))
			{
				SPTenantStore.SPODiagnosticsService.WriteTraceTag(TaggingUtilities.ReserveTag(8941969U), SPTenantStore.SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Medium, "Feature '{0}' is at version '{1}', definition is '{2}', upgrading feature on site '{3}.", new object[]
				{
					featureId,
					spfeature.Version,
					spfeature.Definition.Version,
					site.Url
				});
				string text = null;
				try
				{
					IEnumerable<Exception> enumerable = spfeature.Upgrade(false);
					if (enumerable != null)
					{
						bool flag = spfeature.Version.Equals(spfeature.Definition.Version);
						foreach (Exception ex2 in enumerable)
						{
							if (text == null)
							{
								if (flag)
								{
									text = string.Format(CultureInfo.InvariantCulture, "Feature upgrade succeeded with warnings for {0} {1}. Warning: ", new object[]
									{
										spfeature.Definition.NameAndIdString,
										spfeature.ScopeAndLocationString
									});
								}
								else
								{
									text = string.Format(CultureInfo.InvariantCulture, "Feature upgrade incomplete for {0} {1}. Exception: ", new object[]
									{
										spfeature.Definition.NameAndIdString,
										spfeature.ScopeAndLocationString
									});
								}
							}
							string text2 = ((ex2.InnerException == null) ? ex2.Message : (ex2.Message + "  (Inner Exception: " + ex2.InnerException.Message + ")"));
							SPTenantStore.SPODiagnosticsService.WriteTraceTag(TaggingUtilities.ReserveTag(8941970U), SPTenantStore.SPODiagnosticsCategoryNames.TenantOM, flag ? TraceSeverity.Medium : TraceSeverity.Unexpected, text + text2, new object[0]);
							if (flag)
							{
								SPTenantStore.SPODiagnosticsService.WriteTraceTag(TaggingUtilities.ReserveTag(8941971U), SPTenantStore.SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Medium, text + text2, new object[0]);
							}
							else
							{
								SPTenantStore.SPODiagnosticsService.WriteTraceTag(TaggingUtilities.ReserveTag(8941972U), SPTenantStore.SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Unexpected, text + text2, new object[0]);
							}
						}
					}
				}
				catch (Exception ex3)
				{
					SPTenantStore.SPODiagnosticsService.WriteTraceTag(TaggingUtilities.ReserveTag(8941973U), SPTenantStore.SPODiagnosticsCategoryNames.TenantOM, TraceSeverity.Unexpected, "Feature upgrade failed for {0} {1}. Ex: {2}", new object[]
					{
						spfeature.Definition.NameAndIdString,
						spfeature.ScopeAndLocationString,
						ex3
					});
				}
			}
		}

		// Token: 0x0600ECD6 RID: 60630 RVA: 0x005CBA5C File Offset: 0x005C9C5C
		private static void OverrideCompatibilityRestriction(SPSiteCollectionAddParameters parameters)
		{
			Type type = parameters.GetType();
			PropertyInfo property = type.GetProperty("OverrideCompatibilityRestriction", BindingFlags.Instance | BindingFlags.NonPublic);
			if (property == null)
			{
				throw new InvalidOperationException("Cannot find OverrideCompatibilityRestriction property");
			}
			property.SetValue(parameters, true);
		}

		// Token: 0x0600ECD7 RID: 60631 RVA: 0x005CBA9F File Offset: 0x005C9C9F
		private static string GetFundamentalSiteUrl(Guid companyId)
		{
			SPTenantStore.SpoCommonHelper.ValidateGuidAgainstEmpty("companyId", companyId);
			return "http://FUNDAMENTAL_DONOTDELETE_" + companyId;
		}

		// Token: 0x0600ECD8 RID: 60632 RVA: 0x005CBABC File Offset: 0x005C9CBC
		private static SPWebApplication GetDefaultWebApplicationOrThrow()
		{
			SPWebService contentService = SPWebService.ContentService;
			SPWebApplication spwebApplication = null;
			if (contentService != null)
			{
				foreach (SPWebApplication spwebApplication2 in contentService.WebApplications)
				{
					Uri responseUri = spwebApplication2.GetResponseUri(SPUrlZone.Default);
					if (responseUri != null && responseUri.Port == 80)
					{
						spwebApplication = spwebApplication2;
					}
				}
			}
			if (spwebApplication == null)
			{
				throw new InvalidOperationException("Cannot find default web application to start site creation.");
			}
			return spwebApplication;
		}

		// Token: 0x0600ECD9 RID: 60633 RVA: 0x005CBB4C File Offset: 0x005C9D4C
		private static bool GetFlightValue(string flightName, bool defaultValue = false)
		{
			SPTenantStore.FlightEntry flightEntry = SPTenantStore.cacheFlight[flightName];
			if (flightEntry != null)
			{
				if ((DateTime.UtcNow - flightEntry.TimeStamp).TotalSeconds <= (double)SPTenantStore.flightCacheTTLInSeconds)
				{
					return flightEntry.FlightValue;
				}
				SPTenantStore.cacheFlight[flightName] = null;
			}
			bool propertyFromFarm = SPTenantStore.GetPropertyFromFarm(SPFarm.Local, flightName, defaultValue);
			SPTenantStore.cacheFlight[flightName] = new SPTenantStore.FlightEntry(propertyFromFarm);
			return propertyFromFarm;
		}

		// Token: 0x0600ECDA RID: 60634 RVA: 0x005CBBBC File Offset: 0x005C9DBC
		private static bool GetPropertyFromFarm(SPFarm farm, string propertyName, bool defaultValue = false)
		{
			if (farm == null || farm.Properties == null)
			{
				throw new ArgumentNullException("farm");
			}
			bool flag;
			try
			{
				if (farm.Properties.ContainsKey(propertyName))
				{
					flag = (bool)farm.Properties[propertyName];
				}
				else
				{
					flag = defaultValue;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5284866U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "{0}: cannot access Properties of SPFarm.Local. Falling back to {1}... Exception: {2}", new object[]
				{
					propertyName,
					ex.ToString(),
					defaultValue
				});
				flag = defaultValue;
			}
			return flag;
		}

		// Token: 0x0600ECDB RID: 60635 RVA: 0x005CBCD0 File Offset: 0x005C9ED0
		private static void SetPropertyToFarm(string propertyName, bool value)
		{
			SPTenantStore.cacheFlight[propertyName] = null;
			Action action = delegate
			{
				if (SPFarm.Local.Properties.ContainsKey(propertyName))
				{
					SPFarm.Local.Properties[propertyName] = value;
				}
				else
				{
					SPFarm.Local.Properties.Add(propertyName, value);
				}
				SPFarm.Local.Update();
			};
			try
			{
				action();
			}
			catch (SPUpdatedConcurrencyException ex)
			{
				ULS.SendTraceTag(5284867U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}: concurrency exception while updating SPFarm.Local. Trying again... Exception: {1}", new object[]
				{
					propertyName,
					ex.ToString()
				});
				action();
			}
		}

		// Token: 0x17004872 RID: 18546
		// (get) Token: 0x0600ECDC RID: 60636 RVA: 0x005CBD60 File Offset: 0x005C9F60
		// (set) Token: 0x0600ECDD RID: 60637 RVA: 0x005CBD63 File Offset: 0x005C9F63
		public static bool UseTenantStoreForTenantMetadata
		{
			get
			{
				return false;
			}
			set
			{
				SPTenantStore.SetPropertyToFarm(FundamentalSiteConstants.UseTenantStoreForTenantMetadataPropertyName, value);
			}
		}

		// Token: 0x17004873 RID: 18547
		// (get) Token: 0x0600ECDE RID: 60638 RVA: 0x005CBD70 File Offset: 0x005C9F70
		// (set) Token: 0x0600ECDF RID: 60639 RVA: 0x005CBD73 File Offset: 0x005C9F73
		public static bool UseTenantStoreForHeartbeatTenantsOnly
		{
			get
			{
				return false;
			}
			set
			{
				SPTenantStore.SetPropertyToFarm(FundamentalSiteConstants.UseTenantStoreForHeartbeatTenantsOnlyPropertyName, value);
			}
		}

		// Token: 0x17004874 RID: 18548
		// (get) Token: 0x0600ECE0 RID: 60640 RVA: 0x005CBD80 File Offset: 0x005C9F80
		// (set) Token: 0x0600ECE1 RID: 60641 RVA: 0x005CBD83 File Offset: 0x005C9F83
		public static bool UseTenantStoreForFeaturePacks
		{
			get
			{
				return false;
			}
			set
			{
				SPTenantStore.SetPropertyToFarm(FundamentalSiteConstants.UseTenantStoreForFeaturePacksPropertyName, value);
			}
		}

		// Token: 0x17004875 RID: 18549
		// (get) Token: 0x0600ECE2 RID: 60642 RVA: 0x005CBD90 File Offset: 0x005C9F90
		// (set) Token: 0x0600ECE3 RID: 60643 RVA: 0x005CBD9D File Offset: 0x005C9F9D
		public static bool BypassSubscriptionSettingsServiceOnWrite
		{
			get
			{
				return SPTenantStore.GetFlightValue(FundamentalSiteConstants.BypassSubscriptionSettingsServiceOnWritePropertyName, false);
			}
			set
			{
				SPTenantStore.SetPropertyToFarm(FundamentalSiteConstants.BypassSubscriptionSettingsServiceOnWritePropertyName, value);
			}
		}

		// Token: 0x17004876 RID: 18550
		// (get) Token: 0x0600ECE4 RID: 60644 RVA: 0x005CBDAA File Offset: 0x005C9FAA
		// (set) Token: 0x0600ECE5 RID: 60645 RVA: 0x005CBDAD File Offset: 0x005C9FAD
		public static bool ShouldReadFromTenantStore
		{
			get
			{
				return false;
			}
			set
			{
				SPTenantStore.SetPropertyToFarm(FundamentalSiteConstants.ShouldReadFromTenantStorePropertyName, value);
			}
		}

		// Token: 0x17004877 RID: 18551
		// (get) Token: 0x0600ECE6 RID: 60646 RVA: 0x005CBDBA File Offset: 0x005C9FBA
		// (set) Token: 0x0600ECE7 RID: 60647 RVA: 0x005CBDBD File Offset: 0x005C9FBD
		public static bool FastReadFromTenantStore
		{
			get
			{
				return false;
			}
			set
			{
				SPTenantStore.SetPropertyToFarm(FundamentalSiteConstants.FastReadFromTenantStorePropertyName, value);
			}
		}

		// Token: 0x17004878 RID: 18552
		// (get) Token: 0x0600ECE8 RID: 60648 RVA: 0x005CBDCA File Offset: 0x005C9FCA
		public Guid CompanyId
		{
			get
			{
				return this.m_companyId;
			}
		}

		// Token: 0x17004879 RID: 18553
		// (get) Token: 0x0600ECE9 RID: 60649 RVA: 0x005CBDD4 File Offset: 0x005C9FD4
		public Guid SiteSubscriptionId
		{
			get
			{
				if (this.m_siteSubscriptionId == Guid.Empty)
				{
					if (this.FundamentalSite == null || this.FundamentalSite.SiteSubscription == null)
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "There is no site subscription id defined for this tenant object [CompanyId={0}].", new object[] { this.CompanyId }));
					}
					this.m_siteSubscriptionId = this.FundamentalSite.SiteSubscription.Id.Id;
				}
				return this.m_siteSubscriptionId;
			}
		}

		// Token: 0x1700487A RID: 18554
		// (get) Token: 0x0600ECEA RID: 60650 RVA: 0x005CBE58 File Offset: 0x005CA058
		public Guid SiteId
		{
			get
			{
				if (this.m_siteId == Guid.Empty)
				{
					if (this.FundamentalSite == null || !(this.FundamentalSite.ID != Guid.Empty))
					{
						throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "There is no siteId defined for the fundamental site of this tenant object [CompanyId={0}].", new object[] { this.CompanyId }));
					}
					this.m_siteId = this.FundamentalSite.ID;
				}
				return this.m_siteId;
			}
		}

		// Token: 0x1700487B RID: 18555
		// (get) Token: 0x0600ECEB RID: 60651 RVA: 0x005CBEDA File Offset: 0x005CA0DA
		public Guid DatabaseId
		{
			get
			{
				if (this.m_databaseId == Guid.Empty)
				{
					this.m_databaseId = this.Database.Id;
				}
				return this.m_databaseId;
			}
		}

		// Token: 0x1700487C RID: 18556
		// (get) Token: 0x0600ECEC RID: 60652 RVA: 0x005CBF08 File Offset: 0x005CA108
		public SPContentDatabase Database
		{
			get
			{
				if (this.FundamentalSite != null && this.FundamentalSite.ContentDatabase != null)
				{
					return this.FundamentalSite.ContentDatabase;
				}
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "There is no content database defined for this tenant object [CompanyId={0}].", new object[] { this.CompanyId }));
			}
		}

		// Token: 0x1700487D RID: 18557
		// (get) Token: 0x0600ECED RID: 60653 RVA: 0x005CBF68 File Offset: 0x005CA168
		public string DatabaseName
		{
			get
			{
				if (this.FundamentalSite != null && this.FundamentalSite.ContentDatabase != null)
				{
					return this.FundamentalSite.ContentDatabase.Name;
				}
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "There is no content database defined for this tenant object [CompanyId={0}].", new object[] { this.CompanyId }));
			}
		}

		// Token: 0x1700487E RID: 18558
		// (get) Token: 0x0600ECEE RID: 60654 RVA: 0x005CBFCB File Offset: 0x005CA1CB
		public SPSiteSubscription SiteSubscription
		{
			get
			{
				return this.FundamentalSite.SiteSubscription;
			}
		}

		// Token: 0x1700487F RID: 18559
		// (get) Token: 0x0600ECEF RID: 60655 RVA: 0x005CBFD8 File Offset: 0x005CA1D8
		internal SPSite FundamentalSite
		{
			get
			{
				if (this.m_fundamentalSite == null)
				{
					this.RefreshFundamentalSite(true);
				}
				if (this.m_fundamentalSite != null)
				{
					return this.m_fundamentalSite;
				}
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "There is no fundamental site defined for this tenant object [CompanyId={0}].", new object[] { this.CompanyId }));
			}
		}

		// Token: 0x17004880 RID: 18560
		// (get) Token: 0x0600ECF0 RID: 60656 RVA: 0x005CC02D File Offset: 0x005CA22D
		public SPWeb FundamentalWeb
		{
			get
			{
				return this.FundamentalSite.RootWeb;
			}
		}

		// Token: 0x17004881 RID: 18561
		// (get) Token: 0x0600ECF1 RID: 60657 RVA: 0x005CC03A File Offset: 0x005CA23A
		public SPServiceContext ServiceContext
		{
			get
			{
				return SPServiceContext.GetContext(this.FundamentalSite);
			}
		}

		// Token: 0x17004882 RID: 18562
		// (get) Token: 0x0600ECF2 RID: 60658 RVA: 0x005CC048 File Offset: 0x005CA248
		public bool IsNewTenant
		{
			get
			{
				bool flag2;
				using (new SPMonitoredScope("SPTenantStore.IsNewTenant", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
				{
					bool flag = SPKillSwitch.IsActivated(SPTenantStore.EnableCachedIsNewTenantKillSwitchGuid, SPTenantStore.EnableCachedIsNewTenantKillSwitchLastModifiedDate, SPTenantStore.EnableCachedIsNewTenantKillSwitchLabel);
					if (flag)
					{
						ULS.SendTraceTag(18655387U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SPTenantStore.IsNewTenant: Killswitch EnableCachedIsNewTenantKillSwitch [{0}] is ENABLED", new object[] { SPTenantStore.EnableCachedIsNewTenantKillSwitchGuid }));
						if (this.SiteSubscription == null || this.SiteSubscription.Sites == null)
						{
							throw new InvalidOperationException("The SiteSubscription is not initialized correctly.");
						}
						flag2 = this.SiteSubscription.Sites.Count <= 1;
					}
					else
					{
						string property = this.GetProperty("IsNewTenant");
						if (!string.IsNullOrEmpty(property))
						{
							bool flag3 = true;
							if (bool.TryParse(property, out flag3))
							{
								return flag3;
							}
							ULS.SendTraceTag(18655388U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "SPTenantStore.IsNewTenant: Error converting propbag [{0}]'s value [{1}] to bool", new object[] { "IsNewTenant", property }));
						}
						ULS.SendTraceTag(18655389U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantStore.IsNewTenant: Not found in propbag; computing site count for this tenant's subscription on the fly");
						if (this.SiteSubscription == null || this.SiteSubscription.Sites == null)
						{
							throw new InvalidOperationException("The SiteSubscription is not initialized correctly.");
						}
						bool flag4 = this.SiteSubscription.Sites.Count <= 1;
						if (!flag4)
						{
							ULS.SendTraceTag(18655390U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SPTenantStore.IsNewTenant: Persisting its computed value [{0}] into propbag since it is immutable from this point onwards", new object[] { flag4 }));
							this.AddOrUpdateProperty("IsNewTenant", flag4.ToString(), true);
						}
						else
						{
							ULS.SendTraceTag(18655391U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.CurrentCulture, "SPTenantStore.IsNewTenant: NOT Persisting its computed value [{0}] into propbag since it was computed as TRUE and is not immutable", new object[] { flag4 }));
						}
						flag2 = flag4;
					}
				}
				return flag2;
			}
		}

		// Token: 0x17004883 RID: 18563
		// (get) Token: 0x0600ECF3 RID: 60659 RVA: 0x005CC254 File Offset: 0x005CA454
		internal static Guid DefaultPropertySetId
		{
			get
			{
				return Guid.Empty;
			}
		}

		// Token: 0x17004884 RID: 18564
		// (get) Token: 0x0600ECF4 RID: 60660 RVA: 0x005CC25B File Offset: 0x005CA45B
		internal static long DefaultVersion
		{
			get
			{
				return 1L;
			}
		}

		// Token: 0x0600ECF5 RID: 60661 RVA: 0x005CC25F File Offset: 0x005CA45F
		public void Dispose()
		{
			if (this.m_fundamentalSite != null && !this.m_IsCachedObject)
			{
				this.m_fundamentalSite.Dispose();
				this.m_fundamentalSite = null;
			}
		}

		// Token: 0x0600ECF6 RID: 60662 RVA: 0x005CC283 File Offset: 0x005CA483
		public static SPWebApplication GetDefaultContentWebApplicationOrThrow()
		{
			return SPTenantStore.GetDefaultWebApplicationOrThrow();
		}

		// Token: 0x0600ECF7 RID: 60663 RVA: 0x005CC28C File Offset: 0x005CA48C
		internal static string GetPropertyNameFromPropertySetIdTypeIdVersion(Guid propertySetId, Guid typeId, long version)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(typeId.ToString());
			stringBuilder.Append(":");
			stringBuilder.Append(version.ToString(CultureInfo.InvariantCulture));
			return stringBuilder.ToString();
		}

		// Token: 0x0600ECF8 RID: 60664 RVA: 0x005CC2D8 File Offset: 0x005CA4D8
		internal static string GetPropertyNameFromTypeId(Guid typeId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(typeId.ToString());
			stringBuilder.Append(":");
			stringBuilder.Append(SPTenantStore.DefaultVersion.ToString(CultureInfo.InvariantCulture));
			return stringBuilder.ToString();
		}

		// Token: 0x0600ECF9 RID: 60665 RVA: 0x005CC32A File Offset: 0x005CA52A
		internal static string GetStackTrace()
		{
			return SPTenantStore.GetStackTrace(false);
		}

		// Token: 0x0600ECFA RID: 60666 RVA: 0x005CC334 File Offset: 0x005CA534
		internal static string GetStackTrace(bool randomizeForLoad)
		{
			string text;
			try
			{
				bool flag = !randomizeForLoad || SPTenantStore.SPTenantStoreDiskCacheRefreshJobDefinition.SRandom.Random(0, 1000) >= 999;
				if (flag)
				{
					StackTrace stackTrace = new StackTrace(1);
					StringBuilder stringBuilder = new StringBuilder();
					foreach (StackFrame stackFrame in stackTrace.GetFrames())
					{
						stringBuilder.Append(" @ ");
						stringBuilder.Append(stackFrame.GetMethod().Name);
					}
					text = stringBuilder.ToString();
				}
				else
				{
					text = " @ SKIP GETTING STACK TRACE";
				}
			}
			catch
			{
				text = " @ ERROR GETTING STACK TRACE";
			}
			return text;
		}

		// Token: 0x0600ECFB RID: 60667 RVA: 0x005CC3DC File Offset: 0x005CA5DC
		private void RefreshTenantStoreCache(string methodName, bool isDoNotInvalidateTenantStoreCacheOnWriteKillSwitchEnabled)
		{
			if (string.IsNullOrEmpty(methodName))
			{
				throw new ArgumentNullException("methodName");
			}
			bool flag = !SPKillSwitch.IsActivated(SPTenantStore.UseTenantStoreDiskCacheKillSwitch, SPTenantStore.UseTenantStoreDiskCacheKillSwitchLastModifiedDate, SPTenantStore.UseTenantStoreDiskCacheKillSwitchLabel) && SPTenantStore.ShouldUseTenantStoreCache(methodName);
			if (flag)
			{
				bool flag2 = false;
				try
				{
					if (this.m_fundamentalSitePropertyBag == null || isDoNotInvalidateTenantStoreCacheOnWriteKillSwitchEnabled)
					{
						lock (this.m_lockTenantStoreRefresh)
						{
							if (this.m_fundamentalSitePropertyBag == null || isDoNotInvalidateTenantStoreCacheOnWriteKillSwitchEnabled)
							{
								this.GetRootWebPropertiesFromFundamentalSite();
							}
						}
					}
					SPTenantStore.TenantStoreDiskCache.SetTenantStorePropertiesChanged(this.Database, this.SiteSubscriptionId, this.SiteId);
					flag2 = true;
					lock (SPTenantStore.lockTenantStoreCache)
					{
						if (SPTenantStore.cacheTenantStoreOnDisk == null)
						{
							SPTenantStore.cacheTenantStoreOnDisk = new SPTenantStore.TenantStoreDiskCache();
						}
					}
					SPTenantStore.cacheTenantStoreOnDisk.WriteToFileSystemCache(this.CompanyId, this.m_fundamentalSitePropertyBag, this.CompanyId, this.SiteSubscriptionId, this.SiteId, this.DatabaseId);
					if (this.CompanyId != this.SiteSubscriptionId)
					{
						SPTenantStore.cacheTenantStoreOnDisk.WriteToFileSystemCache(this.SiteSubscriptionId, this.m_fundamentalSitePropertyBag, this.CompanyId, this.SiteSubscriptionId, this.SiteId, this.DatabaseId);
					}
					SPTenantStore.cacheTenantStoreOnDisk.WriteToFileSystemCache(this.SiteId, this.m_fundamentalSitePropertyBag, this.CompanyId, this.SiteSubscriptionId, this.SiteId, this.DatabaseId);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(19690825U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "{0}: Could not update Tenant Store Disk Cache for CompanyId [{1}]. Exception: [{2}]. Ignoring...", new object[]
					{
						methodName,
						this.m_companyId.ToString(),
						ex.ToString()
					});
					if (!flag2)
					{
						SPTenantStore.TenantStoreDiskCache.SetTenantStorePropertiesChanged(this.Database, this.SiteSubscriptionId, this.SiteId);
					}
				}
			}
			if (!this.m_IsCachedObject)
			{
				lock (SPTenantStore.lockTenantStoreCache)
				{
					SPTenantStore.cacheTenantStore.Invalidate(this.SiteSubscriptionId);
					if (this.CompanyId != this.SiteSubscriptionId)
					{
						SPTenantStore.cacheTenantStore.Invalidate(this.CompanyId);
					}
					SPTenantStore.cacheTenantStore.Invalidate(this.SiteId);
				}
			}
		}

		// Token: 0x0600ECFC RID: 60668 RVA: 0x005CC680 File Offset: 0x005CA880
		public void AddOrUpdateProperty(string propertyName, string targetValue)
		{
			this.AddOrUpdateProperty(propertyName, targetValue, false);
		}

		// Token: 0x0600ECFD RID: 60669 RVA: 0x005CCB9C File Offset: 0x005CAD9C
		public void AddOrUpdateProperty(string propertyName, string targetValue, bool allowUnsafeUpdates)
		{
			if (string.IsNullOrEmpty(propertyName))
			{
				throw new ArgumentNullException("propertyName");
			}
			if (targetValue != null && (long)targetValue.Length > (long)((ulong)SPWebService.ContentService.MaxTenantStoreValueLength))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Value cannot be longger than {0}.", new object[] { SPWebService.ContentService.MaxTenantStoreValueLength }));
			}
			propertyName = propertyName.ToLowerInvariant();
			bool isDoNotInvalidateTenantStoreCacheOnWriteKillSwitchEnabled = !this.m_IsCachedObject;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				this.RefreshFundamentalSite(isDoNotInvalidateTenantStoreCacheOnWriteKillSwitchEnabled);
				if (this.FundamentalSite.RootWeb.AllProperties.ContainsKey(propertyName))
				{
					string text = (string)this.FundamentalSite.RootWeb.GetProperty(propertyName);
					SPSiteSubscriptionSettings.ThrowIfCriticalPropertyEmpty(this.SiteSubscriptionId, propertyName, targetValue, text, typeof(string));
					string text2 = string.Format(CultureInfo.InvariantCulture, "SPTenantStore: AddOrUpdateProperty: Changing value for [propertyName={0}], [currentValue={1}], [targetValue={2}], Tenant=[{3}]", new object[]
					{
						propertyName,
						text,
						targetValue,
						this.SiteSubscriptionId.ToString()
					});
					ULS.SendTraceTag(4745415U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text2);
					if (SPKillSwitch.IsActivated(SPTenantStore.EnableSPWebUnsafeUpdatesKillSwitchGuid, SPTenantStore.EnableSPWebUnsafeUpdatesKillSwitchLastModifiedDate, SPTenantStore.EnableSPWebUnsafeUpdatesKillSwitchLabel))
					{
						this.FundamentalSite.RootWeb.SetProperty(propertyName, (targetValue == null) ? string.Empty : targetValue);
						this.FundamentalSite.RootWeb.Update();
					}
					else if (allowUnsafeUpdates && !this.FundamentalSite.RootWeb.AllowUnsafeUpdates)
					{
						this.DoSPWebUnsafeUpdate(this.FundamentalSite.RootWeb, delegate
						{
							this.FundamentalSite.RootWeb.SetProperty(propertyName, (targetValue == null) ? string.Empty : targetValue);
						});
					}
					else
					{
						this.FundamentalSite.RootWeb.SetProperty(propertyName, (targetValue == null) ? string.Empty : targetValue);
						this.FundamentalSite.RootWeb.Update();
					}
					SPTenantStore.AddTenantStorePropertyUsageLog(this.SiteSubscriptionId, propertyName, text, targetValue, TenantStorePropertyOperationType.Update, TenantPropertyOperationTargetStore.FunSite);
				}
				else
				{
					string text3 = string.Format(CultureInfo.InvariantCulture, "SPTenantStore: AddOrUpdateProperty: Adding value for [propertyName={0}] to [targetValue={1}], Tenant=[{2}]", new object[]
					{
						propertyName,
						targetValue,
						this.SiteSubscriptionId.ToString()
					});
					ULS.SendTraceTag(4745416U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text3);
					if (SPKillSwitch.IsActivated(SPTenantStore.EnableSPWebUnsafeUpdatesKillSwitchGuid, SPTenantStore.EnableSPWebUnsafeUpdatesKillSwitchLastModifiedDate, SPTenantStore.EnableSPWebUnsafeUpdatesKillSwitchLabel))
					{
						this.FundamentalSite.RootWeb.AddProperty(propertyName, (targetValue == null) ? string.Empty : targetValue);
						this.FundamentalSite.RootWeb.Update();
					}
					else if (allowUnsafeUpdates && !this.FundamentalSite.RootWeb.AllowUnsafeUpdates)
					{
						this.DoSPWebUnsafeUpdate(this.FundamentalSite.RootWeb, delegate
						{
							this.FundamentalSite.RootWeb.AddProperty(propertyName, (targetValue == null) ? string.Empty : targetValue);
						});
					}
					else
					{
						this.FundamentalSite.RootWeb.AddProperty(propertyName, (targetValue == null) ? string.Empty : targetValue);
						this.FundamentalSite.RootWeb.Update();
					}
					SPTenantStore.AddTenantStorePropertyUsageLog(this.SiteSubscriptionId, propertyName, "", targetValue, TenantStorePropertyOperationType.Add, TenantPropertyOperationTargetStore.FunSite);
				}
				if (!isDoNotInvalidateTenantStoreCacheOnWriteKillSwitchEnabled && this.m_fundamentalSitePropertyBag != null)
				{
					string text4 = string.Empty;
					if (this.m_fundamentalSitePropertyBag.ContainsKey(propertyName))
					{
						((MetaInfoProperty)this.m_fundamentalSitePropertyBag[propertyName]).Value = ((targetValue == null) ? string.Empty : targetValue);
					}
					else if (this.m_fundamentalSitePropertyBag.ContainsKey(text4 = propertyName.Replace(":", "\\:")))
					{
						((MetaInfoProperty)this.m_fundamentalSitePropertyBag[text4]).Value = ((targetValue == null) ? string.Empty : targetValue);
					}
					else
					{
						MetaInfoProperty metaInfoProperty = new MetaInfoProperty(propertyName, (targetValue == null) ? string.Empty : targetValue);
						this.m_fundamentalSitePropertyBag.Add(propertyName, metaInfoProperty);
					}
				}
				this.RefreshTenantStoreCache("AddOrUpdateProperty", isDoNotInvalidateTenantStoreCacheOnWriteKillSwitchEnabled);
			});
		}

		// Token: 0x0600ECFE RID: 60670 RVA: 0x005CCC84 File Offset: 0x005CAE84
		private void DoSPWebUnsafeUpdate(SPWeb web, Action action)
		{
			ULS.SendTraceTag(19204056U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format("SPTenantStore.DoSPWebUnsafeUpdate called. StackTrace: {0}", SPTenantStore.GetStackTrace()));
			SPSecurity.RunWithAllowUnsafeUpdates(web, delegate
			{
				action();
				web.Update();
			});
		}

		// Token: 0x0600ECFF RID: 60671 RVA: 0x005CCF28 File Offset: 0x005CB128
		public void RemoveProperty(string propertyName)
		{
			if (string.IsNullOrEmpty(propertyName))
			{
				throw new ArgumentNullException("propertyName");
			}
			propertyName = propertyName.ToLowerInvariant();
			bool isDoNotInvalidateTenantStoreCacheOnWriteKillSwitchEnabled = !this.m_IsCachedObject;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				this.RefreshFundamentalSite(isDoNotInvalidateTenantStoreCacheOnWriteKillSwitchEnabled);
				if (this.FundamentalSite.RootWeb.AllProperties.ContainsKey(propertyName))
				{
					string text = (string)this.FundamentalSite.RootWeb.GetProperty(propertyName);
					SPSiteSubscriptionSettings.ThrowIfCriticalPropertyEmpty(this.SiteSubscriptionId, propertyName, string.Empty, text, typeof(string));
					string text2 = string.Format(CultureInfo.InvariantCulture, "SPTenantStore: RemoveProperty: Removing value for [propertyName={0}], [currentValue={1}], Tenant=[{2}]", new object[]
					{
						propertyName,
						text,
						this.SiteSubscriptionId.ToString()
					});
					ULS.SendTraceTag(4745417U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text2);
					this.FundamentalSite.RootWeb.DeleteProperty(propertyName);
					this.FundamentalSite.RootWeb.Update();
					SPTenantStore.AddTenantStorePropertyUsageLog(this.SiteSubscriptionId, propertyName, text, "", TenantStorePropertyOperationType.Delete, TenantPropertyOperationTargetStore.FunSite);
				}
				else
				{
					string text3 = string.Format(CultureInfo.InvariantCulture, "SPTenantStore: RemoveProperty: No existing value for [propertyName={0}], Tenant=[{1}]: doing nothing in remove", new object[]
					{
						propertyName,
						this.SiteSubscriptionId.ToString()
					});
					ULS.SendTraceTag(4745418U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text3);
					SPTenantStore.AddTenantStorePropertyUsageLog(this.SiteSubscriptionId, propertyName, "", "", TenantStorePropertyOperationType.Delete, TenantPropertyOperationTargetStore.FunSite);
				}
				if (!isDoNotInvalidateTenantStoreCacheOnWriteKillSwitchEnabled && this.m_fundamentalSitePropertyBag != null)
				{
					string text4 = string.Empty;
					if (this.m_fundamentalSitePropertyBag.ContainsKey(propertyName))
					{
						this.m_fundamentalSitePropertyBag.Remove(propertyName);
					}
					else if (this.m_fundamentalSitePropertyBag.ContainsKey(text4 = propertyName.Replace(":", "\\:")))
					{
						this.m_fundamentalSitePropertyBag.Remove(text4);
					}
				}
				this.RefreshTenantStoreCache("RemoveProperty", isDoNotInvalidateTenantStoreCacheOnWriteKillSwitchEnabled);
			});
		}

		// Token: 0x0600ED00 RID: 60672 RVA: 0x005CD278 File Offset: 0x005CB478
		public string GetProperty(string propertyName)
		{
			if (string.IsNullOrEmpty(propertyName))
			{
				throw new ArgumentNullException("propertyName");
			}
			propertyName = propertyName.ToLowerInvariant();
			string result = string.Empty;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				bool flag = !SPKillSwitch.IsActivated(SPTenantStore.UseTenantStoreDiskCacheKillSwitch, SPTenantStore.UseTenantStoreDiskCacheKillSwitchLastModifiedDate, SPTenantStore.UseTenantStoreDiskCacheKillSwitchLabel) && SPTenantStore.ShouldUseTenantStoreCache("GetProperty");
				if (flag)
				{
					if (this.m_fundamentalSitePropertyBag == null)
					{
						this.RefreshFundamentalSite(false);
					}
				}
				else
				{
					this.RefreshFundamentalSite(false);
				}
				if (SPTenantStore.FastReadFromTenantStore && this.FundamentalSite.ContentDatabase.SupportsFastReadRootWebProperties)
				{
					if (this.m_fundamentalSitePropertyBag == null)
					{
						lock (this.m_lockTenantStoreRefresh)
						{
							if (this.m_fundamentalSitePropertyBag == null)
							{
								ULS.SendTraceTag(18106199U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPTenantStore.GetProperty: Refreshing properties of Tenant [" + this.m_companyId.ToString() + "] by calling GetRootWebProperties()");
								this.GetRootWebPropertiesFromFundamentalSite();
							}
						}
					}
					string text = string.Empty;
					if (this.m_fundamentalSitePropertyBag.ContainsKey(propertyName))
					{
						result = (string)((MetaInfoProperty)this.m_fundamentalSitePropertyBag[propertyName]).Value;
						return;
					}
					if (this.m_fundamentalSitePropertyBag.ContainsKey(text = propertyName.Replace(":", "\\:")))
					{
						result = (string)((MetaInfoProperty)this.m_fundamentalSitePropertyBag[text]).Value;
						return;
					}
					result = string.Empty;
					return;
				}
				else
				{
					if (SPTenantStore.FastReadFromTenantStore)
					{
						ULS.SendTraceTag(6850210U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "FastRead is turn on while the content database does not support FastReadRootWebProperties yet. Fall back to the original mode.");
					}
					if (this.FundamentalSite.RootWeb.AllProperties.ContainsKey(propertyName))
					{
						string text2 = (string)this.FundamentalSite.RootWeb.GetProperty(propertyName);
						string text3 = string.Format(CultureInfo.InvariantCulture, "SPTenantStore: GetProperty: Getting value for [propertyName={0}], [currentValue={1}], Tenant=[{2}]", new object[]
						{
							propertyName,
							text2,
							this.m_siteSubscriptionId.ToString()
						});
						ULS.SendTraceTag(4745419U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text3);
						result = text2;
						return;
					}
					string text4 = string.Format(CultureInfo.InvariantCulture, "SPTenantStore: GetProperty: No existing value for [propertyName={0}], Tenant=[{1}]", new object[]
					{
						propertyName,
						this.SiteSubscriptionId.ToString()
					});
					ULS.SendTraceTag(4745420U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text4);
					result = string.Empty;
					return;
				}
			});
			return result;
		}

		// Token: 0x0600ED01 RID: 60673 RVA: 0x005CD2E4 File Offset: 0x005CB4E4
		public T SafeGetPropertyFromList<T>(string propertyName, string listName, SPTenantStore.GetPropertyFromList<T> getPropertyFromListFunc) where T : class
		{
			object obj = null;
			T t = default(T);
			lock (this.lockSafeGetPropertyFromList)
			{
				if (this.IsCachedObject && this.CachedListProperties.TryGetValue(propertyName, out obj))
				{
					ULS.SendTraceTag(18428830U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SPTenant.SafeGetPropertyFromList - SiteSubscriptionId [{0}], ListName [{1}], PropertyName [{2}], TenantStore.IsCachedObject [{3}] - Cache hit!", new object[] { this.m_siteSubscriptionId, listName, propertyName, this.IsCachedObject }));
					t = (T)((object)obj);
					return t;
				}
				ULS.SendTraceTag(18428831U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SPTenant.SafeGetPropertyFromList - SiteSubscriptionId [{0}], ListName [{1}], PropertyName [{2}], TenantStore.IsCachedObject [{3}] - " + (this.IsCachedObject ? "Cache miss!" : "Codepath not using SPTenant ListProperties cache, but should consider using it"), new object[] { this.m_siteSubscriptionId, listName, propertyName, this.IsCachedObject }));
				using (new SPMonitoredScope("SPTenantStore.SafeGetPropertyFromList - Cache miss|Cache not in use", TraceSeverity.Medium, new ISPScopedPerformanceMonitor[0]))
				{
					SPList splist = null;
					if (this.IsCachedObject)
					{
						using (SPTenantStore sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(this.SiteSubscriptionId, false))
						{
							splist = sptenantStore.TryGetList(listName);
							goto IL_014B;
						}
					}
					splist = this.TryGetList(listName);
					try
					{
						IL_014B:
						t = getPropertyFromListFunc(splist);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(18428832U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "SPTenant.SafeGetPropertyFromList - SiteSubscriptionId [{0}], ListName [{1}], PropertyName [{2}, TenantStore.IsCachedObject [{3}] - Exception thrown during getPropertyFromListFunc delegate! Details: {4}", new object[]
						{
							this.m_siteSubscriptionId,
							listName,
							propertyName,
							this.IsCachedObject,
							ex.ToString()
						}));
					}
					if (this.IsCachedObject)
					{
						if (!EqualityComparer<T>.Default.Equals(t, default(T)))
						{
							this.CachedListProperties[propertyName] = t;
						}
						else
						{
							ULS.SendTraceTag(18428833U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "SPTenant.SafeGetPropertyFromList - SiteSubscriptionId [{0}], ListName [{1}], PropertyName [{2}], TenantStore.IsCachedObject [{3}] - evaluated as Null. Hence not caching!", new object[] { this.m_siteSubscriptionId, listName, propertyName, this.IsCachedObject }));
						}
					}
				}
			}
			return t;
		}

		// Token: 0x0600ED02 RID: 60674 RVA: 0x005CD5B0 File Offset: 0x005CB7B0
		public SPList TryGetList(string listName)
		{
			if (string.IsNullOrEmpty(listName))
			{
				throw new ArgumentNullException("listName");
			}
			SPList splist = null;
			try
			{
				SPListCollection lists = this.FundamentalSite.RootWeb.Lists;
				splist = lists.TryGetList(listName);
			}
			catch (NullReferenceException)
			{
				this.RefreshFundamentalSite(true);
				SPListCollection lists2 = this.FundamentalSite.RootWeb.Lists;
				splist = lists2.TryGetList(listName);
			}
			finally
			{
				string text = string.Format(CultureInfo.InvariantCulture, "SPTenantStore::TryGetList, SiteSubscriptionId [{0}], ListName [{1}], IsNull [{2}], StackTrace [{3}].", new object[]
				{
					this.m_siteSubscriptionId.ToString(),
					listName,
					(splist == null).ToString(),
					SPTenantStore.GetStackTrace()
				});
				ULS.SendTraceTag(18190742U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
			}
			return splist;
		}

		// Token: 0x0600ED03 RID: 60675 RVA: 0x005CD690 File Offset: 0x005CB890
		public SPList AddGenericList(string listName, string listDescription)
		{
			SPList splist = this.TryGetList(listName);
			if (splist != null)
			{
				return splist;
			}
			Guid guid = this.FundamentalSite.RootWeb.Lists.Add(listName, listDescription, SPListTemplateType.GenericList);
			SPListCollection lists = this.FundamentalSite.RootWeb.Lists;
			SPList list = lists.GetList(guid, false);
			string text = string.Format(CultureInfo.InvariantCulture, "SPTenantStore::AddGenericList, SiteSubscriptionId [{0}], ListName [{1}], IsNull [{2}], StackTrace [{3}].", new object[]
			{
				this.m_siteSubscriptionId.ToString(),
				listName,
				(list == null).ToString(),
				SPTenantStore.GetStackTrace()
			});
			ULS.SendTraceTag(18190743U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
			return list;
		}

		// Token: 0x0600ED04 RID: 60676 RVA: 0x005CD744 File Offset: 0x005CB944
		internal SPList EnsureList(string listName, string listDescription, SPTenantStore.FieldMetaInfo[] fields)
		{
			SPList splist = this.AddGenericList(listName, listDescription);
			bool flag = false;
			foreach (SPTenantStore.FieldMetaInfo fieldMetaInfo in fields)
			{
				if (!splist.Fields.ContainsField(fieldMetaInfo.Name))
				{
					splist.Fields.Add(fieldMetaInfo.Name, fieldMetaInfo.Type, fieldMetaInfo.IsRequired);
					flag = true;
				}
			}
			if (flag)
			{
				splist.Update();
			}
			string text = string.Format(CultureInfo.InvariantCulture, "SPTenantStore::EnsureList, SiteSubscriptionId [{0}], ListName [{1}], Changed [{2}], StackTrace [{3}].", new object[]
			{
				this.m_siteSubscriptionId.ToString(),
				listName,
				flag.ToString(),
				SPTenantStore.GetStackTrace()
			});
			ULS.SendTraceTag(18190744U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
			return splist;
		}

		// Token: 0x0600ED05 RID: 60677 RVA: 0x005CD80F File Offset: 0x005CBA0F
		public SPWorkItemCollection CreateWorkItemCollection(Guid workItemTypeId)
		{
			return new SPWorkItemCollection(this.FundamentalSite, workItemTypeId);
		}

		// Token: 0x0600ED06 RID: 60678 RVA: 0x005CD81D File Offset: 0x005CBA1D
		public void GetWorkItems(SPWorkItemCollection workItems, out uint pdwColCount, out uint pdwRowCount, out object pvarWorkItems)
		{
			this.FundamentalSite.GetWorkItems(workItems, out pdwColCount, out pdwRowCount, out pvarWorkItems);
		}

		// Token: 0x0600ED07 RID: 60679 RVA: 0x005CD830 File Offset: 0x005CBA30
		public Guid AddWorkItem(Guid workItemId, DateTime schdDateTime, Guid gWorkItemType, Guid gWorkItemSubType, byte[] rgbBinaryPayload, string strTextPayload, Guid gProcessingId, bool useExponentialRetryBackOff)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "SPTenantStore: AddWorkItem: workItemId='{0}', schdDateTime='{1}', gWorkItemType='{2}', gWorkItemSubType='{3}', strTextPayload='{4}', gProcessingId='{5}', useExponentialRetryBackOff='{6}'", new object[]
			{
				workItemId.ToString(),
				schdDateTime.ToString(),
				gWorkItemType.ToString(),
				gWorkItemSubType.ToString(),
				strTextPayload,
				gProcessingId.ToString(),
				useExponentialRetryBackOff.ToString()
			});
			ULS.SendTraceTag(4745421U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text, new object[] { "Tenant", this.SiteSubscriptionId });
			return this.FundamentalSite.AddWorkItem(workItemId, schdDateTime, gWorkItemType, gWorkItemSubType, this.m_fundamentalSite.RootWeb.ID, this.m_fundamentalSite.ID, -1, false, this.CompanyId, Guid.Empty, -1, rgbBinaryPayload, strTextPayload, gProcessingId, useExponentialRetryBackOff);
		}

		// Token: 0x0600ED08 RID: 60680 RVA: 0x005CD928 File Offset: 0x005CBB28
		public static Dictionary<Guid, Dictionary<string, string>> CrawlTenantMetadataInDatabase(SPContentDatabase contentDB, string[] propertiesToCrawl)
		{
			if (contentDB == null)
			{
				throw new ArgumentNullException("contentDB");
			}
			if (propertiesToCrawl == null || propertiesToCrawl.Length <= 0)
			{
				throw new ArgumentNullException("propertiesToCrawl");
			}
			Dictionary<Guid, Dictionary<string, string>> dictionary = new Dictionary<Guid, Dictionary<string, string>>();
			string propertyNameFromTypeId = SPTenantStore.GetPropertyNameFromTypeId(SPSiteSubscriptionSettingsObjectType.AdminProperties);
			string propertyNameFromTypeId2 = SPTenantStore.GetPropertyNameFromTypeId(SPSiteSubscriptionSettingsObjectType.Properties);
			int num = 0;
			SPSiteQuery spsiteQuery = new SPSiteQuery(contentDB);
			spsiteQuery.TemplateId = new int?(10043);
			ULS.SendTraceTag(4813789U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CrawlTenantMetadataInDatabase: Executing Crawl Query with PathFilter '{0}' on ContentDB '{1}'.", new object[] { spsiteQuery.PathFilter, contentDB.Name });
			SPSiteInfoCollection spsiteInfoCollection = spsiteQuery.Execute();
			if (spsiteInfoCollection == null)
			{
				return dictionary;
			}
			foreach (SPSiteInfo spsiteInfo in spsiteInfoCollection)
			{
				num++;
				if (spsiteInfo != null)
				{
					Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
					Guid siteSubscriptionId = spsiteInfo.SiteSubscriptionId;
					Guid siteId = spsiteInfo.SiteId;
					try
					{
						using (SPSite spsite = SPTenantStore.LoadSPSiteById(spsiteInfo.SiteId))
						{
							if (!spsite.HostName.StartsWith("fundamental_donotdelete", StringComparison.OrdinalIgnoreCase))
							{
								continue;
							}
							string text = string.Empty;
							Dictionary<string, object> dictionary3 = null;
							Dictionary<string, object> dictionary4 = null;
							foreach (string text2 in propertiesToCrawl)
							{
								text = string.Empty;
								try
								{
									if (spsite.RootWeb.AllProperties.ContainsKey(text2))
									{
										text = spsite.RootWeb.GetProperty(text2).ToString();
										dictionary2.Add(text2, text);
									}
									else
									{
										bool flag = false;
										if (spsite.RootWeb.AllProperties.ContainsKey(propertyNameFromTypeId))
										{
											text = (string)spsite.RootWeb.GetProperty(propertyNameFromTypeId);
											if (dictionary3 == null)
											{
												dictionary3 = SPSiteSubscriptionPropertyCollection.PropertiesFromXml(text);
											}
											if (dictionary3.ContainsKey(text2))
											{
												text = dictionary3[text2].ToString();
												dictionary2.Add(text2, text);
												flag = true;
											}
										}
										if (!flag && spsite.RootWeb.AllProperties.ContainsKey(propertyNameFromTypeId2))
										{
											text = (string)spsite.RootWeb.GetProperty(propertyNameFromTypeId2);
											if (dictionary4 == null)
											{
												dictionary4 = SPSiteSubscriptionPropertyCollection.PropertiesFromXml(text);
											}
											if (dictionary4.ContainsKey(text2))
											{
												text = dictionary4[text2].ToString();
												dictionary2.Add(text2, text);
											}
										}
									}
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(4813790U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CrawlTenantMetadataInDatabase: unknown exception while getting property '{0}': not returing current value '{1}' during the crawl... Exception: '{2}'", new object[]
									{
										text2,
										text,
										ex.ToString()
									});
								}
							}
						}
						dictionary.Add(siteSubscriptionId, dictionary2);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(4813791U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "CrawlTenantMetadataInDatabase: unknown exception while processing site with SiteId '{0}' and SiteSubscriptionId '{1}' during the crawl; not returning any properties... Exception: '{2}'", new object[]
						{
							siteId.ToString(),
							siteSubscriptionId.ToString(),
							ex2.ToString()
						});
					}
				}
			}
			ULS.SendTraceTag(4813792U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "CrawlTenantMetadataInDatabase: Processed '{0}' results and returing '{1}' property-sets for ContentDB '{2}'.", new object[]
			{
				num,
				dictionary.Keys.Count,
				contentDB.Name
			});
			return dictionary;
		}

		// Token: 0x040094B9 RID: 38073
		public const string PropertyName_AdOU = "AdOU";

		// Token: 0x040094BA RID: 38074
		public const string PropertyName_DisplayName = "DisplayName";

		// Token: 0x040094BB RID: 38075
		public const string PropertyName_SubscriptionName = "SubscriptionName";

		// Token: 0x040094BC RID: 38076
		public const string PropertyName_DsFqdn = "DsFqdn";

		// Token: 0x040094BD RID: 38077
		public const string PropertyName_VerifiedDomainName = "VerifiedDomainName";

		// Token: 0x040094BE RID: 38078
		public const string PropertyName_ReleaseTrack = "ReleaseTrack";

		// Token: 0x040094BF RID: 38079
		internal const string PropertyName_AllFeaturePacks = "AllFeaturePacks_47EF919C-588D-4cfc-A552-762F746A5127";

		// Token: 0x040094C0 RID: 38080
		public const string PropertyName_AutoQuota = "AutoQuotaEnabled";

		// Token: 0x040094C1 RID: 38081
		internal const string PropertyName_LastSubscriptionQuotaNotification = "LastSubscriptionQuotaNotification";

		// Token: 0x040094C2 RID: 38082
		internal const string PropertyName_SubscriptionLockedDueToOverUsage = "SubscriptionLockedDueToOverUsage";

		// Token: 0x040094C3 RID: 38083
		internal const string PropertyName_IsNewTenant = "IsNewTenant";

		// Token: 0x040094C4 RID: 38084
		private static readonly Guid EnableCachedIsNewTenantKillSwitchGuid = new Guid("d171ca8e-7cf3-4bd7-83b9-c3acf3212de9");

		// Token: 0x040094C5 RID: 38085
		private static readonly string EnableCachedIsNewTenantKillSwitchLastModifiedDate = "04/20/2016";

		// Token: 0x040094C6 RID: 38086
		private static readonly string EnableCachedIsNewTenantKillSwitchLabel = "SPTenantStore_EnableCachedIsNewTenantKillSwitch";

		// Token: 0x040094C7 RID: 38087
		private static readonly Guid EnableSPWebUnsafeUpdatesKillSwitchGuid = new Guid("1c9ddbe2-9fb8-4be0-9bd4-9076b1855f7a");

		// Token: 0x040094C8 RID: 38088
		private static readonly string EnableSPWebUnsafeUpdatesKillSwitchLastModifiedDate = "06/02/2016";

		// Token: 0x040094C9 RID: 38089
		private static readonly string EnableSPWebUnsafeUpdatesKillSwitchLabel = "SPTenantStore_EnableSPWebUnsafeUpdates";

		// Token: 0x040094CA RID: 38090
		private static readonly Guid UseTenantStoreDiskCacheKillSwitch = new Guid("90490afc-14c9-437e-ab29-579da149189c");

		// Token: 0x040094CB RID: 38091
		private static readonly string UseTenantStoreDiskCacheKillSwitchLastModifiedDate = "02/08/2016";

		// Token: 0x040094CC RID: 38092
		private static readonly string UseTenantStoreDiskCacheKillSwitchLabel = "SPTenantStore_UseTenantStoreDiskCacheKillSwitch";

		// Token: 0x040094CD RID: 38093
		private static readonly Guid RestrictDiskCacheRefreshToCachedTenantDBsKillSwitch = new Guid("535a0a89-67dd-4c6f-abca-4d3cb58d340f");

		// Token: 0x040094CE RID: 38094
		private static readonly string RestrictDiskCacheRefreshToCachedTenantDBsKillSwitchLastModifiedDate = "11/11/2016";

		// Token: 0x040094CF RID: 38095
		private static readonly string RestrictDiskCacheRefreshToCachedTenantDBsKillSwitchLabel = "SPTenantStore_RestrictDiskCacheRefreshToCachedTenantDBsKillSwitch";

		// Token: 0x040094D0 RID: 38096
		private static readonly Guid GranularLockTenantStoreCacheKillSwitch = new Guid("2de7ecdd-5e6c-4e07-84e8-154f831b28bc");

		// Token: 0x040094D1 RID: 38097
		private static readonly string GranularLockTenantStoreCacheKillSwitchLastModified = "4/7/2017";

		// Token: 0x040094D2 RID: 38098
		private static readonly string GranularLockTenantStoreCacheKillSwitchLabel = "SPTenantStore_GranularLockTenantStoreCacheKillSwitch";

		// Token: 0x040094D3 RID: 38099
		private static readonly Guid DefaultLoadTenantStoreWithCacheKillSwitch = new Guid("36826dc2-81ce-4972-a3f7-abe81bdde517");

		// Token: 0x040094D4 RID: 38100
		private static readonly string DefaultLoadTenantStoreWithCacheKillSwitchLastModified = "5/20/2017";

		// Token: 0x040094D5 RID: 38101
		private static readonly string DefaultLoadTenantStoreWithCacheKillSwitchLabel = "SPTenantStore_DefaultLoadTenantStoreWithCacheKillSwitch";

		// Token: 0x040094D6 RID: 38102
		private Guid m_companyId;

		// Token: 0x040094D7 RID: 38103
		private Guid m_siteSubscriptionId;

		// Token: 0x040094D8 RID: 38104
		private Guid m_siteId;

		// Token: 0x040094D9 RID: 38105
		private Guid m_databaseId;

		// Token: 0x040094DA RID: 38106
		private SPSite m_fundamentalSite;

		// Token: 0x040094DB RID: 38107
		private bool m_propertiesFresh;

		// Token: 0x040094DC RID: 38108
		private Hashtable m_fundamentalSitePropertyBag;

		// Token: 0x040094DD RID: 38109
		private Dictionary<string, object> m_CachedListProperties = new Dictionary<string, object>();

		// Token: 0x040094DE RID: 38110
		private static int flightCacheTTLInSeconds = 900;

		// Token: 0x040094DF RID: 38111
		private static SPVolatileCache<string, SPTenantStore.FlightEntry> cacheFlight = new SPVolatileCache<string, SPTenantStore.FlightEntry>();

		// Token: 0x040094E0 RID: 38112
		internal static int propertyCacheTTLInMin = 15;

		// Token: 0x040094E1 RID: 38113
		internal static int propertyCacheBackoffInMin = 1;

		// Token: 0x040094E2 RID: 38114
		internal static int MaxLatencyBeforeBackoffInSec = 5;

		// Token: 0x040094E3 RID: 38115
		internal static int propertyCacheFlushTTLInMin = 480;

		// Token: 0x040094E4 RID: 38116
		internal static int propertyCacheMaxTTLInMin = 20160;

		// Token: 0x040094E5 RID: 38117
		internal static int propertyCacheMinTTLInMin = 1;

		// Token: 0x040094E6 RID: 38118
		internal static int MaxDatabasesForFullRefresh = 100;

		// Token: 0x040094E7 RID: 38119
		private static SPVolatileCache<Guid, SPTenantStore.TenantStoreCacheEntry> cacheTenantStore = new SPVolatileCache<Guid, SPTenantStore.TenantStoreCacheEntry>("Tenant Store Cache");

		// Token: 0x040094E8 RID: 38120
		private static string s_currentProcessName = string.Empty;

		// Token: 0x040094E9 RID: 38121
		private static string s_currentMachineName = string.Empty;

		// Token: 0x040094EA RID: 38122
		private static SPTenantStore.TenantStoreDiskCache cacheTenantStoreOnDisk = null;

		// Token: 0x040094EB RID: 38123
		private static object lockTenantStoreCacheFlight = new object();

		// Token: 0x040094EC RID: 38124
		private static DateTime whenCheckedTenantStoreCacheFlight = DateTime.MinValue;

		// Token: 0x040094ED RID: 38125
		private static bool shouldUseTenantStoreCache = false;

		// Token: 0x040094EE RID: 38126
		private static object lockTenantStoreCache = new object();

		// Token: 0x040094EF RID: 38127
		private bool m_IsCachedObject;

		// Token: 0x040094F0 RID: 38128
		private object m_lockTenantStoreRefresh = new object();

		// Token: 0x040094F1 RID: 38129
		private object lockSafeGetPropertyFromList = new object();

		// Token: 0x020016BC RID: 5820
		internal static class SpoCommonHelper
		{
			// Token: 0x0600ED0A RID: 60682 RVA: 0x005CDE54 File Offset: 0x005CC054
			internal static void ValidateGuidAgainstEmpty(string message, Guid guid)
			{
				if (guid == Guid.Empty)
				{
					throw new ArgumentNullException(message);
				}
			}
		}

		// Token: 0x020016BD RID: 5821
		internal static class SPODiagnosticsCategoryNames
		{
			// Token: 0x040094F2 RID: 38130
			internal static string TenantOM = "Tenant OM";
		}

		// Token: 0x020016BE RID: 5822
		internal static class SPODiagnosticsService
		{
			// Token: 0x0600ED0C RID: 60684 RVA: 0x005CDE78 File Offset: 0x005CC078
			internal static ULSTraceLevel TraceSeverityToULSTraceLevel(TraceSeverity severity)
			{
				if (severity <= TraceSeverity.Monitorable)
				{
					if (severity == TraceSeverity.None)
					{
						return ULSTraceLevel.Verbose;
					}
					if (severity == TraceSeverity.Unexpected)
					{
						return ULSTraceLevel.Unexpected;
					}
					if (severity == TraceSeverity.Monitorable)
					{
						return ULSTraceLevel.Monitorable;
					}
				}
				else if (severity <= TraceSeverity.Medium)
				{
					if (severity == TraceSeverity.High)
					{
						return ULSTraceLevel.High;
					}
					if (severity == TraceSeverity.Medium)
					{
						return ULSTraceLevel.Medium;
					}
				}
				else
				{
					if (severity == TraceSeverity.Verbose)
					{
						return ULSTraceLevel.Verbose;
					}
					if (severity == TraceSeverity.VerboseEx)
					{
						return ULSTraceLevel.VerboseEx;
					}
				}
				return ULSTraceLevel.Medium;
			}

			// Token: 0x0600ED0D RID: 60685 RVA: 0x005CDED8 File Offset: 0x005CC0D8
			internal static ULSTraceLevel EventSeverityToULSTraceLevel(EventSeverity severity)
			{
				if (severity <= EventSeverity.Error)
				{
					if (severity <= EventSeverity.ErrorServiceUnavailable)
					{
						if (severity == EventSeverity.None)
						{
							return ULSTraceLevel.Verbose;
						}
						if (severity == EventSeverity.ErrorServiceUnavailable)
						{
							return ULSTraceLevel.Monitorable;
						}
					}
					else
					{
						if (severity == EventSeverity.ErrorSecurityBreach)
						{
							return ULSTraceLevel.Monitorable;
						}
						if (severity == EventSeverity.ErrorCritical)
						{
							return ULSTraceLevel.Monitorable;
						}
						if (severity == EventSeverity.Error)
						{
							return ULSTraceLevel.High;
						}
					}
				}
				else if (severity <= EventSeverity.SuccessAudit)
				{
					if (severity == EventSeverity.Warning)
					{
						return ULSTraceLevel.Medium;
					}
					if (severity == EventSeverity.FailureAudit)
					{
						return ULSTraceLevel.Medium;
					}
					if (severity == EventSeverity.SuccessAudit)
					{
						return ULSTraceLevel.Medium;
					}
				}
				else
				{
					if (severity == EventSeverity.Information)
					{
						return ULSTraceLevel.Medium;
					}
					if (severity == EventSeverity.Success)
					{
						return ULSTraceLevel.Verbose;
					}
					if (severity == EventSeverity.Verbose)
					{
						return ULSTraceLevel.Verbose;
					}
				}
				return ULSTraceLevel.Medium;
			}

			// Token: 0x0600ED0E RID: 60686 RVA: 0x005CDF57 File Offset: 0x005CC157
			internal static void WriteTraceTag(uint tag, string category, TraceSeverity severity, string message, params object[] values)
			{
				ULS.SendTraceTag(tag, ULSCat.msoulscat_WSS_General, SPTenantStore.SPODiagnosticsService.TraceSeverityToULSTraceLevel(severity), message, values);
			}

			// Token: 0x0600ED0F RID: 60687 RVA: 0x005CDF6D File Offset: 0x005CC16D
			internal static void WriteEventTag(uint tag, string category, EventSeverity severity, string message, params object[] values)
			{
				ULS.SendTraceTag(tag, ULSCat.msoulscat_WSS_General, SPTenantStore.SPODiagnosticsService.EventSeverityToULSTraceLevel(severity), message, values);
			}
		}

		// Token: 0x020016BF RID: 5823
		internal class FieldMetaInfo
		{
			// Token: 0x17004885 RID: 18565
			// (get) Token: 0x0600ED10 RID: 60688 RVA: 0x005CDF83 File Offset: 0x005CC183
			// (set) Token: 0x0600ED11 RID: 60689 RVA: 0x005CDF8B File Offset: 0x005CC18B
			internal string Name { get; set; }

			// Token: 0x17004886 RID: 18566
			// (get) Token: 0x0600ED12 RID: 60690 RVA: 0x005CDF94 File Offset: 0x005CC194
			// (set) Token: 0x0600ED13 RID: 60691 RVA: 0x005CDF9C File Offset: 0x005CC19C
			internal SPFieldType Type { get; set; }

			// Token: 0x17004887 RID: 18567
			// (get) Token: 0x0600ED14 RID: 60692 RVA: 0x005CDFA5 File Offset: 0x005CC1A5
			// (set) Token: 0x0600ED15 RID: 60693 RVA: 0x005CDFAD File Offset: 0x005CC1AD
			internal bool IsRequired { get; set; }
		}

		// Token: 0x020016C0 RID: 5824
		private class FlightEntry
		{
			// Token: 0x17004888 RID: 18568
			// (get) Token: 0x0600ED17 RID: 60695 RVA: 0x005CDFBE File Offset: 0x005CC1BE
			// (set) Token: 0x0600ED18 RID: 60696 RVA: 0x005CDFC6 File Offset: 0x005CC1C6
			public DateTime TimeStamp { get; set; }

			// Token: 0x17004889 RID: 18569
			// (get) Token: 0x0600ED19 RID: 60697 RVA: 0x005CDFCF File Offset: 0x005CC1CF
			// (set) Token: 0x0600ED1A RID: 60698 RVA: 0x005CDFD7 File Offset: 0x005CC1D7
			public bool FlightValue { get; set; }

			// Token: 0x0600ED1B RID: 60699 RVA: 0x005CDFE0 File Offset: 0x005CC1E0
			public FlightEntry(bool flightValue)
			{
				this.TimeStamp = DateTime.UtcNow;
				this.FlightValue = flightValue;
			}
		}

		// Token: 0x020016C1 RID: 5825
		internal class TenantStoreCacheEntry
		{
			// Token: 0x1700488A RID: 18570
			// (get) Token: 0x0600ED1C RID: 60700 RVA: 0x005CDFFA File Offset: 0x005CC1FA
			// (set) Token: 0x0600ED1D RID: 60701 RVA: 0x005CE002 File Offset: 0x005CC202
			public DateTime TimeStamp { get; set; }

			// Token: 0x1700488B RID: 18571
			// (get) Token: 0x0600ED1E RID: 60702 RVA: 0x005CE00B File Offset: 0x005CC20B
			// (set) Token: 0x0600ED1F RID: 60703 RVA: 0x005CE013 File Offset: 0x005CC213
			public SPTenantStore TenantStore { get; set; }

			// Token: 0x0600ED20 RID: 60704 RVA: 0x005CE01C File Offset: 0x005CC21C
			public TenantStoreCacheEntry(SPTenantStore tenantStore)
			{
				this.TimeStamp = DateTime.UtcNow;
				this.TenantStore = tenantStore;
			}
		}

		// Token: 0x020016C2 RID: 5826
		[DataContract]
		public class TenantStoreDiskCacheEntry
		{
			// Token: 0x1700488C RID: 18572
			// (get) Token: 0x0600ED21 RID: 60705 RVA: 0x005CE036 File Offset: 0x005CC236
			// (set) Token: 0x0600ED22 RID: 60706 RVA: 0x005CE03E File Offset: 0x005CC23E
			[DataMember]
			public DateTime TimeStamp { get; set; }

			// Token: 0x1700488D RID: 18573
			// (get) Token: 0x0600ED23 RID: 60707 RVA: 0x005CE047 File Offset: 0x005CC247
			// (set) Token: 0x0600ED24 RID: 60708 RVA: 0x005CE04F File Offset: 0x005CC24F
			[DataMember]
			public Guid CompanyId { get; set; }

			// Token: 0x1700488E RID: 18574
			// (get) Token: 0x0600ED25 RID: 60709 RVA: 0x005CE058 File Offset: 0x005CC258
			// (set) Token: 0x0600ED26 RID: 60710 RVA: 0x005CE060 File Offset: 0x005CC260
			[DataMember]
			public Guid SiteSubscriptionId { get; set; }

			// Token: 0x1700488F RID: 18575
			// (get) Token: 0x0600ED27 RID: 60711 RVA: 0x005CE069 File Offset: 0x005CC269
			// (set) Token: 0x0600ED28 RID: 60712 RVA: 0x005CE071 File Offset: 0x005CC271
			[DataMember]
			public Guid SiteId { get; set; }

			// Token: 0x17004890 RID: 18576
			// (get) Token: 0x0600ED29 RID: 60713 RVA: 0x005CE07A File Offset: 0x005CC27A
			// (set) Token: 0x0600ED2A RID: 60714 RVA: 0x005CE082 File Offset: 0x005CC282
			[DataMember]
			public Guid DatabaseId { get; set; }

			// Token: 0x17004891 RID: 18577
			// (get) Token: 0x0600ED2B RID: 60715 RVA: 0x005CE08B File Offset: 0x005CC28B
			// (set) Token: 0x0600ED2C RID: 60716 RVA: 0x005CE093 File Offset: 0x005CC293
			public Hashtable PropBag { get; set; }

			// Token: 0x17004892 RID: 18578
			// (get) Token: 0x0600ED2D RID: 60717 RVA: 0x005CE09C File Offset: 0x005CC29C
			// (set) Token: 0x0600ED2E RID: 60718 RVA: 0x005CE0A4 File Offset: 0x005CC2A4
			[DataMember]
			public Hashtable SerializablePropBag { get; set; }

			// Token: 0x0600ED2F RID: 60719 RVA: 0x005CE0AD File Offset: 0x005CC2AD
			public TenantStoreDiskCacheEntry(Hashtable propBag, Guid companyId, Guid siteSubscriptionId, Guid siteId, Guid databaseId)
			{
				this.TimeStamp = DateTime.UtcNow;
				this.CompanyId = companyId;
				this.SiteSubscriptionId = siteSubscriptionId;
				this.SiteId = siteId;
				this.DatabaseId = databaseId;
				this.PropBag = propBag;
			}

			// Token: 0x0600ED30 RID: 60720 RVA: 0x005CE0E8 File Offset: 0x005CC2E8
			public TenantStoreDiskCacheEntry()
			{
				this.TimeStamp = DateTime.UtcNow;
				this.CompanyId = Guid.Empty;
				this.SiteSubscriptionId = Guid.Empty;
				this.SiteId = Guid.Empty;
				this.DatabaseId = Guid.Empty;
				this.PropBag = new Hashtable();
			}

			// Token: 0x0600ED31 RID: 60721 RVA: 0x005CE140 File Offset: 0x005CC340
			internal void PreSerialize()
			{
				if (this.PropBag == null || this.PropBag.Keys == null || this.PropBag.Keys.Count <= 0 || this.PropBag.Values == null || this.PropBag.Values.Count <= 0)
				{
					throw new InvalidOperationException("PropBag is null during PreSerialize");
				}
				this.SerializablePropBag = new Hashtable();
				foreach (object obj in this.PropBag.Keys)
				{
					string text = (string)obj;
					string text2 = this.PropBag[text] as string;
					MetaInfoProperty metaInfoProperty = this.PropBag[text] as MetaInfoProperty;
					if (!string.IsNullOrEmpty(text2))
					{
						this.SerializablePropBag.Add(text, text2);
					}
					else if (metaInfoProperty != null)
					{
						text2 = (string)((metaInfoProperty.Value == null) ? string.Empty : metaInfoProperty.Value);
						this.SerializablePropBag.Add(text, text2);
					}
				}
			}

			// Token: 0x0600ED32 RID: 60722 RVA: 0x005CE260 File Offset: 0x005CC460
			internal void PostDeserialize()
			{
				if (this.SerializablePropBag == null || this.SerializablePropBag.Keys == null || this.SerializablePropBag.Keys.Count <= 0 || this.SerializablePropBag.Values == null || this.SerializablePropBag.Values.Count <= 0)
				{
					throw new InvalidOperationException("SerializablePropBag is null during PostDeserialize");
				}
				this.PropBag = new Hashtable();
				foreach (object obj in this.SerializablePropBag.Keys)
				{
					string text = (string)obj;
					string text2 = this.SerializablePropBag[text] as string;
					if (!string.IsNullOrEmpty(text2))
					{
						MetaInfoProperty metaInfoProperty = new MetaInfoProperty(text, text2);
						this.PropBag.Add(text, metaInfoProperty);
					}
				}
			}
		}

		// Token: 0x020016C3 RID: 5827
		internal class TenantStoreDiskCache : SPFileSystemSubCache<Guid, SPTenantStore.TenantStoreDiskCacheEntry>
		{
			// Token: 0x0600ED33 RID: 60723 RVA: 0x005CE348 File Offset: 0x005CC548
			internal void TryInvalidateCache()
			{
				this.TryInvalidateCache(false);
			}

			// Token: 0x0600ED34 RID: 60724 RVA: 0x005CE354 File Offset: 0x005CC554
			internal void TryInvalidateCache(bool initializeOnly)
			{
				try
				{
					base.InvalidateCache(initializeOnly);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20558049U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "TenantStoreDiskCache: TryInvalidateCache threw an exception (ignoring): [{0}]", new object[] { ex.ToString() });
				}
			}

			// Token: 0x0600ED35 RID: 60725 RVA: 0x005CE3A4 File Offset: 0x005CC5A4
			internal TenantStoreDiskCache()
			{
				using (SecurityContext.RevertToSelf())
				{
					base.Initialize(SPAdministrationServiceUtilities.ConfigurationDirectoryPath, 1000U);
					this.TryInvalidateCache(true);
					try
					{
						int num = 2;
						while (num > 0 && num >= 0)
						{
							string text = Path.Combine(SPAdministrationServiceUtilities.ConfigurationDirectoryPath, "TenantStoreDiskCache." + num.ToString());
							DirectoryInfo directoryInfo = new DirectoryInfo(text);
							if (directoryInfo.Exists)
							{
								foreach (DirectoryInfo directoryInfo2 in directoryInfo.GetDirectories())
								{
									ULS.SendTraceTag(19690782U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TenantStoreDiskCache: attempting to clean up previous cache sub directory {0}", new object[] { directoryInfo2.Name });
									directoryInfo2.Delete(true);
								}
								ULS.SendTraceTag(19690783U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TenantStoreDiskCache: attempting to clean up previous cache directory {0}", new object[] { directoryInfo.Name });
								directoryInfo.Delete();
							}
							else
							{
								ULS.SendTraceTag(19690784U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TenantStoreDiskCache: previous version of cache does not exist at directory {0}, skipping...", new object[] { text });
							}
							num--;
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(19690785U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TenantStoreDiskCache: ERROR cleaning up previous cache versions from disk: Ignoring... Exception: {0}", new object[] { ex.ToString() });
					}
				}
			}

			// Token: 0x17004893 RID: 18579
			// (get) Token: 0x0600ED36 RID: 60726 RVA: 0x005CE538 File Offset: 0x005CC738
			protected override string CacheDirectoryName
			{
				get
				{
					return "TenantStoreDiskCache." + 3.ToString();
				}
			}

			// Token: 0x0600ED37 RID: 60727 RVA: 0x005CE558 File Offset: 0x005CC758
			protected override SPTenantStore.TenantStoreDiskCacheEntry FetchValueFromFileSystemSubCache(Guid cacheKey)
			{
				SPTenantStore.TenantStoreDiskCacheEntry tenantStoreDiskCacheEntry = null;
				FileInfo cacheFileInfoFromSubCacheKey = this.GetCacheFileInfoFromSubCacheKey(cacheKey);
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						if (!cacheFileInfoFromSubCacheKey.Exists)
						{
							return null;
						}
						using (FileStream fileStream = SPServer.OpenFile(cacheFileInfoFromSubCacheKey, false))
						{
							if (fileStream == null)
							{
								return null;
							}
							using (XmlReader xmlReader = XmlReader.Create(fileStream))
							{
								tenantStoreDiskCacheEntry = SPTenantStore.TenantStoreDiskCache.TenantStoreDiskCacheEntrySerializer.ReadObject(xmlReader) as SPTenantStore.TenantStoreDiskCacheEntry;
							}
							tenantStoreDiskCacheEntry.PostDeserialize();
							ULS.SendTraceTag(19690786U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TenantStoreDiskCache:FetchValueFromFileSystemSubCache: CacheKey[{0}] - Read [{1}] bytes from file [{2}].", new object[]
							{
								cacheKey.ToString(),
								fileStream.Length,
								cacheFileInfoFromSubCacheKey.Name
							});
						}
					}
				}
				catch (UnauthorizedAccessException)
				{
					tenantStoreDiskCacheEntry = null;
				}
				catch (XmlException)
				{
					tenantStoreDiskCacheEntry = null;
				}
				catch (FileNotFoundException)
				{
					tenantStoreDiskCacheEntry = null;
				}
				catch (SerializationException)
				{
					tenantStoreDiskCacheEntry = null;
				}
				catch (DirectoryNotFoundException)
				{
					tenantStoreDiskCacheEntry = null;
				}
				catch (Exception)
				{
					tenantStoreDiskCacheEntry = null;
					throw;
				}
				return tenantStoreDiskCacheEntry;
			}

			// Token: 0x0600ED38 RID: 60728 RVA: 0x005CE6BC File Offset: 0x005CC8BC
			protected override void PutValueToFileSystemSubCache(Guid cacheKey, SPTenantStore.TenantStoreDiskCacheEntry dce)
			{
				string fullName = this.GetCacheFileInfoFromSubCacheKey(cacheKey).FullName;
				FileInfo fileInfo = new FileInfo(fullName + ".tmp");
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						using (FileStream fileStream = SPServer.OpenFile(fileInfo, true))
						{
							dce.PreSerialize();
							SPTenantStore.TenantStoreDiskCache.TenantStoreDiskCacheEntrySerializer.WriteObject(fileStream, dce);
							ULS.SendTraceTag(19690787U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "TenantStoreDiskCache:PutValueToFileSystemSubCache: CacheKey[{0}] - Wrote [{1}] bytes to file [{2}].", new object[]
							{
								cacheKey.ToString(),
								fileStream.Length,
								fileInfo.Name
							});
						}
						SPServer.CopyFile(fileInfo, fullName, true);
						SPServer.DeleteFileOrDirectory(new FileInfo(fullName + ".tmp"));
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(19690816U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "TenantStoreDiskCache: The entry with cacheKey {0} cannot be added to the file system site lookup cache.  The item will be placed in the cache on the next fetch. Exception: {1}", new object[]
					{
						cacheKey.ToString(),
						ex.ToString()
					});
				}
			}

			// Token: 0x0600ED39 RID: 60729 RVA: 0x005CE7F0 File Offset: 0x005CC9F0
			protected override bool RemoveFromFileSystemSubCache(Guid cacheKey)
			{
				FileInfo cacheFileInfoFromSubCacheKey = this.GetCacheFileInfoFromSubCacheKey(cacheKey);
				if (!SPFarm.CheckFlag(ServerDebugFlags.DisableRevertToSelfInvalidateFileSystemCache))
				{
					return SPSiteFileSystemCacheHelper.TryDeleteFile(cacheFileInfoFromSubCacheKey, 5);
				}
				bool exists = cacheFileInfoFromSubCacheKey.Exists;
				if (exists)
				{
					SPSiteFileSystemCacheHelper.DeleteFileWithRetry(cacheFileInfoFromSubCacheKey, 5);
				}
				return exists;
			}

			// Token: 0x0600ED3A RID: 60730 RVA: 0x005CE82C File Offset: 0x005CCA2C
			internal override FileInfo GetCacheFileInfoFromSubCacheKey(Guid cacheKey)
			{
				string cacheDirectory = base.CacheDirectory;
				new FileIOPermission(FileIOPermissionAccess.Read, cacheDirectory).Assert();
				string text = SPSiteFileSystemCacheHelper.GetValidFilenameFromSitePath(cacheKey.ToString());
				if (base.NumberOfSubFolders > 0U)
				{
					byte[] bytes = Encoding.ASCII.GetBytes(cacheKey.ToString());
					ulong hashCode = SPSiteFileSystemCacheHelper.GetHashCode(bytes);
					text = SPSiteFileSystemCacheHelper.GetSubFolderNameByIndex(hashCode % (ulong)base.NumberOfSubFolders) + "\\" + text;
				}
				return new FileInfo(Path.Combine(cacheDirectory, text + ".xml"));
			}

			// Token: 0x0600ED3B RID: 60731 RVA: 0x005CE8B8 File Offset: 0x005CCAB8
			internal SPTenantStore LoadFromFileSystemCache(Guid cacheKey, bool useTenantStoreCache, Guid companyId, Guid siteSubscriptionId, Guid siteID, string siteUrl, int freshnessDelayToleranceInMinutes)
			{
				ULS.SendTraceTag(19690817U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "LoadFromFileSystemCache: Try File System access cache for cacheKey [{0}], useTenantStoreCache [{1}], companyId [{2}], siteSubscriptionId [{3}], siteID [{4}], siteUrl [{5}].", new object[]
				{
					cacheKey,
					useTenantStoreCache,
					companyId,
					siteSubscriptionId,
					siteID,
					string.IsNullOrEmpty(siteUrl) ? "<empty>" : siteUrl
				});
				SPTenantStore.TenantStoreDiskCacheEntry tenantStoreDiskCacheEntry = this.FetchValueFromFileSystemSubCache(cacheKey);
				if (tenantStoreDiskCacheEntry != null && tenantStoreDiskCacheEntry.PropBag != null)
				{
					if (companyId != Guid.Empty && tenantStoreDiskCacheEntry.CompanyId != companyId && tenantStoreDiskCacheEntry.SiteSubscriptionId != companyId)
					{
						ULS.SendTraceTag(19690818U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "LoadFromFileSystemCache: Tenant Store Disk Cache stored companyId {0} is NOT equal to requested companyId {1} for cacheKey: {2}", new object[] { tenantStoreDiskCacheEntry.CompanyId, companyId, cacheKey });
						return null;
					}
					if (siteSubscriptionId != Guid.Empty && tenantStoreDiskCacheEntry.SiteSubscriptionId != siteSubscriptionId && tenantStoreDiskCacheEntry.CompanyId != siteSubscriptionId)
					{
						ULS.SendTraceTag(19690819U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "LoadFromFileSystemCache: Tenant Store Disk Cache stored siteSubscriptionId {0} is NOT equal to requested siteSubscriptionId {1} for cacheKey: {2}", new object[] { tenantStoreDiskCacheEntry.SiteSubscriptionId, siteSubscriptionId, cacheKey });
						return null;
					}
					if (siteID != Guid.Empty && tenantStoreDiskCacheEntry.SiteId != siteID)
					{
						ULS.SendTraceTag(19690820U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "LoadFromFileSystemCache: Tenant Store Disk Cache stored siteId {0} is NOT equal to requested siteID {1} for cacheKey: {2}", new object[] { tenantStoreDiskCacheEntry.SiteId, siteID, cacheKey });
						return null;
					}
					DateTime dateTime = DateTime.UtcNow.AddMinutes((double)(-(double)(SPTenantStore.propertyCacheFlushTTLInMin / 4)));
					try
					{
						if (tenantStoreDiskCacheEntry.TimeStamp < dateTime)
						{
							DateTime dateTime2 = dateTime;
							if (dateTime2 < dateTime)
							{
								this.RemoveFromFileSystemCache(cacheKey);
								ULS.SendTraceTag(24645897U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "LoadFromFileSystemCache: Tenant Store Disk Cache too old for: CompanyId [{0}], SiteSubscriptionId [{1}], SiteId [{2}], DatabaseId [{3}], TimeStamp [{4}]: Invalidating and loading from DB.", new object[]
								{
									tenantStoreDiskCacheEntry.CompanyId,
									tenantStoreDiskCacheEntry.SiteSubscriptionId,
									tenantStoreDiskCacheEntry.SiteId,
									tenantStoreDiskCacheEntry.DatabaseId,
									tenantStoreDiskCacheEntry.TimeStamp.ToString()
								});
								return null;
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(23372033U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "LoadFromFileSystemCache: Tenant Store could not be validated for: CompanyId [{0}], SiteSubscriptionId [{1}], SiteId [{2}], DatabaseId [{3}]: Exception: [{4}].", new object[]
						{
							tenantStoreDiskCacheEntry.CompanyId,
							tenantStoreDiskCacheEntry.SiteSubscriptionId,
							tenantStoreDiskCacheEntry.SiteId,
							tenantStoreDiskCacheEntry.DatabaseId,
							ex.ToString()
						});
						return null;
					}
					try
					{
						SPTenantStore sptenantStore = new SPTenantStore(tenantStoreDiskCacheEntry.PropBag, tenantStoreDiskCacheEntry.CompanyId, tenantStoreDiskCacheEntry.SiteSubscriptionId, tenantStoreDiskCacheEntry.SiteId, tenantStoreDiskCacheEntry.DatabaseId, useTenantStoreCache);
						ULS.SendTraceTag(19690822U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "LoadFromFileSystemCache: Tenant Store Cache loaded from file system with data for cacheKey: {0}", new object[] { cacheKey });
						return sptenantStore;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(19690823U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "LoadFromFileSystemCache: Tenant Store Cache could not be loaded from file system with data for cacheKey: {0}, Exception: {1}. Reverting to DB access.", new object[]
						{
							cacheKey,
							ex2.ToString()
						});
					}
				}
				return null;
			}

			// Token: 0x0600ED3C RID: 60732 RVA: 0x005CEC68 File Offset: 0x005CCE68
			internal void WriteToFileSystemCache(Guid cacheKey, Hashtable fundamentalPropertyBag, Guid companyId, Guid siteSubscriptionId, Guid siteId, Guid databaseId)
			{
				if (fundamentalPropertyBag == null || fundamentalPropertyBag.Keys == null || fundamentalPropertyBag.Keys.Count <= 0 || fundamentalPropertyBag.Values == null || fundamentalPropertyBag.Values.Count <= 0)
				{
					throw new ArgumentNullException("fundamentalPropertyBag");
				}
				if (cacheKey == Guid.Empty)
				{
					throw new ArgumentNullException("cacheKey");
				}
				DateTime dateTime = DateTime.UtcNow;
				SPTenantStore.TenantStoreDiskCacheEntry tenantStoreDiskCacheEntry = new SPTenantStore.TenantStoreDiskCacheEntry(fundamentalPropertyBag, companyId, siteSubscriptionId, siteId, databaseId);
				this.PutValueToFileSystemSubCache(cacheKey, tenantStoreDiskCacheEntry);
				ULS.SendTraceTag(19690824U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WriteToFileSystemCache: inserted propBag into FileSystem Cache for cacheKey [{0}].", new object[] { cacheKey });
				SPTenantStore.BackoffTenantStoreCacheIfNecessary(dateTime, "WriteToFileSystemCache - Core");
				dateTime = DateTime.UtcNow;
				string text = Path.Combine(base.CacheDirectory, "DatabaseList.ini");
				string text2 = text + Guid.NewGuid().ToString() + ".tmp";
				List<string> list = new List<string>();
				string[] array = null;
				using (SecurityContext.RevertToSelf())
				{
					try
					{
						array = File.ReadAllLines(text);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(20739937U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "WriteToFileSystemCache: Could not load existing databaseList on disk, ignoring and assuming first run. Exception: [{0}]", new object[] { ex });
						array = null;
					}
					if (array == null || array.Length <= 0)
					{
						ULS.SendTraceTag(20739938U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "WriteToFileSystemCache: No data stored in databaseList on disk - looks like RefreshFromAllContentDatabases has not executed yet");
						return;
					}
					foreach (string text3 in array)
					{
						list.Add(text3);
					}
					try
					{
						if (!list.Contains(databaseId.ToString()))
						{
							list.Add(databaseId.ToString());
							File.WriteAllLines(text2, list.ToArray());
							SPServer.CopyFile(new FileInfo(text2), text, true);
							SPServer.DeleteFileOrDirectory(new FileInfo(text2));
							ULS.SendTraceTag(20739939U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WriteToFileSystemCache: Added ContentDBId [{0}] to databaseList on disk", new object[] { databaseId });
						}
						else
						{
							ULS.SendTraceTag(20739968U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "WriteToFileSystemCache: ContentDBId [{0}] already in databaseList on disk", new object[] { databaseId });
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(20739969U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "WriteToFileSystemCache: Bad data stored in databaseList on disk, emptying that data and ignoring Exception: [{0}]", new object[] { ex2 });
						throw;
					}
				}
				SPTenantStore.BackoffTenantStoreCacheIfNecessary(dateTime, "WriteToFileSystemCache - DatabaseList");
			}

			// Token: 0x0600ED3D RID: 60733 RVA: 0x005CEF1C File Offset: 0x005CD11C
			internal void RemoveFromFileSystemCache(Guid cacheKey)
			{
				this.RemoveFromFileSystemSubCache(cacheKey);
			}

			// Token: 0x0600ED3E RID: 60734 RVA: 0x005CEF28 File Offset: 0x005CD128
			internal DateTime GetLastRefreshTime(Guid dbId, bool notFoundIsMin)
			{
				if (dbId == Guid.Empty)
				{
					throw new ArgumentException("dbId");
				}
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						DateTime dateTime = DateTime.UtcNow.AddMinutes((double)(-(double)SPTenantStore.propertyCacheTTLInMin));
						string text = dbId.ToString() + ".cache.ini";
						FileInfo fileInfo = new FileInfo(Path.Combine(base.CacheDirectory, text));
						if (fileInfo.Exists)
						{
							using (FileStream fileStream = fileInfo.Open(FileMode.Open, FileAccess.Read, FileShare.Read))
							{
								using (StreamReader streamReader = new StreamReader(fileStream))
								{
									string text2 = streamReader.ReadLine();
									if (text2 != null)
									{
										try
										{
											dateTime = DateTime.Parse(text2, DateTimeFormatInfo.InvariantInfo);
										}
										catch (FormatException)
										{
											ULS.SendTraceTag(19963986U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Corrupt TenantStoreDiskCache configuration file [{0}] detected. Using its last-write time [{1}] as the best approximation.", new object[] { fileInfo.Name, fileInfo.LastWriteTimeUtc });
											dateTime = fileInfo.LastWriteTimeUtc;
										}
									}
								}
								goto IL_012E;
							}
						}
						if (notFoundIsMin)
						{
							ULS.SendTraceTag(23372034U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "TenantStoreDiskCache configuration file [{0}] NOT found: is RefreshFromAllContentDatabases even running?", new object[] { fileInfo.Name });
							return DateTime.MinValue;
						}
						IL_012E:
						return dateTime;
					}
				}
				catch
				{
				}
				return DateTime.MinValue;
			}

			// Token: 0x0600ED3F RID: 60735 RVA: 0x005CF0FC File Offset: 0x005CD2FC
			internal void SetLastRefreshTime(DateTime lastRefreshTime, Guid dbId)
			{
				if (dbId == Guid.Empty)
				{
					throw new ArgumentException("dbId");
				}
				using (SecurityContext.RevertToSelf())
				{
					string text = dbId.ToString() + ".cache.ini";
					FileInfo fileInfo = new FileInfo(Path.Combine(base.CacheDirectory, text));
					using (FileStream fileStream = fileInfo.Open(FileMode.Create, FileAccess.Write, FileShare.None))
					{
						using (StreamWriter streamWriter = new StreamWriter(fileStream))
						{
							streamWriter.WriteLine(lastRefreshTime.ToString(DateTimeFormatInfo.InvariantInfo));
							streamWriter.Flush();
						}
					}
				}
			}

			// Token: 0x0600ED40 RID: 60736 RVA: 0x005CF1CC File Offset: 0x005CD3CC
			internal List<SPContentDatabase> GetDatabasesHoldingTenantStoresOnDisk(List<SPContentDatabase> databaseListAll)
			{
				List<SPContentDatabase> list = new List<SPContentDatabase>();
				if (databaseListAll == null || databaseListAll.Count <= 0)
				{
					return list;
				}
				string text = Path.Combine(base.CacheDirectory, "DatabaseList.ini");
				string[] array = null;
				bool flag = false;
				using (SecurityContext.RevertToSelf())
				{
					bool flag2 = SPTenantStore.SPTenantStoreDiskCacheRefreshJobDefinition.SRandom.Random(0, 10) >= 9;
					if (flag2)
					{
						array = null;
					}
					else
					{
						try
						{
							array = File.ReadAllLines(text);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(20739970U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetDatabasesHoldingTenantStoresOnDisk: Could not load existing databaseList on disk, ignoring and assuming first run. Exception: [{0}]", new object[] { ex });
							array = null;
						}
					}
					if (array == null || array.Length <= 0)
					{
						DateTime dateTime = DateTime.UtcNow.AddMinutes((double)(-(double)SPTenantStore.propertyCacheFlushTTLInMin));
						ULS.SendTraceTag(20739971U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetDatabasesHoldingTenantStoresOnDisk: First-time or forced access to databaseList on disk - ready to compute from cached tenant stores");
						try
						{
							List<string> list2 = new List<string>();
							DirectoryInfo directoryInfo = new DirectoryInfo(base.CacheDirectory);
							if (directoryInfo.Exists)
							{
								foreach (DirectoryInfo directoryInfo2 in directoryInfo.GetDirectories())
								{
									ULS.SendTraceTag(20739972U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetDatabasesHoldingTenantStoresOnDisk: attempting to scan sub directory {0}", new object[] { directoryInfo2.Name });
									try
									{
										FileInfo[] files = directoryInfo2.GetFiles();
										int j = 0;
										while (j < files.Length)
										{
											FileInfo fileInfo = files[j];
											SPTenantStore.TenantStoreDiskCacheEntry tenantStoreDiskCacheEntry = null;
											try
											{
												using (FileStream fileStream = SPServer.OpenFile(fileInfo, false))
												{
													if (fileStream == null)
													{
														goto IL_03D8;
													}
													using (XmlReader xmlReader = XmlReader.Create(fileStream))
													{
														tenantStoreDiskCacheEntry = SPTenantStore.TenantStoreDiskCache.TenantStoreDiskCacheEntrySerializer.ReadObject(xmlReader) as SPTenantStore.TenantStoreDiskCacheEntry;
													}
													tenantStoreDiskCacheEntry.PostDeserialize();
													ULS.SendTraceTag(20739973U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetDatabasesHoldingTenantStoresOnDisk: Read [{0}] bytes from file [{1}].", new object[] { fileStream.Length, fileInfo.Name });
												}
											}
											catch (Exception ex2)
											{
												ULS.SendTraceTag(20739974U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetDatabasesHoldingTenantStoresOnDisk: Could not read TenantStoreDiskCacheEntry from file [{0}], ignoring Exception: [{1}]", new object[] { fileInfo.Name, ex2 });
												tenantStoreDiskCacheEntry = null;
											}
											goto IL_01FC;
											IL_03D8:
											j++;
											continue;
											IL_01FC:
											if (tenantStoreDiskCacheEntry == null)
											{
												goto IL_03D8;
											}
											if (tenantStoreDiskCacheEntry.TimeStamp < dateTime)
											{
												try
												{
													if (SPTenantStore.cacheTenantStoreOnDisk == null)
													{
														lock (SPTenantStore.lockTenantStoreCache)
														{
															if (SPTenantStore.cacheTenantStoreOnDisk == null)
															{
																SPTenantStore.cacheTenantStoreOnDisk = new SPTenantStore.TenantStoreDiskCache();
															}
														}
													}
													bool flag4 = SPTenantStore.cacheTenantStoreOnDisk.RemoveFromFileSystemSubCache(tenantStoreDiskCacheEntry.CompanyId);
													if (tenantStoreDiskCacheEntry.CompanyId != tenantStoreDiskCacheEntry.SiteSubscriptionId)
													{
														flag4 = flag4 && SPTenantStore.cacheTenantStoreOnDisk.RemoveFromFileSystemSubCache(tenantStoreDiskCacheEntry.SiteSubscriptionId);
													}
													flag4 = flag4 && SPTenantStore.cacheTenantStoreOnDisk.RemoveFromFileSystemSubCache(tenantStoreDiskCacheEntry.SiteId);
													if (flag4)
													{
														ULS.SendTraceTag(22061969U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetDatabasesHoldingTenantStoresOnDisk: Purged old cache entry with key: CompanyId [{0}], SiteSubscriptionId [{1}], SiteId [{2}], DatabaseId [{3}].", new object[] { tenantStoreDiskCacheEntry.CompanyId, tenantStoreDiskCacheEntry.SiteSubscriptionId, tenantStoreDiskCacheEntry.SiteId, tenantStoreDiskCacheEntry.DatabaseId });
														tenantStoreDiskCacheEntry = null;
													}
												}
												catch (Exception ex3)
												{
													ULS.SendTraceTag(22061970U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetDatabasesHoldingTenantStoresOnDisk: Could NOT purge old cache entry with key: CompanyId [{0}], SiteSubscriptionId [{1}], SiteId [{2}], DatabaseId [{3}]: Exception [{4}].", new object[]
													{
														tenantStoreDiskCacheEntry.CompanyId,
														tenantStoreDiskCacheEntry.SiteSubscriptionId,
														tenantStoreDiskCacheEntry.SiteId,
														tenantStoreDiskCacheEntry.DatabaseId,
														ex3.ToString()
													});
												}
											}
											if (tenantStoreDiskCacheEntry == null)
											{
												goto IL_03D8;
											}
											string text2 = tenantStoreDiskCacheEntry.DatabaseId.ToString();
											if (!list2.Contains(text2))
											{
												list2.Add(text2);
												ULS.SendTraceTag(20739975U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetDatabasesHoldingTenantStoresOnDisk: Found new DatabaesId to refresh from: [{0}].", new object[] { text2 });
												goto IL_03D8;
											}
											goto IL_03D8;
										}
									}
									catch (Exception ex4)
									{
										ULS.SendTraceTag(20739976U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetDatabasesHoldingTenantStoresOnDisk: Could not read all TenantStoreDiskCacheEntries from directory [{0}], ignoring Exception: [{1}]", new object[] { directoryInfo2.Name, ex4 });
										flag = true;
									}
								}
							}
							else
							{
								ULS.SendTraceTag(20739977U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetDatabasesHoldingTenantStoresOnDisk: cache does not exist at directory {0}, skipping...", new object[] { base.CacheDirectory });
							}
							if (list2 != null && list2.Count > 0)
							{
								array = list2.ToArray();
							}
						}
						catch (Exception ex5)
						{
							ULS.SendTraceTag(20739978U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetDatabasesHoldingTenantStoresOnDisk: First-time or forced load: Could not process existing databaseList on disk from cacheDirectory [{0}], ignoring Exception: [{1}]", new object[] { base.CacheDirectory, ex5 });
							array = null;
							flag = true;
						}
						if (array != null && array.Length > 0 && !flag)
						{
							bool flag5 = true;
							try
							{
								File.WriteAllLines(text, array);
							}
							catch (IOException)
							{
								try
								{
									Thread.Sleep(SPTenantStore.MaxLatencyBeforeBackoffInSec * 1000);
									File.WriteAllLines(text, array);
								}
								catch (IOException)
								{
									flag5 = false;
								}
							}
							ULS.SendTraceTag(20739979U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetDatabasesHoldingTenantStoresOnDisk: First-time or forced load: {2} file [{0}] with [{1}] databases.", new object[]
							{
								text,
								array.Length,
								flag5 ? "Successfully updated" : "Could NOT update"
							});
						}
					}
					if (array == null || array.Length <= 0)
					{
						if (flag)
						{
							ULS.SendTraceTag(20739980U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetDatabasesHoldingTenantStoresOnDisk: Error finding out the list of databases used, so do not prune databaseListAll");
							list = databaseListAll;
						}
						else
						{
							ULS.SendTraceTag(20739981U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetDatabasesHoldingTenantStoresOnDisk: No data stored in databaseList on disk, so no need to refresh from databases");
						}
					}
					else
					{
						foreach (SPContentDatabase spcontentDatabase in databaseListAll)
						{
							if (array.Contains(spcontentDatabase.Id.ToString()))
							{
								ULS.SendTraceTag(20739982U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetDatabasesHoldingTenantStoresOnDisk : Adding Database [{0}] to databaseList.", new object[] { spcontentDatabase.Name });
								list.Add(spcontentDatabase);
							}
							else
							{
								ULS.SendTraceTag(20739983U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetDatabasesHoldingTenantStoresOnDisk : Skipping Database [{0}] since no cached tenant store from it on disk.", new object[] { spcontentDatabase.Name });
							}
						}
					}
				}
				return list;
			}

			// Token: 0x0600ED41 RID: 60737 RVA: 0x005CF930 File Offset: 0x005CDB30
			internal static DateTime GetTenantStorePropertiesChanged(Guid siteSubscriptionId, Guid siteId, string siteUrl)
			{
				DateTime dateTime = DateTime.UtcNow;
				try
				{
					ISPSiteLookupInfo ispsiteLookupInfo;
					if (siteId == Guid.Empty)
					{
						if (string.IsNullOrEmpty(siteUrl))
						{
							throw new ArgumentException("GetTenantStorePropertiesChanged: at least one of siteId or siteUrl must be specified!");
						}
						ispsiteLookupInfo = SPSiteCache.LookupHostHeaderSite(new Uri(siteUrl), SPFarm.LocalOrThrow);
						if (ispsiteLookupInfo == null)
						{
							throw new InvalidOperationException("GetTenantStorePropertiesChanged: could not find ISPSiteLookupInfo for siteUrl [" + siteUrl + "]!");
						}
						siteId = ispsiteLookupInfo.SiteId;
					}
					else
					{
						ispsiteLookupInfo = SPSiteCache.LookupById(siteId, SPFarm.LocalOrThrow);
						if (ispsiteLookupInfo == null)
						{
							throw new InvalidOperationException("GetTenantStorePropertiesChanged: could not find ISPSiteLookupInfo for siteId [" + siteId.ToString() + "]!");
						}
					}
					SPContentDatabase spcontentDatabase = SPFarm.Local.ConfigurationDatabase.GetObject(ispsiteLookupInfo.DatabaseId) as SPContentDatabase;
					if (spcontentDatabase == null)
					{
						throw new InvalidOperationException("GetTenantStorePropertiesChanged: could not get ContentDatabase for siteId [" + siteId.ToString() + "]!");
					}
					if (!spcontentDatabase.SupportsGetSitePropertiesChanged)
					{
						ULS.SendTraceTag(20301471U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetTenantStorePropertiesChanged: ContentDB [{0}] does not support GetTenantStorePropertiesChanged yet! Has this flight been turned on without checking for DOU, or is this contentDB missing the DOU?", new object[] { spcontentDatabase.Name });
						return dateTime;
					}
					using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSitePropertiesChanged(new Guid?(siteId)))
					{
						using (SqlDataReader sqlDataReader = spcontentDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.Default))
						{
							while (sqlDataReader.Read())
							{
								try
								{
									if (sqlDataReader.IsDBNull(0))
									{
										ULS.SendTraceTag(20301472U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetTenantStorePropertiesChanged: Null datetime returned for siteId [{0}], skipping.", new object[] { siteId.ToString() });
									}
									else
									{
										dateTime = sqlDataReader.GetDateTime(0);
									}
								}
								catch (Exception ex)
								{
									ULS.SendTraceTag(20301473U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetTenantStorePropertiesChanged: Could not get LastPropertiesChange for siteId [{0}]. Exception: [{1}]", new object[]
									{
										siteId.ToString(),
										ex.ToString()
									});
								}
							}
						}
					}
					ULS.SendTraceTag(20301474U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetTenantStorePropertiesChanged: SiteSubscriptionId [{0}], SiteId [{1}], LastPropertiesChange[{2}].", new object[] { siteSubscriptionId, siteId, dateTime });
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(20301475U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetTenantStorePropertiesChanged: Failed for siteId [{0}]. Exception: [{1}]", new object[]
					{
						siteId.ToString(),
						ex2.ToString()
					});
				}
				return dateTime;
			}

			// Token: 0x0600ED42 RID: 60738 RVA: 0x005CFC08 File Offset: 0x005CDE08
			internal static void SetTenantStorePropertiesChanged(SPContentDatabase contentDB, Guid siteSubscriptionId, Guid siteId)
			{
				if (contentDB == null)
				{
					throw new ArgumentNullException("contentDB");
				}
				if (siteId == Guid.Empty)
				{
					throw new ArgumentNullException("siteId");
				}
				if (!contentDB.SupportsLastPropertiesChange)
				{
					ULS.SendTraceTag(19963987U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SetTenantStorePropertiesChanged: ContentDB [{0}] does not support LastPropertiesChange yet! Has the tenant store disk cache flight been turned on without checking for DOU, or is this contentDB missing the DOU?", new object[] { contentDB.Name });
					return;
				}
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_SetSitePropertiesChanged(new Guid?(siteId)))
				{
					ULS.SendTraceTag(19963988U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SetTenantStorePropertiesChanged: start for SiteSubscriptionId [{0}], SiteId [{1}].", new object[] { siteSubscriptionId, siteId });
					contentDB.SqlSession.ExecuteNonQuery(spsqlCommand);
					ULS.SendTraceTag(19963989U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SetTenantStorePropertiesChanged: end for SiteSubscriptionId [{0}], SiteId [{1}].", new object[] { siteSubscriptionId, siteId });
				}
			}

			// Token: 0x0600ED43 RID: 60739 RVA: 0x005CFD0C File Offset: 0x005CDF0C
			internal static List<Guid> GetTenantStoresWithPropertiesChanged(SPContentDatabase contentDB, DateTime lastPropertiesChangeSeen, out DateTime maxLastPropertiesChange)
			{
				List<Guid> list = new List<Guid>();
				maxLastPropertiesChange = lastPropertiesChangeSeen;
				if (contentDB == null)
				{
					throw new ArgumentNullException("contentDB");
				}
				if (!contentDB.SupportsLastPropertiesChange)
				{
					ULS.SendTraceTag(19963990U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetTenantStoresWithPropertiesChanged: ContentDB [{0}] does not support LastPropertiesChange yet! Has the tenant store disk cache flight been turned on without checking for DOU, or is this contentDB missing the DOU?", new object[] { contentDB.Name });
					return list;
				}
				using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetSitesWithPropertiesChanged(new DateTime?(lastPropertiesChangeSeen), new int?(10043)))
				{
					ULS.SendTraceTag(19963991U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetTenantStoresWithPropertiesChanged: start with lastPropertiesChangeSeen [{0}] for ContentDB [{1}].", new object[] { lastPropertiesChangeSeen, contentDB.Name });
					using (SqlDataReader sqlDataReader = contentDB.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.Default))
					{
						while (sqlDataReader.Read())
						{
							try
							{
								if (sqlDataReader.IsDBNull(0))
								{
									ULS.SendTraceTag(19963992U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetTenantStoresWithPropertiesChanged: Null SiteId returned, skipping.");
								}
								else if (sqlDataReader.IsDBNull(1))
								{
									ULS.SendTraceTag(19963993U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetTenantStoresWithPropertiesChanged: Null SiteSubscriptionId returned, skipping.");
								}
								else if (sqlDataReader.IsDBNull(2))
								{
									ULS.SendTraceTag(19963994U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetTenantStoresWithPropertiesChanged: Null LastPropertiesChange returned, skipping.");
								}
								else
								{
									Guid guid = sqlDataReader.GetGuid(0);
									Guid guid2 = sqlDataReader.GetGuid(1);
									DateTime dateTime = sqlDataReader.GetDateTime(2);
									if (dateTime > maxLastPropertiesChange)
									{
										maxLastPropertiesChange = dateTime;
									}
									if (!list.Contains(guid2))
									{
										ULS.SendTraceTag(19963995U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetTenantStoresWithPropertiesChanged: Added SiteSubscriptionId [{0}], SiteId [{1}], LastPropertiesChange [{2}].", new object[] { guid2, guid, dateTime });
										list.Add(guid2);
									}
									else
									{
										ULS.SendTraceTag(19963996U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "GetTenantStoresWithPropertiesChanged: Skipped SiteSubscriptionId [{0}], SiteId [{1}], LastPropertiesChange [{3}] -- already added.", new object[] { guid2, guid, dateTime });
									}
								}
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(19963997U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetTenantStoresWithPropertiesChanged: Could not decode siteId or siteSubscriptionId from sproc, skipping their refresh in this iteration. Exception: [{0}]", new object[] { ex.ToString() });
							}
						}
					}
					if (spsqlCommand.ReturnValue != 0)
					{
						string text = string.Format("GetTenantStoresWithPropertiesChanged: lastPropertiesChangeSeen [{0}] for Database [{1}] is too old: no data returned!", lastPropertiesChangeSeen, contentDB.Name);
						ULS.SendTraceTag(19963998U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text);
						throw new InvalidOperationException(text);
					}
					ULS.SendTraceTag(19963999U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetTenantStoresWithPropertiesChanged: end for ContentDB [{0}]: Found [{1}] subscription changes, cmd.ReturnValue [{2}].", new object[] { contentDB.Name, list.Count, spsqlCommand.ReturnValue });
				}
				return list;
			}

			// Token: 0x04009501 RID: 38145
			private const int CacheSchemaVersion = 3;

			// Token: 0x04009502 RID: 38146
			private const int PreviousVersionsToCleanup = 3;

			// Token: 0x04009503 RID: 38147
			private const string CacheDirectoryBaseName = "TenantStoreDiskCache";

			// Token: 0x04009504 RID: 38148
			private const string ConfigurationFileNameExtension = ".cache.ini";

			// Token: 0x04009505 RID: 38149
			private const string DatabaseListFileName = "DatabaseList.ini";

			// Token: 0x04009506 RID: 38150
			private const uint NumberOfSubdirectories = 1000U;

			// Token: 0x04009507 RID: 38151
			internal static DataContractSerializer TenantStoreDiskCacheEntrySerializer = new DataContractSerializer(typeof(SPTenantStore.TenantStoreDiskCacheEntry));
		}

		// Token: 0x020016C4 RID: 5828
		internal class SPTenantStoreDiskCacheRefreshJobDefinition : SPJobDefinition
		{
			// Token: 0x17004894 RID: 18580
			// (get) Token: 0x0600ED45 RID: 60741 RVA: 0x005D003E File Offset: 0x005CE23E
			internal static string JobSchedule
			{
				get
				{
					return "every 5 minutes between 0 and 59";
				}
			}

			// Token: 0x0600ED46 RID: 60742 RVA: 0x005D0045 File Offset: 0x005CE245
			public SPTenantStoreDiskCacheRefreshJobDefinition()
			{
			}

			// Token: 0x0600ED47 RID: 60743 RVA: 0x005D004D File Offset: 0x005CE24D
			public SPTenantStoreDiskCacheRefreshJobDefinition(string name, SPTimerService service)
				: base(name, service, null, SPJobLockType.None)
			{
				base.IsDisabled = false;
				base.Schedule = SPSchedule.FromString(SPTenantStore.SPTenantStoreDiskCacheRefreshJobDefinition.JobSchedule);
			}

			// Token: 0x17004895 RID: 18581
			// (get) Token: 0x0600ED48 RID: 60744 RVA: 0x005D0070 File Offset: 0x005CE270
			public override string DisplayName
			{
				get
				{
					return SPTenantStore.SPTenantStoreDiskCacheRefreshJobDefinition.DefaultName;
				}
			}

			// Token: 0x17004896 RID: 18582
			// (get) Token: 0x0600ED49 RID: 60745 RVA: 0x005D0077 File Offset: 0x005CE277
			public override string Description
			{
				get
				{
					return SPTenantStore.SPTenantStoreDiskCacheRefreshJobDefinition.DefaultDescription;
				}
			}

			// Token: 0x0600ED4A RID: 60746 RVA: 0x005D0080 File Offset: 0x005CE280
			protected override void Validate()
			{
				if (base.IsDisabled)
				{
					throw new SPException(SPResource.GetString("JobCannotBeDisabled", new object[] { this.DisplayName }));
				}
				base.Validate();
			}

			// Token: 0x0600ED4B RID: 60747 RVA: 0x005D00BC File Offset: 0x005CE2BC
			public override void Delete()
			{
				throw new InvalidOperationException("This job definition can only be deleted internally.");
			}

			// Token: 0x0600ED4C RID: 60748 RVA: 0x005D00C8 File Offset: 0x005CE2C8
			public override void Execute(Guid targetInstanceId)
			{
				try
				{
					int num = SPTenantStore.SPTenantStoreDiskCacheRefreshJobDefinition.SRandom.Random(0, 600000);
					ULS.SendTraceTag(19964000U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantStoreDiskCacheRefreshJobDefinition : Refresh started at {0}, sleeping for {1} millisec", new object[]
					{
						DateTime.UtcNow,
						num
					});
					Thread.Sleep(num);
					this.RefreshFromAllContentDatabases();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(19964001U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantStoreDiskCacheRefreshJobDefinition : Exception during refresh {0}", new object[] { ex.ToString() });
				}
				finally
				{
					ULS.SendTraceTag(19964002U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantStoreDiskCacheRefreshJobDefinition : Refresh ended at {0}", new object[] { DateTime.UtcNow });
				}
			}

			// Token: 0x0600ED4D RID: 60749 RVA: 0x005D02D0 File Offset: 0x005CE4D0
			private static IEnumerable<T> OrderRandomly<T>(IEnumerable<T> items)
			{
				Random random = new Random();
				List<T> copy = items.ToList<T>();
				while (copy.Count > 0)
				{
					int index = random.Next(copy.Count);
					yield return copy[index];
					copy.RemoveAt(index);
				}
				yield break;
			}

			// Token: 0x0600ED4E RID: 60750 RVA: 0x005D02F0 File Offset: 0x005CE4F0
			internal void RefreshFromAllContentDatabases()
			{
				if (!SPTenantStore.ShouldUseTenantStoreCache("RefreshFromAllContentDatabases"))
				{
					ULS.SendTraceTag(19964003U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "RefreshFromAllContentDatabases : ShouldUseTenantStoreCache flight is OFF: nothing to do.", new object[] { DateTime.UtcNow });
					return;
				}
				try
				{
					List<SPContentDatabase> list = new List<SPContentDatabase>();
					if (SPWebService.ContentService != null && SPWebService.ContentService.WebApplications != null && SPWebService.ContentService.WebApplications.Count > 0)
					{
						using (IEnumerator<SPWebApplication> enumerator = SPWebService.ContentService.WebApplications.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								SPWebApplication spwebApplication = enumerator.Current;
								if (!(spwebApplication == null))
								{
									SPContentDatabaseCollection contentDatabases = spwebApplication.ContentDatabases;
									if (contentDatabases == null || contentDatabases.Count <= 0)
									{
										ULS.SendTraceTag(23422417U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RefreshFromAllContentDatabases : WebApp [{0}] has no content databases, skipping...", new object[] { spwebApplication.Name });
									}
									else
									{
										ULS.SendTraceTag(23422418U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "RefreshFromAllContentDatabases : WebApp [{0}] has content databases, checking...", new object[] { spwebApplication.Name });
										for (int i = 0; i < spwebApplication.ContentDatabases.Count; i++)
										{
											try
											{
												SPContentDatabase spcontentDatabase = spwebApplication.ContentDatabases[i];
												ULS.SendTraceTag(23623898U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "RefreshFromAllContentDatabases : Adding Database [{0}] to list.", new object[] { spcontentDatabase.Name });
												list.Add(spcontentDatabase);
											}
											catch (Exception ex)
											{
												ULS.SendTraceTag(23422419U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "RefreshFromAllContentDatabases : Error adding Database at index [{0}] to list: ignoring Exception: [{1}]", new object[]
												{
													i,
													ex.ToString()
												});
											}
										}
									}
								}
							}
							goto IL_01D8;
						}
						goto IL_01BD;
						IL_01D8:
						ULS.SendTraceTag(19964032U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RefreshFromAllContentDatabases : List has [{0}] databases to start with before pruning and randomizing the list.", new object[] { list.Count });
						List<SPContentDatabase> list2 = null;
						if (!SPKillSwitch.IsActivated(SPTenantStore.RestrictDiskCacheRefreshToCachedTenantDBsKillSwitch, SPTenantStore.RestrictDiskCacheRefreshToCachedTenantDBsKillSwitchLastModifiedDate, SPTenantStore.RestrictDiskCacheRefreshToCachedTenantDBsKillSwitchLabel) && list != null)
						{
							if (SPTenantStore.cacheTenantStoreOnDisk == null)
							{
								lock (SPTenantStore.lockTenantStoreCache)
								{
									if (SPTenantStore.cacheTenantStoreOnDisk == null)
									{
										SPTenantStore.cacheTenantStoreOnDisk = new SPTenantStore.TenantStoreDiskCache();
									}
								}
							}
							list2 = SPTenantStore.cacheTenantStoreOnDisk.GetDatabasesHoldingTenantStoresOnDisk(list);
						}
						else
						{
							list2 = list;
						}
						IEnumerable<SPContentDatabase> enumerable = SPTenantStore.SPTenantStoreDiskCacheRefreshJobDefinition.OrderRandomly<SPContentDatabase>(list2);
						ULS.SendTraceTag(19964033U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RefreshFromAllContentDatabases : List has [{0}] databases out of a possible [{1}].", new object[] { list2.Count, list.Count });
						int num = 0;
						int num2 = 0;
						foreach (SPContentDatabase spcontentDatabase2 in enumerable)
						{
							DateTime dateTime = DateTime.UtcNow;
							DateTime dateTime2 = DateTime.UtcNow.AddMinutes((double)(-(double)SPTenantStore.propertyCacheTTLInMin));
							try
							{
								ULS.SendTraceTag(19964034U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "RefreshFromAllContentDatabases : Processing Database [{0}] ...", new object[] { spcontentDatabase2.Name });
								List<Guid> list3 = null;
								if (SPTenantStore.cacheTenantStoreOnDisk == null)
								{
									lock (SPTenantStore.lockTenantStoreCache)
									{
										if (SPTenantStore.cacheTenantStoreOnDisk == null)
										{
											SPTenantStore.cacheTenantStoreOnDisk = new SPTenantStore.TenantStoreDiskCache();
										}
									}
								}
								dateTime = SPTenantStore.cacheTenantStoreOnDisk.GetLastRefreshTime(spcontentDatabase2.Id, false);
								try
								{
									DateTime dateTime3;
									list3 = SPTenantStore.TenantStoreDiskCache.GetTenantStoresWithPropertiesChanged(spcontentDatabase2, dateTime, out dateTime3);
									if (dateTime3.AddMinutes((double)SPTenantStore.propertyCacheTTLInMin) > dateTime2)
									{
										dateTime2 = dateTime3;
									}
								}
								catch (InvalidOperationException ex2)
								{
									ULS.SendTraceTag(19964035U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "RefreshFromAllContentDatabases : LastRefreshTime [{0}] is too old (found when accessing ContentDB [{1}]): must rebuild the whole disk cache. Exception: [{2}].", new object[]
									{
										dateTime,
										spcontentDatabase2.Name,
										ex2.ToString()
									});
									if (SPTenantStore.cacheTenantStoreOnDisk == null)
									{
										lock (SPTenantStore.lockTenantStoreCache)
										{
											if (SPTenantStore.cacheTenantStoreOnDisk == null)
											{
												SPTenantStore.cacheTenantStoreOnDisk = new SPTenantStore.TenantStoreDiskCache();
											}
										}
									}
									SPTenantStore.cacheTenantStoreOnDisk.TryInvalidateCache();
									SPTenantStore.cacheTenantStoreOnDisk.SetLastRefreshTime(dateTime2, spcontentDatabase2.Id);
									ULS.SendTraceTag(19964036U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "RefreshFromAllContentDatabases : Tenant Store Disk Cache in [{0}] has been invalidated at [{1}] due to expired lastRefreshTime.", new object[]
									{
										SPTenantStore.cacheTenantStoreOnDisk.CacheDirectory,
										DateTime.UtcNow
									});
									continue;
								}
								int num3 = 0;
								int num4 = 0;
								foreach (Guid guid in list3)
								{
									try
									{
										ULS.SendTraceTag(19964037U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "RefreshFromAllContentDatabases : Processing siteSubscriptionId [{0}] ...", new object[] { guid.ToString() });
										if (SPTenantStore.cacheTenantStoreOnDisk == null)
										{
											lock (SPTenantStore.lockTenantStoreCache)
											{
												if (SPTenantStore.cacheTenantStoreOnDisk == null)
												{
													SPTenantStore.cacheTenantStoreOnDisk = new SPTenantStore.TenantStoreDiskCache();
												}
											}
										}
										SPTenantStore.cacheTenantStoreOnDisk.RemoveFromFileSystemCache(guid);
										string fundamentalSiteUrl = SPTenantStore.GetFundamentalSiteUrl(guid);
										SPTenantStore sptenantStore = new SPTenantStore(SPTenantStore.LoadSPSite(Guid.Empty, fundamentalSiteUrl), false);
										sptenantStore.RefreshFundamentalSite(true, true);
										SPTenantStore.cacheTenantStoreOnDisk.WriteToFileSystemCache(sptenantStore.CompanyId, sptenantStore.m_fundamentalSitePropertyBag, sptenantStore.CompanyId, sptenantStore.SiteSubscriptionId, sptenantStore.SiteId, sptenantStore.DatabaseId);
										if (sptenantStore.CompanyId != sptenantStore.SiteSubscriptionId)
										{
											SPTenantStore.cacheTenantStoreOnDisk.WriteToFileSystemCache(sptenantStore.SiteSubscriptionId, sptenantStore.m_fundamentalSitePropertyBag, sptenantStore.CompanyId, sptenantStore.SiteSubscriptionId, sptenantStore.SiteId, sptenantStore.DatabaseId);
										}
										SPTenantStore.cacheTenantStoreOnDisk.WriteToFileSystemCache(sptenantStore.SiteId, sptenantStore.m_fundamentalSitePropertyBag, sptenantStore.CompanyId, sptenantStore.SiteSubscriptionId, sptenantStore.SiteId, sptenantStore.DatabaseId);
										num3++;
									}
									catch (Exception ex3)
									{
										ULS.SendTraceTag(19964038U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RefreshFromAllContentDatabases : Exception [{0}] detected while processing site subscription [{1}]. Defer to the next site subscription.", new object[]
										{
											ex3.ToString(),
											guid.ToString()
										});
										num4++;
									}
								}
								ULS.SendTraceTag(19964039U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "RefreshFromAllContentDatabases : Database [{0}]: [{1}] site subscriptions successfully processed, [{2}] site subscriptions failed to be processed, out of total [{3}] site subscriptions.", new object[] { spcontentDatabase2.Name, num3, num4, list3.Count });
								num++;
								if (SPTenantStore.cacheTenantStoreOnDisk == null)
								{
									lock (SPTenantStore.lockTenantStoreCache)
									{
										if (SPTenantStore.cacheTenantStoreOnDisk == null)
										{
											SPTenantStore.cacheTenantStoreOnDisk = new SPTenantStore.TenantStoreDiskCache();
										}
									}
								}
								SPTenantStore.cacheTenantStoreOnDisk.SetLastRefreshTime(dateTime2, spcontentDatabase2.Id);
							}
							catch (Exception ex4)
							{
								ULS.SendTraceTag(19964040U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RefreshFromAllContentDatabases : Exception [{0}] detected while processing database [{1}]. Defer to the next database.", new object[]
								{
									ex4.ToString(),
									spcontentDatabase2.Name
								});
								SqlException ex5 = ex4 as SqlException;
								if (ex5 != null)
								{
									ULS.SendTraceTag(20558050U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RefreshFromAllContentDatabases : Ignoring SqlException [{0}] on ContentDB [{1}] -- continue to next database.", new object[]
									{
										ex5.ToString(),
										spcontentDatabase2.Name
									});
									SPTenantStore.cacheTenantStoreOnDisk.SetLastRefreshTime(dateTime2, spcontentDatabase2.Id);
								}
								else
								{
									num2++;
									if (dateTime < DateTime.UtcNow.AddMinutes((double)(-(double)(4 * SPTenantStore.propertyCacheTTLInMin))))
									{
										if (SPTenantStore.cacheTenantStoreOnDisk == null)
										{
											lock (SPTenantStore.lockTenantStoreCache)
											{
												if (SPTenantStore.cacheTenantStoreOnDisk == null)
												{
													SPTenantStore.cacheTenantStoreOnDisk = new SPTenantStore.TenantStoreDiskCache();
												}
											}
										}
										SPTenantStore.cacheTenantStoreOnDisk.TryInvalidateCache();
										SPTenantStore.cacheTenantStoreOnDisk.SetLastRefreshTime(dateTime2, spcontentDatabase2.Id);
										ULS.SendTraceTag(19964041U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "RefreshFromAllContentDatabases : Tenant Store Disk Cache in [{0}] has been invalidated at [{1}] due to irrecoverable problems with ContentDB [{2}].", new object[]
										{
											SPTenantStore.cacheTenantStoreOnDisk.CacheDirectory,
											DateTime.UtcNow,
											spcontentDatabase2.Name
										});
									}
								}
							}
						}
						ULS.SendTraceTag(19964042U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "RefreshFromAllContentDatabases : [{0}] databases successfully processed, [{1}] databases failed to be processed, out of total [{2}] databases.", new object[] { num, num2, list2.Count });
						return;
					}
					IL_01BD:
					ULS.SendTraceTag(23422420U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "RefreshFromAllContentDatabases : Either SPWebService.ContentService is NULL or it has no WebApplications - nothing to do!");
				}
				catch (Exception ex6)
				{
					ULS.SendTraceTag(19964043U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "RefreshFromAllContentDatabases : Exception [{0}] detected. Defer to the next refresh cycle.", new object[] { ex6.ToString() });
				}
			}

			// Token: 0x04009508 RID: 38152
			internal static string DefaultName = "SPTenantStoreDiskCacheRefreshJobDefinition";

			// Token: 0x04009509 RID: 38153
			internal static string DefaultDescription = "Refreshes the TenantStoreDiskCache from the tenant fundamental sites in Content DBs.";

			// Token: 0x020016C5 RID: 5829
			public static class SRandom
			{
				// Token: 0x0600ED50 RID: 60752 RVA: 0x005D0D42 File Offset: 0x005CEF42
				public static int Random(int min, int max)
				{
					return SPTenantStore.SPTenantStoreDiskCacheRefreshJobDefinition.SRandom.random.Next(min, max);
				}

				// Token: 0x0400950A RID: 38154
				private static Random random = new Random(DateTime.Now.Millisecond);
			}
		}

		// Token: 0x020016C6 RID: 5830
		// (Invoke) Token: 0x0600ED53 RID: 60755
		public delegate T GetPropertyFromList<T>(SPList list) where T : class;
	}
}
