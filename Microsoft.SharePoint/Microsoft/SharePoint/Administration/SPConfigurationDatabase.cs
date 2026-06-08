using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Deployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007BC RID: 1980
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	[Guid("E6591A38-008A-4f23-A88F-36A181C7D4EB")]
	internal sealed class SPConfigurationDatabase : SPDatabase, ISPPersistedStoreProvider, IDisposable
	{
		// Token: 0x17001539 RID: 5433
		// (get) Token: 0x06004D4E RID: 19790 RVA: 0x002585D4 File Offset: 0x002567D4
		public static SPConfigurationDatabase Local
		{
			[EnvironmentPermission(SecurityAction.Assert, Read = "SystemDrive")]
			get
			{
				SPConfigurationDatabase spconfigurationDatabase = SPConfigurationDatabase.s_Local;
				if (spconfigurationDatabase == null)
				{
					string registryConnectionString = SPConfigurationDatabase.RegistryConnectionString;
					if (registryConnectionString != null)
					{
						using (new SPMonitoredScope("Initializing Admin OM"))
						{
							ULS.SendTraceTag(846035297U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Verbose, "Found the connection string in the registry.");
							try
							{
								spconfigurationDatabase = new SPConfigurationDatabase();
								spconfigurationDatabase.Id = SPConfigurationDatabase.RegistryId;
								if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
								{
									spconfigurationDatabase.Initialize(new SqlConnectionStringBuilder(registryConnectionString), !SPFarm.IsBeingCreated && spconfigurationDatabase.Id != Guid.Empty, !SPFarm.IsBeingCreated);
								}
								else
								{
									spconfigurationDatabase.Initialize(new SqlConnectionStringBuilder(registryConnectionString), false, true);
								}
								SPConfigurationDatabase spconfigurationDatabase2 = null;
								using (SPInitializeOnceLock.AcquireWriterLock())
								{
									if (SPConfigurationDatabase.s_Local == null)
									{
										spconfigurationDatabase.SetCacheState(true);
										spconfigurationDatabase.ObjectCache[spconfigurationDatabase.Id] = spconfigurationDatabase;
										SPConfigurationDatabase.s_Local = spconfigurationDatabase;
									}
									else
									{
										spconfigurationDatabase2 = spconfigurationDatabase;
										spconfigurationDatabase = SPConfigurationDatabase.s_Local;
									}
								}
								if (spconfigurationDatabase2 != null)
								{
									ULS.SendTraceTag(846278762U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "The configuration subsystem was initialized by multiple threads.  One of the caches will be disposed.");
									spconfigurationDatabase2.Dispose();
									spconfigurationDatabase2 = null;
								}
							}
							catch (SqlException ex)
							{
								ULS.SendTraceTag(943208311U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Unexpected, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Can not connect to configuration database: {0}", new object[] { ex.ToString() }) });
								spconfigurationDatabase = null;
								SPConfigurationDatabase.s_Local = null;
							}
							catch (SPUpgradeException ex2)
							{
								ULS.SendTraceTag(1668904246U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.High, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Can not connect to configuration database due to compatibility issue: {0} ", new object[] { ex2.ToString() }) });
								spconfigurationDatabase = null;
								SPConfigurationDatabase.s_Local = null;
							}
							catch
							{
								spconfigurationDatabase = null;
								SPConfigurationDatabase.s_Local = null;
								throw;
							}
							if (spconfigurationDatabase != null)
							{
								spconfigurationDatabase.ValidateSecondaryRegistryConnectionStringProperties();
							}
							try
							{
								SPCertificateValidator.SetServicePointManagerCertificateValidationPolicy();
							}
							catch (Exception ex3)
							{
								ULS.SendTraceTag(2140241U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.High, "An error occurred while setting certificate validation policy: {0}", new object[] { ex3.ToString() });
							}
						}
					}
				}
				return spconfigurationDatabase;
			}
		}

		// Token: 0x1700153A RID: 5434
		// (get) Token: 0x06004D4F RID: 19791 RVA: 0x0025888C File Offset: 0x00256A8C
		// (set) Token: 0x06004D50 RID: 19792 RVA: 0x00258978 File Offset: 0x00256B78
		public static string RegistryConnectionString
		{
			[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions")]
			get
			{
				Microsoft.SharePoint.Utilities.SPUtility.CheckFrameworkAndProcess();
				string text = null;
				string text2;
				try
				{
					using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
					{
						using (RegistryKey localMachine = Registry.LocalMachine)
						{
							using (RegistryKey registryKey = localMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEConfigDb))
							{
								if (registryKey != null)
								{
									text = (string)registryKey.GetValue(SPConstants.ConfigDbDsnValueName);
								}
							}
						}
					}
					text2 = text;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(943208312U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Unexpected, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Can not access configuration database registry key: {0}", new object[] { ex.ToString() }) });
					throw;
				}
				return text2;
			}
			set
			{
				bool flag = false;
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEConfigDb, true))
				{
					if (flag = registryKey != null)
					{
						registryKey.SetValue(SPConstants.ConfigDbDsnValueName, value);
					}
				}
				if (!flag)
				{
					using (RegistryKey registryKey2 = SPServer.CreateRegistryKey(Registry.LocalMachine, SPUtilityInternal.VKEY_FPSEConfigDb))
					{
						registryKey2.SetValue(SPConstants.ConfigDbDsnValueName, value);
					}
				}
				SPConfigurationDatabase.EnsureCredentialsRegKey();
				SPConfigurationDatabase.InvalidateLocal();
				SPConfigurationDatabase spconfigurationDatabase = SPConfigurationDatabase.s_Local;
				if (spconfigurationDatabase != null)
				{
					spconfigurationDatabase.ConnectionString = new SafeSqlConnectionStringBuilder(SPConfigurationDatabase.RegistryConnectionString);
				}
			}
		}

		// Token: 0x1700153B RID: 5435
		// (get) Token: 0x06004D51 RID: 19793 RVA: 0x00258A2C File Offset: 0x00256C2C
		// (set) Token: 0x06004D52 RID: 19794 RVA: 0x00258ADC File Offset: 0x00256CDC
		internal static Guid RegistryId
		{
			[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions")]
			get
			{
				string text = null;
				try
				{
					using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
					{
						using (RegistryKey localMachine = Registry.LocalMachine)
						{
							using (RegistryKey registryKey = localMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEConfigDb))
							{
								if (registryKey != null)
								{
									text = (string)registryKey.GetValue(SPConstants.ConfigDbIdValueName);
								}
							}
						}
					}
					if (text != null)
					{
						return new Guid(text);
					}
				}
				catch (Exception)
				{
					throw;
				}
				return Guid.Empty;
			}
			set
			{
				bool flag = false;
				using (RegistryKey localMachine = Registry.LocalMachine)
				{
					using (RegistryKey registryKey = localMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEConfigDb, true))
					{
						if (flag = registryKey != null)
						{
							registryKey.SetValue(SPConstants.ConfigDbIdValueName, value);
						}
					}
					if (!flag)
					{
						using (RegistryKey registryKey2 = SPServer.CreateRegistryKey(localMachine, SPUtilityInternal.VKEY_FPSEConfigDb))
						{
							registryKey2.SetValue(SPConstants.ConfigDbIdValueName, value);
						}
					}
					SPConfigurationDatabase.EnsureCredentialsRegKey();
				}
			}
		}

		// Token: 0x1700153C RID: 5436
		// (get) Token: 0x06004D53 RID: 19795 RVA: 0x00258B8C File Offset: 0x00256D8C
		// (set) Token: 0x06004D54 RID: 19796 RVA: 0x00258B9C File Offset: 0x00256D9C
		public bool ObjectCacheEnabled
		{
			get
			{
				return this.m_ObjectCacheWatcher != null;
			}
			set
			{
				if (value && this.m_ObjectCacheWatcher == null)
				{
					using (new SPLoggingLockTag(7148638U, this))
					{
						if (this.m_ObjectCacheWatcher == null)
						{
							ULS.SendTraceTag(846035299U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "Creating a new filesystem watcher for the configuration cache.");
							try
							{
								using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
								{
									if (Directory.Exists(this.CachePath))
									{
										this.m_ObjectCacheWatcher = new SPConfigurationDatabase.SPFileSystemObjectCacheWatcher(this, this.CachePath, "*.xml");
										this.m_ObjectCacheWatcher.LoadAll = SPConfigurationDatabaseDebuggingSettings.PreloadConfigCache;
									}
								}
							}
							catch (Exception)
							{
								throw;
							}
						}
					}
				}
				this.ObjectCache.Enabled = value;
			}
		}

		// Token: 0x06004D55 RID: 19797 RVA: 0x00258C70 File Offset: 0x00256E70
		internal bool HasObjectCacheWatcherForAppDomain(int domainId)
		{
			return this.m_ObjectCacheWatcher != null && this.m_ObjectCacheWatcher.AppDomainMapContains(domainId);
		}

		// Token: 0x1700153D RID: 5437
		// (get) Token: 0x06004D56 RID: 19798 RVA: 0x00258C88 File Offset: 0x00256E88
		// (set) Token: 0x06004D57 RID: 19799 RVA: 0x00258C8F File Offset: 0x00256E8F
		internal bool CollectionFileCacheEnabled
		{
			get
			{
				return SPPersistedObjectCollectionCache.FileCacheEnabled;
			}
			set
			{
				SPPersistedObjectCollectionCache.FileCacheEnabled = value;
			}
		}

		// Token: 0x1700153E RID: 5438
		// (get) Token: 0x06004D58 RID: 19800 RVA: 0x00258C97 File Offset: 0x00256E97
		// (set) Token: 0x06004D59 RID: 19801 RVA: 0x00258CA8 File Offset: 0x00256EA8
		internal bool SiteCacheEnabled
		{
			get
			{
				return this.m_SiteCacheWatcher != null;
			}
			set
			{
				if (value && this.m_SiteCacheWatcher == null)
				{
					using (new SPLoggingLockTag(7148640U, this))
					{
						if (this.m_SiteCacheWatcher == null)
						{
							ULS.SendTraceTag(6304773U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "Creating a new filesystem watcher for the site lookup cache.");
							try
							{
								using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
								{
									if (Directory.Exists(SPSiteCache.FSCache.ISPFSCache.CacheDirectory))
									{
										List<WatcherChangeTypes> list = new List<WatcherChangeTypes>();
										list.Add(WatcherChangeTypes.Created);
										list.Add(WatcherChangeTypes.Renamed);
										list.Add(WatcherChangeTypes.Changed);
										this.m_SiteCacheWatcher = new SPConfigurationDatabase.SPFileSystemSiteCacheWatcher(SPSiteCache.FSCache.ISPFSCache.CacheDirectory, "*.xml", list);
										this.m_SiteCacheWatcher.IncludeSubdirectories = true;
										ULS.SendTraceTag(6304774U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "A new filesystem watcher for the site lookup cache is created.");
									}
								}
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(6304775U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Exception during creating filesystem watcher for the site lookup cache: {0}.", new object[] { ex.ToString() });
								throw;
							}
						}
					}
				}
				SPSiteCache.FSCache.ISPFSCache.Enabled = value;
			}
		}

		// Token: 0x06004D5A RID: 19802 RVA: 0x00258DEC File Offset: 0x00256FEC
		public override void Delete()
		{
			base.Delete();
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Farm.ConfigurationDatabase.Remove", this.DisplayName, null);
		}

		// Token: 0x06004D5B RID: 19803 RVA: 0x00258E08 File Offset: 0x00257008
		internal void EnableExtensionMapCacheWatcher()
		{
			if (this.m_ExtensionMapCacheWatcher == null)
			{
				lock (this)
				{
					if (this.m_ExtensionMapCacheWatcher == null)
					{
						ULS.SendTraceTag(7177621U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Creating a new filesystem watcher for the extension map cache.");
						try
						{
							using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
							{
								string cacheDirectory = SPExtensionMapCache.Local.CacheDirectory;
								if (Directory.Exists(cacheDirectory))
								{
									this.m_ExtensionMapCacheWatcher = new SPConfigurationDatabase.SPFileSystemExtensionMapCacheWatcher(cacheDirectory, "*.xml", new List<WatcherChangeTypes>
									{
										WatcherChangeTypes.Created,
										WatcherChangeTypes.Renamed
									});
									this.m_ExtensionMapCacheWatcher.IncludeSubdirectories = true;
									ULS.SendTraceTag(7177622U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "A new filesystem watcher for the extension map cache is created.");
								}
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(7177623U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Exception during creating filesystem watcher for the extension map cache: {0}.", new object[] { ex.ToString() });
							throw;
						}
					}
				}
			}
		}

		// Token: 0x1700153F RID: 5439
		// (get) Token: 0x06004D5C RID: 19804 RVA: 0x00258F24 File Offset: 0x00257124
		private SPLoggedVolatileCache<Guid, SPPersistedObject> ObjectCache
		{
			get
			{
				return this.m_ObjectCache;
			}
		}

		// Token: 0x17001540 RID: 5440
		// (get) Token: 0x06004D5D RID: 19805 RVA: 0x00258F2C File Offset: 0x0025712C
		private SPVolatileCache<SPConfigurationDatabase.QualifiedObjectName, Guid> NameCache
		{
			get
			{
				return this.m_NameCache;
			}
		}

		// Token: 0x17001541 RID: 5441
		// (get) Token: 0x06004D5E RID: 19806 RVA: 0x00258F34 File Offset: 0x00257134
		internal SPFileSystemCache FileCache
		{
			get
			{
				return this.m_FileSystemCache;
			}
		}

		// Token: 0x17001542 RID: 5442
		// (get) Token: 0x06004D5F RID: 19807 RVA: 0x00258F3C File Offset: 0x0025713C
		internal override SqlPartitionKey PartitionKey
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17001543 RID: 5443
		// (get) Token: 0x06004D60 RID: 19808 RVA: 0x00258F40 File Offset: 0x00257140
		internal string CachePath
		{
			get
			{
				return SPAdministrationServiceUtilities.ConfigurationCacheDirectoryPath + base.Id.ToString() + "\\";
			}
		}

		// Token: 0x17001544 RID: 5444
		// (get) Token: 0x06004D61 RID: 19809 RVA: 0x00258F70 File Offset: 0x00257170
		internal string CacheIniPath
		{
			get
			{
				return this.CachePath + SPConfigurationDatabase.s_CacheIniFile;
			}
		}

		// Token: 0x17001545 RID: 5445
		// (get) Token: 0x06004D62 RID: 19810 RVA: 0x00258F82 File Offset: 0x00257182
		internal long LastCacheRefresh
		{
			get
			{
				return this.m_LastCacheRefresh;
			}
		}

		// Token: 0x17001546 RID: 5446
		// (get) Token: 0x06004D63 RID: 19811 RVA: 0x00258F8A File Offset: 0x0025718A
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("ConfigurationDatabaseTypeName", new object[0]);
			}
		}

		// Token: 0x17001547 RID: 5447
		// (get) Token: 0x06004D64 RID: 19812 RVA: 0x00258F9C File Offset: 0x0025719C
		// (set) Token: 0x06004D65 RID: 19813 RVA: 0x00258FA4 File Offset: 0x002571A4
		internal bool AutoResolveMissingTypes
		{
			get
			{
				return this.m_AutoResolveMissingTypes;
			}
			set
			{
				this.m_AutoResolveMissingTypes = value;
			}
		}

		// Token: 0x17001548 RID: 5448
		// (get) Token: 0x06004D66 RID: 19814 RVA: 0x00258FAD File Offset: 0x002571AD
		// (set) Token: 0x06004D67 RID: 19815 RVA: 0x00258FB5 File Offset: 0x002571B5
		internal bool NoUpdate
		{
			get
			{
				return this.m_NoUpdate;
			}
			set
			{
				this.m_NoUpdate = value;
			}
		}

		// Token: 0x17001549 RID: 5449
		// (get) Token: 0x06004D68 RID: 19816 RVA: 0x00258FC0 File Offset: 0x002571C0
		// (set) Token: 0x06004D69 RID: 19817 RVA: 0x00259054 File Offset: 0x00257254
		internal SPSiteLookupProvider SiteLookupProvider
		{
			get
			{
				SPSiteLookupProvider spsiteLookupProvider = this.m_SiteLookupProvider;
				if (spsiteLookupProvider == null)
				{
					SPSiteMapDatabase siteMapDatabase = SPWebService.ContentService.SiteMapDatabase;
					if (siteMapDatabase != null)
					{
						spsiteLookupProvider = new SPSiteMapDatabaseSiteLookupProvider(siteMapDatabase);
					}
					else
					{
						spsiteLookupProvider = new SPConfigurationDatabaseSiteLookupProvider(this);
					}
					ULS.SendTraceTag(6616021U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "Initializing SPConfigurationDatabase.SPSiteLookupProvider to {0}", new object[] { spsiteLookupProvider.ToString() });
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (this.m_SiteLookupProvider == null)
						{
							this.m_SiteLookupProvider = spsiteLookupProvider;
						}
					}
				}
				return spsiteLookupProvider;
			}
			set
			{
				ULS.SendTraceTag(6616022U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "Setting SPConfigurationDatabase.SPSiteLookupProvider to {0} at {1}", new object[]
				{
					value,
					new StackTrace(true).ToString()
				});
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					this.m_SiteLookupProvider = value;
				}
			}
		}

		// Token: 0x1700154A RID: 5450
		// (get) Token: 0x06004D6A RID: 19818 RVA: 0x002590BC File Offset: 0x002572BC
		internal ISPSiteLookupProviderHostHeaderMultiUrl SiteLookupProviderMultiUrl
		{
			get
			{
				return this.SiteLookupProvider as ISPSiteLookupProviderHostHeaderMultiUrl;
			}
		}

		// Token: 0x06004D6B RID: 19819 RVA: 0x002590CC File Offset: 0x002572CC
		private static void EnsureCredentialsRegKey()
		{
			bool flag = false;
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSECredentials, true))
			{
				if (registryKey != null)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				using (SPServer.CreateRegistryKey(Registry.LocalMachine, SPUtilityInternal.VKEY_FPSECredentials))
				{
				}
			}
			flag = false;
			using (RegistryKey registryKey3 = Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEFarmCredentials, true))
			{
				if (registryKey3 != null)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				using (SPServer.CreateFarmAdminRegistryKey(Registry.LocalMachine, SPUtilityInternal.VKEY_FPSEFarmCredentials))
				{
				}
			}
		}

		// Token: 0x1700154B RID: 5451
		// (get) Token: 0x06004D6C RID: 19820 RVA: 0x00259198 File Offset: 0x00257398
		// (set) Token: 0x06004D6D RID: 19821 RVA: 0x0025919F File Offset: 0x0025739F
		internal static bool EverMadeChangesInThisProcess
		{
			get
			{
				return SPConfigurationDatabase.s_EverMadeChangesInThisProcess;
			}
			set
			{
				if (value && !SPConfigurationDatabase.s_EverMadeChangesInThisProcess)
				{
					SPConfigurationDatabase.s_EverMadeChangesInThisProcess = value;
				}
			}
		}

		// Token: 0x1700154C RID: 5452
		// (get) Token: 0x06004D6E RID: 19822 RVA: 0x002591B1 File Offset: 0x002573B1
		// (set) Token: 0x06004D6F RID: 19823 RVA: 0x002591B8 File Offset: 0x002573B8
		internal static bool FailedLastRefreshInThisProcess
		{
			get
			{
				return SPConfigurationDatabase.s_FailedLastRefreshInThisProcess;
			}
			set
			{
				SPConfigurationDatabase.s_FailedLastRefreshInThisProcess = value;
			}
		}

		// Token: 0x1700154D RID: 5453
		// (get) Token: 0x06004D70 RID: 19824 RVA: 0x002591C0 File Offset: 0x002573C0
		// (set) Token: 0x06004D71 RID: 19825 RVA: 0x002591C7 File Offset: 0x002573C7
		internal static bool AllowDerivedCollectionCacheBuild
		{
			get
			{
				return SPConfigurationDatabase.s_AllowDerivedCollectionCacheBuild;
			}
			set
			{
				SPConfigurationDatabase.s_AllowDerivedCollectionCacheBuild = value;
			}
		}

		// Token: 0x1700154E RID: 5454
		// (get) Token: 0x06004D72 RID: 19826 RVA: 0x002591D0 File Offset: 0x002573D0
		// (set) Token: 0x06004D73 RID: 19827 RVA: 0x00259273 File Offset: 0x00257473
		public new SPFarm Farm
		{
			get
			{
				SPFarm spfarm = this.m_Farm;
				if (spfarm == null)
				{
					Microsoft.SharePoint.Utilities.SPUtility.CheckFrameworkAndProcess();
					spfarm = (SPFarm)this.GetObject(null, Guid.Empty, typeof(SPFarm));
					if (spfarm == null)
					{
						ULS.SendTraceTag(943208545U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Monitorable, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Can not find farm object in configuration database", new object[0]) });
					}
					this.m_Farm = spfarm;
					if (spfarm != null && !SPConfigurationDatabase.s_InDatabaseProvision)
					{
						SPPerformanceCounterAgent spperformanceCounterAgent = SPPerformanceCounterAgent.Current;
						SPSiteCache.InitializeCacheInvalidators();
					}
				}
				return spfarm;
			}
			set
			{
				this.m_Farm = value;
			}
		}

		// Token: 0x06004D74 RID: 19828 RVA: 0x0025927C File Offset: 0x0025747C
		public SPPersistedObject GetObject(Guid id)
		{
			return this.GetObject(id, true, true);
		}

		// Token: 0x06004D75 RID: 19829 RVA: 0x00259287 File Offset: 0x00257487
		internal override bool UsesLoggedSqlSession()
		{
			return true;
		}

		// Token: 0x06004D76 RID: 19830 RVA: 0x0025928A File Offset: 0x0025748A
		internal override PCID GetAccessPerfCounter()
		{
			return PCID.ConfigDBAccess_Count;
		}

		// Token: 0x06004D77 RID: 19831 RVA: 0x00259291 File Offset: 0x00257491
		internal override uint GetAccessLogTag()
		{
			return 18374992U;
		}

		// Token: 0x06004D78 RID: 19832 RVA: 0x00259298 File Offset: 0x00257498
		internal void InitializeObjectCaches(SPPersistedObject obj, Guid id)
		{
			this.ObjectCache[id] = obj;
			SPConfigurationDatabase.s_ObjectCacheProvider.IncrementMemoryUpdateCounter();
			if (obj != null)
			{
				SPConfigurationDatabase.QualifiedObjectName qualifiedObjectName = new SPConfigurationDatabase.QualifiedObjectName(obj);
				if (this.NameCache[qualifiedObjectName] != obj.Id)
				{
					this.NameCache[qualifiedObjectName] = obj.Id;
					SPConfigurationDatabase.s_NameCacheProvider.IncrementMemoryUpdateCounter();
					return;
				}
			}
			else if (SPPersistedObjectCollectionCache.TrustDerivedCollectionCacheEnabled(this))
			{
				foreach (SPConfigurationDatabase.QualifiedObjectName qualifiedObjectName2 in this.NameCache.Keys)
				{
					if (this.NameCache[qualifiedObjectName2] == id)
					{
						ULSTraceLevel ulstraceLevel = ULSTraceLevel.Verbose;
						ULS.SendTraceTag(17945932U, ULSCat.msoulscat_WSS_ConfigCache, ulstraceLevel, "SPConfigurationDatabase.InitializeObjectCaches(): caching null object for id {0} and name {1}.", new object[] { id, qualifiedObjectName2 });
						this.NameCache[qualifiedObjectName2] = SPConfigurationDatabase.s_nullGuid;
						SPConfigurationDatabase.s_NameCacheProvider.IncrementMemoryUpdateCounter();
					}
				}
			}
		}

		// Token: 0x06004D79 RID: 19833 RVA: 0x002593A2 File Offset: 0x002575A2
		internal SPPersistedObject GetObject(Guid id, bool checkInMemoryCache, bool checkFileSystemCache)
		{
			return this.GetObject(id, checkInMemoryCache, checkFileSystemCache, true);
		}

		// Token: 0x06004D7A RID: 19834 RVA: 0x002593B0 File Offset: 0x002575B0
		internal SPPersistedObject GetObject(Guid id, bool checkInMemoryCache, bool checkFileSystemCache, bool checkDatabase)
		{
			SPPersistedObject sppersistedObject = null;
			SPCacheSLAAnalyzer spcacheSLAAnalyzer = new SPCacheSLAAnalyzer(SPCacheSLAAnalyzer.SLAType.Read);
			SPConfigurationDatabase.s_ObjectCacheProvider.IncrementMemoryCacheCounter();
			spcacheSLAAnalyzer.Enter(SPConfigurationDatabase.s_ObjectCacheProvider);
			SPPersistedObject sppersistedObject2 = null;
			if (this.ObjectCache.TryGetValue(id, out sppersistedObject2) && checkInMemoryCache)
			{
				if (sppersistedObject2 == null)
				{
					ULSTraceLevel ulstraceLevel = ULSTraceLevel.Verbose;
					ULS.SendTraceTag(17945933U, ULSCat.msoulscat_WSS_ConfigCache, ulstraceLevel, "SPConfigurationDatabase.GetObject(): returning cached null object for id {0}", new object[] { id });
				}
				sppersistedObject = sppersistedObject2;
				spcacheSLAAnalyzer.Exit(SPConfigurationDatabase.s_ObjectCacheProvider);
				return sppersistedObject;
			}
			if (checkFileSystemCache && ((ISPFileSystemCache)this.FileCache).Initialized && (sppersistedObject = this.FileCache[id]) != null)
			{
				SPConfigurationDatabase.s_ObjectCacheProvider.IncrementFileCacheCounter();
				bool flag = (!SPConfigurationDatabase.EverMadeChangesInThisProcess || !SPKillSwitch.IsActivated(SPConfigurationDatabase.s_SPEED_ConfigDB_tolerateMatchingMemoryAndFileVersionsInGetObjectExceptOnFailedRefreshKillSwitch, "01/30/2016", "tolerateMatchingMemoryAndFileVersionsInGetObjectExceptOnFailedRefresh")) && !SPConfigurationDatabase.FailedLastRefreshInThisProcess;
				if (sppersistedObject2 == null || sppersistedObject.Version > sppersistedObject2.Version || (sppersistedObject.Version == sppersistedObject2.Version && flag))
				{
					this.InitializeObjectCaches(sppersistedObject, id);
					spcacheSLAAnalyzer.Exit(SPConfigurationDatabase.s_ObjectCacheProvider);
					return sppersistedObject;
				}
				if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheForDeletedObjectFetch && SPPersistedObjectCollectionCache.TrustDerivedCollectionCacheEnabled(this) && !SPConfigurationDatabase.EverMadeChangesInThisProcess && SPPersistedObjectDerivedCollectionCache.CheckObjectExistsInCacheById(this, id) == TriState.False)
				{
					ULS.SendTraceTag(18958542U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPConfigurationDatabase.GetObject(): Skipping database query for object [{0}] since derived collection cache does not contain it.", new object[] { id });
					spcacheSLAAnalyzer.Exit(SPConfigurationDatabase.s_ObjectCacheProvider);
					return null;
				}
			}
			if (checkDatabase)
			{
				try
				{
					sppersistedObject = this.FetchObject(id);
					if (sppersistedObject == null)
					{
						ULS.SendTraceTag(1647929398U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "The configuration database was queried for a non-existent object with the id {0}. Most commonly, this is caused by removing an SPFeatureDefinition without writing upgrade code to remove references to the feature from each site. Callstack: {1}", new object[]
						{
							id.ToString(),
							Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium)
						});
					}
					this.InitializeObjectCaches(sppersistedObject, id);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17945934U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Monitorable, "SPConfigurationDatabase.GetObject: Encountered exception when fetching object [{0}]: {1}", new object[]
					{
						id.ToString(),
						ex
					});
					if (!SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
					{
						throw;
					}
				}
			}
			spcacheSLAAnalyzer.Exit(SPConfigurationDatabase.s_ObjectCacheProvider);
			return sppersistedObject;
		}

		// Token: 0x06004D7B RID: 19835 RVA: 0x002595F0 File Offset: 0x002577F0
		internal static void GetPerfCounters(out long configobjectMemoryReadCount, out long configobjectFileReadCount, out long configobjectDBReadCount, out long configcollectionMemoryReadCount, out long configcollectionFileReadCount, out long configcollectionDBReadCount, out long confignameMemoryReadCount, out long confignameFileReadCount, out long confignameDBReadCount, out long configobjectClearCount, out long configcollectionClearCount, out long configobjectMemoryUpdateCount, out long configobjectFileUpdateCount, out long configobjectDBUpdateCount, out long configcollectionMemoryUpdateCount, out long configcollectionFileUpdateCount, out long confignameMemoryUpdateCount, out long totalReadOperationCount, out long totalReadSLAOperationCount, out long totalWriteOperationCount, out long totalWriteSLAOperationCount)
		{
			configobjectMemoryReadCount = (configobjectFileReadCount = (configobjectDBReadCount = (configobjectClearCount = 0L)));
			configobjectMemoryUpdateCount = (configobjectFileUpdateCount = (configobjectDBUpdateCount = 0L));
			totalReadOperationCount = (totalReadSLAOperationCount = 0L);
			totalWriteOperationCount = (totalWriteSLAOperationCount = 0L);
			if (SPConfigurationDatabase.s_ObjectCacheProvider != null)
			{
				configobjectMemoryReadCount = SPConfigurationDatabase.s_ObjectCacheProvider.GetMemoryCacheCounter();
				configobjectFileReadCount = SPConfigurationDatabase.s_ObjectCacheProvider.GetFileCacheCounter();
				configobjectDBReadCount = SPConfigurationDatabase.s_ObjectCacheProvider.GetDBReadCounter();
				configobjectClearCount = SPConfigurationDatabase.s_ObjectCacheProvider.GetCacheClearCounter();
				configobjectMemoryUpdateCount = SPConfigurationDatabase.s_ObjectCacheProvider.GetMemoryUpdateCounter();
				configobjectFileUpdateCount = SPConfigurationDatabase.s_ObjectCacheProvider.GetFileUpdateCounter();
				configobjectDBUpdateCount = SPConfigurationDatabase.s_ObjectCacheProvider.GetDBUpdateCounter();
				totalReadOperationCount = SPConfigurationDatabase.s_ObjectCacheProvider.GetTotalReadOperationCounter();
				totalReadSLAOperationCount = SPConfigurationDatabase.s_ObjectCacheProvider.GetTotalSLAReadOperationCounter();
				totalWriteOperationCount = SPConfigurationDatabase.s_ObjectCacheProvider.GetTotalWriteOperationCounter();
				totalWriteSLAOperationCount = SPConfigurationDatabase.s_ObjectCacheProvider.GetTotalSLAWriteOperationCounter();
			}
			confignameMemoryReadCount = (confignameFileReadCount = (confignameDBReadCount = (confignameMemoryUpdateCount = 0L)));
			if (SPConfigurationDatabase.s_NameCacheProvider != null)
			{
				confignameMemoryReadCount = SPConfigurationDatabase.s_NameCacheProvider.GetMemoryCacheCounter();
				confignameFileReadCount = SPConfigurationDatabase.s_NameCacheProvider.GetFileCacheCounter();
				confignameDBReadCount = SPConfigurationDatabase.s_NameCacheProvider.GetDBReadCounter();
				confignameMemoryUpdateCount = SPConfigurationDatabase.s_NameCacheProvider.GetMemoryUpdateCounter();
			}
			SPPersistedObjectCollectionCache.GetPerfCounters(out configcollectionMemoryReadCount, out configcollectionFileReadCount, out configcollectionDBReadCount, out configcollectionClearCount, out configcollectionMemoryUpdateCount, out configcollectionFileUpdateCount);
		}

		// Token: 0x06004D7C RID: 19836 RVA: 0x0025973C File Offset: 0x0025793C
		internal static void IncrementCacheClearCount()
		{
			SPConfigurationDatabase.s_ObjectCacheProvider.IncrementCacheClearCounter();
		}

		// Token: 0x06004D7D RID: 19837 RVA: 0x00259748 File Offset: 0x00257948
		public SPPersistedObject GetObject(string name, Guid parentId, Type type)
		{
			Guid guid = Guid.Empty;
			SPConfigurationDatabase.QualifiedObjectName qualifiedObjectName;
			qualifiedObjectName.Parent = parentId;
			qualifiedObjectName.Class = type;
			qualifiedObjectName.Name = name;
			bool flag = !SPFarm.IsBeingCreated;
			SPConfigurationDatabase.s_NameCacheProvider.IncrementMemoryCacheCounter();
			if ((guid = this.NameCache[qualifiedObjectName]) != Guid.Empty)
			{
				if (guid == SPConfigurationDatabase.s_nullGuid)
				{
					return null;
				}
				SPPersistedObject @object = this.GetObject(guid);
				if (@object != null)
				{
					return @object;
				}
			}
			if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
			{
				bool flag2 = SPPersistedObjectCollectionCache.TrustDerivedCollectionCacheEnabled(this);
				bool flag3 = false;
				Guid? childIdByName = SPPersistedObjectDerivedCollectionCache.GetChildIdByName(this, parentId, type.GUID, name, out flag3);
				if (childIdByName != null)
				{
					guid = childIdByName.Value;
					if (flag2)
					{
						this.NameCache[qualifiedObjectName] = guid;
						SPConfigurationDatabase.s_NameCacheProvider.IncrementMemoryUpdateCounter();
					}
					return this.GetObject(guid);
				}
				flag2 = flag2 && flag3;
				flag = flag && flag2;
				if (flag2)
				{
					goto IL_0113;
				}
			}
			if ((guid = this.FetchId(qualifiedObjectName, out flag)) != Guid.Empty)
			{
				this.NameCache[qualifiedObjectName] = guid;
				SPConfigurationDatabase.s_NameCacheProvider.IncrementMemoryUpdateCounter();
				return this.GetObject(guid);
			}
			IL_0113:
			if (flag && !SPFarm.IsBeingCreated)
			{
				this.NameCache[qualifiedObjectName] = SPConfigurationDatabase.s_nullGuid;
				SPConfigurationDatabase.s_NameCacheProvider.IncrementMemoryUpdateCounter();
			}
			return null;
		}

		// Token: 0x06004D7E RID: 19838 RVA: 0x0025988E File Offset: 0x00257A8E
		internal long PutObject(SPPersistedObject obj, bool ensure)
		{
			this.AssertNoUpdate();
			return this.StoreObject(obj, true, ensure);
		}

		// Token: 0x06004D7F RID: 19839 RVA: 0x002598A0 File Offset: 0x00257AA0
		public void DeleteObject(SPPersistedObject obj)
		{
			this.AssertNoUpdate();
			int num = 0;
			SPConfigurationDatabase.EverMadeChangesInThisProcess = true;
			SPMonitoredScope spmonitoredScope2;
			SPMonitoredScope spmonitoredScope = (spmonitoredScope2 = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "DeleteObject: Deleting object [{0}].", new object[] { obj.Id }), TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
			{
				new SPCPUCycleCounter()
			}));
			try
			{
				num = ((obj.DependencyIds != null) ? obj.DependencyIds.Count : 0);
				this.DeleteObject(obj.Id);
			}
			finally
			{
				if (spmonitoredScope2 != null)
				{
					((IDisposable)spmonitoredScope2).Dispose();
				}
			}
			SPPersistedObjectStatisticsProvider.LogSPPersistedObjectStatistic(obj.Id, obj.GetType().GUID.ToString(), obj.Name, SPPersistedObjectOperation.DeleteObject, num, spmonitoredScope);
		}

		// Token: 0x06004D80 RID: 19840 RVA: 0x0025996C File Offset: 0x00257B6C
		private void AssertNoUpdate()
		{
			if (this.NoUpdate)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06004D81 RID: 19841 RVA: 0x0025997C File Offset: 0x00257B7C
		internal void FlushCache()
		{
			long num = (long)SPConstants.InvalidRowVersion;
			List<SPPersistedObject> list = null;
			List<Guid> list2 = null;
			DirectoryInfo directoryInfo = new DirectoryInfo(this.CachePath);
			if (!directoryInfo.Exists)
			{
				return;
			}
			ULS.SendTraceTag(17945935U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Flushing local config cache [{0}] and clearing the object caches.{1}", new object[]
			{
				this.CachePath,
				Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium)
			});
			foreach (FileInfo fileInfo in directoryInfo.GetFiles("*.xml"))
			{
				try
				{
					if (fileInfo.Exists)
					{
						if (SPConfigurationDatabaseDebuggingSettings.UseSPServerDeleteFileOrDirectoryForCacheFlush)
						{
							fileInfo.Refresh();
							SPServer.DeleteFileOrDirectory(fileInfo);
						}
						else
						{
							fileInfo.Delete();
						}
					}
				}
				catch
				{
				}
			}
			SPConfigurationDatabase.IncrementCacheClearCount();
			if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
			{
				SPPersistedObjectCollectionCache.Clear();
			}
			ULS.SendTraceTag(18932192U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Refreshing local config cache [{0}] after flush.", new object[] { this.CachePath });
			this.RefreshCache(0L, ref list, ref list2, ref num);
			if (!SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
			{
				SPPersistedObjectCollectionCache.Clear();
			}
		}

		// Token: 0x06004D82 RID: 19842 RVA: 0x00259A9C File Offset: 0x00257C9C
		internal bool RefreshAllConfigCache()
		{
			long num = (long)SPConstants.InvalidRowVersion;
			List<SPPersistedObject> list = null;
			List<Guid> list2 = null;
			if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
			{
				SPPersistedObjectCollectionCache.Clear();
			}
			return this.RefreshCache(0L, ref list, ref list2, ref num);
		}

		// Token: 0x06004D83 RID: 19843 RVA: 0x00259AD0 File Offset: 0x00257CD0
		internal static void InvalidateLocalConfigCache()
		{
			Guid guid = SPConfigurationDatabase.RegistryId;
			if (guid == Guid.Empty)
			{
				ULS.SendTraceTag(1681416504U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "The configuration database Id does not exist under registry of current version of sharepoint. Checking the registry of previous version.");
				guid = SPConfigurationDatabase3.RegistryId;
			}
			if (guid != Guid.Empty)
			{
				string text = SPAdministrationServiceUtilities.ConfigurationCacheDirectoryPath + guid.ToString() + "\\";
				DirectoryInfo directoryInfo = new DirectoryInfo(text);
				if (directoryInfo.Exists)
				{
					ULS.SendTraceTag(1681416505U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Removing local config cache [{0}].", new object[] { text });
					bool flag = false;
					try
					{
						SPServer.DeleteFileOrDirectory(directoryInfo);
						flag = true;
					}
					catch (IOException ex)
					{
						ULS.SendTraceTag(6693147U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Failed to remove local config cache [{0}]: {1}", new object[] { text, ex });
					}
					if (!flag)
					{
						try
						{
							SPServer.EmptyFileOrDirectory(directoryInfo);
						}
						catch (IOException ex2)
						{
							ULS.SendTraceTag(6693148U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Failed to empty local config cache [{0}]: {1}", new object[] { text, ex2 });
							throw;
						}
					}
					SPServer.CreateDirectory(text, SPAclGroupAccessLevel.WSSWPG_ReadExecute);
					ULS.SendTraceTag(6693149U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Removed local config cache [{0}].", new object[] { text });
				}
				else
				{
					ULS.SendTraceTag(1681416545U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Local config cache [{0}] does not exist.", new object[] { text });
				}
			}
			else
			{
				ULS.SendTraceTag(1681416546U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Can't find configuration database Id in the registry. SharePoint is not installed on this server. Can't remove local config cache.");
			}
			if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
			{
				SPPersistedObjectDerivedCollectionCache.DeleteCollectionCacheFiles();
			}
		}

		// Token: 0x06004D84 RID: 19844 RVA: 0x00259C7C File Offset: 0x00257E7C
		internal void InvalidateConfigCache(bool enableCaching)
		{
			this.InvalidateConfigCache(enableCaching, true);
		}

		// Token: 0x06004D85 RID: 19845 RVA: 0x00259C88 File Offset: 0x00257E88
		internal void InvalidateConfigCache(bool enableCaching, bool invalidateFileCache)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(this.CachePath);
			if (invalidateFileCache)
			{
				if (directoryInfo.Exists)
				{
					ULS.SendTraceTag(1681416547U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Removing local config cache [{0}] and clearing the object caches.{1}", new object[]
					{
						this.CachePath,
						invalidateFileCache ? Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium) : string.Empty
					});
					this.SetCacheState(false);
					int num = 0;
					foreach (FileInfo fileInfo in directoryInfo.GetFiles())
					{
						if (SPConfigurationDatabaseDebuggingSettings.UseSPServerDeleteFileOrDirectoryForCacheFlush)
						{
							fileInfo.Refresh();
							SPServer.DeleteFileOrDirectory(fileInfo);
						}
						else
						{
							try
							{
								fileInfo.Delete();
							}
							catch
							{
							}
						}
						num++;
					}
					ULS.SendTraceTag(6693150U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Removed local config cache [{0}] and cleared {1} object caches.", new object[] { this.CachePath, num });
				}
				else
				{
					SPServer.CreateDirectory(this.CachePath, SPAclGroupAccessLevel.WSSWPG_ReadExecute);
				}
				if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
				{
					SPPersistedObjectDerivedCollectionCache.DeleteCollectionCacheFiles();
				}
			}
			else if (!directoryInfo.Exists && SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
			{
				SPServer.CreateDirectory(this.CachePath, SPAclGroupAccessLevel.WSSWPG_ReadExecute);
			}
			SPPersistedObjectCollectionCache.Clear(invalidateFileCache);
			SPConfigurationDatabase.IncrementCacheClearCount();
			this.FileCache.Initialize(this);
			this.ObjectCache.Clear();
			this.NameCache.Clear();
			if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
			{
				SPPersistedObjectDerivedCollectionCache.ClearDerivedMemoryCaches();
			}
			this.m_LastCacheRefresh = 0L;
			this.SetCacheState(enableCaching);
		}

		// Token: 0x06004D86 RID: 19846 RVA: 0x00259E08 File Offset: 0x00258008
		internal void RefreshObjectCacheFromDisk()
		{
			ICollection<Guid> keys = this.ObjectCache.Keys;
			foreach (Guid guid in keys)
			{
				this.GetObject(guid, false, true);
			}
		}

		// Token: 0x06004D87 RID: 19847 RVA: 0x00259E60 File Offset: 0x00258060
		internal void InvalidateSiteLookupCache(bool initializeOnly)
		{
			ULS.SendTraceTag(6304776U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "Entering InvalidateSiteLookupCache: initializeOnly={0}.", new object[] { initializeOnly });
			SPSiteFileSystemCache spsiteFileSystemCache = new SPSiteFileSystemCache();
			spsiteFileSystemCache.Initialize();
			spsiteFileSystemCache.InvalidateCache(initializeOnly);
			ULS.SendTraceTag(6304777U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "Finished InvalidateSiteLookupCache.");
		}

		// Token: 0x06004D88 RID: 19848 RVA: 0x00259EC0 File Offset: 0x002580C0
		public bool RefreshCache()
		{
			long num = (long)SPConstants.InvalidRowVersion;
			List<SPPersistedObject> list = null;
			List<Guid> list2 = null;
			return this.RefreshCache((long)SPConstants.InvalidRowVersion, ref list, ref list2, ref num);
		}

		// Token: 0x06004D89 RID: 19849 RVA: 0x00259EEC File Offset: 0x002580EC
		internal bool RefreshCacheWithoutDerivedCollectionCacheBuild()
		{
			long num = (long)SPConstants.InvalidRowVersion;
			List<SPPersistedObject> list = null;
			List<Guid> list2 = null;
			SPConfigurationDatabase.RefreshCacheFlags refreshCacheFlags = SPConfigurationDatabase.RefreshCacheFlags.SkipDerivedCollectionCacheBuild;
			return this.RefreshCache((long)SPConstants.InvalidRowVersion, refreshCacheFlags, ref list, ref list2, ref num);
		}

		// Token: 0x06004D8A RID: 19850 RVA: 0x00259F20 File Offset: 0x00258120
		internal void RefreshCacheWhileFailedLastRefreshInThisProcess()
		{
			int num = 0;
			do
			{
				this.RefreshCache();
			}
			while (SPConfigurationDatabase.FailedLastRefreshInThisProcess && ++num < SPConstants.MaxFileAccessAttempts);
			if (num == SPConstants.MaxFileAccessAttempts && SPConfigurationDatabase.FailedLastRefreshInThisProcess)
			{
				ULS.SendTraceTag(18679619U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "Too many attempts [{0}] in RefreshCacheWhileFailedLastRefreshInThisProcess -- continuing with potentially stale data. Stack trace: {1}", new object[]
				{
					num,
					Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium)
				});
			}
		}

		// Token: 0x06004D8B RID: 19851 RVA: 0x00259F90 File Offset: 0x00258190
		internal bool FullRefreshCacheWithCheckExistingEntries()
		{
			long num = (long)SPConstants.InvalidRowVersion;
			List<SPPersistedObject> list = null;
			List<Guid> list2 = null;
			SPConfigurationDatabase.RefreshCacheFlags refreshCacheFlags = SPConfigurationDatabase.RefreshCacheFlags.FullRefresh | SPConfigurationDatabase.RefreshCacheFlags.CheckExistingObjectCacheEntries;
			return this.RefreshCache(0L, refreshCacheFlags, ref list, ref list2, ref num);
		}

		// Token: 0x06004D8C RID: 19852 RVA: 0x00259FC0 File Offset: 0x002581C0
		internal bool RefreshCache(long currentVersionOverride, ref List<SPPersistedObject> newObjects, ref List<Guid> deletedObjects, ref long newestObjectVersion)
		{
			SPConfigurationDatabase.RefreshCacheFlags refreshCacheFlags = SPConfigurationDatabase.RefreshCacheFlags.None;
			if (!SPConfigurationDatabase.AllowDerivedCollectionCacheBuild)
			{
				refreshCacheFlags |= SPConfigurationDatabase.RefreshCacheFlags.SkipDerivedCollectionCacheBuild;
			}
			if (currentVersionOverride == 0L)
			{
				refreshCacheFlags |= SPConfigurationDatabase.RefreshCacheFlags.FullRefresh;
			}
			return this.RefreshCache(currentVersionOverride, refreshCacheFlags, ref newObjects, ref deletedObjects, ref newestObjectVersion);
		}

		// Token: 0x06004D8D RID: 19853 RVA: 0x00259FF0 File Offset: 0x002581F0
		internal bool RefreshCache(long currentVersionOverride, SPConfigurationDatabase.RefreshCacheFlags refreshCacheFlags, ref List<SPPersistedObject> newObjects, ref List<Guid> deletedObjects, ref long newestObjectVersion)
		{
			if (!this.ObjectCache.Enabled && !this.NameCache.Enabled && !this.FileCache.Enabled)
			{
				ULS.SendTraceTag(4286113U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Config caches disabled.  Skipping cache refresh.", new object[] { this.CachePath });
				return false;
			}
			if (SPThreadContext.Get(SPConfigurationDatabase.s_RecursionTestString) != null)
			{
				ULS.SendTraceTag(4286114U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Skipping recursive call to SPConfigurationDatabase.RefreshCache.", new object[] { this.CachePath });
				return false;
			}
			bool flag = !refreshCacheFlags.HasFlag(SPConfigurationDatabase.RefreshCacheFlags.SkipDerivedCollectionCacheBuild);
			bool flag2 = refreshCacheFlags.HasFlag(SPConfigurationDatabase.RefreshCacheFlags.SkipSetFlagOnFailure);
			bool flag3 = refreshCacheFlags.HasFlag(SPConfigurationDatabase.RefreshCacheFlags.CheckExistingObjectCacheEntries);
			bool flag4 = refreshCacheFlags.HasFlag(SPConfigurationDatabase.RefreshCacheFlags.FullRefresh);
			if (flag3 && flag4 && SPConfigurationDatabaseDebuggingSettings.DeleteUnknownObjectFilesInCollectionCacheRefresh)
			{
				refreshCacheFlags |= SPConfigurationDatabase.RefreshCacheFlags.SkipTombstoneFetch;
			}
			try
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int i = 0;
				SPMonitoredScope spmonitoredScope2;
				SPMonitoredScope spmonitoredScope = (spmonitoredScope2 = new SPMonitoredScope(TaggingUtilities.ReserveTag(18127008U), ULSCat.msoulscat_WSS_ConfigCache, TraceSeverity.Medium, string.Format(CultureInfo.InvariantCulture, "RefreshCache: Refreshing the cache, refreshCacheFlags=[{0}] currentVersionOverride=[{1}],", new object[] { refreshCacheFlags, currentVersionOverride }), new ISPScopedPerformanceMonitor[]
				{
					new SPCPUCycleCounter()
				}));
				try
				{
					SPThreadContext.Set(SPConfigurationDatabase.s_RecursionTestString, new object());
					newestObjectVersion = (long)SPConstants.InvalidRowVersion;
					bool flag5 = currentVersionOverride == 0L && !flag3;
					while (i < SPConstants.MaxFileAccessAttempts)
					{
						try
						{
							using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
							{
								DirectoryInfo directoryInfo = new DirectoryInfo(this.CachePath);
								if (!directoryInfo.Exists)
								{
									SPServer.CreateDirectory(this.CachePath, SPAclGroupAccessLevel.WSSWPG_ReadExecute);
								}
								FileInfo fileInfo = new FileInfo(this.CacheIniPath);
								using (FileStream fileStream = fileInfo.Open(FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))
								{
									long num4 = 0L;
									using (StreamReader streamReader = new StreamReader(fileStream))
									{
										ULS.SendTraceTag(17945936U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Lock acquired (if needed), refreshing config file system cache. Stack trace: {0}", new object[] { Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium) });
										string text = streamReader.ReadLine();
										if (text != null)
										{
											try
											{
												num4 = long.Parse(text, NumberFormatInfo.InvariantInfo);
											}
											catch (OverflowException)
											{
												ULS.SendTraceTag(4286115U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Corrupt cache.ini detected.  Dumping the config cache.");
												num4 = 0L;
											}
											catch (FormatException)
											{
												ULS.SendTraceTag(4286144U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Corrupt cache.ini detected.  Dumping the config cache.");
												num4 = 0L;
											}
										}
										this.m_LastCacheRefresh = num4;
										if (currentVersionOverride != (long)SPConstants.InvalidRowVersion)
										{
											num4 = Math.Min(num4, currentVersionOverride);
										}
										SPPersistedObjectDerivedCollectionCacheState sppersistedObjectDerivedCollectionCacheState = null;
										if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
										{
											if (flag4 || flag5 || !SPPersistedObjectDerivedCollectionCache.ReadFromFile(out sppersistedObjectDerivedCollectionCacheState) || sppersistedObjectDerivedCollectionCacheState == null)
											{
												if (flag)
												{
													num4 = 0L;
													ULS.SendTraceTag(18127009U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "No valid derived collection cache is present. Performing full collection cache rebuild. {0}", new object[] { Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable) });
												}
											}
											else
											{
												num4 = Math.Min(num4, sppersistedObjectDerivedCollectionCacheState.ConfigVersion);
											}
										}
										if (newObjects == null)
										{
											newObjects = new List<SPPersistedObject>();
										}
										List<Guid> list = new List<Guid>();
										List<Guid> list2 = new List<Guid>();
										if (deletedObjects == null)
										{
											deletedObjects = new List<Guid>();
										}
										List<Guid> list3 = new List<Guid>();
										Dictionary<Guid, List<Guid>> dictionary = new Dictionary<Guid, List<Guid>>();
										Dictionary<Guid, List<Guid>> dictionary2 = new Dictionary<Guid, List<Guid>>();
										List<Tuple<Guid, long>> list4 = new List<Tuple<Guid, long>>();
										SPPersistedObjectClassDictionary sppersistedObjectClassDictionary = null;
										SqlParameter sqlParameter;
										using (SqlDataReader sqlDataReader = this.FetchNewObjectsFromDatabase(num4, refreshCacheFlags, out sqlParameter))
										{
											if (!sqlDataReader.HasRows)
											{
												sqlDataReader.Close();
												if ((int)sqlParameter.Value == 1)
												{
													ULS.SendTraceTag(846035300U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "The configuration cache on the local machine is newer than the object store in the database.  This may occur when the configuration database has been restored to the previous version.  To resolve this, the configuration filesystem cache will be flushed and rebuilt.");
													fileStream.Close();
													if (SPConfigurationDatabaseDebuggingSettings.ClearRecursionGuardForFutureCache)
													{
														SPThreadContext.Set(SPConfigurationDatabase.s_RecursionTestString, null);
													}
													return this.RefreshAllConfigCache();
												}
												ULS.SendTraceTag(18679620U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "RefreshCache - Successful refresh: Early exit since there were no changes since cache version [{0}].", new object[] { num4 }));
												return false;
											}
											else
											{
												byte[] array = new byte[8];
												sqlDataReader.Read();
												sqlDataReader.GetBytes(0, 0L, array, 0, 8);
												foreach (byte b in array)
												{
													newestObjectVersion = (newestObjectVersion << 8) | (long)((ulong)b);
												}
												if (sqlDataReader.NextResult() && sqlDataReader.HasRows)
												{
													while (sqlDataReader.Read())
													{
														SPPersistedObject @object = this.GetObject(sqlDataReader);
														if (@object != null)
														{
															if (!SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh && (flag5 || @object.Version > this.m_LastCacheRefresh))
															{
																this.FileCache[@object.Id] = @object;
																SPConfigurationDatabase.s_ObjectCacheProvider.IncrementFileUpdateCounter();
																this.ObjectCache.Invalidate(@object.Id, "Object Changed During Refresh");
																SPConfigurationDatabase.QualifiedObjectName qualifiedObjectName = new SPConfigurationDatabase.QualifiedObjectName(@object);
																this.NameCache[qualifiedObjectName] = @object.Id;
																SPConfigurationDatabase.s_NameCacheProvider.IncrementMemoryUpdateCounter();
															}
															newObjects.Add(@object);
															list.Add(@object.Id);
															list2.Add(@object.ParentId);
															num++;
														}
														else
														{
															Guid guid = sqlDataReader.GetGuid(0);
															this.ObjectCache.Remove(guid);
															this.FileCache.Remove(guid);
														}
													}
												}
												if (sqlDataReader.NextResult() && sqlDataReader.HasRows)
												{
													while (sqlDataReader.Read())
													{
														Guid guid2 = sqlDataReader.GetGuid(0);
														if (!SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
														{
															this.ObjectCache.Invalidate(guid2, "Dependant Object Changed");
															this.FileCache.Invalidate(guid2, "Dependant Object Changed");
														}
														list3.Add(guid2);
														num2++;
														if (this.SupportsObjectIdInDependencies)
														{
															Guid guid3 = sqlDataReader.GetGuid(1);
															List<Guid> list5 = null;
															if (!dictionary.TryGetValue(guid3, out list5))
															{
																list5 = new List<Guid>();
																dictionary[guid3] = list5;
															}
															list5.Add(guid2);
														}
													}
													if (this.SupportsObjectIdInDependencies)
													{
														foreach (Guid guid4 in dictionary.Keys)
														{
															ULS.SendTraceTag(17429766U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "{0} Dependant objects refreshed because of {1}", new object[]
															{
																dictionary[guid4].Count,
																guid4
															});
														}
													}
												}
												if (sqlDataReader.NextResult() && sqlDataReader.HasRows)
												{
													while (sqlDataReader.Read())
													{
														if (!sqlDataReader.IsDBNull(0))
														{
															Guid guid5 = sqlDataReader.GetGuid(0);
															long num5 = 0L;
															if (num4 < this.m_LastCacheRefresh)
															{
																byte[] array3 = new byte[8];
																sqlDataReader.GetBytes(1, 0L, array3, 0, 8);
																foreach (byte b2 in array3)
																{
																	num5 = (num5 << 8) | (long)((ulong)b2);
																}
															}
															if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
															{
																list4.Add(new Tuple<Guid, long>(guid5, num5));
															}
															else if (flag5 || num5 == 0L || num5 > this.m_LastCacheRefresh)
															{
																this.FileCache.Remove(guid5);
																this.ObjectCache.Remove(guid5);
															}
															deletedObjects.Add(guid5);
															num3++;
														}
													}
												}
												if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh && this.SupportsConfigCollectionCache && sqlDataReader.NextResult() && sqlDataReader.HasRows)
												{
													sppersistedObjectClassDictionary = new SPPersistedObjectClassDictionary();
													if (!sppersistedObjectClassDictionary.InitializeFromReader(sqlDataReader))
													{
														sppersistedObjectClassDictionary = null;
													}
												}
												if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh && this.SupportsConfigCollectionCache && sqlDataReader.NextResult() && sqlDataReader.HasRows)
												{
													while (sqlDataReader.Read())
													{
														Guid guid6 = sqlDataReader.GetGuid(0);
														List<Guid> list6 = null;
														if (!dictionary2.TryGetValue(guid6, out list6))
														{
															list6 = new List<Guid>();
															dictionary2[guid6] = list6;
														}
														if (!sqlDataReader.IsDBNull(1))
														{
															Guid guid7 = sqlDataReader.GetGuid(1);
															list6.Add(guid7);
														}
													}
												}
											}
										}
										if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
										{
											if (!this.SupportsConfigCollectionCache)
											{
												using (SqlCommand sqlCommand = new SqlCommand("\r\n                                                        SELECT\r\n                                                            Objects.Id AS DependantId, Dependencies.ObjectId\r\n                                                        FROM\r\n                                                            Objects\r\n                                                        LEFT OUTER JOIN \r\n                                                            Dependencies\r\n                                                        ON \r\n                                                            Objects.Id = Dependencies.DependantId\r\n                                                        WHERE\r\n                                                            Objects.Version > @NewestCachedVersion"))
												{
													sqlCommand.Parameters.AddWithValue("@NewestCachedVersion", num4);
													using (SqlDataReader sqlDataReader2 = base.SqlSession.ExecuteReader(sqlCommand))
													{
														while (sqlDataReader2.Read())
														{
															Guid guid8 = sqlDataReader2.GetGuid(0);
															List<Guid> list7 = null;
															if (!dictionary2.TryGetValue(guid8, out list7))
															{
																list7 = new List<Guid>();
																dictionary2[guid8] = list7;
															}
															if (!sqlDataReader2.IsDBNull(1))
															{
																Guid guid9 = sqlDataReader2.GetGuid(1);
																list7.Add(guid9);
															}
														}
													}
												}
											}
											if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
											{
												foreach (SPPersistedObject sppersistedObject in newObjects)
												{
													if (flag5 || sppersistedObject.Version > this.m_LastCacheRefresh || (flag3 && this.FileCache.GetVersion(sppersistedObject.Id) != sppersistedObject.Version))
													{
														this.FileCache[sppersistedObject.Id] = sppersistedObject;
														SPConfigurationDatabase.s_ObjectCacheProvider.IncrementFileUpdateCounter();
													}
													this.ObjectCache.Invalidate(sppersistedObject.Id, "Object Changed During Refresh");
													SPConfigurationDatabase.QualifiedObjectName qualifiedObjectName2 = new SPConfigurationDatabase.QualifiedObjectName(sppersistedObject);
													this.NameCache[qualifiedObjectName2] = sppersistedObject.Id;
													SPConfigurationDatabase.s_NameCacheProvider.IncrementMemoryUpdateCounter();
												}
												foreach (Guid guid10 in list3)
												{
													if (!SPConfigurationDatabaseDebuggingSettings.MinimalDependentObjectRefresh)
													{
														this.FileCache.Invalidate(guid10, "Dependant Object Changed");
													}
													this.ObjectCache.Invalidate(guid10, "Dependant Object Changed");
												}
												foreach (Tuple<Guid, long> tuple in list4)
												{
													Guid item = tuple.Item1;
													long item2 = tuple.Item2;
													if (flag5 || item2 == 0L || item2 > this.m_LastCacheRefresh || (flag3 && this.FileCache.GetVersion(item) != 0L))
													{
														this.FileCache.Remove(item);
														if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
														{
															this.InitializeObjectCaches(null, item);
														}
														else
														{
															this.ObjectCache.Remove(item);
														}
													}
												}
											}
											if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh && this.FileCache.ISPFSCache.Initialized)
											{
												if (sppersistedObjectClassDictionary == null)
												{
													sppersistedObjectClassDictionary = new SPPersistedObjectClassDictionary();
													if (!sppersistedObjectClassDictionary.Initialize(this))
													{
														ULS.SendTraceTag(17945937U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPConfigurationDatabase:RefreshCache: Failed update of the persisted class dictionary. {0}", new object[] { Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High) });
														if (sppersistedObjectDerivedCollectionCacheState != null && sppersistedObjectDerivedCollectionCacheState.ClassDict != null)
														{
															sppersistedObjectClassDictionary.InitializeFromDictionary(sppersistedObjectDerivedCollectionCacheState.ClassDict);
														}
													}
												}
												try
												{
													if (sppersistedObjectDerivedCollectionCacheState != null || flag)
													{
														SPPersistedObjectDerivedCollectionCache.Update(this, this.FileCache, sppersistedObjectDerivedCollectionCacheState, sppersistedObjectClassDictionary.Classes, newestObjectVersion, refreshCacheFlags, newObjects, deletedObjects, dictionary, dictionary2);
													}
												}
												catch (Exception ex)
												{
													ULS.SendTraceTag(17945938U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPConfigurationDatabase:RefreshCache: Failed updating the persisted derived collection cache. {0}", new object[] { ex.ToString() });
													if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
													{
														throw;
													}
												}
												if (this.m_ObjectCacheWatcher != null)
												{
													this.m_ObjectCacheWatcher.ProcessQueuedOperationsInternal(true);
												}
											}
										}
										SPConfigurationDatabase.FailedLastRefreshInThisProcess = false;
										if (newestObjectVersion != num4)
										{
											if (newestObjectVersion != this.m_LastCacheRefresh)
											{
												ULS.SendTraceTag(18679621U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "RefreshCache - Successful refresh: Old cache version [{0}], new cache version [{1}], changes fetched since [{2}]", new object[] { this.m_LastCacheRefresh, newestObjectVersion, num4 }));
												fileStream.Position = 0L;
												using (StreamWriter streamWriter = new StreamWriter(fileStream))
												{
													streamWriter.WriteLine(newestObjectVersion.ToString(NumberFormatInfo.InvariantInfo));
													streamWriter.Flush();
												}
												this.m_LastCacheRefresh = newestObjectVersion;
											}
											else
											{
												ULS.SendTraceTag(18679622U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "RefreshCache - Successful refresh: No changes since cache version [{0}], but changes since [{1}] were fetched by request.", new object[] { this.m_LastCacheRefresh, num4 }));
											}
											int num6 = num + num2 + num3;
											if (num6 > 0)
											{
												SPPersistedObjectStatisticsProvider.LogSPPersistedObjectStatistic(Guid.Empty, Guid.Empty.ToString(), string.Empty, SPPersistedObjectOperation.RefreshCache, num6, spmonitoredScope);
											}
											ULS.SendTraceTag(7873374U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "RefreshCache - Number of objects updated {0}, dependent objects refreshed {1}", new object[] { num6, num2 }));
											foreach (Guid guid11 in list3)
											{
												ULS.SendTraceTag(17945939U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "RefreshCache - dependent object [{0}]", new object[] { guid11 }));
											}
											return true;
										}
										ULS.SendTraceTag(18679623U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "RefreshCache - Successful refresh: No changes since cache version [{0}], though we did not exit early.", new object[] { this.m_LastCacheRefresh }));
									}
								}
								break;
							}
						}
						catch (IOException ex2)
						{
							ULS.SendTraceTag(947417463U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "IOException in RefreshCache. Try # {0}. Retrying. Exception message :{1}", new object[] { i, ex2.Message });
							Thread.Sleep(SPServer.GetDelay(i));
						}
						catch (Exception ex3)
						{
							ULS.SendTraceTag(947417464U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Exception in RefreshCache. Exception message :{0}", new object[] { ex3.Message });
							this.HandleRefreshCacheFailure(i, ex3, flag2);
							throw;
						}
						i++;
					}
				}
				finally
				{
					if (spmonitoredScope2 != null)
					{
						((IDisposable)spmonitoredScope2).Dispose();
					}
				}
				if (i >= SPConstants.MaxFileAccessAttempts)
				{
					this.HandleRefreshCacheFailure(i, null, flag2);
				}
			}
			finally
			{
				SPThreadContext.Set(SPConfigurationDatabase.s_RecursionTestString, null);
			}
			return false;
		}

		// Token: 0x06004D8E RID: 19854 RVA: 0x0025B014 File Offset: 0x00259214
		internal void HandleRefreshCacheFailure(int attempt, Exception e, bool skipSetFlagOnFailure)
		{
			ULS.SendTraceTag(18679624U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "RefreshCache exiting with failure after [{0}] consecutive IOExceptions. Final exception (if not IOException): {1}", new object[] { attempt, e });
			if (!SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
			{
				if (e != null)
				{
					ULS.SendTraceTag(17945940U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "Unexpected exception [{0}] in RefreshCache -- flushing in-memory config caches.", new object[] { e });
				}
				else
				{
					ULS.SendTraceTag(8183836U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "Too many IOExceptions [{0}] in RefreshCache -- flushing in-memory config caches.", new object[] { attempt });
				}
				this.InvalidateConfigCache(true, false);
				SPPersistedObjectCollectionCache.Clear(false);
				return;
			}
			if (!skipSetFlagOnFailure)
			{
				ULS.SendTraceTag(18679625U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "Too many IOExceptions [{0}] in RefreshCache -- setting FailedLastRefreshInThisProcess to true.", new object[] { attempt });
				SPConfigurationDatabase.FailedLastRefreshInThisProcess = true;
			}
		}

		// Token: 0x06004D8F RID: 19855 RVA: 0x0025B0E0 File Offset: 0x002592E0
		internal void InvalidateNameCache(SPPersistedObject obj)
		{
			this.NameCache.Invalidate(new SPConfigurationDatabase.QualifiedObjectName(obj));
		}

		// Token: 0x06004D90 RID: 19856 RVA: 0x0025B0F4 File Offset: 0x002592F4
		internal void InvalidateNameCacheById(Guid id)
		{
			foreach (SPConfigurationDatabase.QualifiedObjectName qualifiedObjectName in this.NameCache.Keys)
			{
				if (this.NameCache[qualifiedObjectName] == id)
				{
					this.NameCache.Invalidate(qualifiedObjectName);
					return;
				}
			}
		}

		// Token: 0x06004D91 RID: 19857 RVA: 0x0025B14A File Offset: 0x0025934A
		internal bool InvalidateCache(Guid id)
		{
			return this.ObjectCache.Invalidate(id, "None");
		}

		// Token: 0x06004D92 RID: 19858 RVA: 0x0025B15D File Offset: 0x0025935D
		internal void InvalidateFarmCache()
		{
			this.m_Farm = null;
		}

		// Token: 0x06004D93 RID: 19859 RVA: 0x0025B166 File Offset: 0x00259366
		public SPSiteLookupInfo LookupSite(SPWebApplication application, string sitePath)
		{
			return this.SiteLookupProvider.LookupSite(application, sitePath);
		}

		// Token: 0x06004D94 RID: 19860 RVA: 0x0025B175 File Offset: 0x00259375
		public SPSiteLookupInfo LookupSite(Guid siteId)
		{
			return this.SiteLookupProvider.LookupSite(siteId);
		}

		// Token: 0x06004D95 RID: 19861 RVA: 0x0025B183 File Offset: 0x00259383
		public SPSiteMultiUrlLookupInfo LookupHostHeaderSiteInfo(string hostHeaderSiteName)
		{
			return this.SiteLookupProvider.LookupHostHeaderSiteInfo(hostHeaderSiteName);
		}

		// Token: 0x06004D96 RID: 19862 RVA: 0x0025B191 File Offset: 0x00259391
		internal SPSiteMultiUrlLookupInfo LookUpHostHeaderSiteIdAndZone(string hostHeaderAndPath, SPHostHeaderSiteUriScheme scheme)
		{
			return this.SiteLookupProviderMultiUrl.LookupHostHeaderSiteIdAndZone(hostHeaderAndPath, scheme);
		}

		// Token: 0x06004D97 RID: 19863 RVA: 0x0025B1A0 File Offset: 0x002593A0
		public SPSiteMultiUrlLookupInfo LookupAppSiteDomainPrefixSiteIdAndZone(string appSiteDomainPrefix, SPHostHeaderSiteUriScheme scheme)
		{
			return this.SiteLookupProvider.LookupAppSiteDomainPrefixSiteIdAndZone(appSiteDomainPrefix, scheme);
		}

		// Token: 0x06004D98 RID: 19864 RVA: 0x0025B1B0 File Offset: 0x002593B0
		internal ArrayList GetDeletedSites(SPWebApplication application, string sitePath, int rowLimit)
		{
			ISPSiteLookupProviderRecycleBin ispsiteLookupProviderRecycleBin = this.SiteLookupProvider as ISPSiteLookupProviderRecycleBin;
			if (ispsiteLookupProviderRecycleBin != null && ispsiteLookupProviderRecycleBin.IsRecycleBinEnabled())
			{
				return ispsiteLookupProviderRecycleBin.LookupDeletedSites(application, sitePath, rowLimit);
			}
			return null;
		}

		// Token: 0x06004D99 RID: 19865 RVA: 0x0025B1E0 File Offset: 0x002593E0
		internal ArrayList GetDeletedSites(SPWebApplication application, Guid subscriptionId, string strPathLike, DateTime deletionTimeFrom, DateTime deletionTimeTo, Guid siteId, int rowLimit)
		{
			ISPSiteLookupProviderRecycleBin ispsiteLookupProviderRecycleBin = this.SiteLookupProvider as ISPSiteLookupProviderRecycleBin;
			if (ispsiteLookupProviderRecycleBin != null && ispsiteLookupProviderRecycleBin.IsRecycleBinEnabled())
			{
				return ispsiteLookupProviderRecycleBin.LookupDeletedSitesByQuery(application, subscriptionId, strPathLike, deletionTimeFrom, deletionTimeTo, siteId, rowLimit);
			}
			return null;
		}

		// Token: 0x06004D9A RID: 19866 RVA: 0x0025B218 File Offset: 0x00259418
		internal ArrayList GetDeletedSites(SPWebApplication application, Guid siteId, int rowLimit)
		{
			ISPSiteLookupProviderRecycleBin ispsiteLookupProviderRecycleBin = this.SiteLookupProvider as ISPSiteLookupProviderRecycleBin;
			if (ispsiteLookupProviderRecycleBin != null && ispsiteLookupProviderRecycleBin.IsRecycleBinEnabled())
			{
				return ispsiteLookupProviderRecycleBin.LookupDeletedSitesBySiteId(application, siteId, rowLimit);
			}
			return null;
		}

		// Token: 0x06004D9B RID: 19867 RVA: 0x0025B247 File Offset: 0x00259447
		internal SPDeletedSiteLookupInfo GetDeletedSite(SPContentDatabase db, Guid siteId)
		{
			return this.GetDeletedSite(db, siteId, null);
		}

		// Token: 0x06004D9C RID: 19868 RVA: 0x0025B252 File Offset: 0x00259452
		internal SPDeletedSiteLookupInfo GetDeletedSite(SPContentDatabase db, Guid siteId, SPDatabase sitemapProviderDb)
		{
			return this.GetDeletedSite(db, siteId, null, db.WebApplication);
		}

		// Token: 0x06004D9D RID: 19869 RVA: 0x0025B264 File Offset: 0x00259464
		internal SPDeletedSiteLookupInfo GetDeletedSite(SPContentDatabase db, Guid siteId, SPDatabase sitemapProviderDb, SPWebApplication application)
		{
			ISPSiteLookupProviderRecycleBin ispsiteLookupProviderRecycleBin = this.GetSiteLookupProvider(sitemapProviderDb) as ISPSiteLookupProviderRecycleBin;
			if (ispsiteLookupProviderRecycleBin != null && ispsiteLookupProviderRecycleBin.IsRecycleBinEnabled())
			{
				return ispsiteLookupProviderRecycleBin.LookupDeletedSite(application, db.Id, siteId);
			}
			return null;
		}

		// Token: 0x06004D9E RID: 19870 RVA: 0x0025B29A File Offset: 0x0025949A
		internal Guid CreateSite(SPWebApplication application, SPContentDatabase database, string path, bool useHostHeaderAsSiteName)
		{
			return this.CreateSite(application, database, path, useHostHeaderAsSiteName, Guid.NewGuid());
		}

		// Token: 0x06004D9F RID: 19871 RVA: 0x0025B2AC File Offset: 0x002594AC
		internal Guid CreateSite(SPWebApplication application, SPContentDatabase database, string path, bool useHostHeaderAsSiteName, string redirectUrl)
		{
			return this.CreateSite(application, database, path, useHostHeaderAsSiteName, Guid.NewGuid(), redirectUrl);
		}

		// Token: 0x06004DA0 RID: 19872 RVA: 0x0025B2C0 File Offset: 0x002594C0
		internal Guid CreateSite(SPWebApplication application, SPContentDatabase database, string path, bool useHostHeaderAsSiteName, Guid id)
		{
			SPDatabase spdatabase = null;
			if (application is SPAdministrationWebApplication)
			{
				spdatabase = this;
			}
			return this.CreateSite(application, database, path, id, Guid.Empty, useHostHeaderAsSiteName, false, DateTime.MinValue, null, null, null, false, spdatabase);
		}

		// Token: 0x06004DA1 RID: 19873 RVA: 0x0025B2F8 File Offset: 0x002594F8
		internal Guid CreateSite(SPWebApplication application, SPContentDatabase database, string path, bool useHostHeaderAsSiteName, Guid id, string redirectUrl)
		{
			SPDatabase spdatabase = null;
			if (application is SPAdministrationWebApplication)
			{
				spdatabase = this;
			}
			string text;
			return this.CreateSite(application, database, path, id, Guid.Empty, useHostHeaderAsSiteName, false, DateTime.MinValue, null, null, null, redirectUrl, false, spdatabase, out text);
		}

		// Token: 0x06004DA2 RID: 19874 RVA: 0x0025B334 File Offset: 0x00259534
		internal Guid CreateSite(SPWebApplication application, SPContentDatabase database, string originalPath, Guid requestedSiteId, Guid siteSubscriptionId, bool useHostHeaderAsSiteName, bool bDeleted, DateTime deletionTime, string subscriptionName, string appSiteDomainId, List<SPSiteUrl> siteUrls, bool bResyncMode, SPDatabase sitemapProviderDb)
		{
			string text;
			return this.CreateSite(application, database, originalPath, requestedSiteId, siteSubscriptionId, useHostHeaderAsSiteName, bDeleted, deletionTime, subscriptionName, appSiteDomainId, siteUrls, bResyncMode, sitemapProviderDb, out text);
		}

		// Token: 0x06004DA3 RID: 19875 RVA: 0x0025B360 File Offset: 0x00259560
		internal Guid CreateSite(SPWebApplication application, SPContentDatabase database, string originalPath, Guid requestedSiteId, Guid siteSubscriptionId, bool useHostHeaderAsSiteName, bool bDeleted, DateTime deletionTime, string subscriptionName, string appSiteDomainId, List<SPSiteUrl> siteUrls, bool bResyncMode, SPDatabase sitemapProviderDb, out string newAppSiteDomainId)
		{
			return this.CreateSite(application, database, originalPath, requestedSiteId, siteSubscriptionId, useHostHeaderAsSiteName, bDeleted, deletionTime, subscriptionName, appSiteDomainId, siteUrls, null, bResyncMode, sitemapProviderDb, out newAppSiteDomainId);
		}

		// Token: 0x06004DA4 RID: 19876 RVA: 0x0025B390 File Offset: 0x00259590
		internal Guid CreateSite(SPWebApplication application, SPContentDatabase database, string originalPath, Guid requestedSiteId, Guid siteSubscriptionId, bool useHostHeaderAsSiteName, bool bDeleted, DateTime deletionTime, string subscriptionName, string appSiteDomainId, List<SPSiteUrl> siteUrls, string redirectUrl, bool bResyncMode, SPDatabase sitemapProviderDb, out string newAppSiteDomainId)
		{
			newAppSiteDomainId = null;
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUriScheme.Http;
			string text;
			if (!useHostHeaderAsSiteName)
			{
				if (originalPath[0] != '/')
				{
					throw Microsoft.SharePoint.Utilities.SPUtility.CreateArgumentExceptionWithInnerSPException(SPResource.GetString("ServerRelativeUrlRequired", new object[] { originalPath }));
				}
				text = application.Prefixes.FindSiteRoot(originalPath);
			}
			else
			{
				Uri uri = new Uri(originalPath);
				text = SPSite.GetHostHeaderLookupKey(uri, this.Farm);
				sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(uri);
			}
			if (database.MaximumSiteCount <= database.CurrentSiteCount)
			{
				string @string = SPResource.GetString("ContentDatabaseMaxQuota", new object[] { database.Name });
				if (!this.m_LoggedDatabaseCapacityError)
				{
					ULSEvent.eventULS6592.Send(@string);
					this.m_LoggedDatabaseCapacityError = true;
				}
				throw Microsoft.SharePoint.Utilities.SPUtility.CreateArgumentExceptionWithInnerSPException(@string);
			}
			if (database.WarningSiteCount <= database.CurrentSiteCount && !this.m_LoggedDatabaseCapacityWarning)
			{
				ULSEvent.eventULS6593.Send(SPResource.GetString("ContentDatabaseWarnQuota", new object[] { database.Name }));
				this.m_LoggedDatabaseCapacityWarning = true;
			}
			if (!bDeleted && !bResyncMode)
			{
				if (!useHostHeaderAsSiteName)
				{
					SPSite spsite = application.Sites[originalPath];
					if (spsite != null)
					{
						if (SPSite.InvalidateCacheEntry(new Uri(spsite.Url), spsite.SiteId))
						{
							spsite = application.Sites[originalPath];
						}
						if (spsite != null)
						{
							throw Microsoft.SharePoint.Utilities.SPUtility.CreateArgumentExceptionWithInnerSPException(SPResource.GetString("SiteNameInUse", new object[] { spsite.Url }));
						}
					}
				}
				else
				{
					Uri uri2 = new Uri(originalPath);
					ISPSiteLookupInfo ispsiteLookupInfo = SPSiteCache.LookupHostHeaderSite(uri2, this.Farm);
					if (ispsiteLookupInfo != null)
					{
						if (SPSiteCache.InvalidateCacheEntry(uri2, ispsiteLookupInfo.SiteId))
						{
							ispsiteLookupInfo = SPSiteCache.LookupHostHeaderSite(uri2, this.Farm);
						}
						if (ispsiteLookupInfo != null)
						{
							throw Microsoft.SharePoint.Utilities.SPUtility.CreateArgumentExceptionWithInnerSPException(SPResource.GetString("SiteNameInUse", new object[] { originalPath }));
						}
					}
				}
			}
			if (useHostHeaderAsSiteName)
			{
				SPAlternateUrl spalternateUrl = SPAlternateUrl.Lookup(SPAlternateUrl.Canonicalize(new Uri(originalPath)));
				if (spalternateUrl != null)
				{
					throw Microsoft.SharePoint.Utilities.SPUtility.CreateArgumentExceptionWithInnerSPException(SPResource.GetString("AAMAndSiteUriConflict", new object[] { originalPath }));
				}
			}
			Guid guid;
			try
			{
				if (bDeleted)
				{
					guid = this.AddDeletedSite(application, database, requestedSiteId, siteSubscriptionId, useHostHeaderAsSiteName, sphostHeaderSiteUriScheme, text, deletionTime, subscriptionName, appSiteDomainId, siteUrls, redirectUrl, sitemapProviderDb);
				}
				else
				{
					guid = this.AddSite(application, database, requestedSiteId, siteSubscriptionId, useHostHeaderAsSiteName, sphostHeaderSiteUriScheme, text, subscriptionName, appSiteDomainId, siteUrls, redirectUrl, bResyncMode, sitemapProviderDb);
				}
			}
			catch (SPDatabaseException ex)
			{
				ULS.SendTraceTag(2461957U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "A SPDatabaseException was caught: {0}. Error code is {1}", new object[]
				{
					ex.ToString(),
					ex.ErrorCode
				});
				if (ex.ErrorCode != 1356)
				{
					throw;
				}
				guid = this.RetryAddSiteOnDuplicateAppSiteDomainId(application, database, requestedSiteId, siteSubscriptionId, useHostHeaderAsSiteName, sphostHeaderSiteUriScheme, text, deletionTime, subscriptionName, appSiteDomainId, siteUrls, redirectUrl, bDeleted, bResyncMode, sitemapProviderDb, out newAppSiteDomainId);
			}
			return guid;
		}

		// Token: 0x06004DA5 RID: 19877 RVA: 0x0025B66C File Offset: 0x0025986C
		internal Guid RetryAddSiteOnDuplicateAppSiteDomainId(SPWebApplication application, SPContentDatabase database, Guid id, Guid siteSubscriptionId, bool useHostHeaderAsSiteName, SPHostHeaderSiteUriScheme hostHeaderSiteUriScheme, string path, DateTime deletionTime, string subscriptionName, string appSiteDomainId, List<SPSiteUrl> siteUrls, string redirectUrl, bool isDeleted, bool isResyncMode, SPDatabase sitemapProviderDb, out string newAppSiteDomainId)
		{
			Guid guid = Guid.Empty;
			int num = 1;
			newAppSiteDomainId = null;
			string text = null;
			if (string.IsNullOrEmpty(appSiteDomainId) || string.IsNullOrEmpty(subscriptionName))
			{
				ULS.SendTraceTag(2461958U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, "RetryAddSiteOnDuplicateAppSiteDomainId should only be called when a SPDatabaseException was thrown with error code ERROR_DOMAIN_EXISTS and the subscription name and app site domain id are null. This error code should only be thrown when the subscription name and app site domain name are used.");
				throw new InvalidOperationException();
			}
			if (siteUrls != null && siteUrls.Count != 0)
			{
				num += siteUrls.Count;
			}
			string text2 = SPSiteUrl.AppSiteDomainIdsToCsv(appSiteDomainId, siteUrls);
			ULS.SendTraceTag(2461959U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "The site trying to be added to the configdb has a duplicate app site domain id or one of the site urls has a duplicate app site domain id. Site id is {0} Site path is {1} Subscription name is {2} old AppSiteDomainId(s) are {3}.", new object[]
			{
				id.ToString(),
				path,
				subscriptionName,
				text2
			});
			this.CreateNewAppSiteDomainIds(subscriptionName, num, out text, out newAppSiteDomainId, ref siteUrls, sitemapProviderDb);
			ULS.SendTraceTag(2461960U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Attempting to add the site to the config db again with new app site domain ids. Site id is {0} Site path is {1} Subscription name is {2} new AppSiteDomainId(s) are {3}.", new object[]
			{
				id.ToString(),
				path,
				subscriptionName,
				text
			});
			if (isDeleted)
			{
				guid = this.AddDeletedSite(application, database, id, siteSubscriptionId, useHostHeaderAsSiteName, hostHeaderSiteUriScheme, path, deletionTime, subscriptionName, newAppSiteDomainId, siteUrls, redirectUrl, sitemapProviderDb);
			}
			else
			{
				guid = this.AddSite(application, database, id, siteSubscriptionId, useHostHeaderAsSiteName, hostHeaderSiteUriScheme, path, subscriptionName, newAppSiteDomainId, siteUrls, redirectUrl, isResyncMode, sitemapProviderDb);
			}
			ULS.SendTraceTag(2461961U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Successfully added the site to the config db. Site id is {0} Site path is {1} Subscription name is {2} new AppSiteDomainId(s) are {3}. The content db will contain outdated AppSiteDomainId(s) until the next app installation.", new object[]
			{
				id.ToString(),
				path,
				subscriptionName,
				text
			});
			return guid;
		}

		// Token: 0x06004DA6 RID: 19878 RVA: 0x0025B7F4 File Offset: 0x002599F4
		internal Guid AddSite(SPWebApplication application, SPContentDatabase database, Guid id, Guid siteSubscriptionId, bool useHostHeaderAsSiteName, SPHostHeaderSiteUriScheme hostHeaderSiteUriScheme, string path, string subscriptionName, string appSiteDomainId, List<SPSiteUrl> siteUrlsLst, bool bResyncMode)
		{
			return this.AddSite(application, database, id, siteSubscriptionId, useHostHeaderAsSiteName, hostHeaderSiteUriScheme, path, subscriptionName, appSiteDomainId, siteUrlsLst, bResyncMode, null);
		}

		// Token: 0x06004DA7 RID: 19879 RVA: 0x0025B81C File Offset: 0x00259A1C
		internal Guid AddSite(SPWebApplication application, SPContentDatabase database, Guid id, Guid siteSubscriptionId, bool useHostHeaderAsSiteName, SPHostHeaderSiteUriScheme hostHeaderSiteUriScheme, string path, string subscriptionName, string appSiteDomainId, List<SPSiteUrl> siteUrlsLst, bool bResyncMode, SPDatabase sitemapProviderDb)
		{
			return this.AddSite(application, database, id, siteSubscriptionId, useHostHeaderAsSiteName, hostHeaderSiteUriScheme, path, subscriptionName, appSiteDomainId, siteUrlsLst, null, bResyncMode, sitemapProviderDb);
		}

		// Token: 0x06004DA8 RID: 19880 RVA: 0x0025B848 File Offset: 0x00259A48
		internal Guid AddSite(SPWebApplication application, SPContentDatabase database, Guid id, Guid siteSubscriptionId, bool useHostHeaderAsSiteName, SPHostHeaderSiteUriScheme hostHeaderSiteUriScheme, string path, string subscriptionName, string appSiteDomainId, List<SPSiteUrl> siteUrlsLst, string redirectUrl, bool bResyncMode, SPDatabase sitemapProviderDb)
		{
			int num = this.AddSiteCore(new SPSiteLookupInfo
			{
				ApplicationId = application.Id,
				DatabaseId = database.Id,
				SiteId = id,
				SiteSubscriptionId = siteSubscriptionId,
				Path = path,
				RedirectUrl = redirectUrl,
				HostHeaderIsSiteName = useHostHeaderAsSiteName,
				HostHeaderSiteUriScheme = hostHeaderSiteUriScheme,
				SubscriptionName = subscriptionName,
				AppSiteDomainId = appSiteDomainId,
				SiteUrls = siteUrlsLst
			}, bResyncMode, sitemapProviderDb);
			database.UpdateSiteCount(num);
			return id;
		}

		// Token: 0x06004DA9 RID: 19881 RVA: 0x0025B8CE File Offset: 0x00259ACE
		internal int AddSiteCore(SPSiteLookupInfo info, bool bResyncMode)
		{
			return this.AddSiteCore(info, bResyncMode, null);
		}

		// Token: 0x06004DAA RID: 19882 RVA: 0x0025B8DC File Offset: 0x00259ADC
		internal int AddSiteCore(SPSiteLookupInfo info, bool bResyncMode, SPDatabase sitemapProviderDb)
		{
			ISPSiteLookupProvider15 ispsiteLookupProvider = this.GetSiteLookupProvider(sitemapProviderDb) as ISPSiteLookupProvider15;
			if (ispsiteLookupProvider == null)
			{
				throw new NotSupportedException();
			}
			return ispsiteLookupProvider.AddSite(info, bResyncMode);
		}

		// Token: 0x06004DAB RID: 19883 RVA: 0x0025B908 File Offset: 0x00259B08
		internal List<Guid> GetSiteInfoDatabases(SPWebApplication wa, string strPathLike, Guid? siteSubscriptionId, bool? bHostHeader, SPHostHeaderSiteUriScheme? uriScheme, Guid dbIdStart, Guid siteIdStart, bool bIncludeDeletedSites, string strExcludePathLike, bool? bHostHeaderExcludePath, SPHostHeaderSiteUriScheme? uriSchemeExcludePath)
		{
			ISPSiteLookupProvider17 ispsiteLookupProvider = this.SiteLookupProvider as ISPSiteLookupProvider17;
			if (ispsiteLookupProvider == null)
			{
				throw new NotSupportedException();
			}
			return ispsiteLookupProvider.GetSiteInfoDatabases(wa, strPathLike, siteSubscriptionId, bHostHeader, uriScheme, dbIdStart, siteIdStart, bIncludeDeletedSites, strExcludePathLike, bHostHeaderExcludePath, uriSchemeExcludePath);
		}

		// Token: 0x06004DAC RID: 19884 RVA: 0x0025B944 File Offset: 0x00259B44
		internal List<Guid> GetDiskUsedDatabases(Guid? webAppId, Guid? dbId, Guid? siteSubscriptionId)
		{
			ISPSiteLookupProvider16 ispsiteLookupProvider = this.SiteLookupProvider as ISPSiteLookupProvider16;
			if (ispsiteLookupProvider == null)
			{
				throw new NotSupportedException();
			}
			return ispsiteLookupProvider.GetDiskUsedDatabases(webAppId, dbId, siteSubscriptionId);
		}

		// Token: 0x06004DAD RID: 19885 RVA: 0x0025B96F File Offset: 0x00259B6F
		public int AddSite(SPSiteLookupInfo info)
		{
			return this.AddSiteCore(info, false);
		}

		// Token: 0x06004DAE RID: 19886 RVA: 0x0025B97C File Offset: 0x00259B7C
		internal void EnsureAppSiteDomainPrefix(Guid id, string subscriptionName, bool overwrite, string appSiteDomainIdToUse, out string newAppSiteDomainId, out List<SPSiteUrl> siteUrls)
		{
			newAppSiteDomainId = null;
			siteUrls = null;
			if (string.IsNullOrEmpty(subscriptionName))
			{
				Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(2461963U, ULSCat.msoulscat_WSS_AppDeployment, "subscriptionName", typeof(ArgumentNullException));
			}
			ULS.SendTraceTag(2461964U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Attempting to set app site domain prefix in config db. Site Id {0}. SubscriptionName is {1}.", new object[] { id, subscriptionName });
			ISPSiteLookupProviderAppSiteDomain ispsiteLookupProviderAppSiteDomain = this.SiteLookupProvider as ISPSiteLookupProviderAppSiteDomain;
			if (ispsiteLookupProviderAppSiteDomain != null)
			{
				siteUrls = ispsiteLookupProviderAppSiteDomain.SetAppSiteDomainPrefix(id, subscriptionName, overwrite, appSiteDomainIdToUse, out newAppSiteDomainId);
			}
		}

		// Token: 0x06004DAF RID: 19887 RVA: 0x0025BA01 File Offset: 0x00259C01
		internal void CreateNewAppSiteDomainIds(string subscriptionName, int count, out string allAppSiteDomainIdsCsv, out string appSiteDomainId, ref List<SPSiteUrl> siteUrls)
		{
			this.CreateNewAppSiteDomainIds(subscriptionName, count, out allAppSiteDomainIdsCsv, out appSiteDomainId, ref siteUrls, null);
		}

		// Token: 0x06004DB0 RID: 19888 RVA: 0x0025BA14 File Offset: 0x00259C14
		internal void CreateNewAppSiteDomainIds(string subscriptionName, int count, out string allAppSiteDomainIdsCsv, out string appSiteDomainId, ref List<SPSiteUrl> siteUrls, SPDatabase sitemapProviderDb)
		{
			ULS.SendTraceTag(2461968U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Getting {0} new app site domain ids for subscription {1} from the config db.", new object[] { count, subscriptionName });
			string text = null;
			ISPSiteLookupProviderAppSiteDomain ispsiteLookupProviderAppSiteDomain = this.GetSiteLookupProvider(sitemapProviderDb) as ISPSiteLookupProviderAppSiteDomain;
			if (ispsiteLookupProviderAppSiteDomain != null)
			{
				text = ispsiteLookupProviderAppSiteDomain.CreateNewAppSiteDomainIds(count, subscriptionName);
				string[] array = text.Split(new char[] { ',' });
				if (array == null || array.Length == 0)
				{
					Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(2461972U, ULSCat.msoulscat_WSS_Database, "appSiteDomainIdsFlat", typeof(ArgumentNullException));
				}
				int num = array.Length;
				int num2 = 0;
				if (siteUrls != null && siteUrls.Count != 0)
				{
					num2 = siteUrls.Count;
				}
				appSiteDomainId = array[0];
				num--;
				if (num != num2)
				{
					Microsoft.SharePoint.Utilities.SPUtility.ThrowArgumentExceptionWithTraceTag(2461973U, ULSCat.msoulscat_WSS_Database, "appSiteDomainIdsFlat", typeof(ArgumentNullException));
				}
				if (num2 != 0)
				{
					int num3 = 1;
					foreach (SPSiteUrl spsiteUrl in siteUrls)
					{
						spsiteUrl.AppSiteDomainId = array[num3];
						num3++;
					}
				}
				allAppSiteDomainIdsCsv = text;
				return;
			}
			allAppSiteDomainIdsCsv = null;
			appSiteDomainId = null;
		}

		// Token: 0x06004DB1 RID: 19889 RVA: 0x0025BB5C File Offset: 0x00259D5C
		internal Guid AddDeletedSite(SPWebApplication application, SPContentDatabase database, Guid siteId, Guid subscriptionId, bool useHostHeaderAsSiteName, SPHostHeaderSiteUriScheme hostHeaderSiteUriScheme, string path, DateTime deletionTime, string subscriptionName, string appSiteDomainId, List<SPSiteUrl> siteUrls, string redirectUrl, SPDatabase sitemapProviderDb)
		{
			ISPSiteLookupProviderRecycleBin ispsiteLookupProviderRecycleBin = this.GetSiteLookupProvider(sitemapProviderDb) as ISPSiteLookupProviderRecycleBin;
			if (ispsiteLookupProviderRecycleBin == null || !ispsiteLookupProviderRecycleBin.IsRecycleBinEnabled())
			{
				throw new NotSupportedException();
			}
			if (!ispsiteLookupProviderRecycleBin.AddDeletedSite(new SPDeletedSiteLookupInfo
			{
				ApplicationId = application.Id,
				DatabaseId = database.Id,
				SiteId = siteId,
				SiteSubscriptionId = subscriptionId,
				Path = path,
				HostHeaderIsSiteName = useHostHeaderAsSiteName,
				DeletionTime = deletionTime,
				HostHeaderSiteUriScheme = hostHeaderSiteUriScheme,
				SubscriptionName = subscriptionName,
				AppSiteDomainId = appSiteDomainId,
				SiteUrls = siteUrls,
				RedirectUrl = redirectUrl
			}))
			{
				throw new InvalidOperationException();
			}
			return siteId;
		}

		// Token: 0x06004DB2 RID: 19890 RVA: 0x0025BC08 File Offset: 0x00259E08
		public bool SiteExists(Guid id)
		{
			return this.SiteLookupProvider.SiteExists(id);
		}

		// Token: 0x06004DB3 RID: 19891 RVA: 0x0025BC16 File Offset: 0x00259E16
		public void RenameHostHeaderSite(Guid siteId, Uri newHostHeaderSiteUri)
		{
			this.SiteLookupProvider.RenameHostHeaderSite(siteId, newHostHeaderSiteUri);
		}

		// Token: 0x06004DB4 RID: 19892 RVA: 0x0025BC25 File Offset: 0x00259E25
		public void RenamePathBasedSite(Guid siteId, Uri newUri)
		{
			this.SiteLookupProvider.RenamePathBasedSite(siteId, newUri);
		}

		// Token: 0x06004DB5 RID: 19893 RVA: 0x0025BC34 File Offset: 0x00259E34
		internal void AddUrlToHostHeaderSite(Guid siteId, Uri hostHeaderSiteUri, SPUrlZone zone, string appSiteDomainId, out string newAppSiteDomainId)
		{
			this.SiteLookupProviderMultiUrl.AddUrlToHostHeaderSite(siteId, hostHeaderSiteUri, zone, appSiteDomainId, out newAppSiteDomainId);
		}

		// Token: 0x06004DB6 RID: 19894 RVA: 0x0025BC48 File Offset: 0x00259E48
		internal void SetZoneForHostHeaderSiteUrl(Guid siteId, Uri hostHeaderSiteUri, SPUrlZone zone)
		{
			this.SiteLookupProviderMultiUrl.SetZoneForHostHeaderSiteUrl(siteId, hostHeaderSiteUri, zone);
		}

		// Token: 0x06004DB7 RID: 19895 RVA: 0x0025BC58 File Offset: 0x00259E58
		internal void RemoveUrlFromHostHeaderSite(Guid siteId, Uri hostHeaderSiteUri)
		{
			this.SiteLookupProviderMultiUrl.RemoveUrlFromHostHeaderSite(siteId, hostHeaderSiteUri);
		}

		// Token: 0x06004DB8 RID: 19896 RVA: 0x0025BC67 File Offset: 0x00259E67
		internal List<SPSiteUrl> GetUrlsForHostHeaderSite(Guid siteId)
		{
			return this.SiteLookupProviderMultiUrl.GetUrlsForHostHeaderSite(siteId);
		}

		// Token: 0x06004DB9 RID: 19897 RVA: 0x0025BC75 File Offset: 0x00259E75
		internal void AddUrlToDeletedHostHeaderSite(Guid siteId, Uri hostHeaderSiteUri, SPUrlZone zone, string appSiteDomainId, Guid databaseId)
		{
			this.SiteLookupProviderMultiUrl.AddUrlToDeletedHostHeaderSite(siteId, hostHeaderSiteUri, zone, appSiteDomainId, databaseId);
		}

		// Token: 0x06004DBA RID: 19898 RVA: 0x0025BC89 File Offset: 0x00259E89
		internal void SetUrlZoneForDeletedSite(Guid siteId, Uri hostHeaderSiteUri, SPUrlZone zone, Guid databaseId)
		{
			this.SiteLookupProviderMultiUrl.SetUrlZoneForDeletedSite(siteId, hostHeaderSiteUri, zone, databaseId);
		}

		// Token: 0x06004DBB RID: 19899 RVA: 0x0025BC9B File Offset: 0x00259E9B
		internal List<SPSiteLookupInfo> LookupManagedPathSitesByRootHostHeader(string rootHostHeader, SPHostHeaderSiteUriScheme uriScheme)
		{
			return this.SiteLookupProviderMultiUrl.LookupManagedPathSitesByRootHostHeader(rootHostHeader, uriScheme);
		}

		// Token: 0x06004DBC RID: 19900 RVA: 0x0025BCAC File Offset: 0x00259EAC
		internal List<SPSiteLookupInfo> LookupManagedPathSitesByRootHostHeader(Uri rootUri)
		{
			string hostHeaderLookupKey = SPSite.GetHostHeaderLookupKey(rootUri, this.Farm);
			SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(rootUri);
			return this.LookupManagedPathSitesByRootHostHeader(hostHeaderLookupKey, sphostHeaderSiteUriScheme);
		}

		// Token: 0x06004DBD RID: 19901 RVA: 0x0025BCD8 File Offset: 0x00259ED8
		internal bool ChangeDatabaseHostForSites(Guid[] siteIds, SPContentDatabase srcContentDb, SPContentDatabase destContentDb)
		{
			ISPSiteLookupProvider16 ispsiteLookupProvider = this.SiteLookupProvider as ISPSiteLookupProvider16;
			if (ispsiteLookupProvider == null)
			{
				throw new NotSupportedException();
			}
			return ispsiteLookupProvider.ChangeDatabaseHostForSites(siteIds, srcContentDb, destContentDb);
		}

		// Token: 0x06004DBE RID: 19902 RVA: 0x0025BD03 File Offset: 0x00259F03
		public bool RemoveSite(Guid siteId)
		{
			return this.SiteLookupProvider.RemoveSite(siteId);
		}

		// Token: 0x06004DBF RID: 19903 RVA: 0x0025BD11 File Offset: 0x00259F11
		internal bool RemoveSite(Guid siteId, Guid databaseId)
		{
			return this.RemoveSite(siteId, databaseId, null);
		}

		// Token: 0x06004DC0 RID: 19904 RVA: 0x0025BD1C File Offset: 0x00259F1C
		internal bool RemoveSite(Guid siteId, Guid databaseId, SPDatabase sitemapProviderDb)
		{
			ISPSiteLookupProviderRecycleBin ispsiteLookupProviderRecycleBin = this.GetSiteLookupProvider(sitemapProviderDb) as ISPSiteLookupProviderRecycleBin;
			if (ispsiteLookupProviderRecycleBin != null && ispsiteLookupProviderRecycleBin.IsRecycleBinEnabled())
			{
				return ispsiteLookupProviderRecycleBin.RemoveSite(siteId, databaseId);
			}
			return this.SiteLookupProvider.RemoveSite(siteId);
		}

		// Token: 0x06004DC1 RID: 19905 RVA: 0x0025BD58 File Offset: 0x00259F58
		internal bool RecycleSite(Guid siteId, Guid databaseId)
		{
			ISPSiteLookupProviderRecycleBin ispsiteLookupProviderRecycleBin = this.SiteLookupProvider as ISPSiteLookupProviderRecycleBin;
			if (ispsiteLookupProviderRecycleBin != null && ispsiteLookupProviderRecycleBin.IsRecycleBinEnabled())
			{
				return ispsiteLookupProviderRecycleBin.RecycleSite(siteId, databaseId);
			}
			return this.SiteLookupProvider.RemoveSite(siteId);
		}

		// Token: 0x06004DC2 RID: 19906 RVA: 0x0025BD94 File Offset: 0x00259F94
		internal bool RestoreSite(Guid siteId, Guid databaseId)
		{
			ISPSiteLookupProviderRecycleBin ispsiteLookupProviderRecycleBin = this.SiteLookupProvider as ISPSiteLookupProviderRecycleBin;
			if (ispsiteLookupProviderRecycleBin != null && ispsiteLookupProviderRecycleBin.IsRecycleBinEnabled())
			{
				return ispsiteLookupProviderRecycleBin.RestoreSite(siteId, databaseId);
			}
			throw new NotSupportedException();
		}

		// Token: 0x1700154F RID: 5455
		// (get) Token: 0x06004DC3 RID: 19907 RVA: 0x0025BDC8 File Offset: 0x00259FC8
		internal bool IsSiteRestoreCapable
		{
			get
			{
				ISPSiteLookupProviderRecycleBin ispsiteLookupProviderRecycleBin = this.SiteLookupProvider as ISPSiteLookupProviderRecycleBin;
				return ispsiteLookupProviderRecycleBin != null && ispsiteLookupProviderRecycleBin.IsRecycleBinEnabled();
			}
		}

		// Token: 0x17001550 RID: 5456
		// (get) Token: 0x06004DC4 RID: 19908 RVA: 0x0025BDF0 File Offset: 0x00259FF0
		internal Version SchemaVersion
		{
			get
			{
				Version buildVersion = base.BuildVersion;
				return base.VersionsCache[new Guid("60B1F2BE-5130-45AB-AF1D-EDD34E626B5D")];
			}
		}

		// Token: 0x17001551 RID: 5457
		// (get) Token: 0x06004DC5 RID: 19909 RVA: 0x0025BE1C File Offset: 0x0025A01C
		internal Version StoredProceduresSchemaVersion
		{
			get
			{
				Version buildVersion = base.BuildVersion;
				return base.VersionsCache[new Guid("DB9FF490-74DB-418E-AEFC-6F4230C7CDD7")];
			}
		}

		// Token: 0x17001552 RID: 5458
		// (get) Token: 0x06004DC6 RID: 19910 RVA: 0x0025BE47 File Offset: 0x0025A047
		internal bool SupportsSingletonSubscriptionLookups
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.1.0");
			}
		}

		// Token: 0x17001553 RID: 5459
		// (get) Token: 0x06004DC7 RID: 19911 RVA: 0x0025BE5E File Offset: 0x0025A05E
		internal bool SupportsGetTimerTargetInstanceId
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.2.0");
			}
		}

		// Token: 0x17001554 RID: 5460
		// (get) Token: 0x06004DC8 RID: 19912 RVA: 0x0025BE75 File Offset: 0x0025A075
		internal bool SupportsDeleteJobHistoryByRows
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.4.0");
			}
		}

		// Token: 0x17001555 RID: 5461
		// (get) Token: 0x06004DC9 RID: 19913 RVA: 0x0025BE8C File Offset: 0x0025A08C
		internal bool SupportsObjectIdInDependencies
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.5.0");
			}
		}

		// Token: 0x17001556 RID: 5462
		// (get) Token: 0x06004DCA RID: 19914 RVA: 0x0025BEA3 File Offset: 0x0025A0A3
		internal bool SupportsGetContentDatabaseIds
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.6.0");
			}
		}

		// Token: 0x17001557 RID: 5463
		// (get) Token: 0x06004DCB RID: 19915 RVA: 0x0025BEBA File Offset: 0x0025A0BA
		internal bool SupportsConfigCollectionCache
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.7.0");
			}
		}

		// Token: 0x17001558 RID: 5464
		// (get) Token: 0x06004DCC RID: 19916 RVA: 0x0025BED1 File Offset: 0x0025A0D1
		internal bool SupportsGetCollectionQueriesCTE
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.8.0") && this.StoredProceduresSchemaVersion >= new Version("16.0.9.0");
			}
		}

		// Token: 0x17001559 RID: 5465
		// (get) Token: 0x06004DCD RID: 19917 RVA: 0x0025BF01 File Offset: 0x0025A101
		internal bool SupportsRefreshCacheFlags
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.10.0");
			}
		}

		// Token: 0x1700155A RID: 5466
		// (get) Token: 0x06004DCE RID: 19918 RVA: 0x0025BF18 File Offset: 0x0025A118
		internal bool SupportsGetSiteCountBySubscriptionIdAndPathPrefix
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.12.0");
			}
		}

		// Token: 0x06004DCF RID: 19919 RVA: 0x0025BF30 File Offset: 0x0025A130
		public void SetSiteSubscription(Guid siteId, Guid siteSubscriptionId)
		{
			if (siteId == Guid.Empty)
			{
				throw new ArgumentException(SPResource.GetString("InvalidSiteId", new object[] { siteId }), "siteId");
			}
			if (siteSubscriptionId == Guid.Empty)
			{
				throw new ArgumentException(SPResource.GetString("InvalidSubscriptionId", new object[] { siteSubscriptionId }), "siteSubscriptionId");
			}
			this.SiteLookupProvider.SetSiteSubscription(siteId, siteSubscriptionId);
		}

		// Token: 0x06004DD0 RID: 19920 RVA: 0x0025BFB0 File Offset: 0x0025A1B0
		private SPPersistedObject FetchObject(Guid id)
		{
			string text;
			return this.FetchObject(id, out text);
		}

		// Token: 0x06004DD1 RID: 19921 RVA: 0x0025BFC8 File Offset: 0x0025A1C8
		private SPPersistedObject FetchObject(Guid id, out string propertiesXml)
		{
			propertiesXml = null;
			SPPersistedObject sppersistedObject = null;
			if (id == Guid.Empty)
			{
				throw new ArgumentException(SPResource.GetString("GuidNotValid", new object[0]));
			}
			ULSTraceLevel ulstraceLevel = ULSTraceLevel.Verbose;
			if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
			{
				ulstraceLevel = ULSTraceLevel.Medium;
			}
			ULS.SendTraceTag(7612189U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "Fetching object {0} from Config DB {1}", new object[]
			{
				id,
				Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigDB, ulstraceLevel)
			});
			SPConfigurationDatabase.s_ObjectCacheProvider.IncrementDBReadCounter();
			SPMonitoredScope spmonitoredScope2;
			SPMonitoredScope spmonitoredScope = (spmonitoredScope2 = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "FetchObject: Fetching object [{0}].", new object[] { id }), TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
			{
				new SPCPUCycleCounter()
			}));
			try
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getObject(new Guid?(id)))
				{
					Guid guid = Guid.Empty;
					Guid guid2 = Guid.Empty;
					Guid guid3 = Guid.Empty;
					string text = null;
					SPObjectStatus spobjectStatus = SPObjectStatus.Offline;
					byte[] array = null;
					using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader.Read())
						{
							guid = sqlDataReader.GetGuid(0);
							guid2 = sqlDataReader.GetGuid(1);
							guid3 = sqlDataReader.GetGuid(2);
							text = sqlDataReader.GetString(3);
							spobjectStatus = (SPObjectStatus)sqlDataReader.GetInt32(4);
							array = new byte[8];
							sqlDataReader.GetBytes(5, 0L, array, 0, 8);
							propertiesXml = sqlDataReader.GetString(6);
						}
					}
					if (guid != Guid.Empty)
					{
						sppersistedObject = this.GetObject(guid, guid2, guid3, text, spobjectStatus, array, propertiesXml);
					}
				}
			}
			finally
			{
				if (spmonitoredScope2 != null)
				{
					((IDisposable)spmonitoredScope2).Dispose();
				}
			}
			if (sppersistedObject != null)
			{
				SPPersistedObjectStatisticsProvider.LogSPPersistedObjectStatistic(sppersistedObject.Id, sppersistedObject.GetType().GUID.ToString(), sppersistedObject.Name, SPPersistedObjectOperation.FetchObject, 0, spmonitoredScope);
			}
			return sppersistedObject;
		}

		// Token: 0x06004DD2 RID: 19922 RVA: 0x0025C1D4 File Offset: 0x0025A3D4
		private SqlDataReader FetchNewObjectsFromDatabase(long lastRefreshed, SPConfigurationDatabase.RefreshCacheFlags refreshCacheFlags, out SqlParameter returnValue)
		{
			if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh && this.SupportsConfigCollectionCache)
			{
				if (this.SupportsRefreshCacheFlags && SPConfigurationDatabaseDebuggingSettings.UseRefreshCacheFlagsInSproc)
				{
					ULS.SendTraceTag(18958543U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "Running query to refresh config DB object and collection caches with flags.");
					using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getNewObjectsWithCollectionsEx(new long?(lastRefreshed), new int?((int)refreshCacheFlags)))
					{
						returnValue = spsqlCommand.ReturnValueParam;
						return base.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection);
					}
				}
				ULS.SendTraceTag(18368145U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "Running query to refresh config DB object and collection caches.");
				using (SPSqlCommand spsqlCommand2 = SPStoredProceduresConfig.proc_getNewObjectsWithCollections(new long?(lastRefreshed)))
				{
					returnValue = spsqlCommand2.ReturnValueParam;
					return base.SqlSession.ExecuteReader(spsqlCommand2, CommandBehavior.CloseConnection);
				}
			}
			ULS.SendTraceTag(18368146U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "Running query to refresh config DB object cache.");
			SqlDataReader sqlDataReader2;
			using (SPSqlCommand spsqlCommand3 = SPStoredProceduresConfig.proc_getNewObjects(new long?(lastRefreshed)))
			{
				returnValue = spsqlCommand3.ReturnValueParam;
				SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(spsqlCommand3, CommandBehavior.CloseConnection);
				sqlDataReader2 = sqlDataReader;
			}
			return sqlDataReader2;
		}

		// Token: 0x06004DD3 RID: 19923 RVA: 0x0025C328 File Offset: 0x0025A528
		private SPPersistedObject GetObject(SqlDataReader dr)
		{
			Guid guid = dr.GetGuid(0);
			Guid guid2 = dr.GetGuid(1);
			Guid guid3 = dr.GetGuid(2);
			string @string = dr.GetString(3);
			SPObjectStatus @int = (SPObjectStatus)dr.GetInt32(4);
			byte[] array = new byte[8];
			dr.GetBytes(5, 0L, array, 0, 8);
			string string2 = dr.GetString(6);
			return this.GetObject(guid, guid2, guid3, @string, @int, array, string2);
		}

		// Token: 0x06004DD4 RID: 19924 RVA: 0x0025C390 File Offset: 0x0025A590
		private SPPersistedObject GetObject(Guid id, Guid parentId, Guid type, string name, SPObjectStatus status, byte[] versionBuffer, string xml)
		{
			long num = 0L;
			foreach (byte b in versionBuffer)
			{
				num = (num << 8) | (long)((ulong)b);
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(xml);
			SPPersistedObject sppersistedObject = (SPPersistedObject)SPPersistedObject.GetInstance(xmlDocument.DocumentElement, type, this.AutoResolveMissingTypes);
			if (sppersistedObject == null)
			{
				string value = xmlDocument.DocumentElement.Attributes[SPConstants.SerializedFieldType].Value;
				ULS.SendTraceTag(929640565U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.High, "{0}", new object[] { SPResource.GetString("UnsupportedDeserializationTypeOnBox", new object[] { value }) });
			}
			else
			{
				sppersistedObject.Initialize(this, id, parentId, name, status, num, xmlDocument);
			}
			return sppersistedObject;
		}

		// Token: 0x06004DD5 RID: 19925 RVA: 0x0025C460 File Offset: 0x0025A660
		private long StoreObject(SPPersistedObject obj, bool storeClassIfNecessary, bool ensure)
		{
			long num = 0L;
			bool flag = false;
			if (obj.Name.Length > SPConstants.PersistedObjectNameMaxLength)
			{
				throw new ArgumentOutOfRangeException("Name", SPResource.GetString("NameTooLong", new object[]
				{
					obj.Name,
					SPConstants.PersistedObjectNameMaxLength
				}));
			}
			ULS.SendTraceTag(7612190U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "Store object {0} into Config DB", new object[] { obj.Name });
			SPCacheSLAAnalyzer spcacheSLAAnalyzer = new SPCacheSLAAnalyzer(SPCacheSLAAnalyzer.SLAType.Write);
			spcacheSLAAnalyzer.Enter(SPConfigurationDatabase.s_ObjectCacheProvider);
			SPConfigurationDatabase.EverMadeChangesInThisProcess = true;
			SPMonitoredScope spmonitoredScope2;
			SPMonitoredScope spmonitoredScope = (spmonitoredScope2 = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "StoreObject: Storing object [{0}].", new object[] { obj.Id }), TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
			{
				new SPCPUCycleCounter()
			}));
			long num6;
			try
			{
				lock (obj)
				{
					LastUpdateInfo lastUpdateInfo = default(LastUpdateInfo);
					lastUpdateInfo.Initialize();
					obj.LastUpdateInfo = lastUpdateInfo;
					string innerXml = obj.GetStateXml().InnerXml;
					if (innerXml.Length > 80000)
					{
						flag = true;
					}
					List<Guid> dependencyIds = obj.DependencyIds;
					SPConfigurationDatabase.s_ObjectCacheProvider.IncrementDBUpdateCounter();
					Guid? guid = new Guid?(obj.Id);
					Guid? guid2 = new Guid?(obj.ParentId);
					Guid? guid3 = new Guid?(obj.GetType().GUID);
					string name = obj.Name;
					int? num2 = new int?((int)obj.Status);
					long? num3 = ((obj.Version == (long)SPConstants.InvalidRowVersion) ? null : new long?(obj.Version));
					string text = innerXml;
					bool? flag3 = new bool?(this.AutoResolveMissingTypes);
					Guid? guid4 = ((dependencyIds.Count > 0) ? new Guid?(obj.Id) : null);
					SPStoredProceduresConfig.tvpArrayOfGuids tvpArrayOfGuids;
					SqlParameter sqlParameter;
					SqlParameter sqlParameter2;
					SqlParameter sqlParameter3;
					SqlParameter sqlParameter4;
					using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_putObjectTVP(guid, guid2, guid3, name, num2, num3, text, flag3, out tvpArrayOfGuids, guid4, out sqlParameter, out sqlParameter2, out sqlParameter3, out sqlParameter4))
					{
						for (int i = 0; i < dependencyIds.Count; i++)
						{
							tvpArrayOfGuids.Add(dependencyIds[i]);
						}
						try
						{
							base.SqlSession.ExecuteNonQuery(spsqlCommand);
						}
						catch (SqlException ex)
						{
							if (ex.Number == 547)
							{
								throw new ArgumentException(SPResource.GetString("AdminObjectDependencyDoesNotExist", new object[] { obj.ToString() }), ex);
							}
							throw;
						}
						switch ((int)sqlParameter3.Value)
						{
						case 0:
							num = (long)sqlParameter2.Value;
							if (num >= this.m_LastCacheRefresh)
							{
								if (obj.Version == (long)SPConstants.InvalidRowVersion)
								{
									this.NameCache.Invalidate(new SPConfigurationDatabase.QualifiedObjectName(obj));
								}
								this.RefreshCacheWhileFailedLastRefreshInThisProcess();
								this.GetObject(obj.Id, false, SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh && !SPConfigurationDatabase.FailedLastRefreshInThisProcess);
								goto IL_061C;
							}
							goto IL_061C;
						case 1:
							this.ObjectCache.Invalidate(obj.Id);
							spcacheSLAAnalyzer.Exit(SPConfigurationDatabase.s_ObjectCacheProvider);
							throw new SPDeletedConcurrencyException(obj);
						case 2:
							if (storeClassIfNecessary)
							{
								this.StoreClassMetadata(obj.GetType());
								spcacheSLAAnalyzer.Exit(SPConfigurationDatabase.s_ObjectCacheProvider);
								return this.StoreObject(obj, false, ensure);
							}
							this.ObjectCache.Invalidate(obj.Id, "Object Class Not Found");
							throw new InvalidOperationException(SPResource.GetString("PersistedClassNotStored", new object[]
							{
								obj.Name,
								obj.GetType().ToString()
							}));
						case 4:
						{
							long version = obj.Version;
							try
							{
								this.ObjectCache.Invalidate(obj.Id, "Update Concurrency Exception");
								this.FileCache.Invalidate(obj.Id, "Update Concurrency Exception");
							}
							catch
							{
							}
							this.RefreshCacheWhileFailedLastRefreshInThisProcess();
							SPPersistedObject sppersistedObject;
							if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
							{
								sppersistedObject = this.GetObject(obj.Id, false, true);
							}
							else
							{
								sppersistedObject = this.GetObject(obj.Id, false, false);
							}
							LastUpdateInfo lastUpdateInfo2;
							long num4;
							if (sppersistedObject != null)
							{
								lastUpdateInfo2 = sppersistedObject.LastUpdateInfo;
								num4 = sppersistedObject.Version;
							}
							else
							{
								num4 = -1L;
								lastUpdateInfo2 = default(LastUpdateInfo);
								lastUpdateInfo2.InitializeAsInvalid();
							}
							SPUpdatedConcurrencyException ex2 = new SPUpdatedConcurrencyException(obj, lastUpdateInfo2, lastUpdateInfo);
							ULS.SendTraceTag(926245476U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.High, "{0}", new object[] { ex2.TraceMessage });
							ULS.SendTraceTag(947417465U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.High, "ConcurrencyException: Old Version : {0} New Version : {1}", new object[] { version, num4 });
							throw ex2;
						}
						case 8:
						{
							if (!ensure)
							{
								this.NameCache.Invalidate(new SPConfigurationDatabase.QualifiedObjectName(obj));
								this.ObjectCache.Invalidate(obj.Id, "Duplicate Object Saved");
								SPPersistedObject sppersistedObject2 = null;
								try
								{
									sppersistedObject2 = this.GetObject(obj.Name, obj.ParentId, obj.GetType());
								}
								catch
								{
								}
								if (sppersistedObject2 == null)
								{
									sppersistedObject2 = obj;
								}
								throw new SPDuplicateObjectException(sppersistedObject2);
							}
							SPPersistedObject sppersistedObject3 = null;
							try
							{
								sppersistedObject3 = this.GetObject((Guid)sqlParameter.Value, false, false);
							}
							catch
							{
							}
							if (sppersistedObject3 != null)
							{
								obj.Initialize(sppersistedObject3);
								num = obj.Version;
								goto IL_061C;
							}
							goto IL_061C;
						}
						case 9:
						{
							if (ensure)
							{
								obj.Initialize(this.GetObject(obj.Id));
								num = obj.Version;
								goto IL_061C;
							}
							this.ObjectCache.Invalidate(obj.Id, "Duplicate Object");
							SPPersistedObject @object = this.GetObject(obj.Id);
							throw new ArgumentException(SPResource.GetString("AdminObjectIdInUse", new object[]
							{
								@object.GetType().ToString(),
								@object.Name,
								obj.GetType().ToString(),
								obj.Name,
								obj.Id
							}));
						}
						}
						this.ObjectCache.Invalidate(obj.Id, "Missing Return Value");
						throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[]
						{
							"proc_putObject",
							(int)sqlParameter3.Value
						}));
						IL_061C:;
					}
					if (flag)
					{
						ULS.SendTraceTag(24381523U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Serialized Object [id:{0}, type:{1}, name:{2}, version:{3}] xml size is {4} bytes. Forcing a GC.Collect.", new object[] { obj.Id, obj.TypeName, obj.Name, obj.Version, innerXml.Length });
						SPGCHelper.GCCollect(TaggingUtilities.ReserveTag(24381524U), ULSCat.msoulscat_WSS_ConfigCache, GC.MaxGeneration, GCCollectionMode.Forced);
					}
					try
					{
						using (SPRequest request = SPFarm.Request)
						{
							request.InvalidateConfigCache();
						}
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(1651388532U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Monitorable, "Unable to invalidate the native configuration caches {0}.", new object[] { ex3.ToString() });
					}
				}
				int num5 = ((obj.DependencyIds != null) ? obj.DependencyIds.Count : 0);
				SPPersistedObjectStatisticsProvider.LogSPPersistedObjectStatistic(obj.Id, obj.GetType().GUID.ToString(), obj.Name, SPPersistedObjectOperation.StoreObject, num5, spmonitoredScope);
				spcacheSLAAnalyzer.Exit(SPConfigurationDatabase.s_ObjectCacheProvider);
				num6 = num;
			}
			finally
			{
				if (spmonitoredScope2 != null)
				{
					((IDisposable)spmonitoredScope2).Dispose();
				}
			}
			return num6;
		}

		// Token: 0x06004DD6 RID: 19926 RVA: 0x0025CCB4 File Offset: 0x0025AEB4
		internal void DeleteClass(Guid classId)
		{
			SPConfigurationDatabase.EverMadeChangesInThisProcess = true;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_dropClass(new Guid?(classId)))
			{
				try
				{
					using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(spsqlCommand))
					{
						if (sqlDataReader.Read())
						{
							if (sqlDataReader.IsDBNull(0) || sqlDataReader.IsDBNull(1) || sqlDataReader.IsDBNull(2))
							{
								ULS.SendTraceTag(5269277U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Dropping classes [{0}] returned invalid data.", new object[] { classId });
							}
							else
							{
								int @int = sqlDataReader.GetInt32(0);
								int int2 = sqlDataReader.GetInt32(1);
								int int3 = sqlDataReader.GetInt32(2);
								ULS.SendTraceTag(1651388533U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Dropping classes [{0}] finished successfully. [{1}] classes and [{2}] objects deleted", new object[]
								{
									classId,
									@int,
									int2 - int3
								});
							}
						}
					}
				}
				catch (SqlException ex)
				{
					if (ex.Number == 547)
					{
						ULS.SendTraceTag(1651388534U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "One or more object that is of type [{0}] or its base type could not be deleted because other objects depend on it", new object[] { classId });
					}
					throw;
				}
			}
		}

		// Token: 0x06004DD7 RID: 19927 RVA: 0x0025CE34 File Offset: 0x0025B034
		private void DeleteObject(Guid id)
		{
			SPConfigurationDatabase.EverMadeChangesInThisProcess = true;
			SPConfigurationDatabase.s_ObjectCacheProvider.IncrementDBUpdateCounter();
			ULS.SendTraceTag(18679626U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "Delete object with id {0} from Config DB {1}", new object[]
			{
				id,
				Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium)
			});
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_dropObject(new Guid?(id)))
			{
				try
				{
					base.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
				catch (SqlException ex)
				{
					if (ex.Number == 547)
					{
						ULS.SendTraceTag(943208548U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "The object with id, {0}, could not be deleted because other objects depend on it", new object[] { id.ToString() });
						this.ObjectCache.Invalidate(id, "Object Deleted");
						SPPersistedObject @object = this.GetObject(id);
						if (@object != null)
						{
							SPPersistedDependencyCollection<SPPersistedObject> sppersistedDependencyCollection = new SPPersistedDependencyCollection<SPPersistedObject>(@object);
							StringBuilder stringBuilder = new StringBuilder();
							stringBuilder.AppendLine();
							foreach (SPPersistedObject sppersistedObject in sppersistedDependencyCollection)
							{
								stringBuilder.AppendLine(sppersistedObject.CreateDiagnosticString());
							}
							throw new InvalidOperationException(SPResource.GetString("AdminObjectCannotDeleteDependency", new object[]
							{
								@object.ToString(),
								stringBuilder.ToString()
							}));
						}
						ULS.SendTraceTag(943208549U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "{0}", new object[] { "Could not open a persisted object that was the subject of a dependency concurrency violation." });
						throw;
					}
				}
				int num = 0;
				if (spsqlCommand.ReturnValueParam != null)
				{
					num = spsqlCommand.ReturnValue;
				}
				switch (num)
				{
				case 1:
					ULS.SendTraceTag(1651979383U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "{0}", new object[] { SPResource.GetString("AdminObjectNotFound", new object[] { id }) });
					break;
				}
			}
			this.RefreshCacheWhileFailedLastRefreshInThisProcess();
		}

		// Token: 0x06004DD8 RID: 19928 RVA: 0x0025D088 File Offset: 0x0025B288
		public void StoreClassMetadata(Type type)
		{
			SPConfigurationDatabase.EverMadeChangesInThisProcess = true;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_putClass(new Guid?(type.GUID), new Guid?(SPConfigurationDatabase.GetBaseType(type).GUID), type.AssemblyQualifiedName))
			{
				try
				{
					base.SqlSession.ExecuteNonQuery(spsqlCommand);
				}
				catch (SqlException ex)
				{
					if (ex.Number == 2627)
					{
						ULS.SendTraceTag(2404634U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Class metadata for the type {0} with id {1} already exists.", new object[]
						{
							type.Name,
							type.GUID.ToString()
						});
						return;
					}
					throw;
				}
				switch (spsqlCommand.ReturnValue)
				{
				case 0:
					break;
				case 1:
					this.StoreClassMetadata(SPConfigurationDatabase.GetBaseType(type));
					this.StoreClassMetadata(type);
					break;
				default:
					throw new InvalidOperationException(SPResource.GetString("InvalidStoredProcedureReturnValue", new object[] { "proc_putClass", spsqlCommand.ReturnValue }));
				}
			}
		}

		// Token: 0x06004DD9 RID: 19929 RVA: 0x0025D1B0 File Offset: 0x0025B3B0
		internal Guid FetchId(SPConfigurationDatabase.QualifiedObjectName qName)
		{
			bool flag = false;
			return this.FetchId(qName, out flag);
		}

		// Token: 0x06004DDA RID: 19930 RVA: 0x0025D1C8 File Offset: 0x0025B3C8
		internal Guid FetchId(SPConfigurationDatabase.QualifiedObjectName qName, out bool querySucceeded)
		{
			querySucceeded = false;
			Guid guid = Guid.Empty;
			ULSTraceLevel ulstraceLevel = ULSTraceLevel.Verbose;
			SPConfigurationDatabase.s_NameCacheProvider.IncrementDBReadCounter();
			if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
			{
				ulstraceLevel = ULSTraceLevel.Medium;
			}
			ULS.SendTraceTag(8439709U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "Querying the DB for Name:[{0}] of {1} with type:[{2}] {3}", new object[]
			{
				qName.Name,
				qName.Parent,
				qName.Class,
				Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigDB, ulstraceLevel)
			});
			try
			{
				using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getObjectsByClass(new Guid?(qName.Class.GUID), (qName.Parent == Guid.Empty) ? null : new Guid?(qName.Parent), qName.Name))
				{
					using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.CloseConnection))
					{
						querySucceeded = true;
						if (sqlDataReader.Read())
						{
							guid = sqlDataReader.GetGuid(0);
						}
					}
					if (guid == Guid.Empty)
					{
						ULS.SendTraceTag(17159044U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "Name being queried for [Name:{0}],[Parent:{1}], [type:{2}] does not exist. Stack Trace:{3}", new object[]
						{
							qName.Name,
							qName.Parent,
							qName.Class,
							Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium)
						});
					}
				}
			}
			catch (Exception ex)
			{
				querySucceeded = false;
				ULS.SendTraceTag(17945941U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Monitorable, "Exception when querying Name for [Name:{0}],[Parent:{1}], [type:{2}]. Exception: {3}", new object[] { qName.Name, qName.Parent, qName.Class, ex });
				if (!SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
				{
					throw;
				}
			}
			return guid;
		}

		// Token: 0x06004DDB RID: 19931 RVA: 0x0025D3BC File Offset: 0x0025B5BC
		internal void FlushTimerJobInfo()
		{
			using (SPSqlCommand spsqlCommand = new SPSqlCommand())
			{
				spsqlCommand.SetQuery("\r\nDECLARE @exist int\r\n\r\nSELECT name, type FROM sys.objects WHERE type= N'U' AND name=N'TimerLocks'\r\nSET @exist = @@RowCount\r\nif (@exist = 1) DELETE [TimerLocks]\r\n\r\nSELECT name, type FROM sys.objects WHERE type= N'U' AND name=N'TimerRunningJobs'\r\nSET @exist = @@RowCount\r\nif (@exist = 1) DELETE [TimerRunningJobs] WHERE Status=" + 1.ToString(CultureInfo.InvariantCulture) + "\r\n");
				base.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06004DDC RID: 19932 RVA: 0x0025D420 File Offset: 0x0025B620
		public SPConfigurationDatabase()
		{
		}

		// Token: 0x06004DDD RID: 19933 RVA: 0x0025D454 File Offset: 0x0025B654
		public static void Provision(SqlConnectionStringBuilder connectionString)
		{
			SPConfigurationDatabase.s_InDatabaseProvision = true;
			ULS.SendTraceTag(926245478U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.High, "{0}", new object[] { "Provisioning the configuration database." });
			SPDatabase.Provision(null, connectionString, SqlFile.ConfigurationDatabase, new Dictionary<SPDatabase.DatabaseOptions, bool>(1) { 
			{
				SPDatabase.DatabaseOptions.AutoClose,
				false
			} });
			SPConfigurationDatabase.s_InDatabaseProvision = false;
		}

		// Token: 0x06004DDE RID: 19934 RVA: 0x0025D4AC File Offset: 0x0025B6AC
		internal void CreateContentSafeStoredProcedureRole()
		{
			ULS.SendTraceTag(959734583U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Ensuring that the sql role, {0}, exists in the configuration database.", new object[] { SPConstants.ContentApplicationSqlRole });
			if (!SPDatabase.ExistsRole(SPConstants.ContentApplicationSqlRole, base.SqlSession))
			{
				SPDatabase.AddRole(SPConstants.ContentApplicationSqlRole, base.SqlSession);
			}
			ULS.SendTraceTag(959734585U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Granting the sql role, {0}, permission to access some stored procedures in the configuration database.", new object[] { SPConstants.ContentApplicationSqlRole });
			foreach (string text in SPConfigurationDatabase.s_AdminSprocsUsedByContentApplications)
			{
				SPDatabase.GrantStoredProcedureAccess(SPConstants.ContentApplicationSqlRole, text, base.SqlSession);
			}
			foreach (string text2 in SPConfigurationDatabase.s_AdminTablesUsedByContentApplications)
			{
				SPDatabase.GrantTableSelectAccess(SPConstants.ContentApplicationSqlRole, text2, base.SqlSession);
			}
			foreach (string text3 in SPConfigurationDatabase.s_AdminTvpsUsedByContentApplications)
			{
				SPDatabase.GrantTableValuedParameterAccess(SPConstants.ContentApplicationSqlRole, text3, base.SqlSession);
			}
		}

		// Token: 0x06004DDF RID: 19935 RVA: 0x0025D5BD File Offset: 0x0025B7BD
		internal SPConfigurationDatabase(string name, SPDatabaseServiceInstance svcInst)
			: base(name, svcInst)
		{
		}

		// Token: 0x06004DE0 RID: 19936 RVA: 0x0025D5F2 File Offset: 0x0025B7F2
		[FileIOPermission(SecurityAction.Assert, AllLocalFiles = FileIOPermissionAccess.AllAccess)]
		internal void Initialize(SqlConnectionStringBuilder connectionString, bool enableCaching, bool checkCompatibility)
		{
			this.Initialize(connectionString, enableCaching, checkCompatibility, true);
		}

		// Token: 0x06004DE1 RID: 19937 RVA: 0x0025D650 File Offset: 0x0025B850
		private void ValidateMainProcessModule()
		{
			if (SPConfigurationDatabase.s_mainProcessModuleValidated == null)
			{
				Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
				{
					Process currentProcess = Process.GetCurrentProcess();
					ProcessModule mainModule = currentProcess.MainModule;
					SPConfigurationDatabase.s_mainProcessModuleValidated = new bool?(!mainModule.FileName.EndsWith("14\\Bin\\psconfig.exe", StringComparison.OrdinalIgnoreCase) && !mainModule.FileName.EndsWith("14\\Bin\\psconfigui.exe", StringComparison.OrdinalIgnoreCase));
				});
			}
			if (SPConfigurationDatabase.s_mainProcessModuleValidated == false)
			{
				ULS.SendTraceTag(1717907578U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Verbose, "Rejecting connection to config db from the previous version of setup configuration wizard.");
				throw new InvalidOperationException(SPResource.GetString("RejectConnectionFromPreviousVersionPsconfig", new object[0]));
			}
		}

		// Token: 0x06004DE2 RID: 19938 RVA: 0x0025D6D4 File Offset: 0x0025B8D4
		internal void Initialize(SqlConnectionStringBuilder connectionString, bool enableCaching, bool checkCompatibility, bool bindRequestGuid)
		{
			ULS.SendTraceTag(846035301U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Verbose, "Initializing the configuration database.");
			this.ValidateMainProcessModule();
			base.ConfigurationDatabaseBootstrap(new SafeSqlConnectionStringBuilder(connectionString, true));
			base.SqlSession.BindRequestGuid = bindRequestGuid;
			if (!enableCaching)
			{
				this.SetCacheState(false);
			}
			if (checkCompatibility)
			{
				try
				{
					this.Invalidate();
					base.ValidateBackwardsCompatibility();
				}
				catch (SqlException ex)
				{
					if (!enableCaching || !SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
					{
						throw;
					}
					ULS.SendTraceTag(17945942U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "Ignoring SQL Exception while validating backwards compatibility because caching is enabled: Exception: {0}.", new object[] { ex });
				}
			}
			base.SqlSession.BindRequestGuid = bindRequestGuid;
			SPConfigurationDatabase spconfigurationDatabase = null;
			int num = 1;
			do
			{
				try
				{
					if (base.Id != Guid.Empty)
					{
						if (base.Id != Guid.Empty)
						{
							this.FileCache.Initialize(this);
						}
						spconfigurationDatabase = (SPConfigurationDatabase)this.GetObject(base.Id);
						if (spconfigurationDatabase != null)
						{
							base.Initialize(spconfigurationDatabase);
						}
					}
					else
					{
						spconfigurationDatabase = (SPConfigurationDatabase)this.GetObject(null, Guid.Empty, typeof(SPConfigurationDatabase));
						if (spconfigurationDatabase != null)
						{
							base.Initialize(spconfigurationDatabase);
							base.BlockFarmLevelCredential = true;
							base.InvalidateConnectionString();
						}
						if (base.Id != Guid.Empty)
						{
							this.FileCache.Initialize(this);
						}
					}
					num = 0;
				}
				catch (SqlException)
				{
					Thread.Sleep(3000);
					if (num == 0)
					{
						throw;
					}
				}
			}
			while (num-- > 0);
			DomainUnloadHelper.EnsureDomainUnloadHandlerAttached();
			if (enableCaching)
			{
				this.InvalidateSiteLookupCache(SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh);
				this.SetCacheState(spconfigurationDatabase != null);
				if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
				{
					this.InvalidateConfigCache(true, SPFarm.IsBeingCreated);
				}
				else
				{
					this.InvalidateConfigCache(true, true);
				}
				this.SetCacheState(true);
			}
		}

		// Token: 0x06004DE3 RID: 19939 RVA: 0x0025D8A4 File Offset: 0x0025BAA4
		internal void SetCacheState(bool enabled)
		{
			ULS.SendTraceTag(846035302U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "{0} the configuration filesystem and memory caches.", new object[] { enabled ? "Enabling" : "Disabling" });
			SPCache<Guid, SPPersistedObject> fileCache = this.FileCache;
			this.NameCache.Enabled = enabled;
			this.ObjectCacheEnabled = enabled;
			fileCache.Enabled = enabled;
			ULS.SendTraceTag(6686720U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "{0} the object collection filesystem and memory caches.", new object[] { enabled ? "Enabling" : "Disabling" });
			this.CollectionFileCacheEnabled = enabled;
			SPPersistedObjectCollectionCache.SetCacheState(this, enabled);
			ULS.SendTraceTag(6304778U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "{0} the site lookup filesystem and memory caches.", new object[] { enabled ? "Enabling" : "Disabling" });
			this.SiteCacheEnabled = enabled;
			if (enabled)
			{
				this.EnableExtensionMapCacheWatcher();
			}
		}

		// Token: 0x06004DE4 RID: 19940 RVA: 0x0025D988 File Offset: 0x0025BB88
		public static void CleanRegistryKey()
		{
			try
			{
				ULS.SendTraceTag(929445240U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "Cleaning up the configuration database registry key.");
				using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
				{
					Registry.LocalMachine.DeleteSubKey(SPUtilityInternal.VKEY_FPSEConfigDb, false);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(929445241U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "The following error was encountered while attempting to clean up the configuration database registry key: {0}", new object[] { ex.ToString() });
			}
			ULS.SendTraceTag(9246157U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.High, "The farm or config db were updated. Dropping the SPConfigurationDatabase cache root.");
			SPConfigurationDatabase spconfigurationDatabase = null;
			using (SPInitializeOnceLock.AcquireWriterLock())
			{
				spconfigurationDatabase = Interlocked.Exchange<SPConfigurationDatabase>(ref SPConfigurationDatabase.s_Local, null);
			}
			if (spconfigurationDatabase != null)
			{
				spconfigurationDatabase.Dispose();
			}
		}

		// Token: 0x06004DE5 RID: 19941 RVA: 0x0025DA6C File Offset: 0x0025BC6C
		internal static void InvalidateLocal()
		{
			ULS.SendTraceTag(6381768U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.High, "The farm or config db were updated.  Properties were updated in memory.  The cache is not being flushed.");
		}

		// Token: 0x06004DE6 RID: 19942 RVA: 0x0025DA84 File Offset: 0x0025BC84
		protected override void OnDeserialization()
		{
			base.OnDeserialization();
			try
			{
				if (!string.IsNullOrEmpty(SPConfigurationDatabase.RegistryConnectionString))
				{
					base.InvalidateConnectionString();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1634154342U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Could not invalidate the configuration database connection string. {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06004DE7 RID: 19943 RVA: 0x0025DAE8 File Offset: 0x0025BCE8
		private void UpdateRegistryConnectionWithTimerJob(string omConnection)
		{
			try
			{
				SPConfigurationDatabase.RegistryConnectionString = omConnection;
				SPRegistryUpdateJobDefinition spregistryUpdateJobDefinition = new SPRegistryUpdateJobDefinition(SPUtilityInternal.VKEY_FPSEConfigDb, SPConstants.ConfigDbDsnValueName, omConnection, SPFarm.Local.TimerService);
				spregistryUpdateJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
				spregistryUpdateJobDefinition.SkipOriginatingServer = false;
				SPTimerService timerService = this.Farm.TimerService;
				if (null != timerService)
				{
					SPRegistryUpdateJobDefinition value = timerService.JobDefinitions.GetValue<SPRegistryUpdateJobDefinition>(spregistryUpdateJobDefinition.Name);
					if (null != value)
					{
						value.Delete();
					}
				}
				spregistryUpdateJobDefinition.Update();
				ULS.SendTraceTag(17052874U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "After timer job updates registry, user needs to restart anything using the old connection string.");
			}
			catch (IdentityNotMappedException ex)
			{
				ULS.SendTraceTag(17052875U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "InvalidateConnectionString defaulting to base behavior before permissions are set: {0}", new object[] { ex.Message });
			}
		}

		// Token: 0x06004DE8 RID: 19944 RVA: 0x0025DBCC File Offset: 0x0025BDCC
		internal void EnsureRegistryConnectionStringMatchesObjectModel()
		{
			SPConfigurationDatabase.ConnectionStringHelper connectionStringHelper = new SPConfigurationDatabase.ConnectionStringHelper(new SPConfigurationDatabase.DBAccessCredentialProvider(this), base.IsSqlAzure);
			connectionStringHelper.EnsureRegistryConnectionStringMatchesObjectModel(SPConfigurationDatabase.RegistryConnectionString, base.ConnectionString.ToString(), delegate(string connectionString)
			{
				this.UpdateRegistryConnectionWithTimerJob(connectionString);
			});
		}

		// Token: 0x06004DE9 RID: 19945 RVA: 0x0025DC10 File Offset: 0x0025BE10
		private void ValidateSecondaryRegistryConnectionStringProperties()
		{
			string registryConnectionString = SPConfigurationDatabase.RegistryConnectionString;
			if (!string.IsNullOrEmpty(registryConnectionString))
			{
				SafeSqlConnectionStringBuilder safeSqlConnectionStringBuilder = new SafeSqlConnectionStringBuilder(registryConnectionString);
				StringComparer invariantCultureIgnoreCase = StringComparer.InvariantCultureIgnoreCase;
				if (invariantCultureIgnoreCase.Equals(safeSqlConnectionStringBuilder.InitialCatalog, base.ConnectionString.InitialCatalog) && invariantCultureIgnoreCase.Equals(safeSqlConnectionStringBuilder.FailoverPartner, base.ConnectionString.FailoverPartner) && invariantCultureIgnoreCase.Equals(safeSqlConnectionStringBuilder.UserID, base.ConnectionString.UserID) && invariantCultureIgnoreCase.Equals(safeSqlConnectionStringBuilder.Password, base.ConnectionString.Password) && invariantCultureIgnoreCase.Equals(safeSqlConnectionStringBuilder.NetworkLibrary, base.ConnectionString.NetworkLibrary) && safeSqlConnectionStringBuilder.MinPoolSize == base.ConnectionString.MinPoolSize && safeSqlConnectionStringBuilder.MaxPoolSize == base.ConnectionString.MaxPoolSize && safeSqlConnectionStringBuilder.MultiSubnetFailover == base.ConnectionString.MultiSubnetFailover && safeSqlConnectionStringBuilder.Pooling == base.ConnectionString.Pooling && safeSqlConnectionStringBuilder.Replication == base.ConnectionString.Replication)
				{
					if (safeSqlConnectionStringBuilder.IntegratedSecurity == base.ConnectionString.IntegratedSecurity)
					{
						return;
					}
				}
				try
				{
					SPConfigurationDatabase.RegistryConnectionString = base.DatabaseConnectionString;
				}
				catch (SecurityException)
				{
				}
			}
		}

		// Token: 0x06004DEA RID: 19946 RVA: 0x0025DD58 File Offset: 0x0025BF58
		internal void AddShellAccessRoleAdminDB(string user)
		{
			try
			{
				base.AddUserToShellAccessRole(user);
				base.SyncShellAccessRoleToAdminContent(user);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06004DEB RID: 19947 RVA: 0x0025DD88 File Offset: 0x0025BF88
		public override void Update()
		{
			if (this.Status == SPObjectStatus.Online)
			{
				string text = Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium);
				ULS.SendTraceTag(6345034U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Update to online SPConfigurationDatabase object will cause brief perf degradation. Callstack: {0}", new object[] { text });
				ULSEvent.eventSPConfigurationDatabaseUpdate.Send(SPSecurity.ProcessName, Process.GetCurrentProcess().Id, text);
			}
			base.Update();
		}

		// Token: 0x06004DEC RID: 19948 RVA: 0x0025DDEC File Offset: 0x0025BFEC
		private static Type GetBaseType(Type type)
		{
			if (type.BaseType == null)
			{
				return type;
			}
			if (type.BaseType.IsGenericType)
			{
				return SPConfigurationDatabase.GetBaseType(type.BaseType);
			}
			return type.BaseType;
		}

		// Token: 0x06004DED RID: 19949 RVA: 0x0025DE20 File Offset: 0x0025C020
		internal void SetObjectCacheWatcher(bool enable)
		{
			if (!SPKillSwitch.IsActivated(SPConfigurationDatabase.AddSetObjectCacheWatcherMethodKillSwitch, "2/2/2018", "Add SetObjectCacheWatchers method"))
			{
				ULS.SendTraceTag(35733987U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Setting Object Cache Watcher = {0}", new object[] { enable });
				if (this.m_ObjectCacheWatcher != null)
				{
					this.m_ObjectCacheWatcher.EnableRaisingEvents = enable;
				}
			}
		}

		// Token: 0x06004DEE RID: 19950 RVA: 0x0025DE80 File Offset: 0x0025C080
		public void Dispose()
		{
			ULS.SendTraceTag(846278763U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Disposing of an SPConfigurationDatabase reference from: {0}", new object[] { Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High) });
			try
			{
				if (this.m_ObjectCacheWatcher != null)
				{
					this.m_ObjectCacheWatcher.EnableRaisingEvents = false;
					this.m_ObjectCacheWatcher.Dispose();
					this.m_ObjectCacheWatcher = null;
				}
				if (this.m_SiteCacheWatcher != null)
				{
					this.m_SiteCacheWatcher.EnableRaisingEvents = false;
					this.m_SiteCacheWatcher.Dispose();
					this.m_SiteCacheWatcher = null;
				}
				if (this.m_ExtensionMapCacheWatcher != null)
				{
					this.m_ExtensionMapCacheWatcher.EnableRaisingEvents = false;
					this.m_ExtensionMapCacheWatcher.Dispose();
					this.m_ExtensionMapCacheWatcher = null;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(929445242U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "The following error was encountered while attempting to stop the filesystem cache watcher: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06004DEF RID: 19951 RVA: 0x0025DF68 File Offset: 0x0025C168
		private SPSiteLookupProvider GetSiteLookupProvider(SPDatabase sitemapProviderDb)
		{
			SPSiteLookupProvider spsiteLookupProvider = this.SiteLookupProvider;
			if (sitemapProviderDb != null)
			{
				if (sitemapProviderDb is SPSiteMapDatabase)
				{
					spsiteLookupProvider = new SPSiteMapDatabaseSiteLookupProvider(sitemapProviderDb as SPSiteMapDatabase);
				}
				else if (sitemapProviderDb is SPConfigurationDatabase)
				{
					spsiteLookupProvider = new SPConfigurationDatabaseSiteLookupProvider(sitemapProviderDb as SPConfigurationDatabase);
				}
			}
			ULS.SendTraceTag(4249030U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Verbose, "GetSiteLookupProvider - return sitemap lookup provider: {0}.", new object[] { spsiteLookupProvider.ToString() });
			return spsiteLookupProvider;
		}

		// Token: 0x06004DF0 RID: 19952 RVA: 0x0025DFD8 File Offset: 0x0025C1D8
		public override void AddBackupObjects(SPBackupRestoreObject parent)
		{
			SPBackupRestoreObject spbackupRestoreObject = parent.AddChild(this);
			spbackupRestoreObject.Information.SetParameter("SPDescription", SPResource.GetString("ConfigurationDatabaseDescription", new object[0]));
		}

		// Token: 0x1700155B RID: 5467
		// (get) Token: 0x06004DF1 RID: 19953 RVA: 0x0025E00D File Offset: 0x0025C20D
		// (set) Token: 0x06004DF2 RID: 19954 RVA: 0x0025E010 File Offset: 0x0025C210
		public override bool CanSelectForRestore
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x1700155C RID: 5468
		// (get) Token: 0x06004DF3 RID: 19955 RVA: 0x0025E012 File Offset: 0x0025C212
		// (set) Token: 0x06004DF4 RID: 19956 RVA: 0x0025E015 File Offset: 0x0025C215
		public override bool CanSelectForBackup
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x06004DF5 RID: 19957 RVA: 0x0025E018 File Offset: 0x0025C218
		public override bool OnPrepareBackup(object sender, SPBackupInformation info)
		{
			bool flag = base.OnPrepareBackup(sender, info);
			if (flag)
			{
				info.SetParameter("FarmId", this.Farm.Id);
			}
			return flag;
		}

		// Token: 0x06004DF6 RID: 19958 RVA: 0x0025E050 File Offset: 0x0025C250
		private bool RestoreConfigDbOnly(object sender, SPRestoreInformation info)
		{
			bool flag = true;
			SPRestore sprestore = (SPRestore)info.BackupRestore;
			SPRestoreSettings restoreSettings = sprestore.RestoreSettings;
			string parameter = info.GetParameter("ServerId");
			string parameter2 = info.GetParameter("InstanceId");
			string parameter3 = info.GetParameter("FarmId");
			if (!restoreSettings.RestoreConfigurationDatabaseOnly || string.IsNullOrEmpty(parameter) || string.IsNullOrEmpty(parameter2) || string.IsNullOrEmpty(parameter3))
			{
				throw new SPException(SPResource.GetString("RestoreConfigurationDatabaseValidationFailed", new object[0]));
			}
			string name = this.Name;
			string text;
			string text2;
			SPSqlConnectionString.SplitServerAndInstance(base.SqlBackupRestoreHelper.Server, out text, out text2);
			SqlConnection.ClearAllPools();
			flag = base.SqlBackupRestoreHelper.Run(info);
			if (!base.VerifyRestoreStatus(info))
			{
				SPSqlRestoreHelper spsqlRestoreHelper = base.SqlBackupRestoreHelper as SPSqlRestoreHelper;
				spsqlRestoreHelper.RemoveSingleUserMode();
			}
			base.VerifyRestoreStatus(info);
			string text3 = base.SqlBackupRestoreHelper.Server;
			if (base.SqlBackupRestoreHelper.HasNewServer)
			{
				text3 = base.SqlBackupRestoreHelper.NewServer;
			}
			if (info.RestoreMethod == SPRestoreMethodType.New)
			{
				info.Rename();
			}
			string text4;
			string text5;
			SPSqlConnectionString.SplitServerAndInstance(text3, out text4, out text5);
			((SPRestore)info.BackupRestore).ConnectionConfigDatabase = new SPSqlConnectionString(text4, text5, this.Name, base.Username, base.Password);
			SPSqlBackupRestoreConnection spsqlBackupRestoreConnection = new SPSqlBackupRestoreConnection(text3, this.Name, base.Username, base.Password);
			using (SqlCommand sqlCommand = SPSqlHelper.RenameConfigDatabase(this.Name))
			{
				info.Log(sqlCommand);
				SqlDataReader sqlDataReader = null;
				try
				{
					info.Log(DeploymentLogSeverity.Verbose, spsqlBackupRestoreConnection.ConnectionString);
					spsqlBackupRestoreConnection.Connect();
					sqlCommand.Connection = spsqlBackupRestoreConnection.Connection;
					sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
					if (!sqlDataReader.HasRows || !sqlDataReader.Read())
					{
						throw new SPException("Read failed");
					}
					int @int = sqlDataReader.GetInt32(0);
					if (@int != 2)
					{
						throw new SPException("Rename failed");
					}
				}
				finally
				{
					if (sqlDataReader != null)
					{
						sqlDataReader.Close();
						sqlDataReader.Dispose();
					}
				}
			}
			return flag;
		}

		// Token: 0x06004DF7 RID: 19959 RVA: 0x0025E268 File Offset: 0x0025C468
		public override bool OnRestore(object sender, SPRestoreInformation info)
		{
			bool flag = true;
			SPRestoreSettings sprestoreSettings = info.BackupRestore.Settings as SPRestoreSettings;
			if (sprestoreSettings != null && sprestoreSettings.RestoreConfigurationDatabaseOnly)
			{
				SqlConnection.ClearAllPools();
				this.RestoreConfigDbOnly(sender, info);
				if (!base.VerifyRestoreStatus(info))
				{
					SPSqlRestoreHelper spsqlRestoreHelper = base.SqlBackupRestoreHelper as SPSqlRestoreHelper;
					spsqlRestoreHelper.RemoveSingleUserMode();
				}
			}
			else if (sprestoreSettings == null || !sprestoreSettings.RestoreEntireFarm)
			{
				throw new SPException(SPResource.GetString("NotRestoringConfigurationDatabase", new object[0]));
			}
			if (SPServer.LocalServerRole == SPServerRole.SingleServer)
			{
				ULS.SendTraceTag(7905490U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
				SPServer.SetLocalServerRole(SPServerRole.WebFrontEnd);
			}
			return flag;
		}

		// Token: 0x06004DF8 RID: 19960 RVA: 0x0025E308 File Offset: 0x0025C508
		public override bool OnPostRestore(object sender, SPRestoreInformation info)
		{
			bool flag = true;
			SPRestoreSettings sprestoreSettings = info.BackupRestore.Settings as SPRestoreSettings;
			if (sprestoreSettings != null && sprestoreSettings.RestoreConfigurationDatabaseOnly)
			{
				flag = base.OnPostRestore(sender, info);
				if (!base.VerifyRestoreStatus(info))
				{
					throw new SPException("Cannot verify configuration database has been restored succesfully");
				}
			}
			return flag;
		}

		// Token: 0x06004DF9 RID: 19961 RVA: 0x0025E354 File Offset: 0x0025C554
		internal void AddUpgradeConvertedType(string typeName, Type typeTo)
		{
			typeName = typeName.ToUpper(CultureInfo.InvariantCulture);
			ULS.SendTraceTag(1702441331U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Caching type name [{0}] and it has been renamed to type [{1}] during upgrade.", new object[] { typeName, typeTo });
			if (this.m_dictUpgradeConvertedType == null)
			{
				this.m_dictUpgradeConvertedType = new Dictionary<string, Type>();
			}
			this.m_dictUpgradeConvertedType[typeName] = typeTo;
		}

		// Token: 0x06004DFA RID: 19962 RVA: 0x0025E3B4 File Offset: 0x0025C5B4
		internal Type FindUpgradeConvertedType(string typeName)
		{
			typeName = typeName.ToUpper(CultureInfo.InvariantCulture);
			ULS.SendTraceTag(1702441332U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Searching for any type which type name [{0}] might have been renamed into during upgrade.", new object[] { typeName });
			if (this.m_dictUpgradeConvertedType != null && this.m_dictUpgradeConvertedType.ContainsKey(typeName))
			{
				Type type = this.m_dictUpgradeConvertedType[typeName];
				ULS.SendTraceTag(1702441333U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Found type [{1}] which type name [{0}] might have been renamed into during upgrade.", new object[] { typeName, type });
				return type;
			}
			return null;
		}

		// Token: 0x06004DFB RID: 19963 RVA: 0x0025E43C File Offset: 0x0025C63C
		internal void ResolveObjectAndClassVersions(SPLog log)
		{
			this.ResolveObjectAndClassVersions(log, true, true);
		}

		// Token: 0x06004DFC RID: 19964 RVA: 0x0025E448 File Offset: 0x0025C648
		private void ResolveObjectAndClassVersions(SPLog log, bool handleTypesWithPathChanges, bool deleteObjectsOfUnresolvedType)
		{
			bool autoResolveMissingTypes = this.AutoResolveMissingTypes;
			try
			{
				log.DebugTag(2491361U, "Update classes and persisted objects so that the assembly qualified names in the serialized XML are referencing to the latest version found in the farm.");
				log.DebugTag(17342979U, string.Format(CultureInfo.InvariantCulture, "Parameters to the function. handleTypesWithPathChanges={0},deleteObjectsOfUnresolvedType={1}", new object[] { handleTypesWithPathChanges, deleteObjectsOfUnresolvedType }));
				this.AutoResolveMissingTypes = true;
				StringBuilder stringBuilder = new StringBuilder();
				List<Guid> list = new List<Guid>();
				List<Guid> list2 = new List<Guid>();
				List<Guid> list3 = new List<Guid>();
				IDictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
				int num = 0;
				int num2 = 0;
				using (SqlCommand sqlCommand = new SqlCommand("SELECT Id, FullName FROM Classes"))
				{
					using (SqlDataReader sqlDataReader = base.SqlSession.ExecuteReader(sqlCommand))
					{
						while (sqlDataReader.Read())
						{
							Guid guid = sqlDataReader.GetGuid(0);
							string @string = sqlDataReader.GetString(1);
							Type type = SPTypeSerializer.DeserializeType(@string, guid, true);
							if (type != null)
							{
								if (handleTypesWithPathChanges && string.Compare(@string, type.AssemblyQualifiedName, StringComparison.Ordinal) != 0)
								{
									log.DebugTag(2491362U, string.Format(CultureInfo.InvariantCulture, "Converting type (id = {0}) from {1} to {2}.", new object[] { guid, @string, type.AssemblyQualifiedName }));
									stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "UPDATE Classes SET FullName = '{0}' WHERE Id = '{1}';", new object[] { type.AssemblyQualifiedName, guid }));
									list.Add(guid);
									this.AddUpgradeConvertedType(@string, type);
								}
								else
								{
									log.DebugTag(2491363U, string.Format(CultureInfo.InvariantCulture, "Type {0} not changed (id = {1}).", new object[] { @string, guid }));
									list2.Add(guid);
								}
							}
							else
							{
								log.DebugTag(2491392U, string.Format(CultureInfo.InvariantCulture, "Cannot deserialize type {0} (id = {1}).", new object[] { @string, guid }));
								list3.Add(guid);
							}
						}
					}
				}
				SPCredentialManager.FallBackToV3RegKey = true;
				log.DebugTag(2491393U, string.Format(CultureInfo.InvariantCulture, "Updating objects table with new type names.", new object[0]));
				int num3 = 0;
				int num4 = 0;
				do
				{
					num3 = 0;
					num4 = 0;
					List<SPProcessIdentity> list4 = new List<SPProcessIdentity>();
					List<SPEncryptedString> list5 = new List<SPEncryptedString>();
					string text = "\r\n                DECLARE @ObjectLevelTbl TABLE (Id uniqueidentifier PRIMARY KEY, ClassId uniqueidentifier, Level int)\r\n                INSERT INTO @ObjectLevelTbl SELECT Id, ClassId, NULL FROM Objects\r\n\r\n                UPDATE \r\n                    @ObjectLevelTbl \r\n                SET \r\n                    Level=0 \r\n                FROM \r\n                    @ObjectLevelTbl AS O\r\n                LEFT OUTER JOIN\r\n                    Dependencies AS D\r\n                ON\r\n                    O.Id = D.ObjectId\r\n                WHERE\r\n                    D.ObjectId IS NULL\r\n\r\n                DECLARE @Level int\r\n                SET @Level = 0\r\n                WHILE EXISTS(\r\n                    SELECT TOP 1 Id FROM @ObjectLevelTbl WHERE Level IS NULL)\r\n                BEGIN\r\n                    UPDATE\r\n                        @ObjectLevelTbl\r\n                    SET\r\n                        Level = @Level + 1\r\n                    WHERE\r\n                        Id IN (\r\n                            SELECT \r\n                                D.ObjectId\r\n                            FROM\r\n                                @ObjectLevelTbl AS OD\r\n                            INNER JOIN\r\n                                Dependencies AS D\r\n                            ON\r\n                                OD.Id = D.DependantId\r\n                            WHERE\r\n                                OD.Level = @Level\r\n                            )\r\n                    SET @Level = @Level + 1\r\n                END\r\n                SELECT Id, ClassId, Level FROM @ObjectLevelTbl ORDER BY Level DESC\r\n                ";
					if (SPKillSwitch.IsActivated(SPConfigurationDatabase.s_SPEED_ConfigDB_useGetConfigObjectsInOrderNew, "03/07/2016", "useGetConfigObjectsInOrderNew"))
					{
						text = "            \r\n                DECLARE @ObjectLevelTbl TABLE (Id uniqueidentifier PRIMARY KEY, ClassId uniqueidentifier, Level int)\r\n                INSERT INTO @ObjectLevelTbl SELECT Id, ClassId, NULL FROM Objects\r\n\r\n                UPDATE \r\n                    @ObjectLevelTbl \r\n                SET \r\n                    Level=0 \r\n                FROM \r\n                    @ObjectLevelTbl AS O\r\n                LEFT OUTER JOIN\r\n                    Dependencies AS D\r\n                ON\r\n                    O.Id = D.ObjectId\r\n                WHERE\r\n                    D.ObjectId IS NULL\r\n\r\n                DECLARE @Level int\r\n                SET @Level = 0\r\n                WHILE EXISTS(\r\n                    SELECT TOP 1 Id FROM @ObjectLevelTbl WHERE Level IS NULL)\r\n                BEGIN\r\n                    UPDATE\r\n                        @ObjectLevelTbl\r\n                    SET\r\n                        Level = @Level + 1\r\n                    WHERE\r\n                        Id IN (\r\n                            SELECT \r\n                                OL.Id\r\n                            FROM\r\n                                @ObjectLevelTbl AS OL\r\n                            JOIN\r\n                                Dependencies AS D\r\n                            ON\r\n                                OL.Id = D.ObjectId\r\n                            JOIN\r\n                                @ObjectLevelTbl AS OD\r\n                            ON\r\n                                OD.Id = D.DependantId\r\n                            WHERE\r\n                                OD.Level = @Level\r\n                            )\r\n                    SET @Level = @Level + 1\r\n                END                \r\n                SELECT Id, ClassId, Level FROM @ObjectLevelTbl ORDER BY Level DESC\r\n                ";
					}
					using (SqlCommand sqlCommand2 = new SqlCommand(text))
					{
						sqlCommand2.CommandTimeout = Math.Max(base.SqlSession.MinimumCommandTimeout, 900);
						using (SqlDataReader sqlDataReader2 = base.SqlSession.ExecuteReader(sqlCommand2))
						{
							while (sqlDataReader2.Read())
							{
								Guid guid2 = sqlDataReader2.GetGuid(0);
								Guid guid3 = sqlDataReader2.GetGuid(1);
								if (handleTypesWithPathChanges && list.Contains(guid3))
								{
									num++;
									log.DebugTag(2491394U, string.Format(CultureInfo.InvariantCulture, "Retrieving and updating object {0} because its class id {1} is also being updated.", new object[] { guid2, guid3 }));
									SPPersistedObject @object = this.GetObject(guid2);
									if (@object == null)
									{
										if (guid3 != new Guid("49CD1407-C4CD-44a0-8E45-3E355107F9C9"))
										{
											log.WarningTag(2491395U, string.Format(CultureInfo.InvariantCulture, "Object with Id {0} and class id {1} could not be deserialized. Most likely its type is no longer a sub class of SPPersistedObject.", new object[] { guid2, guid3 }));
										}
									}
									else
									{
										if (@object is SPTimerService)
										{
											@object.Name = SPConstants.TimerServiceName;
										}
										else if (@object is SPAdministrationService)
										{
											@object.Name = SPConstants.AdminServiceName;
										}
										else if (@object is SPWriterService)
										{
											@object.Name = SPConstants.VssWriterServiceName;
										}
										SPProcessIdentity spprocessIdentity = @object as SPProcessIdentity;
										if (null != spprocessIdentity)
										{
											SPPersistedObject sppersistedObject = null;
											try
											{
												sppersistedObject = spprocessIdentity.Parent;
											}
											catch (InvalidOperationException)
											{
											}
											if (sppersistedObject != null)
											{
												list4.Add(spprocessIdentity);
											}
											else
											{
												log.DebugTag(2491396U, string.Format(CultureInfo.InvariantCulture, "SPProcessIdentity object {0} is not updated because its parent's type cannot be resolved yet.", new object[] { guid2, guid3 }));
											}
										}
										else if (!(@object is SPConfigurationDatabase))
										{
											SPEncryptedString spencryptedString = @object as SPEncryptedString;
											if (null != spencryptedString)
											{
												list5.Add(spencryptedString);
											}
											else
											{
												@object.BaseUpdate();
											}
										}
									}
								}
								else if (list3.Contains(guid3))
								{
									int @int = sqlDataReader2.GetInt32(2);
									log.DebugTag(17342981U, string.Format(CultureInfo.InvariantCulture, "Object of unresolved type is being handled. Its level={0}", new object[] { @int }));
									if (deleteObjectsOfUnresolvedType && @int == 0)
									{
										log.DebugTag(17342982U, string.Format(CultureInfo.InvariantCulture, "Object {0} is deleted because its class id {1} does not load and no other objects depend on it.", new object[] { guid2, guid3 }));
										this.DeleteObject(guid2);
										num3++;
									}
									else
									{
										string objectXml = this.GetObjectXml(guid2);
										bool flag = this.ModifyFaultyAttributeOfObjectXml(ref objectXml, true);
										if (flag)
										{
											dictionary[guid2] = objectXml;
										}
										num4++;
									}
								}
								else
								{
									num2++;
									log.DebugTag(2491397U, string.Format(CultureInfo.InvariantCulture, "Object {0} is not updated because its class id {1} is not being updated either.", new object[] { guid2, guid3 }));
								}
							}
						}
					}
					if (handleTypesWithPathChanges)
					{
						log.DebugTag(2491398U, string.Format(CultureInfo.InvariantCulture, "[{0}] objects are updated, and [{1}] objects are skipped.", new object[] { num, num2 }));
						log.DebugTag(2491399U, string.Format(CultureInfo.InvariantCulture, "[{0}] SPProcessIdentify objects needs to be updated.", new object[] { list4.Count }));
						foreach (SPEncryptedString spencryptedString2 in list5)
						{
							spencryptedString2.UpgradeToV4Encryption();
							spencryptedString2.BaseUpdate();
						}
						foreach (SPProcessIdentity spprocessIdentity2 in list4)
						{
							log.DebugTag(2491400U, string.Format(CultureInfo.InvariantCulture, "Upgrading SPProcessIdentity Object id = [{0}]", new object[] { spprocessIdentity2.Id }));
							spprocessIdentity2.UpgradeToV4ManagedAccount();
							spprocessIdentity2.BaseUpdate();
						}
						if (list.Count > 0)
						{
							using (SqlCommand sqlCommand3 = new SqlCommand(stringBuilder.ToString()))
							{
								log.DebugTag(2491401U, string.Format(CultureInfo.InvariantCulture, "Updating Classes table with {0} new type names.", new object[] { list.Count }));
								base.SqlSession.ExecuteNonQuery(sqlCommand3);
							}
						}
					}
					if (list3.Count > 0)
					{
						log.DebugTag(17342983U, string.Format(CultureInfo.InvariantCulture, "{0} Types could not be loaded. Will be updating objects of those types.", new object[] { list3.Count }));
						foreach (Guid guid4 in dictionary.Keys)
						{
							this.UpdatePropertiesXMLInDB(guid4, dictionary[guid4]);
						}
					}
					handleTypesWithPathChanges = false;
					log.DebugTag(17961676U, string.Format(CultureInfo.InvariantCulture, "{0} objects of unresolved types have been deleted. {1} objects of unresolved types are not deleted because of dependencies.", new object[] { num3, num4 }));
					if (num3 > 0 && num4 > 0)
					{
						log.DebugTag(17961677U, "Will make one more pass of the objects to see if any of the unresolved objects could be deleted because their dependencies are removed.");
					}
				}
				while (num3 > 0 && num4 > 0);
			}
			finally
			{
				SPCredentialManager.FallBackToV3RegKey = false;
				this.AutoResolveMissingTypes = autoResolveMissingTypes;
			}
		}

		// Token: 0x06004DFD RID: 19965 RVA: 0x0025ED64 File Offset: 0x0025CF64
		private string GetObjectXml(Guid id)
		{
			string text = null;
			this.FetchObject(id, out text);
			return text;
		}

		// Token: 0x06004DFE RID: 19966 RVA: 0x0025ED80 File Offset: 0x0025CF80
		private void MakeObjectLoadable(Guid id)
		{
			string objectXml = this.GetObjectXml(id);
			bool flag = false;
			if (!string.IsNullOrEmpty(objectXml))
			{
				flag = this.ModifyFaultyAttributeOfObjectXml(ref objectXml, false);
			}
			if (flag)
			{
				this.UpdatePropertiesXMLInDB(id, objectXml);
			}
		}

		// Token: 0x06004DFF RID: 19967 RVA: 0x0025EDB4 File Offset: 0x0025CFB4
		private bool ModifyFaultyAttributeOfObjectXml(ref string serializedObject, bool markFaulty)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(serializedObject);
			bool flag = markFaulty;
			XmlAttribute xmlAttribute = xmlDocument.DocumentElement.Attributes[SPConstants.SerializedFaultyTypeElement];
			if (xmlAttribute != null && xmlAttribute.Value != null && string.CompareOrdinal(xmlAttribute.Value, "True") == 0)
			{
				flag = !markFaulty;
			}
			if (flag)
			{
				if (markFaulty)
				{
					xmlDocument.DocumentElement.SetAttribute(SPConstants.SerializedFaultyTypeElement, "True");
				}
				else
				{
					xmlDocument.DocumentElement.SetAttribute(SPConstants.SerializedFaultyTypeElement, "False");
				}
			}
			serializedObject = xmlDocument.OuterXml;
			return flag;
		}

		// Token: 0x06004E00 RID: 19968 RVA: 0x0025EE50 File Offset: 0x0025D050
		private void UpdatePropertiesXMLInDB(Guid id, string propertiesXml)
		{
			string text = "UPDATE Objects SET Properties = @Properties WHERE Id = @Id";
			using (SqlCommand sqlCommand = new SqlCommand(text))
			{
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@Id", SqlDbType.UniqueIdentifier);
				sqlParameter.Value = id;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@Properties", SqlDbType.NVarChar);
				sqlParameter2.Value = propertiesXml;
				base.SqlSession.ExecuteNonQuery(sqlCommand);
			}
		}

		// Token: 0x06004E01 RID: 19969 RVA: 0x0025EECC File Offset: 0x0025D0CC
		SPPersistedObject ISPPersistedStoreProvider.GetParent(SPPersistedObject persistedObject)
		{
			SPPersistedObject @object = this.GetObject(persistedObject.ParentId);
			if (@object == null && persistedObject.GetType() != typeof(SPFarm))
			{
				throw new InvalidOperationException();
			}
			return @object;
		}

		// Token: 0x06004E02 RID: 19970 RVA: 0x0025EF0D File Offset: 0x0025D10D
		SPPersistedObject ISPPersistedStoreProvider.GetObject(Guid id)
		{
			return this.GetObject(id);
		}

		// Token: 0x06004E03 RID: 19971 RVA: 0x0025EF16 File Offset: 0x0025D116
		SPPersistedObject ISPPersistedStoreProvider.GetObject(string name, Guid parentId, Type type)
		{
			return this.GetObject(name, parentId, type);
		}

		// Token: 0x06004E04 RID: 19972 RVA: 0x0025EF21 File Offset: 0x0025D121
		long ISPPersistedStoreProvider.PutObject(SPPersistedObject persistedObject, bool ensure)
		{
			return this.PutObject(persistedObject, ensure);
		}

		// Token: 0x06004E05 RID: 19973 RVA: 0x0025EF2C File Offset: 0x0025D12C
		object ISPPersistedStoreProvider.CloneObject(SPPersistedObject persistedObject)
		{
			string text = persistedObject.Id.ToString();
			ULS.SendTraceTag(9319323U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "Cloning object {0}", new object[] { text });
			SPPersistedObject sppersistedObject = this.GetObject(persistedObject.Id, false, true);
			if (sppersistedObject == null)
			{
				ULS.SendTraceTag(9319324U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Monitorable, "CloneObject returned null for object {0}", new object[] { text });
				int i = 1;
				while (i <= 3)
				{
					Thread.Sleep(SPServer.GetDelay(i));
					i++;
					sppersistedObject = this.GetObject(persistedObject.Id, false, true);
					if (sppersistedObject != null)
					{
						ULS.SendTraceTag(9319325U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "CloneObject returned a good result after {0} tries", new object[] { i });
						return sppersistedObject;
					}
				}
			}
			return sppersistedObject;
		}

		// Token: 0x06004E06 RID: 19974 RVA: 0x0025F00F File Offset: 0x0025D20F
		void ISPPersistedStoreProvider.DeleteObject(SPPersistedObject persistedObject)
		{
			this.DeleteObject(persistedObject);
		}

		// Token: 0x06004E07 RID: 19975 RVA: 0x0025F018 File Offset: 0x0025D218
		void ISPPersistedStoreProvider.InvalidateCache(SPPersistedObject persistedObject)
		{
			this.InvalidateNameCache(persistedObject);
			this.InvalidateCache(persistedObject.Id);
			SPPersistedObjectCollectionCache.InvalidateCache(persistedObject, false, SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh);
		}

		// Token: 0x06004E08 RID: 19976 RVA: 0x0025F03A File Offset: 0x0025D23A
		void ISPPersistedStoreProvider.InvalidateCollectionCache(Guid objectId, Type objectType, SPPersistedObjectChangeEvent changeType)
		{
			SPPersistedObjectCollectionCache.InvalidateCache(this, objectId, objectType, changeType, !SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh, SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh);
		}

		// Token: 0x06004E09 RID: 19977 RVA: 0x0025F054 File Offset: 0x0025D254
		ICollection<Guid> ISPPersistedStoreProvider.GetBackingList<U>(SPPersistedObjectCollection<U> persistedCollection)
		{
			List<Guid> list = SPPersistedObjectCollectionCache.Get<U>(persistedCollection);
			if (!SPKillSwitch.IsActivated(SPConfigurationDatabase.s_SPEED_ConfigDB_sortConfigCollectionsByComparison2KillSwitch, "03/04/2016", "sortConfigCollectionsByComparison2") && persistedCollection.Comparison != null && list.Count > 0)
			{
				ULS.SendTraceTag(18127010U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.VerboseEx, "Sorting the collection [{0}] of object type [{1}] with type GUID [{2}].", new object[]
				{
					persistedCollection.GetType().ToString(),
					typeof(U).ToString(),
					typeof(U).GUID
				});
				list = new List<Guid>(list);
				try
				{
					List<U> list2 = new List<U>();
					foreach (Guid guid in list)
					{
						U value = persistedCollection.GetValue<U>(guid);
						if (value != null)
						{
							list2.Add(value);
						}
					}
					list2.Sort(persistedCollection.Comparison);
					list.Clear();
					foreach (U u in list2)
					{
						list.Add(u.Id);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1698259559U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "Sorting the collection of type {0} failed with the following error {1}.", new object[]
					{
						typeof(U).ToString(),
						ex.ToString()
					});
				}
			}
			return list;
		}

		// Token: 0x06004E0A RID: 19978 RVA: 0x0025F208 File Offset: 0x0025D408
		bool ISPPersistedStoreProvider.DoesCurrentUserHaveWritePermission(SPPersistedObject persistedObject)
		{
			if (!SPSecurity.AdministrationAllowedInCurrentProcess)
			{
				return false;
			}
			SPFarm spfarm = ((persistedObject is SPFarm) ? (persistedObject as SPFarm) : this.Farm);
			if (!(null == spfarm))
			{
				return spfarm.CurrentUserIsAdministrator();
			}
			return SPFarm.CurrentUserIsBoxAdministrator();
		}

		// Token: 0x1700155D RID: 5469
		// (get) Token: 0x06004E0B RID: 19979 RVA: 0x0025F24A File Offset: 0x0025D44A
		SPFarm ISPPersistedStoreProvider.Farm
		{
			get
			{
				return this.Farm;
			}
		}

		// Token: 0x1700155E RID: 5470
		// (get) Token: 0x06004E0C RID: 19980 RVA: 0x0025F252 File Offset: 0x0025D452
		SPConfigurationDatabase ISPPersistedStoreProvider.ConfigurationDatabase
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700155F RID: 5471
		// (get) Token: 0x06004E0D RID: 19981 RVA: 0x0025F255 File Offset: 0x0025D455
		string ISPPersistedStoreProvider.Name
		{
			get
			{
				return base.ConnectionString.InitialCatalog;
			}
		}

		// Token: 0x17001560 RID: 5472
		// (get) Token: 0x06004E0E RID: 19982 RVA: 0x0025F262 File Offset: 0x0025D462
		public bool SupportsRetrievingDeletedSiteInfoDatabases
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.3.0");
			}
		}

		// Token: 0x17001561 RID: 5473
		// (get) Token: 0x06004E0F RID: 19983 RVA: 0x0025F279 File Offset: 0x0025D479
		public bool SupportsExcludePathFilterInGetSiteInfoDatabases
		{
			get
			{
				return this.StoredProceduresSchemaVersion >= new Version("16.0.11.0");
			}
		}

		// Token: 0x06004E10 RID: 19984 RVA: 0x0025F290 File Offset: 0x0025D490
		internal void SetSourceSiteId(Guid siteId, Guid sourceSiteId)
		{
			this.SetSourceSiteId(siteId, sourceSiteId, null);
		}

		// Token: 0x06004E11 RID: 19985 RVA: 0x0025F29C File Offset: 0x0025D49C
		internal void SetSourceSiteId(Guid siteId, Guid sourceSiteId, SPDatabase sitemapProviderDb)
		{
			ISPSiteLookupProviderEvalSites ispsiteLookupProviderEvalSites = this.GetSiteLookupProvider(sitemapProviderDb) as ISPSiteLookupProviderEvalSites;
			if (ispsiteLookupProviderEvalSites != null)
			{
				ispsiteLookupProviderEvalSites.SetSourceSiteId(siteId, sourceSiteId);
				return;
			}
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "SiteLookupProvider [{0}] does not implement ISPSiteLookupProvider interface", new object[] { this.SiteLookupProvider.GetType().Name }));
		}

		// Token: 0x06004E12 RID: 19986 RVA: 0x0025F2F4 File Offset: 0x0025D4F4
		public ArrayList LookupEvalSites(SPWebApplication application, Guid siteSubscriptionId)
		{
			ISPSiteLookupProviderEvalSites ispsiteLookupProviderEvalSites = this.SiteLookupProvider as ISPSiteLookupProviderEvalSites;
			if (ispsiteLookupProviderEvalSites != null)
			{
				return ispsiteLookupProviderEvalSites.LookupEvalSites(application, siteSubscriptionId);
			}
			throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "SiteLookupProvider [{0}] does not implement ISPSiteLookupProviderEvalSites interface", new object[] { this.SiteLookupProvider.GetType().Name }));
		}

		// Token: 0x04002F8D RID: 12173
		internal const string s_sqlstrGetConfigObjectsInOrder = "            \r\n                DECLARE @ObjectLevelTbl TABLE (Id uniqueidentifier PRIMARY KEY, ClassId uniqueidentifier, Level int)\r\n                INSERT INTO @ObjectLevelTbl SELECT Id, ClassId, NULL FROM Objects\r\n\r\n                UPDATE \r\n                    @ObjectLevelTbl \r\n                SET \r\n                    Level=0 \r\n                FROM \r\n                    @ObjectLevelTbl AS O\r\n                LEFT OUTER JOIN\r\n                    Dependencies AS D\r\n                ON\r\n                    O.Id = D.ObjectId\r\n                WHERE\r\n                    D.ObjectId IS NULL\r\n\r\n                DECLARE @Level int\r\n                SET @Level = 0\r\n                WHILE EXISTS(\r\n                    SELECT TOP 1 Id FROM @ObjectLevelTbl WHERE Level IS NULL)\r\n                BEGIN\r\n                    UPDATE\r\n                        @ObjectLevelTbl\r\n                    SET\r\n                        Level = @Level + 1\r\n                    WHERE\r\n                        Id IN (\r\n                            SELECT \r\n                                OL.Id\r\n                            FROM\r\n                                @ObjectLevelTbl AS OL\r\n                            JOIN\r\n                                Dependencies AS D\r\n                            ON\r\n                                OL.Id = D.ObjectId\r\n                            JOIN\r\n                                @ObjectLevelTbl AS OD\r\n                            ON\r\n                                OD.Id = D.DependantId\r\n                            WHERE\r\n                                OD.Level = @Level\r\n                            )\r\n                    SET @Level = @Level + 1\r\n                END                \r\n                SELECT Id, ClassId, Level FROM @ObjectLevelTbl ORDER BY Level DESC\r\n                ";

		// Token: 0x04002F8E RID: 12174
		internal const string s_sqlstrGetConfigObjectsInOrderNew = "\r\n                DECLARE @ObjectLevelTbl TABLE (Id uniqueidentifier PRIMARY KEY, ClassId uniqueidentifier, Level int)\r\n                INSERT INTO @ObjectLevelTbl SELECT Id, ClassId, NULL FROM Objects\r\n\r\n                UPDATE \r\n                    @ObjectLevelTbl \r\n                SET \r\n                    Level=0 \r\n                FROM \r\n                    @ObjectLevelTbl AS O\r\n                LEFT OUTER JOIN\r\n                    Dependencies AS D\r\n                ON\r\n                    O.Id = D.ObjectId\r\n                WHERE\r\n                    D.ObjectId IS NULL\r\n\r\n                DECLARE @Level int\r\n                SET @Level = 0\r\n                WHILE EXISTS(\r\n                    SELECT TOP 1 Id FROM @ObjectLevelTbl WHERE Level IS NULL)\r\n                BEGIN\r\n                    UPDATE\r\n                        @ObjectLevelTbl\r\n                    SET\r\n                        Level = @Level + 1\r\n                    WHERE\r\n                        Id IN (\r\n                            SELECT \r\n                                D.ObjectId\r\n                            FROM\r\n                                @ObjectLevelTbl AS OD\r\n                            INNER JOIN\r\n                                Dependencies AS D\r\n                            ON\r\n                                OD.Id = D.DependantId\r\n                            WHERE\r\n                                OD.Level = @Level\r\n                            )\r\n                    SET @Level = @Level + 1\r\n                END\r\n                SELECT Id, ClassId, Level FROM @ObjectLevelTbl ORDER BY Level DESC\r\n                ";

		// Token: 0x04002F8F RID: 12175
		private SPVolatileCache<SPConfigurationDatabase.QualifiedObjectName, Guid> m_NameCache = new SPVolatileCache<SPConfigurationDatabase.QualifiedObjectName, Guid>("Configuration Object Name Lookup Cache");

		// Token: 0x04002F90 RID: 12176
		private SPLoggedVolatileCache<Guid, SPPersistedObject> m_ObjectCache = new SPLoggedVolatileCache<Guid, SPPersistedObject>("Configuration Object Cache");

		// Token: 0x04002F91 RID: 12177
		private SPFileSystemCache m_FileSystemCache = new SPFileSystemCache();

		// Token: 0x04002F92 RID: 12178
		private SPConfigurationDatabase.SPFileSystemObjectCacheWatcher m_ObjectCacheWatcher;

		// Token: 0x04002F93 RID: 12179
		private SPConfigurationDatabase.SPFileSystemSiteCacheWatcher m_SiteCacheWatcher;

		// Token: 0x04002F94 RID: 12180
		private SPConfigurationDatabase.SPFileSystemExtensionMapCacheWatcher m_ExtensionMapCacheWatcher;

		// Token: 0x04002F95 RID: 12181
		private static SPConfigurationDatabase s_Local;

		// Token: 0x04002F96 RID: 12182
		private long m_LastCacheRefresh;

		// Token: 0x04002F97 RID: 12183
		private static string s_CacheIniFile = "cache.ini";

		// Token: 0x04002F98 RID: 12184
		private SPFarm m_Farm;

		// Token: 0x04002F99 RID: 12185
		internal static ConcurrentDictionary<Guid, bool> s_ObjectsInNativeConfigurationCache = new ConcurrentDictionary<Guid, bool>();

		// Token: 0x04002F9A RID: 12186
		private bool m_LoggedDatabaseCapacityWarning;

		// Token: 0x04002F9B RID: 12187
		private bool m_LoggedDatabaseCapacityError;

		// Token: 0x04002F9C RID: 12188
		private bool m_AutoResolveMissingTypes;

		// Token: 0x04002F9D RID: 12189
		private bool m_NoUpdate;

		// Token: 0x04002F9E RID: 12190
		internal SPSiteLookupProvider m_SiteLookupProvider;

		// Token: 0x04002F9F RID: 12191
		private static bool? s_mainProcessModuleValidated = null;

		// Token: 0x04002FA0 RID: 12192
		private static bool s_InDatabaseProvision = false;

		// Token: 0x04002FA1 RID: 12193
		private static bool s_EverMadeChangesInThisProcess = false;

		// Token: 0x04002FA2 RID: 12194
		private static bool s_FailedLastRefreshInThisProcess = false;

		// Token: 0x04002FA3 RID: 12195
		private static bool s_AllowDerivedCollectionCacheBuild = true;

		// Token: 0x04002FA4 RID: 12196
		internal static SPCachePerformanceProvider s_ObjectCacheProvider = new SPCachePerformanceProvider();

		// Token: 0x04002FA5 RID: 12197
		internal static SPCachePerformanceProvider s_NameCacheProvider = new SPCachePerformanceProvider();

		// Token: 0x04002FA6 RID: 12198
		private static string s_RecursionTestString = "IN_REFRESH_CACHE";

		// Token: 0x04002FA7 RID: 12199
		private static readonly string[] s_AdminSprocsUsedByContentApplications = new string[]
		{
			"proc_dropEmailEnabledList", "proc_dropEmailEnabledListsByWeb", "proc_dropPendingDistributionList", "proc_dropSiteMap", "proc_putDeletedSiteMap", "proc_dropSiteMap2", "proc_hideSiteMap", "proc_unhideSiteMap", "proc_getDeletedSitesByUrl", "proc_getDeletedSitesByQuery",
			"proc_getDeletedSitesBySiteId", "proc_getDeletedSite", "proc_getDependentObjectsByBaseClass", "proc_getDependentObjectsByBaseClass_CTE", "proc_getEmailEnabledListByAlias", "proc_getObjectsByBaseClass", "proc_getObjectsByBaseClass_CTE", "proc_getObjectsByClass", "proc_getFile", "proc_getSiteCount",
			"proc_GetSiteInfoFromAppSiteDomainPrefix", "proc_getSiteInfoOfHostHeaderSite", "proc_getSiteIds", "proc_getSiteIdAndZoneOfHostHeaderSite", "proc_getSiteMap", "proc_getSiteMapById", "proc_getSiteNames", "proc_getSubscriptionIds", "proc_gettemplate", "proc_markForDeletionEmailEnabledList",
			"proc_markForDeletionEmailEnabledListsBySite", "proc_markForDeletionEmailEnabledListsByWeb", "proc_putDistributionListToDelete", "proc_putEmailEnabledList", "proc_putPendingDistributionList", "proc_putSiteMap", "proc_getObject", "proc_setSubscription", "proc_setSourceSiteId", "proc_getEvalSites",
			"proc_SetAppSiteDomainPrefix", "proc_addUrlToSite", "proc_setZoneForUrl", "proc_getUrlsForSite", "proc_deleteCacheConfigEntry", "proc_deleteCacheConfigEntries", "proc_getCacheConfigEntry", "proc_getCacheConfigEntries", "proc_getCacheClusterConfigUtcTime", "proc_getCacheConfigEntry",
			"proc_insertCacheConfigEntry", "proc_getCacheClusterConfigSchemaVersion", "proc_updateCacheConfigEntry", "proc_setSubscriptionName", "proc_getContentDatabaseIdsWithSubscriptionName", "proc_getContentDatabaseIds", "proc_createNewAppSiteDomainIds", "proc_getSiteSubscriptionsInWebApplication", "proc_getSiteInfoDatabases", "proc_getDiskUsedDatabases",
			"proc_DeleteExtensionMap", "proc_GetAllExtensionMap", "proc_GetExtensionMap", "proc_SetExtensionMap", "proc_ResetExtensionMap", "proc_RestoreExtensionMap", "proc_GetDefaultExtensionDataHost", "proc_getSiteSubscriptionsInContentDB", "proc_checkSubscriptionIdExistsInFarm", "proc_checkSubscriptionIdExistsInWebApplication",
			"proc_checkSubscriptionIdExistsInContentDB", "proc_getSiteCountBySubscriptionIdAndPathPrefix", "proc_SetExtensionMapV2", "proc_ResetExtensionMapV2"
		};

		// Token: 0x04002FA8 RID: 12200
		private static readonly string[] s_AdminTablesUsedByContentApplications = new string[] { "[dbo].[Versions]" };

		// Token: 0x04002FA9 RID: 12201
		private static readonly string[] s_AdminTvpsUsedByContentApplications = new string[] { "tvpSiteUrls2", "tvpArrayOfGuids" };

		// Token: 0x04002FAA RID: 12202
		internal static readonly Guid AddSetObjectCacheWatcherMethodKillSwitch = new Guid("a54d28b3-12ba-49ae-8820-7849441f27c2");

		// Token: 0x04002FAB RID: 12203
		private static readonly Guid s_SPEED_ConfigDB_tolerateMatchingMemoryAndFileVersionsInGetObjectExceptOnFailedRefreshKillSwitch = new Guid("56fd3ae2-80b6-4c1b-93be-983c0a02f78c");

		// Token: 0x04002FAC RID: 12204
		private static Guid s_nullGuid = Guid.NewGuid();

		// Token: 0x04002FAD RID: 12205
		private Dictionary<string, Type> m_dictUpgradeConvertedType;

		// Token: 0x04002FAE RID: 12206
		private static readonly Guid s_SPEED_ConfigDB_useGetConfigObjectsInOrderNew = new Guid("bc37b220-dc19-4835-b812-05fe15779b7a");

		// Token: 0x04002FAF RID: 12207
		private static readonly Guid s_SPEED_ConfigDB_sortConfigCollectionsByComparison2KillSwitch = new Guid("b939d5e5-0a74-4f8f-a959-0f89cb52aa07");

		// Token: 0x020007BD RID: 1981
		[Flags]
		internal enum RefreshCacheFlags
		{
			// Token: 0x04002FB2 RID: 12210
			None = 0,
			// Token: 0x04002FB3 RID: 12211
			FullRefresh = 1,
			// Token: 0x04002FB4 RID: 12212
			SkipDerivedCollectionCacheBuild = 2,
			// Token: 0x04002FB5 RID: 12213
			SkipSetFlagOnFailure = 4,
			// Token: 0x04002FB6 RID: 12214
			CheckExistingObjectCacheEntries = 8,
			// Token: 0x04002FB7 RID: 12215
			SkipTombstoneFetch = 16,
			// Token: 0x04002FB8 RID: 12216
			Default = 0
		}

		// Token: 0x020007BE RID: 1982
		public interface ILogger
		{
			// Token: 0x06004E16 RID: 19990
			void LogVerbose(uint tag, string message);

			// Token: 0x06004E17 RID: 19991
			void LogOk(uint tag, string message);

			// Token: 0x06004E18 RID: 19992
			void LogError(uint tag, string message);
		}

		// Token: 0x020007BF RID: 1983
		internal class UlsDatabaseLogger : SPConfigurationDatabase.ILogger
		{
			// Token: 0x06004E19 RID: 19993 RVA: 0x0025F6C1 File Offset: 0x0025D8C1
			public void LogVerbose(uint tag, string message)
			{
				ULS.SendTraceTag(tag, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, message);
			}

			// Token: 0x06004E1A RID: 19994 RVA: 0x0025F6D1 File Offset: 0x0025D8D1
			public void LogOk(uint tag, string message)
			{
				ULS.SendTraceTag(tag, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, message);
			}

			// Token: 0x06004E1B RID: 19995 RVA: 0x0025F6E1 File Offset: 0x0025D8E1
			public void LogError(uint tag, string message)
			{
				ULS.SendTraceTag(tag, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, message);
			}
		}

		// Token: 0x020007C0 RID: 1984
		public interface IKillSwitch
		{
			// Token: 0x06004E1D RID: 19997
			bool IsActivated(Guid id, string lastModifiedDate, string label);
		}

		// Token: 0x020007C1 RID: 1985
		public class KillSwitchProvider : SPConfigurationDatabase.IKillSwitch
		{
			// Token: 0x06004E1E RID: 19998 RVA: 0x0025F6F9 File Offset: 0x0025D8F9
			public bool IsActivated(Guid id, string lastModifiedDate, string label)
			{
				return SPKillSwitch.IsActivated(id, lastModifiedDate, label);
			}
		}

		// Token: 0x020007C2 RID: 1986
		public interface IConnectionStringHelper
		{
			// Token: 0x06004E20 RID: 20000
			void EnsureRegistryConnectionStringMatchesObjectModel(string regConnection, string omConnection, Action<string> changeRegistry);

			// Token: 0x06004E21 RID: 20001
			string GetConnectionStringForLogging(string connectionString);
		}

		// Token: 0x020007C3 RID: 1987
		internal class ConnectionStringHelper : SPConfigurationDatabase.IConnectionStringHelper
		{
			// Token: 0x17001562 RID: 5474
			// (get) Token: 0x06004E22 RID: 20002 RVA: 0x0025F70B File Offset: 0x0025D90B
			// (set) Token: 0x06004E23 RID: 20003 RVA: 0x0025F713 File Offset: 0x0025D913
			public bool IsSqlAzure { get; private set; }

			// Token: 0x17001563 RID: 5475
			// (get) Token: 0x06004E24 RID: 20004 RVA: 0x0025F71C File Offset: 0x0025D91C
			// (set) Token: 0x06004E25 RID: 20005 RVA: 0x0025F741 File Offset: 0x0025D941
			public SPConfigurationDatabase.IKillSwitch KillSwitch
			{
				get
				{
					SPConfigurationDatabase.IKillSwitch killSwitch;
					if ((killSwitch = this.killSwitch) == null)
					{
						killSwitch = (this.killSwitch = new SPConfigurationDatabase.KillSwitchProvider());
					}
					return killSwitch;
				}
				set
				{
					this.killSwitch = value;
				}
			}

			// Token: 0x17001564 RID: 5476
			// (get) Token: 0x06004E26 RID: 20006 RVA: 0x0025F74C File Offset: 0x0025D94C
			// (set) Token: 0x06004E27 RID: 20007 RVA: 0x0025F771 File Offset: 0x0025D971
			public SPConfigurationDatabase.ILogger Logger
			{
				get
				{
					SPConfigurationDatabase.ILogger logger;
					if ((logger = this.logger) == null)
					{
						logger = (this.logger = new SPConfigurationDatabase.UlsDatabaseLogger());
					}
					return logger;
				}
				set
				{
					this.logger = value;
				}
			}

			// Token: 0x06004E28 RID: 20008 RVA: 0x0025F77A File Offset: 0x0025D97A
			public ConnectionStringHelper(SPConfigurationDatabase.ICredentialProvider credential, bool isSqlAzure)
			{
				this.credential = credential;
				this.IsSqlAzure = isSqlAzure;
			}

			// Token: 0x06004E29 RID: 20009 RVA: 0x0025F790 File Offset: 0x0025D990
			public void EnsureRegistryConnectionStringMatchesObjectModel(string regConnection, string omConnection, Action<string> changeRegistry)
			{
				SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(regConnection);
				SqlConnectionStringBuilder sqlConnectionStringBuilder2 = new SqlConnectionStringBuilder(omConnection);
				string applicationName = sqlConnectionStringBuilder2.ApplicationName;
				string applicationName2 = sqlConnectionStringBuilder.ApplicationName;
				if (!this.Equals(applicationName, applicationName2))
				{
					this.Logger.LogVerbose(17052872U, string.Format("Ignore ApplicationName difference between OM {0} and registry {1}", applicationName, applicationName2));
					sqlConnectionStringBuilder2.ApplicationName = applicationName2;
				}
				if (!this.KillSwitch.IsActivated(Guid.Parse("09f87f2e-e2ab-4dbb-9db1-36f2ea57fd8e"), "1/25/2018", "Update GridServerAdmin registry storage"))
				{
					this.UpdateConnectionIfSqlAzure(sqlConnectionStringBuilder2);
				}
				omConnection = sqlConnectionStringBuilder2.ToString();
				if (!this.Equals(regConnection, omConnection))
				{
					this.Logger.LogOk(17052873U, string.Format("Changing registry connection {0} to match object model connection {1}", this.GetConnectionStringForLogging(regConnection), this.GetConnectionStringForLogging(omConnection)));
					changeRegistry(omConnection);
				}
			}

			// Token: 0x06004E2A RID: 20010 RVA: 0x0025F84F File Offset: 0x0025DA4F
			private void UpdateConnectionIfSqlAzure(SqlConnectionStringBuilder csBuilder)
			{
				if (this.IsSqlAzure)
				{
					csBuilder.UserID = this.credential.GetUsername();
					csBuilder.Password = this.credential.GetPassword();
				}
			}

			// Token: 0x06004E2B RID: 20011 RVA: 0x0025F87B File Offset: 0x0025DA7B
			private bool Equals(string omApplication, string regApplication)
			{
				return Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(omApplication, regApplication);
			}

			// Token: 0x06004E2C RID: 20012 RVA: 0x0025F884 File Offset: 0x0025DA84
			public string GetConnectionStringForLogging(string connectionString)
			{
				return SqlSession.GetConnectionStringForLogging(connectionString);
			}

			// Token: 0x04002FB9 RID: 12217
			private SPConfigurationDatabase.ICredentialProvider credential;

			// Token: 0x04002FBA RID: 12218
			private SPConfigurationDatabase.IKillSwitch killSwitch;

			// Token: 0x04002FBB RID: 12219
			private SPConfigurationDatabase.ILogger logger;
		}

		// Token: 0x020007C4 RID: 1988
		internal interface ICredentialProvider
		{
			// Token: 0x06004E2D RID: 20013
			string GetUsername();

			// Token: 0x06004E2E RID: 20014
			string GetPassword();
		}

		// Token: 0x020007C5 RID: 1989
		internal class DBAccessCredentialProvider : SPConfigurationDatabase.ICredentialProvider
		{
			// Token: 0x06004E2F RID: 20015 RVA: 0x0025F88C File Offset: 0x0025DA8C
			public DBAccessCredentialProvider(SPDatabase spDatabase)
			{
				this.spDatabase = spDatabase;
			}

			// Token: 0x06004E30 RID: 20016 RVA: 0x0025F89B File Offset: 0x0025DA9B
			public string GetPassword()
			{
				return this.spDatabase.DBAccessPassword;
			}

			// Token: 0x06004E31 RID: 20017 RVA: 0x0025F8A8 File Offset: 0x0025DAA8
			public string GetUsername()
			{
				return this.spDatabase.DBAccessUsername;
			}

			// Token: 0x04002FBD RID: 12221
			private SPDatabase spDatabase;
		}

		// Token: 0x020007C6 RID: 1990
		internal struct QualifiedObjectName : IEquatable<SPConfigurationDatabase.QualifiedObjectName>
		{
			// Token: 0x06004E32 RID: 20018 RVA: 0x0025F8B5 File Offset: 0x0025DAB5
			public QualifiedObjectName(SPPersistedObject obj)
			{
				this.Parent = obj.ParentId;
				this.Class = obj.GetType();
				this.Name = obj.Name;
			}

			// Token: 0x06004E33 RID: 20019 RVA: 0x0025F8DB File Offset: 0x0025DADB
			public bool Equals(SPConfigurationDatabase.QualifiedObjectName lhs)
			{
				return this.Class == lhs.Class && this.Parent == lhs.Parent && string.Equals(this.Name, lhs.Name, StringComparison.InvariantCultureIgnoreCase);
			}

			// Token: 0x06004E34 RID: 20020 RVA: 0x0025F91A File Offset: 0x0025DB1A
			public static bool operator ==(SPConfigurationDatabase.QualifiedObjectName lhs, SPConfigurationDatabase.QualifiedObjectName rhs)
			{
				return lhs.Equals(rhs);
			}

			// Token: 0x06004E35 RID: 20021 RVA: 0x0025F924 File Offset: 0x0025DB24
			public static bool operator !=(SPConfigurationDatabase.QualifiedObjectName lhs, SPConfigurationDatabase.QualifiedObjectName rhs)
			{
				return !lhs.Equals(rhs);
			}

			// Token: 0x06004E36 RID: 20022 RVA: 0x0025F931 File Offset: 0x0025DB31
			public override bool Equals(object obj)
			{
				return this.Equals((SPConfigurationDatabase.QualifiedObjectName)obj);
			}

			// Token: 0x06004E37 RID: 20023 RVA: 0x0025F940 File Offset: 0x0025DB40
			public override int GetHashCode()
			{
				int num = SPUtilityInternal.CombineHashCodes(this.Parent.GetHashCode(), this.Class.GetHashCode());
				if (this.Name != null)
				{
					num = SPUtilityInternal.CombineHashCodes(num, this.Name.GetHashCode());
				}
				return num;
			}

			// Token: 0x06004E38 RID: 20024 RVA: 0x0025F98C File Offset: 0x0025DB8C
			public override string ToString()
			{
				return string.Concat(new string[]
				{
					"[Parent={",
					this.Parent.ToString(),
					"},Class=[",
					this.Class.Name,
					"],Name=[",
					this.Name,
					"]]"
				});
			}

			// Token: 0x04002FBE RID: 12222
			public Guid Parent;

			// Token: 0x04002FBF RID: 12223
			public Type Class;

			// Token: 0x04002FC0 RID: 12224
			public string Name;
		}

		// Token: 0x020007C9 RID: 1993
		private sealed class SPFileSystemObjectCacheWatcher : DelayedFileSystemWatcher
		{
			// Token: 0x1700156D RID: 5485
			// (get) Token: 0x06004E59 RID: 20057 RVA: 0x0026028C File Offset: 0x0025E48C
			public SPConfigurationDatabase ConfigurationDatabase
			{
				get
				{
					return this.m_configurationDatabase;
				}
			}

			// Token: 0x06004E5A RID: 20058 RVA: 0x00260294 File Offset: 0x0025E494
			internal bool AppDomainMapContains(int domainId)
			{
				string text = null;
				return this.m_appDomainMap != null && this.m_appDomainMap.TryGetValue(domainId, out text);
			}

			// Token: 0x06004E5B RID: 20059 RVA: 0x002602BC File Offset: 0x0025E4BC
			private void EnsureAppDomainInMap(int domainId, string domainName)
			{
				if (this.m_appDomainMap == null)
				{
					lock (this)
					{
						if (this.m_appDomainMap == null)
						{
							this.m_appDomainMap = new ConcurrentDictionary<int, string>();
						}
					}
				}
				if (!this.AppDomainMapContains(domainId))
				{
					bool flag2 = this.m_appDomainMap.TryAdd(domainId, domainName);
					ULS.SendTraceTag(7685252U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPFileSystemObjectCacheWatcher: Monitoring appdomain {0} [{1}]: added to map with result {2}.", new object[] { domainId, domainName, flag2 });
				}
			}

			// Token: 0x06004E5C RID: 20060 RVA: 0x00260358 File Offset: 0x0025E558
			private void EnsureCurrentAppDomainInMap()
			{
				AppDomain currentDomain = AppDomain.CurrentDomain;
				if (currentDomain != null)
				{
					this.EnsureAppDomainInMap(currentDomain.Id, currentDomain.FriendlyName);
				}
			}

			// Token: 0x06004E5D RID: 20061 RVA: 0x00260380 File Offset: 0x0025E580
			[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
			[FileIOPermission(SecurityAction.Assert, AllLocalFiles = FileIOPermissionAccess.AllAccess)]
			public SPFileSystemObjectCacheWatcher(SPConfigurationDatabase configurationDatabase, string path, string filter)
				: base(path, null, true, ULSCat.msoulscat_WSS_ConfigCache)
			{
				this.m_configurationDatabase = configurationDatabase;
				base.Filter = filter;
				base.ObjectChanged += SPConfigurationDatabase.SPFileSystemObjectCacheWatcher.OnChanged;
				base.ObjectChangesToOrder += SPConfigurationDatabase.SPFileSystemObjectCacheWatcher.OnBulkChanged;
				base.Error += SPConfigurationDatabase.SPFileSystemObjectCacheWatcher.OnError;
				this.EnsureCurrentAppDomainInMap();
			}

			// Token: 0x06004E5E RID: 20062 RVA: 0x002603E5 File Offset: 0x0025E5E5
			protected override void Dispose(bool disposing)
			{
				base.Dispose(disposing);
				this.m_configurationDatabase = null;
				this.ReleaseLock();
			}

			// Token: 0x06004E5F RID: 20063 RVA: 0x002603FC File Offset: 0x0025E5FC
			private static int GetIndexOfLastChild(List<SPConfigurationDatabase.SPFileSystemObjectCacheWatcher.IdParentIdInfo> objectOrder, int idx)
			{
				Guid id = objectOrder[idx].Id;
				int num = -1;
				for (int i = idx + 1; i < objectOrder.Count; i++)
				{
					if (objectOrder[i].ParentId == id)
					{
						num = i;
					}
				}
				return num;
			}

			// Token: 0x06004E60 RID: 20064 RVA: 0x00260444 File Offset: 0x0025E644
			private static void OnBulkChanged(object source, FileSystemEventArgs e)
			{
				ULS.SendTraceTag(16847635U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "OnBulkChanged: While processing bulk notifications.");
				ConcurrentDictionary<string, DelayedFileSystemWatcher.ChangeParams> concurrentDictionary = (ConcurrentDictionary<string, DelayedFileSystemWatcher.ChangeParams>)source;
				ULS.SendTraceTag(16847636U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "OnBulkChanged: There are {0} changes", new object[] { concurrentDictionary.Count });
				ConcurrentDictionary<Guid, DelayedFileSystemWatcher.ChangeParams> concurrentDictionary2 = new ConcurrentDictionary<Guid, DelayedFileSystemWatcher.ChangeParams>();
				SPConfigurationDatabase spconfigurationDatabase = null;
				HashSet<Guid> hashSet = new HashSet<Guid>();
				List<SPConfigurationDatabase.SPFileSystemObjectCacheWatcher.IdParentIdInfo> list = new List<SPConfigurationDatabase.SPFileSystemObjectCacheWatcher.IdParentIdInfo>(concurrentDictionary.Count);
				foreach (DelayedFileSystemWatcher.ChangeParams changeParams in concurrentDictionary.Values)
				{
					SPConfigurationDatabase.SPFileSystemObjectCacheWatcher spfileSystemObjectCacheWatcher = (SPConfigurationDatabase.SPFileSystemObjectCacheWatcher)changeParams.Source;
					Guid idFromFileName = SPConfigurationDatabase.SPFileSystemObjectCacheWatcher.GetIdFromFileName(changeParams.FileSystemArgs.Name);
					spconfigurationDatabase = spfileSystemObjectCacheWatcher.ConfigurationDatabase;
					DelayedFileSystemWatcher.ChangeParams changeParams2;
					if (concurrentDictionary2.TryGetValue(idFromFileName, out changeParams2))
					{
						ULS.SendTraceTag(16847637U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "OnBulkChanged: Change already exists for {0}.", new object[] { idFromFileName });
					}
					else
					{
						Guid parentId = spconfigurationDatabase.FileCache.GetParentId(idFromFileName);
						SPConfigurationDatabase.SPFileSystemObjectCacheWatcher.IdParentIdInfo idParentIdInfo = new SPConfigurationDatabase.SPFileSystemObjectCacheWatcher.IdParentIdInfo(idFromFileName, parentId);
						list.Add(idParentIdInfo);
					}
					concurrentDictionary2[idFromFileName] = changeParams;
				}
				ULS.SendTraceTag(16847638U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "OnBulkChanged: Change Map has been built with {0} items.", new object[] { concurrentDictionary2.Count });
				ULS.SendTraceTag(18932193U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "OnBulkChanged: {0} items need to be ordered.", new object[] { list.Count });
				bool flag;
				do
				{
					ULSTraceLevel ulstraceLevel = ULSTraceLevel.Verbose;
					flag = false;
					for (int i = 0; i < list.Count; i++)
					{
						ULS.SendTraceTag(18932194U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "OnBulkChanged: ordering item {0}.", new object[] { i });
						SPConfigurationDatabase.SPFileSystemObjectCacheWatcher.IdParentIdInfo idParentIdInfo2 = list[i];
						int indexOfLastChild = SPConfigurationDatabase.SPFileSystemObjectCacheWatcher.GetIndexOfLastChild(list, i);
						ULS.SendTraceTag(16847639U, ULSCat.msoulscat_WSS_ConfigCache, ulstraceLevel, "OnBulkChanged: lastChildren order is {0} for {1} and Ids:{2}:{3}", new object[] { indexOfLastChild, i, idParentIdInfo2.Id, idParentIdInfo2.ParentId });
						if (indexOfLastChild > i)
						{
							ULS.SendTraceTag(18932195U, ULSCat.msoulscat_WSS_ConfigCache, ulstraceLevel, "OnBulkChanged: moving child from {0} to {1} with id {2} and parent {3}.", new object[] { i, indexOfLastChild, idParentIdInfo2.Id, idParentIdInfo2.ParentId });
							list.RemoveAt(i);
							list.Insert(indexOfLastChild, idParentIdInfo2);
							flag = true;
						}
						else
						{
							ULS.SendTraceTag(18932224U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "OnBulkChanged: not moving child from {0} to {1} with id {2} and parent {3}.", new object[] { i, indexOfLastChild, idParentIdInfo2.Id, idParentIdInfo2.ParentId });
						}
					}
				}
				while (flag);
				ULS.SendTraceTag(16847640U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "OnBulkChanged: Sorted topologically, children will be read before parent");
				bool flag2 = SPConfigurationDatabaseDebuggingSettings.MinimalDependentObjectRefresh;
				if (flag2 && list.Count >= spconfigurationDatabase.ObjectCache.Count / 2 && !SPPersistedObjectCollectionCache.TrustDerivedCollectionCacheEnabled(spconfigurationDatabase))
				{
					flag2 = false;
					ULS.SendTraceTag(18958544U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "OnBulkChanged: Not using true minimal dependent object refresh due to overwhelming cache changes.");
				}
				foreach (SPConfigurationDatabase.SPFileSystemObjectCacheWatcher.IdParentIdInfo idParentIdInfo3 in list)
				{
					DelayedFileSystemWatcher.ChangeParams changeParams3 = concurrentDictionary2[idParentIdInfo3.Id];
					SPConfigurationDatabase.SPFileSystemObjectCacheWatcher.OnChanged(changeParams3.Source, changeParams3.FileSystemArgs);
					if (flag2)
					{
						SPPersistedObject @object = spconfigurationDatabase.GetObject(idParentIdInfo3.Id, true, false, false);
						if (@object != null)
						{
							List<Guid> list2 = SPPersistedObjectCollectionCache.Get(@object, SPPersistedObjectCollectionType.Dependency, typeof(object), false, true, true, false, true);
							if (list2 != null)
							{
								hashSet.UnionWith(list2);
							}
							else
							{
								ULS.SendTraceTag(18932225U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "OnBulkChanged: Dependencies were null for {0} [{1}].", new object[] { @object, @object.Id });
							}
						}
					}
				}
				ULS.SendTraceTag(17945943U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "OnBulkChanged: Processing dependent object changes.");
				ULS.SendTraceTag(17945944U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "OnBulkChanged: There are {0} dependent object changes", new object[] { hashSet.Count });
				if (SPConfigurationDatabaseDebuggingSettings.MinimalDependentObjectRefresh)
				{
					if (!flag2)
					{
						ICollection<Guid> keys = concurrentDictionary2.Keys;
						ICollection<Guid> keys2 = spconfigurationDatabase.ObjectCache.Keys;
						hashSet = new HashSet<Guid>(keys2.Except<Guid>(keys));
					}
					foreach (Guid guid in hashSet)
					{
						SPPersistedObject object2 = spconfigurationDatabase.GetObject(guid, true, false, false);
						if (object2 != null)
						{
							SPPersistedObject object3 = spconfigurationDatabase.GetObject(guid, false, true, true);
							spconfigurationDatabase.InitializeObjectCaches(object3, guid);
						}
						else
						{
							ULS.SendTraceTag(18958545U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "OnBulkChanged: Not refreshing dependent object {0} because it is not in memory.", new object[] { guid });
							spconfigurationDatabase.ObjectCache.Remove(guid);
						}
					}
				}
				ULS.SendTraceTag(17945945U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "OnBulkChanged: Processed dependent object changes.");
				ULS.SendTraceTag(16847641U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "OnBulkChanged: Notifications have been sent for {0} items.", new object[] { list.Count });
			}

			// Token: 0x06004E61 RID: 20065 RVA: 0x00260A10 File Offset: 0x0025EC10
			private static void OnChanged(object source, FileSystemEventArgs e)
			{
				try
				{
					SPConfigurationDatabase.SPFileSystemObjectCacheWatcher spfileSystemObjectCacheWatcher = (SPConfigurationDatabase.SPFileSystemObjectCacheWatcher)source;
					Guid idFromFileName = SPConfigurationDatabase.SPFileSystemObjectCacheWatcher.GetIdFromFileName(e.Name);
					SPConfigurationDatabase configurationDatabase = spfileSystemObjectCacheWatcher.ConfigurationDatabase;
					if (configurationDatabase != null && idFromFileName != Guid.Empty)
					{
						SPPersistedObjectChangeEvent sppersistedObjectChangeEvent;
						switch (e.ChangeType)
						{
						case WatcherChangeTypes.Created:
							sppersistedObjectChangeEvent = SPPersistedObjectChangeEvent.Create;
							goto IL_0067;
						case WatcherChangeTypes.Deleted:
							sppersistedObjectChangeEvent = SPPersistedObjectChangeEvent.Delete;
							goto IL_0067;
						case WatcherChangeTypes.Changed:
							sppersistedObjectChangeEvent = SPPersistedObjectChangeEvent.Change;
							goto IL_0067;
						}
						sppersistedObjectChangeEvent = SPPersistedObjectChangeEvent.Create;
						IL_0067:
						SPPersistedObject sppersistedObject = null;
						if (sppersistedObjectChangeEvent != SPPersistedObjectChangeEvent.Delete)
						{
							sppersistedObject = configurationDatabase.GetObject(idFromFileName, false, true);
							if (sppersistedObject == null && SPConfigurationDatabaseDebuggingSettings.TreatMissingConfigObjectInWatcherAsDelete)
							{
								sppersistedObjectChangeEvent = SPPersistedObjectChangeEvent.Delete;
							}
						}
						if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh && sppersistedObjectChangeEvent == SPPersistedObjectChangeEvent.Delete)
						{
							configurationDatabase.ObjectCache.Invalidate(idFromFileName, "File cache entry deleted");
							configurationDatabase.InvalidateNameCacheById(idFromFileName);
							if (!SPConfigurationDatabaseDebuggingSettings.DirtyAllCollectionsOnChange)
							{
								SPPersistedObjectCollectionCache.InvalidateCache(configurationDatabase, idFromFileName, null, sppersistedObjectChangeEvent, false, spfileSystemObjectCacheWatcher.m_OnlyDirtyCollections);
							}
						}
						if (idFromFileName == configurationDatabase.Farm.Id)
						{
							if (sppersistedObject != null && sppersistedObject.Version != configurationDatabase.Farm.Version)
							{
								configurationDatabase.Farm.Initialize(sppersistedObject);
								SPWebService.s_InvalidateNativeCacheOnNextRequest = true;
							}
							configurationDatabase.SiteLookupProvider = null;
						}
						else if (idFromFileName == configurationDatabase.Id)
						{
							if (sppersistedObject != null && sppersistedObject.Version != configurationDatabase.Version)
							{
								configurationDatabase.Initialize(sppersistedObject);
							}
							configurationDatabase.SiteLookupProvider = null;
						}
						else if (sppersistedObject is SPWebService)
						{
							SPSiteCache.s_ClearCachesOnNextAccess = true;
							configurationDatabase.SiteLookupProvider = null;
						}
						if (sppersistedObject != null && (!SPPersistedObjectCollectionCache.TrustDerivedCollectionCacheEnabled(configurationDatabase) || !SPConfigurationDatabaseDebuggingSettings.DirtyAllCollectionsOnChange || !spfileSystemObjectCacheWatcher.m_OnlyDirtyCollections))
						{
							SPPersistedObjectCollectionCache.InvalidateCache(configurationDatabase, sppersistedObject.Id, sppersistedObject.GetType(), sppersistedObjectChangeEvent, false, spfileSystemObjectCacheWatcher.m_OnlyDirtyCollections);
						}
						configurationDatabase.Farm.FireChangeEvent(idFromFileName, sppersistedObjectChangeEvent);
						spfileSystemObjectCacheWatcher.EnsureCurrentAppDomainInMap();
					}
					if (SPConfigurationDatabase.s_ObjectsInNativeConfigurationCache.ContainsKey(idFromFileName))
					{
						SPWebService.s_InvalidateNativeCacheOnNextRequest = true;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(943208551U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "{0}", new object[] { ex.ToString() });
				}
			}

			// Token: 0x06004E62 RID: 20066 RVA: 0x00260C30 File Offset: 0x0025EE30
			private static void OnError(object source, ErrorEventArgs e)
			{
				try
				{
					ULS.SendTraceTag(943208555U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "File system cache monitor encoutered error, flushing in memory cache: {0}", new object[] { e.GetException().ToString() });
				}
				catch (OutOfMemoryException)
				{
				}
				try
				{
					SPWebApplication.FlushCaches();
					((SPConfigurationDatabase.SPFileSystemObjectCacheWatcher)source).ConfigurationDatabase.m_ObjectCache = new SPLoggedVolatileCache<Guid, SPPersistedObject>("Configuration Object Cache");
					((SPConfigurationDatabase.SPFileSystemObjectCacheWatcher)source).ConfigurationDatabase.m_NameCache = new SPVolatileCache<SPConfigurationDatabase.QualifiedObjectName, Guid>("Configuration Object Name Lookup Cache");
					SPConfigurationDatabase.IncrementCacheClearCount();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(943208556U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "{0}", new object[] { ex.ToString() });
				}
			}

			// Token: 0x06004E63 RID: 20067 RVA: 0x00260CF4 File Offset: 0x0025EEF4
			protected override void OnPreQueueProcess()
			{
				if (!SPKillSwitch.IsActivated(SPConfigurationDatabase.SPFileSystemObjectCacheWatcher.s_SPEED_ConfigDB_clearDebuggingSettingsCacheInWatcherKillSwitch, "02/25/2016", "clearDebuggingSettingsCacheInWatcher"))
				{
					SPConfigurationDatabaseDebuggingSettings.ClearCache();
				}
				this.m_OnlyDirtyCollections = true;
				if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh)
				{
					SPPersistedObjectDerivedCollectionCache.RefreshDerivedMemoryCaches(this.ConfigurationDatabase);
					if (SPPersistedObjectCollectionCache.TrustDerivedCollectionCacheEnabled(this.ConfigurationDatabase) && SPConfigurationDatabaseDebuggingSettings.DirtyAllCollectionsOnChange)
					{
						SPPersistedObjectCollectionCache.DirtyAllCollections(this.ConfigurationDatabase);
					}
				}
				ULS.SendTraceTag(16921175U, ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Verbose, "OnPreQueueProcess:Value of m_OnlyDirtyCollections flag is set to {0}", new object[] { this.m_OnlyDirtyCollections });
			}

			// Token: 0x06004E64 RID: 20068 RVA: 0x00260D84 File Offset: 0x0025EF84
			protected override void OnPostQueueProcess()
			{
				bool flag = SPSecurity.CurrentProcessIsWebServer();
				if (this.m_OnlyDirtyCollections && flag)
				{
					SPPersistedObjectCollectionCache.RefreshDirtyCollections(this.ConfigurationDatabase);
				}
			}

			// Token: 0x06004E65 RID: 20069 RVA: 0x00260DB0 File Offset: 0x0025EFB0
			protected override bool AcquireLock()
			{
				if (!SPConfigurationDatabaseDebuggingSettings.SerializeCollectionCacheRefresh)
				{
					return true;
				}
				if (this.m_CacheIniLock != null)
				{
					this.ReleaseLock();
				}
				FileInfo fileInfo = new FileInfo(this.m_configurationDatabase.CacheIniPath);
				int num = 0;
				while (this.m_CacheIniLock == null && num < SPConstants.MaxFileAccessAttempts >> 1)
				{
					try
					{
						this.m_CacheIniLock = fileInfo.Open(FileMode.Open, FileAccess.Read, FileShare.Read);
						ULS.SendTraceTag(17945947U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "Lock acquired, refreshing config memory cache from file system. Stack trace: {0}", new object[] { Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium) });
					}
					catch (IOException ex)
					{
						this.m_CacheIniLock = null;
						ULS.SendTraceTag(17945948U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "IOException in SPFileSystemObjectCacheWatcher.AcquireLock. Try # {0}. Retrying. Exception message :{1}", new object[] { num, ex.Message });
						Thread.Sleep(SPServer.GetDelay(num));
					}
					catch (Exception ex2)
					{
						this.m_CacheIniLock = null;
						ULS.SendTraceTag(17945949U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "Exception in SPFileSystemObjectCacheWatcher.AcquireLock. Exception message :{0}", new object[] { ex2.Message });
						break;
					}
					num++;
				}
				return this.m_CacheIniLock != null;
			}

			// Token: 0x06004E66 RID: 20070 RVA: 0x00260EEC File Offset: 0x0025F0EC
			protected override void ReleaseLock()
			{
				if (this.m_CacheIniLock != null)
				{
					lock (this)
					{
						if (this.m_CacheIniLock != null)
						{
							this.m_CacheIniLock.Dispose();
							this.m_CacheIniLock = null;
						}
					}
				}
			}

			// Token: 0x06004E67 RID: 20071 RVA: 0x00260F44 File Offset: 0x0025F144
			private static Guid GetIdFromFileName(string filename)
			{
				string text = filename.Substring(0, 36);
				return new Guid(text);
			}

			// Token: 0x04002FCD RID: 12237
			private SPConfigurationDatabase m_configurationDatabase;

			// Token: 0x04002FCE RID: 12238
			private ConcurrentDictionary<int, string> m_appDomainMap;

			// Token: 0x04002FCF RID: 12239
			private FileStream m_CacheIniLock;

			// Token: 0x04002FD0 RID: 12240
			private bool m_OnlyDirtyCollections;

			// Token: 0x04002FD1 RID: 12241
			private static readonly Guid s_SPEED_ConfigDB_clearDebuggingSettingsCacheInWatcherKillSwitch = new Guid("8d98f07a-c440-4362-b312-6ab457760af3");

			// Token: 0x020007CA RID: 1994
			private class IdParentIdInfo
			{
				// Token: 0x1700156E RID: 5486
				// (get) Token: 0x06004E69 RID: 20073 RVA: 0x00260F72 File Offset: 0x0025F172
				public Guid Id
				{
					get
					{
						return this.id;
					}
				}

				// Token: 0x1700156F RID: 5487
				// (get) Token: 0x06004E6A RID: 20074 RVA: 0x00260F7A File Offset: 0x0025F17A
				public Guid ParentId
				{
					get
					{
						return this.parentId;
					}
				}

				// Token: 0x06004E6B RID: 20075 RVA: 0x00260F82 File Offset: 0x0025F182
				public IdParentIdInfo(Guid guid1, Guid guid2)
				{
					this.id = guid1;
					this.parentId = guid2;
				}

				// Token: 0x04002FD2 RID: 12242
				private Guid id;

				// Token: 0x04002FD3 RID: 12243
				private Guid parentId;
			}
		}

		// Token: 0x020007CB RID: 1995
		private sealed class SPFileSystemExtensionMapCacheWatcher : DelayedFileSystemWatcher
		{
			// Token: 0x06004E6C RID: 20076 RVA: 0x00260F98 File Offset: 0x0025F198
			[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
			[FileIOPermission(SecurityAction.Assert, AllLocalFiles = FileIOPermissionAccess.AllAccess)]
			public SPFileSystemExtensionMapCacheWatcher(string path, string filter, List<WatcherChangeTypes> ignoredChangeTypes)
				: base(path, ignoredChangeTypes, false, ULSCat.msoulscat_WSS_Topology)
			{
				base.Filter = filter;
				base.ObjectChanged += SPConfigurationDatabase.SPFileSystemExtensionMapCacheWatcher.OnChanged;
				base.Error += SPConfigurationDatabase.SPFileSystemExtensionMapCacheWatcher.OnError;
			}

			// Token: 0x06004E6D RID: 20077 RVA: 0x00260FD4 File Offset: 0x0025F1D4
			private static void OnChanged(object source, FileSystemEventArgs e)
			{
				try
				{
					ULS.SendTraceTag(7177624U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Verbose, "File system watcher change of type {0} on file {1} is received.", new object[] { e.ChangeType, e.FullPath });
					string fileNameWithoutExtension = global::System.IO.Path.GetFileNameWithoutExtension(e.FullPath);
					Guid guid;
					if (Guid.TryParse(fileNameWithoutExtension, out guid))
					{
						SPExtensionMapCache.Local.LogActivity(SPExtensionMapCacheActivity.FileSystemEvent, guid, e.ChangeType, e.FullPath);
						SPServiceDataMap.InvalidateInMemCache(guid);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7177625U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "{0}", new object[] { ex.ToString() });
				}
			}

			// Token: 0x06004E6E RID: 20078 RVA: 0x00261090 File Offset: 0x0025F290
			private static void OnError(object source, ErrorEventArgs e)
			{
				try
				{
					ULS.SendTraceTag(7177626U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "File system cache monitor encoutered error, flushing in memory extension map cache: {0}", new object[] { e.GetException().ToString() });
				}
				catch (OutOfMemoryException)
				{
				}
				try
				{
					SPServiceDataMap.FlushInMemCache();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7177627U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "{0}", new object[] { ex.ToString() });
				}
			}
		}

		// Token: 0x020007CC RID: 1996
		private sealed class SPFileSystemSiteCacheWatcher : DelayedFileSystemWatcher
		{
			// Token: 0x06004E6F RID: 20079 RVA: 0x0026111C File Offset: 0x0025F31C
			[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
			[FileIOPermission(SecurityAction.Assert, AllLocalFiles = FileIOPermissionAccess.AllAccess)]
			public SPFileSystemSiteCacheWatcher(string path, string filter, List<WatcherChangeTypes> ignoredChangeTypes)
				: base(path, ignoredChangeTypes, false, ULSCat.msoulscat_WSS_SiteCache)
			{
				base.Filter = filter;
				base.ObjectChanged += SPConfigurationDatabase.SPFileSystemSiteCacheWatcher.OnChanged;
				base.Error += SPConfigurationDatabase.SPFileSystemSiteCacheWatcher.OnError;
			}

			// Token: 0x06004E70 RID: 20080 RVA: 0x00261158 File Offset: 0x0025F358
			private static void OnChanged(object source, FileSystemEventArgs e)
			{
				try
				{
					ULS.SendTraceTag(6304779U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Verbose, "File system watcher change of type {0} on file {1} is received.", new object[] { e.ChangeType, e.FullPath });
					SPSiteCacheEntryChangeEvent spsiteCacheEntryChangeEvent;
					switch (e.ChangeType)
					{
					case WatcherChangeTypes.Created:
						spsiteCacheEntryChangeEvent = SPSiteCacheEntryChangeEvent.Create;
						goto IL_0064;
					case WatcherChangeTypes.Deleted:
						spsiteCacheEntryChangeEvent = SPSiteCacheEntryChangeEvent.Delete;
						goto IL_0064;
					case WatcherChangeTypes.Changed:
						spsiteCacheEntryChangeEvent = SPSiteCacheEntryChangeEvent.Change;
						goto IL_0064;
					}
					spsiteCacheEntryChangeEvent = SPSiteCacheEntryChangeEvent.Create;
					IL_0064:
					SPSiteCache.FireSiteCacheChangeEvent(e.FullPath, spsiteCacheEntryChangeEvent);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6304780U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.Medium, "{0}", new object[] { ex.ToString() });
				}
			}

			// Token: 0x06004E71 RID: 20081 RVA: 0x00261214 File Offset: 0x0025F414
			private static void OnError(object source, ErrorEventArgs e)
			{
				try
				{
					ULS.SendTraceTag(6304781U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.High, "File system cache monitor encoutered error, flushing in memory site lookup cache: {0}", new object[] { e.GetException().ToString() });
				}
				catch (OutOfMemoryException)
				{
				}
				try
				{
					SPSiteCache.ClearAllCaches();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6304782U, ULSCat.msoulscat_WSS_SiteCache, ULSTraceLevel.High, "{0}", new object[] { ex.ToString() });
				}
			}
		}
	}
}
