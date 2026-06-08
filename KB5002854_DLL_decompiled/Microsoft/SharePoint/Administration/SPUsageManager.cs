using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.Utilities.SequenceNumbers;
using Microsoft.SharePoint.WebControls;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.Administration;

[Guid("7E9120CB-1980-4b17-84FD-9B9F1C2E1943")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUsageManager : SPPersistedObject
{
	internal class TraceProvider
	{
		internal static class NativeMethods
		{
			internal struct EVENT_TRACE_HEADER_CLASS
			{
				public byte Type;

				public byte Level;

				public ushort Version;
			}

			internal struct EVENT_TRACE_HEADER
			{
				public ushort Size;

				public ushort FieldTypeFlags;

				public EVENT_TRACE_HEADER_CLASS Class;

				public uint ThreadId;

				public uint ProcessId;

				public long TimeStamp;

				public Guid Guid;

				public uint ClientContext;

				public uint Flags;
			}

			internal enum WMIDPREQUESTCODE
			{
				WMI_GET_ALL_DATA,
				WMI_GET_SINGLE_INSTANCE,
				WMI_SET_SINGLE_INSTANCE,
				WMI_SET_SINGLE_ITEM,
				WMI_ENABLE_EVENTS,
				WMI_DISABLE_EVENTS,
				WMI_ENABLE_COLLECTION,
				WMI_DISABLE_COLLECTION,
				WMI_REGINFO,
				WMI_EXECUTE_METHOD
			}

			internal struct EVENT_TRACE
			{
				public EVENT_TRACE_HEADER Header;

				public uint InstanceId;

				public uint ParentInstanceId;

				public Guid ParentGuid;

				public IntPtr MofData;

				public uint MofLength;

				public uint ClientContext;
			}

			internal struct SYSTEMTIME
			{
				private short wYear;

				private short wMonth;

				private short wDayOfWeek;

				private short wDay;

				private short wHour;

				private short wMinute;

				private short wSecond;

				private short wMilliseconds;
			}

			[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
			internal struct TIME_ZONE_INFORMATION
			{
				private uint Bias;

				[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
				private string StandardName;

				private SYSTEMTIME StandardDate;

				private uint StandardBias;

				[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
				private string DaylightName;

				private SYSTEMTIME DaylightDate;

				private uint DaylightBias;
			}

			internal struct TRACE_LOGFILE_HEADER
			{
				private uint BufferSize;

				private uint Version;

				private uint ProviderVersion;

				private uint NumberOfProcessors;

				private long EndTime;

				private uint TimerResolution;

				private uint MaximumFileSize;

				private uint LogFileMode;

				private uint BuffersWritten;

				private uint StartBuffers;

				private uint PointerSize;

				private uint EventsLost;

				private uint CpuSpeedInMHz;

				private IntPtr LoggerName;

				private IntPtr LogFileName;

				private TIME_ZONE_INFORMATION TimeZone;

				private long BootTime;

				private long PerfFreq;

				private long StartTime;

				private uint ReservedFlags;

				private uint BuffersLost;
			}

			internal struct EVENT_TRACE_LOGFILE
			{
				[MarshalAs(UnmanagedType.LPWStr)]
				public string LogFileName;

				[MarshalAs(UnmanagedType.LPWStr)]
				private string LoggerName;

				private ulong CurrentTime;

				private uint BuffersRead;

				private uint LogFileMode;

				private EVENT_TRACE CurrentEvent;

				private TRACE_LOGFILE_HEADER LogfileHeader;

				private IntPtr pBufferCallback;

				private uint BufferSize;

				private uint Filled;

				private uint EventsLost;

				public EventCallback pEventCallback;

				private uint IsKernelTrace;

				private IntPtr Context;
			}

			internal struct EVENT_DESCRIPTOR
			{
				public ushort Id;

				public byte Version;

				public byte Channel;

				public byte Level;

				public byte Opcode;

				public ushort Task;

				public ulong Keyword;
			}

			internal struct EVENT_DATA_DESCRIPTOR
			{
				public unsafe byte* data;

				public uint Size;

				public uint Reserved;
			}

			internal delegate void EventCallback(ref EVENT_TRACE pEvent);

			internal unsafe delegate uint EtwProc(WMIDPREQUESTCODE requestCode, IntPtr requestContext, uint* bufferSize, IntPtr buffer);

			internal const int TRACE_VERSION_CURRENT = 1;

			internal const int ERROR_SUCCESS = 0;

			internal const int ERROR_INVALID_PARAMETER = 87;

			internal const int ERROR_INVALID_HANDLE = 6;

			internal const int WNODE_FLAG_TRACED_GUID = 131072;

			internal static Guid EventTraceGuid = new Guid("{68fdd900-4a3e-11d1-84f4-0000f80464e3}");

			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal unsafe static extern uint RegisterTraceGuids([In] EtwProc cbFunc, [In] void* context, [In] ref Guid controlGuid, [In] uint guidCount, IntPtr guidReg, [In] string mofImagePath, [In] string mofResourceName, out ulong regHandle);

			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern uint UnregisterTraceGuids([In] ulong regHandle);

			[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
			internal static extern ulong GetTraceLoggerHandle([In] IntPtr Buffer);

			[DllImport("advapi32.dll")]
			internal unsafe static extern uint TraceEvent([In] ulong traceHandle, [In] byte* buffer);

			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			public static extern long OpenTraceW(ref EVENT_TRACE_LOGFILE Logfile);

			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			public static extern int ProcessTrace(long[] HandleArray, uint HandleCount, IntPtr StartTime, IntPtr EndTime);

			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			public static extern int CloseTrace(long TraceHandle);

			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			public unsafe static extern uint EventRegister([In] ref Guid providerId, IntPtr enableCallback, [In] void* context, out ulong regHandle);

			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			public static extern uint EventUnregister([In] ulong regHandle);

			[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			public static extern uint EventWrite([In] ulong regHandle, [In] ref EVENT_DESCRIPTOR EventDescriptor, uint UserDataCount, [MarshalAs(UnmanagedType.LPArray)] EVENT_DATA_DESCRIPTOR[] UserData);
		}

		internal sealed class TraceSessionHandle : SafeHandleMinusOneIsInvalid
		{
			private TraceSessionHandle()
				: base(ownsHandle: true)
			{
			}

			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			protected override bool ReleaseHandle()
			{
				return CloseTrace() == 0;
			}

			internal static bool IsNullOrInvalid(TraceSessionHandle traceHandle)
			{
				return traceHandle?.IsInvalid ?? true;
			}

			internal static TraceSessionHandle OpenTrace(string logFile, NativeMethods.EventCallback eventCallback)
			{
				if (string.IsNullOrEmpty(logFile))
				{
					throw new ArgumentNullException("logFile");
				}
				if (eventCallback == null)
				{
					throw new ArgumentNullException("eventCallback");
				}
				NativeMethods.EVENT_TRACE_LOGFILE Logfile = new NativeMethods.EVENT_TRACE_LOGFILE
				{
					LogFileName = logFile,
					pEventCallback = eventCallback
				};
				long value = NativeMethods.OpenTraceW(ref Logfile);
				TraceSessionHandle traceSessionHandle = new TraceSessionHandle();
				traceSessionHandle.SetHandle(new IntPtr(value));
				if (IsNullOrInvalid(traceSessionHandle))
				{
					Marshal.ThrowExceptionForHR(Marshal.GetHRForLastWin32Error());
				}
				return traceSessionHandle;
			}

			internal static int ProcessTrace(TraceSessionHandle traceHandle)
			{
				if (IsNullOrInvalid(traceHandle))
				{
					throw new ArgumentNullException("traceHandle");
				}
				int num = NativeMethods.ProcessTrace(new long[1] { traceHandle.handle.ToInt64() }, 1u, IntPtr.Zero, IntPtr.Zero);
				if (num != 0)
				{
					Marshal.ThrowExceptionForHR(Marshal.GetHRForLastWin32Error());
				}
				return num;
			}

			[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
			private int CloseTrace()
			{
				int num = 0;
				if (!base.IsClosed && !IsInvalid)
				{
					num = NativeMethods.CloseTrace(handle.ToInt64());
					if (num != 0)
					{
						ULS.SendTraceTag(943010424u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Could not close handle to usage log file. The last Win32 Error was: '{0}'.", Marshal.GetLastWin32Error());
					}
				}
				return num;
			}
		}

		public static Guid ETWSessionGuid = new Guid("{EAFDA664-5959-43f8-886E-D6EA3413420E}");

		private static ulong hTraceLog;

		private static ulong hTraceReg;

		private static bool fUseCrimsonAPI;

		public static BinaryFormatter formatter = new BinaryFormatter();

		private unsafe static NativeMethods.EtwProc etwControlCallback = ControlCallback;

		public TraceProvider()
		{
			OperatingSystem oSVersion = Environment.OSVersion;
			fUseCrimsonAPI = oSVersion.Version.Major >= 6;
			RegisterTraceProvider();
		}

		~TraceProvider()
		{
			UnregisterTraceProvider();
		}

		internal unsafe uint WriteTrace(SPUsageDefinition usageDefinition, SPUsageEntry usageEntry)
		{
			if (fUseCrimsonAPI)
			{
				if (hTraceReg == 0)
				{
					return 0u;
				}
				NativeMethods.EVENT_DATA_DESCRIPTOR[] array = new NativeMethods.EVENT_DATA_DESCRIPTOR[1];
				NativeMethods.EVENT_DESCRIPTOR EventDescriptor = default(NativeMethods.EVENT_DESCRIPTOR);
				byte[] array2 = SPUsageEntryTextFormatter.Serialize(usageDefinition, usageEntry);
				fixed (byte* data = &array2[0])
				{
					array[0].data = data;
					array[0].Size = (uint)array2.Length;
					array[0].Reserved = 0u;
					return NativeMethods.EventWrite(hTraceReg, ref EventDescriptor, 1u, array);
				}
			}
			if (hTraceLog == 0)
			{
				return 0u;
			}
			ushort num = (ushort)Marshal.SizeOf(typeof(NativeMethods.EVENT_TRACE_HEADER));
			byte[] array3 = SPUsageEntryTextFormatter.Serialize(usageDefinition, usageEntry);
			fixed (byte* ptr = &array3[0])
			{
				NativeMethods.EVENT_TRACE_HEADER* ptr2 = (NativeMethods.EVENT_TRACE_HEADER*)ptr;
				ptr2->Flags = 131072u;
				ptr2->Size = (ushort)(array3.Length + num);
				return NativeMethods.TraceEvent(hTraceLog, ptr);
			}
		}

		internal unsafe static void RegisterTraceProvider()
		{
			SecurityContext.RunAsProcess(delegate
			{
				if (fUseCrimsonAPI)
				{
					NativeMethods.EventRegister(ref ETWSessionGuid, IntPtr.Zero, null, out hTraceReg);
				}
				else
				{
					NativeMethods.RegisterTraceGuids(etwControlCallback, null, ref ETWSessionGuid, 0u, IntPtr.Zero, null, null, out hTraceReg);
				}
			});
		}

		internal static void UnregisterTraceProvider()
		{
			if (hTraceReg == 0)
			{
				return;
			}
			SecurityContext.RunAsProcess(delegate
			{
				if (fUseCrimsonAPI)
				{
					NativeMethods.EventUnregister(hTraceReg);
				}
				else
				{
					NativeMethods.UnregisterTraceGuids(hTraceReg);
				}
			});
			hTraceReg = 0uL;
		}

		private unsafe static uint ControlCallback(NativeMethods.WMIDPREQUESTCODE RequestCode, IntPtr Context, uint* InOutBufferSize, IntPtr Buffer)
		{
			uint result;
			switch (RequestCode)
			{
			case NativeMethods.WMIDPREQUESTCODE.WMI_ENABLE_EVENTS:
				hTraceLog = NativeMethods.GetTraceLoggerHandle(Buffer);
				result = 0u;
				break;
			case NativeMethods.WMIDPREQUESTCODE.WMI_DISABLE_EVENTS:
				hTraceLog = 0uL;
				result = 0u;
				break;
			default:
				result = 87u;
				break;
			}
			*InOutBufferSize = 0u;
			return result;
		}
	}

	[Guid("4C44C850-9550-4287-90B0-0A409B4DA258")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	private class UsageManagerServiceTimerJobDefinition : SPAdministrationServiceJobDefinition
	{
		public override string DisplayName => SPResource.GetString("UsageManagerServiceJobTitle");

		public override string Description => SPResource.GetString("UsageManagerServiceTimerJobDefinitionDescription");

		public UsageManagerServiceTimerJobDefinition()
		{
		}

		public UsageManagerServiceTimerJobDefinition(string name, SPService service, SPServer server, SPJobLockType lockType)
			: base(name, service, server, lockType)
		{
			base.Retry = true;
		}

		public override void Execute(Guid targetInstanceId)
		{
			ULS.SendTraceTag(943010425u, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "Executing {0} timer job", GetType());
			SPUsageManager child = base.Farm.GetChild<SPUsageManager>();
			if (child != null)
			{
				EnsureUsageLogDirectory(child);
				PushToRegistry(child);
			}
			else
			{
				ULS.SendTraceTag(943010426u, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Usage Manager should not be null");
			}
		}

		internal static void CreateTimerJob(SPFarm farm, SPServer server)
		{
			if (farm == null)
			{
				throw new ArgumentNullException("farm");
			}
			if (farm.WasJustCreated)
			{
				return;
			}
			string text = "UsageManagerServiceTimerJobDefinition";
			if (server != null)
			{
				text = text + ':' + server.Name;
			}
			UsageManagerServiceTimerJobDefinition value = farm.TimerService.JobDefinitions.GetValue<UsageManagerServiceTimerJobDefinition>(text);
			if (value != null)
			{
				try
				{
					value.Delete();
				}
				catch (ArgumentException)
				{
				}
			}
			value = new UsageManagerServiceTimerJobDefinition(text, farm.TimerService, server, SPJobLockType.None);
			value.Schedule = new SPOneTimeSchedule(DateTime.Now);
			value.Update(ensure: true);
			ULS.SendTraceTag(943010657u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "Successfully scheduled '{0}' Timer Job", text);
		}

		internal static void PushToRegistry(SPUsageManager UM)
		{
			try
			{
				using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS");
				if (registryKey != null)
				{
					registryKey.SetValue("UsageLogDir", UM.UsageLogDir, RegistryValueKind.String);
					registryKey.SetValue("UsageLogDiskUsageEnabled", UM.UsageLogDiskUsageEnabled, RegistryValueKind.DWord);
					registryKey.SetValue("UsageLogMaxSpaceGB", UM.UsageLogMaxSpaceGB, RegistryValueKind.DWord);
					registryKey.SetValue("UsageLogCutTime", UM.UsageLogCutTime, RegistryValueKind.DWord);
					registryKey.SetValue("UsageLogMaxFileSize", UM.UsageLogMaxFileSize, RegistryValueKind.DWord);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(943010658u, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Unable to access registry to save the registry key for the usage manager. Exception: {0}", ex);
				throw;
			}
		}

		internal static void EnsureUsageLogDirectory(SPUsageManager UM)
		{
			if (UM == null)
			{
				throw new ArgumentNullException("UM");
			}
			SPDiagnosticsService.EnsureLogDirectory(UM.UsageLogDir);
		}
	}

	internal const uint USAGE_SPACE_GB_MIN = 1u;

	internal const uint USAGE_SPACE_GB_MAX = 20u;

	internal const uint MAX_USAGELOGCUTTIME = 1440u;

	internal const uint MIN_USAGEFILESIZE = 524288u;

	internal const uint MAX_USAGEFILESIZE = 67108864u;

	internal const int MAX_USAGELOGDIRLENGTH = 181;

	private const uint DEFAULT_USAGE_SPACE_GB = 5u;

	private const uint DEFAULT_USAGELOGCUTTIME = 5u;

	private const uint DEFAULT_USAGELOGMAXFILESIZE = 67108864u;

	private const string REGISTRY_KEY_USAGE_LOG_DIR = "UsageLogDir";

	private const string REGISTRY_KEY_USAGE_LOG_MAX_SPACE_ENABLED = "UsageLogDiskUsageEnabled";

	private const string REGISTRY_KEY_USAGE_LOG_MAX_SPACE_GB = "UsageLogMaxSpaceGB";

	private const string REGISTRY_KEY_USAGE_LOG_CUT_TIME = "UsageLogCutTime";

	private const string REGISTRY_KEY_USAGE_LOG_MAX_FILE_SIZE = "UsageLogMaxFileSize";

	private const string USAGEMANAGER_KEY = "SPUsageManager.Local";

	private static readonly string syntheticTenantDomainPrefixSentinel = "a830edad9050849";

	private static TraceProvider TP = new TraceProvider();

	private static Guid ReplaceUserLoginWithPuidKillSwitch = new Guid("c4f2a41a-ce15-49c7-8d40-4590613072a7");

	[Persisted]
	private string _UsageLogDir;

	[Persisted]
	private uint _UsageLogMaxSpaceGB;

	[Persisted]
	private uint _UsageLogCutTime;

	[Persisted]
	private uint _UsageLogMaxFileSize;

	[Persisted]
	private bool _UsageLogDiskUsageEnabled = true;

	[Persisted]
	private bool _LoggingEnabled = true;

	[Persisted]
	private bool _FilteringEnabled = true;

	[Persisted]
	private bool _TableLockBulkImportEnabled;

	public string UsageLogDir
	{
		get
		{
			if (_UsageLogDir == null)
			{
				_UsageLogDir = GetLogFileDir();
			}
			return _UsageLogDir;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("UsageLogDir");
			}
			if (!SPUtilityInternal.IsLogLocationValid(value, 181))
			{
				throw new ArgumentException(SPResource.GetString("InvalidDirectoryName"));
			}
			_UsageLogDir = value;
		}
	}

	public uint UsageLogMaxSpaceGB
	{
		get
		{
			if (_UsageLogMaxSpaceGB < 1 || _UsageLogMaxSpaceGB > 20 || _UsageLogMaxSpaceGB == 0)
			{
				_UsageLogMaxSpaceGB = 5u;
			}
			return _UsageLogMaxSpaceGB;
		}
		set
		{
			if (value < 1 || value > 20)
			{
				throw new SPException(SPResource.GetString("ValueOutOfRange", "UsageLogMaxSpaceGB", 1u, 20u));
			}
			_UsageLogMaxSpaceGB = value;
		}
	}

	public bool UsageLogDiskUsageEnabled
	{
		get
		{
			return _UsageLogDiskUsageEnabled;
		}
		set
		{
			_UsageLogDiskUsageEnabled = value;
		}
	}

	public uint UsageLogCutTime
	{
		get
		{
			if (_UsageLogCutTime == 0 || _UsageLogCutTime > 1440)
			{
				_UsageLogCutTime = 5u;
			}
			return _UsageLogCutTime;
		}
		set
		{
			if (value == 0 || value > 1440)
			{
				throw new SPException(SPResource.GetString("ValueOutOfRange", "UsageLogCutTime", 1, 1440u));
			}
			_UsageLogCutTime = value;
		}
	}

	public uint UsageLogMaxFileSize
	{
		get
		{
			if (_UsageLogMaxFileSize < 524288 || _UsageLogMaxFileSize > 67108864)
			{
				_UsageLogMaxFileSize = 67108864u;
			}
			return _UsageLogMaxFileSize;
		}
		set
		{
			if (value < 524288 || value > 67108864)
			{
				throw new SPException(SPResource.GetString("ValueOutOfRange", "MaxUsageFileSize", 1, 67108864u));
			}
			_UsageLogMaxFileSize = value;
		}
	}

	public bool LoggingEnabled
	{
		get
		{
			return _LoggingEnabled;
		}
		set
		{
			_LoggingEnabled = value;
		}
	}

	internal bool TableLockBulkImportEnabled
	{
		get
		{
			return _TableLockBulkImportEnabled;
		}
		set
		{
			_TableLockBulkImportEnabled = value;
		}
	}

	public static SPUsageManager Local
	{
		get
		{
			SPUsageManager sPUsageManager = SPThreadContext.Items["SPUsageManager.Local"] as SPUsageManager;
			if (sPUsageManager == null)
			{
				SPFarm local = SPFarm.Local;
				if (local != null)
				{
					sPUsageManager = (SPUsageManager)(SPThreadContext.Items["SPUsageManager.Local"] = local.GetChild<SPUsageManager>(SPConstants.DefaultLocalObjectName));
				}
			}
			return sPUsageManager;
		}
	}

	public SPUsageDefinitionCollection RegisteredUsageDefinitions => new SPUsageDefinitionCollection(base.Farm, CompareUsageDefinition);

	internal bool FilteringEnabled
	{
		get
		{
			return _FilteringEnabled;
		}
		set
		{
			_FilteringEnabled = value;
		}
	}

	public SPUsageManager()
	{
	}

	public SPUsageManager(SPFarm farm)
		: base(SPConstants.DefaultLocalObjectName, farm)
	{
	}

	internal static string GetLogFileDir()
	{
		string result = null;
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0\\WSS");
			if (registryKey != null)
			{
				result = Convert.ToString(registryKey.GetValue("UsageLogDir"), CultureInfo.InvariantCulture);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1698260344u, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Unable to access registry to get the registry key for the usage manager. Exception: {0}", ex);
		}
		return result;
	}

	public static int CompareUsageDefinition(SPUsageDefinition left, SPUsageDefinition right)
	{
		return string.Compare(left.Description, right.Description, StringComparison.OrdinalIgnoreCase);
	}

	public bool LogUsage(SPUsageEntry usageEntry)
	{
		return LogUsageInternal(usageEntry, SPControl.TryGetContextWeb(HttpContext.Current));
	}

	internal bool LogUsageNative(SPUsageEntry usageEntry)
	{
		return LogUsageInternal(usageEntry, null);
	}

	private bool LogUsageInternal(SPUsageEntry usageEntry, SPWeb web)
	{
		bool result = false;
		try
		{
			if (usageEntry == null)
			{
				throw new ArgumentNullException("usageEntry");
			}
			if (!LoggingEnabled)
			{
				return true;
			}
			SPUsageDefinition sPUsageDefinition = null;
			Type parentType = usageEntry.ParentType;
			if (parentType != null)
			{
				sPUsageDefinition = (SPUsageDefinition)base.Farm.GetObject(usageEntry.ParentInstanceName, base.Farm.Id, parentType);
			}
			if (sPUsageDefinition != null && sPUsageDefinition.Enabled)
			{
				if (usageEntry.SiteSubscriptionId == Guid.Empty)
				{
					HttpContext current = HttpContext.Current;
					if (TryGetSiteSubscriptionId(current, web, usageEntry.PersistEmptySiteSubscriptionId, out var siteSubscriptionId))
					{
						usageEntry.SiteSubscriptionId = siteSubscriptionId;
					}
					if (usageEntry is SPFileUsageEntry sPFileUsageEntry && web != null)
					{
						sPFileUsageEntry.SiteUrl = web.Url;
						if (web.Site != null && web.Site.WebApplication != null)
						{
							sPFileUsageEntry.WebApplicationId = web.Site.WebApplication.Id;
						}
					}
				}
				if (usageEntry.FarmId == Guid.Empty)
				{
					usageEntry.FarmId = base.Farm.Id;
				}
				if (usageEntry.CorrelationId == Guid.Empty && !usageEntry.PersistEmptyCorrelationId)
				{
					usageEntry.CorrelationId = SPMonitoredScope.Current?.Id ?? ULS.CorrelationGet();
				}
				if (string.IsNullOrEmpty(usageEntry.User) || (!SPKillSwitch.IsActivated(ReplaceUserLoginWithPuidKillSwitch, "03/01/2018", "MI6_ReplaceUserLoginWithPuid") && SPGlobal.IsSPO && usageEntry.User.Contains("@")))
				{
					SPSecurity.IdentityLoggingInfo currentIdentityLoggingInfo = SPSecurity.GetCurrentIdentityLoggingInfo(useAnonymousLoggingInfo: false);
					if (SPKillSwitch.IsActivated(ReplaceUserLoginWithPuidKillSwitch, "03/01/2018", "MI6_ReplaceUserLoginWithPuid") || !SPGlobal.IsSPO)
					{
						if (currentIdentityLoggingInfo != null && !string.IsNullOrEmpty(currentIdentityLoggingInfo.Name))
						{
							usageEntry.User = currentIdentityLoggingInfo.Name;
						}
					}
					else if (currentIdentityLoggingInfo != null)
					{
						usageEntry.User = GetPUIDStringWithSpecialCases(currentIdentityLoggingInfo.Name, currentIdentityLoggingInfo.UserKey);
					}
					if (string.IsNullOrEmpty(usageEntry.User))
					{
						TryPopulateUserFromAuditRecord(usageEntry as SPLogEventUsageEntry);
					}
					if (!SPGlobal.IsSPO && string.IsNullOrEmpty(usageEntry.User))
					{
						usageEntry.User = Environment.UserDomainName.ToLowerInvariant() + "\\" + Environment.UserName.ToLowerInvariant();
					}
				}
				result = LogUsageEntry(sPUsageDefinition, usageEntry);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9058327u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Exception in LogUsageInternal's full method: " + ex.ToString());
		}
		return result;
	}

	private string GetPUIDStringWithSpecialCases(string userName, string userKey)
	{
		string result = string.Empty;
		if (string.IsNullOrEmpty(userName))
		{
			ULS.SendTraceTag(36508416u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "UserLogin was not present; returning empty PUID");
		}
		else if (string.IsNullOrEmpty(userKey))
		{
			ULS.SendTraceTag(36508417u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "UserKey was empty or null though UserName wasn't; returning empty PUID");
		}
		else
		{
			string text = string.Empty;
			if (userName.Contains(syntheticTenantDomainPrefixSentinel))
			{
				text = "_" + syntheticTenantDomainPrefixSentinel + ":";
			}
			else if (userName.EndsWith("app@sharepoint", StringComparison.OrdinalIgnoreCase))
			{
				text = "_AppAtSP:";
			}
			result = text + userKey.Replace("i:0h.f|membership|", string.Empty).Replace("@live.com", string.Empty);
		}
		return result;
	}

	private bool TryGetSiteSubscriptionId(HttpContext ctx, SPWeb web, bool persistEmptySiteSubscriptionId, out Guid siteSubscriptionId)
	{
		if (SPUtility.TryGetCurrentSiteSubscriptionId(ctx, web, out siteSubscriptionId))
		{
			return true;
		}
		if (!persistEmptySiteSubscriptionId && web == null && ctx != null && ctx.Items["HttpHandlerSPSiteSubscriptionId"] == null && TryForceGetSiteSubscriptionId(ctx, out siteSubscriptionId))
		{
			return true;
		}
		siteSubscriptionId = Guid.Empty;
		return false;
	}

	private bool TryForceGetSiteSubscriptionId(HttpContext ctx, out Guid siteSubscriptionId)
	{
		int num = 1;
		try
		{
			if (ctx.Items["LogUsageInternal_RecursionLevel"] != null)
			{
				num = (int)ctx.Items["LogUsageInternal_RecursionLevel"] + 1;
			}
			if (num > 3)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Maximum Recursion Level [{0}] reached!", new object[1] { 3 }));
			}
			ctx.Items["LogUsageInternal_RecursionLevel"] = num;
			try
			{
				Uri requestUri = SPAlternateUrl.ContextUri;
				if (ctx.Items["HttpHandlerSPSiteSubscriptionId"] != null)
				{
					ULS.SendTraceTag(22351945u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Monitorable, "Got subscriptionId from HttpContext after populating ContextUri");
					siteSubscriptionId = (Guid)ctx.Items["HttpHandlerSPSiteSubscriptionId"];
					return true;
				}
				ULS.SendTraceTag(22351946u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Monitorable, "Populating ContextUri did not load the current site subscription id, attempting to lookup the site info");
				string appHostHeaderRedirectDomain = null;
				string appSiteDomainPrefix = null;
				string subscriptionName = null;
				string appSiteDomainId = null;
				SPSite.LookupSiteInfo(SPFarm.Local, contextSite: true, swapSchemeForPathBasedSites: false, ref requestUri, out bool _, out Guid _, out Guid _, out Guid _, out siteSubscriptionId, out SPUrlZone _, out string _, out bool _, out bool _, out appHostHeaderRedirectDomain, out appSiteDomainPrefix, out subscriptionName, out appSiteDomainId, out Uri _);
				return true;
			}
			finally
			{
				HttpContext.Current.Items["LogUsageInternal_RecursionLevel"] = num - 1;
			}
		}
		catch (NullReferenceException ex)
		{
			ULS.SendTraceTag(22351947u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Could not get SubscriptionId in TryForceGetSiteSubscriptionId: {0}", ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(22351948u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Medium, "Exception in TryForceGetSiteSubscriptionId: {0}", ex2);
		}
		siteSubscriptionId = Guid.Empty;
		return false;
	}

	private void TryPopulateUserFromAuditRecord(SPLogEventUsageEntry usageEntry)
	{
		if (usageEntry == null)
		{
			return;
		}
		object value4;
		if (SPKillSwitch.IsActivated(ReplaceUserLoginWithPuidKillSwitch, "03/01/2018", "MI6_ReplaceUserLoginWithPuid"))
		{
			if (!(usageEntry.ParentInstanceName == typeof(SPUnifiedAuditEntry).Name) || !usageEntry.CustomProperties.TryGetValue("SerializedData", out var value))
			{
				return;
			}
			string text = value.ToString();
			int num = text.IndexOf("<UserId>\":\"", StringComparison.OrdinalIgnoreCase);
			int length = "<UserId>\":\"".Length;
			if (num <= 0)
			{
				return;
			}
			int num2 = num + length;
			int num3 = text.IndexOf("\"", num2, StringComparison.OrdinalIgnoreCase);
			while (text[num3 - 1] == '\\')
			{
				num3 = text.IndexOf("\"", num3 + 1, StringComparison.OrdinalIgnoreCase);
			}
			string text2 = text.Substring(num2, num3 - num2).Replace("\\\\", "\\").Replace("\\\"", "\"");
			if (usageEntry.CustomProperties.TryGetValue("UserKey", out var value2))
			{
				string value3 = value2.ToString();
				if (SPClaimEncodingManager.IsEncodedClaim(value3))
				{
					string originalIssuer = SPClaimEncodingManager.DecodeClaim(value3).OriginalIssuer;
					text2 = SPClaimEncodingManager.EncodeClaim(SPClaimTypes.UserLogonName, text2, SPClaimValueTypes.String, originalIssuer);
				}
			}
			usageEntry.User = text2;
		}
		else if (usageEntry.ParentInstanceName == typeof(SPUnifiedAuditEntry).Name && usageEntry.CustomProperties.TryGetValue("SerializedData", out value4))
		{
			string auditData = value4.ToString();
			string formattedKeyPattern = "<UserId>\":\"";
			string formattedKeyPattern2 = "UserKey\":\"";
			string text3 = ExtractValueFromAuditSerializedData(auditData, formattedKeyPattern, usageEntry);
			if (!SPGlobal.IsSPO)
			{
				usageEntry.User = text3;
				return;
			}
			string userKey = ExtractValueFromAuditSerializedData(auditData, formattedKeyPattern2, usageEntry);
			usageEntry.User = GetPUIDStringWithSpecialCases(text3, userKey);
		}
	}

	private string ExtractValueFromAuditSerializedData(string auditData, string formattedKeyPattern, SPLogEventUsageEntry usageEntry)
	{
		string text = string.Empty;
		int num = auditData.IndexOf(formattedKeyPattern, StringComparison.OrdinalIgnoreCase);
		int length = formattedKeyPattern.Length;
		if (num > -1)
		{
			int num2 = num + length;
			int num3 = auditData.IndexOf("\"", num2, StringComparison.OrdinalIgnoreCase);
			while (auditData[num3 - 1] == '\\')
			{
				num3 = auditData.IndexOf("\"", num3 + 1, StringComparison.OrdinalIgnoreCase);
			}
			text = auditData.Substring(num2, num3 - num2).Replace("\\\\", "\\").Replace("\\\"", "\"");
			if (formattedKeyPattern.Equals("<UserId>\":\"") && usageEntry.CustomProperties.TryGetValue("UserKey", out var value))
			{
				string value2 = value.ToString();
				if (SPClaimEncodingManager.IsEncodedClaim(value2))
				{
					string originalIssuer = SPClaimEncodingManager.DecodeClaim(value2).OriginalIssuer;
					text = SPClaimEncodingManager.EncodeClaim(SPClaimTypes.UserLogonName, text, SPClaimValueTypes.String, originalIssuer);
				}
			}
		}
		return text;
	}

	protected override void OnDeserialization()
	{
		if (SPSecurity.CurrentProcessIsTimerService())
		{
			SPUsageService.RegisterUsageTypes();
		}
	}

	public override void Update()
	{
		foreach (SPUsageDefinition registeredUsageDefinition in RegisteredUsageDefinitions)
		{
			base.Properties[registeredUsageDefinition.GetType().GUID] = registeredUsageDefinition.Id;
		}
		if (SPServer.LocalServerRole == SPServerRole.SingleServerFarm || SPServer.LocalServerRole == SPServerRole.SingleServer)
		{
			if (SPServer.LocalServerRole == SPServerRole.SingleServer)
			{
				ULS.SendTraceTag(7905506u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			}
			UsageManagerServiceTimerJobDefinition.EnsureUsageLogDirectory(this);
			UsageManagerServiceTimerJobDefinition.PushToRegistry(this);
		}
		else
		{
			UsageManagerServiceTimerJobDefinition.CreateTimerJob(base.Farm, null);
		}
		base.Update();
	}

	public override void Provision()
	{
		if (SPServer.LocalServerRole == SPServerRole.SingleServerFarm || SPServer.LocalServerRole == SPServerRole.SingleServer)
		{
			if (SPServer.LocalServerRole == SPServerRole.SingleServer)
			{
				ULS.SendTraceTag(7905507u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Unexpected usage of SPServerRole.SingleServer detected.  This server role is no longer supported.  Use SPServerRole.SingleServerFarm instead.");
			}
			UsageManagerServiceTimerJobDefinition.EnsureUsageLogDirectory(this);
			UsageManagerServiceTimerJobDefinition.PushToRegistry(this);
		}
		else
		{
			UsageManagerServiceTimerJobDefinition.CreateTimerJob(base.Farm, SPServer.Local);
		}
		base.Provision();
	}

	private static void LogUsageEntryToCil(SPUsageDefinition usageDefinition, SPUsageEntry usageEntry)
	{
		try
		{
			if (SPUtility.IsSandboxProcess())
			{
				ULS.SendTraceTag(21307477u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Logging to CIL is not supported in the SharePoint sandbox proxy process");
				return;
			}
			if (!usageDefinition.CILLoggingEnabled)
			{
				ULS.SendTraceTag(21307478u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.VerboseEx, "Usage Event {0} of type {1} is disabled for CIL", usageEntry.ParentInstanceName, usageEntry.GetType());
				return;
			}
			SPLogEventUsageEntry sPLogEventUsageEntry = usageEntry as SPLogEventUsageEntry;
			if (sPLogEventUsageEntry == null)
			{
				ULS.SendTraceTag(21307479u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.VerboseEx, "Logging Usage Event {0} of type {1} to CIL", usageEntry.ParentType, usageEntry.GetType());
				SPLogger.LogEvent(usageEntry, SPLogLevel.Information, "LogUsageEntryToCil", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Administration\\Usage\\SPUsageManager.cs", 1671);
				ULS.SendTraceTag(21307480u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.VerboseEx, "Logged Usage Event {0} of type {1} to CIL", usageEntry.ParentType, usageEntry.GetType());
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21307485u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Exception caught when logging to CIL: {0}", ex);
		}
	}

	internal static bool LogUsageEntry(SPUsageDefinition usageDefinition, SPUsageEntry usageEntry)
	{
		bool flag = false;
		uint num = 0u;
		if (usageEntry == null)
		{
			throw new ArgumentNullException("usageEntry");
		}
		if (usageDefinition == null)
		{
			throw new ArgumentNullException("usageDefinition");
		}
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose))
		{
			ULS.SendTraceTag(1680894074u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Starting write trace for type {0} with correlationID {1}", usageEntry.GetType(), usageEntry.CorrelationId);
		}
		usageEntry.Timestamp = DateTime.Now.ToUniversalTime();
		flag = (num = TP.WriteTrace(usageDefinition, usageEntry)) == 0;
		LogUsageEntryToCil(usageDefinition, usageEntry);
		if (flag && ULS.ShouldTrace(ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.VerboseEx))
		{
			ULS.SendTraceTag(1680894256u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.VerboseEx, "Successful wrote trace for type {0}", usageEntry.GetType());
		}
		if (!flag)
		{
			string text = usageEntry.GetType().ToString();
			if (usageEntry is SPLogEventUsageEntry sPLogEventUsageEntry)
			{
				text = text + ":" + sPLogEventUsageEntry.ParentInstanceName;
			}
			ULS.SendTraceTag(1680894257u, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Monitorable, "Write trace failed for type {0} with errorCode {1}", text, num);
		}
		if (usageEntry is SPLogEventUsageEntry sPLogEventUsageEntry2 && sPLogEventUsageEntry2.CustomProperties.TryGetValue("SequenceNumber", out var value) && (string)sPLogEventUsageEntry2.CustomProperties["EventType"] == "Microsoft.SharePoint.Instrumentation.DataContract.AuditingEvent")
		{
			SequenceMetricEmitter.EmitSequenceNumberMonitoredEvent((long)value, AuditPipelineCheckpoint.EmitToTrace);
		}
		return flag;
	}
}
