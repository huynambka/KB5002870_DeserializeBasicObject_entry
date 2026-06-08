using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Diagnostics.Eventing
{
	// Token: 0x020019A4 RID: 6564
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal static class TraceEventNativeMethods
	{
		// Token: 0x06010978 RID: 67960
		[SuppressUnmanagedCodeSecurity]
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "OpenTraceW", SetLastError = true)]
		internal static extern ulong OpenTrace([In] [Out] ref TraceEventNativeMethods.EVENT_TRACE_LOGFILEW logfile);

		// Token: 0x06010979 RID: 67961
		[SuppressUnmanagedCodeSecurity]
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern int ProcessTrace([In] ulong[] handleArray, [In] uint handleCount, [In] IntPtr StartTime, [In] IntPtr EndTime);

		// Token: 0x0601097A RID: 67962
		[SuppressUnmanagedCodeSecurity]
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern int CloseTrace([In] ulong traceHandle);

		// Token: 0x0601097B RID: 67963
		[SuppressUnmanagedCodeSecurity]
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern int QueryAllTraces([In] IntPtr propertyArray, [In] int propertyArrayCount, [In] [Out] ref int sessionCount);

		// Token: 0x0601097C RID: 67964
		[SuppressUnmanagedCodeSecurity]
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern int StartTrace(out ulong sessionHandle, [In] string sessionName, [In] [Out] IntPtr properties);

		// Token: 0x0601097D RID: 67965
		[SuppressUnmanagedCodeSecurity]
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern int EnableTrace([In] uint enable, [In] int enableFlag, [In] int enableLevel, [In] ref Guid controlGuid, [In] ulong sessionHandle);

		// Token: 0x0601097E RID: 67966
		[SuppressUnmanagedCodeSecurity]
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal unsafe static extern int EnableTraceEx([In] ref Guid ProviderId, [In] Guid* SourceId, [In] ulong TraceHandle, [In] int IsEnabled, [In] byte Level, [In] ulong MatchAnyKeyword, [In] ulong MatchAllKeyword, [In] uint EnableProperty, [In] TraceEventNativeMethods.EVENT_FILTER_DESCRIPTOR* filterData);

		// Token: 0x0601097F RID: 67967
		[SuppressUnmanagedCodeSecurity]
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern int ControlTrace([In] ulong sessionHandle, [In] string sessionName, [In] [Out] IntPtr properties, [In] uint controlCode);

		// Token: 0x06010980 RID: 67968
		[SuppressUnmanagedCodeSecurity]
		[DllImport("KernelTraceControl.dll", CharSet = CharSet.Unicode)]
		internal unsafe static extern int StartKernelTrace(out ulong TraceHandle, IntPtr Properties, TraceEventNativeMethods.STACK_TRACING_EVENT_ID* StackTracingEventIds, int cStackTracingEventIds);

		// Token: 0x06010981 RID: 67969
		[SuppressUnmanagedCodeSecurity]
		[DllImport("KernelTraceControl.dll", CharSet = CharSet.Unicode)]
		internal static extern int CreateMergedTraceFile(string wszMergedFileName, string[] wszTraceFileNames, int cTraceFileNames, TraceEventNativeMethods.EVENT_TRACE_MERGE_EXTENDED_DATA dwExtendedDataFlags);

		// Token: 0x06010982 RID: 67970
		[SuppressUnmanagedCodeSecurity]
		[DllImport("advapi32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool OpenProcessToken([In] IntPtr ProcessHandle, [In] uint DesiredAccess, out IntPtr TokenHandle);

		// Token: 0x06010983 RID: 67971
		[SuppressUnmanagedCodeSecurity]
		[DllImport("advapi32.dll", SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool AdjustTokenPrivileges([In] IntPtr TokenHandle, [MarshalAs(UnmanagedType.Bool)] [In] bool DisableAllPrivileges, [In] ref TraceEventNativeMethods.TOKEN_PRIVILEGES NewState, [In] uint BufferLength, [In] IntPtr NullParam, [In] IntPtr ReturnLength);

		// Token: 0x06010984 RID: 67972
		[SuppressUnmanagedCodeSecurity]
		[DllImport("kernel32.dll")]
		internal static extern bool CloseHandle([In] IntPtr hHandle);

		// Token: 0x06010985 RID: 67973
		[SuppressUnmanagedCodeSecurity]
		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern void ZeroMemory(IntPtr handle, uint length);

		// Token: 0x06010986 RID: 67974 RVA: 0x0065E8C4 File Offset: 0x0065CAC4
		internal static int GetHRForLastWin32Error()
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (((long)lastWin32Error & (long)((ulong)(-2147483648))) == (long)((ulong)(-2147483648)))
			{
				return lastWin32Error;
			}
			return (lastWin32Error & 65535) | -2147024896;
		}

		// Token: 0x06010987 RID: 67975 RVA: 0x0065E8F7 File Offset: 0x0065CAF7
		internal static int GetHRFromWin32(int dwErr)
		{
			if (dwErr == 0)
			{
				return 0;
			}
			return -2147024896 | (dwErr & 65535);
		}

		// Token: 0x0400A976 RID: 43382
		internal const ulong INVALID_HANDLE_VALUE = 18446744073709551615UL;

		// Token: 0x0400A977 RID: 43383
		internal const uint EVENT_TRACE_REAL_TIME_MODE = 256U;

		// Token: 0x0400A978 RID: 43384
		internal const uint PROCESS_TRACE_MODE_EVENT_RECORD = 268435456U;

		// Token: 0x0400A979 RID: 43385
		internal const uint EVENT_TRACE_FILE_MODE_NONE = 0U;

		// Token: 0x0400A97A RID: 43386
		internal const uint EVENT_TRACE_FILE_MODE_SEQUENTIAL = 1U;

		// Token: 0x0400A97B RID: 43387
		internal const uint EVENT_TRACE_FILE_MODE_CIRCULAR = 2U;

		// Token: 0x0400A97C RID: 43388
		internal const uint EVENT_TRACE_FILE_MODE_APPEND = 4U;

		// Token: 0x0400A97D RID: 43389
		internal const uint EVENT_TRACE_FILE_MODE_NEWFILE = 8U;

		// Token: 0x0400A97E RID: 43390
		internal const uint EVENT_TRACE_CONTROL_QUERY = 0U;

		// Token: 0x0400A97F RID: 43391
		internal const uint EVENT_TRACE_CONTROL_STOP = 1U;

		// Token: 0x0400A980 RID: 43392
		internal const uint EVENT_TRACE_CONTROL_UPDATE = 2U;

		// Token: 0x0400A981 RID: 43393
		internal const uint EVENT_TRACE_CONTROL_FLUSH = 3U;

		// Token: 0x0400A982 RID: 43394
		internal const uint WNODE_FLAG_TRACED_GUID = 131072U;

		// Token: 0x0400A983 RID: 43395
		internal const ushort EVENT_HEADER_FLAG_32_BIT_HEADER = 32;

		// Token: 0x0400A984 RID: 43396
		internal const ushort EVENT_HEADER_FLAG_64_BIT_HEADER = 64;

		// Token: 0x0400A985 RID: 43397
		internal const ushort EVENT_HEADER_FLAG_CLASSIC_HEADER = 256;

		// Token: 0x0400A986 RID: 43398
		internal const uint SE_PRIVILEGE_ENABLED_BY_DEFAULT = 1U;

		// Token: 0x0400A987 RID: 43399
		internal const uint SE_PRIVILEGE_ENABLED = 2U;

		// Token: 0x0400A988 RID: 43400
		internal const uint SE_PRIVILEGE_REMOVED = 4U;

		// Token: 0x0400A989 RID: 43401
		internal const uint SE_PRIVILEGE_USED_FOR_ACCESS = 2147483648U;

		// Token: 0x0400A98A RID: 43402
		internal const uint SE_SYSTEM_PROFILE_PRIVILEGE = 11U;

		// Token: 0x0400A98B RID: 43403
		internal static uint STANDARD_RIGHTS_REQUIRED = 983040U;

		// Token: 0x0400A98C RID: 43404
		internal static uint STANDARD_RIGHTS_READ = 131072U;

		// Token: 0x0400A98D RID: 43405
		internal static uint TOKEN_ASSIGN_PRIMARY = 1U;

		// Token: 0x0400A98E RID: 43406
		internal static uint TOKEN_DUPLICATE = 2U;

		// Token: 0x0400A98F RID: 43407
		internal static uint TOKEN_IMPERSONATE = 4U;

		// Token: 0x0400A990 RID: 43408
		internal static uint TOKEN_QUERY = 8U;

		// Token: 0x0400A991 RID: 43409
		internal static uint TOKEN_QUERY_SOURCE = 16U;

		// Token: 0x0400A992 RID: 43410
		internal static uint TOKEN_ADJUST_PRIVILEGES = 32U;

		// Token: 0x0400A993 RID: 43411
		internal static uint TOKEN_ADJUST_GROUPS = 64U;

		// Token: 0x0400A994 RID: 43412
		internal static uint TOKEN_ADJUST_SESSIONID = 256U;

		// Token: 0x0400A995 RID: 43413
		internal static uint TOKEN_READ = TraceEventNativeMethods.STANDARD_RIGHTS_READ | TraceEventNativeMethods.TOKEN_QUERY;

		// Token: 0x020019A5 RID: 6565
		internal enum Win32Error
		{
			// Token: 0x0400A997 RID: 43415
			ERROR_SUCCESS,
			// Token: 0x0400A998 RID: 43416
			ERROR_ACCESS_DENIED = 5,
			// Token: 0x0400A999 RID: 43417
			ERROR_ALREADY_EXISTS = 183,
			// Token: 0x0400A99A RID: 43418
			ERROR_WMI_INSTANCE_NOT_FOUND = 4201
		}

		// Token: 0x020019A6 RID: 6566
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Size = 172)]
		internal struct TIME_ZONE_INFORMATION
		{
			// Token: 0x0400A99B RID: 43419
			public uint bias;

			// Token: 0x0400A99C RID: 43420
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string standardName;

			// Token: 0x0400A99D RID: 43421
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8, ArraySubType = UnmanagedType.U2)]
			public ushort[] standardDate;

			// Token: 0x0400A99E RID: 43422
			public uint standardBias;

			// Token: 0x0400A99F RID: 43423
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string daylightName;

			// Token: 0x0400A9A0 RID: 43424
			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 8, ArraySubType = UnmanagedType.U2)]
			public ushort[] daylightDate;

			// Token: 0x0400A9A1 RID: 43425
			public uint daylightBias;
		}

		// Token: 0x020019A7 RID: 6567
		// (Invoke) Token: 0x0601098A RID: 67978
		internal delegate bool EventTraceBufferCallback([In] IntPtr logfile);

		// Token: 0x020019A8 RID: 6568
		// (Invoke) Token: 0x0601098E RID: 67982
		internal unsafe delegate void EventTraceEventCallback([In] TraceEventNativeMethods.EVENT_RECORD* rawData);

		// Token: 0x020019A9 RID: 6569
		internal struct WNODE_HEADER
		{
			// Token: 0x0400A9A2 RID: 43426
			public uint BufferSize;

			// Token: 0x0400A9A3 RID: 43427
			public uint ProviderId;

			// Token: 0x0400A9A4 RID: 43428
			public ulong HistoricalContext;

			// Token: 0x0400A9A5 RID: 43429
			public ulong TimeStamp;

			// Token: 0x0400A9A6 RID: 43430
			public Guid Guid;

			// Token: 0x0400A9A7 RID: 43431
			public uint ClientContext;

			// Token: 0x0400A9A8 RID: 43432
			public uint Flags;
		}

		// Token: 0x020019AA RID: 6570
		internal struct EVENT_TRACE_PROPERTIES
		{
			// Token: 0x0400A9A9 RID: 43433
			public TraceEventNativeMethods.WNODE_HEADER Wnode;

			// Token: 0x0400A9AA RID: 43434
			public uint BufferSize;

			// Token: 0x0400A9AB RID: 43435
			public uint MinimumBuffers;

			// Token: 0x0400A9AC RID: 43436
			public uint MaximumBuffers;

			// Token: 0x0400A9AD RID: 43437
			public uint MaximumFileSize;

			// Token: 0x0400A9AE RID: 43438
			public uint LogFileMode;

			// Token: 0x0400A9AF RID: 43439
			public uint FlushTimer;

			// Token: 0x0400A9B0 RID: 43440
			public uint EnableFlags;

			// Token: 0x0400A9B1 RID: 43441
			public int AgeLimit;

			// Token: 0x0400A9B2 RID: 43442
			public uint NumberOfBuffers;

			// Token: 0x0400A9B3 RID: 43443
			public uint FreeBuffers;

			// Token: 0x0400A9B4 RID: 43444
			public uint EventsLost;

			// Token: 0x0400A9B5 RID: 43445
			public uint BuffersWritten;

			// Token: 0x0400A9B6 RID: 43446
			public uint LogBuffersLost;

			// Token: 0x0400A9B7 RID: 43447
			public uint RealTimeBuffersLost;

			// Token: 0x0400A9B8 RID: 43448
			public IntPtr LoggerThreadId;

			// Token: 0x0400A9B9 RID: 43449
			public uint LogFileNameOffset;

			// Token: 0x0400A9BA RID: 43450
			public uint LoggerNameOffset;
		}

		// Token: 0x020019AB RID: 6571
		internal enum TraceMessageFlags
		{
			// Token: 0x0400A9BC RID: 43452
			Sequence = 1,
			// Token: 0x0400A9BD RID: 43453
			Guid,
			// Token: 0x0400A9BE RID: 43454
			ComponentId = 4,
			// Token: 0x0400A9BF RID: 43455
			Timestamp = 8,
			// Token: 0x0400A9C0 RID: 43456
			PerformanceTimestamp = 16,
			// Token: 0x0400A9C1 RID: 43457
			SystemInfo = 32,
			// Token: 0x0400A9C2 RID: 43458
			FlagMask = 65535
		}

		// Token: 0x020019AC RID: 6572
		internal struct EVENT_TRACE_HEADER
		{
			// Token: 0x0400A9C3 RID: 43459
			public ushort Size;

			// Token: 0x0400A9C4 RID: 43460
			public ushort FieldTypeFlags;

			// Token: 0x0400A9C5 RID: 43461
			public byte Type;

			// Token: 0x0400A9C6 RID: 43462
			public byte Level;

			// Token: 0x0400A9C7 RID: 43463
			public ushort Version;

			// Token: 0x0400A9C8 RID: 43464
			public int ThreadId;

			// Token: 0x0400A9C9 RID: 43465
			public int ProcessId;

			// Token: 0x0400A9CA RID: 43466
			public long TimeStamp;

			// Token: 0x0400A9CB RID: 43467
			public Guid Guid;

			// Token: 0x0400A9CC RID: 43468
			public int KernelTime;

			// Token: 0x0400A9CD RID: 43469
			public int UserTime;
		}

		// Token: 0x020019AD RID: 6573
		internal struct EVENT_TRACE
		{
			// Token: 0x0400A9CE RID: 43470
			public TraceEventNativeMethods.EVENT_TRACE_HEADER Header;

			// Token: 0x0400A9CF RID: 43471
			public uint InstanceId;

			// Token: 0x0400A9D0 RID: 43472
			public uint ParentInstanceId;

			// Token: 0x0400A9D1 RID: 43473
			public Guid ParentGuid;

			// Token: 0x0400A9D2 RID: 43474
			public IntPtr MofData;

			// Token: 0x0400A9D3 RID: 43475
			public int MofLength;

			// Token: 0x0400A9D4 RID: 43476
			public TraceEventNativeMethods.ETW_BUFFER_CONTEXT BufferContext;
		}

		// Token: 0x020019AE RID: 6574
		internal struct TRACE_LOGFILE_HEADER
		{
			// Token: 0x0400A9D5 RID: 43477
			public uint BufferSize;

			// Token: 0x0400A9D6 RID: 43478
			public uint Version;

			// Token: 0x0400A9D7 RID: 43479
			public uint ProviderVersion;

			// Token: 0x0400A9D8 RID: 43480
			public uint NumberOfProcessors;

			// Token: 0x0400A9D9 RID: 43481
			public long EndTime;

			// Token: 0x0400A9DA RID: 43482
			public uint TimerResolution;

			// Token: 0x0400A9DB RID: 43483
			public uint MaximumFileSize;

			// Token: 0x0400A9DC RID: 43484
			public uint LogFileMode;

			// Token: 0x0400A9DD RID: 43485
			public uint BuffersWritten;

			// Token: 0x0400A9DE RID: 43486
			public uint StartBuffers;

			// Token: 0x0400A9DF RID: 43487
			public uint PointerSize;

			// Token: 0x0400A9E0 RID: 43488
			public uint EventsLost;

			// Token: 0x0400A9E1 RID: 43489
			public uint CpuSpeedInMHz;

			// Token: 0x0400A9E2 RID: 43490
			public IntPtr LoggerName;

			// Token: 0x0400A9E3 RID: 43491
			public IntPtr LogFileName;

			// Token: 0x0400A9E4 RID: 43492
			public TraceEventNativeMethods.TIME_ZONE_INFORMATION TimeZone;

			// Token: 0x0400A9E5 RID: 43493
			public long BootTime;

			// Token: 0x0400A9E6 RID: 43494
			public long PerfFreq;

			// Token: 0x0400A9E7 RID: 43495
			public long StartTime;

			// Token: 0x0400A9E8 RID: 43496
			public uint ReservedFlags;

			// Token: 0x0400A9E9 RID: 43497
			public uint BuffersLost;
		}

		// Token: 0x020019AF RID: 6575
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		internal struct EVENT_TRACE_LOGFILEW
		{
			// Token: 0x0400A9EA RID: 43498
			[MarshalAs(UnmanagedType.LPWStr)]
			public string LogFileName;

			// Token: 0x0400A9EB RID: 43499
			[MarshalAs(UnmanagedType.LPWStr)]
			public string LoggerName;

			// Token: 0x0400A9EC RID: 43500
			public long CurrentTime;

			// Token: 0x0400A9ED RID: 43501
			public uint BuffersRead;

			// Token: 0x0400A9EE RID: 43502
			public uint LogFileMode;

			// Token: 0x0400A9EF RID: 43503
			public TraceEventNativeMethods.EVENT_TRACE CurrentEvent;

			// Token: 0x0400A9F0 RID: 43504
			public TraceEventNativeMethods.TRACE_LOGFILE_HEADER LogfileHeader;

			// Token: 0x0400A9F1 RID: 43505
			public TraceEventNativeMethods.EventTraceBufferCallback BufferCallback;

			// Token: 0x0400A9F2 RID: 43506
			public int BufferSize;

			// Token: 0x0400A9F3 RID: 43507
			public int Filled;

			// Token: 0x0400A9F4 RID: 43508
			public int EventsLost;

			// Token: 0x0400A9F5 RID: 43509
			public TraceEventNativeMethods.EventTraceEventCallback EventCallback;

			// Token: 0x0400A9F6 RID: 43510
			public int IsKernelTrace;

			// Token: 0x0400A9F7 RID: 43511
			public IntPtr Context;
		}

		// Token: 0x020019B0 RID: 6576
		internal struct EVENT_HEADER
		{
			// Token: 0x0400A9F8 RID: 43512
			public ushort Size;

			// Token: 0x0400A9F9 RID: 43513
			public ushort HeaderType;

			// Token: 0x0400A9FA RID: 43514
			public ushort Flags;

			// Token: 0x0400A9FB RID: 43515
			public ushort EventProperty;

			// Token: 0x0400A9FC RID: 43516
			public int ThreadId;

			// Token: 0x0400A9FD RID: 43517
			public int ProcessId;

			// Token: 0x0400A9FE RID: 43518
			public long TimeStamp;

			// Token: 0x0400A9FF RID: 43519
			public Guid ProviderId;

			// Token: 0x0400AA00 RID: 43520
			public ushort Id;

			// Token: 0x0400AA01 RID: 43521
			public byte Version;

			// Token: 0x0400AA02 RID: 43522
			public byte Channel;

			// Token: 0x0400AA03 RID: 43523
			public byte Level;

			// Token: 0x0400AA04 RID: 43524
			public byte Opcode;

			// Token: 0x0400AA05 RID: 43525
			public ushort Task;

			// Token: 0x0400AA06 RID: 43526
			public ulong Keyword;

			// Token: 0x0400AA07 RID: 43527
			public int KernelTime;

			// Token: 0x0400AA08 RID: 43528
			public int UserTime;

			// Token: 0x0400AA09 RID: 43529
			public Guid ActivityId;
		}

		// Token: 0x020019B1 RID: 6577
		internal struct ETW_BUFFER_CONTEXT
		{
			// Token: 0x0400AA0A RID: 43530
			public byte ProcessorNumber;

			// Token: 0x0400AA0B RID: 43531
			public byte Alignment;

			// Token: 0x0400AA0C RID: 43532
			public ushort LoggerId;
		}

		// Token: 0x020019B2 RID: 6578
		internal struct EVENT_RECORD
		{
			// Token: 0x0400AA0D RID: 43533
			public TraceEventNativeMethods.EVENT_HEADER EventHeader;

			// Token: 0x0400AA0E RID: 43534
			public TraceEventNativeMethods.ETW_BUFFER_CONTEXT BufferContext;

			// Token: 0x0400AA0F RID: 43535
			public ushort ExtendedDataCount;

			// Token: 0x0400AA10 RID: 43536
			public ushort UserDataLength;

			// Token: 0x0400AA11 RID: 43537
			public IntPtr ExtendedData;

			// Token: 0x0400AA12 RID: 43538
			public IntPtr UserData;

			// Token: 0x0400AA13 RID: 43539
			public IntPtr UserContext;
		}

		// Token: 0x020019B3 RID: 6579
		[StructLayout(LayoutKind.Explicit)]
		internal struct EVENT_FILTER_DESCRIPTOR
		{
			// Token: 0x0400AA14 RID: 43540
			[FieldOffset(0)]
			public unsafe byte* Ptr;

			// Token: 0x0400AA15 RID: 43541
			[FieldOffset(8)]
			public int Size;

			// Token: 0x0400AA16 RID: 43542
			[FieldOffset(12)]
			public int Type;
		}

		// Token: 0x020019B4 RID: 6580
		internal struct STACK_TRACING_EVENT_ID
		{
			// Token: 0x0400AA17 RID: 43543
			public Guid EventGuid;

			// Token: 0x0400AA18 RID: 43544
			public byte Type;

			// Token: 0x0400AA19 RID: 43545
			private byte Reserved1;

			// Token: 0x0400AA1A RID: 43546
			private byte Reserved2;

			// Token: 0x0400AA1B RID: 43547
			private byte Reserved3;

			// Token: 0x0400AA1C RID: 43548
			private byte Reserved4;

			// Token: 0x0400AA1D RID: 43549
			private byte Reserved5;

			// Token: 0x0400AA1E RID: 43550
			private byte Reserved6;

			// Token: 0x0400AA1F RID: 43551
			private byte Reserved7;
		}

		// Token: 0x020019B5 RID: 6581
		[Flags]
		public enum EVENT_TRACE_MERGE_EXTENDED_DATA
		{
			// Token: 0x0400AA21 RID: 43553
			NONE = 0,
			// Token: 0x0400AA22 RID: 43554
			IMAGEID = 1,
			// Token: 0x0400AA23 RID: 43555
			BUILDINFO = 2,
			// Token: 0x0400AA24 RID: 43556
			VOLUME_MAPPING = 4,
			// Token: 0x0400AA25 RID: 43557
			WINSAT = 8,
			// Token: 0x0400AA26 RID: 43558
			EVENT_METADATA = 16
		}

		// Token: 0x020019B6 RID: 6582
		internal struct TOKEN_PRIVILEGES
		{
			// Token: 0x0400AA27 RID: 43559
			public uint PrivilegeCount;

			// Token: 0x0400AA28 RID: 43560
			public TraceEventNativeMethods.LUID Luid;

			// Token: 0x0400AA29 RID: 43561
			public uint Attributes;
		}

		// Token: 0x020019B7 RID: 6583
		public struct LUID
		{
			// Token: 0x0400AA2A RID: 43562
			public uint LowPart;

			// Token: 0x0400AA2B RID: 43563
			public int HighPart;
		}
	}
}
