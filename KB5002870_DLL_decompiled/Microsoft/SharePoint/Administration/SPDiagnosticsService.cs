using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Security;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.AdministrationOperation;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Diagnostics.Eventing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Win32;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

[Guid("CB4D9DFD-60CF-4d6a-8615-F8A8448452CB")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPDiagnosticsService : SPDiagnosticsServiceBase, IDiagnosticsManager
{
	internal class LegacyDiagnosticsWrapper : SPDiagnosticsServiceBase
	{
		private IDiagnosticsManager m_legacyManager;

		internal LegacyDiagnosticsWrapper(IDiagnosticsManager legacyManager)
		{
			SPPersistedObject sPPersistedObject = legacyManager as SPPersistedObject;
			if (sPPersistedObject == null)
			{
				throw new ArgumentOutOfRangeException("legacyManager");
			}
			m_legacyManager = legacyManager;
			base.Id = sPPersistedObject.Id;
		}

		protected override IEnumerable<SPDiagnosticsArea> ProvideAreas()
		{
			List<SPDiagnosticsCategory> categories = new List<SPDiagnosticsCategory>();
			foreach (IDiagnosticsLevel item in m_legacyManager.GetItems())
			{
				TraceSeverity traceSeverity = item.TraceSeverity;
				EventSeverity eventSeverity = item.EventSeverity;
				m_legacyManager.ResetItem(item);
				TraceSeverity traceSeverity2 = item.TraceSeverity;
				EventSeverity eventSeverity2 = item.EventSeverity;
				item.TraceSeverity = traceSeverity;
				item.EventSeverity = eventSeverity;
				SPDiagnosticsCategory sPDiagnosticsCategory = new SPDiagnosticsCategory(item.Id, item.Name, traceSeverity2, eventSeverity2, 0u, 0u, item.Hidden, shadow: false);
				sPDiagnosticsCategory.TraceSeverity = traceSeverity;
				sPDiagnosticsCategory.EventSeverity = eventSeverity;
				categories.Add(sPDiagnosticsCategory);
			}
			string typeName = m_legacyManager.GetType().Name;
			yield return new SPDiagnosticsArea("LegacyArea", SPResource.GetString("metrics_AreaUnknown", typeName), 0u, 0u, hidden: false, categories);
		}

		public override void Update()
		{
			foreach (SPDiagnosticsCategory category in base.Areas["LegacyArea"].Categories)
			{
				IDiagnosticsLevel item = m_legacyManager.GetItem(category.Name);
				item.TraceSeverity = category.TraceSeverity;
				item.EventSeverity = category.EventSeverity;
			}
			m_legacyManager.Update();
		}
	}

	private class DiagnosticsLevel : SPAutoSerializingObject
	{
	}

	private static class NativeMethods
	{
		public const uint EventSecurityAddDACL = 2u;

		public const uint WMIGUID_QUERY = 1u;

		public const uint WMIGUID_SET = 2u;

		public const uint WMIGUID_NOTIFICATION = 4u;

		public const uint WMIGUID_READ_DESCRIPTION = 8u;

		public const uint WMIGUID_EXECUTE = 16u;

		public const uint TRACELOG_CREATE_REALTIME = 32u;

		public const uint TRACELOG_CREATE_ONDISK = 64u;

		public const uint TRACELOG_GUID_ENABLE = 128u;

		public const uint TRACELOG_ACCESS_KERNEL_LOGGER = 256u;

		public const uint TRACELOG_LOG_EVENT = 512u;

		public const uint TRACELOG_ACCESS_REALTIME = 1024u;

		public const uint TRACELOG_REGISTER_GUIDS = 2048u;

		public const uint SYNCHRONIZE = 1048576u;

		public const uint STANDARD_RIGHTS_READ = 131072u;

		public const uint WMIGUID_ALL_ACCESS = 1183743u;

		public const uint ERROR_SUCCESS = 0u;

		[DllImport("advapi32.dll")]
		public static extern uint EventAccessControl(ref Guid guid, uint operation, byte[] sid, uint rights, [MarshalAs(UnmanagedType.Bool)] bool AllowOrDeny);
	}

	[Guid("CC25E8E0-FC4D-4629-B574-55E066309037")]
	private class DiagnosticsServiceTimerJobDefinition : SPJobDefinition
	{
		public override string Description => SPResource.GetString("DiagnosticsServiceJobDescription");

		public override string DisplayName => SPResource.GetString("DiagnosticsServiceJobTitle");

		public DiagnosticsServiceTimerJobDefinition()
		{
		}

		public DiagnosticsServiceTimerJobDefinition(string name, SPService service)
			: base(name, service, null, SPJobLockType.None)
		{
		}

		public override void Execute(Guid targetInstanceId)
		{
			ULS.SendTraceTag(1664186166u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Executing {0} timer job", GetType());
			SPDiagnosticsService local = Local;
			EnsureLogDirectory(local.LogLocation);
			PushToRegistry(local, skipLogLocation: false);
		}
	}

	private const string s_RegDaysToKeepLogs = "DaysToKeepLogs";

	private const string s_RegLogMaxDiskSpaceUsageEnabled = "LogMaxDiskSpaceUsageEnabled";

	private const string s_RegLogDiskSpaceUsageGB = "LogDiskSpaceUsageGB";

	private const string s_RegLogCutInterval = "LogCutInterval";

	private const string s_RegFloodProtectionEnabled = "FloodProtectionEnabled";

	private const string s_RegFloodProtectionThreshold = "FloodProtectionThreshold";

	private const string s_RegFloodProtectionTriggerPeriod = "FloodProtectionTriggerPeriod";

	private const string s_RegFloodProtectionQuietPeriod = "FloodProtectionQuietPeriod";

	private const string s_RegFloodProtectionNotifyInterval = "FloodProtectionNotifyInterval";

	private const string s_RegWatsonEnabled = "WatsonEnabled";

	private const string s_RegWatsonRCDownloadEnabled = "DownloadErrorReportingUpdates";

	private const string s_RegEventThresholds = "EventThreshold";

	private const string s_RegTraceThresholds = "TraceThreshold";

	private const string s_RegAllowLegacyTraceProviders = "AllowLegacyTraceProviders";

	private const string s_RegSqmEnabled = "QMEnable";

	private const string s_RegSqmUID = "UID";

	private const string s_DiagnosticsSubkey = "Diagnostics";

	private const string s_WerReportingQueuePath = "Microsoft\\Windows\\Wer\\ReportQueue";

	private const string s_WerReportingArchivePath = "Microsoft\\Windows\\Wer\\ReportArchive";

	private const string s_WorkerProcessGroup = "WSS_WPG";

	private const string s_WSSAdminGroup = "WSS_ADMIN_WPG";

	private const string s_WSSRestrictedGroup = "WSS_RESTRICTED_WPG_V4";

	private const string s_RegWinEvtKey = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\WINEVT\\Publishers\\{0:B}";

	private const string s_RegWinEvtValue = "MessageFileName";

	private const int s_LogCutIntervalMin = 1;

	private const int s_LogCutIntervalMax = 1440;

	private const int s_DaysToKeepLogsMin = 1;

	private const int s_DaysToKeepLogsMax = 366;

	private const int s_LogDiskSpaceUsageGBMin = 1;

	private const int s_LogDiskSpaceUsageGBMax = 1000;

	private const bool DEFAULT_FLOOD_PROTECTION_ENABLED = true;

	private const int MAX_SPAM_THRESHOLD = 100;

	private const int MAX_TIMESPAN_FOR_FLOODING_SETTING = 1440;

	private const int DEFAULT_FLOOD_PROTECTION_THRESHOLD = 5;

	private const int DEFAULT_FLOOD_PROTECTION_TRIGGER_PERIOD = 2;

	private const int DEFAULT_FLOOD_PROTECTION_QUIET_PERIOD = 2;

	private const int DEFAULT_FLOOD_PROTECTION_NOTIFY_INTERVAL = 5;

	private const bool DEFAULT_LOG_MAX_DISK_SPACE_USAGE_ENABLED = false;

	private const int DEFAULT_LOG_DISK_SPACE_USAGE_GB = 1000;

	private const int DEFAULT_DAYS_TO_KEEP_LOGS = 14;

	private const int DEFAULT_LOG_CUT_INTERVAL = 30;

	private const int DEFAULT_SCRIPT_ERROR_REPORTING_DELAY = 60;

	private const bool DEFAULT_SCRIPT_ERROR_REPORTING_REQUIRE_AUTH = true;

	private const bool DEFAULT_ALLOW_LEGACY_TRACE_PROVIDERS = false;

	internal const int LOGPATHMAXLENGTH = 224;

	private const string s_RegKeyRoot = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS";

	private const string s_RegLogfileLocation = "LogDir";

	private static int MAX_THROTTLLING_CONFIG_SIZE = 8192;

	private static object s_lock = new object();

	private static bool REPORTING_DEFAULT_SETTING = false;

	private static bool SQMQOS_DEFAULT_SETTING = false;

	private static bool SQMRUM_DEFAULT_SETTING = true;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private string m_LogLocation = "";

	[Persisted]
	private int m_LogsToKeep;

	[Persisted]
	private int m_DaysToKeepLogs = 14;

	[Persisted]
	private bool m_LogMaxDiskSpaceUsageEnabled;

	[Persisted]
	private int m_LogDiskSpaceUsageGB = 1000;

	[Persisted]
	private int m_LogCutInterval = 30;

	[Persisted]
	private bool m_EventLogFloodProtectionEnabled = true;

	[Persisted]
	private int m_EventLogFloodProtectionThreshold = 5;

	[Persisted]
	private int m_EventLogFloodProtectionTriggerPeriod = 2;

	[Persisted]
	private int m_EventLogFloodProtectionQuietPeriod = 2;

	[Persisted]
	private int m_EventLogFloodProtectionNotifyInterval = 5;

	[Persisted]
	private int m_ScriptErrorReportingDelay = 60;

	[Persisted]
	private bool m_ScriptErrorReportingRequireAuth = true;

	[Persisted]
	private bool m_ScriptErrorReportingEnabled = REPORTING_DEFAULT_SETTING;

	[Persisted]
	private bool m_AllowLegacyTraceProviders;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private bool m_SqmEnabled = REPORTING_DEFAULT_SETTING;

	[Persisted]
	private bool m_SqmQoSEnabled = SQMQOS_DEFAULT_SETTING;

	[Persisted]
	private bool m_SqmQoSExtractionEnabled = SQMQOS_DEFAULT_SETTING;

	[Persisted]
	private Dictionary<uint, string> m_SqmQoSExtractCriterias = new Dictionary<uint, string>();

	[Persisted]
	private bool m_SqmRUMEnabled = SQMRUM_DEFAULT_SETTING;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private string m_TelemetryEmail;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private bool m_TelemetryEnabled = REPORTING_DEFAULT_SETTING;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private bool m_WatsonEnabled = REPORTING_DEFAULT_SETTING;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private bool m_DownloadErrorReportingUpdates = REPORTING_DEFAULT_SETTING;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private bool m_ErrorReportingAutomaticUpload = REPORTING_DEFAULT_SETTING;

	private bool m_IsErrorReportingAutomaticUploadChanged;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private bool m_AppAnalyticsAutomaticUpload;

	[Persisted(PersistedAttributeMergeType.NonMerge)]
	private bool m_CEIPandWatsonPopupSeen;

	private bool m_IsLogsKeepChanged;

	private bool m_IsDaysToKeepLogsChanged;

	private static readonly Guid s_EventPublisher = new Guid("6fb7e0cd-52e7-47dd-997a-241563931fc2");

	public static string UlsCapSid => "S-1-15-3-3360988622-3069885210";

	protected override string ResourceDll => GetResourceDllFromProviderGuid(s_EventPublisher);

	public string LogLocation
	{
		get
		{
			return m_LogLocation;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!SPUtilityInternal.IsLogLocationValid(value, 224))
			{
				throw new ArgumentException(SPResource.GetString("InvalidDirectoryName"));
			}
			m_LogLocation = value;
		}
	}

	public int DaysToKeepLogs
	{
		get
		{
			if (m_DaysToKeepLogs < 1 || m_DaysToKeepLogs > 366)
			{
				return 14;
			}
			return m_DaysToKeepLogs;
		}
		set
		{
			if (value < 1 || value > 366)
			{
				throw new SPException(SPResource.GetString("ValueOutOfRange", "DaysToKeepLogs", 1, 366));
			}
			if (m_IsLogsKeepChanged)
			{
				throw new SPException(SPResource.GetString("ExclusiveArgs", "LogsToKeep, DaysToKeepLogs"));
			}
			m_LogsToKeep = LogsToKeep;
			m_DaysToKeepLogs = value;
			m_IsDaysToKeepLogsChanged = true;
		}
	}

	[Obsolete("Please use DaysToKeepLogs property instead.")]
	public int LogsToKeep
	{
		get
		{
			return (int)Math.Floor((double)(DaysToKeepLogs * 24 * 60) / (double)LogCutInterval);
		}
		set
		{
			if (m_IsDaysToKeepLogsChanged)
			{
				throw new SPException(SPResource.GetString("ExclusiveArgs", "LogsToKeep, DaysToKeepLogs"));
			}
			m_IsLogsKeepChanged = false;
			DaysToKeepLogs = (int)Math.Ceiling((double)(value * LogCutInterval) / 1440.0);
			m_IsLogsKeepChanged = true;
			m_IsDaysToKeepLogsChanged = false;
		}
	}

	internal int LogsToKeepInternal => m_LogsToKeep;

	public int LogCutInterval
	{
		get
		{
			if (m_LogCutInterval < 1 || m_LogCutInterval > 1440)
			{
				return 30;
			}
			return m_LogCutInterval;
		}
		set
		{
			if (value < 1 || value > 1440)
			{
				throw new SPException(SPResource.GetString("ValueOutOfRange", "LogCutInterval", 1, 1440));
			}
			m_LogCutInterval = value;
		}
	}

	public bool LogMaxDiskSpaceUsageEnabled
	{
		get
		{
			return m_LogMaxDiskSpaceUsageEnabled;
		}
		set
		{
			m_LogMaxDiskSpaceUsageEnabled = value;
		}
	}

	public int LogDiskSpaceUsageGB
	{
		get
		{
			if (m_LogDiskSpaceUsageGB < 1 || m_LogDiskSpaceUsageGB > 1000)
			{
				return 1000;
			}
			return m_LogDiskSpaceUsageGB;
		}
		set
		{
			if (value < 1 || value > 1000)
			{
				throw new SPException(SPResource.GetString("ValueOutOfRange", "LogDiskSpaceUsageGB", 1, 1000));
			}
			m_LogDiskSpaceUsageGB = value;
		}
	}

	public bool EventLogFloodProtectionEnabled
	{
		get
		{
			return m_EventLogFloodProtectionEnabled;
		}
		set
		{
			m_EventLogFloodProtectionEnabled = value;
		}
	}

	public int EventLogFloodProtectionThreshold
	{
		get
		{
			return m_EventLogFloodProtectionThreshold;
		}
		set
		{
			if (value < 1 || value > 100)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_EventLogFloodProtectionThreshold = value;
		}
	}

	public int EventLogFloodProtectionTriggerPeriod
	{
		get
		{
			return m_EventLogFloodProtectionTriggerPeriod;
		}
		set
		{
			if (value < 1 || value > 1440)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_EventLogFloodProtectionTriggerPeriod = value;
		}
	}

	public int EventLogFloodProtectionQuietPeriod
	{
		get
		{
			return m_EventLogFloodProtectionQuietPeriod;
		}
		set
		{
			if (value < 1 || value > 1440)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_EventLogFloodProtectionQuietPeriod = value;
		}
	}

	public int EventLogFloodProtectionNotifyInterval
	{
		get
		{
			return m_EventLogFloodProtectionNotifyInterval;
		}
		set
		{
			if (value < 1 || value > 1440)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_EventLogFloodProtectionNotifyInterval = value;
		}
	}

	public int ScriptErrorReportingDelay
	{
		get
		{
			return m_ScriptErrorReportingDelay;
		}
		set
		{
			if (value < 0 || value > 1440)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			m_ScriptErrorReportingDelay = value;
		}
	}

	public bool ScriptErrorReportingRequireAuth
	{
		get
		{
			return m_ScriptErrorReportingRequireAuth;
		}
		set
		{
			m_ScriptErrorReportingRequireAuth = value;
		}
	}

	public bool ScriptErrorReportingEnabled
	{
		get
		{
			return m_ScriptErrorReportingEnabled;
		}
		set
		{
			m_ScriptErrorReportingEnabled = value;
		}
	}

	public bool AllowLegacyTraceProviders
	{
		get
		{
			return m_AllowLegacyTraceProviders;
		}
		set
		{
			m_AllowLegacyTraceProviders = value;
		}
	}

	internal bool CEIPandWatsonPopupSeen
	{
		get
		{
			return m_CEIPandWatsonPopupSeen;
		}
		set
		{
			m_CEIPandWatsonPopupSeen = value;
		}
	}

	public bool ErrorReportingEnabled
	{
		get
		{
			return m_WatsonEnabled;
		}
		set
		{
			m_WatsonEnabled = value;
		}
	}

	public bool DownloadErrorReportingUpdates
	{
		get
		{
			return m_DownloadErrorReportingUpdates;
		}
		set
		{
			m_DownloadErrorReportingUpdates = value;
		}
	}

	public bool ErrorReportingAutomaticUpload
	{
		get
		{
			return m_ErrorReportingAutomaticUpload;
		}
		set
		{
			if (m_ErrorReportingAutomaticUpload != value)
			{
				m_IsErrorReportingAutomaticUploadChanged = true;
			}
			m_ErrorReportingAutomaticUpload = value;
		}
	}

	public bool AppAnalyticsAutomaticUpload
	{
		get
		{
			return m_AppAnalyticsAutomaticUpload;
		}
		set
		{
			m_AppAnalyticsAutomaticUpload = value;
		}
	}

	public bool CEIPEnabled
	{
		get
		{
			return m_SqmEnabled;
		}
		set
		{
			m_SqmEnabled = value;
		}
	}

	public bool FarmTelemetryEnabled
	{
		get
		{
			return m_TelemetryEnabled;
		}
		private set
		{
			m_TelemetryEnabled = value;
		}
	}

	public string FarmTelemetryEmailAddress
	{
		get
		{
			return m_TelemetryEmail;
		}
		private set
		{
			m_TelemetryEmail = value;
		}
	}

	public bool CEIPQoSEnabled
	{
		get
		{
			return m_SqmQoSEnabled;
		}
		set
		{
			m_SqmQoSEnabled = value;
		}
	}

	public bool CEIPQoSExtractionEnabled
	{
		get
		{
			return m_SqmQoSExtractionEnabled;
		}
		set
		{
			m_SqmQoSExtractionEnabled = value;
		}
	}

	public Dictionary<uint, string> CEIPQoSExtractCriterias => m_SqmQoSExtractCriterias;

	public bool ClientPerformanceMeasurementEnabled
	{
		get
		{
			return m_SqmRUMEnabled;
		}
		set
		{
			m_SqmRUMEnabled = value;
		}
	}

	public override bool Hidden => true;

	public static SPDiagnosticsService Local => SPDiagnosticsServiceBase.GetLocal<SPDiagnosticsService>();

	public override string TypeName => SPResource.GetString("SPDiagnosticsServiceTypeName");

	public override string Description => SPResource.GetString("SPDiagnosticsServiceDescription");

	internal static void InitSPDiagnosticsServiceFromRegistry(SPDiagnosticsService service)
	{
		if (service == null)
		{
			throw new ArgumentNullException("service");
		}
		using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS", writable: false);
		if (registryKey == null)
		{
			return;
		}
		object value = registryKey.GetValue("LogDir");
		string text = value as string;
		if (text != null)
		{
			string text2 = Environment.ExpandEnvironmentVariables("%CommonProgramFiles%");
			if (text.IndexOf(text2, StringComparison.OrdinalIgnoreCase) == 0)
			{
				text = "%CommonProgramFiles%" + text.Substring(text2.Length);
			}
			service.LogLocation = text;
		}
		value = registryKey.GetValue("DaysToKeepLogs");
		if (value is int)
		{
			service.DaysToKeepLogs = (int)value;
		}
		value = registryKey.GetValue("LogMaxDiskSpaceUsageEnabled");
		if (value is int)
		{
			service.LogMaxDiskSpaceUsageEnabled = (int)value != 0;
		}
		value = registryKey.GetValue("LogDiskSpaceUsageGB");
		if (value is int)
		{
			service.LogDiskSpaceUsageGB = (int)value;
		}
		value = registryKey.GetValue("LogCutInterval");
		if (value is int)
		{
			service.LogCutInterval = (int)value;
		}
		value = registryKey.GetValue("FloodProtectionEnabled");
		if (value is bool)
		{
			service.EventLogFloodProtectionEnabled = (bool)value;
		}
		value = registryKey.GetValue("FloodProtectionThreshold");
		if (value is int)
		{
			service.EventLogFloodProtectionThreshold = (int)value;
		}
		value = registryKey.GetValue("FloodProtectionTriggerPeriod");
		if (value is int)
		{
			service.EventLogFloodProtectionTriggerPeriod = (int)value;
		}
		value = registryKey.GetValue("FloodProtectionQuietPeriod");
		if (value is int)
		{
			service.EventLogFloodProtectionQuietPeriod = (int)value;
		}
		value = registryKey.GetValue("FloodProtectionNotifyInterval");
		if (value is int)
		{
			service.EventLogFloodProtectionNotifyInterval = (int)value;
		}
		value = registryKey.GetValue("WatsonEnabled");
		if (value is int)
		{
			service.ErrorReportingEnabled = (int)value != 0;
		}
		value = registryKey.GetValue("DownloadErrorReportingUpdates");
		if (value is int)
		{
			service.DownloadErrorReportingUpdates = (int)value != 0;
		}
		using RegistryKey registryKey2 = registryKey.OpenSubKey("Diagnostics", writable: false);
		if (registryKey2 != null)
		{
			value = registryKey2.GetValue("QMEnable");
			if (value is int)
			{
				service.CEIPEnabled = (int)value != 0;
			}
		}
	}

	internal void SetWSSThrottleDefaults()
	{
		SetAll(TraceSeverity.Verbose, EventSeverity.Verbose);
		foreach (SPDiagnosticsArea area in base.Areas)
		{
			foreach (SPDiagnosticsCategory category in area.Categories)
			{
				if (category.Hidden)
				{
					category.EventSeverity = category.DefaultEventSeverity;
					category.TraceSeverity = category.DefaultTraceSeverity;
				}
			}
		}
	}

	internal static SPDiagnosticsServiceBase GetDiagnosticsService(SPFarm farm, Guid managerId)
	{
		object obj = farm.GetObject(managerId);
		if (obj == null)
		{
			return null;
		}
		SPDiagnosticsServiceBase sPDiagnosticsServiceBase = obj as SPDiagnosticsServiceBase;
		if (sPDiagnosticsServiceBase != null)
		{
			return sPDiagnosticsServiceBase;
		}
		if (obj is IDiagnosticsManager legacyManager)
		{
			return new LegacyDiagnosticsWrapper(legacyManager);
		}
		return null;
	}

	internal static IEnumerable<SPDiagnosticsServiceBase> GetAllDiagnosticsServices(SPFarm farm)
	{
		foreach (SPService service in farm.Services)
		{
			SPDiagnosticsServiceBase diagnosticsService = service as SPDiagnosticsServiceBase;
			if (diagnosticsService != null)
			{
				yield return diagnosticsService;
			}
			else if (service is IDiagnosticsManager manager)
			{
				yield return new LegacyDiagnosticsWrapper(manager);
			}
		}
	}

	public SPDiagnosticsService()
	{
	}

	public SPDiagnosticsService(string name, SPFarm parent)
		: base(name, parent)
	{
		InitSPDiagnosticsServiceFromRegistry(this);
		AutoProvision = true;
	}

	private static string GetResourceDllFromProviderGuid(Guid eventPublisher)
	{
		string keyName = string.Format(CultureInfo.InvariantCulture, "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\WINEVT\\Publishers\\{0:B}", new object[1] { eventPublisher });
		return Registry.GetValue(keyName, "MessageFileName", null) as string;
	}

	public void EnableFarmTelemetry(string emailAddress)
	{
		MailAddress mailAddress = new MailAddress(emailAddress);
		FarmTelemetryEmailAddress = mailAddress.Address;
		FarmTelemetryEnabled = true;
		CEIPEnabled = true;
	}

	public void DisableFarmTelemetry()
	{
		FarmTelemetryEmailAddress = null;
		FarmTelemetryEnabled = false;
		CEIPEnabled = false;
	}

	public static SPDiagnosticsService LocalToFarm(SPFarm farm)
	{
		return SPDiagnosticsServiceBase.GetLocalToFarm<SPDiagnosticsService>(farm);
	}

	public override void Update()
	{
		ULS.SendTraceTag(1664185977u, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "In {0}.Update", GetType());
		base.Update();
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			EnsureLogDirectory(LogLocation);
			PushToRegistry(this, skipLogLocation: false);
			if (base.Farm.TimerService.Instances.Count > 1)
			{
				CreateTimerJob();
			}
		}
		else
		{
			PushToRegistry(this, skipLogLocation: true);
			CreateTimerJob();
		}
		if (m_IsErrorReportingAutomaticUploadChanged)
		{
			CreateWatsonOptInJob(null);
			m_IsErrorReportingAutomaticUploadChanged = false;
		}
		m_IsLogsKeepChanged = false;
		m_IsDaysToKeepLogsChanged = false;
		foreach (SPService service in base.Farm.Services)
		{
			if ((service is IDiagnosticsManager || service is SPDiagnosticsServiceBase) && service.Id != base.Id)
			{
				service.Update();
			}
		}
		SPGCHelper.GCCollect(TaggingUtilities.ReserveTag(24381522u), ULSCat.msoulscat_ULS, GC.MaxGeneration, GCCollectionMode.Forced);
		ULS.SendTraceTag(1664185978u, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "Leaving {0}.Update", GetType());
	}

	private void ConstructEventTraceConfig(byte[] traceConfig, byte[] eventConfig, IList<SPDiagnosticsServiceBase> diagnosticsServices)
	{
		Dictionary<ushort, IDictionary<ushort, SPDiagnosticsCategory>> dictionary = new Dictionary<ushort, IDictionary<ushort, SPDiagnosticsCategory>>();
		Dictionary<ushort, ushort> dictionary2 = new Dictionary<ushort, ushort>();
		bool flag = false;
		foreach (SPDiagnosticsServiceBase diagnosticsService in diagnosticsServices)
		{
			foreach (SPDiagnosticsArea area in diagnosticsService.Areas)
			{
				foreach (SPDiagnosticsCategory category in area.Categories)
				{
					ULS.SendTraceTag(4577363u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Setting area '{0}', category '{1}' for service '{2}'({3}) trace level to '{4}'.", area.Name, category.Name, diagnosticsService.TypeName, diagnosticsService.GetType().ToString(), category.TraceSeverity.ToString());
					if (category.Id == uint.MaxValue && string.Compare(category.Name, "Unknown", StringComparison.OrdinalIgnoreCase) == 0)
					{
						traceConfig[0] = (byte)TraceSeverityToULSTraceSeverity(category.TraceSeverity);
						eventConfig[0] = (byte)EventSeverityToULSEventSeverity(category.EventSeverity);
						flag = true;
						continue;
					}
					uint id = category.Id;
					ushort key = (ushort)((id & 0xFFFF000) >> 12);
					ushort num = (ushort)(id & 0xFFF);
					if (!dictionary.ContainsKey(key))
					{
						dictionary[key] = new Dictionary<ushort, SPDiagnosticsCategory>();
						dictionary2[key] = num;
					}
					if (num > dictionary2[key])
					{
						dictionary2[key] = num;
					}
					dictionary[key].Add(num, category);
				}
			}
		}
		if (!flag)
		{
			traceConfig[0] = (byte)TraceSeverityToULSTraceSeverity(TraceSeverity.Verbose);
			eventConfig[0] = (byte)EventSeverityToULSEventSeverity(EventSeverity.Verbose);
		}
		int num2 = 1;
		foreach (ushort key2 in dictionary.Keys)
		{
			if (num2 >= MAX_THROTTLLING_CONFIG_SIZE - 4)
			{
				ULS.SendTraceTag(1664186160u, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Throttling config max size exceeded.");
				break;
			}
			traceConfig[num2] = (byte)(key2 & 0xFF);
			eventConfig[num2] = traceConfig[num2];
			num2++;
			traceConfig[num2] = (byte)((key2 & 0xFF00) >> 8);
			eventConfig[num2] = traceConfig[num2];
			num2++;
			ushort num3 = (ushort)(dictionary2[key2] + 1);
			traceConfig[num2] = (byte)(num3 & 0xFF);
			eventConfig[num2] = traceConfig[num2];
			num2++;
			traceConfig[num2] = (byte)((num3 & 0xFF00) >> 8);
			eventConfig[num2] = traceConfig[num2];
			num2++;
			if (num2 >= MAX_THROTTLLING_CONFIG_SIZE - num3)
			{
				ULS.SendTraceTag(1664186161u, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Throttling config max size exceeded.");
				break;
			}
			IDictionary<ushort, SPDiagnosticsCategory> dictionary3 = dictionary[key2];
			for (ushort num4 = 0; num4 < num3; num4++)
			{
				if (dictionary3.ContainsKey(num4))
				{
					SPDiagnosticsCategory sPDiagnosticsCategory = dictionary3[num4];
					traceConfig[num2] = (byte)TraceSeverityToULSTraceSeverity(sPDiagnosticsCategory.TraceSeverity);
					eventConfig[num2] = (byte)EventSeverityToULSEventSeverity(sPDiagnosticsCategory.EventSeverity);
				}
				else
				{
					traceConfig[num2] = 0;
					eventConfig[num2] = 0;
				}
				num2++;
			}
		}
	}

	private static ULSEventSeverity EventSeverityToULSEventSeverity(EventSeverity sev)
	{
		switch (sev)
		{
		case EventSeverity.None:
			return (ULSEventSeverity)0;
		case EventSeverity.ErrorServiceUnavailable:
		case EventSeverity.ErrorSecurityBreach:
		case EventSeverity.ErrorCritical:
			return ULSEventSeverity.Critical;
		case EventSeverity.Error:
			return ULSEventSeverity.Error;
		case EventSeverity.Warning:
		case EventSeverity.FailureAudit:
			return ULSEventSeverity.Warning;
		case EventSeverity.SuccessAudit:
		case EventSeverity.Information:
			return ULSEventSeverity.Informational;
		default:
			return ULSEventSeverity.Verbose;
		}
	}

	internal static ULSTraceLevel TraceSeverityToULSTraceSeverity(TraceSeverity traceSeverity)
	{
		return traceSeverity switch
		{
			TraceSeverity.None => (ULSTraceLevel)0, 
			TraceSeverity.Unexpected => ULSTraceLevel.Unexpected, 
			TraceSeverity.Monitorable => ULSTraceLevel.Monitorable, 
			TraceSeverity.High => ULSTraceLevel.High, 
			TraceSeverity.Medium => ULSTraceLevel.Medium, 
			TraceSeverity.Verbose => ULSTraceLevel.Verbose, 
			TraceSeverity.VerboseEx => ULSTraceLevel.VerboseEx, 
			_ => ULSTraceLevel.Verbose, 
		};
	}

	public void CreateTimerJob()
	{
		lock (s_lock)
		{
			if (base.Farm.WasJustCreated)
			{
				return;
			}
			bool flag = false;
			int num = 0;
			while (!flag)
			{
				try
				{
					DiagnosticsServiceTimerJobDefinition value = base.Farm.TimerService.JobDefinitions.GetValue<DiagnosticsServiceTimerJobDefinition>("DiagnosticsServiceTimerJobDefinition");
					if (value != null)
					{
						value.Delete();
					}
				}
				catch (ArgumentException)
				{
				}
				try
				{
					DiagnosticsServiceTimerJobDefinition diagnosticsServiceTimerJobDefinition = new DiagnosticsServiceTimerJobDefinition("DiagnosticsServiceTimerJobDefinition", base.Farm.TimerService);
					diagnosticsServiceTimerJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
					diagnosticsServiceTimerJobDefinition.Update();
					flag = true;
				}
				catch (SPDuplicateObjectException ex2)
				{
					ULS.SendTraceTag(2174991u, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Scheduling DiagnosticsService Timer Job failed. {0}", ex2.ToString());
				}
				catch (SPDeletedConcurrencyException ex3)
				{
					ULS.SendTraceTag(2174992u, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Scheduling DiagnosticsService Timer Job failed. {0}", ex3.ToString());
				}
				if (!flag)
				{
					if (++num > 50)
					{
						ULS.SendTraceTag(2174993u, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Retry count for scheduling DiagnosticsService Timer Job hit maximum count {0}. Retrying stopped and throwing an SPException.", 50.ToString(CultureInfo.CurrentCulture));
						throw new SPException(SPResource.GetString("FailedToScheduleDiagnosticsServiceTimerJob"));
					}
					Thread.Sleep(500 * num);
					ULS.SendTraceTag(2174994u, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Retrying (attempt {0}) scheduling DiagnosticsService Timer Job", num.ToString(CultureInfo.CurrentCulture));
				}
			}
			ULS.SendTraceTag(1664186162u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Successfully scheduled DiagnosticsService Timer Job");
		}
	}

	internal void CreateWatsonOptInJob(SPServer server)
	{
		if (base.Farm.TimerService.Instances.Count <= 1)
		{
			if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
			{
				SPAdministrationServiceUtilities.SetWatsonHeadless(ErrorReportingAutomaticUpload);
				return;
			}
			try
			{
				SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
				administrationOperation.DoSetWatsonHeadless(ErrorReportingAutomaticUpload);
				return;
			}
			catch (RemotingException)
			{
				throw new InvalidOperationException(SPResource.GetString("AdminServiceNotStarted"));
			}
		}
		try
		{
			string name = "job-watson-policy" + ((server == null) ? "" : server.Name);
			SPWatsonHeadlessOptInJobDefinition sPWatsonHeadlessOptInJobDefinition = new SPWatsonHeadlessOptInJobDefinition(name, base.Farm.TimerService, server);
			sPWatsonHeadlessOptInJobDefinition.Schedule = new SPOneTimeSchedule(DateTime.Now);
			sPWatsonHeadlessOptInJobDefinition.Update();
			ULS.SendTraceTag(1667655730u, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Successfully scheduled Watson Headless Opt In Timer Job");
		}
		catch (ArgumentException)
		{
		}
	}

	private static void PushToRegistry(SPDiagnosticsService diagnosticsConfig, bool skipLogLocation)
	{
		ULS.SendTraceTag(4577364u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Pushing config to registry");
		if (diagnosticsConfig == null)
		{
			return;
		}
		string subkey = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS";
		try
		{
			byte[] array = new byte[MAX_THROTTLLING_CONFIG_SIZE];
			byte[] array2 = new byte[MAX_THROTTLLING_CONFIG_SIZE];
			List<SPDiagnosticsServiceBase> list = new List<SPDiagnosticsServiceBase>();
			list.Add(diagnosticsConfig);
			diagnosticsConfig.ConstructEventTraceConfig(array2, array, list);
			using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey(subkey);
			if (registryKey == null)
			{
				return;
			}
			registryKey.SetValue("EventThreshold", array, RegistryValueKind.Binary);
			registryKey.SetValue("TraceThreshold", array2, RegistryValueKind.Binary);
			SPDiagnosticsService local = Local;
			if (!skipLogLocation)
			{
				registryKey.SetValue("LogDir", diagnosticsConfig.LogLocation, RegistryValueKind.String);
			}
			registryKey.SetValue("DaysToKeepLogs", diagnosticsConfig.DaysToKeepLogs, RegistryValueKind.DWord);
			registryKey.SetValue("LogMaxDiskSpaceUsageEnabled", diagnosticsConfig.LogMaxDiskSpaceUsageEnabled, RegistryValueKind.DWord);
			registryKey.SetValue("LogDiskSpaceUsageGB", diagnosticsConfig.LogDiskSpaceUsageGB, RegistryValueKind.DWord);
			registryKey.SetValue("LogCutInterval", diagnosticsConfig.LogCutInterval, RegistryValueKind.DWord);
			registryKey.SetValue("AllowLegacyTraceProviders", diagnosticsConfig.AllowLegacyTraceProviders, RegistryValueKind.DWord);
			if (local != null)
			{
				registryKey.SetValue("FloodProtectionEnabled", local.EventLogFloodProtectionEnabled, RegistryValueKind.DWord);
				registryKey.SetValue("FloodProtectionThreshold", local.EventLogFloodProtectionThreshold, RegistryValueKind.DWord);
				registryKey.SetValue("FloodProtectionTriggerPeriod", local.EventLogFloodProtectionTriggerPeriod, RegistryValueKind.DWord);
				registryKey.SetValue("FloodProtectionQuietPeriod", local.EventLogFloodProtectionQuietPeriod, RegistryValueKind.DWord);
				registryKey.SetValue("FloodProtectionNotifyInterval", local.EventLogFloodProtectionNotifyInterval, RegistryValueKind.DWord);
				registryKey.SetValue("WatsonEnabled", local.ErrorReportingEnabled, RegistryValueKind.DWord);
				registryKey.SetValue("DownloadErrorReportingUpdates", local.DownloadErrorReportingUpdates, RegistryValueKind.DWord);
				using RegistryKey registryKey2 = registryKey.CreateSubKey("Diagnostics");
				if (registryKey2 != null)
				{
					registryKey2.SetValue("QMEnable", local.CEIPEnabled, RegistryValueKind.DWord);
					SPFarm farm = diagnosticsConfig.Farm;
					if (farm != null)
					{
						registryKey2.SetValue("UID", farm.Id.ToByteArray(), RegistryValueKind.Binary);
					}
				}
			}
			ULS.SendTraceTag(1664186163u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Successfully saved {0} config.", diagnosticsConfig.GetType());
		}
		catch (SecurityException ex)
		{
			ULS.SendTraceTag(4577365u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "SecurityException trying to save {0} config: {1}", diagnosticsConfig.GetType(), ex.ToString());
		}
		catch (UnauthorizedAccessException ex2)
		{
			ULS.SendTraceTag(1664186164u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Unable to access registry to save {0} config: {1}", diagnosticsConfig.GetType(), ex2.ToString());
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(4577366u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Unexpected exception saving {0} config: {1}", diagnosticsConfig.GetType(), ex3.ToString());
			throw;
		}
	}

	internal static EventSeverity ValidateSeverity(EventSeverity eventSeverity)
	{
		switch (eventSeverity)
		{
		case EventSeverity.None:
			return EventSeverity.None;
		case EventSeverity.ErrorServiceUnavailable:
		case EventSeverity.ErrorSecurityBreach:
		case EventSeverity.ErrorCritical:
			return EventSeverity.ErrorCritical;
		case EventSeverity.Error:
			return EventSeverity.Error;
		case EventSeverity.Warning:
		case EventSeverity.FailureAudit:
			return EventSeverity.Warning;
		case EventSeverity.SuccessAudit:
		case EventSeverity.Information:
			return EventSeverity.Information;
		case EventSeverity.Success:
		case EventSeverity.Verbose:
			return EventSeverity.Verbose;
		default:
			throw new ArgumentOutOfRangeException("eventSeverity");
		}
	}

	internal static TraceSeverity ValidateSeverity(TraceSeverity traceSeverity)
	{
		switch (traceSeverity)
		{
		case TraceSeverity.None:
		case TraceSeverity.Unexpected:
		case TraceSeverity.Monitorable:
		case TraceSeverity.High:
		case TraceSeverity.Medium:
		case TraceSeverity.Verbose:
		case TraceSeverity.VerboseEx:
			return traceSeverity;
		default:
			throw new ArgumentOutOfRangeException("traceSeverity");
		}
	}

	[Obsolete("Use SPDiagnosticsServiceBase.Categories")]
	public IEnumerable<IDiagnosticsLevel> GetItems()
	{
		foreach (SPDiagnosticsArea area in base.Areas)
		{
			foreach (SPDiagnosticsCategory category in area.Categories)
			{
				yield return category;
			}
		}
	}

	[Obsolete("directly modify severities on SPDiagnosticsCategory")]
	public void SetItem(int key, TraceSeverity traceSeverity, EventSeverity eventSeverity)
	{
		SPDiagnosticsCategory sPDiagnosticsCategory = null;
		foreach (SPDiagnosticsArea area in base.Areas)
		{
			sPDiagnosticsCategory = area.Categories[(uint)key];
			if (sPDiagnosticsCategory != null)
			{
				break;
			}
		}
		if (sPDiagnosticsCategory != null)
		{
			sPDiagnosticsCategory.TraceSeverity = traceSeverity;
			sPDiagnosticsCategory.EventSeverity = eventSeverity;
		}
	}

	[Obsolete("directly modify severities on SPDiagnosticsCategory")]
	public void SetItem(IDiagnosticsLevel item, TraceSeverity traceSeverity, EventSeverity eventSeverity)
	{
		if (item != null)
		{
			IDiagnosticsLevel item2 = GetItem(item.Id);
			if (item2 != null)
			{
				item2.TraceSeverity = traceSeverity;
				item2.EventSeverity = eventSeverity;
			}
		}
	}

	[Obsolete("directly modify severities on SPDiagnosticsCategory")]
	public void ResetItem(IDiagnosticsLevel item)
	{
		if (item != null && GetItem(item.Id) is SPDiagnosticsCategory sPDiagnosticsCategory)
		{
			sPDiagnosticsCategory.ResetToDefaults();
		}
	}

	[Obsolete("directly modify severities on SPDiagnosticsCategory")]
	public void ResetItem(int key)
	{
		if (GetItem(key) is SPDiagnosticsCategory sPDiagnosticsCategory)
		{
			sPDiagnosticsCategory.ResetToDefaults();
		}
	}

	[Obsolete("Use SPDiagnosticsServiceBase.Categories")]
	public IDiagnosticsLevel GetItem(string name)
	{
		if (name == null)
		{
			throw new ArgumentNullException("name");
		}
		foreach (SPDiagnosticsArea area in base.Areas)
		{
			foreach (SPDiagnosticsCategory category in area.Categories)
			{
				if (string.Compare(name, category.Name, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(name, category.LocalizedName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return category;
				}
			}
		}
		return null;
	}

	[Obsolete("Use SPDiagnosticsServiceBase.Categories")]
	public IDiagnosticsLevel GetItem(int key)
	{
		foreach (SPDiagnosticsArea area in base.Areas)
		{
			SPDiagnosticsCategory sPDiagnosticsCategory = area.Categories[(uint)key];
			if (sPDiagnosticsCategory != null)
			{
				return sPDiagnosticsCategory;
			}
		}
		return null;
	}

	private void SecureSession(bool fAddAccess, string localAccountName, Guid sessionGuid, uint right)
	{
		SecurityIdentifier securityIdentifier = null;
		NTAccount nTAccount = new NTAccount(Environment.MachineName, localAccountName);
		try
		{
			securityIdentifier = (SecurityIdentifier)nTAccount.Translate(typeof(SecurityIdentifier));
		}
		catch (IdentityNotMappedException)
		{
		}
		if (securityIdentifier != null)
		{
			SecureSession(fAddAccess, securityIdentifier, sessionGuid, right);
		}
	}

	private void SecureSession(bool fAddAccess, SecurityIdentifier sid, Guid sessionGuid, uint right)
	{
		if (sid != null)
		{
			byte[] array = new byte[sid.BinaryLength];
			sid.GetBinaryForm(array, 0);
			NativeMethods.EventAccessControl(ref sessionGuid, 2u, array, right, fAddAccess);
		}
	}

	internal static void EnsureLogDirectory(string directoryName)
	{
		if (directoryName == null)
		{
			throw new ArgumentNullException("directoryName");
		}
		directoryName = Environment.ExpandEnvironmentVariables(directoryName);
		DirectoryInfo directoryInfo = new DirectoryInfo(directoryName);
		try
		{
			if (!directoryInfo.Exists)
			{
				ULS.SendTraceTag(1667643248u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "creating logfile directory at {0}", directoryName);
				if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
				{
					directoryInfo = SPServer.CreateDirectory(directoryName, SPAclGroupAccessLevel.WSSWPG_ReadExecute);
				}
				else
				{
					SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
					administrationOperation.DoDirectoryCreate(directoryName, false, 1);
					directoryInfo = new DirectoryInfo(directoryName);
				}
			}
			GrantFolderPermissions(directoryInfo);
		}
		catch (RemotingException)
		{
			ULSEvent.eventULSFailedToCreateTraceLog.Send(directoryInfo.FullName, 0, SPResource.GetString("CannotContactAdminService", string.Empty));
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1667643249u, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "The following error occurred while trying to create the log directory {0}: {1}", directoryName, ex2.ToString());
			ULSEvent.eventULSFailedToCreateUsageLog.Send(directoryInfo.FullName, 0, ex2.Message);
		}
	}

	private static void GrantFolderPermissions(DirectoryInfo rootDi)
	{
		ULS.SendTraceTag(1667643250u, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "applying ACLs to logfile directory");
		rootDi.Refresh();
		if (SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			SPServer.ResetAcl(rootDi, SPAclGroupAccessLevel.WSSWPG_ReadExecute, append: true);
		}
		else
		{
			SPAdministrationOperation administrationOperation = SPAdministrationOperationClient.AdministrationOperation;
			administrationOperation.DoResetAcl(rootDi.FullName, 1, true, true);
		}
		DirectorySecurity directorySecurity = rootDi.GetAccessControl();
		if (!directorySecurity.AreAccessRulesCanonical)
		{
			directorySecurity = SPProvisioningAssistant.CreateDuplicateAcl(directorySecurity);
		}
		FileSystemAccessRule rule = new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null), FileSystemRights.Read | FileSystemRights.Write | FileSystemRights.DeleteSubdirectoriesAndFiles, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow);
		directorySecurity.RemoveAccessRuleAll(rule);
		directorySecurity.AddAccessRule(rule);
		rule = new FileSystemAccessRule(SPServer.AdminProcessGroup.Value, FileSystemRights.Read | FileSystemRights.Write | FileSystemRights.DeleteSubdirectoriesAndFiles, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow);
		directorySecurity.RemoveAccessRuleAll(rule);
		directorySecurity.AddAccessRule(rule);
		rule = new FileSystemAccessRule(SPServer.UserProcessGroup.Value, FileSystemRights.Read | FileSystemRights.Write | FileSystemRights.DeleteSubdirectoriesAndFiles, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow);
		directorySecurity.RemoveAccessRuleAll(rule);
		directorySecurity.AddAccessRule(rule);
		rule = new FileSystemAccessRule(SPServer.FarmAdminGroup.Value, FileSystemRights.Read | FileSystemRights.Write | FileSystemRights.DeleteSubdirectoriesAndFiles, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow);
		directorySecurity.RemoveAccessRuleAll(rule);
		directorySecurity.AddAccessRule(rule);
		rootDi.SetAccessControl(directorySecurity);
	}

	public override void Provision()
	{
		SecurityIdentifier sid = new SecurityIdentifier(WellKnownSidType.RestrictedCodeSid, null);
		SecurityIdentifier sid2 = new SecurityIdentifier(UlsCapSid);
		SecureSession(fAddAccess: true, "WSS_WPG", base.Farm.TraceSessionGuid, 512u);
		SecureSession(fAddAccess: true, "WSS_ADMIN_WPG", base.Farm.TraceSessionGuid, 1183743u);
		SecureSession(fAddAccess: true, "WSS_RESTRICTED_WPG_V4", base.Farm.TraceSessionGuid, 512u);
		SecureSession(fAddAccess: true, sid, base.Farm.TraceSessionGuid, 512u);
		SecureSession(fAddAccess: true, sid2, base.Farm.TraceSessionGuid, 512u);
		SecureSession(fAddAccess: true, "WSS_WPG", SPUsageManager.TraceProvider.ETWSessionGuid, 512u);
		SecureSession(fAddAccess: true, "WSS_ADMIN_WPG", SPUsageManager.TraceProvider.ETWSessionGuid, 1183743u);
		SecureSession(fAddAccess: true, "WSS_RESTRICTED_WPG_V4", SPUsageManager.TraceProvider.ETWSessionGuid, 512u);
		SecureSession(fAddAccess: true, sid, SPUsageManager.TraceProvider.ETWSessionGuid, 512u);
		SecureSession(fAddAccess: true, sid2, SPUsageManager.TraceProvider.ETWSessionGuid, 512u);
		SecureSession(fAddAccess: true, "WSS_WPG", SharePointDiagnosticsProviderTraceEventParser.ProviderGuid, 512u);
		SecureSession(fAddAccess: true, "WSS_ADMIN_WPG", SharePointDiagnosticsProviderTraceEventParser.ProviderGuid, 1183743u);
		SecureSession(fAddAccess: true, "WSS_RESTRICTED_WPG_V4", SharePointDiagnosticsProviderTraceEventParser.ProviderGuid, 512u);
		SecureSession(fAddAccess: true, sid, SharePointDiagnosticsProviderTraceEventParser.ProviderGuid, 512u);
		SecureSession(fAddAccess: true, sid2, SharePointDiagnosticsProviderTraceEventParser.ProviderGuid, 512u);
		if (SPAdvApi32.ServiceExists(SPConstants.TraceServiceName))
		{
			SPAdvApi32.CheckRestartService(SPConstants.TraceServiceName);
		}
		string text = Registry.GetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS", "LogDir", null) as string;
		if (text != null)
		{
			try
			{
				text = Environment.ExpandEnvironmentVariables(text);
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				DirectoryInfo directoryInfo = new DirectoryInfo(text);
				DirectorySecurity accessControl = directoryInfo.GetAccessControl();
				if (!accessControl.AreAccessRulesCanonical)
				{
					CanonicalizeAcl(accessControl);
				}
				accessControl.SetAccessRuleProtection(isProtected: true, preserveInheritance: false);
				accessControl.SetAccessRule(new FileSystemAccessRule("WSS_WPG", FileSystemRights.Modify, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
				accessControl.SetAccessRule(new FileSystemAccessRule("WSS_ADMIN_WPG", FileSystemRights.Modify, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
				accessControl.SetAccessRule(new FileSystemAccessRule("WSS_RESTRICTED_WPG_V4", FileSystemRights.Modify, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
				accessControl.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null), FileSystemRights.FullControl, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
				accessControl.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null), FileSystemRights.Modify, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
				accessControl.SetAccessRule(new FileSystemAccessRule(new SecurityIdentifier(WellKnownSidType.LocalServiceSid, null), FileSystemRights.Modify, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
				directoryInfo.SetAccessControl(accessControl);
			}
			catch (UnauthorizedAccessException)
			{
				ULS.ShipAssertTag(1664186165u, ULSCat.msoulscat_ULS, false, "Cannot edit the ACL for current directory {0}", text);
			}
		}
		string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
		string text2 = Path.Combine(folderPath, "Microsoft\\Windows\\Wer\\ReportQueue");
		string text3 = Path.Combine(folderPath, "Microsoft\\Windows\\Wer\\ReportArchive");
		string[] array = new string[2] { text2, text3 };
		string[] array2 = array;
		foreach (string path in array2)
		{
			if (Directory.Exists(path))
			{
				DirectoryInfo directoryInfo2 = new DirectoryInfo(path);
				DirectorySecurity accessControl2 = directoryInfo2.GetAccessControl();
				if (!accessControl2.AreAccessRulesCanonical)
				{
					CanonicalizeAcl(accessControl2);
				}
				accessControl2.SetAccessRule(new FileSystemAccessRule("WSS_WPG", FileSystemRights.ReadData | FileSystemRights.AppendData, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
				directoryInfo2.SetAccessControl(accessControl2);
			}
		}
		PushToRegistry(this, skipLogLocation: false);
		base.Provision();
	}

	private static void CanonicalizeAcl<T>(T passedAcl) where T : FileSystemSecurity, new()
	{
		T val = new T();
		Type typeFromHandle = typeof(SecurityIdentifier);
		foreach (FileSystemAccessRule accessRule in passedAcl.GetAccessRules(includeExplicit: true, includeInherited: true, typeFromHandle))
		{
			val.AddAccessRule(accessRule);
		}
		string securityDescriptorSddlForm = val.GetSecurityDescriptorSddlForm(AccessControlSections.Access);
		passedAcl.SetSecurityDescriptorSddlForm(securityDescriptorSddlForm, AccessControlSections.Access);
	}

	public override bool OnBackup(object sender, SPBackupInformation info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.SetParameter("CEIPEnabled", CEIPEnabled);
		info.SetParameter("ErrorReportingEnabled", ErrorReportingEnabled);
		info.SetParameter("DownloadErrorReportingUpdates", DownloadErrorReportingUpdates);
		info.SetParameter("AppAnalyticsAutomaticUpload", AppAnalyticsAutomaticUpload);
		return base.OnBackup(sender, info);
	}

	public override bool OnRestore(object sender, SPRestoreInformation info)
	{
		bool result = base.OnRestore(sender, info);
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		bool parameterAsBool = info.GetParameterAsBool("CEIPEnabled", CEIPEnabled);
		bool parameterAsBool2 = info.GetParameterAsBool("ErrorReportingEnabled", ErrorReportingEnabled);
		bool parameterAsBool3 = info.GetParameterAsBool("DownloadErrorReportingUpdates", DownloadErrorReportingUpdates);
		bool parameterAsBool4 = info.GetParameterAsBool("AppAnalyticsAutomaticUpload", AppAnalyticsAutomaticUpload);
		if (parameterAsBool != CEIPEnabled || parameterAsBool2 != ErrorReportingEnabled || parameterAsBool3 != DownloadErrorReportingUpdates || parameterAsBool4 != AppAnalyticsAutomaticUpload)
		{
			info.Log(SPBackupRestoreLogSeverity.WorkItem, SPResource.GetString("RestoreFarmSqmAndWatsonNotRestored"));
		}
		return result;
	}

	protected override void OnPreCreate()
	{
		base.OnPreCreate();
		SPFarm farm = base.Farm;
		if (farm != null && farm.InitializationSettings.IsEnabled)
		{
			SPFarmInitializationSettings initializationSettings = farm.InitializationSettings;
			string value = initializationSettings.GetValue<string>("DiagnosticsULSLocation");
			if (!string.IsNullOrEmpty(value))
			{
				LogLocation = value;
			}
			if (initializationSettings.ContainsKey("DiagnosticsLogCutInterval"))
			{
				LogCutInterval = initializationSettings.GetValue<int>("DiagnosticsLogCutInterval");
			}
			if (initializationSettings.ContainsKey("DiagnosticsEventLogFloodProtectionEnabled"))
			{
				EventLogFloodProtectionEnabled = initializationSettings.GetValue<bool>("DiagnosticsEventLogFloodProtectionEnabled");
			}
			if (initializationSettings.ContainsKey("DiagnosticsLogMaxDiskSpaceUsageEnabled"))
			{
				LogMaxDiskSpaceUsageEnabled = initializationSettings.GetValue<bool>("DiagnosticsLogMaxDiskSpaceUsageEnabled");
			}
			if (initializationSettings.ContainsKey("DiagnosticsLogDiskSpaceUsageGB"))
			{
				LogDiskSpaceUsageGB = initializationSettings.GetValue<int>("DiagnosticsLogDiskSpaceUsageGB");
			}
			if (initializationSettings.ContainsKey("BrowserCEIPEnabled"))
			{
				CEIPEnabled = initializationSettings.GetValue<bool>("BrowserCEIPEnabled");
			}
			if (initializationSettings.ContainsKey("ErrorReportingEnabled"))
			{
				ErrorReportingEnabled = initializationSettings.GetValue<bool>("ErrorReportingEnabled");
			}
			if (initializationSettings.ContainsKey("DownloadErrorReportingUpdates"))
			{
				DownloadErrorReportingUpdates = initializationSettings.GetValue<bool>("DownloadErrorReportingUpdates");
			}
			if (initializationSettings.ContainsKey("ErrorReportingAutomaticUpload"))
			{
				ErrorReportingAutomaticUpload = initializationSettings.GetValue<bool>("ErrorReportingAutomaticUpload");
			}
			if (initializationSettings.ContainsKey("ClientPerformanceMeasurementEnabled"))
			{
				ClientPerformanceMeasurementEnabled = initializationSettings.GetValue<bool>("ClientPerformanceMeasurementEnabled");
			}
			AppAnalyticsAutomaticUpload = initializationSettings.GetValueOrDefault("AppAnalyticsAutomaticUploadEnabled", AppAnalyticsAutomaticUpload);
		}
	}

	protected override IEnumerable<SPDiagnosticsArea> ProvideAreas()
	{
		yield return new SPDiagnosticsArea("Business Connectivity Services", 623575040u, 623575040u, hidden: false, new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Business Data", null, TraceSeverity.Medium, EventSeverity.Information, 623607828u, 38973460u, hidden: false, shadow: false)
		});
		yield return new SPDiagnosticsArea("Services Infrastructure", 1328742400u, 1328742400u, hidden: false, new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Browser Uls Logs", null, TraceSeverity.Medium, EventSeverity.Information, 1328775169u, 83046401u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("bUls Beacon", null, TraceSeverity.Medium, EventSeverity.Information, 1328775170u, 83046402u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("bUls Caching Host", null, TraceSeverity.Medium, EventSeverity.Information, 1328775172u, 83046404u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("bUls Client Core", null, TraceSeverity.Medium, EventSeverity.Information, 1328775173u, 83046405u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("bUls Upload Listener", null, TraceSeverity.Medium, EventSeverity.Information, 1328775174u, 83046406u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("bUls Uploader", null, TraceSeverity.Medium, EventSeverity.Information, 1328775171u, 83046403u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Configuration", null, TraceSeverity.Medium, EventSeverity.Information, 1328775179u, 83046411u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Globalization", null, TraceSeverity.Medium, EventSeverity.Information, 1328775183u, 83046415u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Identity", null, TraceSeverity.Medium, EventSeverity.Information, 1328775185u, 83046417u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Office Log Sanitizer", null, TraceSeverity.Medium, EventSeverity.Information, 1328775176u, 83046408u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Office Performance Tracing", null, TraceSeverity.Medium, EventSeverity.Information, 1328775182u, 83046414u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Office Service Finder", null, TraceSeverity.Medium, EventSeverity.Information, 1328775180u, 83046412u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Services Infrastructure Assert", null, TraceSeverity.Medium, EventSeverity.Information, 1328775178u, 83046410u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Services Infrastructure Br Err", null, TraceSeverity.Medium, EventSeverity.Information, 1328775177u, 83046409u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Services Infrastructure Health", null, TraceSeverity.Medium, EventSeverity.Information, 1328775181u, 83046413u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Services Infrastructure Logging", null, TraceSeverity.Medium, EventSeverity.Information, 1328775175u, 83046407u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Unrepresented Portable Log Cats", null, TraceSeverity.Medium, EventSeverity.Information, 1328775184u, 83046416u, hidden: false, shadow: false)
		});
		yield return new SPDiagnosticsArea("SharePoint Foundation", 1874264064u, 1874264064u, hidden: false, new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Unknown", null, TraceSeverity.Medium, EventSeverity.Error, 0u, uint.MaxValue, hidden: true, shadow: true),
			new SPDiagnosticsCategory("Abs", null, TraceSeverity.Medium, EventSeverity.Information, 1874296929u, 117141601u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Alerts", null, TraceSeverity.Medium, EventSeverity.Information, 1874296886u, 117141558u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("App Auth", null, TraceSeverity.Medium, EventSeverity.Information, 1874296921u, 117141593u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("App Deployment", null, TraceSeverity.Medium, EventSeverity.Information, 1874296877u, 117141549u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("App Hosting Quota Management", null, TraceSeverity.Medium, EventSeverity.Information, 1874296917u, 117141589u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("App Management", null, TraceSeverity.Medium, EventSeverity.Information, 1874296893u, 117141565u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("App Marketplace", null, TraceSeverity.Medium, EventSeverity.Information, 1874296894u, 117141566u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("App Monitoring", null, TraceSeverity.Medium, EventSeverity.Information, 1874296918u, 117141590u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("App Site Contexts", null, TraceSeverity.Medium, EventSeverity.Information, 1874296916u, 117141588u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Application Authentication", null, TraceSeverity.Medium, EventSeverity.Information, 1874296897u, 117141569u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Asp Runtime", null, TraceSeverity.Medium, EventSeverity.Information, 1874296922u, 117141594u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Audience Validation", null, TraceSeverity.Medium, EventSeverity.Information, 1874296945u, 117141617u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Audit Optics", null, TraceSeverity.Medium, EventSeverity.Information, 1874296927u, 117141599u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Auditing", null, TraceSeverity.Medium, EventSeverity.Information, 1874296903u, 117141575u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Authentication Authorization", null, TraceSeverity.Medium, EventSeverity.Information, 1874296900u, 117141572u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Azure Access Control", null, TraceSeverity.Medium, EventSeverity.Information, 1874296898u, 117141570u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Backup and Restore", null, TraceSeverity.Medium, EventSeverity.Information, 1874296833u, 117141505u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("BEC Web Service", null, TraceSeverity.Medium, EventSeverity.Information, 1874296907u, 117141579u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Browser SQM", null, TraceSeverity.Medium, EventSeverity.Information, 1874296888u, 117141560u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Business Data", null, TraceSeverity.Medium, EventSeverity.Information, 1874296852u, 117141524u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Claims Authentication", null, TraceSeverity.Medium, EventSeverity.Information, 1874296879u, 117141551u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Client File Access", null, TraceSeverity.Medium, EventSeverity.Information, 1874296882u, 117141554u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Cloud DNS", null, TraceSeverity.Medium, EventSeverity.Information, 1874296947u, 117141619u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Cobalt", null, TraceSeverity.Medium, EventSeverity.Information, 1874296895u, 117141567u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Compliance Settings", null, TraceSeverity.Medium, EventSeverity.Information, 1874296948u, 117141620u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Config Cache", null, TraceSeverity.Medium, EventSeverity.Information, 1874296939u, 117141611u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Config DB", null, TraceSeverity.Medium, EventSeverity.Information, 1874296940u, 117141612u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Configuration", null, TraceSeverity.Medium, EventSeverity.Warning, 1874296834u, 117141506u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Content Migration", null, TraceSeverity.Medium, EventSeverity.Information, 1874296884u, 117141556u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("CSOM", null, TraceSeverity.Medium, EventSeverity.Information, 1874296910u, 117141582u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("CSOM Api", null, TraceSeverity.Medium, EventSeverity.Information, 1874296911u, 117141583u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Data Source Control", null, TraceSeverity.Medium, EventSeverity.Information, 1874296858u, 117141530u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Database", null, TraceSeverity.Medium, EventSeverity.Information, 1874296835u, 117141507u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Database Extensions", null, TraceSeverity.Medium, EventSeverity.Information, 1874296867u, 117141539u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Dev Events", null, TraceSeverity.Medium, EventSeverity.Information, 1874296915u, 117141587u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("DistributedCache", null, TraceSeverity.Medium, EventSeverity.Information, 1874296891u, 117141563u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Doc Conversion Communication", null, TraceSeverity.Medium, EventSeverity.Information, 1874296855u, 117141527u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Doc Conversion Timer Job", null, TraceSeverity.Medium, EventSeverity.Information, 1874296856u, 117141528u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Document Move", null, TraceSeverity.Medium, EventSeverity.Information, 1874296913u, 117141585u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Document Sharing", null, TraceSeverity.Medium, EventSeverity.Information, 1874296909u, 117141581u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Dynamic Claims", null, TraceSeverity.Medium, EventSeverity.Information, 1874296952u, 117141624u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("E-Mail", null, TraceSeverity.Medium, EventSeverity.Information, 1874296836u, 117141508u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Expression Service", null, TraceSeverity.Medium, EventSeverity.Information, 1874296857u, 117141529u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Feature Infrastructure", null, TraceSeverity.Medium, EventSeverity.Information, 1874296837u, 117141509u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Fields", null, TraceSeverity.Medium, EventSeverity.Information, 1874296838u, 117141510u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Files", null, TraceSeverity.Medium, EventSeverity.Information, 1874296899u, 117141571u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Flighting Infrastructure", null, TraceSeverity.Medium, EventSeverity.Information, 1874296925u, 117141597u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("General", null, TraceSeverity.Medium, EventSeverity.Information, 1874296839u, 117141511u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Health", null, TraceSeverity.Medium, EventSeverity.Information, 1874296840u, 117141512u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Http Cookies", null, TraceSeverity.Medium, EventSeverity.Information, 1874296969u, 117141641u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Http Throttling", null, TraceSeverity.Medium, EventSeverity.Information, 1874296850u, 117141522u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Information Rights Management", null, TraceSeverity.Medium, EventSeverity.Information, 1874296841u, 117141513u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Kill Switch", null, TraceSeverity.Medium, EventSeverity.Information, 1874296946u, 117141618u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Legacy Workflow Infrastructure", null, TraceSeverity.Medium, EventSeverity.Information, 1874296849u, 117141521u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("List Uniqueness", null, TraceSeverity.Medium, EventSeverity.Information, 1874296876u, 117141548u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Logging Correlation Data", null, TraceSeverity.Medium, EventSeverity.Information, 1874296971u, 71729154u, hidden: false, shadow: true),
			new SPDiagnosticsCategory("Lookup Relationships", null, TraceSeverity.Medium, EventSeverity.Information, 1874296875u, 117141547u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Marketplace Web Service", null, TraceSeverity.Medium, EventSeverity.Information, 1874296914u, 117141586u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Micro Services", null, TraceSeverity.Medium, EventSeverity.Information, 1874296949u, 117141621u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Micro Trace", null, TraceSeverity.Medium, EventSeverity.Information, 1874296973u, 71729156u, hidden: false, shadow: true),
			new SPDiagnosticsCategory("Migration", null, TraceSeverity.Medium, EventSeverity.Information, 1874296928u, 117141600u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Monitoring", null, TraceSeverity.Medium, EventSeverity.Information, 1874296880u, 117141552u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Mount Point", null, TraceSeverity.Medium, EventSeverity.Information, 1874296930u, 117141602u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("MultiGeo", null, TraceSeverity.Medium, EventSeverity.Information, 1874296958u, 117141630u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Network Telemetry", null, TraceSeverity.Medium, EventSeverity.Information, 1874296943u, 117141615u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Network Usage", null, TraceSeverity.Medium, EventSeverity.Information, 1874296905u, 117141577u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Object Cache", null, TraceSeverity.Medium, EventSeverity.Information, 1874296878u, 117141550u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Office Parser", null, TraceSeverity.Medium, EventSeverity.Information, 1874296890u, 117141562u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Online App Principal", null, TraceSeverity.Medium, EventSeverity.Information, 1874296923u, 117141595u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Performance", null, TraceSeverity.Medium, EventSeverity.Information, 1874296881u, 117141553u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Policy Enforcement", null, TraceSeverity.Medium, EventSeverity.Information, 1874296951u, 117141623u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("PowerShell", null, TraceSeverity.Medium, EventSeverity.Information, 1874296853u, 117141525u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Public and Private CDN", null, TraceSeverity.Medium, EventSeverity.Information, 1874296954u, 117141626u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Related Items", null, TraceSeverity.Medium, EventSeverity.Information, 1874296908u, 117141580u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Request Management", null, TraceSeverity.Medium, EventSeverity.Information, 1874296892u, 117141564u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Resolve", null, TraceSeverity.Medium, EventSeverity.Information, 1874296932u, 117141604u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("RESTful List Data", null, TraceSeverity.Medium, EventSeverity.Information, 1874296912u, 117141584u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Runtime", null, TraceSeverity.Medium, EventSeverity.Information, 1874296842u, 117141514u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Sandboxed Code Service", null, TraceSeverity.Medium, EventSeverity.Information, 1874296870u, 117141542u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Search", null, TraceSeverity.Medium, EventSeverity.Information, 1874296931u, 117141603u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Security", null, TraceSeverity.Medium, EventSeverity.Information, 1874296902u, 117141574u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Security Token", null, TraceSeverity.Medium, EventSeverity.Information, 1874296956u, 117141628u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Security Token Handler", null, TraceSeverity.Medium, EventSeverity.Information, 1874296959u, 117141631u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Security Token Service", null, TraceSeverity.Medium, EventSeverity.Information, 1874296950u, 117141622u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Security Token Service Caller", null, TraceSeverity.Medium, EventSeverity.Information, 1874296960u, 117141632u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Send To External Repository", null, TraceSeverity.Medium, EventSeverity.Information, 1874296904u, 117141576u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Server Help", null, TraceSeverity.Medium, EventSeverity.Information, 1874296843u, 117141515u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Service Connections", null, TraceSeverity.Medium, EventSeverity.Information, 1874296889u, 117141561u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("SharePoint Federated Directory API", null, TraceSeverity.Medium, EventSeverity.Information, 1874296944u, 117141616u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("SharePoint Insights", null, TraceSeverity.Medium, EventSeverity.Information, 1874296941u, 117141613u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Site Cache", null, TraceSeverity.Medium, EventSeverity.Information, 1874296936u, 117141608u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Site Collection Administrator Audit", null, TraceSeverity.Medium, EventSeverity.Warning, 1874296919u, 117141591u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Site Map", null, TraceSeverity.Medium, EventSeverity.Information, 1874296937u, 117141609u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Site Master", null, TraceSeverity.Medium, EventSeverity.Information, 1874296935u, 117141607u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Site Subscription", null, TraceSeverity.Medium, EventSeverity.Information, 1874296854u, 117141526u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("SkySync REST Service", null, TraceSeverity.Medium, EventSeverity.Information, 1874296926u, 117141598u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Solution Exporter", null, TraceSeverity.Medium, EventSeverity.Information, 1874296920u, 117141592u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("SPRequest", null, TraceSeverity.Medium, EventSeverity.Information, 1874296883u, 117141555u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("SQM", null, TraceSeverity.Medium, EventSeverity.Information, 1874296972u, 71729155u, hidden: false, shadow: true),
			new SPDiagnosticsCategory("Stack Trace Collection", null, TraceSeverity.Medium, EventSeverity.Information, 1874296885u, 117141557u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Static Configuration", null, TraceSeverity.Medium, EventSeverity.Information, 1874296942u, 117141614u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Template Cache", null, TraceSeverity.Medium, EventSeverity.Information, 1874296887u, 117141559u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Tenant Admin", null, TraceSeverity.Medium, EventSeverity.Information, 1874296957u, 117141629u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("TenantRouting", null, TraceSeverity.Medium, EventSeverity.Information, 1874296953u, 117141625u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("This is for ABS Pre Drain feature", null, TraceSeverity.Medium, EventSeverity.Information, 1874296955u, 117141627u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Timer", null, TraceSeverity.Medium, EventSeverity.Information, 1874296844u, 117141516u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Token Binding", null, TraceSeverity.Medium, EventSeverity.Information, 1874296961u, 117141633u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Topology", null, TraceSeverity.Medium, EventSeverity.Information, 1874296845u, 117141517u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Tracing Controller Service", null, TraceSeverity.Medium, EventSeverity.Information, 1874296974u, 71729157u, hidden: false, shadow: true),
			new SPDiagnosticsCategory("TWS API", null, TraceSeverity.Medium, EventSeverity.Information, 1874296924u, 117141596u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Unified Audit", null, TraceSeverity.Medium, EventSeverity.Information, 1874296938u, 117141610u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Unified Logging Service", null, TraceSeverity.Medium, EventSeverity.Information, 1874296970u, 71729153u, hidden: false, shadow: true),
			new SPDiagnosticsCategory("Upgrade", null, TraceSeverity.Medium, EventSeverity.Information, 1874296846u, 117141518u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Usage Infrastructure", null, TraceSeverity.Medium, EventSeverity.Information, 1874296851u, 117141523u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("User Key", null, TraceSeverity.Medium, EventSeverity.Information, 1874296934u, 117141606u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("User Settings Provider", null, TraceSeverity.Medium, EventSeverity.Information, 1874296901u, 117141573u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Web Controls", null, TraceSeverity.Medium, EventSeverity.Information, 1874296847u, 117141519u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Web Parts", null, TraceSeverity.Medium, EventSeverity.Information, 1874296848u, 117141520u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("WOPI", null, TraceSeverity.Medium, EventSeverity.Information, 1874296906u, 117141578u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Workflow Services", null, TraceSeverity.Medium, EventSeverity.Information, 1874296896u, 117141568u, hidden: false, shadow: false)
		});
		yield return new SPDiagnosticsArea("SharePoint Foundation Search", 205586432u, 205586432u, hidden: false, new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Admin Audit", null, TraceSeverity.Medium, EventSeverity.Information, 205619398u, 29626566u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Administration", null, TraceSeverity.Medium, EventSeverity.Information, 205619201u, 29626369u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Advanced Tracing", null, TraceSeverity.Medium, EventSeverity.Information, 205619305u, 29626473u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Analytics", null, TraceSeverity.Medium, EventSeverity.Information, 205619400u, 29626568u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("App Model", null, TraceSeverity.Medium, EventSeverity.Information, 205619408u, 29626576u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Backup", null, TraceSeverity.Medium, EventSeverity.Information, 205619204u, 29626372u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("CB Common", null, TraceSeverity.Medium, EventSeverity.Information, 205619205u, 29626373u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Connectors:Exchange", null, TraceSeverity.Medium, EventSeverity.Information, 205620505u, 29627673u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Connectors:File", null, TraceSeverity.Medium, EventSeverity.Information, 205620501u, 29627669u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Connectors:Framework", null, TraceSeverity.Medium, EventSeverity.Information, 205620507u, 29627675u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Connectors:HTTP", null, TraceSeverity.Medium, EventSeverity.Information, 205620502u, 29627670u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Connectors:Notes", null, TraceSeverity.Medium, EventSeverity.Information, 205620504u, 29627672u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Connectors:People", null, TraceSeverity.Medium, EventSeverity.Information, 205620503u, 29627671u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Connectors:SharePoint", null, TraceSeverity.Medium, EventSeverity.Information, 205620506u, 29627674u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Content Index Server", null, TraceSeverity.Medium, EventSeverity.Information, 205619375u, 29626543u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Crawler:Azure Plugin", null, TraceSeverity.Medium, EventSeverity.Information, 205620406u, 29627574u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Crawler:Common", null, TraceSeverity.Medium, EventSeverity.Information, 205620401u, 29627569u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Crawler:Content Plugin", null, TraceSeverity.Medium, EventSeverity.Information, 205620404u, 29627572u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Crawler:FilterDaemon", null, TraceSeverity.Medium, EventSeverity.Information, 205620405u, 29627573u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Crawler:Gatherer Plugin", null, TraceSeverity.Medium, EventSeverity.Information, 205620402u, 29627570u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Crawler:Gatherer Service", null, TraceSeverity.Medium, EventSeverity.Information, 205620403u, 29627571u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Discovery", null, TraceSeverity.Medium, EventSeverity.Information, 205619419u, 29626587u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("DSSLogin", null, TraceSeverity.Medium, EventSeverity.Information, 205619227u, 29626395u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("EventLog", null, TraceSeverity.Medium, EventSeverity.Information, 205619231u, 29626399u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Exceptions", null, TraceSeverity.Medium, EventSeverity.Information, 205619279u, 29626447u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Exchange Integration", null, TraceSeverity.Medium, EventSeverity.Information, 205619418u, 29626586u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("FaultInjection", null, TraceSeverity.Medium, EventSeverity.Information, 205619271u, 29626439u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("FDComponentSelection", null, TraceSeverity.Medium, EventSeverity.Information, 205619278u, 29626446u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("FDFilter", null, TraceSeverity.Medium, EventSeverity.Information, 205619281u, 29626449u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("FDNoiseWords", null, TraceSeverity.Medium, EventSeverity.Information, 205619283u, 29626451u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("FDProtocolHandlerInternal", null, TraceSeverity.Medium, EventSeverity.Information, 205619284u, 29626452u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("FDProtocolHandlerOutput", null, TraceSeverity.Medium, EventSeverity.Information, 205619285u, 29626453u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("FDWordSink", null, TraceSeverity.Medium, EventSeverity.Information, 205619294u, 29626462u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("FeatureExtractorPlugin", null, TraceSeverity.Medium, EventSeverity.Information, 205619232u, 29626400u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("FTE", null, TraceSeverity.Medium, EventSeverity.Information, 205619235u, 29626403u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("FTEAdmin", null, TraceSeverity.Medium, EventSeverity.Information, 205619277u, 29626445u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("FTEFiles", null, TraceSeverity.Medium, EventSeverity.Information, 205619280u, 29626448u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("FTEIndexingMaps", null, TraceSeverity.Medium, EventSeverity.Information, 205619282u, 29626450u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("FTEQuery", null, TraceSeverity.Medium, EventSeverity.Information, 205619286u, 29626454u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("HealthRule", null, TraceSeverity.Medium, EventSeverity.Information, 205619397u, 29626565u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("IDXPIChunkBuffer", null, TraceSeverity.Medium, EventSeverity.Information, 205619250u, 29626418u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("IDXPIDestruction", null, TraceSeverity.Medium, EventSeverity.Information, 205619251u, 29626419u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("IDXPIEventLog", null, TraceSeverity.Medium, EventSeverity.Information, 205619252u, 29626420u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("IDXPIFTECursor", null, TraceSeverity.Medium, EventSeverity.Information, 205619253u, 29626421u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("IDXPIGlobalObjectManager", null, TraceSeverity.Medium, EventSeverity.Information, 205619254u, 29626422u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("IDXPIPerfCntr", null, TraceSeverity.Medium, EventSeverity.Information, 205619255u, 29626423u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("IDXPIPlugin", null, TraceSeverity.Medium, EventSeverity.Information, 205619256u, 29626424u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("IDXPIPropMapper", null, TraceSeverity.Medium, EventSeverity.Information, 205619257u, 29626425u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("IDXPIUpgrade", null, TraceSeverity.Medium, EventSeverity.Information, 205619258u, 29626426u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("IDXPIWords", null, TraceSeverity.Medium, EventSeverity.Information, 205619259u, 29626427u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("IndexerTimeTraces", null, TraceSeverity.Medium, EventSeverity.Information, 205619386u, 29626554u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("PerfCounter Common", null, TraceSeverity.Medium, EventSeverity.Information, 205619270u, 29626438u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Query", null, TraceSeverity.Medium, EventSeverity.Information, 205619275u, 29626443u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Query Processor", null, TraceSeverity.Medium, EventSeverity.Information, 205619289u, 29626457u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Query Processor (advanced)", null, TraceSeverity.Medium, EventSeverity.Information, 205619276u, 29626444u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Query Processor Events", null, TraceSeverity.Medium, EventSeverity.Information, 205619378u, 29626546u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Query Throttling", null, TraceSeverity.Medium, EventSeverity.Information, 205619416u, 29626584u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("QueryCache", null, TraceSeverity.Medium, EventSeverity.Information, 205619412u, 29626580u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("QueryComponentSelection", null, TraceSeverity.Medium, EventSeverity.Information, 205619287u, 29626455u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("QueryNoise", null, TraceSeverity.Medium, EventSeverity.Information, 205619288u, 29626456u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("QueryRange", null, TraceSeverity.Medium, EventSeverity.Information, 205619290u, 29626458u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("QueryRank", null, TraceSeverity.Medium, EventSeverity.Information, 205619291u, 29626459u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("QueryThesaurus", null, TraceSeverity.Medium, EventSeverity.Information, 205619292u, 29626460u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("QueryWords", null, TraceSeverity.Medium, EventSeverity.Information, 205619293u, 29626461u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("RichErrorReporting", null, TraceSeverity.Medium, EventSeverity.Information, 205619295u, 29626463u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("ScopesCompilation", null, TraceSeverity.Medium, EventSeverity.Information, 205619298u, 29626466u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("ScopesPlugin", null, TraceSeverity.Medium, EventSeverity.Information, 205619299u, 29626467u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("ScopesQuery", null, TraceSeverity.Medium, EventSeverity.Information, 205619300u, 29626468u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Search Featurization", null, TraceSeverity.Medium, EventSeverity.Information, 205619233u, 29626401u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Search foundation common task", null, TraceSeverity.Medium, EventSeverity.Information, 205619403u, 29626571u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Search service events", null, TraceSeverity.Medium, EventSeverity.Information, 205619373u, 29626541u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tenant Graph Api", null, TraceSeverity.Medium, EventSeverity.Information, 205619420u, 29626588u, hidden: false, shadow: false),
			new SPDiagnosticsCategory("Tripoli BigTable", null, TraceSeverity.Medium, EventSeverity.Information, 205619307u, 29626475u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli BitStm", null, TraceSeverity.Medium, EventSeverity.Information, 205619308u, 29626476u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Cat", null, TraceSeverity.Medium, EventSeverity.Information, 205619309u, 29626477u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Content Index", null, TraceSeverity.Medium, EventSeverity.Information, 205619310u, 29626478u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli CU", null, TraceSeverity.Medium, EventSeverity.Information, 205619311u, 29626479u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Cursor", null, TraceSeverity.Medium, EventSeverity.Information, 205619312u, 29626480u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli DocSum", null, TraceSeverity.Medium, EventSeverity.Information, 205619313u, 29626481u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Exceptions", null, TraceSeverity.Medium, EventSeverity.Information, 205619314u, 29626482u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Falloc", null, TraceSeverity.Medium, EventSeverity.Information, 205619315u, 29626483u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Filter", null, TraceSeverity.Medium, EventSeverity.Information, 205619316u, 29626484u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Filter Registration", null, TraceSeverity.Medium, EventSeverity.Information, 205619317u, 29626485u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli FilterWids", null, TraceSeverity.Medium, EventSeverity.Information, 205619318u, 29626486u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli FindFirst", null, TraceSeverity.Medium, EventSeverity.Information, 205619319u, 29626487u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Fresh List", null, TraceSeverity.Medium, EventSeverity.Information, 205619321u, 29626489u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli FSNotify", null, TraceSeverity.Medium, EventSeverity.Information, 205619322u, 29626490u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Heap", null, TraceSeverity.Medium, EventSeverity.Information, 205619323u, 29626491u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Key Maker", null, TraceSeverity.Medium, EventSeverity.Information, 205619325u, 29626493u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli KeyList", null, TraceSeverity.Medium, EventSeverity.Information, 205619326u, 29626494u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli MergeLog", null, TraceSeverity.Medium, EventSeverity.Information, 205619327u, 29626495u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Noise", null, TraceSeverity.Medium, EventSeverity.Information, 205619328u, 29626496u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Normalize", null, TraceSeverity.Medium, EventSeverity.Information, 205619329u, 29626497u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Parse", null, TraceSeverity.Medium, EventSeverity.Information, 205619330u, 29626498u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli PComp", null, TraceSeverity.Medium, EventSeverity.Information, 205619331u, 29626499u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli PDir", null, TraceSeverity.Medium, EventSeverity.Information, 205619332u, 29626500u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Pending", null, TraceSeverity.Medium, EventSeverity.Information, 205619333u, 29626501u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Perf", null, TraceSeverity.Medium, EventSeverity.Information, 205619334u, 29626502u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli PidTable", null, TraceSeverity.Medium, EventSeverity.Information, 205619335u, 29626503u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli PropStore", null, TraceSeverity.Medium, EventSeverity.Information, 205619336u, 29626504u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli PropTime", null, TraceSeverity.Medium, EventSeverity.Information, 205619337u, 29626505u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Proxy", null, TraceSeverity.Medium, EventSeverity.Information, 205619338u, 29626506u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Query", null, TraceSeverity.Medium, EventSeverity.Information, 205619339u, 29626507u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli QUtil", null, TraceSeverity.Medium, EventSeverity.Information, 205619340u, 29626508u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Range Query", null, TraceSeverity.Medium, EventSeverity.Information, 205619341u, 29626509u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Regex", null, TraceSeverity.Medium, EventSeverity.Information, 205619342u, 29626510u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Results", null, TraceSeverity.Medium, EventSeverity.Information, 205619343u, 29626511u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli RowTime", null, TraceSeverity.Medium, EventSeverity.Information, 205619344u, 29626512u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli SecStore", null, TraceSeverity.Medium, EventSeverity.Information, 205619345u, 29626513u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Srch", null, TraceSeverity.Medium, EventSeverity.Information, 205619346u, 29626514u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Thesaurus", null, TraceSeverity.Medium, EventSeverity.Information, 205619347u, 29626515u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli VA", null, TraceSeverity.Medium, EventSeverity.Information, 205619349u, 29626517u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli WidList", null, TraceSeverity.Medium, EventSeverity.Information, 205619350u, 29626518u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Words", null, TraceSeverity.Medium, EventSeverity.Information, 205619351u, 29626519u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli Workids", null, TraceSeverity.Medium, EventSeverity.Information, 205619352u, 29626520u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Tripoli YACC", null, TraceSeverity.Medium, EventSeverity.Information, 205619353u, 29626521u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("TripoliBufferCache", null, TraceSeverity.Medium, EventSeverity.Information, 205619354u, 29626522u, hidden: true, shadow: false),
			new SPDiagnosticsCategory("Used Component", null, TraceSeverity.Medium, EventSeverity.Information, 205619355u, 29626523u, hidden: true, shadow: false)
		});
	}
}
