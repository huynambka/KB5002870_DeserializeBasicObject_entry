using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics.Eventing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal static class TraceEventNativeMethods
{
	internal enum Win32Error
	{
		ERROR_SUCCESS = 0,
		ERROR_ACCESS_DENIED = 5,
		ERROR_ALREADY_EXISTS = 183,
		ERROR_WMI_INSTANCE_NOT_FOUND = 4201
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Size = 172)]
	internal struct TIME_ZONE_INFORMATION
	{
		public uint bias;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string standardName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8, ArraySubType = UnmanagedType.U2)]
		public ushort[] standardDate;

		public uint standardBias;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
		public string daylightName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8, ArraySubType = UnmanagedType.U2)]
		public ushort[] daylightDate;

		public uint daylightBias;
	}

	internal delegate bool EventTraceBufferCallback([In] IntPtr logfile);

	internal unsafe delegate void EventTraceEventCallback([In] EVENT_RECORD* rawData);

	internal struct WNODE_HEADER
	{
		public uint BufferSize;

		public uint ProviderId;

		public ulong HistoricalContext;

		public ulong TimeStamp;

		public Guid Guid;

		public uint ClientContext;

		public uint Flags;
	}

	internal struct EVENT_TRACE_PROPERTIES
	{
		public WNODE_HEADER Wnode;

		public uint BufferSize;

		public uint MinimumBuffers;

		public uint MaximumBuffers;

		public uint MaximumFileSize;

		public uint LogFileMode;

		public uint FlushTimer;

		public uint EnableFlags;

		public int AgeLimit;

		public uint NumberOfBuffers;

		public uint FreeBuffers;

		public uint EventsLost;

		public uint BuffersWritten;

		public uint LogBuffersLost;

		public uint RealTimeBuffersLost;

		public IntPtr LoggerThreadId;

		public uint LogFileNameOffset;

		public uint LoggerNameOffset;
	}

	internal enum TraceMessageFlags
	{
		Sequence = 1,
		Guid = 2,
		ComponentId = 4,
		Timestamp = 8,
		PerformanceTimestamp = 16,
		SystemInfo = 32,
		FlagMask = 65535
	}

	internal struct EVENT_TRACE_HEADER
	{
		public ushort Size;

		public ushort FieldTypeFlags;

		public byte Type;

		public byte Level;

		public ushort Version;

		public int ThreadId;

		public int ProcessId;

		public long TimeStamp;

		public Guid Guid;

		public int KernelTime;

		public int UserTime;
	}

	internal struct EVENT_TRACE
	{
		public EVENT_TRACE_HEADER Header;

		public uint InstanceId;

		public uint ParentInstanceId;

		public Guid ParentGuid;

		public IntPtr MofData;

		public int MofLength;

		public ETW_BUFFER_CONTEXT BufferContext;
	}

	internal struct TRACE_LOGFILE_HEADER
	{
		public uint BufferSize;

		public uint Version;

		public uint ProviderVersion;

		public uint NumberOfProcessors;

		public long EndTime;

		public uint TimerResolution;

		public uint MaximumFileSize;

		public uint LogFileMode;

		public uint BuffersWritten;

		public uint StartBuffers;

		public uint PointerSize;

		public uint EventsLost;

		public uint CpuSpeedInMHz;

		public IntPtr LoggerName;

		public IntPtr LogFileName;

		public TIME_ZONE_INFORMATION TimeZone;

		public long BootTime;

		public long PerfFreq;

		public long StartTime;

		public uint ReservedFlags;

		public uint BuffersLost;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct EVENT_TRACE_LOGFILEW
	{
		[MarshalAs(UnmanagedType.LPWStr)]
		public string LogFileName;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string LoggerName;

		public long CurrentTime;

		public uint BuffersRead;

		public uint LogFileMode;

		public EVENT_TRACE CurrentEvent;

		public TRACE_LOGFILE_HEADER LogfileHeader;

		public EventTraceBufferCallback BufferCallback;

		public int BufferSize;

		public int Filled;

		public int EventsLost;

		public EventTraceEventCallback EventCallback;

		public int IsKernelTrace;

		public IntPtr Context;
	}

	internal struct EVENT_HEADER
	{
		public ushort Size;

		public ushort HeaderType;

		public ushort Flags;

		public ushort EventProperty;

		public int ThreadId;

		public int ProcessId;

		public long TimeStamp;

		public Guid ProviderId;

		public ushort Id;

		public byte Version;

		public byte Channel;

		public byte Level;

		public byte Opcode;

		public ushort Task;

		public ulong Keyword;

		public int KernelTime;

		public int UserTime;

		public Guid ActivityId;
	}

	internal struct ETW_BUFFER_CONTEXT
	{
		public byte ProcessorNumber;

		public byte Alignment;

		public ushort LoggerId;
	}

	internal struct EVENT_RECORD
	{
		public EVENT_HEADER EventHeader;

		public ETW_BUFFER_CONTEXT BufferContext;

		public ushort ExtendedDataCount;

		public ushort UserDataLength;

		public IntPtr ExtendedData;

		public IntPtr UserData;

		public IntPtr UserContext;
	}

	[StructLayout(LayoutKind.Explicit)]
	internal struct EVENT_FILTER_DESCRIPTOR
	{
		[FieldOffset(0)]
		public unsafe byte* Ptr;

		[FieldOffset(8)]
		public int Size;

		[FieldOffset(12)]
		public int Type;
	}

	internal struct STACK_TRACING_EVENT_ID
	{
		public Guid EventGuid;

		public byte Type;

		private byte Reserved1;

		private byte Reserved2;

		private byte Reserved3;

		private byte Reserved4;

		private byte Reserved5;

		private byte Reserved6;

		private byte Reserved7;
	}

	[Flags]
	public enum EVENT_TRACE_MERGE_EXTENDED_DATA
	{
		NONE = 0,
		IMAGEID = 1,
		BUILDINFO = 2,
		VOLUME_MAPPING = 4,
		WINSAT = 8,
		EVENT_METADATA = 0x10
	}

	internal struct TOKEN_PRIVILEGES
	{
		public uint PrivilegeCount;

		public LUID Luid;

		public uint Attributes;
	}

	public struct LUID
	{
		public uint LowPart;

		public int HighPart;
	}

	internal const ulong INVALID_HANDLE_VALUE = ulong.MaxValue;

	internal const uint EVENT_TRACE_REAL_TIME_MODE = 256u;

	internal const uint PROCESS_TRACE_MODE_EVENT_RECORD = 268435456u;

	internal const uint EVENT_TRACE_FILE_MODE_NONE = 0u;

	internal const uint EVENT_TRACE_FILE_MODE_SEQUENTIAL = 1u;

	internal const uint EVENT_TRACE_FILE_MODE_CIRCULAR = 2u;

	internal const uint EVENT_TRACE_FILE_MODE_APPEND = 4u;

	internal const uint EVENT_TRACE_FILE_MODE_NEWFILE = 8u;

	internal const uint EVENT_TRACE_CONTROL_QUERY = 0u;

	internal const uint EVENT_TRACE_CONTROL_STOP = 1u;

	internal const uint EVENT_TRACE_CONTROL_UPDATE = 2u;

	internal const uint EVENT_TRACE_CONTROL_FLUSH = 3u;

	internal const uint WNODE_FLAG_TRACED_GUID = 131072u;

	internal const ushort EVENT_HEADER_FLAG_32_BIT_HEADER = 32;

	internal const ushort EVENT_HEADER_FLAG_64_BIT_HEADER = 64;

	internal const ushort EVENT_HEADER_FLAG_CLASSIC_HEADER = 256;

	internal const uint SE_PRIVILEGE_ENABLED_BY_DEFAULT = 1u;

	internal const uint SE_PRIVILEGE_ENABLED = 2u;

	internal const uint SE_PRIVILEGE_REMOVED = 4u;

	internal const uint SE_PRIVILEGE_USED_FOR_ACCESS = 2147483648u;

	internal const uint SE_SYSTEM_PROFILE_PRIVILEGE = 11u;

	internal static uint STANDARD_RIGHTS_REQUIRED = 983040u;

	internal static uint STANDARD_RIGHTS_READ = 131072u;

	internal static uint TOKEN_ASSIGN_PRIMARY = 1u;

	internal static uint TOKEN_DUPLICATE = 2u;

	internal static uint TOKEN_IMPERSONATE = 4u;

	internal static uint TOKEN_QUERY = 8u;

	internal static uint TOKEN_QUERY_SOURCE = 16u;

	internal static uint TOKEN_ADJUST_PRIVILEGES = 32u;

	internal static uint TOKEN_ADJUST_GROUPS = 64u;

	internal static uint TOKEN_ADJUST_SESSIONID = 256u;

	internal static uint TOKEN_READ = STANDARD_RIGHTS_READ | TOKEN_QUERY;

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "OpenTraceW", SetLastError = true)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern ulong OpenTrace([In][Out] ref EVENT_TRACE_LOGFILEW logfile);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern int ProcessTrace([In] ulong[] handleArray, [In] uint handleCount, [In] IntPtr StartTime, [In] IntPtr EndTime);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern int CloseTrace([In] ulong traceHandle);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern int QueryAllTraces([In] IntPtr propertyArray, [In] int propertyArrayCount, [In][Out] ref int sessionCount);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern int StartTrace(out ulong sessionHandle, [In] string sessionName, [In][Out] IntPtr properties);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern int EnableTrace([In] uint enable, [In] int enableFlag, [In] int enableLevel, [In] ref Guid controlGuid, [In] ulong sessionHandle);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern int EnableTraceEx([In] ref Guid ProviderId, [In] Guid* SourceId, [In] ulong TraceHandle, [In] int IsEnabled, [In] byte Level, [In] ulong MatchAnyKeyword, [In] ulong MatchAllKeyword, [In] uint EnableProperty, [In] EVENT_FILTER_DESCRIPTOR* filterData);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern int ControlTrace([In] ulong sessionHandle, [In] string sessionName, [In][Out] IntPtr properties, [In] uint controlCode);

	[DllImport("KernelTraceControl.dll", CharSet = CharSet.Unicode)]
	[SuppressUnmanagedCodeSecurity]
	internal unsafe static extern int StartKernelTrace(out ulong TraceHandle, IntPtr Properties, STACK_TRACING_EVENT_ID* StackTracingEventIds, int cStackTracingEventIds);

	[DllImport("KernelTraceControl.dll", CharSet = CharSet.Unicode)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern int CreateMergedTraceFile(string wszMergedFileName, string[] wszTraceFileNames, int cTraceFileNames, EVENT_TRACE_MERGE_EXTENDED_DATA dwExtendedDataFlags);

	[DllImport("advapi32.dll", SetLastError = true)]
	[SuppressUnmanagedCodeSecurity]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool OpenProcessToken([In] IntPtr ProcessHandle, [In] uint DesiredAccess, out IntPtr TokenHandle);

	[DllImport("advapi32.dll", SetLastError = true)]
	[SuppressUnmanagedCodeSecurity]
	[return: MarshalAs(UnmanagedType.Bool)]
	internal static extern bool AdjustTokenPrivileges([In] IntPtr TokenHandle, [In][MarshalAs(UnmanagedType.Bool)] bool DisableAllPrivileges, [In] ref TOKEN_PRIVILEGES NewState, [In] uint BufferLength, [In] IntPtr NullParam, [In] IntPtr ReturnLength);

	[DllImport("kernel32.dll")]
	[SuppressUnmanagedCodeSecurity]
	internal static extern bool CloseHandle([In] IntPtr hHandle);

	[DllImport("kernel32.dll", SetLastError = true)]
	[SuppressUnmanagedCodeSecurity]
	internal static extern void ZeroMemory(IntPtr handle, uint length);

	internal static int GetHRForLastWin32Error()
	{
		int lastWin32Error = Marshal.GetLastWin32Error();
		if ((lastWin32Error & 0x80000000u) == 2147483648u)
		{
			return lastWin32Error;
		}
		return (lastWin32Error & 0xFFFF) | -2147024896;
	}

	internal static int GetHRFromWin32(int dwErr)
	{
		if (dwErr == 0)
		{
			return 0;
		}
		return -2147024896 | (dwErr & 0xFFFF);
	}
}
