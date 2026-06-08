using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Health;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003086 RID: 12422
	[Guid("49CD1407-C4CD-44a0-8E45-3E355107F9C9")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPManager
	{
		// Token: 0x17009A87 RID: 39559
		// (get) Token: 0x0601E0BB RID: 123067 RVA: 0x00A611EC File Offset: 0x00A5F3EC
		public static SPManager Instance
		{
			get
			{
				if (SPManager.s_dictatorPre == null)
				{
					SPManager spmanager = new SPManager();
					Interlocked.CompareExchange(ref SPManager.s_dictatorPre, spmanager, null);
				}
				return (SPManager)SPManager.s_dictatorPre;
			}
		}

		// Token: 0x17009A88 RID: 39560
		// (get) Token: 0x0601E0BC RID: 123068 RVA: 0x00A61220 File Offset: 0x00A5F420
		internal SPUpgradeSettings GlobalUpgradeSettings
		{
			get
			{
				SPUpgradeSettings spupgradeSettings = null;
				SPFarm farm = this.Farm;
				if (farm != null)
				{
					spupgradeSettings = farm.GetObject(string.Empty, farm.Id, typeof(SPUpgradeSettings)) as SPUpgradeSettings;
				}
				return spupgradeSettings;
			}
		}

		// Token: 0x17009A89 RID: 39561
		// (get) Token: 0x0601E0BD RID: 123069 RVA: 0x00A61261 File Offset: 0x00A5F461
		// (set) Token: 0x0601E0BE RID: 123070 RVA: 0x00A61269 File Offset: 0x00A5F469
		public Mode Mode
		{
			get
			{
				return this.m_mode;
			}
			set
			{
				this.m_mode = value;
			}
		}

		// Token: 0x17009A8A RID: 39562
		// (get) Token: 0x0601E0BF RID: 123071 RVA: 0x00A61274 File Offset: 0x00A5F474
		public SPUpgradeContext UpgradeContext
		{
			get
			{
				if (this.m_context == null)
				{
					SPUpgradeContext spupgradeContext = new SPUpgradeContext();
					Interlocked.CompareExchange(ref this.m_context, spupgradeContext, null);
				}
				return (SPUpgradeContext)this.m_context;
			}
		}

		// Token: 0x17009A8B RID: 39563
		// (get) Token: 0x0601E0C0 RID: 123072 RVA: 0x00A612A8 File Offset: 0x00A5F4A8
		// (set) Token: 0x0601E0C1 RID: 123073 RVA: 0x00A612B5 File Offset: 0x00A5F4B5
		[Obsolete("Use SPUpgradeSession.LogFilePath and SPUpgradeSession.ErrorFilePath instead.")]
		public string LogFilePath
		{
			get
			{
				return this.Session.LogFilePath;
			}
			set
			{
				this.Session.LogFilePath = value;
			}
		}

		// Token: 0x17009A8C RID: 39564
		// (get) Token: 0x0601E0C2 RID: 123074 RVA: 0x00A612C3 File Offset: 0x00A5F4C3
		// (set) Token: 0x0601E0C3 RID: 123075 RVA: 0x00A612CB File Offset: 0x00A5F4CB
		[Obsolete("Upgrade uses session based logs in this release. Upgrade session logs cannot be disabled.")]
		public bool LoggingEnabled { get; set; }

		// Token: 0x17009A8D RID: 39565
		// (get) Token: 0x0601E0C4 RID: 123076 RVA: 0x00A612D4 File Offset: 0x00A5F4D4
		public SPUpgradeSession Session
		{
			get
			{
				SPUpgradeSession threadLocalInstance = SPUpgradeSession.ThreadLocalInstance;
				if (threadLocalInstance != null)
				{
					return threadLocalInstance;
				}
				if (this.m_globalSession == null)
				{
					this.m_globalSession = new SPUpgradeSession(this, Guid.NewGuid(), false, true);
				}
				return this.m_globalSession;
			}
		}

		// Token: 0x17009A8E RID: 39566
		// (get) Token: 0x0601E0C5 RID: 123077 RVA: 0x00A61319 File Offset: 0x00A5F519
		public string LocalV3FarmAccountName
		{
			get
			{
				return this.ConfigurationDatabase3.GetLocalFarmAccountName();
			}
		}

		// Token: 0x17009A8F RID: 39567
		// (get) Token: 0x0601E0C6 RID: 123078 RVA: 0x00A61328 File Offset: 0x00A5F528
		internal static Version ConfigurationDatabaseUpgradeFromBuildVersion
		{
			get
			{
				Version version = null;
				string registryConnectionString = SPConfigurationDatabase.RegistryConnectionString;
				string registryConnectionString2 = SPConfigurationDatabase3.RegistryConnectionString;
				SqlSession sqlSession = null;
				if (registryConnectionString != null)
				{
					sqlSession = SqlSession.GetSession(registryConnectionString);
				}
				else if (registryConnectionString2 != null)
				{
					sqlSession = SqlSession.GetSession(registryConnectionString2);
				}
				if (sqlSession != null)
				{
					version = SPDatabaseSequence.GetVersion(null, SPConstant.BuildVersionId, null, sqlSession, null);
				}
				return version;
			}
		}

		// Token: 0x17009A90 RID: 39568
		// (get) Token: 0x0601E0C7 RID: 123079 RVA: 0x00A61370 File Offset: 0x00A5F570
		internal SPXmlFeatureUpgradeConfiguration FeatureUpgradeConfiguration
		{
			get
			{
				if (this.m_featureUpgradeConfiguration == null)
				{
					SPXmlFeatureUpgradeConfiguration spxmlFeatureUpgradeConfiguration = new SPXmlFeatureUpgradeConfiguration(this.Log);
					Interlocked.CompareExchange<SPXmlFeatureUpgradeConfiguration>(ref this.m_featureUpgradeConfiguration, spxmlFeatureUpgradeConfiguration, null);
				}
				return this.m_featureUpgradeConfiguration;
			}
		}

		// Token: 0x17009A91 RID: 39569
		// (get) Token: 0x0601E0C8 RID: 123080 RVA: 0x00A613A5 File Offset: 0x00A5F5A5
		// (set) Token: 0x0601E0C9 RID: 123081 RVA: 0x00A613AD File Offset: 0x00A5F5AD
		internal bool SkipDatabase
		{
			get
			{
				return this.m_skipDatabase;
			}
			set
			{
				this.m_skipDatabase = value;
				if (!this.m_skipDatabase)
				{
					SPManager.Instance.Invalidate();
				}
			}
		}

		// Token: 0x17009A92 RID: 39570
		// (get) Token: 0x0601E0CA RID: 123082 RVA: 0x00A613C8 File Offset: 0x00A5F5C8
		// (set) Token: 0x0601E0CB RID: 123083 RVA: 0x00A613D0 File Offset: 0x00A5F5D0
		internal bool SkipWebApplication
		{
			get
			{
				return this.m_skipWebApplication;
			}
			set
			{
				this.m_skipWebApplication = value;
				if (!this.m_skipWebApplication)
				{
					SPManager.Instance.Invalidate();
				}
			}
		}

		// Token: 0x17009A93 RID: 39571
		// (get) Token: 0x0601E0CC RID: 123084 RVA: 0x00A613EB File Offset: 0x00A5F5EB
		// (set) Token: 0x0601E0CD RID: 123085 RVA: 0x00A613F3 File Offset: 0x00A5F5F3
		internal bool SkipSiteUpgrade
		{
			get
			{
				return this.m_skipSiteUpgrade;
			}
			set
			{
				this.m_skipSiteUpgrade = value;
				if (!this.m_skipSiteUpgrade)
				{
					SPManager.Instance.Invalidate();
				}
			}
		}

		// Token: 0x17009A94 RID: 39572
		// (get) Token: 0x0601E0CE RID: 123086 RVA: 0x00A6140E File Offset: 0x00A5F60E
		// (set) Token: 0x0601E0CF RID: 123087 RVA: 0x00A61416 File Offset: 0x00A5F616
		internal bool SkipGrowingContentDBBranch
		{
			get
			{
				return this.m_skipGrowingContentDBBranch;
			}
			set
			{
				this.m_skipGrowingContentDBBranch = value;
				if (!this.m_skipGrowingContentDBBranch)
				{
					SPManager.Instance.Invalidate();
				}
			}
		}

		// Token: 0x17009A95 RID: 39573
		// (get) Token: 0x0601E0D0 RID: 123088 RVA: 0x00A61431 File Offset: 0x00A5F631
		// (set) Token: 0x0601E0D1 RID: 123089 RVA: 0x00A61439 File Offset: 0x00A5F639
		internal bool SkipWebService
		{
			get
			{
				return this.m_skipWebService;
			}
			set
			{
				this.m_skipWebService = value;
				if (!this.m_skipWebService)
				{
					SPManager.Instance.Invalidate();
				}
			}
		}

		// Token: 0x0601E0D2 RID: 123090 RVA: 0x00A61454 File Offset: 0x00A5F654
		internal static SPUpgradeSession ContinueSessionOnLocalThread(Guid id, bool consoleOutput)
		{
			return SPUpgradeSession.ContinueOnLocalThread(id, consoleOutput);
		}

		// Token: 0x0601E0D3 RID: 123091 RVA: 0x00A6145D File Offset: 0x00A5F65D
		internal static void YieldSessionOnLocalThread()
		{
			SPUpgradeSession.YieldSessionOnLocalThread();
		}

		// Token: 0x0601E0D4 RID: 123092 RVA: 0x00A61464 File Offset: 0x00A5F664
		public void RunUpgradeSession(IUpgradable iup, bool bRecursive)
		{
			this.RunUpgradeSession(iup, iup, bRecursive ? SPUpgradeOperationFlags.Recursive : SPUpgradeOperationFlags.None);
		}

		// Token: 0x0601E0D5 RID: 123093 RVA: 0x00A61478 File Offset: 0x00A5F678
		internal void RunUpgradeSession(object lockObject, IUpgradable iup, SPUpgradeOperationFlags upgradeOperationFlags)
		{
			bool flag = (upgradeOperationFlags & SPUpgradeOperationFlags.Recursive) != SPUpgradeOperationFlags.None;
			SPManager instance = SPManager.Instance;
			SPPersistedObject sppersistedObject = iup as SPPersistedObject;
			if (sppersistedObject == null || lockObject == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Upgrade session can only handle objects of SPPersistedObject class.", new object[0]));
			}
			if (!instance.NeedsUpgrade(iup, flag))
			{
				return;
			}
			SPUpgradeSession spupgradeSession = null;
			try
			{
				spupgradeSession = instance.AcquireObjectUpgradeSession(lockObject, Mode.InPlace, upgradeOperationFlags);
				spupgradeSession.MainUpgradeStartsNow(false);
				if (spupgradeSession.DelegateManager != null)
				{
					spupgradeSession.DelegateManager.InvalidateIncludingUpgraderTypeCaches();
				}
				iup.Upgrade(flag);
				spupgradeSession.LogEnd();
			}
			catch (Exception ex)
			{
				if (!(ex is SPUpgradeException))
				{
					ULS.SendTraceTag(2458146U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Monitorable, "Unexpected exception thrown in upgrade session: {0}.", new object[] { ex.ToString() });
					this.Log.ErrorTag(2476054U, string.Format(CultureInfo.InvariantCulture, "Upgrade session failed due to unexpected exception: {0}.", new object[] { ex.ToString() }));
				}
				throw;
			}
			finally
			{
				if (spupgradeSession != null)
				{
					spupgradeSession.FinishOnLocalThread();
				}
			}
		}

		// Token: 0x0601E0D6 RID: 123094 RVA: 0x00A61600 File Offset: 0x00A5F800
		internal void RunUpgradeSiteSession(SPSite site, SPUpgradeOperationFlags upgradeOperationFlags, bool sendEmail, bool checkConcurrentSiteUpgradeSession = true)
		{
			bool flag = SPFarm.Local.CurrentUserIsAdministrator();
			ArrayList arrayList = null;
			try
			{
				arrayList = SPSiteLockAndQuota.Disable(site.ContentDatabase.SqlSession, site.ID, this.Log);
				using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope("Upgrading site collection " + site, 60000U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter(),
					new SPSqlQueryTimer(),
					new SPRequestUsageCounter(),
					new SPServiceCallCounter()
				}))
				{
					try
					{
						if (flag)
						{
							SPSecurity.RunAsUser(SPUserToken.SystemAccount, delegate
							{
								using (SPSite spsite2 = new SPSite(site.ID))
								{
									this.RunUpgradeSiteSessionCore(site, spsite2, upgradeOperationFlags, checkConcurrentSiteUpgradeSession);
								}
							});
						}
						else
						{
							using (SPSite spsite = new SPSite(site.ID))
							{
								this.RunUpgradeSiteSessionCore(site, spsite, upgradeOperationFlags, checkConcurrentSiteUpgradeSession);
							}
						}
						if (sendEmail && site.WebApplication.SendSiteUpgradeEmails && (upgradeOperationFlags & SPUpgradeOperationFlags.V2VSiteUpgrade) == SPUpgradeOperationFlags.V2VSiteUpgrade)
						{
							site.SendUpgradeSucceededMail();
						}
					}
					catch
					{
						if (sendEmail && site.WebApplication.SendSiteUpgradeEmails && (upgradeOperationFlags & SPUpgradeOperationFlags.V2VSiteUpgrade) == SPUpgradeOperationFlags.V2VSiteUpgrade)
						{
							site.SendUpgradeFailedMail();
						}
						throw;
					}
					finally
					{
						foreach (ISPPerformanceMonitor ispperformanceMonitor in spmonitoredScope.Monitors)
						{
							ISPScopedPerformanceMonitor ispscopedPerformanceMonitor = (ISPScopedPerformanceMonitor)ispperformanceMonitor;
							this.Log.DebugTag(2454403U, string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[]
							{
								ispscopedPerformanceMonitor.Name,
								ispscopedPerformanceMonitor.Value.ToString()
							}));
						}
					}
				}
			}
			finally
			{
				SPSiteLockAndQuota.Restore(site.ContentDatabase.SqlSession, arrayList, this.Log);
				site.Invalidate();
			}
		}

		// Token: 0x0601E0D7 RID: 123095 RVA: 0x00A618D0 File Offset: 0x00A5FAD0
		internal void RunUpgradeSiteSessionCore(object lockObject, SPSite site, SPUpgradeOperationFlags upgradeOperationFlags, bool checkConcurrentSiteUpgradeSession = true)
		{
			bool flag = (upgradeOperationFlags & SPUpgradeOperationFlags.Recursive) != SPUpgradeOperationFlags.None;
			SPManager instance = SPManager.Instance;
			SPUpgradeSession threadLocalInstance = SPUpgradeSession.ThreadLocalInstance;
			if (threadLocalInstance != null)
			{
				SPUpgradeSiteSession spupgradeSiteSession = threadLocalInstance as SPUpgradeSiteSession;
				if (spupgradeSiteSession != null)
				{
					throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Upgrade site session already exists for site [{0}], cannot mask it with another site session for site [{1}].", new object[] { spupgradeSiteSession.RootObjectId, site }));
				}
				if ((threadLocalInstance.OperationFlags & SPUpgradeOperationFlags.V2VSiteUpgrade) != SPUpgradeOperationFlags.None)
				{
					upgradeOperationFlags |= SPUpgradeOperationFlags.V2VSiteUpgrade;
				}
				upgradeOperationFlags &= (SPUpgradeOperationFlags)(-3);
				SPUpgradeSession.ThreadLocalInstance = null;
			}
			SPUpgradeSiteSession spupgradeSiteSession2 = null;
			try
			{
				spupgradeSiteSession2 = (SPUpgradeSiteSession)instance.AcquireObjectUpgradeSession(lockObject, Mode.InPlace, upgradeOperationFlags, threadLocalInstance, checkConcurrentSiteUpgradeSession);
				spupgradeSiteSession2.MainUpgradeStartsNow(false);
				site.Upgrade(flag);
				spupgradeSiteSession2.LogEnd();
			}
			catch (Exception ex)
			{
				this.Log.ErrorTag(2454404U, string.Format(CultureInfo.InvariantCulture, "RunUpgradeSiteSession [{0}] failed.", new object[] { site }), ex);
				if (threadLocalInstance == null)
				{
					throw;
				}
			}
			finally
			{
				if (spupgradeSiteSession2 != null)
				{
					spupgradeSiteSession2.FinishOnLocalThread();
				}
				if (threadLocalInstance != null)
				{
					SPUpgradeSession.ThreadLocalInstance = threadLocalInstance;
				}
			}
		}

		// Token: 0x0601E0D8 RID: 123096 RVA: 0x00A61A10 File Offset: 0x00A5FC10
		[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
		public void RunMigrateSession(IMigratable root, bool bRecursive)
		{
		}

		// Token: 0x0601E0D9 RID: 123097 RVA: 0x00A61A14 File Offset: 0x00A5FC14
		internal static SPUpgradeSession FindActiveFarmUpgradeSession()
		{
			SPFarm local = SPFarm.Local;
			if (local != null)
			{
				SPPersistedTypeCollection<SPUpgradeSession> sppersistedTypeCollection = new SPPersistedTypeCollection<SPUpgradeSession>(local);
				foreach (SPUpgradeSession spupgradeSession in sppersistedTypeCollection)
				{
					if (spupgradeSession.RootObjectId == Guid.Empty && spupgradeSession.Status == SPObjectStatus.Online)
					{
						return spupgradeSession;
					}
				}
			}
			return null;
		}

		// Token: 0x0601E0DA RID: 123098 RVA: 0x00A61A94 File Offset: 0x00A5FC94
		internal static SPUpgradeSession FindActiveSessionByObject(SPPersistedObject obj)
		{
			SPFarm local = SPFarm.Local;
			if (local != null)
			{
				SPPersistedTypeCollection<SPUpgradeSession> sppersistedTypeCollection = new SPPersistedTypeCollection<SPUpgradeSession>(local);
				foreach (SPUpgradeSession spupgradeSession in sppersistedTypeCollection)
				{
					if (spupgradeSession.RootObjectId == obj.Id && spupgradeSession.Status == SPObjectStatus.Online)
					{
						return spupgradeSession;
					}
				}
			}
			return null;
		}

		// Token: 0x0601E0DB RID: 123099 RVA: 0x00A61B14 File Offset: 0x00A5FD14
		internal static string GetSessionLogFile(Guid id)
		{
			SPFarm local = SPFarm.Local;
			if (local != null)
			{
				SPUpgradeSession spupgradeSession = (SPUpgradeSession)local.GetObject(id);
				if (spupgradeSession != null)
				{
					return spupgradeSession.LogFilePath;
				}
			}
			throw new ArgumentException();
		}

		// Token: 0x0601E0DC RID: 123100 RVA: 0x00A61B52 File Offset: 0x00A5FD52
		[Obsolete("SharePoint no longer uses windows internal database")]
		public static void SetupConfigDBToWyukonBootStrapMode(bool useWYukon, bool b2bUpgrade)
		{
		}

		// Token: 0x0601E0DD RID: 123101 RVA: 0x00A61B54 File Offset: 0x00A5FD54
		private static bool IsWYukonConnectionString(string s)
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(s);
			if (SPUtilityInternal.StsCompareStrings(sqlConnectionStringBuilder.DataSource, "np:\\\\.\\pipe\\MSSQL$Microsoft##SSEE\\sql\\query"))
			{
				return true;
			}
			string text;
			string text2;
			SPSqlConnectionString.SplitServerAndInstance(sqlConnectionStringBuilder.DataSource, out text, out text2);
			text = text.Trim(new char[] { '"' });
			text2 = text2.Trim(new char[] { '"' });
			return SPUtilityInternal.StsCompareStrings(text2, "Microsoft##SSEE");
		}

		// Token: 0x0601E0DE RID: 123102 RVA: 0x00A61BC8 File Offset: 0x00A5FDC8
		internal static SqlSession GetUpgradeLockSqlSession()
		{
			string text = string.Empty;
			if (string.IsNullOrEmpty(SPConfigurationDatabase.RegistryConnectionString))
			{
				text = SPFarm.Local.ConfigurationDatabase.ConnectionString.ToString();
			}
			else
			{
				text = SPConfigurationDatabase.RegistryConnectionString;
			}
			string registryConnectionString = SPConfigurationDatabase3.RegistryConnectionString;
			if (registryConnectionString != null && !SPManager.IsWYukonConnectionString(registryConnectionString))
			{
				return SqlSession.GetSession(registryConnectionString);
			}
			if (text != null && !SPManager.IsWYukonConnectionString(text))
			{
				return SqlSession.GetSession(text);
			}
			return null;
		}

		// Token: 0x0601E0DF RID: 123103 RVA: 0x00A61C2F File Offset: 0x00A5FE2F
		internal SPUpgradeSession AcquireObjectUpgradeSession(object obj, Mode mode, SPUpgradeOperationFlags upgradeOperationFlags)
		{
			return this.AcquireObjectUpgradeSession(obj, mode, upgradeOperationFlags, null, true);
		}

		// Token: 0x0601E0E0 RID: 123104 RVA: 0x00A61C3C File Offset: 0x00A5FE3C
		internal SPUpgradeSession AcquireObjectUpgradeSession(object obj, Mode mode, SPUpgradeOperationFlags upgradeOperationFlags, SPUpgradeSession rootSession, bool checkConcurrentSiteUpgradeSession = true)
		{
			Guid guid = Guid.NewGuid();
			string machineName = Environment.MachineName;
			string empty = string.Empty;
			SPUpgradeSession spupgradeSession = null;
			bool flag = (upgradeOperationFlags & SPUpgradeOperationFlags.ForceOverride) != SPUpgradeOperationFlags.None;
			SqlSession upgradeLockSqlSession = SPManager.GetUpgradeLockSqlSession();
			SPContentDatabase spcontentDatabase = obj as SPContentDatabase;
			SPSite spsite = obj as SPSite;
			SPPersistedObject sppersistedObject = obj as SPPersistedObject;
			string text;
			if (spcontentDatabase != null)
			{
				text = SqlSession.GetConnectionStringForLogging(spcontentDatabase.DatabaseConnectionString);
			}
			else if (spsite != null)
			{
				text = spsite.ID.ToString();
			}
			else
			{
				if (!(sppersistedObject != null))
				{
					throw new SPUpgradeException("Could not get an ID on object that was not an SPSite or SPPersistedObject");
				}
				text = sppersistedObject.Id.ToString();
			}
			SPLock.CleanupStaleSession();
			if ((spsite != null && !SPUpgradeSiteSession.AcquireSiteUpgradeLock(spsite, guid, checkConcurrentSiteUpgradeSession)) || (spsite == null && !SPLock.Acquire(upgradeLockSqlSession, SPLockType.Upgrade, text, ref guid, ref machineName, ref empty, flag)))
			{
				throw new SPUpgradeLockException(string.Format(CultureInfo.InvariantCulture, "Failed to acquire a session to upgrade this object (name = {0}). The same object is being upgraded on server ={1}, and command line = {2}", new object[] { text, machineName, empty }));
			}
			try
			{
				spupgradeSession = SPUpgradeSession.StartOnLocalThread(SPFarm.Local, this, guid, obj, false, false, mode, upgradeOperationFlags, rootSession);
				if (spupgradeSession != null)
				{
					spupgradeSession.Update();
				}
				SPLock.EnsureSessionMaintenanceThread();
			}
			catch (Exception ex)
			{
				if (spupgradeSession != null)
				{
					spupgradeSession.Log.ErrorTag(2454405U, ex.ToString());
					spupgradeSession.FinishOnLocalThread();
				}
			}
			return spupgradeSession;
		}

		// Token: 0x0601E0E1 RID: 123105 RVA: 0x00A61DB4 File Offset: 0x00A5FFB4
		internal static Guid AcquireFarmUpgradeLock(bool bForce, bool singleClickInstall)
		{
			Guid empty = Guid.Empty;
			string text = Environment.MachineName;
			string empty2 = string.Empty;
			SqlSession upgradeLockSqlSession = SPManager.GetUpgradeLockSqlSession();
			if (upgradeLockSqlSession != null)
			{
				for (;;)
				{
					SPLock.CleanupStaleSession();
					text = Environment.MachineName;
					if (SPLock.Acquire(upgradeLockSqlSession, SPLockType.Upgrade, string.Empty, ref empty, ref text, ref empty2, bForce))
					{
						break;
					}
					string text2 = string.Format(CultureInfo.InvariantCulture, "Failed to acquire the lock to upgrade this farm. SharePoint is being upgraded by a different server [{0}]. SharePoint will try again automatically after one minute.", new object[] { text });
					ULSEvent.eventWSSFarmUpgradeLockAcquireFailed.Send(text2);
					Thread.Sleep(60000);
				}
				SPLock.EnsureSessionMaintenanceThread();
				return empty;
			}
			if (singleClickInstall)
			{
				return Guid.NewGuid();
			}
			throw new SPUpgradeLockException(string.Format(CultureInfo.InvariantCulture, "Invalid sql session for obtaining an upgrade lock. Possible cause of this is incorrect use of the -b2b or -v2v parameter in psconfig command.", new object[0]));
		}

		// Token: 0x0601E0E2 RID: 123106 RVA: 0x00A61E60 File Offset: 0x00A60060
		internal static void ReleaseFarmUpgradeLock(bool singleClickInstall)
		{
			try
			{
				if (!singleClickInstall)
				{
					SPLock.Release(SPManager.GetUpgradeLockSqlSession(), SPLockType.Upgrade, Environment.MachineName, string.Empty);
				}
			}
			catch (Exception ex)
			{
				ULSEvent.eventWSSFarmUpgradeLockReleaseFailed.Send(string.Format(CultureInfo.InvariantCulture, "Exception happened when releasing the lock to upgrade this farm : {0}. Run psconfig.exe -cmd upgrade with the -force option to release the lock and continue the upgrade.", new object[] { ex }));
			}
		}

		// Token: 0x0601E0E3 RID: 123107 RVA: 0x00A61EC4 File Offset: 0x00A600C4
		internal static void ReleaseUpgradeLock(Guid lockid)
		{
			try
			{
				SPLock.Release(SPManager.GetUpgradeLockSqlSession(), SPLockType.Upgrade, lockid);
			}
			catch (Exception ex)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Failed to release the upgrade lock with id = {0}. Addtional info: {1}", new object[] { lockid, ex });
				ULSEvent.eventWSSFarmUpgradeLockReleaseFailed.Send(text);
				throw;
			}
		}

		// Token: 0x0601E0E4 RID: 123108 RVA: 0x00A61F24 File Offset: 0x00A60124
		public static bool PeekIsUpgradeRunning()
		{
			SPUpgradeSession threadLocalInstance = SPUpgradeSession.ThreadLocalInstance;
			if (threadLocalInstance != null)
			{
				try
				{
					return threadLocalInstance.Mode != Mode.None;
				}
				catch (Exception)
				{
				}
				return false;
			}
			return false;
		}

		// Token: 0x17009A96 RID: 39574
		// (get) Token: 0x0601E0E5 RID: 123109 RVA: 0x00A61F6C File Offset: 0x00A6016C
		public SqlConnectionStringBuilder ConnectionString
		{
			get
			{
				if (this.m_dsnConfig != null)
				{
					return new SqlConnectionStringBuilder(this.m_dsnConfig);
				}
				return null;
			}
		}

		// Token: 0x17009A97 RID: 39575
		// (get) Token: 0x0601E0E6 RID: 123110 RVA: 0x00A61F83 File Offset: 0x00A60183
		internal SqlConnectionStringBuilder ConnectionString3
		{
			get
			{
				if (this.m_dsnConfig3 != null)
				{
					return new SqlConnectionStringBuilder(this.m_dsnConfig3);
				}
				return null;
			}
		}

		// Token: 0x17009A98 RID: 39576
		// (get) Token: 0x0601E0E7 RID: 123111 RVA: 0x00A61F9A File Offset: 0x00A6019A
		internal SPConfigurationDatabase3 ConfigurationDatabase3
		{
			get
			{
				if (this.m_dbConfig3 == null && this.ConnectionString3 != null)
				{
					this.m_dbConfig3 = new SPConfigurationDatabase3(this.ConnectionString3);
				}
				return this.m_dbConfig3;
			}
		}

		// Token: 0x17009A99 RID: 39577
		// (get) Token: 0x0601E0E8 RID: 123112 RVA: 0x00A61FC3 File Offset: 0x00A601C3
		public static bool RevertAllDocumentCustomizationsOnUpgrade
		{
			get
			{
				return SPManager.Instance.GlobalUpgradeSettings.ReghostOnUpgrade;
			}
		}

		// Token: 0x17009A9A RID: 39578
		// (get) Token: 0x0601E0E9 RID: 123113 RVA: 0x00A61FD4 File Offset: 0x00A601D4
		public static TimeSpan ActionTimeThresholdInCompatibleMode
		{
			get
			{
				int localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue<int>(SPUtilityInternal.VKEY_FPSEVer, "UpgradeActionTimeThresholdInCompatibleMode", 10);
				return new TimeSpan(0, 0, localMachineRegistryValue);
			}
		}

		// Token: 0x17009A9B RID: 39579
		// (get) Token: 0x0601E0EA RID: 123114 RVA: 0x00A61FFB File Offset: 0x00A601FB
		internal SPUpgradeJobDefinition TimerJob
		{
			get
			{
				return SPManager.GetUpgradeTimerJob(this.Farm);
			}
		}

		// Token: 0x0601E0EB RID: 123115 RVA: 0x00A62008 File Offset: 0x00A60208
		internal bool CanUpgrade(object o)
		{
			return this.Session.CanUpgrade(o);
		}

		// Token: 0x0601E0EC RID: 123116 RVA: 0x00A62016 File Offset: 0x00A60216
		internal TriState IsBackwardsCompatible(object o, bool bRecurse)
		{
			return this.Session.IsBackwardsCompatible(o, bRecurse);
		}

		// Token: 0x0601E0ED RID: 123117 RVA: 0x00A62025 File Offset: 0x00A60225
		internal void GetObjectSchemaVersions(object o, List<Type> lstSequence, List<Version> lstSchemaVersion, List<Version> lstTargetSchemaVersion)
		{
			this.Session.GetObjectSchemaVersions(o, lstSequence, lstSchemaVersion, lstTargetSchemaVersion);
		}

		// Token: 0x0601E0EE RID: 123118 RVA: 0x00A62037 File Offset: 0x00A60237
		internal bool NeedsUpgrade(object o, bool bRecurse)
		{
			return this.Session.NeedsUpgrade(o, bRecurse);
		}

		// Token: 0x0601E0EF RID: 123119 RVA: 0x00A62046 File Offset: 0x00A60246
		internal void NeedsUpgradeFalse(object o)
		{
			this.Session.NeedsUpgradeFalse(o);
		}

		// Token: 0x0601E0F0 RID: 123120 RVA: 0x00A62054 File Offset: 0x00A60254
		internal void NeedsUpgradeFalsePreviousVersion(object o)
		{
			this.Session.NeedsUpgradeFalsePreviousVersion(o);
		}

		// Token: 0x0601E0F1 RID: 123121 RVA: 0x00A62062 File Offset: 0x00A60262
		internal bool NeedsSiteUpgradePreviousVersion(SPSite site)
		{
			return this.Session.NeedsSiteUpgradePreviousVersion(site);
		}

		// Token: 0x0601E0F2 RID: 123122 RVA: 0x00A62070 File Offset: 0x00A60270
		internal void Upgrade(object o, bool bRecurse)
		{
			this.Session.Upgrade(o, bRecurse);
		}

		// Token: 0x0601E0F3 RID: 123123 RVA: 0x00A6207F File Offset: 0x00A6027F
		public SPManager()
		{
			this.InitDsn(false);
		}

		// Token: 0x0601E0F4 RID: 123124 RVA: 0x00A6209C File Offset: 0x00A6029C
		private void InitDsn(bool bRefresh)
		{
			if (bRefresh)
			{
				this.m_dsnConfig = null;
				this.m_dsnConfig3 = null;
			}
			string text;
			if (this.m_dsnConfig == null && (text = SPConfigurationDatabase.RegistryConnectionString) != null)
			{
				this.m_dsnConfig = new SPSqlConnectionString(text).ToBuilder().ToString();
			}
			if (this.m_dsnConfig3 == null && (text = SPConfigurationDatabase3.RegistryConnectionString) != null)
			{
				this.m_dsnConfig3 = new SPSqlConnectionString(text).ToBuilder().ToString();
			}
		}

		// Token: 0x17009A9C RID: 39580
		// (get) Token: 0x0601E0F5 RID: 123125 RVA: 0x00A6210A File Offset: 0x00A6030A
		public SPFarm Farm
		{
			get
			{
				if (this.m_farm == null)
				{
					this.m_farm = SPFarm.Local;
				}
				return this.m_farm;
			}
		}

		// Token: 0x17009A9D RID: 39581
		// (get) Token: 0x0601E0F6 RID: 123126 RVA: 0x00A6212C File Offset: 0x00A6032C
		public SPFarm Farm3
		{
			get
			{
				SPFarm spfarm = null;
				SPConfigurationDatabase3 configurationDatabase = this.ConfigurationDatabase3;
				if (configurationDatabase != null)
				{
					spfarm = configurationDatabase.Farm;
				}
				return spfarm;
			}
		}

		// Token: 0x17009A9E RID: 39582
		// (get) Token: 0x0601E0F7 RID: 123127 RVA: 0x00A6214D File Offset: 0x00A6034D
		public SPLog Log
		{
			get
			{
				return SPLog.GetInstance(base.GetType().Name);
			}
		}

		// Token: 0x0601E0F8 RID: 123128 RVA: 0x00A62160 File Offset: 0x00A60360
		internal static void CreateGlobalUpgradeSettingsObject(SPFarm farm)
		{
			SPUpgradeSettings spupgradeSettings = (SPUpgradeSettings)farm.GetObject(string.Empty, farm.Id, typeof(SPUpgradeSettings));
			if (spupgradeSettings == null)
			{
				spupgradeSettings = new SPUpgradeSettings(farm);
				spupgradeSettings.Update();
			}
		}

		// Token: 0x0601E0F9 RID: 123129 RVA: 0x00A621A4 File Offset: 0x00A603A4
		internal void InplaceUpgradeAdministrationWebApplication()
		{
			try
			{
				SPWebServiceInstance localAdministration = SPWebServiceInstance.LocalAdministration;
				SPServer spserver = ((localAdministration != null) ? localAdministration.Server : SPServer.Local);
				SPFarm farm = spserver.Farm;
				farm.Upgrade(false);
				if (spserver.NeedsUpgrade)
				{
					spserver.Upgrade(false);
				}
				if (localAdministration != null)
				{
					this.Log.DebugTag(2454406U, string.Format(CultureInfo.InvariantCulture, "Ensure that the admin web services instance and its descendants are upgraded, so that central admin could be shown.", new object[0]));
					this.Session.Upgrade(localAdministration, true);
					this.Session.Invalidate();
				}
				this.Log.DebugTag(2454407U, "Scanning for new health rules.");
				SPHealthAnalyzer.ScanForRules();
				this.Session.SetOverallProgressPercentage((double)this.Session.m_percentageBootStrap + (double)this.Session.m_percentageCentralAdmin);
			}
			catch (Exception ex)
			{
				this.Log.ErrorTag(2454408U, "SPManager.InplaceUpgradeAdministrationWebApplication failed.", ex);
				this.Session.FinishOnLocalThread();
				throw;
			}
		}

		// Token: 0x0601E0FA RID: 123130 RVA: 0x00A622A8 File Offset: 0x00A604A8
		internal static bool SqlServerMinimumVersion(string server, string instance, string name, string username, string password, out bool hasAccess, out bool hasAdminRights, out Version version, out bool edition64, out string message)
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
			sqlConnectionStringBuilder.InitialCatalog = name;
			sqlConnectionStringBuilder.DataSource = (string.IsNullOrEmpty(instance) ? server : (server + "\\" + instance));
			if (username != null && password != null)
			{
				sqlConnectionStringBuilder.IntegratedSecurity = false;
				sqlConnectionStringBuilder.UserID = username;
				sqlConnectionStringBuilder.Password = password;
			}
			else
			{
				sqlConnectionStringBuilder.IntegratedSecurity = true;
			}
			bool flag;
			return SPManager.SqlServerMinimumVersion(new SqlSession(sqlConnectionStringBuilder.ToString(), null), out hasAccess, out hasAdminRights, out version, out edition64, out flag, out message);
		}

		// Token: 0x0601E0FB RID: 123131 RVA: 0x00A62324 File Offset: 0x00A60524
		internal static bool SqlServerMinimumVersion(SqlSession session, out bool hasAccess, out bool hasAdminRights, out Version version, out bool edition64, out bool isAzure, out string message)
		{
			version = new Version("0.0.0.0");
			message = null;
			edition64 = false;
			hasAccess = true;
			hasAdminRights = true;
			bool flag = false;
			isAzure = false;
			bool flag2 = false;
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(session.ConnectionString);
			try
			{
				SPDatabase.GetSqlVersion(session, out version, out edition64, out flag, out isAzure, out flag2);
			}
			catch (SqlException)
			{
				hasAccess = false;
				message = SPResource.GetString("CannotConnectToDatabase", new object[] { sqlConnectionStringBuilder.DataSource, sqlConnectionStringBuilder.InitialCatalog });
			}
			if (!hasAccess)
			{
				return false;
			}
			if (!string.IsNullOrEmpty(sqlConnectionStringBuilder.UserID) && !string.IsNullOrEmpty(sqlConnectionStringBuilder.Password))
			{
				hasAdminRights = SPDatabase.IsCurrentUserSqlSecurityAdmin(session);
			}
			if ((isAzure && version < SPConstant.SqlAzureMinProductVersion) || (flag2 && version < SPConstant.SqlAzureMIMinProductVersion) || (!isAzure && !flag2 && version < SPConstant.SqlMinProductVersion))
			{
				message = SPResource.GetVersionedString15("InvalidDatabaseVersion", new object[] { sqlConnectionStringBuilder.DataSource, version });
				return false;
			}
			return true;
		}

		// Token: 0x0601E0FC RID: 123132 RVA: 0x00A6243C File Offset: 0x00A6063C
		private static void ReadUserNamePasswordFromPropertyXml(string xml, out string username, out string password)
		{
			string text = "<sFld type=\"String\" name=\"m_Password\">";
			string text2 = "</sFld>";
			string text3 = "<sFld type=\"String\" name=\"m_Username\">";
			string text4 = "</sFld>";
			string text5 = "<fld name=\"m_Password\" type=\"null\" />";
			string text6 = "<fld name=\"m_Username\" type=\"null\" />";
			username = null;
			password = null;
			if (!xml.Contains(text6) && !xml.Contains(text5))
			{
				int num = xml.IndexOf(text3, StringComparison.OrdinalIgnoreCase);
				if (num != -1)
				{
					num += text3.Length;
					int num2 = xml.IndexOf(text4, num, StringComparison.OrdinalIgnoreCase);
					if (num2 != -1)
					{
						username = xml.Substring(num, num2 - num);
					}
				}
				if (username != null)
				{
					num = xml.IndexOf(text, num, StringComparison.OrdinalIgnoreCase);
					if (num != -1)
					{
						num += text.Length;
						int num2 = xml.IndexOf(text2, num, StringComparison.OrdinalIgnoreCase);
						if (num2 != -1)
						{
							password = xml.Substring(num, num2 - num);
						}
					}
				}
			}
		}

		// Token: 0x0601E0FD RID: 123133 RVA: 0x00A62508 File Offset: 0x00A60708
		internal static bool PreviousFarmTooBigForInplaceUpgrade(out string message)
		{
			string text = "\r\n                SELECT \r\n                    Servers.Name AS Server,\r\n                    Instances.Name AS Instance,\r\n                    Databases.Name AS DatabaseName,\r\n                    Databases.Properties AS PropertyXml                    \r\n                FROM \r\n                    Objects AS Instances\r\n                JOIN\r\n                    Objects AS Servers ON Instances.ParentId = Servers.Id\r\n                JOIN\r\n                    Objects AS Databases ON Databases.ParentId = Instances.Id\r\n                WHERE\r\n                    Instances.Properties LIKE '<object type=\"Microsoft.SharePoint.Administration.SPDatabaseServiceInstance,%'\r\n                    AND Databases.Properties LIKE '<object type=\"Microsoft.SharePoint.Administration.SPContentDatabase,%'\r\n                ";
			bool flag = false;
			string registryConnectionString = SPConfigurationDatabase3.RegistryConnectionString;
			double num = 0.0;
			message = string.Empty;
			if (registryConnectionString != null)
			{
				SqlSession wyukonSafeSqlSession = WyukonToSqlExpress.GetWyukonSafeSqlSession(new SqlConnectionStringBuilder(registryConnectionString));
				using (SqlCommand sqlCommand = new SqlCommand(text))
				{
					using (SqlDataReader sqlDataReader = wyukonSafeSqlSession.ExecuteReader(sqlCommand))
					{
						while (sqlDataReader.Read())
						{
							try
							{
								string @string = sqlDataReader.GetString(1);
								string string2 = sqlDataReader.GetString(0);
								string string3 = sqlDataReader.GetString(2);
								string string4 = sqlDataReader.GetString(3);
								string text2;
								string text3;
								SPManager.ReadUserNamePasswordFromPropertyXml(string4, out text2, out text3);
								SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
								sqlConnectionStringBuilder.InitialCatalog = string3;
								sqlConnectionStringBuilder.DataSource = ((!string.IsNullOrEmpty(@string)) ? (string2 + "\\" + @string) : string2);
								if (text2 != null && text3 != null)
								{
									sqlConnectionStringBuilder.IntegratedSecurity = false;
									sqlConnectionStringBuilder.UserID = text2;
									sqlConnectionStringBuilder.Password = text3;
								}
								else
								{
									sqlConnectionStringBuilder.IntegratedSecurity = true;
								}
								SqlSession wyukonSafeSqlSession2 = WyukonToSqlExpress.GetWyukonSafeSqlSession(sqlConnectionStringBuilder);
								double num2;
								double num3;
								SPDatabase.GetDatabaseSpaceInMB(wyukonSafeSqlSession2, sqlConnectionStringBuilder, out num2, out num3);
								ULS.SendTraceTag(1702441334U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Found content database [{0}] from previous version sharepoint farm. Size = {1:F2} MB", new object[]
								{
									SqlSession.GetConnectionStringForLogging(sqlConnectionStringBuilder.ConnectionString),
									num2
								}));
								num += num2;
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(1702441335U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "An error occured while checking the space used by the previous version of SharePoint farm.  Exception detail: {0}", new object[] { ex }));
							}
						}
					}
					num /= 1024.0;
					if (num > 100.0)
					{
						message = SPResource.GetString("PreviousFarmTooBigForInplaceUpgrade", new object[] { num, 100 });
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x0601E0FE RID: 123134 RVA: 0x00A62744 File Offset: 0x00A60944
		private static void PopulateSqlValidationDicts(Dictionary<string, string> dictSqlServerNoAcess, Dictionary<string, string> dictSqlServerOldVersion, Dictionary<string, string> dictSqlServerNon64, string serverInstance, bool hasAccess, bool hasAdminRights, bool hasMinimumVersion, bool edition64, string message)
		{
			if (!hasAccess)
			{
				dictSqlServerNoAcess[serverInstance] = null;
				return;
			}
			if (!hasMinimumVersion)
			{
				if (!edition64)
				{
					dictSqlServerNon64[serverInstance] = null;
					return;
				}
				dictSqlServerOldVersion[serverInstance] = message;
			}
		}

		// Token: 0x0601E0FF RID: 123135 RVA: 0x00A62770 File Offset: 0x00A60970
		internal static void ValidateSqlServerVersions(out Dictionary<string, string> dictSqlServerNoAcess, out Dictionary<string, string> dictSqlServerOldVersion, out Dictionary<string, string> dictSqlServerNon64)
		{
			string text = "\r\n                SELECT \r\n                    Servers.Name AS Server,\r\n                    Instances.Name AS Instance,\r\n                    Databases.Name AS DatabaseName,\r\n                    Databases.Properties AS PropertyXml                    \r\n                FROM \r\n                    Objects AS Instances\r\n                JOIN\r\n                    Objects AS Servers ON Instances.ParentId = Servers.Id\r\n                JOIN\r\n                    Objects AS Databases ON Databases.ParentId = Instances.Id\r\n                WHERE\r\n                    Instances.Properties LIKE '<object type=\"Microsoft.SharePoint.Administration.SPDatabaseServiceInstance,%'\r\n                ";
			string text2 = SPConfigurationDatabase3.RegistryConnectionString;
			if (text2 == null)
			{
				text2 = SPConfigurationDatabase.RegistryConnectionString;
			}
			List<string> list = new List<string>();
			dictSqlServerOldVersion = new Dictionary<string, string>();
			dictSqlServerNon64 = new Dictionary<string, string>();
			dictSqlServerNoAcess = new Dictionary<string, string>();
			if (text2 != null)
			{
				string text3;
				bool flag2;
				bool flag3;
				Version version;
				bool flag4;
				string text4;
				bool flag;
				if (SPManager.IsWYukonConnectionString(text2))
				{
					text3 = Environment.MachineName + "\\SharePoint";
					flag = SPManager.SqlServerMinimumVersion(Environment.MachineName, "SharePoint", "master", null, null, out flag2, out flag3, out version, out flag4, out text4);
					SPManager.PopulateSqlValidationDicts(dictSqlServerNoAcess, dictSqlServerOldVersion, dictSqlServerNon64, text3, flag2, flag3, flag, flag4, text4);
					return;
				}
				SqlSession session = SqlSession.GetSession(text2);
				SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(text2);
				text3 = sqlConnectionStringBuilder.DataSource;
				bool flag5;
				flag = SPManager.SqlServerMinimumVersion(session, out flag2, out flag3, out version, out flag4, out flag5, out text4);
				SPManager.PopulateSqlValidationDicts(dictSqlServerNoAcess, dictSqlServerOldVersion, dictSqlServerNon64, text3, flag2, flag3, flag, flag4, text4);
				if (!flag2)
				{
					return;
				}
				using (SqlCommand sqlCommand = new SqlCommand(text))
				{
					using (SqlDataReader sqlDataReader = session.ExecuteReader(sqlCommand))
					{
						while (sqlDataReader.Read())
						{
							string @string = sqlDataReader.GetString(1);
							string string2 = sqlDataReader.GetString(0);
							string string3 = sqlDataReader.GetString(2);
							string string4 = sqlDataReader.GetString(3);
							text3 = string2;
							if (!string.IsNullOrEmpty(@string))
							{
								text3 = text3 + "\\" + @string;
							}
							if (!list.Contains(text3))
							{
								string text5;
								string text6;
								SPManager.ReadUserNamePasswordFromPropertyXml(string4, out text5, out text6);
								flag = SPManager.SqlServerMinimumVersion(string2, @string, string3, text5, text6, out flag2, out flag3, out version, out flag4, out text4);
								SPManager.PopulateSqlValidationDicts(dictSqlServerNoAcess, dictSqlServerOldVersion, dictSqlServerNon64, text3, flag2, flag3, flag, flag4, text4);
								list.Add(text3);
							}
						}
					}
				}
			}
		}

		// Token: 0x0601E100 RID: 123136 RVA: 0x00A6293C File Offset: 0x00A60B3C
		internal static Dictionary<int, string> ValidateLanguagePacks()
		{
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			CultureInfo cultureInfo = SPAdministrationServiceUtilities.ServerCultureFromVersion(12, false);
			CultureInfo serverCulture = SPAdministrationServiceUtilities.ServerCulture;
			if (cultureInfo != null)
			{
				List<int> list = SPAdministrationServiceUtilities.LanguagePackInstalled(12);
				List<int> list2 = SPAdministrationServiceUtilities.LanguagePackInstalled(16);
				int lcid = cultureInfo.LCID;
				int lcid2 = serverCulture.LCID;
				if (lcid != lcid2 && !list2.Contains(lcid))
				{
					dictionary[lcid] = cultureInfo.ToString();
				}
				foreach (int num in list)
				{
					if (num != lcid2 && !list2.Contains(num))
					{
						dictionary[num] = new CultureInfo(num).DisplayName;
					}
				}
			}
			return dictionary;
		}

		// Token: 0x0601E101 RID: 123137 RVA: 0x00A62A08 File Offset: 0x00A60C08
		internal static Dictionary<Guid, string> ValidateProductUpgradeCoverage()
		{
			string text = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\14.0\\WSS\\InstalledProducts";
			string text2 = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS\\InstalledProducts";
			string text3 = "DisplayName";
			string text4 = "UpgradesFrom";
			Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
			Dictionary<Guid, string> dictionary2 = new Dictionary<Guid, string>();
			Dictionary<Guid, string> dictionary3 = new Dictionary<Guid, string>();
			using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text))
			{
				if (registryKey != null)
				{
					string[] subKeyNames = registryKey.GetSubKeyNames();
					foreach (string text5 in subKeyNames)
					{
						Guid guid = new Guid(text5);
						try
						{
							using (RegistryKey registryKey2 = registryKey.OpenSubKey(text5))
							{
								using (RegistryKey registryKey3 = registryKey2.OpenSubKey(text3))
								{
									string text6 = (string)registryKey3.GetValue(null);
									if (!dictionary.ContainsKey(guid))
									{
										ULS.SendTraceTag(1701197411U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Found pervious version Product [{0}] (Id = [{1}])", new object[] { text6, text5 }));
										dictionary[guid] = text6;
									}
									else
									{
										ULS.SendTraceTag(1701197412U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Duplicated pervious version Product registry [{0}] (Id = [{1}])", new object[] { text6, text5 }));
									}
								}
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1701197413U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Error processing previous version product [{0}] registry settings. Skipping this product. Error details: {1}", new object[] { guid, ex }));
						}
					}
				}
				else
				{
					ULS.SendTraceTag(1701197414U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "No previous version installed products registry found at {0}.", new object[] { text }));
				}
			}
			using (RegistryKey registryKey4 = Registry.LocalMachine.OpenSubKey(text2))
			{
				if (registryKey4 != null)
				{
					string[] subKeyNames2 = registryKey4.GetSubKeyNames();
					foreach (string text7 in subKeyNames2)
					{
						try
						{
							using (RegistryKey registryKey5 = registryKey4.OpenSubKey(text7))
							{
								string text8 = text7;
								using (RegistryKey registryKey6 = registryKey5.OpenSubKey(text3))
								{
									if (registryKey6 != null)
									{
										text8 = (string)registryKey6.GetValue(null);
									}
								}
								ULS.SendTraceTag(1701197415U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Processing current version product [{0}] registry settings.", new object[] { text8 }));
								using (RegistryKey registryKey7 = registryKey5.OpenSubKey(text4))
								{
									string[] valueNames = registryKey7.GetValueNames();
									foreach (string text9 in valueNames)
									{
										if (!string.IsNullOrEmpty(text9))
										{
											Guid guid2 = new Guid(text9);
											string text10 = (string)registryKey7.GetValue(text9);
											ULS.SendTraceTag(1701197416U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Product [{0}] (Id = [{1}]) covers the previous version of [{2}] (Id = {3})", new object[] { text8, text7, text10, text9 }));
											if (!dictionary2.ContainsKey(guid2))
											{
												dictionary2[guid2] = text10;
											}
										}
									}
								}
							}
						}
						catch (Exception ex2)
						{
							ULS.SendTraceTag(1701197417U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Error processing current version product [{0}] registry settings. Skipping this product. Error details: {1}", new object[] { text7, ex2 }));
						}
					}
				}
				else
				{
					ULS.SendTraceTag(1701197418U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "No current version installed products registry found at {0}.", new object[] { text2 }));
				}
			}
			foreach (KeyValuePair<Guid, string> keyValuePair in dictionary)
			{
				if (!dictionary2.ContainsKey(keyValuePair.Key))
				{
					dictionary3[keyValuePair.Key] = keyValuePair.Value;
				}
			}
			return dictionary3;
		}

		// Token: 0x0601E102 RID: 123138 RVA: 0x00A62F0C File Offset: 0x00A6110C
		private void RemoveLastUpdatedProcessInformation(SqlConnectionStringBuilder scsbConfigurationDatabase)
		{
			string text = "\r\n                DECLARE @startTag nvarchar(64)\r\n                DECLARE @endTag nvarchar(16)\r\n                DECLARE @startTagLength int\r\n                SET @startTag = '<sFld type=\"String\" name=\"m_LastUpdatedProcess\">'\r\n                SET @endTag = '</sFld>'\r\n                SET @startTagLength = LEN(@startTag)\r\n                \r\n                UPDATE Objects SET Properties = \r\n                SUBSTRING(Properties, 0, \r\n                    CHARINDEX(\r\n                        @startTag, \r\n                        Properties) + @startTagLength) \r\n                + SUBSTRING(\r\n                    Properties,\r\n                    CHARINDEX(\r\n                        @endTag, \r\n                        Properties, \r\n                        CHARINDEX(\r\n                            @startTag,\r\n                            Properties)),\r\n                    LEN(Properties) - \r\n                        (CHARINDEX(\r\n                            @endTag,\r\n                            Properties,\r\n                            CHARINDEX(\r\n                                @startTag,\r\n                                Properties))) + 1)\r\n                ";
			SqlSession session = SqlSession.GetSession(scsbConfigurationDatabase.ToString());
			Version version = SPDatabaseSequence.GetVersion(null, SPConstant.BuildVersionId, null, session, null);
			if (version < SPConstant.SharePoint14RCBuildVersion)
			{
				this.Log.InfoTag(2454409U, string.Format(CultureInfo.InvariantCulture, "Remove LastUpdated process information from {0}", new object[] { scsbConfigurationDatabase }));
				using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(text))
				{
					session.ExecuteNonQuery(sqlCommand);
				}
			}
		}

		// Token: 0x0601E103 RID: 123139 RVA: 0x00A62FA0 File Offset: 0x00A611A0
		private void UnifyPublicKeyTokenInPre15ConfigurationDatabase(SqlConnectionStringBuilder scsb)
		{
			string text = "\r\n                ALTER TABLE [dbo].[Objects] ALTER COLUMN Properties nvarchar(max)\r\n                ";
			string text2 = "\r\n                UPDATE Objects SET Properties = REPLACE(Properties, 'Version=12.0.0.0, Culture=neutral, PublicKeyToken=94de0004b6e3fcc5', 'Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c')\r\n                UPDATE Objects SET Properties = REPLACE(Properties, 'Version=14.0.0.0, Culture=neutral, PublicKeyToken=94de0004b6e3fcc5', 'Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c')\r\n                UPDATE Classes SET FullName = REPLACE(FullName, 'Version=12.0.0.0, Culture=neutral, PublicKeyToken=94de0004b6e3fcc5', 'Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c')\r\n                UPDATE Classes SET FullName = REPLACE(FullName, 'Version=14.0.0.0, Culture=neutral, PublicKeyToken=94de0004b6e3fcc5', 'Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c')                \r\n                ";
			string text3 = "\r\n                UPDATE \r\n                    Objects \r\n                SET \r\n                    Name = CASE \r\n                        WHEN Name = 'SPTimerV3' THEN '{0}'\r\n                        WHEN Name = 'SPAdmin' THEN '{1}'\r\n                        WHEN Name = 'SPWriter' THEN '{2}'\r\n                        ELSE Name End\r\n                ";
			SqlSession session = SqlSession.GetSession(scsb.ToString());
			this.Log.InfoTag(2454410U, string.Format(CultureInfo.InvariantCulture, "Unifying public key tokens in configuration database [{0}]", new object[] { scsb }));
			using (SqlCommand sqlCommand = SPSqlCommandFactory.Make(text))
			{
				session.ExecuteNonQuery(sqlCommand);
			}
			using (SqlCommand sqlCommand2 = SPSqlCommandFactory.Make(text2))
			{
				session.ExecuteNonQuery(sqlCommand2);
			}
			string text4 = string.Format(CultureInfo.InvariantCulture, text3, new object[]
			{
				SPConstants.TimerServiceName,
				SPConstants.AdminServiceName,
				SPConstants.VssWriterServiceName
			});
			using (SqlCommand sqlCommand3 = SPSqlCommandFactory.Make(text4))
			{
				session.ExecuteNonQuery(sqlCommand3);
			}
		}

		// Token: 0x0601E104 RID: 123140 RVA: 0x00A630B4 File Offset: 0x00A612B4
		internal void BootStrap(Guid sessionId, SPUpgradeOperationFlags flags)
		{
			SPUpgradeSession spupgradeSession = new SPUpgradeSession(this, sessionId, true, false);
			SPUpgradeSession.ThreadLocalInstance = spupgradeSession;
			spupgradeSession.EnsureLogFiles();
			spupgradeSession.OperationFlags = flags;
			spupgradeSession.InBootStrap = true;
			if (spupgradeSession.SingleClickInstall)
			{
				if (SPManager.GetUpgradeLockSqlSession() == null)
				{
					spupgradeSession.NoAcquiredLock = true;
				}
				else
				{
					SPLock.EnsureSessionMaintenanceThread();
				}
			}
			spupgradeSession.LogStart();
			try
			{
				this.Log.InfoTag(2454411U, string.Format(CultureInfo.InvariantCulture, "Upgrade Boot Strap starts. Initialized in Mode: {0}, as MachineAdmin: {1}.", new object[]
				{
					this.Mode,
					SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin()
				}));
				this.InitDsn(false);
				if (this.ConnectionString != null)
				{
					this.Log.DebugTag(2454412U, string.Format(CultureInfo.InvariantCulture, "Detected current version configuration database dsn: {0}.", new object[] { SqlSession.GetConnectionStringForLogging(this.ConnectionString.ToString()) }));
				}
				if (this.ConnectionString == null)
				{
					string text = "No connection string to a WSS configuration database detected.";
					this.Log.ErrorTag(2454413U, text);
					throw new SPUpgradeException(text);
				}
				if ((flags & SPUpgradeOperationFlags.MajorVersionUpgrade) == SPUpgradeOperationFlags.None && this.ConnectionString != null)
				{
					this.RemoveLastUpdatedProcessInformation(this.ConnectionString);
				}
				if (SPConfigurationDatabaseDebuggingSettings.DeleteObjectCacheDuringUpgradeBootStrap)
				{
					SPConfigurationDatabase.InvalidateLocalConfigCache();
				}
				SPConfigurationDatabase spconfigurationDatabase = SPConfigurationDatabase.Local;
				if (null == spconfigurationDatabase)
				{
					spconfigurationDatabase = new SPConfigurationDatabase();
					spconfigurationDatabase.AutoResolveMissingTypes = true;
					spconfigurationDatabase.Id = SPConfigurationDatabase3.RegistryId;
					spconfigurationDatabase.NeedsUpgrade = true;
					spconfigurationDatabase.Initialize(this.ConnectionString, false, false, false);
					spconfigurationDatabase.UpgradeContext["ConfigurationDatabase"] = this.ConnectionString.ToString();
				}
				SPFarm.ClearAdministratorsCache();
				if (SPConfigurationDatabaseDebuggingSettings.InvalidateConfigCacheDuringUpgradeBootStrap)
				{
					this.Log.DebugTag(2454414U, string.Format(CultureInfo.InvariantCulture, "Cleaning up local config cache", new object[0]));
					spconfigurationDatabase.InvalidateConfigCache(SPConfigurationDatabaseDebuggingSettings.UseConfigCacheDuringUpgradeSPFarm);
				}
				if (spconfigurationDatabase.NeedsUpgrade)
				{
					if (!spconfigurationDatabase.CanUpgrade)
					{
						throw new SPUpgradeException(spconfigurationDatabase.UpgradeDeniedMessage);
					}
					spconfigurationDatabase.Upgrade(false);
					spconfigurationDatabase.Update();
				}
				else
				{
					spconfigurationDatabase.ResolveObjectAndClassVersions(spupgradeSession.Log);
				}
				if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
				{
					if (SPConfigurationDatabaseDebuggingSettings.UseConfigCacheDuringUpgradeSPFarm)
					{
						spconfigurationDatabase.SetCacheState(true);
						spconfigurationDatabase.FullRefreshCacheWithCheckExistingEntries();
					}
					else
					{
						spconfigurationDatabase.InvalidateConfigCache(true);
						spconfigurationDatabase.RefreshAllConfigCache();
					}
				}
				else
				{
					spconfigurationDatabase.SetCacheState(true);
				}
				SPFarm spfarm = null;
				if (SPFarm.Joined)
				{
					this.Log.DebugTag(2454415U, "This local server is joined to a farm.");
					spfarm = SPFarm.Local;
				}
				else
				{
					this.Log.DebugTag(2454416U, "This local server is not joined to a farm.");
					this.Log.DebugTag(2454417U, string.Format(CultureInfo.InvariantCulture, "Attempting to open farm at {0}.", new object[] { this.ConnectionString }));
					SPFarm spfarm2 = SPFarm.Open(this.ConnectionString, null);
					SPTimerService timerService = spfarm2.TimerService;
					if (IdentityType.SpecificUser == timerService.ProcessIdentity.CurrentIdentityType && !spfarm2.ExistingPassphraseKeyIsValid)
					{
						SecureString secureString = timerService.ProcessIdentity.V3SecurePassword();
						spfarm = SPFarm.Open(this.ConnectionString, secureString);
					}
					else
					{
						spfarm = spfarm2;
					}
				}
				if (null == spfarm)
				{
					throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "No farm found.", new object[0]));
				}
				this.m_farm = spfarm;
				SPManager.CreateGlobalUpgradeSettingsObject(spfarm);
				if (SPGlobal.IsSPO)
				{
					this.Log.DebugTag(18481410U, string.Format(CultureInfo.InvariantCulture, "Skipping Upgrade of administration content databases in SPO.", new object[0]));
				}
				else
				{
					SPAdministrationWebApplication instanceLocalToFarm = SPAdministrationWebApplication.GetInstanceLocalToFarm(spfarm);
					if (instanceLocalToFarm != null)
					{
						foreach (SPContentDatabase spcontentDatabase in instanceLocalToFarm.ContentDatabases)
						{
							this.Log.DebugTag(2454418U, string.Format(CultureInfo.InvariantCulture, "Attempt to upgrade administration content database {0}", new object[] { spcontentDatabase }));
							if (spcontentDatabase.NeedsUpgrade)
							{
								spcontentDatabase.UpgradeContext[typeof(SPWebApplication)] = instanceLocalToFarm;
								spcontentDatabase.UpgradeContext["SkipDataIntegrityCheck"] = "true";
								spupgradeSession.Upgrade(spcontentDatabase, false);
								spcontentDatabase.UpgradeContext[typeof(SPWebApplication)] = null;
								spcontentDatabase.UpgradeContext["SkipDataIntegrityCheck"] = null;
							}
						}
					}
				}
				this.Log.DebugTag(2454419U, string.Format(CultureInfo.InvariantCulture, "calling Prejoined farm level actions.", new object[0]));
				SPPrejoinedFarm instance = SPPrejoinedFarm.GetInstance(spfarm);
				spupgradeSession.Upgrade(instance, false);
				if (!SPFarm.Joined)
				{
					this.Log.DebugTag(2454420U, string.Format(CultureInfo.InvariantCulture, "Joining {0}.", new object[] { spfarm }));
					spfarm.StartTimerOnJoin = false;
					spfarm.Join();
				}
				if (SPServer.RegistryServerId == Guid.Empty)
				{
					this.Log.DebugTag(2454421U, string.Format(CultureInfo.InvariantCulture, "Repairing the ServerId registry.", new object[0]));
					SPServer spserver = spfarm.Servers[Environment.MachineName];
					if (!(spserver != null))
					{
						throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Failed to find a SPServer object that matches the current server. Consider unjoin and rejoin this server.", new object[] { Environment.MachineName }));
					}
					SPServer.RegistryServerId = spserver.Id;
				}
				spfarm = (this.m_farm = SPFarm.Local);
				if (null == spfarm)
				{
					throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Failed to join {0}.", new object[] { spfarm }));
				}
				this.Log.DebugTag(2454422U, string.Format(CultureInfo.InvariantCulture, "Using local farm {0}.", new object[] { spfarm }));
				spupgradeSession.CommitToFarm(this, spfarm);
				spupgradeSession.InBootStrap = false;
				spupgradeSession.SetOverallProgressPercentage((double)spupgradeSession.m_percentageBootStrap);
			}
			catch (Exception ex)
			{
				this.Log.ErrorTag(2454423U, "SPManager.Initialize failed: {0}.", ex);
				spupgradeSession.FinishOnLocalThread();
				throw;
			}
		}

		// Token: 0x0601E105 RID: 123141 RVA: 0x00A636DC File Offset: 0x00A618DC
		internal void Invalidate()
		{
			this.m_dbConfig3 = null;
			this.Session.Invalidate();
		}

		// Token: 0x0601E106 RID: 123142 RVA: 0x00A636F0 File Offset: 0x00A618F0
		internal void Invalidate(object o)
		{
			this.Session.Invalidate(o);
		}

		// Token: 0x0601E107 RID: 123143 RVA: 0x00A63700 File Offset: 0x00A61900
		internal bool GetUpgradeTimerJobFailed()
		{
			int localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue<int>(SPUtilityInternal.VKEY_FPSEVerSecureGlobal, "ExclusiveUpgradeFailed", 0);
			return localMachineRegistryValue != 0;
		}

		// Token: 0x0601E108 RID: 123144 RVA: 0x00A63725 File Offset: 0x00A61925
		internal void SetUpgradeTimerJobFailed(bool b)
		{
			SPUtilityInternal.SetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVerSecureGlobal, "ExclusiveUpgradeFailed", b ? 1 : 0);
		}

		// Token: 0x0601E109 RID: 123145 RVA: 0x00A63742 File Offset: 0x00A61942
		internal static SPUpgradeJobDefinition GetUpgradeTimerJob(SPFarm farm)
		{
			if (farm == null)
			{
				return null;
			}
			return farm.GetObject("job-upgrade", farm.TimerService.Id, typeof(SPUpgradeJobDefinition)) as SPUpgradeJobDefinition;
		}

		// Token: 0x0601E10A RID: 123146 RVA: 0x00A63774 File Offset: 0x00A61974
		internal void CreateUpgradeTimerJobRegKey()
		{
			this.Log.DebugTag(2454424U, string.Format(CultureInfo.InvariantCulture, "Creating exclusive upgrade reg key", new object[0]));
			SPUpgradeJobDefinition timerJob = this.TimerJob;
			if (timerJob != null)
			{
				this.Log.DebugTag(2454425U, string.Format(CultureInfo.InvariantCulture, "Deleting existing upgrade timer job because an exclusive job is about to be created.", new object[0]));
				timerJob.Delete();
			}
			SPUtilityInternal.SetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVerSecureGlobal, "ExclusiveUpgradeMode", (int)this.Mode);
			SPUtilityInternal.SetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVerSecureGlobal, "ExclusiveUpgradeSessionId", this.Session.Id.ToString());
			SPUtilityInternal.SetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVerSecureGlobal, "ExclusiveUpgradeSkipSiteUpgrade", Convert.ToInt32(this.SkipSiteUpgrade));
			this.SetUpgradeTimerJobFailed(false);
		}

		// Token: 0x0601E10B RID: 123147 RVA: 0x00A6384C File Offset: 0x00A61A4C
		internal void ClearUpgradeSetupTypeRegkey()
		{
			string text = "SetupType";
			this.Log.DebugTag(2454426U, string.Format(CultureInfo.InvariantCulture, "Change setup type regkey from INPLACE_V2V_UPGRADE or INPLACE_B2B_UPGRADE or SKU2SKU_UPGRADE to CLEAN_INSTALL", new object[0]));
			string localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue<string>(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", text, null);
			if (string.Compare(localMachineRegistryValue, "V2V_INPLACE_UPGRADE", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(localMachineRegistryValue, "SKU2SKU_UPGRADE", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(localMachineRegistryValue, "B2B_UPGRADE", StringComparison.OrdinalIgnoreCase) == 0)
			{
				SPUtilityInternal.SetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "SetupType", "CLEAN_INSTALL");
			}
		}

		// Token: 0x0601E10C RID: 123148 RVA: 0x00A638E4 File Offset: 0x00A61AE4
		internal void RemoveUpgradeTimerJobRegKey(bool deleteJob)
		{
			this.Log.DebugTag(2454427U, string.Format(CultureInfo.InvariantCulture, "Removing exclusive upgrade regkey by setting the mode to none", new object[0]));
			SPUtilityInternal.SetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVerSecureGlobal, "ExclusiveUpgradeMode", int.MaxValue);
			try
			{
				SPUpgradeJobDefinition timerJob = this.TimerJob;
				if (deleteJob && timerJob != null && timerJob.Server != null && timerJob.Server == SPServer.Local)
				{
					this.Log.DebugTag(2454428U, string.Format(CultureInfo.InvariantCulture, "Deleting existing upgrade timer job because the timer job reg key is being deleted also.", new object[0]));
					timerJob.Delete();
				}
			}
			catch (SqlException ex)
			{
				this.Log.DebugTag(2454429U, string.Format(CultureInfo.InvariantCulture, "Failed to delete upgrade timer job. {0}", new object[] { ex.Message }));
			}
		}

		// Token: 0x0601E10D RID: 123149 RVA: 0x00A639D4 File Offset: 0x00A61BD4
		internal static SPUpgradeJobDefinition ReadUpgradeTimerJobRegKey(SPFarm farm)
		{
			SPUpgradeJobDefinition spupgradeJobDefinition = null;
			Mode upgradeTimerJobMode = SPManager.GetUpgradeTimerJobMode();
			if (upgradeTimerJobMode != Mode.None)
			{
				spupgradeJobDefinition = SPUpgradeJobDefinition.Create();
				spupgradeJobDefinition.Mode = upgradeTimerJobMode;
				spupgradeJobDefinition.Object = farm;
				spupgradeJobDefinition.SessionId = SPManager.GetUpgradeTimerSessionId();
				spupgradeJobDefinition.SkipSiteUpgrade = SPManager.GetUpgradeSkipSiteUpgrade();
			}
			return spupgradeJobDefinition;
		}

		// Token: 0x0601E10E RID: 123150 RVA: 0x00A63A1C File Offset: 0x00A61C1C
		internal static bool GetUpgradeSkipSiteUpgrade()
		{
			int localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue<int>(SPUtilityInternal.VKEY_FPSEVerSecureGlobal, "ExclusiveUpgradeSkipSiteUpgrade", 0);
			return Convert.ToBoolean(localMachineRegistryValue);
		}

		// Token: 0x0601E10F RID: 123151 RVA: 0x00A63A40 File Offset: 0x00A61C40
		internal static Guid GetUpgradeTimerSessionId()
		{
			string localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue<string>(SPUtilityInternal.VKEY_FPSEVerSecureGlobal, "ExclusiveUpgradeSessionId", Guid.Empty.ToString());
			return new Guid(localMachineRegistryValue);
		}

		// Token: 0x0601E110 RID: 123152 RVA: 0x00A63A76 File Offset: 0x00A61C76
		internal static Mode GetUpgradeTimerJobMode()
		{
			return (Mode)SPUtilityInternal.GetLocalMachineRegistryValue<int>(SPUtilityInternal.VKEY_FPSEVerSecureGlobal, "ExclusiveUpgradeMode", int.MaxValue);
		}

		// Token: 0x0601E111 RID: 123153 RVA: 0x00A63A8C File Offset: 0x00A61C8C
		public void PerformConfigDatabaseUpgrade(string databaseServer, string configDatabaseName)
		{
			using (SPConfigurationDatabase spconfigurationDatabase = new SPConfigurationDatabase())
			{
				SPSqlConnectionString spsqlConnectionString = new SPSqlConnectionString(databaseServer, configDatabaseName);
				spconfigurationDatabase.UpgradeContext["ConfigurationDatabase"] = spsqlConnectionString.ToString();
				spconfigurationDatabase.UpgradeContext["DatabaseSchemaOnly"] = "DatabaseSchemaOnly";
				spconfigurationDatabase.NeedsUpgrade = true;
				this.RunUpgradeSession(spconfigurationDatabase, false);
			}
		}

		// Token: 0x0601E112 RID: 123154 RVA: 0x00A63B00 File Offset: 0x00A61D00
		internal static string SerializeUpgradeWorkItem(string fullyQualifiedClassName, string data)
		{
			if (string.IsNullOrEmpty(fullyQualifiedClassName))
			{
				throw SPUtility.GetStandardArgumentNullException("fullyQualifiedClassName");
			}
			return string.Format(CultureInfo.InvariantCulture, "<UpgradeWorkItem Class=\"{0}\">{1}</UpgradeWorkItem>", new object[] { fullyQualifiedClassName, data });
		}

		// Token: 0x0601E113 RID: 123155 RVA: 0x00A63B40 File Offset: 0x00A61D40
		internal static void ParseUpgradeWorkItem(string workItemData, out string fullyQualifiedClassName, out string data)
		{
			using (StringReader stringReader = new StringReader(workItemData))
			{
				using (XmlTextReader xmlTextReader = new XmlTextReader(stringReader))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					if (xmlTextReader.Read())
					{
						fullyQualifiedClassName = xmlTextReader.GetAttribute("Class");
						data = xmlTextReader.ReadInnerXml();
						return;
					}
				}
			}
			throw SPUtility.GetStandardArgumentException("workItemData");
		}

		// Token: 0x0601E114 RID: 123156 RVA: 0x00A63BC0 File Offset: 0x00A61DC0
		public static Guid AddUpgradeWorkItem(SPWeb web, string fullyQualifiedClassName, string data)
		{
			if (web == null)
			{
				throw SPUtility.GetStandardArgumentNullException("web");
			}
			return web.Site.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow, SPUpgradeWorkItemJobDefinition.UpgradeWorkItemType, web.ID, web.Site.ID, 1, false, Guid.Empty, Guid.Empty, web.CurrentUser.ID, null, SPManager.SerializeUpgradeWorkItem(fullyQualifiedClassName, data), Guid.Empty);
		}

		// Token: 0x0601E115 RID: 123157 RVA: 0x00A63C2C File Offset: 0x00A61E2C
		internal bool ShouldObjectBeExcluded(object o)
		{
			if (this.SkipWebApplication)
			{
				SPWebApplication spwebApplication = o as SPWebApplication;
				if (spwebApplication != null)
				{
					this.Log.InfoTag(7382104U, "Skip WebApplication {0}.", new object[] { spwebApplication.Name });
					return true;
				}
			}
			if (this.SkipDatabase)
			{
				SPDatabase spdatabase = o as SPDatabase;
				if (spdatabase != null)
				{
					this.Log.InfoTag(6821509U, "Skip database {0}.", new object[] { spdatabase.Name });
					return true;
				}
			}
			if (this.SkipWebService)
			{
				SPWebService spwebService = o as SPWebService;
				if (spwebService != null)
				{
					this.Log.InfoTag(8439618U, "Skip SPWebService {0}.", new object[] { spwebService.Name });
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601E116 RID: 123158 RVA: 0x00A63D00 File Offset: 0x00A61F00
		internal bool ShouldSkipSiteUpgrade(object o)
		{
			if (this.SkipSiteUpgrade)
			{
				SPContentDatabase spcontentDatabase = o as SPContentDatabase;
				if (spcontentDatabase != null)
				{
					this.Log.InfoTag(7382105U, "Skipping Site Upgrade for {0}.", new object[] { spcontentDatabase.Name });
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601E117 RID: 123159 RVA: 0x00A63D50 File Offset: 0x00A61F50
		internal bool SkipGrowingContentDatabaseBranch(object o)
		{
			if (this.SkipGrowingContentDBBranch)
			{
				SPContentDatabase spcontentDatabase = o as SPContentDatabase;
				if (spcontentDatabase != null)
				{
					this.Log.InfoTag(7627680U, "Skipping SPSite and SPWeb children of {0}.", new object[] { spcontentDatabase.Name });
					return true;
				}
			}
			return false;
		}

		// Token: 0x040191A3 RID: 102819
		private object m_context;

		// Token: 0x040191A4 RID: 102820
		private string m_dsnConfig;

		// Token: 0x040191A5 RID: 102821
		private string m_dsnConfig3;

		// Token: 0x040191A6 RID: 102822
		private SPUpgradeSession m_globalSession;

		// Token: 0x040191A7 RID: 102823
		private Mode m_mode = Mode.None;

		// Token: 0x040191A8 RID: 102824
		private SPConfigurationDatabase3 m_dbConfig3;

		// Token: 0x040191A9 RID: 102825
		private SPFarm m_farm;

		// Token: 0x040191AA RID: 102826
		private SPXmlFeatureUpgradeConfiguration m_featureUpgradeConfiguration;

		// Token: 0x040191AB RID: 102827
		private static object s_dictatorPre;

		// Token: 0x040191AC RID: 102828
		private bool m_skipDatabase;

		// Token: 0x040191AD RID: 102829
		private bool m_skipWebApplication;

		// Token: 0x040191AE RID: 102830
		private bool m_skipSiteUpgrade;

		// Token: 0x040191AF RID: 102831
		private bool m_skipGrowingContentDBBranch;

		// Token: 0x040191B0 RID: 102832
		private bool m_skipWebService;
	}
}
