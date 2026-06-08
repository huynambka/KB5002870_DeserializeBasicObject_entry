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

namespace Microsoft.SharePoint.Upgrade;

[Guid("49CD1407-C4CD-44a0-8E45-3E355107F9C9")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPManager
{
	private object m_context;

	private string m_dsnConfig;

	private string m_dsnConfig3;

	private SPUpgradeSession m_globalSession;

	private Mode m_mode = Mode.None;

	private SPConfigurationDatabase3 m_dbConfig3;

	private SPFarm m_farm;

	private SPXmlFeatureUpgradeConfiguration m_featureUpgradeConfiguration;

	private static object s_dictatorPre;

	private bool m_skipDatabase;

	private bool m_skipWebApplication;

	private bool m_skipSiteUpgrade;

	private bool m_skipGrowingContentDBBranch;

	private bool m_skipWebService;

	public static SPManager Instance
	{
		get
		{
			if (s_dictatorPre == null)
			{
				SPManager value = new SPManager();
				Interlocked.CompareExchange(ref s_dictatorPre, value, null);
			}
			return (SPManager)s_dictatorPre;
		}
	}

	internal SPUpgradeSettings GlobalUpgradeSettings
	{
		get
		{
			SPUpgradeSettings result = null;
			SPFarm farm = Farm;
			if (farm != null)
			{
				result = farm.GetObject(string.Empty, farm.Id, typeof(SPUpgradeSettings)) as SPUpgradeSettings;
			}
			return result;
		}
	}

	public Mode Mode
	{
		get
		{
			return m_mode;
		}
		set
		{
			m_mode = value;
		}
	}

	public SPUpgradeContext UpgradeContext
	{
		get
		{
			if (m_context == null)
			{
				SPUpgradeContext value = new SPUpgradeContext();
				Interlocked.CompareExchange(ref m_context, value, null);
			}
			return (SPUpgradeContext)m_context;
		}
	}

	[Obsolete("Use SPUpgradeSession.LogFilePath and SPUpgradeSession.ErrorFilePath instead.")]
	public string LogFilePath
	{
		get
		{
			return Session.LogFilePath;
		}
		set
		{
			Session.LogFilePath = value;
		}
	}

	[Obsolete("Upgrade uses session based logs in this release. Upgrade session logs cannot be disabled.")]
	public bool LoggingEnabled { get; set; }

	public SPUpgradeSession Session
	{
		get
		{
			SPUpgradeSession threadLocalInstance = SPUpgradeSession.ThreadLocalInstance;
			if (threadLocalInstance != null)
			{
				return threadLocalInstance;
			}
			if (m_globalSession == null)
			{
				m_globalSession = new SPUpgradeSession(this, Guid.NewGuid(), hasServerLock: false, globalSession: true);
			}
			return m_globalSession;
		}
	}

	public string LocalV3FarmAccountName => ConfigurationDatabase3.GetLocalFarmAccountName();

	internal static Version ConfigurationDatabaseUpgradeFromBuildVersion
	{
		get
		{
			Version result = null;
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
				result = SPDatabaseSequence.GetVersion(null, SPConstant.BuildVersionId, null, sqlSession, null);
			}
			return result;
		}
	}

	internal SPXmlFeatureUpgradeConfiguration FeatureUpgradeConfiguration
	{
		get
		{
			if (m_featureUpgradeConfiguration == null)
			{
				SPXmlFeatureUpgradeConfiguration value = new SPXmlFeatureUpgradeConfiguration(Log);
				Interlocked.CompareExchange(ref m_featureUpgradeConfiguration, value, null);
			}
			return m_featureUpgradeConfiguration;
		}
	}

	internal bool SkipDatabase
	{
		get
		{
			return m_skipDatabase;
		}
		set
		{
			m_skipDatabase = value;
			if (!m_skipDatabase)
			{
				Instance.Invalidate();
			}
		}
	}

	internal bool SkipWebApplication
	{
		get
		{
			return m_skipWebApplication;
		}
		set
		{
			m_skipWebApplication = value;
			if (!m_skipWebApplication)
			{
				Instance.Invalidate();
			}
		}
	}

	internal bool SkipSiteUpgrade
	{
		get
		{
			return m_skipSiteUpgrade;
		}
		set
		{
			m_skipSiteUpgrade = value;
			if (!m_skipSiteUpgrade)
			{
				Instance.Invalidate();
			}
		}
	}

	internal bool SkipGrowingContentDBBranch
	{
		get
		{
			return m_skipGrowingContentDBBranch;
		}
		set
		{
			m_skipGrowingContentDBBranch = value;
			if (!m_skipGrowingContentDBBranch)
			{
				Instance.Invalidate();
			}
		}
	}

	internal bool SkipWebService
	{
		get
		{
			return m_skipWebService;
		}
		set
		{
			m_skipWebService = value;
			if (!m_skipWebService)
			{
				Instance.Invalidate();
			}
		}
	}

	public SqlConnectionStringBuilder ConnectionString
	{
		get
		{
			if (m_dsnConfig != null)
			{
				return new SqlConnectionStringBuilder(m_dsnConfig);
			}
			return null;
		}
	}

	internal SqlConnectionStringBuilder ConnectionString3
	{
		get
		{
			if (m_dsnConfig3 != null)
			{
				return new SqlConnectionStringBuilder(m_dsnConfig3);
			}
			return null;
		}
	}

	internal SPConfigurationDatabase3 ConfigurationDatabase3
	{
		get
		{
			if (m_dbConfig3 == null && ConnectionString3 != null)
			{
				m_dbConfig3 = new SPConfigurationDatabase3(ConnectionString3);
			}
			return m_dbConfig3;
		}
	}

	public static bool RevertAllDocumentCustomizationsOnUpgrade => Instance.GlobalUpgradeSettings.ReghostOnUpgrade;

	public static TimeSpan ActionTimeThresholdInCompatibleMode
	{
		get
		{
			int localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer, "UpgradeActionTimeThresholdInCompatibleMode", 10);
			return new TimeSpan(0, 0, localMachineRegistryValue);
		}
	}

	internal SPUpgradeJobDefinition TimerJob => GetUpgradeTimerJob(Farm);

	public SPFarm Farm
	{
		get
		{
			if (m_farm == null)
			{
				m_farm = SPFarm.Local;
			}
			return m_farm;
		}
	}

	public SPFarm Farm3
	{
		get
		{
			SPFarm result = null;
			SPConfigurationDatabase3 configurationDatabase = ConfigurationDatabase3;
			if (configurationDatabase != null)
			{
				result = configurationDatabase.Farm;
			}
			return result;
		}
	}

	public SPLog Log => SPLog.GetInstance(GetType().Name);

	internal static SPUpgradeSession ContinueSessionOnLocalThread(Guid id, bool consoleOutput)
	{
		return SPUpgradeSession.ContinueOnLocalThread(id, consoleOutput);
	}

	internal static void YieldSessionOnLocalThread()
	{
		SPUpgradeSession.YieldSessionOnLocalThread();
	}

	public void RunUpgradeSession(IUpgradable iup, bool bRecursive)
	{
		RunUpgradeSession(iup, iup, bRecursive ? SPUpgradeOperationFlags.Recursive : SPUpgradeOperationFlags.None);
	}

	internal void RunUpgradeSession(object lockObject, IUpgradable iup, SPUpgradeOperationFlags upgradeOperationFlags)
	{
		bool flag = (upgradeOperationFlags & SPUpgradeOperationFlags.Recursive) != 0;
		SPManager instance = Instance;
		SPPersistedObject sPPersistedObject = iup as SPPersistedObject;
		if (sPPersistedObject == null || lockObject == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Upgrade session can only handle objects of SPPersistedObject class."));
		}
		if (!instance.NeedsUpgrade(iup, flag))
		{
			return;
		}
		SPUpgradeSession sPUpgradeSession = null;
		try
		{
			sPUpgradeSession = instance.AcquireObjectUpgradeSession(lockObject, Mode.InPlace, upgradeOperationFlags);
			sPUpgradeSession.MainUpgradeStartsNow(farmInplaceUpgrade: false);
			if (sPUpgradeSession.DelegateManager != null)
			{
				sPUpgradeSession.DelegateManager.InvalidateIncludingUpgraderTypeCaches();
			}
			iup.Upgrade(flag);
			sPUpgradeSession.LogEnd();
		}
		catch (Exception ex)
		{
			if (!(ex is SPUpgradeException))
			{
				ULS.SendTraceTag(2458146u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Monitorable, "Unexpected exception thrown in upgrade session: {0}.", ex.ToString());
				Log.ErrorTag(2476054u, string.Format(CultureInfo.InvariantCulture, "Upgrade session failed due to unexpected exception: {0}.", new object[1] { ex.ToString() }));
			}
			throw;
		}
		finally
		{
			if (sPUpgradeSession != null)
			{
				sPUpgradeSession.FinishOnLocalThread();
			}
		}
	}

	internal void RunUpgradeSiteSession(SPSite site, SPUpgradeOperationFlags upgradeOperationFlags, bool sendEmail, bool checkConcurrentSiteUpgradeSession = true)
	{
		bool flag = SPFarm.Local.CurrentUserIsAdministrator();
		ArrayList list = null;
		try
		{
			list = SPSiteLockAndQuota.Disable(site.ContentDatabase.SqlSession, site.ID, Log);
			using SPMonitoredScope sPMonitoredScope = new SPMonitoredScope("Upgrading site collection " + site, 60000u, new SPSqlQueryCounter(), new SPSqlQueryTimer(), new SPRequestUsageCounter(), new SPServiceCallCounter());
			try
			{
				if (flag)
				{
					SPSecurity.RunAsUser(SPUserToken.SystemAccount, delegate
					{
						using SPSite site3 = new SPSite(site.ID);
						RunUpgradeSiteSessionCore(site, site3, upgradeOperationFlags, checkConcurrentSiteUpgradeSession);
					});
				}
				else
				{
					using SPSite site2 = new SPSite(site.ID);
					RunUpgradeSiteSessionCore(site, site2, upgradeOperationFlags, checkConcurrentSiteUpgradeSession);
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
				foreach (ISPScopedPerformanceMonitor monitor in sPMonitoredScope.Monitors)
				{
					Log.DebugTag(2454403u, string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2]
					{
						monitor.Name,
						monitor.Value.ToString()
					}));
				}
			}
		}
		finally
		{
			SPSiteLockAndQuota.Restore(site.ContentDatabase.SqlSession, list, Log);
			site.Invalidate();
		}
	}

	internal void RunUpgradeSiteSessionCore(object lockObject, SPSite site, SPUpgradeOperationFlags upgradeOperationFlags, bool checkConcurrentSiteUpgradeSession = true)
	{
		bool recursively = (upgradeOperationFlags & SPUpgradeOperationFlags.Recursive) != 0;
		SPManager instance = Instance;
		SPUpgradeSession threadLocalInstance = SPUpgradeSession.ThreadLocalInstance;
		if (threadLocalInstance != null)
		{
			SPUpgradeSiteSession sPUpgradeSiteSession = threadLocalInstance as SPUpgradeSiteSession;
			if (sPUpgradeSiteSession != null)
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Upgrade site session already exists for site [{0}], cannot mask it with another site session for site [{1}].", new object[2] { sPUpgradeSiteSession.RootObjectId, site }));
			}
			if ((threadLocalInstance.OperationFlags & SPUpgradeOperationFlags.V2VSiteUpgrade) != SPUpgradeOperationFlags.None)
			{
				upgradeOperationFlags |= SPUpgradeOperationFlags.V2VSiteUpgrade;
			}
			upgradeOperationFlags &= (SPUpgradeOperationFlags)(-3);
			SPUpgradeSession.ThreadLocalInstance = null;
		}
		SPUpgradeSiteSession sPUpgradeSiteSession2 = null;
		try
		{
			sPUpgradeSiteSession2 = (SPUpgradeSiteSession)instance.AcquireObjectUpgradeSession(lockObject, Mode.InPlace, upgradeOperationFlags, threadLocalInstance, checkConcurrentSiteUpgradeSession);
			sPUpgradeSiteSession2.MainUpgradeStartsNow(farmInplaceUpgrade: false);
			site.Upgrade(recursively);
			sPUpgradeSiteSession2.LogEnd();
		}
		catch (Exception exception)
		{
			Log.ErrorTag(2454404u, string.Format(CultureInfo.InvariantCulture, "RunUpgradeSiteSession [{0}] failed.", new object[1] { site }), exception);
			if (threadLocalInstance == null)
			{
				throw;
			}
		}
		finally
		{
			if (sPUpgradeSiteSession2 != null)
			{
				sPUpgradeSiteSession2.FinishOnLocalThread();
			}
			if (threadLocalInstance != null)
			{
				SPUpgradeSession.ThreadLocalInstance = threadLocalInstance;
			}
		}
	}

	[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
	public void RunMigrateSession(IMigratable root, bool bRecursive)
	{
	}

	internal static SPUpgradeSession FindActiveFarmUpgradeSession()
	{
		SPFarm local = SPFarm.Local;
		if (local != null)
		{
			SPPersistedTypeCollection<SPUpgradeSession> sPPersistedTypeCollection = new SPPersistedTypeCollection<SPUpgradeSession>(local);
			foreach (SPUpgradeSession item in sPPersistedTypeCollection)
			{
				if (item.RootObjectId == Guid.Empty && item.Status == SPObjectStatus.Online)
				{
					return item;
				}
			}
		}
		return null;
	}

	internal static SPUpgradeSession FindActiveSessionByObject(SPPersistedObject obj)
	{
		SPFarm local = SPFarm.Local;
		if (local != null)
		{
			SPPersistedTypeCollection<SPUpgradeSession> sPPersistedTypeCollection = new SPPersistedTypeCollection<SPUpgradeSession>(local);
			foreach (SPUpgradeSession item in sPPersistedTypeCollection)
			{
				if (item.RootObjectId == obj.Id && item.Status == SPObjectStatus.Online)
				{
					return item;
				}
			}
		}
		return null;
	}

	internal static string GetSessionLogFile(Guid id)
	{
		SPFarm local = SPFarm.Local;
		if (local != null)
		{
			SPUpgradeSession sPUpgradeSession = (SPUpgradeSession)local.GetObject(id);
			if (sPUpgradeSession != null)
			{
				return sPUpgradeSession.LogFilePath;
			}
		}
		throw new ArgumentException();
	}

	[Obsolete("SharePoint no longer uses windows internal database")]
	public static void SetupConfigDBToWyukonBootStrapMode(bool useWYukon, bool b2bUpgrade)
	{
	}

	private static bool IsWYukonConnectionString(string s)
	{
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(s);
		if (SPUtilityInternal.StsCompareStrings(sqlConnectionStringBuilder.DataSource, "np:\\\\.\\pipe\\MSSQL$Microsoft##SSEE\\sql\\query"))
		{
			return true;
		}
		SPSqlConnectionString.SplitServerAndInstance(sqlConnectionStringBuilder.DataSource, out var server, out var instance);
		server = server.Trim('"');
		instance = instance.Trim('"');
		if (!SPUtilityInternal.StsCompareStrings(instance, "Microsoft##SSEE"))
		{
			return false;
		}
		return true;
	}

	internal static SqlSession GetUpgradeLockSqlSession()
	{
		string empty = string.Empty;
		empty = ((!string.IsNullOrEmpty(SPConfigurationDatabase.RegistryConnectionString)) ? SPConfigurationDatabase.RegistryConnectionString : SPFarm.Local.ConfigurationDatabase.ConnectionString.ToString());
		string registryConnectionString = SPConfigurationDatabase3.RegistryConnectionString;
		if (registryConnectionString != null && !IsWYukonConnectionString(registryConnectionString))
		{
			return SqlSession.GetSession(registryConnectionString);
		}
		if (empty != null && !IsWYukonConnectionString(empty))
		{
			return SqlSession.GetSession(empty);
		}
		return null;
	}

	internal SPUpgradeSession AcquireObjectUpgradeSession(object obj, Mode mode, SPUpgradeOperationFlags upgradeOperationFlags)
	{
		return AcquireObjectUpgradeSession(obj, mode, upgradeOperationFlags, null);
	}

	internal SPUpgradeSession AcquireObjectUpgradeSession(object obj, Mode mode, SPUpgradeOperationFlags upgradeOperationFlags, SPUpgradeSession rootSession, bool checkConcurrentSiteUpgradeSession = true)
	{
		Guid lockid = Guid.NewGuid();
		string server = Environment.MachineName;
		string commandline = string.Empty;
		SPUpgradeSession sPUpgradeSession = null;
		bool force = (upgradeOperationFlags & SPUpgradeOperationFlags.ForceOverride) != 0;
		SqlSession upgradeLockSqlSession = GetUpgradeLockSqlSession();
		SPContentDatabase sPContentDatabase = obj as SPContentDatabase;
		SPSite sPSite = obj as SPSite;
		SPPersistedObject sPPersistedObject = obj as SPPersistedObject;
		string text;
		if (sPContentDatabase != null)
		{
			text = SqlSession.GetConnectionStringForLogging(sPContentDatabase.DatabaseConnectionString);
		}
		else if (sPSite != null)
		{
			text = sPSite.ID.ToString();
		}
		else
		{
			if (!(sPPersistedObject != null))
			{
				throw new SPUpgradeException("Could not get an ID on object that was not an SPSite or SPPersistedObject");
			}
			text = sPPersistedObject.Id.ToString();
		}
		SPLock.CleanupStaleSession();
		if ((sPSite != null && !SPUpgradeSiteSession.AcquireSiteUpgradeLock(sPSite, lockid, checkConcurrentSiteUpgradeSession)) || (sPSite == null && !SPLock.Acquire(upgradeLockSqlSession, SPLockType.Upgrade, text, ref lockid, ref server, ref commandline, force)))
		{
			throw new SPUpgradeLockException(string.Format(CultureInfo.InvariantCulture, "Failed to acquire a session to upgrade this object (name = {0}). The same object is being upgraded on server ={1}, and command line = {2}", new object[3] { text, server, commandline }));
		}
		try
		{
			sPUpgradeSession = SPUpgradeSession.StartOnLocalThread(SPFarm.Local, this, lockid, obj, hasServerLock: false, globalSession: false, mode, upgradeOperationFlags, rootSession);
			if (sPUpgradeSession != null)
			{
				sPUpgradeSession.Update();
			}
			SPLock.EnsureSessionMaintenanceThread();
		}
		catch (Exception ex)
		{
			if (sPUpgradeSession != null)
			{
				sPUpgradeSession.Log.ErrorTag(2454405u, ex.ToString());
				sPUpgradeSession.FinishOnLocalThread();
			}
		}
		return sPUpgradeSession;
	}

	internal static Guid AcquireFarmUpgradeLock(bool bForce, bool singleClickInstall)
	{
		Guid lockid = Guid.Empty;
		string machineName = Environment.MachineName;
		string commandline = string.Empty;
		SqlSession upgradeLockSqlSession = GetUpgradeLockSqlSession();
		if (upgradeLockSqlSession == null)
		{
			if (singleClickInstall)
			{
				return Guid.NewGuid();
			}
			throw new SPUpgradeLockException(string.Format(CultureInfo.InvariantCulture, "Invalid sql session for obtaining an upgrade lock. Possible cause of this is incorrect use of the -b2b or -v2v parameter in psconfig command."));
		}
		while (true)
		{
			SPLock.CleanupStaleSession();
			machineName = Environment.MachineName;
			if (SPLock.Acquire(upgradeLockSqlSession, SPLockType.Upgrade, string.Empty, ref lockid, ref machineName, ref commandline, bForce))
			{
				break;
			}
			string @string = string.Format(CultureInfo.InvariantCulture, "Failed to acquire the lock to upgrade this farm. SharePoint is being upgraded by a different server [{0}]. SharePoint will try again automatically after one minute.", new object[1] { machineName });
			ULSEvent.eventWSSFarmUpgradeLockAcquireFailed.Send(@string);
			Thread.Sleep(60000);
		}
		SPLock.EnsureSessionMaintenanceThread();
		return lockid;
	}

	internal static void ReleaseFarmUpgradeLock(bool singleClickInstall)
	{
		try
		{
			if (!singleClickInstall)
			{
				SPLock.Release(GetUpgradeLockSqlSession(), SPLockType.Upgrade, Environment.MachineName, string.Empty);
			}
		}
		catch (Exception ex)
		{
			ULSEvent.eventWSSFarmUpgradeLockReleaseFailed.Send(string.Format(CultureInfo.InvariantCulture, "Exception happened when releasing the lock to upgrade this farm : {0}. Run psconfig.exe -cmd upgrade with the -force option to release the lock and continue the upgrade.", new object[1] { ex }));
		}
	}

	internal static void ReleaseUpgradeLock(Guid lockid)
	{
		try
		{
			SPLock.Release(GetUpgradeLockSqlSession(), SPLockType.Upgrade, lockid);
		}
		catch (Exception ex)
		{
			string @string = string.Format(CultureInfo.InvariantCulture, "Failed to release the upgrade lock with id = {0}. Addtional info: {1}", new object[2] { lockid, ex });
			ULSEvent.eventWSSFarmUpgradeLockReleaseFailed.Send(@string);
			throw;
		}
	}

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
		}
		return false;
	}

	internal bool CanUpgrade(object o)
	{
		return Session.CanUpgrade(o);
	}

	internal TriState IsBackwardsCompatible(object o, bool bRecurse)
	{
		return Session.IsBackwardsCompatible(o, bRecurse);
	}

	internal void GetObjectSchemaVersions(object o, List<Type> lstSequence, List<Version> lstSchemaVersion, List<Version> lstTargetSchemaVersion)
	{
		Session.GetObjectSchemaVersions(o, lstSequence, lstSchemaVersion, lstTargetSchemaVersion);
	}

	internal bool NeedsUpgrade(object o, bool bRecurse)
	{
		return Session.NeedsUpgrade(o, bRecurse);
	}

	internal void NeedsUpgradeFalse(object o)
	{
		Session.NeedsUpgradeFalse(o);
	}

	internal void NeedsUpgradeFalsePreviousVersion(object o)
	{
		Session.NeedsUpgradeFalsePreviousVersion(o);
	}

	internal bool NeedsSiteUpgradePreviousVersion(SPSite site)
	{
		return Session.NeedsSiteUpgradePreviousVersion(site);
	}

	internal void Upgrade(object o, bool bRecurse)
	{
		Session.Upgrade(o, bRecurse);
	}

	public SPManager()
	{
		InitDsn(bRefresh: false);
	}

	private void InitDsn(bool bRefresh)
	{
		if (bRefresh)
		{
			m_dsnConfig = null;
			m_dsnConfig3 = null;
		}
		string text = null;
		if (m_dsnConfig == null && (text = SPConfigurationDatabase.RegistryConnectionString) != null)
		{
			m_dsnConfig = new SPSqlConnectionString(text).ToBuilder().ToString();
		}
		if (m_dsnConfig3 == null && (text = SPConfigurationDatabase3.RegistryConnectionString) != null)
		{
			m_dsnConfig3 = new SPSqlConnectionString(text).ToBuilder().ToString();
		}
	}

	internal static void CreateGlobalUpgradeSettingsObject(SPFarm farm)
	{
		SPUpgradeSettings sPUpgradeSettings = (SPUpgradeSettings)farm.GetObject(string.Empty, farm.Id, typeof(SPUpgradeSettings));
		if (sPUpgradeSettings == null)
		{
			sPUpgradeSettings = new SPUpgradeSettings(farm);
			sPUpgradeSettings.Update();
		}
	}

	internal void InplaceUpgradeAdministrationWebApplication()
	{
		try
		{
			SPWebServiceInstance localAdministration = SPWebServiceInstance.LocalAdministration;
			SPServer sPServer = ((localAdministration != null) ? localAdministration.Server : SPServer.Local);
			SPFarm farm = sPServer.Farm;
			farm.Upgrade(recursively: false);
			if (sPServer.NeedsUpgrade)
			{
				sPServer.Upgrade(recursively: false);
			}
			if (localAdministration != null)
			{
				Log.DebugTag(2454406u, string.Format(CultureInfo.InvariantCulture, "Ensure that the admin web services instance and its descendants are upgraded, so that central admin could be shown."));
				Session.Upgrade(localAdministration, bRecurse: true);
				Session.Invalidate();
			}
			Log.DebugTag(2454407u, "Scanning for new health rules.");
			SPHealthAnalyzer.ScanForRules();
			Session.SetOverallProgressPercentage((double)Session.m_percentageBootStrap + (double)Session.m_percentageCentralAdmin);
		}
		catch (Exception exception)
		{
			Log.ErrorTag(2454408u, "SPManager.InplaceUpgradeAdministrationWebApplication failed.", exception);
			Session.FinishOnLocalThread();
			throw;
		}
	}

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
		bool isAzure;
		return SqlServerMinimumVersion(new SqlSession(sqlConnectionStringBuilder.ToString()), out hasAccess, out hasAdminRights, out version, out edition64, out isAzure, out message);
	}

	internal static bool SqlServerMinimumVersion(SqlSession session, out bool hasAccess, out bool hasAdminRights, out Version version, out bool edition64, out bool isAzure, out string message)
	{
		version = new Version("0.0.0.0");
		message = null;
		edition64 = false;
		hasAccess = true;
		hasAdminRights = true;
		bool sqlexpress = false;
		isAzure = false;
		bool isAzureMI = false;
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(session.ConnectionString);
		try
		{
			SPDatabase.GetSqlVersion(session, out version, out edition64, out sqlexpress, out isAzure, out isAzureMI);
		}
		catch (SqlException)
		{
			hasAccess = false;
			message = SPResource.GetString("CannotConnectToDatabase", sqlConnectionStringBuilder.DataSource, sqlConnectionStringBuilder.InitialCatalog);
		}
		if (!hasAccess)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(sqlConnectionStringBuilder.UserID) && !string.IsNullOrEmpty(sqlConnectionStringBuilder.Password))
		{
			hasAdminRights = SPDatabase.IsCurrentUserSqlSecurityAdmin(session);
		}
		if ((isAzure && version < SPConstant.SqlAzureMinProductVersion) || (isAzureMI && version < SPConstant.SqlAzureMIMinProductVersion) || (!isAzure && !isAzureMI && version < SPConstant.SqlMinProductVersion))
		{
			message = SPResource.GetVersionedString15("InvalidDatabaseVersion", sqlConnectionStringBuilder.DataSource, version);
			return false;
		}
		return true;
	}

	private static void ReadUserNamePasswordFromPropertyXml(string xml, out string username, out string password)
	{
		string text = "<sFld type=\"String\" name=\"m_Password\">";
		string value = "</sFld>";
		string text2 = "<sFld type=\"String\" name=\"m_Username\">";
		string value2 = "</sFld>";
		string value3 = "<fld name=\"m_Password\" type=\"null\" />";
		string value4 = "<fld name=\"m_Username\" type=\"null\" />";
		username = null;
		password = null;
		if (xml.Contains(value4) || xml.Contains(value3))
		{
			return;
		}
		int num = xml.IndexOf(text2, StringComparison.OrdinalIgnoreCase);
		if (num != -1)
		{
			num += text2.Length;
			int num2 = xml.IndexOf(value2, num, StringComparison.OrdinalIgnoreCase);
			if (num2 != -1)
			{
				username = xml.Substring(num, num2 - num);
			}
		}
		if (username == null)
		{
			return;
		}
		num = xml.IndexOf(text, num, StringComparison.OrdinalIgnoreCase);
		if (num != -1)
		{
			num += text.Length;
			int num2 = xml.IndexOf(value, num, StringComparison.OrdinalIgnoreCase);
			if (num2 != -1)
			{
				password = xml.Substring(num, num2 - num);
			}
		}
	}

	internal static bool PreviousFarmTooBigForInplaceUpgrade(out string message)
	{
		string cmdText = "\r\n                SELECT \r\n                    Servers.Name AS Server,\r\n                    Instances.Name AS Instance,\r\n                    Databases.Name AS DatabaseName,\r\n                    Databases.Properties AS PropertyXml                    \r\n                FROM \r\n                    Objects AS Instances\r\n                JOIN\r\n                    Objects AS Servers ON Instances.ParentId = Servers.Id\r\n                JOIN\r\n                    Objects AS Databases ON Databases.ParentId = Instances.Id\r\n                WHERE\r\n                    Instances.Properties LIKE '<object type=\"Microsoft.SharePoint.Administration.SPDatabaseServiceInstance,%'\r\n                    AND Databases.Properties LIKE '<object type=\"Microsoft.SharePoint.Administration.SPContentDatabase,%'\r\n                ";
		bool result = false;
		string registryConnectionString = SPConfigurationDatabase3.RegistryConnectionString;
		double num = 0.0;
		message = string.Empty;
		if (registryConnectionString != null)
		{
			SqlSession wyukonSafeSqlSession = WyukonToSqlExpress.GetWyukonSafeSqlSession(new SqlConnectionStringBuilder(registryConnectionString));
			using SqlCommand command = new SqlCommand(cmdText);
			using (SqlDataReader sqlDataReader = wyukonSafeSqlSession.ExecuteReader(command))
			{
				while (sqlDataReader.Read())
				{
					try
					{
						string text = sqlDataReader.GetString(1);
						string text2 = sqlDataReader.GetString(0);
						string initialCatalog = sqlDataReader.GetString(2);
						string xml = sqlDataReader.GetString(3);
						ReadUserNamePasswordFromPropertyXml(xml, out var username, out var password);
						SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder();
						sqlConnectionStringBuilder.InitialCatalog = initialCatalog;
						sqlConnectionStringBuilder.DataSource = ((!string.IsNullOrEmpty(text)) ? (text2 + "\\" + text) : text2);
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
						SqlSession wyukonSafeSqlSession2 = WyukonToSqlExpress.GetWyukonSafeSqlSession(sqlConnectionStringBuilder);
						SPDatabase.GetDatabaseSpaceInMB(wyukonSafeSqlSession2, sqlConnectionStringBuilder, out var dbSize, out var _);
						ULS.SendTraceTag(1702441334u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Found content database [{0}] from previous version sharepoint farm. Size = {1:F2} MB", new object[2]
						{
							SqlSession.GetConnectionStringForLogging(sqlConnectionStringBuilder.ConnectionString),
							dbSize
						}));
						num += dbSize;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1702441335u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "An error occured while checking the space used by the previous version of SharePoint farm.  Exception detail: {0}", new object[1] { ex }));
					}
				}
			}
			num /= 1024.0;
			if (num > 100.0)
			{
				message = SPResource.GetString("PreviousFarmTooBigForInplaceUpgrade", num, 100);
				result = true;
			}
		}
		return result;
	}

	private static void PopulateSqlValidationDicts(Dictionary<string, string> dictSqlServerNoAcess, Dictionary<string, string> dictSqlServerOldVersion, Dictionary<string, string> dictSqlServerNon64, string serverInstance, bool hasAccess, bool hasAdminRights, bool hasMinimumVersion, bool edition64, string message)
	{
		if (!hasAccess)
		{
			dictSqlServerNoAcess[serverInstance] = null;
		}
		else if (!hasMinimumVersion)
		{
			if (!edition64)
			{
				dictSqlServerNon64[serverInstance] = null;
			}
			else
			{
				dictSqlServerOldVersion[serverInstance] = message;
			}
		}
	}

	internal static void ValidateSqlServerVersions(out Dictionary<string, string> dictSqlServerNoAcess, out Dictionary<string, string> dictSqlServerOldVersion, out Dictionary<string, string> dictSqlServerNon64)
	{
		string cmdText = "\r\n                SELECT \r\n                    Servers.Name AS Server,\r\n                    Instances.Name AS Instance,\r\n                    Databases.Name AS DatabaseName,\r\n                    Databases.Properties AS PropertyXml                    \r\n                FROM \r\n                    Objects AS Instances\r\n                JOIN\r\n                    Objects AS Servers ON Instances.ParentId = Servers.Id\r\n                JOIN\r\n                    Objects AS Databases ON Databases.ParentId = Instances.Id\r\n                WHERE\r\n                    Instances.Properties LIKE '<object type=\"Microsoft.SharePoint.Administration.SPDatabaseServiceInstance,%'\r\n                ";
		string registryConnectionString = SPConfigurationDatabase3.RegistryConnectionString;
		if (registryConnectionString == null)
		{
			registryConnectionString = SPConfigurationDatabase.RegistryConnectionString;
		}
		List<string> list = new List<string>();
		dictSqlServerOldVersion = new Dictionary<string, string>();
		dictSqlServerNon64 = new Dictionary<string, string>();
		dictSqlServerNoAcess = new Dictionary<string, string>();
		if (registryConnectionString == null)
		{
			return;
		}
		bool hasAccess;
		bool hasAdminRights;
		Version version;
		bool edition;
		string message;
		string serverInstance;
		bool hasMinimumVersion;
		if (IsWYukonConnectionString(registryConnectionString))
		{
			serverInstance = Environment.MachineName + "\\SharePoint";
			hasMinimumVersion = SqlServerMinimumVersion(Environment.MachineName, "SharePoint", "master", null, null, out hasAccess, out hasAdminRights, out version, out edition, out message);
			PopulateSqlValidationDicts(dictSqlServerNoAcess, dictSqlServerOldVersion, dictSqlServerNon64, serverInstance, hasAccess, hasAdminRights, hasMinimumVersion, edition, message);
			return;
		}
		SqlSession session = SqlSession.GetSession(registryConnectionString);
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(registryConnectionString);
		serverInstance = sqlConnectionStringBuilder.DataSource;
		hasMinimumVersion = SqlServerMinimumVersion(session, out hasAccess, out hasAdminRights, out version, out edition, out var _, out message);
		PopulateSqlValidationDicts(dictSqlServerNoAcess, dictSqlServerOldVersion, dictSqlServerNon64, serverInstance, hasAccess, hasAdminRights, hasMinimumVersion, edition, message);
		if (!hasAccess)
		{
			return;
		}
		using SqlCommand command = new SqlCommand(cmdText);
		using SqlDataReader sqlDataReader = session.ExecuteReader(command);
		while (sqlDataReader.Read())
		{
			string text = sqlDataReader.GetString(1);
			string text2 = sqlDataReader.GetString(0);
			string name = sqlDataReader.GetString(2);
			string xml = sqlDataReader.GetString(3);
			serverInstance = text2;
			if (!string.IsNullOrEmpty(text))
			{
				serverInstance = serverInstance + "\\" + text;
			}
			if (!list.Contains(serverInstance))
			{
				ReadUserNamePasswordFromPropertyXml(xml, out var username, out var password);
				hasMinimumVersion = SqlServerMinimumVersion(text2, text, name, username, password, out hasAccess, out hasAdminRights, out version, out edition, out message);
				PopulateSqlValidationDicts(dictSqlServerNoAcess, dictSqlServerOldVersion, dictSqlServerNon64, serverInstance, hasAccess, hasAdminRights, hasMinimumVersion, edition, message);
				list.Add(serverInstance);
			}
		}
	}

	internal static Dictionary<int, string> ValidateLanguagePacks()
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		CultureInfo cultureInfo = SPAdministrationServiceUtilities.ServerCultureFromVersion(12, useFallback: false);
		CultureInfo serverCulture = SPAdministrationServiceUtilities.ServerCulture;
		if (cultureInfo != null)
		{
			List<int> list = SPAdministrationServiceUtilities.LanguagePackInstalled(12);
			List<int> list2 = SPAdministrationServiceUtilities.LanguagePackInstalled(16);
			int lCID = cultureInfo.LCID;
			int lCID2 = serverCulture.LCID;
			if (lCID != lCID2 && !list2.Contains(lCID))
			{
				dictionary[lCID] = cultureInfo.ToString();
			}
			foreach (int item in list)
			{
				if (item != lCID2 && !list2.Contains(item))
				{
					dictionary[item] = new CultureInfo(item).DisplayName;
				}
			}
		}
		return dictionary;
	}

	internal static Dictionary<Guid, string> ValidateProductUpgradeCoverage()
	{
		string text = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\14.0\\WSS\\InstalledProducts";
		string text2 = "Software\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS\\InstalledProducts";
		string name = "DisplayName";
		string name2 = "UpgradesFrom";
		Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
		Dictionary<Guid, string> dictionary2 = new Dictionary<Guid, string>();
		Dictionary<Guid, string> dictionary3 = new Dictionary<Guid, string>();
		using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text))
		{
			if (registryKey != null)
			{
				string[] subKeyNames = registryKey.GetSubKeyNames();
				string[] array = subKeyNames;
				foreach (string text3 in array)
				{
					Guid guid = new Guid(text3);
					try
					{
						using RegistryKey registryKey2 = registryKey.OpenSubKey(text3);
						using RegistryKey registryKey3 = registryKey2.OpenSubKey(name);
						string text4 = (string)registryKey3.GetValue(null);
						if (!dictionary.ContainsKey(guid))
						{
							ULS.SendTraceTag(1701197411u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Found pervious version Product [{0}] (Id = [{1}])", new object[2] { text4, text3 }));
							dictionary[guid] = text4;
						}
						else
						{
							ULS.SendTraceTag(1701197412u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Duplicated pervious version Product registry [{0}] (Id = [{1}])", new object[2] { text4, text3 }));
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(1701197413u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Error processing previous version product [{0}] registry settings. Skipping this product. Error details: {1}", new object[2] { guid, ex }));
					}
				}
			}
			else
			{
				ULS.SendTraceTag(1701197414u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "No previous version installed products registry found at {0}.", new object[1] { text }));
			}
		}
		using (RegistryKey registryKey4 = Registry.LocalMachine.OpenSubKey(text2))
		{
			if (registryKey4 != null)
			{
				string[] subKeyNames2 = registryKey4.GetSubKeyNames();
				string[] array2 = subKeyNames2;
				foreach (string text5 in array2)
				{
					try
					{
						using RegistryKey registryKey5 = registryKey4.OpenSubKey(text5);
						string text6 = text5;
						using (RegistryKey registryKey6 = registryKey5.OpenSubKey(name))
						{
							if (registryKey6 != null)
							{
								text6 = (string)registryKey6.GetValue(null);
							}
						}
						ULS.SendTraceTag(1701197415u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Processing current version product [{0}] registry settings.", new object[1] { text6 }));
						using RegistryKey registryKey7 = registryKey5.OpenSubKey(name2);
						string[] valueNames = registryKey7.GetValueNames();
						string[] array3 = valueNames;
						foreach (string text7 in array3)
						{
							if (!string.IsNullOrEmpty(text7))
							{
								Guid key = new Guid(text7);
								string text8 = (string)registryKey7.GetValue(text7);
								ULS.SendTraceTag(1701197416u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Product [{0}] (Id = [{1}]) covers the previous version of [{2}] (Id = {3})", text6, text5, text8, text7));
								if (!dictionary2.ContainsKey(key))
								{
									dictionary2[key] = text8;
								}
							}
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(1701197417u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Error processing current version product [{0}] registry settings. Skipping this product. Error details: {1}", new object[2] { text5, ex2 }));
					}
				}
			}
			else
			{
				ULS.SendTraceTag(1701197418u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "No current version installed products registry found at {0}.", new object[1] { text2 }));
			}
		}
		foreach (KeyValuePair<Guid, string> item in dictionary)
		{
			if (!dictionary2.ContainsKey(item.Key))
			{
				dictionary3[item.Key] = item.Value;
			}
		}
		return dictionary3;
	}

	private void RemoveLastUpdatedProcessInformation(SqlConnectionStringBuilder scsbConfigurationDatabase)
	{
		string sqlstrCmd = "\r\n                DECLARE @startTag nvarchar(64)\r\n                DECLARE @endTag nvarchar(16)\r\n                DECLARE @startTagLength int\r\n                SET @startTag = '<sFld type=\"String\" name=\"m_LastUpdatedProcess\">'\r\n                SET @endTag = '</sFld>'\r\n                SET @startTagLength = LEN(@startTag)\r\n                \r\n                UPDATE Objects SET Properties = \r\n                SUBSTRING(Properties, 0, \r\n                    CHARINDEX(\r\n                        @startTag, \r\n                        Properties) + @startTagLength) \r\n                + SUBSTRING(\r\n                    Properties,\r\n                    CHARINDEX(\r\n                        @endTag, \r\n                        Properties, \r\n                        CHARINDEX(\r\n                            @startTag,\r\n                            Properties)),\r\n                    LEN(Properties) - \r\n                        (CHARINDEX(\r\n                            @endTag,\r\n                            Properties,\r\n                            CHARINDEX(\r\n                                @startTag,\r\n                                Properties))) + 1)\r\n                ";
		SqlSession session = SqlSession.GetSession(scsbConfigurationDatabase.ToString());
		Version version = SPDatabaseSequence.GetVersion(null, SPConstant.BuildVersionId, null, session, null);
		if (version < SPConstant.SharePoint14RCBuildVersion)
		{
			Log.InfoTag(2454409u, string.Format(CultureInfo.InvariantCulture, "Remove LastUpdated process information from {0}", new object[1] { scsbConfigurationDatabase }));
			using SqlCommand command = SPSqlCommandFactory.Make(sqlstrCmd);
			session.ExecuteNonQuery(command);
		}
	}

	private void UnifyPublicKeyTokenInPre15ConfigurationDatabase(SqlConnectionStringBuilder scsb)
	{
		string sqlstrCmd = "\r\n                ALTER TABLE [dbo].[Objects] ALTER COLUMN Properties nvarchar(max)\r\n                ";
		string sqlstrCmd2 = "\r\n                UPDATE Objects SET Properties = REPLACE(Properties, 'Version=12.0.0.0, Culture=neutral, PublicKeyToken=94de0004b6e3fcc5', 'Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c')\r\n                UPDATE Objects SET Properties = REPLACE(Properties, 'Version=14.0.0.0, Culture=neutral, PublicKeyToken=94de0004b6e3fcc5', 'Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c')\r\n                UPDATE Classes SET FullName = REPLACE(FullName, 'Version=12.0.0.0, Culture=neutral, PublicKeyToken=94de0004b6e3fcc5', 'Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c')\r\n                UPDATE Classes SET FullName = REPLACE(FullName, 'Version=14.0.0.0, Culture=neutral, PublicKeyToken=94de0004b6e3fcc5', 'Version=15.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c')                \r\n                ";
		string format = "\r\n                UPDATE \r\n                    Objects \r\n                SET \r\n                    Name = CASE \r\n                        WHEN Name = 'SPTimerV3' THEN '{0}'\r\n                        WHEN Name = 'SPAdmin' THEN '{1}'\r\n                        WHEN Name = 'SPWriter' THEN '{2}'\r\n                        ELSE Name End\r\n                ";
		SqlSession session = SqlSession.GetSession(scsb.ToString());
		Log.InfoTag(2454410u, string.Format(CultureInfo.InvariantCulture, "Unifying public key tokens in configuration database [{0}]", new object[1] { scsb }));
		using (SqlCommand command = SPSqlCommandFactory.Make(sqlstrCmd))
		{
			session.ExecuteNonQuery(command);
		}
		using (SqlCommand command2 = SPSqlCommandFactory.Make(sqlstrCmd2))
		{
			session.ExecuteNonQuery(command2);
		}
		string sqlstrCmd3 = string.Format(CultureInfo.InvariantCulture, format, new object[3]
		{
			SPConstants.TimerServiceName,
			SPConstants.AdminServiceName,
			SPConstants.VssWriterServiceName
		});
		using SqlCommand command3 = SPSqlCommandFactory.Make(sqlstrCmd3);
		session.ExecuteNonQuery(command3);
	}

	internal void BootStrap(Guid sessionId, SPUpgradeOperationFlags flags)
	{
		SPUpgradeSession sPUpgradeSession = (SPUpgradeSession.ThreadLocalInstance = new SPUpgradeSession(this, sessionId, hasServerLock: true, globalSession: false));
		sPUpgradeSession.EnsureLogFiles();
		sPUpgradeSession.OperationFlags = flags;
		sPUpgradeSession.InBootStrap = true;
		if (sPUpgradeSession.SingleClickInstall)
		{
			SqlSession upgradeLockSqlSession = GetUpgradeLockSqlSession();
			if (upgradeLockSqlSession == null)
			{
				sPUpgradeSession.NoAcquiredLock = true;
			}
			else
			{
				SPLock.EnsureSessionMaintenanceThread();
			}
		}
		sPUpgradeSession.LogStart();
		try
		{
			Log.InfoTag(2454411u, string.Format(CultureInfo.InvariantCulture, "Upgrade Boot Strap starts. Initialized in Mode: {0}, as MachineAdmin: {1}.", new object[2]
			{
				Mode,
				SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin()
			}));
			InitDsn(bRefresh: false);
			if (ConnectionString != null)
			{
				Log.DebugTag(2454412u, string.Format(CultureInfo.InvariantCulture, "Detected current version configuration database dsn: {0}.", new object[1] { SqlSession.GetConnectionStringForLogging(ConnectionString.ToString()) }));
			}
			if (ConnectionString == null)
			{
				string text = "No connection string to a WSS configuration database detected.";
				Log.ErrorTag(2454413u, text);
				throw new SPUpgradeException(text);
			}
			if ((flags & SPUpgradeOperationFlags.MajorVersionUpgrade) == 0 && ConnectionString != null)
			{
				RemoveLastUpdatedProcessInformation(ConnectionString);
			}
			if (SPConfigurationDatabaseDebuggingSettings.DeleteObjectCacheDuringUpgradeBootStrap)
			{
				SPConfigurationDatabase.InvalidateLocalConfigCache();
			}
			SPConfigurationDatabase sPConfigurationDatabase = SPConfigurationDatabase.Local;
			if (null == sPConfigurationDatabase)
			{
				sPConfigurationDatabase = new SPConfigurationDatabase();
				sPConfigurationDatabase.AutoResolveMissingTypes = true;
				sPConfigurationDatabase.Id = SPConfigurationDatabase3.RegistryId;
				sPConfigurationDatabase.NeedsUpgrade = true;
				sPConfigurationDatabase.Initialize(ConnectionString, enableCaching: false, checkCompatibility: false, bindRequestGuid: false);
				sPConfigurationDatabase.UpgradeContext["ConfigurationDatabase"] = ConnectionString.ToString();
			}
			SPFarm.ClearAdministratorsCache();
			if (SPConfigurationDatabaseDebuggingSettings.InvalidateConfigCacheDuringUpgradeBootStrap)
			{
				Log.DebugTag(2454414u, string.Format(CultureInfo.InvariantCulture, "Cleaning up local config cache"));
				sPConfigurationDatabase.InvalidateConfigCache(SPConfigurationDatabaseDebuggingSettings.UseConfigCacheDuringUpgradeSPFarm);
			}
			if (sPConfigurationDatabase.NeedsUpgrade)
			{
				if (!sPConfigurationDatabase.CanUpgrade)
				{
					throw new SPUpgradeException(sPConfigurationDatabase.UpgradeDeniedMessage);
				}
				sPConfigurationDatabase.Upgrade(recursively: false);
				sPConfigurationDatabase.Update();
			}
			else
			{
				sPConfigurationDatabase.ResolveObjectAndClassVersions(sPUpgradeSession.Log);
			}
			if (SPConfigurationDatabaseDebuggingSettings.UseDerivedCollectionCacheRefresh)
			{
				if (SPConfigurationDatabaseDebuggingSettings.UseConfigCacheDuringUpgradeSPFarm)
				{
					sPConfigurationDatabase.SetCacheState(enabled: true);
					sPConfigurationDatabase.FullRefreshCacheWithCheckExistingEntries();
				}
				else
				{
					sPConfigurationDatabase.InvalidateConfigCache(enableCaching: true);
					sPConfigurationDatabase.RefreshAllConfigCache();
				}
			}
			else
			{
				sPConfigurationDatabase.SetCacheState(enabled: true);
			}
			SPFarm sPFarm = null;
			if (SPFarm.Joined)
			{
				Log.DebugTag(2454415u, "This local server is joined to a farm.");
				sPFarm = SPFarm.Local;
			}
			else
			{
				Log.DebugTag(2454416u, "This local server is not joined to a farm.");
				Log.DebugTag(2454417u, string.Format(CultureInfo.InvariantCulture, "Attempting to open farm at {0}.", new object[1] { ConnectionString }));
				SPFarm sPFarm2 = SPFarm.Open(ConnectionString, null);
				SPTimerService timerService = sPFarm2.TimerService;
				if (IdentityType.SpecificUser == timerService.ProcessIdentity.CurrentIdentityType && !sPFarm2.ExistingPassphraseKeyIsValid)
				{
					SecureString passphrase = timerService.ProcessIdentity.V3SecurePassword();
					sPFarm = SPFarm.Open(ConnectionString, passphrase);
				}
				else
				{
					sPFarm = sPFarm2;
				}
			}
			if (null == sPFarm)
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "No farm found."));
			}
			m_farm = sPFarm;
			CreateGlobalUpgradeSettingsObject(sPFarm);
			if (SPGlobal.IsSPO)
			{
				Log.DebugTag(18481410u, string.Format(CultureInfo.InvariantCulture, "Skipping Upgrade of administration content databases in SPO."));
			}
			else
			{
				SPAdministrationWebApplication instanceLocalToFarm = SPAdministrationWebApplication.GetInstanceLocalToFarm(sPFarm);
				if (instanceLocalToFarm != null)
				{
					foreach (SPContentDatabase contentDatabase in instanceLocalToFarm.ContentDatabases)
					{
						Log.DebugTag(2454418u, string.Format(CultureInfo.InvariantCulture, "Attempt to upgrade administration content database {0}", new object[1] { contentDatabase }));
						if (contentDatabase.NeedsUpgrade)
						{
							contentDatabase.UpgradeContext[typeof(SPWebApplication)] = instanceLocalToFarm;
							contentDatabase.UpgradeContext["SkipDataIntegrityCheck"] = "true";
							sPUpgradeSession.Upgrade(contentDatabase, bRecurse: false);
							contentDatabase.UpgradeContext[typeof(SPWebApplication)] = null;
							contentDatabase.UpgradeContext["SkipDataIntegrityCheck"] = null;
						}
					}
				}
			}
			Log.DebugTag(2454419u, string.Format(CultureInfo.InvariantCulture, "calling Prejoined farm level actions."));
			SPPrejoinedFarm instance = SPPrejoinedFarm.GetInstance(sPFarm);
			sPUpgradeSession.Upgrade(instance, bRecurse: false);
			if (!SPFarm.Joined)
			{
				Log.DebugTag(2454420u, string.Format(CultureInfo.InvariantCulture, "Joining {0}.", new object[1] { sPFarm }));
				sPFarm.StartTimerOnJoin = false;
				sPFarm.Join();
			}
			if (SPServer.RegistryServerId == Guid.Empty)
			{
				Log.DebugTag(2454421u, string.Format(CultureInfo.InvariantCulture, "Repairing the ServerId registry."));
				SPServer sPServer = sPFarm.Servers[Environment.MachineName];
				if (!(sPServer != null))
				{
					throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Failed to find a SPServer object that matches the current server. Consider unjoin and rejoin this server.", new object[1] { Environment.MachineName }));
				}
				SPServer.RegistryServerId = sPServer.Id;
			}
			sPFarm = (m_farm = SPFarm.Local);
			if (null == sPFarm)
			{
				throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Failed to join {0}.", new object[1] { sPFarm }));
			}
			Log.DebugTag(2454422u, string.Format(CultureInfo.InvariantCulture, "Using local farm {0}.", new object[1] { sPFarm }));
			sPUpgradeSession.CommitToFarm(this, sPFarm);
			sPUpgradeSession.InBootStrap = false;
			sPUpgradeSession.SetOverallProgressPercentage(sPUpgradeSession.m_percentageBootStrap);
		}
		catch (Exception exception)
		{
			Log.ErrorTag(2454423u, "SPManager.Initialize failed: {0}.", exception);
			sPUpgradeSession.FinishOnLocalThread();
			throw;
		}
	}

	internal void Invalidate()
	{
		m_dbConfig3 = null;
		Session.Invalidate();
	}

	internal void Invalidate(object o)
	{
		Session.Invalidate(o);
	}

	internal bool GetUpgradeTimerJobFailed()
	{
		int localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVerSecureGlobal, "ExclusiveUpgradeFailed", 0);
		return localMachineRegistryValue != 0;
	}

	internal void SetUpgradeTimerJobFailed(bool b)
	{
		SPUtilityInternal.SetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVerSecureGlobal, "ExclusiveUpgradeFailed", b ? 1 : 0);
	}

	internal static SPUpgradeJobDefinition GetUpgradeTimerJob(SPFarm farm)
	{
		if (farm == null)
		{
			return null;
		}
		return farm.GetObject("job-upgrade", farm.TimerService.Id, typeof(SPUpgradeJobDefinition)) as SPUpgradeJobDefinition;
	}

	internal void CreateUpgradeTimerJobRegKey()
	{
		Log.DebugTag(2454424u, string.Format(CultureInfo.InvariantCulture, "Creating exclusive upgrade reg key"));
		SPUpgradeJobDefinition timerJob = TimerJob;
		if (timerJob != null)
		{
			Log.DebugTag(2454425u, string.Format(CultureInfo.InvariantCulture, "Deleting existing upgrade timer job because an exclusive job is about to be created."));
			timerJob.Delete();
		}
		SPUtilityInternal.SetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVerSecureGlobal, "ExclusiveUpgradeMode", (int)Mode);
		SPUtilityInternal.SetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVerSecureGlobal, "ExclusiveUpgradeSessionId", Session.Id.ToString());
		SPUtilityInternal.SetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVerSecureGlobal, "ExclusiveUpgradeSkipSiteUpgrade", Convert.ToInt32(SkipSiteUpgrade));
		SetUpgradeTimerJobFailed(b: false);
	}

	internal void ClearUpgradeSetupTypeRegkey()
	{
		string keyName = "SetupType";
		Log.DebugTag(2454426u, string.Format(CultureInfo.InvariantCulture, "Change setup type regkey from INPLACE_V2V_UPGRADE or INPLACE_B2B_UPGRADE or SKU2SKU_UPGRADE to CLEAN_INSTALL"));
		string localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue<string>(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", keyName, null);
		if (string.Compare(localMachineRegistryValue, "V2V_INPLACE_UPGRADE", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(localMachineRegistryValue, "SKU2SKU_UPGRADE", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(localMachineRegistryValue, "B2B_UPGRADE", StringComparison.OrdinalIgnoreCase) == 0)
		{
			SPUtilityInternal.SetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "SetupType", "CLEAN_INSTALL");
		}
	}

	internal void RemoveUpgradeTimerJobRegKey(bool deleteJob)
	{
		Log.DebugTag(2454427u, string.Format(CultureInfo.InvariantCulture, "Removing exclusive upgrade regkey by setting the mode to none"));
		SPUtilityInternal.SetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVerSecureGlobal, "ExclusiveUpgradeMode", int.MaxValue);
		try
		{
			SPUpgradeJobDefinition timerJob = TimerJob;
			if (deleteJob && timerJob != null && timerJob.Server != null && timerJob.Server == SPServer.Local)
			{
				Log.DebugTag(2454428u, string.Format(CultureInfo.InvariantCulture, "Deleting existing upgrade timer job because the timer job reg key is being deleted also."));
				timerJob.Delete();
			}
		}
		catch (SqlException ex)
		{
			Log.DebugTag(2454429u, string.Format(CultureInfo.InvariantCulture, "Failed to delete upgrade timer job. {0}", new object[1] { ex.Message }));
		}
	}

	internal static SPUpgradeJobDefinition ReadUpgradeTimerJobRegKey(SPFarm farm)
	{
		SPUpgradeJobDefinition sPUpgradeJobDefinition = null;
		Mode upgradeTimerJobMode = GetUpgradeTimerJobMode();
		if (upgradeTimerJobMode != Mode.None)
		{
			sPUpgradeJobDefinition = SPUpgradeJobDefinition.Create();
			sPUpgradeJobDefinition.Mode = upgradeTimerJobMode;
			sPUpgradeJobDefinition.Object = farm;
			sPUpgradeJobDefinition.SessionId = GetUpgradeTimerSessionId();
			sPUpgradeJobDefinition.SkipSiteUpgrade = GetUpgradeSkipSiteUpgrade();
		}
		return sPUpgradeJobDefinition;
	}

	internal static bool GetUpgradeSkipSiteUpgrade()
	{
		int localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVerSecureGlobal, "ExclusiveUpgradeSkipSiteUpgrade", 0);
		return Convert.ToBoolean(localMachineRegistryValue);
	}

	internal static Guid GetUpgradeTimerSessionId()
	{
		string localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVerSecureGlobal, "ExclusiveUpgradeSessionId", Guid.Empty.ToString());
		return new Guid(localMachineRegistryValue);
	}

	internal static Mode GetUpgradeTimerJobMode()
	{
		return (Mode)SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVerSecureGlobal, "ExclusiveUpgradeMode", int.MaxValue);
	}

	public void PerformConfigDatabaseUpgrade(string databaseServer, string configDatabaseName)
	{
		using SPConfigurationDatabase sPConfigurationDatabase = new SPConfigurationDatabase();
		SPSqlConnectionString sPSqlConnectionString = new SPSqlConnectionString(databaseServer, configDatabaseName);
		sPConfigurationDatabase.UpgradeContext["ConfigurationDatabase"] = sPSqlConnectionString.ToString();
		sPConfigurationDatabase.UpgradeContext["DatabaseSchemaOnly"] = "DatabaseSchemaOnly";
		sPConfigurationDatabase.NeedsUpgrade = true;
		RunUpgradeSession(sPConfigurationDatabase, bRecursive: false);
	}

	internal static string SerializeUpgradeWorkItem(string fullyQualifiedClassName, string data)
	{
		if (string.IsNullOrEmpty(fullyQualifiedClassName))
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("fullyQualifiedClassName");
		}
		return string.Format(CultureInfo.InvariantCulture, "<UpgradeWorkItem Class=\"{0}\">{1}</UpgradeWorkItem>", new object[2] { fullyQualifiedClassName, data });
	}

	internal static void ParseUpgradeWorkItem(string workItemData, out string fullyQualifiedClassName, out string data)
	{
		using (StringReader input = new StringReader(workItemData))
		{
			using XmlTextReader xmlTextReader = new XmlTextReader(input);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			if (xmlTextReader.Read())
			{
				fullyQualifiedClassName = xmlTextReader.GetAttribute("Class");
				data = xmlTextReader.ReadInnerXml();
				return;
			}
		}
		throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentException("workItemData");
	}

	public static Guid AddUpgradeWorkItem(SPWeb web, string fullyQualifiedClassName, string data)
	{
		if (web == null)
		{
			throw Microsoft.SharePoint.Utilities.SPUtility.GetStandardArgumentNullException("web");
		}
		return web.Site.AddWorkItem(Guid.NewGuid(), DateTime.UtcNow, SPUpgradeWorkItemJobDefinition.UpgradeWorkItemType, web.ID, web.Site.ID, 1, fSetWebId: false, Guid.Empty, Guid.Empty, web.CurrentUser.ID, null, SerializeUpgradeWorkItem(fullyQualifiedClassName, data), Guid.Empty);
	}

	internal bool ShouldObjectBeExcluded(object o)
	{
		if (SkipWebApplication)
		{
			SPWebApplication sPWebApplication = o as SPWebApplication;
			if (sPWebApplication != null)
			{
				Log.InfoTag(7382104u, "Skip WebApplication {0}.", sPWebApplication.Name);
				return true;
			}
		}
		if (SkipDatabase)
		{
			SPDatabase sPDatabase = o as SPDatabase;
			if (sPDatabase != null)
			{
				Log.InfoTag(6821509u, "Skip database {0}.", sPDatabase.Name);
				return true;
			}
		}
		if (SkipWebService)
		{
			SPWebService sPWebService = o as SPWebService;
			if (sPWebService != null)
			{
				Log.InfoTag(8439618u, "Skip SPWebService {0}.", sPWebService.Name);
				return true;
			}
		}
		return false;
	}

	internal bool ShouldSkipSiteUpgrade(object o)
	{
		if (SkipSiteUpgrade)
		{
			SPContentDatabase sPContentDatabase = o as SPContentDatabase;
			if (sPContentDatabase != null)
			{
				Log.InfoTag(7382105u, "Skipping Site Upgrade for {0}.", sPContentDatabase.Name);
				return true;
			}
		}
		return false;
	}

	internal bool SkipGrowingContentDatabaseBranch(object o)
	{
		if (SkipGrowingContentDBBranch)
		{
			SPContentDatabase sPContentDatabase = o as SPContentDatabase;
			if (sPContentDatabase != null)
			{
				Log.InfoTag(7627680u, "Skipping SPSite and SPWeb children of {0}.", sPContentDatabase.Name);
				return true;
			}
		}
		return false;
	}
}
