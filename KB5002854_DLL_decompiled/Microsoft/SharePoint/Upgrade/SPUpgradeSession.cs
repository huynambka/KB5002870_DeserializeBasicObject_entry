using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Upgrade;

[Guid("BBAF045F-9B04-42CB-BD2A-7CFDEA63E093")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPUpgradeSession : SPPersistedObject
{
	private const int MaxUpdateFrequency = 5;

	[Persisted]
	private string m_server;

	[Persisted]
	private string m_process;

	[Persisted]
	private int m_pid;

	[Persisted]
	private int m_tid;

	[Persisted]
	private DateTime m_dtStart;

	[Persisted]
	private DateTime m_dtLastUpdate;

	[Persisted]
	private string m_commandline;

	[Persisted]
	private string m_logfile;

	[Persisted]
	private string m_errorfile;

	[Persisted]
	private bool m_hasServerLock;

	[Persisted]
	private bool m_global;

	[Persisted]
	private Mode m_mode;

	[Persisted]
	private int m_warnings;

	[Persisted]
	private int m_errors;

	[Persisted]
	private bool m_autoStopped;

	[Persisted]
	private string m_strCurrentObject = string.Empty;

	[Persisted]
	internal string m_strCurrentDelegate = string.Empty;

	[Persisted]
	private uint m_nCurrentStep;

	[Persisted]
	private uint m_nTotalSteps;

	[Persisted]
	private double m_Percentage;

	[Persisted]
	private string m_strRootObject;

	[Persisted]
	private string m_strRootObjectTitle;

	[Persisted]
	private SPUpgradeOperationFlags m_operationFlags;

	[Persisted]
	private Guid m_rootObjectId;

	[Persisted]
	private int m_totalPercentage;

	[Persisted]
	private bool m_noAcquiredLock;

	[Persisted]
	private bool m_dataSourceMigrated;

	[Persisted]
	private List<string> m_errorsList;

	private object m_rootObject;

	private double m_siteRatio = 1.0;

	private SPLog m_log;

	private SPChronoMeter m_chronoMeterRefresh;

	private SPHierarchyManager m_hierarchyManager;

	private SPDelegateManager m_delegateManager;

	private SPManager m_manager;

	internal int m_percentageBootStrap = 5;

	internal int m_percentageCentralAdmin = 5;

	internal int m_percentageMainUpgrade = 90;

	private Stack<string> m_stkContextObject;

	private static int[] s_CompatibilityLevels = new int[2] { 14, 15 };

	private int _originalRow = -1;

	internal static SPUpgradeSession ThreadLocalInstance
	{
		get
		{
			return SPThreadContext.GetWithoutCreating<SPUpgradeSession>();
		}
		set
		{
			SPThreadContext.Set(value);
		}
	}

	internal string Server => m_server;

	internal string ProcessName => m_process;

	internal int ProcessId => m_pid;

	internal int ThreadId => m_tid;

	internal int TotalPercentage
	{
		get
		{
			return m_totalPercentage;
		}
		set
		{
			m_totalPercentage = value;
		}
	}

	internal double SiteRatio
	{
		get
		{
			return m_siteRatio;
		}
		set
		{
			m_siteRatio = value;
		}
	}

	internal bool DataSourceMigrated
	{
		get
		{
			return m_dataSourceMigrated;
		}
		set
		{
			m_dataSourceMigrated = value;
		}
	}

	internal List<string> ErrorList
	{
		get
		{
			if (m_errorsList == null)
			{
				m_errorsList = new List<string>();
			}
			return m_errorsList;
		}
	}

	internal DateTime StartTime
	{
		get
		{
			return m_dtStart;
		}
		set
		{
			m_dtStart = value;
		}
	}

	internal DateTime LastUpdateTime
	{
		get
		{
			return m_dtLastUpdate;
		}
		set
		{
			m_dtLastUpdate = value;
		}
	}

	internal string LogFilePath
	{
		get
		{
			return m_logfile;
		}
		set
		{
			m_logfile = value;
		}
	}

	internal string ErrorFilePath
	{
		get
		{
			return m_errorfile;
		}
		set
		{
			m_errorfile = value;
		}
	}

	internal bool AutoStopped
	{
		get
		{
			return m_autoStopped;
		}
		set
		{
			m_autoStopped = value;
		}
	}

	internal int ErrorCount
	{
		get
		{
			return m_errors;
		}
		set
		{
			m_errors = value;
		}
	}

	internal int WarningCount
	{
		get
		{
			return m_warnings;
		}
		set
		{
			m_warnings = value;
		}
	}

	internal string Remedy
	{
		get
		{
			if (AutoStopped)
			{
				return SPResource.GetString("UpgradeAutoStopped");
			}
			if (ErrorCount > 0 || WarningCount > 0)
			{
				return SPResource.GetString("GenericRunUpgradeRemedy", "https://go.microsoft.com/fwlink/?LinkId=866803");
			}
			return string.Empty;
		}
	}

	internal SPUpgradeOperationFlags OperationFlags
	{
		get
		{
			return m_operationFlags;
		}
		set
		{
			m_operationFlags = value;
		}
	}

	internal string OperationFlagsAsString
	{
		get
		{
			if (m_operationFlags == SPUpgradeOperationFlags.None)
			{
				return "None";
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < 32; i++)
			{
				int num = 1 << i;
				if (((uint)m_operationFlags & (uint)num) != 0)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(' ');
					}
					stringBuilder.Append((SPUpgradeOperationFlags)num);
				}
			}
			return stringBuilder.ToString();
		}
	}

	internal bool ConsoleOutput => (m_operationFlags & SPUpgradeOperationFlags.ConsoleOutput) != 0;

	internal bool NeedToVisualUpgradeWebs => (m_operationFlags & SPUpgradeOperationFlags.VisualUpgrade) != 0;

	internal bool ReghostPages => (m_operationFlags & SPUpgradeOperationFlags.ReghostPages) != 0;

	internal bool SingleClickInstall => (m_operationFlags & SPUpgradeOperationFlags.SingleClickInstall) != 0;

	public bool MajorVersionUpgrade => (m_operationFlags & SPUpgradeOperationFlags.MajorVersionUpgrade) != 0;

	public bool V2VSiteUpgrade => (m_operationFlags & SPUpgradeOperationFlags.V2VSiteUpgrade) != 0;

	internal bool NoAcquiredLock
	{
		get
		{
			return m_noAcquiredLock;
		}
		set
		{
			m_noAcquiredLock = value;
		}
	}

	private object RootObject
	{
		get
		{
			return m_rootObject;
		}
		set
		{
			m_rootObject = value;
		}
	}

	public Guid RootObjectId
	{
		get
		{
			return m_rootObjectId;
		}
		set
		{
			m_rootObjectId = value;
		}
	}

	internal string RootObjectName
	{
		get
		{
			return m_strRootObject;
		}
		set
		{
			m_strRootObject = value;
		}
	}

	internal string RootObjectTitle
	{
		get
		{
			return m_strRootObjectTitle;
		}
		set
		{
			m_strRootObjectTitle = value;
		}
	}

	internal string ContextObjectName
	{
		get
		{
			string text = null;
			try
			{
				return ContextObjectStack.Peek();
			}
			catch (InvalidOperationException)
			{
				return null;
			}
		}
	}

	private Stack<string> ContextObjectStack
	{
		get
		{
			if (m_stkContextObject == null)
			{
				m_stkContextObject = new Stack<string>();
			}
			return m_stkContextObject;
		}
	}

	internal string CurrentObject
	{
		get
		{
			return m_strCurrentObject;
		}
		set
		{
			m_strCurrentObject = value;
		}
	}

	internal virtual string CurrentDelegate
	{
		get
		{
			return m_strCurrentDelegate;
		}
		set
		{
			m_strCurrentDelegate = value;
		}
	}

	internal uint CurrentStep
	{
		get
		{
			return m_nCurrentStep;
		}
		set
		{
			m_nCurrentStep = value;
		}
	}

	internal uint TotalSteps
	{
		get
		{
			return m_nTotalSteps;
		}
		set
		{
			m_nTotalSteps = value;
		}
	}

	internal string ElapsedTime => ((Status != SPObjectStatus.Online) ? LastUpdateTime.Subtract(StartTime) : DateTime.Now.Subtract(StartTime)).ToString();

	internal string CommandLine
	{
		get
		{
			return m_commandline;
		}
		set
		{
			m_commandline = value;
		}
	}

	internal virtual double Percentage
	{
		get
		{
			return m_Percentage;
		}
		set
		{
			m_Percentage = value;
		}
	}

	internal SPChronoMeter RefreshChronoMeter
	{
		get
		{
			if (m_chronoMeterRefresh == null)
			{
				SPChronoMeter value = new SPChronoMeter();
				Interlocked.CompareExchange(ref m_chronoMeterRefresh, value, null);
			}
			return m_chronoMeterRefresh;
		}
	}

	internal Mode Mode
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

	internal SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(GetType().Name);
			}
			return m_log;
		}
	}

	internal SPManager Manager
	{
		get
		{
			if (m_manager == null)
			{
				m_manager = SPManager.Instance;
			}
			return m_manager;
		}
	}

	internal SPHierarchyManager HierarchyManager
	{
		get
		{
			if (m_hierarchyManager == null)
			{
				SPHierarchyManager value = new SPHierarchyManager();
				Interlocked.CompareExchange(ref m_hierarchyManager, value, null);
			}
			return m_hierarchyManager;
		}
	}

	internal SPDelegateManager DelegateManager
	{
		get
		{
			if (m_delegateManager == null)
			{
				SPDelegateManager value = new SPDelegateManager();
				Interlocked.CompareExchange(ref m_delegateManager, value, null);
			}
			return m_delegateManager;
		}
	}

	internal bool InActionExecution { get; set; }

	internal double CurrentPhasePercentage { get; set; }

	internal double PreviousPercentage { get; set; }

	internal bool InBootStrap { get; set; }

	internal event EventHandler<EventArgs> StopEvent;

	internal event EventHandler<SPProgressUpdateEventArgs> ProgressUpdateEvent;

	internal string GetDelegateProperty(Guid guid, string name)
	{
		return DelegateManager.GetProperty(guid, name);
	}

	public SPUpgradeSession()
	{
	}

	internal SPUpgradeSession(SPManager manager, Guid id, bool hasServerLock, bool globalSession)
	{
		Initialize(id, hasServerLock, globalSession);
		m_manager = manager;
		m_mode = manager.Mode;
	}

	internal SPUpgradeSession(SPFarm farm, SPManager manager, Guid id, bool hasServerLock, bool globalSession, Mode mode)
		: base(string.Empty, farm, id)
	{
		Initialize(id, hasServerLock, globalSession);
		m_manager = manager;
		m_mode = mode;
	}

	protected virtual void OverridePersistedStoreProvider()
	{
	}

	private void Initialize(Guid id, bool hasServerLock, bool globalSession)
	{
		string text = string.Empty;
		OverridePersistedStoreProvider();
		base.Id = id;
		m_global = globalSession;
		m_hasServerLock = hasServerLock;
		m_server = Environment.MachineName;
		m_commandline = SanitizeCommandLine(Environment.CommandLine);
		m_process = Process.GetCurrentProcess().ProcessName;
		m_pid = SPKernel32.GetCurrentProcessId();
		m_tid = SPKernel32.GetCurrentThreadId();
		StartTime = DateTime.Now;
		LastUpdateTime = DateTime.Now;
		if (!m_global)
		{
			DateTime now = DateTime.Now;
			text = string.Format(CultureInfo.InvariantCulture, "Upgrade-{0:D4}{1:D2}{2:D2}-{3:D2}{4:D2}{5:D2}-{6:D3}-{7}", now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second, now.Millisecond, id.ToString("N"));
			m_logfile = string.Format(CultureInfo.InvariantCulture, "{0}.log", new object[1] { text });
			m_errorfile = string.Format(CultureInfo.InvariantCulture, "{0}-error.log", new object[1] { text });
			string localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "logdir");
			localMachineRegistryValue = Environment.ExpandEnvironmentVariables(localMachineRegistryValue);
			m_logfile = Path.Combine(localMachineRegistryValue, m_logfile);
			m_errorfile = Path.Combine(localMachineRegistryValue, m_errorfile);
		}
		Name = text;
		RefreshChronoMeter.Start();
	}

	internal static SPUpgradeSession StartOnLocalThread(SPFarm farm, SPManager manager, Guid id, object root, bool hasServerLock, bool globalSession, Mode mode, SPUpgradeOperationFlags operationFlags)
	{
		return StartOnLocalThread(farm, manager, id, root, hasServerLock, globalSession, mode, operationFlags, null);
	}

	internal static SPUpgradeSession StartOnLocalThread(SPFarm farm, SPManager manager, Guid id, object root, bool hasServerLock, bool globalSession, Mode mode, SPUpgradeOperationFlags operationFlags, SPUpgradeSession rootSession)
	{
		if (ThreadLocalInstance != null)
		{
			throw new SPUpgradeException("There is only one upgrade session allowed per thread");
		}
		SPPersistedObject sPPersistedObject = root as SPPersistedObject;
		SPSite sPSite = root as SPSite;
		SPUpgradeSession sPUpgradeSession;
		if (sPSite != null)
		{
			SPUpgradeSiteSession sPUpgradeSiteSession = new SPUpgradeSiteSession(farm, manager, id, hasServerLock, globalSession, mode);
			sPUpgradeSiteSession.SiteUpgradeStatus = SPSiteUpgradeStatus.InProgress;
			if (rootSession != null)
			{
				sPUpgradeSiteSession.RootUpgradeSession = rootSession;
				sPUpgradeSiteSession.RootUpgradeSessionId = rootSession.Id;
				sPUpgradeSiteSession.RootSessionObjectRatio = rootSession.SiteRatio;
			}
			sPUpgradeSession = sPUpgradeSiteSession;
		}
		else
		{
			sPUpgradeSession = new SPUpgradeSession(farm, manager, id, hasServerLock, globalSession, mode);
		}
		ThreadLocalInstance = sPUpgradeSession;
		sPUpgradeSession.Status = SPObjectStatus.Online;
		sPUpgradeSession.RootObjectName = root.ToString();
		sPUpgradeSession.RootObjectTitle = ObjectTitle(root);
		sPUpgradeSession.RootObject = root;
		if (sPPersistedObject != null)
		{
			sPUpgradeSession.RootObjectId = sPPersistedObject.Id;
		}
		else
		{
			if (sPSite == null)
			{
				throw new SPUpgradeException("Can only upgrade SPPersistedObject or SPSite");
			}
			sPUpgradeSession.RootObjectId = sPSite.ID;
		}
		sPUpgradeSession.OperationFlags = operationFlags;
		sPUpgradeSession.EnsureLogFiles();
		sPUpgradeSession.LogStart();
		if (sPUpgradeSession.ConsoleOutput && !sPUpgradeSession.m_global)
		{
			sPUpgradeSession.ProgressUpdateEvent += sPUpgradeSession.ConsoleProgressUpdate;
		}
		return sPUpgradeSession;
	}

	internal static void YieldSessionOnLocalThread()
	{
		SPUpgradeSession threadLocalInstance = ThreadLocalInstance;
		if (threadLocalInstance != null)
		{
			threadLocalInstance.Log.InfoTag(3536962u, "Yielding upgrade session on current thread,");
			SPUpgradeLogFileManager.Instance.ClearSession(threadLocalInstance.Id);
			SPLock.StopSessionMaintenanceThread(force: false);
			if (threadLocalInstance.ConsoleOutput && !threadLocalInstance.m_global)
			{
				threadLocalInstance.ProgressUpdateEvent -= threadLocalInstance.ConsoleProgressUpdate;
			}
			ThreadLocalInstance = null;
		}
		else
		{
			ULS.SendTraceTag(3536963u, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Medium, "Yielding a null upgrade session on current thread.");
		}
	}

	internal static SPUpgradeSession ContinueOnLocalThread(Guid id, bool consoleOutput)
	{
		if (id != Guid.Empty)
		{
			SPFarm local = SPFarm.Local;
			SPUpgradeSession sPUpgradeSession = (SPUpgradeSession)local.GetObject(id);
			if (sPUpgradeSession == null)
			{
				throw new InvalidOperationException("There is an upgrade session already running on this thread.");
			}
			if (sPUpgradeSession.Status != SPObjectStatus.Online)
			{
				throw new InvalidOperationException("Cannot continue from a closed session.");
			}
			ThreadLocalInstance = sPUpgradeSession;
			sPUpgradeSession.m_process = Process.GetCurrentProcess().ProcessName;
			sPUpgradeSession.m_pid = SPKernel32.GetCurrentProcessId();
			sPUpgradeSession.m_tid = SPKernel32.GetCurrentThreadId();
			if (consoleOutput)
			{
				sPUpgradeSession.m_operationFlags |= SPUpgradeOperationFlags.ConsoleOutput;
			}
			else
			{
				sPUpgradeSession.m_operationFlags &= (SPUpgradeOperationFlags)(-3);
			}
			sPUpgradeSession.Update();
			SPLock.ChangeLockProcessId(SPManager.GetUpgradeLockSqlSession(), sPUpgradeSession.Id, sPUpgradeSession.ProcessId, sPUpgradeSession.ThreadId);
			SPLock.EnsureSessionMaintenanceThread();
			if (sPUpgradeSession.ConsoleOutput && !sPUpgradeSession.m_global)
			{
				sPUpgradeSession.ProgressUpdateEvent += sPUpgradeSession.ConsoleProgressUpdate;
			}
			sPUpgradeSession.Log.InfoTag(3536964u, string.Format(CultureInfo.InvariantCulture, "Continuing upgrade session [{0}].", new object[1] { id }));
		}
		else
		{
			ThreadLocalInstance = null;
		}
		return ThreadLocalInstance;
	}

	private void OnStart()
	{
		try
		{
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEVer + "\\WSS");
			if (registryKey != null)
			{
				object value = registryKey.GetValue(SPConstant.RegValueUpgradeDebuggerConnect);
				if (value != null && (int)value != 0)
				{
					Log.InfoTag(3536965u, string.Format(CultureInfo.InvariantCulture, "Waiting for user to attach a debugger"));
					MessageBox.Show(string.Format(CultureInfo.InvariantCulture, "Upgrade Session is paused so that a debugger could be attached."), string.Format(CultureInfo.InvariantCulture, "Upgrade Session Paused"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign);
				}
			}
		}
		catch (Exception ex)
		{
			Log.InfoTag(3536966u, string.Format(CultureInfo.InvariantCulture, "Error occured when trying to display a dialog box and wait for a debuggger to be attached. {0}", new object[1] { ex }));
		}
	}

	internal void LogStart()
	{
		OnStart();
		Log.InfoTag(3536967u, string.Format(CultureInfo.InvariantCulture, "======================================================================================"));
		Log.InfoTag(3536968u, string.Format(CultureInfo.InvariantCulture, "Upgrade session starts"));
		Log.InfoTag(3536969u, string.Format(CultureInfo.InvariantCulture, "Command line: {0}", new object[1] { m_commandline }));
		Log.DebugTag(3536970u, string.Format(CultureInfo.InvariantCulture, "User: {0}", new object[1] { WindowsIdentity.GetCurrent().Name }));
		Log.DebugTag(3536971u, string.Format(CultureInfo.InvariantCulture, "Current Machine: {0}", new object[1] { Environment.MachineName }));
		Log.InfoTag(3536972u, string.Format(CultureInfo.InvariantCulture, "Mode: {0}", new object[1] { Mode }));
		Log.InfoTag(3536973u, string.Format(CultureInfo.InvariantCulture, "Current SharePoint Build: {0}", new object[1] { SPUtility.CurrentBuildVersion }));
		if (Mode == Mode.SideBySide)
		{
			Log.ErrorTag(3536974u, string.Format(CultureInfo.InvariantCulture, "Gradual upgrade is not supported in the current version of SharePoint."));
			throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Gradual upgrade is not supported in the current version of SharePoint."));
		}
		if (RootObject == null)
		{
			if (NoAcquiredLock)
			{
				Log.InfoTag(3536975u, string.Format(CultureInfo.InvariantCulture, "Upgrade Single Click Install with Windows Internal Database. The previous major version will be determined after database migration from Windows Internal Database to Sql Express is finished."));
			}
			else
			{
				Log.InfoTag(3536976u, string.Format(CultureInfo.InvariantCulture, "Upgrade Entire Farm from Build [{0}]", new object[1] { SPManager.ConfigurationDatabaseUpgradeFromBuildVersion }));
			}
		}
		else if (RootObject is SPContentDatabase)
		{
			SPContentDatabase sPContentDatabase = RootObject as SPContentDatabase;
			Version version = SPDatabaseSequence.GetVersion(sPContentDatabase, SPConstant.BuildVersionId, null, sPContentDatabase.SqlSession, null);
			Log.InfoTag(3536977u, string.Format(CultureInfo.InvariantCulture, "Upgrade Content Database [{0}] from Build [{1}]", new object[2] { sPContentDatabase, version }));
		}
		else
		{
			if (RootObject is SPSite)
			{
				SPSite sPSite = RootObject as SPSite;
				Log.InfoTag(3536978u, string.Format(CultureInfo.InvariantCulture, "Upgrade SPSite ID: [{0}]", new object[1] { sPSite.ID }));
				Log.InfoTag(3536979u, string.Format(CultureInfo.InvariantCulture, "Upgrade SPSite Subscription ID: [{0}]", new object[1] { (sPSite.SiteSubscription == null) ? Guid.Empty : ((Guid)sPSite.SiteSubscription.Id) }));
				Log.DebugTag(3536980u, string.Format(CultureInfo.InvariantCulture, "Upgrade SPSite Content Database: [{0}]", new object[1] { ObjectTitle(sPSite.ContentDatabase) }));
			}
			Log.InfoTag(3536981u, string.Format(CultureInfo.InvariantCulture, "Upgrade Object: {0}", new object[1] { RootObject }));
		}
		Log.InfoTag(3536982u, string.Format(CultureInfo.InvariantCulture, "Upgrade Operation Flags: {0}", new object[1] { OperationFlagsAsString }));
		if (Log.ShouldLog(LogLevel.Verbose))
		{
			string text = Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(1);
			Log.VerboseTag(3536983u, string.Format(CultureInfo.InvariantCulture, "Call Stack: {0}", new object[1] { text }));
		}
		Log.InfoTag(3536984u, string.Format(CultureInfo.InvariantCulture, "======================================================================================"));
	}

	internal virtual void CheckPoint()
	{
		if (ErrorCount > 0)
		{
			throw new SPUpgradeException(SPResource.GetString("UpgradeFinishedButHasError", LogFilePath));
		}
	}

	internal void LogEnd()
	{
		if (ErrorCount == 0)
		{
			Log.InfoTag(3536985u, string.Format(CultureInfo.InvariantCulture, "======================================================================================"));
			Log.InfoTag(3536986u, string.Format(CultureInfo.InvariantCulture, "Upgrade session finished successfully! {0} errors and {1} warnings encountered.", new object[2] { ErrorCount, WarningCount }));
			Log.InfoTag(3536987u, string.Format(CultureInfo.InvariantCulture, "======================================================================================"));
		}
		CheckPoint();
	}

	internal void FinishOnLocalThread()
	{
		try
		{
			if (ErrorCount > 0)
			{
				Log.InfoTag(3536988u, string.Format(CultureInfo.InvariantCulture, "======================================================================================"));
				Log.InfoTag(3536989u, string.Format(CultureInfo.InvariantCulture, "Upgrade session failed. {0} errors and {1} warnings encountered.", new object[2] { ErrorCount, WarningCount }));
				Log.InfoTag(3536990u, SPResource.GetString("GenericRunUpgradeRemedy", "https://go.microsoft.com/fwlink/?LinkId=866803"));
				Log.InfoTag(3536991u, string.Format(CultureInfo.InvariantCulture, "======================================================================================"));
			}
			Log.DebugTag(3536992u, "Setting upgrade session object to offline");
			PercentageFinished();
			base.Status = SPObjectStatus.Offline;
			if (base.ConfigurationDatabase != null)
			{
				Update();
			}
			SPSite sPSite = RootObject as SPSite;
			SPUpgradeSiteSession sPUpgradeSiteSession = null;
			if (sPSite != null)
			{
				sPUpgradeSiteSession = this as SPUpgradeSiteSession;
			}
			bool flag = false;
			Log.DebugTag(3536993u, "Releasing upgrade lock");
			if (!NoAcquiredLock)
			{
				if (sPUpgradeSiteSession != null)
				{
					flag = sPUpgradeSiteSession.HasRootUpgradeSession;
					sPUpgradeSiteSession.SiteUpgradeStatus = ((ErrorCount > 0) ? SPSiteUpgradeStatus.Failed : SPSiteUpgradeStatus.Completed);
					SPUpgradeSiteSession.ReleaseSiteUpgradeLock(sPSite.ID, base.Id, (int)sPUpgradeSiteSession.SiteUpgradeStatus);
				}
				else
				{
					SPManager.ReleaseUpgradeLock(base.Id);
				}
			}
			if (!flag)
			{
				Log.DebugTag(3536994u, "Stop the session maintenance thread.");
				SPLock.StopSessionMaintenanceThread(force: false);
			}
			if (ConsoleOutput && !m_global)
			{
				ProgressUpdateEvent -= ConsoleProgressUpdate;
			}
			if (sPUpgradeSiteSession != null)
			{
				Log.FlushSiteLogs();
				sPUpgradeSiteSession.SiteLogFile.Dispose();
				sPUpgradeSiteSession.SiteErrorFile.Dispose();
				sPUpgradeSiteSession.SiteLogFile = null;
				sPUpgradeSiteSession.SiteErrorFile = null;
			}
			SPUpgradeLogFileManager.Instance.ClearSession(base.Id);
			RemoveErrorFileIfEmpty();
		}
		finally
		{
			ThreadLocalInstance = null;
			Log.DebugTag(3536995u, "Upgrade session closed");
		}
	}

	internal void UpdateIfStale()
	{
		if (DateTime.Now.Subtract(LastUpdateTime).Seconds >= 5)
		{
			Update();
		}
	}

	internal virtual void EnsureLogFiles()
	{
		if (string.IsNullOrEmpty(LogFilePath))
		{
			EnsureFile(LogFilePath);
		}
		if (string.IsNullOrEmpty(ErrorFilePath))
		{
			EnsureFile(ErrorFilePath);
		}
	}

	internal void RemoveErrorFileIfEmpty()
	{
		if (ErrorFilePath == null)
		{
			return;
		}
		try
		{
			FileInfo fileInfo = new FileInfo(ErrorFilePath);
			if (fileInfo.Exists && fileInfo.Length == 0)
			{
				fileInfo.Delete();
			}
		}
		catch
		{
		}
	}

	private void AddPermission(FileInfo fi)
	{
		FileSecurity accessControl = fi.GetAccessControl();
		accessControl.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
		accessControl.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), FileSystemRights.FullControl, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
		accessControl.AddAccessRule(new FileSystemAccessRule(new NTAccount(SPConstants.AdminWorkerProcessGroupName), FileSystemRights.FullControl, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
		if (!SPNetApi32.CanAddMembersToLocalGroups)
		{
			accessControl.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.NetworkServiceSid, null), FileSystemRights.FullControl, InheritanceFlags.None, PropagationFlags.None, AccessControlType.Allow));
		}
		fi.SetAccessControl(accessControl);
	}

	internal void EnsureFile(string s)
	{
		StreamWriter streamWriter = null;
		try
		{
			FileInfo fileInfo = new FileInfo(s);
			if (!fileInfo.Exists)
			{
				DirectoryInfo directory = fileInfo.Directory;
				if (!directory.Exists)
				{
					directory.Create();
				}
				streamWriter = fileInfo.CreateText();
				AddPermission(fileInfo);
			}
		}
		finally
		{
			streamWriter?.Close();
		}
	}

	public override void Update()
	{
		if (base.ConfigurationDatabase != null)
		{
			base.Update();
		}
	}

	internal void Invalidate()
	{
		HierarchyManager.Invalidate();
		DelegateManager.Invalidate();
		SPGCHelper.GCCollect(TaggingUtilities.ReserveTag(24381536u), ULSCat.msoulscat_WSS_Upgrade, GC.MaxGeneration, GCCollectionMode.Forced);
	}

	internal void CommitToFarm(SPManager manager, SPFarm farm)
	{
		if (base.Farm != null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "This SPUpgradeSession object is already commited."));
		}
		SPUpgradeSession sPUpgradeSession;
		if ((sPUpgradeSession = farm.GetObject(base.Id) as SPUpgradeSession) != null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "There is already another SPUpgradeSession object using the same id."));
		}
		if (m_global)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The global upgrade session should never be commited."));
		}
		sPUpgradeSession = new SPUpgradeSession(farm, manager, base.Id, m_hasServerLock, m_global, Mode);
		sPUpgradeSession.Update();
		sPUpgradeSession.Name = Name;
		sPUpgradeSession.CommandLine = CommandLine;
		sPUpgradeSession.StartTime = StartTime;
		sPUpgradeSession.LastUpdateTime = LastUpdateTime;
		sPUpgradeSession.LogFilePath = LogFilePath;
		sPUpgradeSession.ErrorFilePath = ErrorFilePath;
		sPUpgradeSession.RootObject = RootObject;
		sPUpgradeSession.CurrentObject = CurrentObject;
		sPUpgradeSession.CurrentDelegate = CurrentDelegate;
		sPUpgradeSession.CurrentStep = CurrentStep;
		sPUpgradeSession.TotalSteps = TotalSteps;
		sPUpgradeSession.Percentage = Percentage;
		sPUpgradeSession.TotalPercentage = TotalPercentage;
		sPUpgradeSession.OperationFlags = OperationFlags;
		sPUpgradeSession.ErrorCount = ErrorCount;
		sPUpgradeSession.WarningCount = WarningCount;
		sPUpgradeSession.NoAcquiredLock = NoAcquiredLock;
		sPUpgradeSession.DataSourceMigrated = DataSourceMigrated;
		sPUpgradeSession.Update();
		sPUpgradeSession.Uncache();
		ThreadLocalInstance = sPUpgradeSession;
		Log.DebugTag(3537024u, string.Format(CultureInfo.InvariantCulture, "Upgrade session is committed to the farm {0}", new object[1] { farm }));
	}

	internal static string ObjectTitle(object o)
	{
		string text = ((!(o is SPWeb sPWeb)) ? o.ToString() : sPWeb.UpgradeString());
		int num = 64;
		try
		{
			int num2 = text.IndexOf('\n');
			if (num2 > 0)
			{
				text = text.Substring(0, num2);
			}
			if (text.Length > num)
			{
				text = text.Substring(0, num);
				text += "...";
			}
		}
		catch
		{
			text = o.ToString();
		}
		return text;
	}

	internal bool CanUpgrade(object o)
	{
		if (o == null)
		{
			throw new ArgumentNullException();
		}
		if (!SPUtility.IsMarkedUpgradable(o))
		{
			throw new ArgumentException(SPResource.GetString("MissingUpgradableAttribute"));
		}
		bool flag = true;
		if (flag)
		{
			try
			{
				List<SortedList<int, SortedList<uint, List<IUpgrader>>>> upgraders = DelegateManager.GetUpgraders(o);
				foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> item in upgraders)
				{
					foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> item2 in item)
					{
						foreach (KeyValuePair<uint, List<IUpgrader>> item3 in item2.Value)
						{
							foreach (IUpgrader item4 in item3.Value)
							{
								if (!item4.CanUpgrade)
								{
									if (Log.ShouldLog(LogLevel.Debug))
									{
										Log.DebugTag(3537025u, string.Format(CultureInfo.InvariantCulture, "CanUpgrade [{0}] false because of upgrader [{1}]", new object[2]
										{
											ObjectTitle(o),
											item4.GetType()
										}));
									}
									flag = false;
									break;
								}
							}
							if (!flag)
							{
								break;
							}
						}
						if (!flag)
						{
							break;
						}
					}
					if (!flag)
					{
						break;
					}
				}
			}
			catch (Exception exception)
			{
				Log.ErrorTag(3537026u, string.Format(CultureInfo.InvariantCulture, "CanUpgrade [{0}] failed.", new object[1] { ObjectTitle(o) }), exception);
				return false;
			}
		}
		Log.DebugTag(3537027u, string.Format(CultureInfo.InvariantCulture, "CanUpgrade [{0}] returned: {1}.", new object[2]
		{
			ObjectTitle(o),
			flag
		}));
		return flag;
	}

	internal void GetObjectSchemaVersions(object o, List<Type> lstSequence, List<Version> lstSchemaVersion, List<Version> lstTargetSchemaVersion)
	{
		try
		{
			Version version = null;
			Version item = null;
			List<SortedList<int, SortedList<uint, List<IUpgrader>>>> upgraders = DelegateManager.GetUpgraders(o);
			foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> item2 in upgraders)
			{
				foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> item3 in item2)
				{
					foreach (KeyValuePair<uint, List<IUpgrader>> item4 in item3.Value)
					{
						foreach (IUpgrader item5 in item4.Value)
						{
							SPSequence sPSequence = (SPSequence)item5;
							if (sPSequence != null)
							{
								if (sPSequence.ISchemaVersioned != null && sPSequence.ISchemaVersioned.TargetSchemaVersion != null)
								{
									lstSequence.Add(sPSequence.GetType());
									lstSchemaVersion.Add(sPSequence.ISchemaVersioned.SchemaVersion);
									lstTargetSchemaVersion.Add(sPSequence.ISchemaVersioned.TargetSchemaVersion);
								}
								if (sPSequence.IBuildVersioned != null)
								{
									version = sPSequence.IBuildVersioned.BuildVersion;
									item = sPSequence.IBuildVersioned.TargetBuildVersion;
								}
							}
						}
					}
				}
			}
			if (version != null)
			{
				lstSequence.Add(o.GetType());
				lstSchemaVersion.Add(version);
				lstTargetSchemaVersion.Add(item);
			}
		}
		catch (Exception exception)
		{
			Log.ErrorTag(3537028u, string.Format(CultureInfo.InvariantCulture, "GetObjectSchemaVersions [{0}] failed.", new object[1] { ObjectTitle(o) }), exception);
			throw;
		}
	}

	internal TriState IsBackwardsCompatible(object o, bool bRecurse)
	{
		if (o == null)
		{
			throw new ArgumentNullException();
		}
		if (!SPUtility.IsMarkedUpgradable(o))
		{
			throw new ArgumentException(SPResource.GetString("MissingUpgradableAttribute"));
		}
		TriState triState = TriState.True;
		try
		{
			List<SortedList<int, SortedList<uint, List<IUpgrader>>>> upgraders = DelegateManager.GetUpgraders(o);
			foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> item in upgraders)
			{
				foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> item2 in item)
				{
					foreach (KeyValuePair<uint, List<IUpgrader>> item3 in item2.Value)
					{
						foreach (IUpgrader item4 in item3.Value)
						{
							if (!(item4 is IVersionCompatibleUpgrader { IsBackwardsCompatible: var isBackwardsCompatible } versionCompatibleUpgrader))
							{
								continue;
							}
							switch (isBackwardsCompatible)
							{
							case TriState.NA:
								if (Log.ShouldLog(LogLevel.Debug))
								{
									Log.DebugTag(3537029u, string.Format(CultureInfo.InvariantCulture, "IsBackwardsCompatible [{0}] N/A because of upgrader [{1}]", new object[2]
									{
										ObjectTitle(o),
										versionCompatibleUpgrader.GetType()
									}));
								}
								triState = TriState.NA;
								goto end_IL_0158;
							case TriState.False:
								if (Log.ShouldLog(LogLevel.Debug))
								{
									Log.DebugTag(3537030u, string.Format(CultureInfo.InvariantCulture, "IsBackwardsCompatible [{0}] false because of upgrader [{1}]", new object[2]
									{
										ObjectTitle(o),
										versionCompatibleUpgrader.GetType()
									}));
								}
								triState = TriState.False;
								break;
							}
							continue;
							end_IL_0158:
							break;
						}
						if (triState == TriState.NA)
						{
							break;
						}
					}
					if (triState == TriState.NA)
					{
						break;
					}
				}
				if (triState == TriState.NA)
				{
					break;
				}
			}
		}
		catch (Exception exception)
		{
			Log.ErrorTag(3537031u, string.Format(CultureInfo.InvariantCulture, "IsBackwardsCompatible [{0}] failed.", new object[1] { ObjectTitle(o) }), exception);
			throw;
		}
		if (triState != TriState.NA && bRecurse)
		{
			SPTree<object> sPTree = HierarchyManager.Lookup(o);
			if (!sPTree.IsGrown)
			{
				HierarchyManager.Grow(sPTree, DelegateManager);
			}
			foreach (SPTree<object> branch in sPTree.Branches)
			{
				switch (ReflexiveIsBackwardsCompatible(branch.Value, bRecurse))
				{
				case TriState.NA:
					triState = TriState.NA;
					goto end_IL_0274;
				case TriState.False:
					triState = TriState.False;
					break;
				}
				continue;
				end_IL_0274:
				break;
			}
		}
		Log.DebugTag(3537032u, string.Format(CultureInfo.InvariantCulture, "IsBackwardsCompatible [{0}] returned: {1}.", new object[2]
		{
			ObjectTitle(o),
			triState
		}));
		return triState;
	}

	internal static long ConvertVersionToNumber(Version v)
	{
		return (((long)v.Major * 10000L + v.Minor) * 10000 + v.Build) * 10000 + v.Revision;
	}

	internal string ConstructSiteNeedsUpgradeQuery(Guid siteId)
	{
		StringBuilder stringBuilder = new StringBuilder("EXEC sp_executesql N'\r\n                SET NOCOUNT ON\r\n                DECLARE @SiteSequenceVersions TABLE (Id uniqueidentifier PRIMARY KEY, ApplicableWebTemplate int, TargetVersionNumber bigint, PreviousTargetVersionNumber bigint, SiteSequence bit)\r\n                DECLARE @FeatureVersions TABLE (Id uniqueidentifier PRIMARY KEY, TargetVersionNumber bigint, PreviousTargetVersionNumber bigint)\r\n                DECLARE @TemplateVersions TABLE (Id int, LocaleId int NULL, FromProductVersion int, BeginFromSchemaVersion int, EndFromSchemaVersion int, CompatibilityLevel int)\r\n                ");
		PopulateSequencesTable(stringBuilder, siteSequence: true);
		PopulateSequencesTable(stringBuilder, siteSequence: false);
		PopulateFeaturesTable(stringBuilder);
		PopulateTemplatesTable(stringBuilder);
		long num = ConvertVersionToNumber(new Version(15, 0, 0, 0));
		if (siteId == Guid.Empty)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\r\n                    SELECT\r\n                        DISTINCT SV.SiteId\r\n                    FROM\r\n                    (\r\n                        SELECT SiteId, WebId, VersionId, Version, RANK() OVER (PARTITION BY SiteId, WebId, VersionId ORDER BY Id DESC) AS Rank\r\n                        FROM SiteVersions\r\n                    ) AS SV\r\n                    JOIN\r\n                        TVF_Webs_NoLock_ALL() AS W\r\n                    ON\r\n                        W.SiteId = SV.SiteId\r\n                    JOIN\r\n                        Sites AS S WITH (NOLOCK)\r\n                    ON\r\n                        W.SiteId = S.Id\r\n                    JOIN\r\n                        @SiteSequenceVersions AS SSV\r\n                    ON\r\n                        SV.VersionId = SSV.Id\r\n                    WHERE\r\n                        SV.Rank = 1 AND\r\n                        (((dbo.fn_ConvertVersionToNumber(S.PlatformVersion) < {0}) AND\r\n                          (dbo.fn_ConvertVersionToNumber(SV.Version) < SSV.PreviousTargetVersionNumber)) OR\r\n                         ((dbo.fn_ConvertVersionToNumber(S.PlatformVersion) >= {0}) AND\r\n                          (dbo.fn_ConvertVersionToNumber(SV.Version) < SSV.TargetVersionNumber))) AND\r\n                        (SSV.ApplicableWebTemplate = 0 OR SSV.ApplicableWebTemplate = W.WebTemplate)\r\n                ", new object[1] { num }));
		}
		else
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\r\n                    DECLARE @PlatformVersion as nvarchar(64)\r\n                    DECLARE @PlatformVersionInt as bigint\r\n                    SELECT TOP 1\r\n                        @PlatformVersion = S.PlatformVersion,\r\n                        @PlatformVersionInt = dbo.fn_ConvertVersionToNumber(S.PlatformVersion)\r\n                    FROM\r\n                        TVF_Sites_Id(@SiteId) AS S\r\n\r\n                    SELECT\r\n                        DISTINCT SV.WebId\r\n                    FROM\r\n                    (\r\n                        SELECT WebId, VersionId, Version, RANK() OVER (PARTITION BY SiteId, WebId, VersionId ORDER BY Id DESC) AS Rank\r\n                        FROM TVF_SiteVersions_Site(@SiteId)\r\n                    ) AS SV\r\n                    CROSS APPLY\r\n                        TVF_Webs_Id(@SiteId, SV.WebId) AS W\r\n                    JOIN\r\n                        @SiteSequenceVersions AS SSV\r\n                    ON\r\n                        SV.VersionId = SSV.Id\r\n                    WHERE\r\n                        SV.Rank = 1 AND\r\n                        (((@PlatformVersionInt < {0}) AND\r\n                          (dbo.fn_ConvertVersionToNumber(SV.Version) < SSV.PreviousTargetVersionNumber)) OR\r\n                         ((@VersionUpgrade = 1 OR @PlatformVersionInt >= {0}) AND\r\n                          (dbo.fn_ConvertVersionToNumber(SV.Version) < SSV.TargetVersionNumber))) AND\r\n                        (SSV.ApplicableWebTemplate = 0 OR SSV.ApplicableWebTemplate = W.WebTemplate)\r\n\r\n                    UNION\r\n\r\n                    SELECT TOP 1\r\n                        SV.WebId\r\n                    FROM TVF_SiteVersions_Site(@SiteId) AS SV\r\n                    JOIN\r\n                        @SiteSequenceVersions AS SSV\r\n                    ON\r\n                        SV.VersionId = SSV.Id\r\n                    WHERE\r\n                        SV.WebId = N''00000000-0000-0000-0000-000000000000'' AND\r\n                        (((@PlatformVersionInt < {0}) AND\r\n                          (dbo.fn_ConvertVersionToNumber(SV.Version) < SSV.PreviousTargetVersionNumber)) OR\r\n                         ((@VersionUpgrade = 1 OR @PlatformVersionInt >= {0}) AND\r\n                          (dbo.fn_ConvertVersionToNumber(SV.Version) < SSV.TargetVersionNumber))) AND\r\n                        (SSV.ApplicableWebTemplate = 0)\r\n                ", new object[1] { num }));
		}
		if (siteId == Guid.Empty)
		{
			stringBuilder.Append("\r\n                    SELECT\r\n                        DISTINCT S_X_SSV.SiteId\r\n                    FROM\r\n                        (SELECT DISTINCT S.Id AS SiteId, W.Id as WebId, SSV.Id FROM Sites AS S WITH (NOLOCK)\r\n                            JOIN TVF_Webs_NoLock_ALL() AS W ON W.SiteId = S.Id\r\n                            CROSS JOIN @SiteSequenceVersions AS SSV\r\n                            WHERE SSV.ApplicableWebTemplate = 0 OR SSV.ApplicableWebTemplate = W.WebTemplate) AS S_X_SSV\r\n                    LEFT OUTER JOIN\r\n                        SiteVersions AS SV\r\n                    ON\r\n                        S_X_SSV.SiteId = SV.SiteId AND\r\n                        S_X_SSV.Id = SV.VersionId AND\r\n                        (S_X_SSV.WebId = SV.WebId OR SV.WebId=''00000000-0000-0000-0000-000000000000'')\r\n                    WHERE\r\n                        SV.SiteId IS NULL OR SV.WebId IS NULL\r\n                ");
		}
		else
		{
			stringBuilder.Append("\r\n                    SELECT\r\n                        DISTINCT S_X_SSV.WebId\r\n                    FROM\r\n                        (SELECT DISTINCT W.Id as WebId, SSV.Id FROM TVF_Webs_SiteId(@SiteId) AS W\r\n                            CROSS JOIN @SiteSequenceVersions AS SSV\r\n                            WHERE SSV.ApplicableWebTemplate = 0 OR SSV.ApplicableWebTemplate = W.WebTemplate) AS S_X_SSV\r\n                    LEFT OUTER JOIN\r\n                        TVF_SiteVersions_Site(@SiteId) AS SV\r\n                    ON\r\n                        S_X_SSV.Id = SV.VersionId AND\r\n                        (S_X_SSV.WebId = SV.WebId OR SV.WebId=''00000000-0000-0000-0000-000000000000'')\r\n                    WHERE\r\n                        SV.WebId IS NULL\r\n                ");
		}
		if (siteId == Guid.Empty)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\r\n                    SELECT\r\n                        DISTINCT F.SiteId\r\n                    FROM\r\n                        Features AS F WITH (NOLOCK)\r\n                    JOIN\r\n                        @FeatureVersions AS FV\r\n                    ON\r\n                        F.FeatureId = FV.Id\r\n                    JOIN\r\n                        Sites AS S WITH (NOLOCK)\r\n                    ON\r\n                        F.SiteId = S.Id AND\r\n                        F.WebId = ''00000000-0000-0000-0000-000000000000''\r\n                    WHERE\r\n                        ((dbo.fn_ConvertVersionToNumber(S.PlatformVersion) < {0}) AND\r\n                         (dbo.fn_ConvertVersionToNumber(F.Version) < FV.PreviousTargetVersionNumber)) OR\r\n                        ((dbo.fn_ConvertVersionToNumber(S.PlatformVersion) >= {0}) AND\r\n                         (dbo.fn_ConvertVersionToNumber(F.Version) < FV.TargetVersionNumber))\r\n                    UNION\r\n                    SELECT\r\n                        DISTINCT F.SiteId\r\n                    FROM\r\n                        Features AS F WITH (NOLOCK)\r\n                    JOIN\r\n                        @FeatureVersions AS FV\r\n                    ON\r\n                        F.FeatureId = FV.Id\r\n                    JOIN\r\n                        Sites AS S WITH (NOLOCK)\r\n                    ON\r\n                        F.SiteId = S.Id\r\n                    JOIN\r\n                        Webs AS W WITH (NOLOCK)\r\n                    ON\r\n                        W.SiteId = S.Id AND\r\n                        W.Id = F.WebId\r\n                    WHERE\r\n                        ((dbo.fn_ConvertVersionToNumber(S.PlatformVersion) < {0}) AND\r\n                         (dbo.fn_ConvertVersionToNumber(F.Version) < FV.PreviousTargetVersionNumber)) OR\r\n                        ((dbo.fn_ConvertVersionToNumber(S.PlatformVersion) >= {0}) AND\r\n                         (dbo.fn_ConvertVersionToNumber(F.Version) < FV.TargetVersionNumber))\r\n                    ", new object[1] { num }));
		}
		else
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "\r\n                    SELECT\r\n                        DISTINCT F.WebId\r\n                    FROM\r\n                        TVF_Features_SiteId(@SiteId) AS F\r\n                    JOIN\r\n                        @FeatureVersions AS FV\r\n                    ON\r\n                        F.FeatureId = FV.Id\r\n                    CROSS APPLY\r\n                        TVF_Webs_Id(@SiteId, F.WebId) AS W\r\n                    WHERE\r\n                        ((@PlatformVersionInt < {0}) AND\r\n                         (dbo.fn_ConvertVersionToNumber(F.Version) < FV.PreviousTargetVersionNumber)) OR\r\n                        ((@VersionUpgrade = 1 OR @PlatformVersionInt >= {0}) AND\r\n                         (dbo.fn_ConvertVersionToNumber(F.Version) < FV.TargetVersionNumber))\r\n                    ", new object[1] { num }));
		}
		if (siteId == Guid.Empty)
		{
			stringBuilder.Append("\r\n                    SELECT\r\n                        DISTINCT S.Id\r\n                    FROM\r\n                        Sites AS S WITH (NOLOCK)\r\n                    JOIN\r\n                        Webs AS W WITH (NOLOCK)\r\n                    ON\r\n                        S.Id = W.SiteId\r\n                    JOIN\r\n                        @TemplateVersions AS TV\r\n                    ON\r\n                        TV.Id = W.WebTemplate AND\r\n                        (TV.LocaleId IS NULL OR TV.LocaleId = W.Language) AND\r\n                        TV.FromProductVersion = W.ProductVersion AND\r\n                        TV.BeginFromSchemaVersion <= W.TemplateVersion AND\r\n                        TV.EndFromSchemaVersion >= W.TemplateVersion AND\r\n                        TV.CompatibilityLevel = CAST(SUBSTRING(S.PlatformVersion, 0, CHARINDEX(''.'', S.PlatformVersion)) as int)\r\n                    ");
		}
		else
		{
			stringBuilder.Append("\r\n                    SELECT\r\n                        DISTINCT W.Id AS WebId\r\n                    FROM\r\n                        TVF_Webs_SiteId(@SiteId) AS W\r\n                    JOIN\r\n                        @TemplateVersions AS TV\r\n                    ON\r\n                        TV.Id = W.WebTemplate AND\r\n                        (TV.LocaleId IS NULL OR TV.LocaleId = W.Language) AND\r\n                        TV.FromProductVersion = W.ProductVersion AND\r\n                        TV.BeginFromSchemaVersion <= W.TemplateVersion AND\r\n                        TV.EndFromSchemaVersion >= W.TemplateVersion AND\r\n                        (@VersionUpgrade = 1 OR TV.CompatibilityLevel = CAST(SUBSTRING(@PlatformVersion, 0, CHARINDEX(''.'', @PlatformVersion)) as int))\r\n                    ");
		}
		stringBuilder.Append("'");
		if (siteId != Guid.Empty)
		{
			stringBuilder.Append(", N'@SiteId uniqueidentifier, @VersionUpgrade bit'");
			stringBuilder.Append(", @SiteId='");
			stringBuilder.Append(siteId.ToString());
			stringBuilder.Append("', @VersionUpgrade=");
			if (V2VSiteUpgrade)
			{
				stringBuilder.Append("1");
			}
			else
			{
				stringBuilder.Append("0");
			}
		}
		Log.VerboseTag(3551779u, stringBuilder.ToString());
		return stringBuilder.ToString();
	}

	private void PopulateFeaturesTable(StringBuilder sqlstr)
	{
		SPFarm local = SPFarm.Local;
		List<SPFeatureDefinition> featureDefintionList = local.FeatureDefinitions.GetFeatureDefintionList(15);
		foreach (SPFeatureDefinition item in featureDefintionList)
		{
			SPFeatureDefinition sPFeatureDefinition = null;
			try
			{
				SPFeatureScope scope = item.Scope;
				if (scope != SPFeatureScope.Site && scope != SPFeatureScope.Web)
				{
					continue;
				}
				_ = item.Version;
				goto IL_0090;
			}
			catch (SPException ex)
			{
				Log.WarningTag(3537034u, string.Format(CultureInfo.InvariantCulture, "Exception occured when querying feature with id [{0}], skipping. {1}", new object[2] { item.FeatureId, ex }));
			}
			continue;
			IL_0090:
			try
			{
				sPFeatureDefinition = local.FeatureDefinitions.GetFeatureDefinition(item.Id, 14);
				if (sPFeatureDefinition != null)
				{
					SPFeatureScope scope2 = sPFeatureDefinition.Scope;
					if (scope2 != SPFeatureScope.Site && scope2 != SPFeatureScope.Web)
					{
						continue;
					}
					_ = sPFeatureDefinition.Version;
				}
			}
			catch (SPException ex2)
			{
				Log.WarningTag(3537035u, string.Format(CultureInfo.InvariantCulture, "Exception occured when querying old feature with id [{0}], skipping. {1}", new object[2] { item.FeatureId, ex2 }));
				sPFeatureDefinition = null;
			}
			if (item != null || sPFeatureDefinition != null)
			{
				sqlstr.Append(string.Format(CultureInfo.InvariantCulture, "INSERT INTO @FeatureVersions VALUES (''{0}'', {1}, {2});", new object[3]
				{
					(item != null) ? item.Id : sPFeatureDefinition.Id,
					(item != null) ? ConvertVersionToNumber(item.Version) : 0,
					(sPFeatureDefinition != null) ? ConvertVersionToNumber(sPFeatureDefinition.Version) : 0
				}));
			}
		}
	}

	private void PopulateSequencesTable(StringBuilder sqlstr, bool siteSequence)
	{
		Type type = ((!siteSequence) ? typeof(SPWeb) : typeof(SPSite));
		List<SortedList<int, SortedList<uint, List<IUpgrader>>>> upgradersFromType = DelegateManager.GetUpgradersFromType(type);
		foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> item in upgradersFromType)
		{
			foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> item2 in item)
			{
				foreach (KeyValuePair<uint, List<IUpgrader>> item3 in item2.Value)
				{
					foreach (IUpgrader item4 in item3.Value)
					{
						Version previousTargetSchemaVersion;
						int num;
						Guid id;
						if (siteSequence)
						{
							if (!(item4 is SPSiteSequence sPSiteSequence))
							{
								Log.VerboseTag(3537036u, string.Format(CultureInfo.InvariantCulture, "This delegate [{0}] is not derived from SPSiteSequence, skipping", new object[1] { item4 }));
								continue;
							}
							previousTargetSchemaVersion = sPSiteSequence.PreviousTargetSchemaVersion;
							num = sPSiteSequence.ApplicableRootWebTemplate;
							id = sPSiteSequence.Id;
						}
						else
						{
							if (!(item4 is SPWebSequence sPWebSequence))
							{
								Log.VerboseTag(3537037u, string.Format(CultureInfo.InvariantCulture, "This delegate [{0}] is not derived from SPWebSequence, skipping", new object[1] { item4 }));
								continue;
							}
							previousTargetSchemaVersion = sPWebSequence.PreviousTargetSchemaVersion;
							num = sPWebSequence.ApplicableWebTemplate;
							id = sPWebSequence.Id;
						}
						if (!(item4 is ISchemaVersioned { TargetSchemaVersion: var targetSchemaVersion }))
						{
							Log.VerboseTag(3537038u, string.Format(CultureInfo.InvariantCulture, "This sequence [{0}] does not support Target Schema version, skipping", new object[1] { item4 }));
							continue;
						}
						if (targetSchemaVersion == null)
						{
							Log.VerboseTag(3537039u, string.Format(CultureInfo.InvariantCulture, "This sequence [{0}] does not support Target Schema version, skipping", new object[1] { item4 }));
							continue;
						}
						sqlstr.Append(string.Format(CultureInfo.InvariantCulture, "INSERT INTO @SiteSequenceVersions VALUES (''{0}'', {1}, {2}, {3}, {4});", id, num, ConvertVersionToNumber(targetSchemaVersion), (previousTargetSchemaVersion != null) ? ConvertVersionToNumber(previousTargetSchemaVersion) : 0, siteSequence ? 1 : 0));
					}
				}
			}
		}
	}

	private void PopulateTemplatesTable(StringBuilder sqlstr)
	{
		int[] array = s_CompatibilityLevels;
		foreach (int num in array)
		{
			SPXmlConfigurationManager instanceByCompatibilityLevel = SPXmlConfigurationManager.GetInstanceByCompatibilityLevel(num);
			List<SPXmlConfiguration> list = instanceByCompatibilityLevel.SelectXmlConfigurations(SPXmlConfiguration.WebTemplateUpgradeXPath);
			foreach (SPXmlConfiguration item in list)
			{
				XmlNodeList xmlNodeList = item.DocumentElement.SelectNodes(SPXmlConfiguration.WebTemplateUpgradeXPath, SPXmlConfiguration.XmlNamespaceManager);
				foreach (XmlNode item2 in xmlNodeList)
				{
					SPXmlWebTemplateConfiguration sPXmlWebTemplateConfiguration = new SPXmlWebTemplateConfiguration(item, item2);
					sqlstr.Append(string.Format(CultureInfo.InvariantCulture, "INSERT INTO @TemplateVersions VALUES ({0}, {1}, {2}, {3}, {4}, {5}); ", sPXmlWebTemplateConfiguration.ID.ToString(CultureInfo.InvariantCulture), (sPXmlWebTemplateConfiguration.LocaleId == "*") ? "NULL" : sPXmlWebTemplateConfiguration.LocaleId.ToString(CultureInfo.InvariantCulture), sPXmlWebTemplateConfiguration.FromProductVersion.ToString(CultureInfo.InvariantCulture), sPXmlWebTemplateConfiguration.BeginFromSchemaVersion.ToString(CultureInfo.InvariantCulture), sPXmlWebTemplateConfiguration.EndFromSchemaVersion.ToString(CultureInfo.InvariantCulture), num));
				}
			}
		}
	}

	internal bool NeedsUpgrade(object o, bool bRecurse)
	{
		if (o == null)
		{
			throw new ArgumentNullException();
		}
		if (!SPUtility.IsMarkedUpgradable(o))
		{
			throw new ArgumentException(SPResource.GetString("MissingUpgradableAttribute"));
		}
		if (Manager.ShouldSkipSiteUpgrade(o))
		{
			bRecurse = false;
		}
		bool flag;
		try
		{
			flag = ReflexiveCanUpgrade(o);
		}
		catch (SPUpgradeException exception)
		{
			Log.ErrorTag(3537040u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): ReflexiveCanUpgrade [{0}] failed.", new object[1] { ObjectTitle(o) }), exception);
			flag = false;
			if (!bRecurse)
			{
				throw;
			}
		}
		if (!flag)
		{
			Log.DebugTag(3537041u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Cannot upgrade [{0}].", new object[1] { ObjectTitle(o) }));
			Log.DebugTag(3537042u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Skip [{0}] NeedsUpgrade.", new object[1] { ObjectTitle(o) }));
			return true;
		}
		bool flag2 = false;
		if (Log.ShouldLog(LogLevel.Debug))
		{
			Log.DebugTag(21304150u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Getting NeedsUpgrade recursively for [{0}] and its children", new object[1] { ObjectTitle(o) }));
		}
		try
		{
			List<SortedList<int, SortedList<uint, List<IUpgrader>>>> upgraders = DelegateManager.GetUpgraders(o);
			foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> item in upgraders)
			{
				foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> item2 in item)
				{
					foreach (KeyValuePair<uint, List<IUpgrader>> item3 in item2.Value)
					{
						foreach (IUpgrader item4 in item3.Value)
						{
							if (item4.NeedsUpgrade)
							{
								if (Log.ShouldLog(LogLevel.Debug))
								{
									Log.DebugTag(3537043u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): NeedsUpgrade = true for [{0}] because of upgrader [{1}]", new object[2]
									{
										ObjectTitle(o),
										item4.GetType()
									}));
								}
								flag2 = true;
								break;
							}
						}
						if (flag2)
						{
							break;
						}
					}
					if (flag2)
					{
						break;
					}
				}
				if (flag2)
				{
					break;
				}
			}
		}
		catch (Exception exception2)
		{
			Log.ErrorTag(3537044u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): NeedsUpgrade [{0}] failed.", new object[1] { ObjectTitle(o) }), exception2);
			throw;
		}
		Log.DebugTag(3537045u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): NeedsUpgrade [{0}] returned: {1}.", new object[2]
		{
			ObjectTitle(o),
			flag2
		}));
		if (!flag2 && bRecurse)
		{
			SPTree<object> sPTree = HierarchyManager.Lookup(o);
			if (!sPTree.IsGrown)
			{
				HierarchyManager.Grow(sPTree, DelegateManager);
			}
			foreach (SPTree<object> branch in sPTree.Branches)
			{
				if (ReflexiveNeedsUpgrade(branch.Value, bRecurse))
				{
					flag2 = true;
					break;
				}
			}
		}
		return flag2;
	}

	internal void NeedsUpgradeFalse(object o)
	{
		if (o == null)
		{
			throw new ArgumentNullException();
		}
		if (!SPUtility.IsMarkedUpgradable(o))
		{
			throw new ArgumentException(SPResource.GetString("MissingUpgradableAttribute"));
		}
		if (Log.ShouldLog(LogLevel.Debug))
		{
			Log.DebugTag(21304151u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Setting NeedsUpgrade to false recursively for [{0}] and its children", new object[1] { ObjectTitle(o) }));
		}
		try
		{
			List<SortedList<int, SortedList<uint, List<IUpgrader>>>> upgraders = DelegateManager.GetUpgraders(o);
			foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> item in upgraders)
			{
				foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> item2 in item)
				{
					foreach (KeyValuePair<uint, List<IUpgrader>> item3 in item2.Value)
					{
						foreach (IUpgrader item4 in item3.Value)
						{
							if (Log.ShouldLog(LogLevel.Debug))
							{
								Log.DebugTag(21304152u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Setting NeedsUpgrade to false for [{0}], Upgrader type {1}", new object[2]
								{
									ObjectTitle(o),
									item4.GetType()
								}));
							}
							item4.NeedsUpgrade = false;
						}
					}
				}
			}
		}
		catch (Exception exception)
		{
			Log.ErrorTag(3537046u, string.Format(CultureInfo.InvariantCulture, "NeedsUpgradeFalse [{0}] failed.", new object[1] { ObjectTitle(o) }), exception);
			throw;
		}
	}

	internal void NeedsUpgradeFalsePreviousVersion(object o)
	{
		if (o == null)
		{
			throw new ArgumentNullException("o");
		}
		try
		{
			List<SortedList<int, SortedList<uint, List<IUpgrader>>>> upgraders = DelegateManager.GetUpgraders(o);
			foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> item in upgraders)
			{
				foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> item2 in item)
				{
					foreach (KeyValuePair<uint, List<IUpgrader>> item3 in item2.Value)
					{
						foreach (IUpgrader item4 in item3.Value)
						{
							if (item4 is ISchemaVersioned schemaVersioned)
							{
								Version latestTargetSchemaVersionBeforeMajorVersion = SPUtility.GetLatestTargetSchemaVersionBeforeMajorVersion(schemaVersioned.GetType(), 15);
								if (latestTargetSchemaVersionBeforeMajorVersion != null)
								{
									schemaVersioned.SchemaVersion = latestTargetSchemaVersionBeforeMajorVersion;
								}
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "Exception trying to mark Object [{0}], Type [{1}] for upgrade backwards compatibility mode\n{2}\n", new object[3]
			{
				ObjectTitle(o),
				o.GetType().Name,
				ex.ToString()
			});
			ULS.SendTraceTag(3537047u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, output);
			if (Log != null)
			{
				Log.ErrorTag(3537048u, output);
			}
			throw;
		}
	}

	internal bool NeedsSiteUpgradePreviousVersion(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		bool flag = false;
		try
		{
			List<SortedList<int, SortedList<uint, List<IUpgrader>>>> upgraders = DelegateManager.GetUpgraders(site);
			foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> item in upgraders)
			{
				foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> item2 in item)
				{
					foreach (KeyValuePair<uint, List<IUpgrader>> item3 in item2.Value)
					{
						foreach (IUpgrader item4 in item3.Value)
						{
							SPSiteSequence sPSiteSequence = item4 as SPSiteSequence;
							SPMondoSequence sPMondoSequence = item4 as SPMondoSequence;
							if (sPSiteSequence != null)
							{
								Version latestTargetSchemaVersionBeforeMajorVersion = SPUtility.GetLatestTargetSchemaVersionBeforeMajorVersion(sPSiteSequence.GetType(), 15);
								if (latestTargetSchemaVersionBeforeMajorVersion != null && sPSiteSequence.SchemaVersion < latestTargetSchemaVersionBeforeMajorVersion)
								{
									if (Log.ShouldLog(LogLevel.Debug))
									{
										Log.DebugTag(3537049u, string.Format(CultureInfo.InvariantCulture, "NeedsSiteUpgradePreviousVersion [{0}] true because of upgrader [{1}] sequence version [{2}] < [{3}].", ObjectTitle(site), item4.GetType(), sPSiteSequence.SchemaVersion, latestTargetSchemaVersionBeforeMajorVersion));
									}
									flag = true;
									break;
								}
							}
							else if (sPMondoSequence != null && sPMondoSequence.NeedsUpgrade)
							{
								if (Log.ShouldLog(LogLevel.Debug))
								{
									Log.DebugTag(3537050u, string.Format(CultureInfo.InvariantCulture, "NeedsSiteUpgradePreviousVersion [{0}] true because of mondo upgrader [{1}].", new object[2]
									{
										ObjectTitle(site),
										item4.GetType()
									}));
								}
								flag = true;
								break;
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "Exception trying to check SPSite {0} for needing upgrade in backwards compatibility mode\n{1}\n", new object[2]
			{
				site.DefaultPageUrl,
				ex.ToString()
			});
			ULS.SendTraceTag(3537051u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, output);
			if (Log != null)
			{
				Log.ErrorTag(3537052u, output);
			}
			throw;
		}
		Log.DebugTag(3537053u, string.Format(CultureInfo.InvariantCulture, "NeedsSiteUpgradePreviousVersion [{0}] returned: {1}.", new object[2]
		{
			ObjectTitle(site),
			flag
		}));
		return flag;
	}

	internal Dictionary<SPSequence, List<SPAction>> GetKnownUpgradeActionsDict()
	{
		Dictionary<SPSequence, List<SPAction>> dictionary = new Dictionary<SPSequence, List<SPAction>>();
		List<SortedList<int, SortedList<uint, List<IUpgrader>>>> allUpgraders = DelegateManager.GetAllUpgraders();
		foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> item in allUpgraders)
		{
			foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> item2 in item)
			{
				foreach (KeyValuePair<uint, List<IUpgrader>> item3 in item2.Value)
				{
					foreach (IUpgrader item4 in item3.Value)
					{
						SPSequence sPSequence = (SPSequence)item4;
						if (sPSequence != null)
						{
							if (sPSequence is SPActionSequence sPActionSequence)
							{
								dictionary[sPSequence] = sPActionSequence.ActionsInternal;
							}
							else
							{
								dictionary[sPSequence] = null;
							}
						}
					}
				}
			}
		}
		return dictionary;
	}

	internal string PreviewUpgrade()
	{
		Dictionary<SPSequence, List<SPAction>> knownUpgradeActionsDict = GetKnownUpgradeActionsDict();
		StringBuilder stringBuilder = new StringBuilder();
		string tag = "UpgradeSequence";
		string tag2 = "UpgradeAction";
		string tag3 = "Type";
		string tag4 = "ActionCount";
		string tag5 = "Name";
		string tag6 = "DevOwner";
		string tag7 = "TestOwner";
		string tag8 = "Description";
		string tag9 = "TargetSchema";
		string tag10 = "FromBuild";
		string tag11 = "ToBuild";
		EmitTag(stringBuilder, tag, singleElement: false, openElement: true, collection: true);
		foreach (KeyValuePair<SPSequence, List<SPAction>> item in knownUpgradeActionsDict)
		{
			SPSequence key = item.Key;
			List<SPAction> value = item.Value;
			EmitTag(stringBuilder, tag, singleElement: false, openElement: true, collection: false);
			EmitElement(stringBuilder, tag3, key.Type.ToString());
			EmitElement(stringBuilder, tag4, (value?.Count ?? 0).ToString(CultureInfo.InvariantCulture));
			if (value != null)
			{
				EmitTag(stringBuilder, tag2, singleElement: false, openElement: true, collection: true);
				foreach (SPAction item2 in value)
				{
					string text = "Not Available";
					string content = text;
					string content2 = text;
					EmitTag(stringBuilder, tag2, singleElement: false, openElement: true, collection: false);
					EmitElement(stringBuilder, tag5, item2.Type.ToString());
					EmitElement(stringBuilder, tag6, content);
					EmitElement(stringBuilder, tag7, content2);
					EmitElement(stringBuilder, tag8, item2.Description);
					EmitElement(stringBuilder, tag9, item2.TargetSchemaVersion.ToString());
					EmitElement(stringBuilder, tag10, (item2.FromBuildVersion == null) ? string.Empty : item2.FromBuildVersion.ToString());
					EmitElement(stringBuilder, tag11, (item2.ToBuildVersion == null) ? string.Empty : item2.ToBuildVersion.ToString());
					EmitTag(stringBuilder, tag2, singleElement: false, openElement: false, collection: false);
				}
				EmitTag(stringBuilder, tag2, singleElement: false, openElement: false, collection: true);
			}
			else
			{
				EmitTag(stringBuilder, tag2, singleElement: true, openElement: false, collection: true);
			}
			EmitTag(stringBuilder, tag, singleElement: false, openElement: false, collection: false);
		}
		EmitTag(stringBuilder, tag, singleElement: false, openElement: false, collection: true);
		return stringBuilder.ToString();
	}

	private void EmitElement(StringBuilder sb, string tag, string content)
	{
		EmitTag(sb, tag, singleElement: false, openElement: true, collection: false);
		sb.Append(SPHttpUtility.XmlValueEncode(content));
		EmitTag(sb, tag, singleElement: false, openElement: false, collection: false);
	}

	private void EmitTag(StringBuilder sb, string tag, bool singleElement, bool openElement, bool collection)
	{
		if (collection)
		{
			tag += "s";
		}
		if (singleElement)
		{
			sb.Append(string.Format(CultureInfo.InvariantCulture, "<{0}/>", new object[1] { tag }));
		}
		else if (openElement)
		{
			sb.Append(string.Format(CultureInfo.InvariantCulture, "<{0}>", new object[1] { tag }));
		}
		else
		{
			sb.Append(string.Format(CultureInfo.InvariantCulture, "</{0}>", new object[1] { tag }));
		}
	}

	private void BeginPercentageUpdate(double ratio)
	{
		if (!InActionExecution && TotalPercentage != 0)
		{
			Log.VerboseTag(3537054u, string.Format(CultureInfo.InvariantCulture, "UPGRADE PERCENTAGE: Begin Percentage Update [{0}], InActionExecution = [{1}]", new object[2] { ratio, InActionExecution }));
			PreviousPercentage = Percentage;
			CurrentPhasePercentage = ratio * (double)TotalPercentage;
			CurrentStep = 0u;
			TotalSteps = 1u;
		}
	}

	private void EndPercentageUpdate(double ratio)
	{
		Log.VerboseTag(3537055u, string.Format(CultureInfo.InvariantCulture, "UPGRADE PERCENTAGE: End Percentage Update [{0}], InActionExecution = [{1}]", new object[2] { ratio, InActionExecution }));
		if (!InActionExecution && TotalPercentage != 0)
		{
			if (Percentage > PreviousPercentage + ratio * (double)TotalPercentage)
			{
				Log.VerboseTag(3537056u, string.Format(CultureInfo.InvariantCulture, "Total Percentage mismatch [{0}], [{1}], [{2}]", new object[3] { Percentage, PreviousPercentage, ratio }));
			}
			if (CurrentPhasePercentage != ratio * (double)TotalPercentage)
			{
				Log.VerboseTag(3537057u, string.Format(CultureInfo.InvariantCulture, "Current phase Percentage mismatch [{0}], [{1}]", new object[2] { CurrentPhasePercentage, ratio }));
			}
			Percentage = PreviousPercentage + ratio * (double)TotalPercentage;
			if (Percentage > 100.0000001)
			{
				Log.VerboseTag(3537058u, string.Format(CultureInfo.InvariantCulture, "Overall percentage [{0}] is larger than 100", new object[1] { Percentage }));
				Percentage = 100.0;
			}
			ProgressUpdateEventHandlerMethod(this, new SPProgressUpdateEventArgs(ToString(), Percentage));
		}
	}

	internal void SetOverallProgressPercentage(double percentage)
	{
		Percentage = percentage;
		ProgressUpdateEventHandlerMethod(this, new SPProgressUpdateEventArgs(ToString(), Percentage));
	}

	internal void MainUpgradeStartsNow(bool farmInplaceUpgrade)
	{
		if (TotalPercentage != 0)
		{
			Log.VerboseTag(3537059u, string.Format(CultureInfo.InvariantCulture, "Main upgrade phase has already been started. Log a bug"));
		}
		if (farmInplaceUpgrade)
		{
			TotalPercentage = m_percentageMainUpgrade;
		}
		else
		{
			TotalPercentage = 100;
		}
	}

	private void PercentageFinished()
	{
		LastUpdateTime = DateTime.Now;
		CurrentObject = null;
		CurrentDelegate = null;
		CurrentStep = 0u;
		TotalSteps = 0u;
		CurrentPhasePercentage = 0.0;
		PreviousPercentage = Percentage;
		SetOverallProgressPercentage(100.0);
	}

	private void SetRootObjectRatio(SPTree<object> root)
	{
		double ratio = root.Ratio;
		if (root.Value is SPContentDatabase)
		{
			root.Ratio *= 0.3;
		}
		else
		{
			root.Ratio *= 0.05;
		}
		Log.VerboseTag(3537088u, string.Format(CultureInfo.InvariantCulture, "Assign [{0:F8}] percent of upgrade time out of [{1:F8}] to Root Object [{2}], Type = [{3}]", root.Ratio, ratio, root.Value, root.Value.GetType()));
	}

	private void SetBranchObjectRatio(SPTree<object> root, double original)
	{
		Type[] array = new Type[7]
		{
			typeof(SPServer),
			typeof(SPWebServiceInstance),
			typeof(SPWebService),
			typeof(SPWebApplication),
			typeof(SPContentDatabase),
			typeof(SPSite),
			typeof(SPWeb)
		};
		int num = 0;
		int num2 = 0;
		Type type = null;
		foreach (SPTree<object> branch in root.Branches)
		{
			Type type2 = branch.Value.GetType();
			if (type == null)
			{
				for (int i = 0; i < array.Length; i++)
				{
					if (type2 == array[i])
					{
						type = type2;
						break;
					}
				}
			}
			if (type != null && type2 == type)
			{
				num2++;
			}
			if (branch.Value is ISPTreeGraft iSPTreeGraft)
			{
				num += iSPTreeGraft.Count;
				num2 += iSPTreeGraft.Count;
			}
			num++;
		}
		foreach (SPTree<object> branch2 in root.Branches)
		{
			Type type3 = branch2.Value.GetType();
			if (type != null && num2 != num)
			{
				if (array.Contains(type3))
				{
					branch2.Ratio = (original - root.Ratio) * 0.95 / (double)num2;
					Log.VerboseTag(3537089u, string.Format(CultureInfo.InvariantCulture, "Assign [{0:F8}] percent of upgrade time out of [{1:F8}] to Branch Object [{2}], Type [{3}] as one of the {4} favored objects.", branch2.Ratio, original - root.Ratio, branch2.Value, type3, num2));
				}
				else
				{
					branch2.Ratio = (original - root.Ratio) * 0.05 / (double)(num - num2);
					Log.VerboseTag(3537090u, string.Format(CultureInfo.InvariantCulture, "Assign [{0:F8}] percent of upgrade time out of [{1:F8}] to Branch Object [{2}], Type [{3}] as one of the {4} non favored objects.", branch2.Ratio, original - root.Ratio, branch2.Value, type3, num - num2));
				}
			}
			else
			{
				branch2.Ratio = (original - root.Ratio) / (double)num;
				Log.VerboseTag(3537091u, string.Format(CultureInfo.InvariantCulture, "Assign [{0:F8}] percent of upgrade time out of [{1:F8}] to Branch Object [{2}], Type [{3}] as one of the {4} objects.", branch2.Ratio, original - root.Ratio, branch2.Value, type3, num));
			}
		}
	}

	internal void Upgrade(object o, bool bRecurse)
	{
		if (m_global)
		{
			throw new InvalidOperationException("The global session cannot be used to perform an upgrade operation.");
		}
		if (o == null)
		{
			throw new ArgumentNullException();
		}
		if (!SPUtility.IsMarkedUpgradable(o))
		{
			throw new ArgumentException(SPResource.GetString("MissingUpgradableAttribute"));
		}
		Log.DebugTag(3537092u, "Entering upgrade for [{0}]", ObjectTitle(o));
		SPChronoMeter sPChronoMeter = new SPChronoMeter(SPChronoMeter.Resolution.Seconds);
		try
		{
			if (Manager.ShouldObjectBeExcluded(o))
			{
				Log.DebugTag(8439616u, "Skipping calling CanUpgrade as Object is excluded from this upgrade session: [{0}].", ObjectTitle(o));
				bool flag = false;
			}
			else
			{
				bool flag;
				try
				{
					flag = ReflexiveCanUpgrade(o);
				}
				catch (SPUpgradeException exception)
				{
					Log.ErrorTag(3537093u, string.Format(CultureInfo.InvariantCulture, "ReflexiveCanUpgrade [{0}] failed.", new object[1] { ObjectTitle(o) }), exception);
					flag = false;
					if (!bRecurse)
					{
						throw;
					}
				}
				if (!flag)
				{
					Log.ErrorTag(3537094u, string.Format(CultureInfo.InvariantCulture, "Cannot upgrade [{0}].", new object[1] { ObjectTitle(o) }));
					Log.DebugTag(3537095u, string.Format(CultureInfo.InvariantCulture, "Skip upgrading [{0}].", new object[1] { ObjectTitle(o) }));
					return;
				}
			}
			SPTree<object> sPTree = HierarchyManager.Lookup(o);
			Log.DebugTag(3537096u, string.Format(CultureInfo.InvariantCulture, "[{0}] IsGrown={1} IsRoot={2} IsLeaf={3}.", ObjectTitle(o), sPTree.IsGrown, sPTree.IsRoot, sPTree.IsLeaf));
			try
			{
				ContextObjectStack.Push(ObjectTitle(o));
				double ratio = sPTree.Ratio;
				if (bRecurse)
				{
					SetRootObjectRatio(sPTree);
				}
				BeginPercentageUpdate(sPTree.Ratio);
				bool flag2 = false;
				if (Manager.ShouldObjectBeExcluded(o))
				{
					Log.DebugTag(6821513u, "Skipping calling NeedsUpgrade as Object is excluded from this upgrade session: [{0}].", ObjectTitle(o));
				}
				else
				{
					flag2 = ReflexiveNeedsUpgrade(o, bRecurse: false);
				}
				if (Manager.ShouldSkipSiteUpgrade(o))
				{
					Log.DebugTag(7382106u, "Object is of type Database [{0}] with SkipSiteUpgrade flag passed. Marking Recurse as False as Site Upgrade needs to be skipped.", ObjectTitle(o));
					bRecurse = false;
				}
				if (flag2)
				{
					Log.DebugTag(3537097u, string.Format(CultureInfo.InvariantCulture, "Upgrading [{0}].", new object[1] { ObjectTitle(o) }));
					try
					{
						UpdateSPObjectStatus(o);
						List<SortedList<int, SortedList<uint, List<IUpgrader>>>> upgraders = DelegateManager.GetUpgraders(o);
						if (!RunPreUpgraders(o, upgraders) || !RunUpgraders(o, upgraders) || !RunPostUpgraders(o, upgraders))
						{
							return;
						}
						ReflexiveNeedsUpgradeFalse(o);
						if (bRecurse)
						{
							HierarchyManager.Grow(sPTree, DelegateManager);
						}
					}
					catch (Exception exception2)
					{
						Log.ErrorTag(3537107u, string.Format(CultureInfo.InvariantCulture, "Upgrade [{0}] failed.", new object[1] { ObjectTitle(o) }), exception2);
						throw;
					}
					finally
					{
						Log.DebugTag(3537108u, string.Format(CultureInfo.InvariantCulture, "Elapsed time upgrading [{0}]: {1}.", new object[2]
						{
							ObjectTitle(o),
							sPChronoMeter.Elapsed
						}));
					}
				}
				else
				{
					Log.DebugTag(3537109u, string.Format(CultureInfo.InvariantCulture, "Skip upgrading as object [{0}] does not need upgrade.", new object[1] { ObjectTitle(o) }));
				}
				Invalidate(o);
				if (bRecurse)
				{
					RunRecursiveUpgrade(o, flag2, sPTree, ratio, sPChronoMeter);
					return;
				}
				EndPercentageUpdate(sPTree.Ratio);
				if (ratio > sPTree.Ratio)
				{
					BeginPercentageUpdate(ratio - sPTree.Ratio);
					EndPercentageUpdate(ratio - sPTree.Ratio);
				}
			}
			finally
			{
				ContextObjectStack.Pop();
			}
		}
		finally
		{
			Log.DebugTag(3537115u, "Exiting upgrade for [{0}].  Elapsed Time=[{1}]", ObjectTitle(o), sPChronoMeter.Elapsed);
		}
	}

	private void UpdateSPObjectStatus(object o)
	{
		SPPersistedObject obj = o as SPPersistedObject;
		if (obj == null)
		{
			return;
		}
		try
		{
			if (SPGlobal.IsSPO && (obj is SPWebApplication || obj is SPWebService))
			{
				Log.InfoTag(17052436u, string.Format(CultureInfo.InvariantCulture, "Skipping updating SPStatus for PersistedUpgradableObject: {0}. Upgrade will continue without SPStatus change to Upgrading.", new object[1] { obj.ToString() }));
				return;
			}
			SPObjectStatus status = obj.Status;
			Log.InfoTag(17052437u, string.Format(CultureInfo.InvariantCulture, "Updating state for PersistedUpgradableObject: {0}.  This object's current status is {1}. Setting it to Upgrading.", new object[2]
			{
				obj.ToString(),
				status
			}));
			obj.RunWithConcurrencyRetries(delegate
			{
				obj.Status = SPObjectStatus.Upgrading;
				obj.Update();
			});
		}
		catch (SPUpdatedConcurrencyException ex)
		{
			Log.InfoTag(17052438u, string.Format(CultureInfo.InvariantCulture, "An attempt to mark the object, {0}, as upgrading has failed with a concurrency exception.  One attempt will be made to retry the operation. Exception info: {1}", new object[2]
			{
				obj.ToString(),
				ex
			}));
			obj = obj.Farm.GetObject(obj.Id);
			obj.RunWithConcurrencyRetries(delegate
			{
				obj.Status = SPObjectStatus.Upgrading;
				obj.Update();
			});
		}
	}

	private bool RunPreUpgraders(object o, List<SortedList<int, SortedList<uint, List<IUpgrader>>>> lstClass)
	{
		uint num = 0u;
		foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> item in lstClass)
		{
			foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> item2 in item)
			{
				foreach (KeyValuePair<uint, List<IUpgrader>> item3 in item2.Value)
				{
					foreach (IUpgrader item4 in item3.Value)
					{
						try
						{
							Log.DebugTag(3537098u, "Entering IUpgrader.PreUpgrade() for upgrader [{0}] on object [{1}]", item4, ObjectTitle(o));
							item4.PreUpgrade();
							if (item4 is SPActionSequence sPActionSequence)
							{
								num += (uint)sPActionSequence.TotalSteps;
							}
						}
						catch (Exception ex)
						{
							if (item4.ContinueOnFailure)
							{
								Log.ErrorTag(3537099u, string.Format(CultureInfo.InvariantCulture, "Pre-Upgrade [{0}] failed. {1} has the ContinueOnFailure bit set. Moving on to the next object in sequence. Exception: {2}", new object[3]
								{
									ObjectTitle(o),
									item4,
									ex
								}), ex);
								return false;
							}
							throw;
						}
						finally
						{
							Log.DebugTag(3537100u, "Exiting IUpgrader.PreUpgrade() for upgrader [{0}] on object [{1}]", item4, ObjectTitle(o));
						}
					}
				}
			}
		}
		if (num != 0)
		{
			TotalSteps = num;
			Update();
		}
		return true;
	}

	private bool RunUpgraders(object o, List<SortedList<int, SortedList<uint, List<IUpgrader>>>> lstClass)
	{
		foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> item in lstClass)
		{
			foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> item2 in item)
			{
				foreach (KeyValuePair<uint, List<IUpgrader>> item3 in item2.Value)
				{
					foreach (IUpgrader item4 in item3.Value)
					{
						try
						{
							Log.DebugTag(3537101u, "Entering IUpgrader.Upgrade() for upgrader [{0}] on object [{1}]", item4, ObjectTitle(o));
							SPDelegate.Current = (SPDelegate)item4;
							item4.Upgrade();
						}
						catch (Exception ex)
						{
							if (item4.ContinueOnFailure)
							{
								Log.ErrorTag(3537102u, string.Format(CultureInfo.InvariantCulture, "Upgrade [{0}] failed. {1} has the ContinueOnFailure bit set. Moving on to the next object in sequence. Exception {2}.", new object[3]
								{
									ObjectTitle(o),
									item4,
									ex
								}), ex);
								return false;
							}
							throw;
						}
						finally
						{
							SPDelegate.Current = null;
							Log.DebugTag(3537103u, "Exiting IUpgrader.Upgrade() for upgrader [{0}] on object [{1}]", item4, ObjectTitle(o));
						}
					}
				}
			}
		}
		return true;
	}

	private bool RunPostUpgraders(object o, List<SortedList<int, SortedList<uint, List<IUpgrader>>>> lstClass)
	{
		foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> item in lstClass)
		{
			foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> item2 in item)
			{
				foreach (KeyValuePair<uint, List<IUpgrader>> item3 in item2.Value)
				{
					foreach (IUpgrader item4 in item3.Value)
					{
						try
						{
							Log.DebugTag(3537104u, "Entering IUpgrader.PostUpgrade() for upgrader [{0}] on object [{1}]", item4, ObjectTitle(o));
							item4.PostUpgrade();
						}
						catch (Exception ex)
						{
							if (item4.ContinueOnFailure)
							{
								Log.ErrorTag(3537105u, string.Format(CultureInfo.InvariantCulture, "Post-Upgrade [{0}] failed. {1} has the ContinueOnFailure bit set. Moving on to the next object in sequence. Exception: {2}", new object[3]
								{
									ObjectTitle(o),
									item4,
									ex
								}), ex);
								return false;
							}
							throw;
						}
						finally
						{
							Log.DebugTag(3537106u, "Exiting IUpgrader.PostUpgrade() for upgrader [{0}] on object [{1}]", item4, ObjectTitle(o));
						}
					}
				}
			}
		}
		return true;
	}

	private void RunRecursiveUpgrade(object o, bool bNeedsUpgrade, SPTree<object> root, double rootRatioOrg, SPChronoMeter chronoMeter)
	{
		if (root == null)
		{
			throw new ArgumentNullException("root");
		}
		try
		{
			Log.DebugTag(3537110u, "Begin processing children of [{0}] for upgrade.", ObjectTitle(o));
			int num = 0;
			do
			{
				try
				{
					if (num == 0 && !root.IsGrown)
					{
						HierarchyManager.Grow(root, DelegateManager);
					}
					else if (num > 0)
					{
						Log.DebugTag(9261072u, "Begin grafting tree for children of [{0}] for upgrade [Iteration={1}].", ObjectTitle(o), num);
						HierarchyManager.GraftTree(root, DelegateManager);
					}
				}
				catch (Exception exception)
				{
					Log.ErrorTag(3537111u, string.Format(CultureInfo.InvariantCulture, "Grow [{0}] failed.", new object[1] { ObjectTitle(root) }), exception);
					throw;
				}
				HierarchyManager.PrintBranchValues(root);
				if (num == 0 || (num == 0 && root.Graft != null) || (num == 0 && root.Value is ISPTreeGraft))
				{
					EndPercentageUpdate(root.Ratio);
				}
				int count = root.Branches.Count;
				int num2 = 0;
				if (count > 0)
				{
					SetBranchObjectRatio(root, rootRatioOrg);
					foreach (SPTree<object> branch in root.Branches)
					{
						num2++;
						Log.VerboseTag(3537112u, string.Format(CultureInfo.InvariantCulture, "Upgrading object {0} [{1}] of {2} under [{3}].", num2, ObjectTitle(branch.Value), count, ObjectTitle(o)));
						if (branch.Value is SPSite)
						{
							SiteRatio = branch.Ratio;
							BeginPercentageUpdate(SiteRatio);
						}
						ReflexiveUpgrade(branch.Value, bRecurse: true);
						if (branch.Value is SPSite)
						{
							EndPercentageUpdate(SiteRatio);
						}
					}
					if (!root.IsLeaf && bNeedsUpgrade)
					{
						Log.DebugTag(3537113u, string.Format(CultureInfo.InvariantCulture, "Elapsed time upgrading all objects under [{0}]: {1}.", new object[2]
						{
							ObjectTitle(o),
							chronoMeter.Elapsed
						}));
					}
				}
				else if (rootRatioOrg > root.Ratio)
				{
					BeginPercentageUpdate(rootRatioOrg - root.Ratio);
					EndPercentageUpdate(rootRatioOrg - root.Ratio);
				}
				num++;
			}
			while (root.Graft != null && root.Graft.CanGraft);
		}
		finally
		{
			Log.DebugTag(3537114u, "End processing children of [{0}] for upgrade.", ObjectTitle(o));
		}
	}

	internal void FinalizeUpgrade(object o, bool bRecurse)
	{
		if (m_global)
		{
			throw new InvalidOperationException("The global session cannot be used to perform an upgrade operation.");
		}
		if (o == null)
		{
			throw new ArgumentNullException();
		}
		if (!SPUtility.IsMarkedUpgradable(o))
		{
			throw new ArgumentException(SPResource.GetString("MissingUpgradableAttribute"));
		}
		SPChronoMeter sPChronoMeter = new SPChronoMeter(SPChronoMeter.Resolution.Seconds);
		if (Manager.ShouldObjectBeExcluded(o))
		{
			Log.DebugTag(8439617u, "Skipping calling CanUpgrade as Object is excluded from this upgrade session: [{0}].", ObjectTitle(o));
			bool flag = false;
		}
		else
		{
			bool flag;
			try
			{
				flag = ReflexiveCanUpgrade(o);
			}
			catch (SPUpgradeException exception)
			{
				Log.ErrorTag(3537116u, string.Format(CultureInfo.InvariantCulture, "ReflexiveCanUpgrade [{0}] failed.", new object[1] { ObjectTitle(o) }), exception);
				flag = false;
				if (!bRecurse)
				{
					throw;
				}
			}
			if (!flag)
			{
				Log.DebugTag(3537117u, string.Format(CultureInfo.InvariantCulture, "Cannot upgrade [{0}].", new object[1] { ObjectTitle(o) }));
				Log.DebugTag(3537118u, string.Format(CultureInfo.InvariantCulture, "Skip upgrading [{0}].", new object[1] { ObjectTitle(o) }));
				return;
			}
		}
		SPTree<object> sPTree = HierarchyManager.Lookup(o);
		Log.DebugTag(3537119u, string.Format(CultureInfo.InvariantCulture, "[{0}] IsGrown={1} IsRoot={2} IsLeaf={3}.", ObjectTitle(o), sPTree.IsGrown, sPTree.IsRoot, sPTree.IsLeaf));
		Log.DebugTag(3537120u, string.Format(CultureInfo.InvariantCulture, "Finalize Upgrading [{0}].", new object[1] { ObjectTitle(o) }));
		try
		{
			List<SortedList<int, SortedList<uint, List<IUpgrader>>>> upgraders = DelegateManager.GetUpgraders(o);
			foreach (SortedList<int, SortedList<uint, List<IUpgrader>>> item in upgraders)
			{
				foreach (KeyValuePair<int, SortedList<uint, List<IUpgrader>>> item2 in item)
				{
					foreach (KeyValuePair<uint, List<IUpgrader>> item3 in item2.Value)
					{
						foreach (IUpgrader item4 in item3.Value)
						{
							item4.FinalizeUpgrade();
						}
					}
				}
			}
			if (!sPTree.IsGrown)
			{
				HierarchyManager.Grow(sPTree, DelegateManager);
			}
			Invalidate(o);
		}
		catch (Exception exception2)
		{
			Log.ErrorTag(3537121u, string.Format(CultureInfo.InvariantCulture, "FinalizeUpgrade [{0}] failed.", new object[1] { ObjectTitle(o) }), exception2);
			throw;
		}
		finally
		{
			Log.DebugTag(3537122u, string.Format(CultureInfo.InvariantCulture, "Elapsed time finalize upgrading [{0}]: {1}.", new object[2]
			{
				ObjectTitle(o),
				sPChronoMeter.Elapsed
			}));
		}
		if (!bRecurse)
		{
			return;
		}
		try
		{
			if (!sPTree.IsGrown)
			{
				HierarchyManager.Grow(sPTree, DelegateManager);
			}
		}
		catch (Exception exception3)
		{
			Log.ErrorTag(3537123u, string.Format(CultureInfo.InvariantCulture, "Grow [{0}] failed.", new object[1] { ObjectTitle(sPTree) }), exception3);
			throw;
		}
		HierarchyManager.PrintBranchValues(sPTree);
		foreach (SPTree<object> branch in sPTree.Branches)
		{
			ReflexiveFinalizeUpgrade(branch.Value, bRecurse);
		}
	}

	public void Invalidate(object o)
	{
		DelegateManager.Invalidate(o);
		HierarchyManager.Invalidate(o);
	}

	internal void StopEventHandlerMethod(object sender, EventArgs args)
	{
		if (this.StopEvent != null)
		{
			this.StopEvent(this, args);
		}
	}

	internal void ProgressUpdateEventHandlerMethod(object sender, SPProgressUpdateEventArgs args)
	{
		if (args.TotalSteps != 0)
		{
			Log.VerboseTag(3538944u, "[" + args.Feature + "] Running " + args.CurrentStep + " of " + args.TotalSteps + " steps");
			LastUpdateTime = DateTime.Now;
			CurrentObject = args.Feature;
			CurrentDelegate = sender.GetType().Name;
			CurrentStep++;
			SPUpgradeSiteSession sPUpgradeSiteSession = this as SPUpgradeSiteSession;
			if (sPUpgradeSiteSession != null && sPUpgradeSiteSession.HasRootUpgradeSession)
			{
				sPUpgradeSiteSession.RootUpgradeSession.CurrentObject = CurrentObject;
				sPUpgradeSiteSession.RootUpgradeSession.CurrentDelegate = CurrentDelegate;
			}
			Log.DebugTag(3538945u, string.Format(CultureInfo.InvariantCulture, "UPGRADE PROGRESS: current object = [{0}], current sequence = [{1}], action {2} out of total {3}", CurrentObject, CurrentDelegate, CurrentStep, TotalSteps));
			Percentage = PreviousPercentage + (double)CurrentStep / (double)TotalSteps * CurrentPhasePercentage;
			if (Percentage > 100.0)
			{
				Log.VerboseTag(20533838u, string.Format(CultureInfo.InvariantCulture, "Overall percentage [{0}] is larger than 100", new object[1] { Percentage }));
				Percentage = 100.0;
			}
		}
		Log.DebugTag(3538946u, string.Format(CultureInfo.InvariantCulture, "UPGRADE PERCENTAGE: {0:F8}% done, Total Elapsed Time {1}.", new object[2] { Percentage, ElapsedTime }));
		Update();
		RefreshChronoMeter.Start();
		if (this.ProgressUpdateEvent != null)
		{
			this.ProgressUpdateEvent(sender, args);
		}
	}

	internal bool ReflexiveCanUpgrade(object o)
	{
		if (o is IUpgradable upgradable)
		{
			try
			{
				return upgradable.CanUpgrade;
			}
			catch (Exception exception)
			{
				Log.ErrorTag(3538947u, string.Format(CultureInfo.InvariantCulture, "IUpgradable.CanUpgrade [{0}] failed.", new object[1] { ObjectTitle(o) }), exception);
				return false;
			}
		}
		return CanUpgrade(o);
	}

	internal TriState ReflexiveIsBackwardsCompatible(object o, bool bRecurse)
	{
		IUpgradable2 upgradable = o as IUpgradable2;
		IEnumerable enumerable = o as IEnumerable;
		bool flag = true;
		bool flag2 = enumerable != null;
		TriState result = TriState.True;
		if (flag2)
		{
			flag = SPUtility.IsMarkedUpgradable(o);
		}
		if (flag)
		{
			try
			{
				result = upgradable?.IsBackwardsCompatible ?? IsBackwardsCompatible(o, bRecurse);
			}
			finally
			{
				DisposeObject(o);
			}
		}
		else if (flag2)
		{
			foreach (object item in enumerable)
			{
				if (item != null)
				{
					switch (ReflexiveIsBackwardsCompatible(item, bRecurse))
					{
					case TriState.NA:
						result = TriState.NA;
						goto end_IL_007f;
					case TriState.False:
						result = TriState.False;
						break;
					}
				}
				continue;
				end_IL_007f:
				break;
			}
		}
		return result;
	}

	internal bool ReflexiveNeedsUpgrade(object o, bool bRecurse)
	{
		IUpgradable upgradable = o as IUpgradable;
		IEnumerable enumerable = o as IEnumerable;
		bool flag = true;
		bool flag2 = enumerable != null;
		bool result = false;
		if (flag2)
		{
			flag = SPUtility.IsMarkedUpgradable(o);
		}
		if (flag)
		{
			try
			{
				result = ((upgradable == null || bRecurse) ? NeedsUpgrade(o, bRecurse) : upgradable.NeedsUpgrade);
			}
			finally
			{
				DisposeObject(o);
			}
		}
		else if (flag2)
		{
			foreach (object item in enumerable)
			{
				if (item != null && ReflexiveNeedsUpgrade(item, bRecurse))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private void ReflexiveNeedsUpgradeFalse(object o)
	{
		IUpgradable upgradable = o as IUpgradable;
		IUpgradable2 upgradable2 = o as IUpgradable2;
		if (upgradable != null)
		{
			upgradable.NeedsUpgrade = false;
			if (upgradable2 != null)
			{
				upgradable2.IsBackwardsCompatible = TriState.True;
			}
			Log.DebugTag(3538954u, string.Format(CultureInfo.InvariantCulture, "[{0}] NeedsUpgrade = FALSE.", new object[1] { ObjectTitle(o) }));
			SPPersistedObject sPPersistedObject = o as SPPersistedObject;
			if (sPPersistedObject != null && sPPersistedObject.PersistedStoreProvider != null)
			{
				sPPersistedObject.Uncache();
			}
		}
		else
		{
			NeedsUpgradeFalse(o);
		}
	}

	private void ReflexiveUpgrade(object o, bool bRecurse)
	{
		IUpgradable upgradable = o as IUpgradable;
		IEnumerable enumerable = o as IEnumerable;
		ICollection collection = o as ICollection;
		bool flag = true;
		bool flag2 = enumerable != null;
		bool flag3 = collection != null;
		if (flag2)
		{
			flag = SPUtility.IsMarkedUpgradable(o);
		}
		if (flag)
		{
			try
			{
				if (upgradable != null)
				{
					upgradable.Upgrade(bRecurse);
				}
				else
				{
					Upgrade(o, bRecurse);
				}
				return;
			}
			finally
			{
				DisposeObject(o);
			}
		}
		if (!flag2)
		{
			return;
		}
		if (!flag3)
		{
			throw new InvalidOperationException("upgrade framework does not support an enumerable object that is not a collection.");
		}
		int num = 0;
		int num2 = 0;
		num = collection.Count;
		double num3 = 0.0;
		SPTree<object> sPTree = HierarchyManager.Lookup(o);
		if (num > 0)
		{
			num3 = (sPTree.Ratio /= num);
			Log.VerboseTag(3538957u, string.Format(CultureInfo.InvariantCulture, "UPGRADE PERCENTAGE: Adjusting ratio on tree nodes collection, root = [{0}], Count = [{1}], Root ratio = [{2}], Ratio Adjustment = [{3}]", sPTree, num, sPTree.Ratio, num3));
		}
		else
		{
			Log.VerboseTag(3538958u, string.Format(CultureInfo.InvariantCulture, "UPGRADE PERCENTAGE: Empty collection encountered. No further upgrade needed for [{0}]. Update the percentage raio [{1}].", new object[2] { sPTree, sPTree.Ratio }));
			BeginPercentageUpdate(sPTree.Ratio);
			EndPercentageUpdate(sPTree.Ratio);
		}
		foreach (object item in enumerable)
		{
			num2++;
			if (item != null)
			{
				Log.DebugTag(3538959u, string.Format(CultureInfo.InvariantCulture, "Upgrading collection of {2}, no.{0} out of {1}.", new object[3]
				{
					num2,
					num,
					item.GetType()
				}));
				HierarchyManager.AddNextLevelObject(o, item);
				SPTree<object> sPTree2 = HierarchyManager.Lookup(item);
				sPTree2.Ratio = num3;
				ReflexiveUpgrade(item, bRecurse);
			}
		}
	}

	private void ReflexiveFinalizeUpgrade(object o, bool bRecurse)
	{
		IEnumerable enumerable = o as IEnumerable;
		bool flag = true;
		bool flag2 = enumerable != null;
		if (flag2)
		{
			flag = SPUtility.IsMarkedUpgradable(o);
		}
		if (flag)
		{
			try
			{
				FinalizeUpgrade(o, bRecurse);
				return;
			}
			finally
			{
				DisposeObject(o);
			}
		}
		if (!flag2)
		{
			return;
		}
		foreach (object item in enumerable)
		{
			if (item != null)
			{
				ReflexiveFinalizeUpgrade(item, bRecurse);
			}
		}
	}

	internal void ConsoleProgressUpdate(object sender, SPProgressUpdateEventArgs args)
	{
		try
		{
			if (_originalRow == -1)
			{
				_originalRow = Console.CursorTop;
			}
			Console.SetCursorPosition(0, _originalRow);
			string value = string.Format(CultureInfo.InvariantCulture, "{0:F2}% : {1}", new object[2] { Percentage, RootObjectTitle });
			Console.Write(value);
			Console.OpenStandardOutput().Flush();
			Thread.Sleep(50);
			if (Percentage == 100.0)
			{
				Console.WriteLine();
				Console.WriteLine(SPResource.GetString("FinalizeUpgradeTaskDisplayLabel"));
				Console.WriteLine();
			}
		}
		catch (IOException)
		{
		}
	}

	private static string SanitizeCommandLine(string input)
	{
		string[] array = input.Split(new char[4] { ' ', '"', '\'', '\t' }, StringSplitOptions.RemoveEmptyEntries);
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (flag)
			{
				stringBuilder.Append("******");
				flag = false;
			}
			else
			{
				stringBuilder.Append(text);
			}
			if (string.Compare("-password", text, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare("-pwd", text, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare("-apidpwd", text, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare("-passphrase", text, StringComparison.OrdinalIgnoreCase) == 0)
			{
				flag = true;
			}
			stringBuilder.Append(" ");
		}
		return stringBuilder.ToString();
	}

	internal virtual void IncrementErrorCount()
	{
		m_errors++;
	}

	internal virtual void IncrementWarningCount()
	{
		m_warnings++;
	}

	internal virtual void AddToErrorsList(string error)
	{
		if (ErrorList.Count <= 30)
		{
			if (ErrorList.Count == 30)
			{
				ErrorList.Add(null);
			}
			else
			{
				ErrorList.Add(TrimStackTrace(error));
			}
		}
	}

	internal string TrimStackTrace(string message)
	{
		string pattern = "(\\r\\n)?\\s+at\\s(.*?)(\\.)(.*?)\\((.*?)\\)";
		message = Regex.Replace(message, pattern, "");
		message = Regex.Replace(message, "(\\r\\n)", "");
		return message;
	}

	private void DisposeObject(object o)
	{
		if (!(o is IDisposable disposable))
		{
			return;
		}
		Log.DebugTag(3538961u, string.Format(CultureInfo.InvariantCulture, "Disposing [{0}].", new object[1] { ObjectTitle(disposable) }));
		try
		{
			if (!(o is SPConfigurationDatabase))
			{
				disposable.Dispose();
			}
		}
		catch (Exception ex)
		{
			Log.WarningTag(3538962u, ex.ToString());
		}
	}
}
