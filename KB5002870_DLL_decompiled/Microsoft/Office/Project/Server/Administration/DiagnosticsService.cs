using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Threading;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.Office.Project.Server.Administration;

[CLSCompliant(false)]
[Guid("4C80F624-7121-487c-A305-746281C07BE8")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DiagnosticsService : SPDiagnosticsServiceBase
{
	[Guid("A4E780D1-D5F2-4b43-9521-2B064A30F7CB")]
	private class DiagnosticsServiceTimerJobDefinition : SPJobDefinition
	{
		public override string Description => SPResource.GetString("DiagnosticsServiceJobDescription", new object[0]);

		public override string DisplayName => SPResource.GetString("DiagnosticsServiceJobTitle", new object[0]);

		public DiagnosticsServiceTimerJobDefinition()
		{
		}

		public DiagnosticsServiceTimerJobDefinition(string name, SPService service)
			: base(name, service, (SPServer)null, (SPJobLockType)0)
		{
		}

		public override void Execute(Guid targetInstanceId)
		{
			ULS.SendTraceTag(1664186166u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Executing {0} timer job", ((object)this).GetType());
			DiagnosticsService local = Local;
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

	private const string s_RegKeyRoot = "SOFTWARE\\Microsoft\\Office Server\\16.0\\Project";

	private static int MAX_THROTTLLING_CONFIG_SIZE = 8192;

	private static object s_lock = new object();

	private static readonly Guid s_EventPublisher = new Guid("b2178104-1b5b-4c20-8c8f-960678ced9e5");

	public static string UlsCapSid => "S-1-15-3-3360988622-3069885210";

	protected override string ResourceDll => GetResourceDllFromProviderGuid(s_EventPublisher);

	public override bool Hidden => true;

	public static DiagnosticsService Local => SPDiagnosticsServiceBase.GetLocal<DiagnosticsService>();

	public override string TypeName => SPUtility.GetLocalizedString("$Resources:proj_shared_diagnosticsservice_typename", "PrjAdmin", (uint)Thread.CurrentThread.CurrentUICulture.LCID);

	public DiagnosticsService()
	{
	}

	public DiagnosticsService(string name, SPFarm parent)
		: base(name, parent)
	{
		((SPService)this).AutoProvision = true;
	}

	private static string GetResourceDllFromProviderGuid(Guid eventPublisher)
	{
		string keyName = string.Format(CultureInfo.InvariantCulture, "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\WINEVT\\Publishers\\{0:B}", new object[1] { eventPublisher });
		return Registry.GetValue(keyName, "MessageFileName", null) as string;
	}

	public static DiagnosticsService LocalToFarm(SPFarm farm)
	{
		return SPDiagnosticsServiceBase.GetLocalToFarm<DiagnosticsService>(farm);
	}

	public override void Update()
	{
		ULS.SendTraceTag(1664185977u, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "In {0}.Update", ((object)this).GetType());
		((SPDiagnosticsServiceBase)this).Update();
		PushToRegistry(this, skipLogLocation: true);
		if (((SPPersistedObjectCollection<SPServiceInstance>)(object)((SPService)((SPPersistedObject)this).Farm.TimerService).Instances).Count > 1)
		{
			CreateTimerJob();
		}
		GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced);
		ULS.SendTraceTag(1664185978u, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "Leaving {0}.Update", ((object)this).GetType());
	}

	private void ConstructEventTraceConfig(byte[] traceConfig, byte[] eventConfig, IList<SPDiagnosticsServiceBase> diagnosticsServices)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<ushort, IDictionary<ushort, SPDiagnosticsCategory>> dictionary = new Dictionary<ushort, IDictionary<ushort, SPDiagnosticsCategory>>();
		Dictionary<ushort, ushort> dictionary2 = new Dictionary<ushort, ushort>();
		bool flag = false;
		foreach (SPDiagnosticsServiceBase diagnosticsService in diagnosticsServices)
		{
			foreach (SPDiagnosticsArea area in diagnosticsService.Areas)
			{
				foreach (SPDiagnosticsCategory category in area.Categories)
				{
					ULS.SendTraceTag(4577363u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Setting area '{0}', category '{1}' for service '{2}'({3}) trace level to '{4}'.", ((SPDiagnosticsItem)area).Name, ((SPDiagnosticsItem)category).Name, ((SPPersistedObject)diagnosticsService).TypeName, ((object)diagnosticsService).GetType().ToString(), ((object)category.TraceSeverity).ToString());
					if (((SPDiagnosticsItem)category).Id == uint.MaxValue && string.Compare(((SPDiagnosticsItem)category).Name, "Unknown", StringComparison.OrdinalIgnoreCase) == 0)
					{
						traceConfig[0] = (byte)TraceSeverityToULSTraceSeverity(category.TraceSeverity);
						eventConfig[0] = (byte)EventSeverityToULSEventSeverity(category.EventSeverity);
						flag = true;
						continue;
					}
					uint id = ((SPDiagnosticsItem)category).Id;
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
			traceConfig[0] = (byte)TraceSeverityToULSTraceSeverity((TraceSeverity)100);
			eventConfig[0] = (byte)EventSeverityToULSEventSeverity((EventSeverity)100);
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
					SPDiagnosticsCategory val = dictionary3[num4];
					traceConfig[num2] = (byte)TraceSeverityToULSTraceSeverity(val.TraceSeverity);
					eventConfig[num2] = (byte)EventSeverityToULSEventSeverity(val.EventSeverity);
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
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		if ((int)sev <= 40)
		{
			if ((int)sev <= 10)
			{
				if ((int)sev == 0)
				{
					return (ULSEventSeverity)0;
				}
				if ((int)sev == 10)
				{
					goto IL_0051;
				}
			}
			else
			{
				if ((int)sev == 20 || (int)sev == 30)
				{
					goto IL_0051;
				}
				if ((int)sev == 40)
				{
					return ULSEventSeverity.Error;
				}
			}
		}
		else if ((int)sev <= 70)
		{
			if ((int)sev == 50 || (int)sev == 60)
			{
				return ULSEventSeverity.Warning;
			}
			if ((int)sev == 70)
			{
				goto IL_005a;
			}
		}
		else
		{
			if ((int)sev == 80)
			{
				goto IL_005a;
			}
			if ((int)sev != 90 && (int)sev == 100)
			{
			}
		}
		return ULSEventSeverity.Verbose;
		IL_005a:
		return ULSEventSeverity.Informational;
		IL_0051:
		return ULSEventSeverity.Critical;
	}

	internal static ULSTraceLevel TraceSeverityToULSTraceSeverity(TraceSeverity traceSeverity)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Invalid comparison between Unknown and I4
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if ((int)traceSeverity <= 15)
		{
			if ((int)traceSeverity == 0)
			{
				return (ULSTraceLevel)0;
			}
			if ((int)traceSeverity == 10)
			{
				return ULSTraceLevel.Unexpected;
			}
			if ((int)traceSeverity == 15)
			{
				return ULSTraceLevel.Monitorable;
			}
		}
		else if ((int)traceSeverity <= 50)
		{
			if ((int)traceSeverity == 20)
			{
				return ULSTraceLevel.High;
			}
			if ((int)traceSeverity == 50)
			{
				return ULSTraceLevel.Medium;
			}
		}
		else
		{
			if ((int)traceSeverity == 100)
			{
				return ULSTraceLevel.Verbose;
			}
			if ((int)traceSeverity == 200)
			{
				return ULSTraceLevel.VerboseEx;
			}
		}
		return ULSTraceLevel.Verbose;
	}

	public void CreateTimerJob()
	{
		//IL_007c: Expected O, but got Unknown
		//IL_00ab: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		lock (s_lock)
		{
			bool flag = false;
			int num = 0;
			while (!flag)
			{
				try
				{
					DiagnosticsServiceTimerJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)((SPPersistedObject)this).Farm.TimerService).JobDefinitions).GetValue<DiagnosticsServiceTimerJobDefinition>("DiagnosticsServiceTimerJobDefinition");
					if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
					{
						((SPPersistedObject)value).Delete();
					}
				}
				catch (ArgumentException)
				{
				}
				try
				{
					DiagnosticsServiceTimerJobDefinition diagnosticsServiceTimerJobDefinition = new DiagnosticsServiceTimerJobDefinition("DiagnosticsServiceTimerJobDefinition", (SPService)(object)((SPPersistedObject)this).Farm.TimerService);
					((SPJobDefinition)diagnosticsServiceTimerJobDefinition).Schedule = (SPSchedule)new SPOneTimeSchedule(DateTime.Now);
					((SPPersistedObject)diagnosticsServiceTimerJobDefinition).Update();
					flag = true;
				}
				catch (SPDuplicateObjectException ex2)
				{
					SPDuplicateObjectException ex3 = ex2;
					ULS.SendTraceTag(2174991u, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Scheduling DiagnosticsService Timer Job failed. {0}", ((object)ex3).ToString());
				}
				catch (SPDeletedConcurrencyException ex4)
				{
					SPDeletedConcurrencyException ex5 = ex4;
					ULS.SendTraceTag(2174992u, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Scheduling DiagnosticsService Timer Job failed. {0}", ((object)ex5).ToString());
				}
				if (!flag)
				{
					if (++num > 50)
					{
						ULS.SendTraceTag(2174993u, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Retry count for scheduling DiagnosticsService Timer Job hit maximum count {0}. Retrying stopped and throwing an SPException.", 50.ToString(CultureInfo.CurrentCulture));
						throw new SPException(SPResource.GetString("FailedToScheduleDiagnosticsServiceTimerJob", new object[0]));
					}
					Thread.Sleep(500 * num);
					ULS.SendTraceTag(2174994u, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Retrying (attempt {0}) scheduling DiagnosticsService Timer Job", num.ToString(CultureInfo.CurrentCulture));
				}
			}
			ULS.SendTraceTag(1664186162u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Successfully scheduled DiagnosticsService Timer Job");
		}
	}

	private static void PushToRegistry(DiagnosticsService diagnosticsConfig, bool skipLogLocation)
	{
		ULS.SendTraceTag(4577364u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Pushing config to registry");
		if ((SPPersistedObject)(object)diagnosticsConfig == (SPPersistedObject)null)
		{
			return;
		}
		string subkey = "SOFTWARE\\Microsoft\\Office Server\\16.0\\Project";
		try
		{
			byte[] array = new byte[MAX_THROTTLLING_CONFIG_SIZE];
			byte[] array2 = new byte[MAX_THROTTLLING_CONFIG_SIZE];
			List<SPDiagnosticsServiceBase> list = new List<SPDiagnosticsServiceBase>();
			list.Add((SPDiagnosticsServiceBase)(object)diagnosticsConfig);
			diagnosticsConfig.ConstructEventTraceConfig(array2, array, list);
			using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey(subkey);
			if (registryKey == null)
			{
				return;
			}
			registryKey.SetValue("EventThreshold", array, RegistryValueKind.Binary);
			registryKey.SetValue("TraceThreshold", array2, RegistryValueKind.Binary);
			SPDiagnosticsService local = SPDiagnosticsService.Local;
			if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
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
					SPFarm farm = ((SPPersistedObject)diagnosticsConfig).Farm;
					if ((SPPersistedObject)(object)farm != (SPPersistedObject)null)
					{
						registryKey2.SetValue("UID", ((SPPersistedObject)farm).Id.ToByteArray(), RegistryValueKind.Binary);
					}
				}
			}
			ULS.SendTraceTag(1664186163u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Successfully saved {0} config.", ((object)diagnosticsConfig).GetType());
		}
		catch (SecurityException ex)
		{
			ULS.SendTraceTag(4577365u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "SecurityException trying to save {0} config: {1}", ((object)diagnosticsConfig).GetType(), ex.ToString());
		}
		catch (UnauthorizedAccessException ex2)
		{
			ULS.SendTraceTag(1664186164u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Unable to access registry to save {0} config: {1}", ((object)diagnosticsConfig).GetType(), ex2.ToString());
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(4577366u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Unexpected exception saving {0} config: {1}", ((object)diagnosticsConfig).GetType(), ex3.ToString());
			throw;
		}
	}

	protected override IEnumerable<SPDiagnosticsArea> ProvideAreas()
	{
		yield return new SPDiagnosticsArea("Project Server", 2719416320u, 2719416320u, false, (IEnumerable<SPDiagnosticsCategory>)new List<SPDiagnosticsCategory>
		{
			new SPDiagnosticsCategory("Unknown", (string)null, (TraceSeverity)50, (EventSeverity)40, 0u, uint.MaxValue, true, true),
			new SPDiagnosticsCategory("Active Cache Load", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449091u, 186740739u, false, false),
			new SPDiagnosticsCategory("Active Cache operations", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449089u, 186740737u, false, false),
			new SPDiagnosticsCategory("Active Cache Resource Load", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449090u, 186740738u, false, false),
			new SPDiagnosticsCategory("Active Cache Save", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449092u, 186740740u, false, false),
			new SPDiagnosticsCategory("Active Directory Sync", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449093u, 186740741u, false, false),
			new SPDiagnosticsCategory("Administration", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449120u, 186740768u, false, false),
			new SPDiagnosticsCategory("Analysis Cube Building", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449099u, 186740747u, false, false),
			new SPDiagnosticsCategory("Analytics Logs", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449136u, 186740784u, false, false),
			new SPDiagnosticsCategory("Archive, Restore", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449097u, 186740745u, false, false),
			new SPDiagnosticsCategory("Backend Communication", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449135u, 186740783u, false, false),
			new SPDiagnosticsCategory("Calendars", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449098u, 186740746u, false, false),
			new SPDiagnosticsCategory("Database", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449123u, 186740771u, false, false),
			new SPDiagnosticsCategory("Drivers and Prioritizations", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449094u, 186740742u, false, false),
			new SPDiagnosticsCategory("Engagements", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449137u, 186740785u, false, false),
			new SPDiagnosticsCategory("Exchange Sync", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449118u, 186740766u, false, false),
			new SPDiagnosticsCategory("General", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449107u, 186740755u, false, false),
			new SPDiagnosticsCategory("Global", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449100u, 186740748u, false, false),
			new SPDiagnosticsCategory("InProcess Service Host", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449131u, 186740779u, false, false),
			new SPDiagnosticsCategory("Logging Correlation Data", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449139u, 71729154u, false, true),
			new SPDiagnosticsCategory("Micro Trace", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449141u, 71729156u, false, true),
			new SPDiagnosticsCategory("Notifications", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449101u, 186740749u, false, false),
			new SPDiagnosticsCategory("Portfolio Strategy Optimizer", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449095u, 186740743u, false, false),
			new SPDiagnosticsCategory("Portfolio Strategy Planner", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449096u, 186740744u, false, false),
			new SPDiagnosticsCategory("Project Calculation Service (M)", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449126u, 186740774u, false, false),
			new SPDiagnosticsCategory("Project Calculation Service (N)", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449133u, 186740781u, false, false),
			new SPDiagnosticsCategory("Project Server Cache", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449121u, 186740769u, false, false),
			new SPDiagnosticsCategory("Project Server Database", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449128u, 186740776u, false, false),
			new SPDiagnosticsCategory("Project Server OData", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449125u, 186740773u, false, false),
			new SPDiagnosticsCategory("Project Server Shared", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449122u, 186740770u, false, false),
			new SPDiagnosticsCategory("Project Server SQL Batch", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449129u, 186740777u, false, false),
			new SPDiagnosticsCategory("Project Server Timeline", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449130u, 186740778u, false, false),
			new SPDiagnosticsCategory("Project Server Upgrade", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449132u, 186740780u, false, false),
			new SPDiagnosticsCategory("Project Server Workflow", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449117u, 186740765u, false, false),
			new SPDiagnosticsCategory("Project Web App", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449116u, 186740764u, false, false),
			new SPDiagnosticsCategory("Provisioning", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449108u, 186740756u, false, false),
			new SPDiagnosticsCategory("Queue", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449109u, 186740757u, false, false),
			new SPDiagnosticsCategory("Queue Jobs", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449134u, 186740782u, false, false),
			new SPDiagnosticsCategory("Reporting", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449104u, 186740752u, false, false),
			new SPDiagnosticsCategory("Resource", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449105u, 186740753u, false, false),
			new SPDiagnosticsCategory("Security", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449106u, 186740754u, false, false),
			new SPDiagnosticsCategory("Server BI", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449119u, 186740767u, false, false),
			new SPDiagnosticsCategory("Server-Side Events", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449110u, 186740758u, false, false),
			new SPDiagnosticsCategory("Server-side Project Operations", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449102u, 186740750u, false, false),
			new SPDiagnosticsCategory("Shared Services", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449124u, 186740772u, false, false),
			new SPDiagnosticsCategory("Sharepoint Integration", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449111u, 186740759u, false, false),
			new SPDiagnosticsCategory("SQM", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449140u, 71729155u, false, true),
			new SPDiagnosticsCategory("Status Reports", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449113u, 186740761u, false, false),
			new SPDiagnosticsCategory("Summary Resource Assignments", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449114u, 186740762u, false, false),
			new SPDiagnosticsCategory("Task Statusing and Updates", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449112u, 186740760u, false, false),
			new SPDiagnosticsCategory("Timesheet", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449115u, 186740763u, false, false),
			new SPDiagnosticsCategory("Unified Logging Service", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449138u, 71729153u, false, true),
			new SPDiagnosticsCategory("Work Management", (string)null, (TraceSeverity)50, (EventSeverity)80, 2719449127u, 186740775u, false, false)
		});
	}
}
