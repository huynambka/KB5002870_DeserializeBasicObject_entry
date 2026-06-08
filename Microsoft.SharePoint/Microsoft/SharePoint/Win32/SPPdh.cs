using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Win32
{
	// Token: 0x02002497 RID: 9367
	internal static class SPPdh
	{
		// Token: 0x06016EE1 RID: 93921 RVA: 0x008BF43C File Offset: 0x008BD63C
		public static void CheckReturnValue(SPPdh.PDH_STATUS status)
		{
			SPPdh.CheckReturnValue(status, true);
		}

		// Token: 0x06016EE2 RID: 93922 RVA: 0x008BF448 File Offset: 0x008BD648
		public static void CheckReturnValue(SPPdh.PDH_STATUS status, bool throwOnError)
		{
			if (status != (SPPdh.PDH_STATUS)2147485650U && status != SPPdh.PDH_STATUS.PDH_CSTATUS_VALID_DATA && status != (SPPdh.PDH_STATUS)3221228472U && status != (SPPdh.PDH_STATUS)2147485653U)
			{
				ULS.SendTraceTag(942963050U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Performance Counter OS (pdh) call failed with error code {0}.", new object[] { status.ToString() });
				if (throwOnError)
				{
					throw new Win32Exception((int)status);
				}
			}
		}

		// Token: 0x0400EBEC RID: 60396
		private const string Pdh = "pdh.dll";

		// Token: 0x02002498 RID: 9368
		internal enum PDH_STATUS : uint
		{
			// Token: 0x0400EBEE RID: 60398
			PDH_CSTATUS_VALID_DATA,
			// Token: 0x0400EBEF RID: 60399
			PDH_CSTATUS_NEW_DATA,
			// Token: 0x0400EBF0 RID: 60400
			PDH_CSTATUS_NO_MACHINE = 2147485648U,
			// Token: 0x0400EBF1 RID: 60401
			PDH_CSTATUS_NO_INSTANCE,
			// Token: 0x0400EBF2 RID: 60402
			PDH_MORE_DATA,
			// Token: 0x0400EBF3 RID: 60403
			PDH_CSTATUS_ITEM_NOT_VALIDATED,
			// Token: 0x0400EBF4 RID: 60404
			PDH_RETRY,
			// Token: 0x0400EBF5 RID: 60405
			PDH_NO_DATA,
			// Token: 0x0400EBF6 RID: 60406
			PDH_CALC_NEGATIVE_DENOMINATOR,
			// Token: 0x0400EBF7 RID: 60407
			PDH_CALC_NEGATIVE_TIMEBASE,
			// Token: 0x0400EBF8 RID: 60408
			PDH_CALC_NEGATIVE_VALUE,
			// Token: 0x0400EBF9 RID: 60409
			PDH_DIALOG_CANCELLED,
			// Token: 0x0400EBFA RID: 60410
			PDH_END_OF_LOG_FILE,
			// Token: 0x0400EBFB RID: 60411
			PDH_ASYNC_QUERY_TIMEOUT,
			// Token: 0x0400EBFC RID: 60412
			PDH_CANNOT_SET_DEFAULT_REALTIME_DATASOURCE,
			// Token: 0x0400EBFD RID: 60413
			PDH_UNABLE_MAP_NAME_FILES = 2147486677U,
			// Token: 0x0400EBFE RID: 60414
			PDH_PLA_VALIDATION_WARNING = 2147486707U,
			// Token: 0x0400EBFF RID: 60415
			PDH_CSTATUS_NO_OBJECT = 3221228472U,
			// Token: 0x0400EC00 RID: 60416
			PDH_CSTATUS_NO_COUNTER,
			// Token: 0x0400EC01 RID: 60417
			PDH_CSTATUS_INVALID_DATA,
			// Token: 0x0400EC02 RID: 60418
			PDH_MEMORY_ALLOCATION_FAILURE,
			// Token: 0x0400EC03 RID: 60419
			PDH_INVALID_HANDLE,
			// Token: 0x0400EC04 RID: 60420
			PDH_INVALID_ARGUMENT,
			// Token: 0x0400EC05 RID: 60421
			PDH_FUNCTION_NOT_FOUND,
			// Token: 0x0400EC06 RID: 60422
			PDH_CSTATUS_NO_COUNTERNAME,
			// Token: 0x0400EC07 RID: 60423
			PDH_CSTATUS_BAD_COUNTERNAME,
			// Token: 0x0400EC08 RID: 60424
			PDH_INVALID_BUFFER,
			// Token: 0x0400EC09 RID: 60425
			PDH_INSUFFICIENT_BUFFER,
			// Token: 0x0400EC0A RID: 60426
			PDH_CANNOT_CONNECT_MACHINE,
			// Token: 0x0400EC0B RID: 60427
			PDH_INVALID_PATH,
			// Token: 0x0400EC0C RID: 60428
			PDH_INVALID_INSTANCE,
			// Token: 0x0400EC0D RID: 60429
			PDH_INVALID_DATA,
			// Token: 0x0400EC0E RID: 60430
			PDH_NO_DIALOG_DATA,
			// Token: 0x0400EC0F RID: 60431
			PDH_CANNOT_READ_NAME_STRINGS,
			// Token: 0x0400EC10 RID: 60432
			PDH_LOG_FILE_CREATE_ERROR,
			// Token: 0x0400EC11 RID: 60433
			PDH_LOG_FILE_OPEN_ERROR,
			// Token: 0x0400EC12 RID: 60434
			PDH_LOG_TYPE_NOT_FOUND,
			// Token: 0x0400EC13 RID: 60435
			PDH_NO_MORE_DATA,
			// Token: 0x0400EC14 RID: 60436
			PDH_ENTRY_NOT_IN_LOG_FILE,
			// Token: 0x0400EC15 RID: 60437
			PDH_DATA_SOURCE_IS_LOG_FILE,
			// Token: 0x0400EC16 RID: 60438
			PDH_DATA_SOURCE_IS_REAL_TIME,
			// Token: 0x0400EC17 RID: 60439
			PDH_UNABLE_READ_LOG_HEADER,
			// Token: 0x0400EC18 RID: 60440
			PDH_FILE_NOT_FOUND,
			// Token: 0x0400EC19 RID: 60441
			PDH_FILE_ALREADY_EXISTS,
			// Token: 0x0400EC1A RID: 60442
			PDH_NOT_IMPLEMENTED,
			// Token: 0x0400EC1B RID: 60443
			PDH_STRING_NOT_FOUND,
			// Token: 0x0400EC1C RID: 60444
			PDH_UNKNOWN_LOG_FORMAT = 3221228502U,
			// Token: 0x0400EC1D RID: 60445
			PDH_UNKNOWN_LOGSVC_COMMAND,
			// Token: 0x0400EC1E RID: 60446
			PDH_LOGSVC_QUERY_NOT_FOUND,
			// Token: 0x0400EC1F RID: 60447
			PDH_LOGSVC_NOT_OPENED,
			// Token: 0x0400EC20 RID: 60448
			PDH_WBEM_ERROR,
			// Token: 0x0400EC21 RID: 60449
			PDH_ACCESS_DENIED,
			// Token: 0x0400EC22 RID: 60450
			PDH_LOG_FILE_TOO_SMALL,
			// Token: 0x0400EC23 RID: 60451
			PDH_INVALID_DATASOURCE,
			// Token: 0x0400EC24 RID: 60452
			PDH_INVALID_SQLDB,
			// Token: 0x0400EC25 RID: 60453
			PDH_NO_COUNTERS,
			// Token: 0x0400EC26 RID: 60454
			PDH_SQL_ALLOC_FAILED,
			// Token: 0x0400EC27 RID: 60455
			PDH_SQL_ALLOCCON_FAILED,
			// Token: 0x0400EC28 RID: 60456
			PDH_SQL_EXEC_DIRECT_FAILED,
			// Token: 0x0400EC29 RID: 60457
			PDH_SQL_FETCH_FAILED,
			// Token: 0x0400EC2A RID: 60458
			PDH_SQL_ROWCOUNT_FAILED,
			// Token: 0x0400EC2B RID: 60459
			PDH_SQL_MORE_RESULTS_FAILED,
			// Token: 0x0400EC2C RID: 60460
			PDH_SQL_CONNECT_FAILED,
			// Token: 0x0400EC2D RID: 60461
			PDH_SQL_BIND_FAILED,
			// Token: 0x0400EC2E RID: 60462
			PDH_CANNOT_CONNECT_WMI_SERVER,
			// Token: 0x0400EC2F RID: 60463
			PDH_PLA_COLLECTION_ALREADY_RUNNING,
			// Token: 0x0400EC30 RID: 60464
			PDH_PLA_ERROR_SCHEDULE_OVERLAP,
			// Token: 0x0400EC31 RID: 60465
			PDH_PLA_COLLECTION_NOT_FOUND,
			// Token: 0x0400EC32 RID: 60466
			PDH_PLA_ERROR_SCHEDULE_ELAPSED,
			// Token: 0x0400EC33 RID: 60467
			PDH_PLA_ERROR_NOSTART,
			// Token: 0x0400EC34 RID: 60468
			PDH_PLA_ERROR_ALREADY_EXISTS,
			// Token: 0x0400EC35 RID: 60469
			PDH_PLA_ERROR_TYPE_MISMATCH,
			// Token: 0x0400EC36 RID: 60470
			PDH_PLA_ERROR_FILEPATH,
			// Token: 0x0400EC37 RID: 60471
			PDH_PLA_SERVICE_ERROR,
			// Token: 0x0400EC38 RID: 60472
			PDH_PLA_VALIDATION_ERROR,
			// Token: 0x0400EC39 RID: 60473
			PDH_PLA_ERROR_NAME_TOO_LONG = 3221228532U,
			// Token: 0x0400EC3A RID: 60474
			PDH_INVALID_SQL_LOG_FORMAT,
			// Token: 0x0400EC3B RID: 60475
			PDH_COUNTER_ALREADY_IN_QUERY,
			// Token: 0x0400EC3C RID: 60476
			PDH_BINARY_LOG_CORRUPT,
			// Token: 0x0400EC3D RID: 60477
			PDH_LOG_SAMPLE_TOO_SMALL,
			// Token: 0x0400EC3E RID: 60478
			PDH_OS_LATER_VERSION,
			// Token: 0x0400EC3F RID: 60479
			PDH_OS_EARLIER_VERSION,
			// Token: 0x0400EC40 RID: 60480
			PDH_INCORRECT_APPEND_TIME,
			// Token: 0x0400EC41 RID: 60481
			PDH_UNMATCHED_APPEND_COUNTER,
			// Token: 0x0400EC42 RID: 60482
			PDH_SQL_ALTER_DETAIL_FAILED,
			// Token: 0x0400EC43 RID: 60483
			PDH_QUERY_PERF_DATA_TIMEOUT
		}

		// Token: 0x02002499 RID: 9369
		internal enum PERF_DETAIL_LEVEL
		{
			// Token: 0x0400EC45 RID: 60485
			PERF_DETAIL_NOVICE = 100,
			// Token: 0x0400EC46 RID: 60486
			PERF_DETAIL_ADVANCED = 200,
			// Token: 0x0400EC47 RID: 60487
			PERF_DETAIL_EXPERT = 300,
			// Token: 0x0400EC48 RID: 60488
			PERF_DETAIL_WIZARD = 400
		}

		// Token: 0x0200249A RID: 9370
		[Flags]
		internal enum PDH_FMT_TYPE
		{
			// Token: 0x0400EC4A RID: 60490
			PDH_FMT_RAW = 16,
			// Token: 0x0400EC4B RID: 60491
			PDH_FMT_ANSI = 32,
			// Token: 0x0400EC4C RID: 60492
			PDH_FMT_UNICODE = 64,
			// Token: 0x0400EC4D RID: 60493
			PDH_FMT_LONG = 256,
			// Token: 0x0400EC4E RID: 60494
			PDH_FMT_DOUBLE = 512,
			// Token: 0x0400EC4F RID: 60495
			PDH_FMT_LARGE = 1024,
			// Token: 0x0400EC50 RID: 60496
			PDH_FMT_NOSCALE = 4096,
			// Token: 0x0400EC51 RID: 60497
			PDH_FMT_1000 = 8192,
			// Token: 0x0400EC52 RID: 60498
			PDH_FMT_NODATA = 16384,
			// Token: 0x0400EC53 RID: 60499
			PDH_FMT_NOCAP100 = 32768
		}

		// Token: 0x0200249B RID: 9371
		internal sealed class SPPerformanceCounterSafeHandle : SafeHandle
		{
			// Token: 0x06016EE3 RID: 93923 RVA: 0x008BF4A6 File Offset: 0x008BD6A6
			private SPPerformanceCounterSafeHandle()
				: base(IntPtr.Zero, true)
			{
			}

			// Token: 0x17006DC0 RID: 28096
			// (get) Token: 0x06016EE4 RID: 93924 RVA: 0x008BF4B4 File Offset: 0x008BD6B4
			public override bool IsInvalid
			{
				get
				{
					return base.IsClosed || this.handle == IntPtr.Zero;
				}
			}

			// Token: 0x06016EE5 RID: 93925 RVA: 0x008BF4D0 File Offset: 0x008BD6D0
			protected override bool ReleaseHandle()
			{
				SPPdh.CheckReturnValue(SPPdh.UnsafeNativeMethods.PdhRemoveCounter(this.handle), false);
				return true;
			}
		}

		// Token: 0x0200249C RID: 9372
		internal sealed class SPPerformanceCounterQuerySafeHandle : SafeHandle
		{
			// Token: 0x06016EE6 RID: 93926 RVA: 0x008BF4E4 File Offset: 0x008BD6E4
			private SPPerformanceCounterQuerySafeHandle()
				: base(IntPtr.Zero, true)
			{
			}

			// Token: 0x17006DC1 RID: 28097
			// (get) Token: 0x06016EE7 RID: 93927 RVA: 0x008BF4F2 File Offset: 0x008BD6F2
			public override bool IsInvalid
			{
				get
				{
					return base.IsClosed || this.handle == IntPtr.Zero;
				}
			}

			// Token: 0x06016EE8 RID: 93928 RVA: 0x008BF50E File Offset: 0x008BD70E
			protected override bool ReleaseHandle()
			{
				SPPdh.CheckReturnValue(SPPdh.UnsafeNativeMethods.PdhCloseQuery(this.handle), false);
				return true;
			}
		}

		// Token: 0x0200249D RID: 9373
		[StructLayout(LayoutKind.Sequential)]
		internal class PDH_COUNTER_PATH_ELEMENTS
		{
			// Token: 0x0400EC54 RID: 60500
			public string szMachineName;

			// Token: 0x0400EC55 RID: 60501
			public string szObjectName;

			// Token: 0x0400EC56 RID: 60502
			public string szInstanceName;

			// Token: 0x0400EC57 RID: 60503
			public string szParentInstance;

			// Token: 0x0400EC58 RID: 60504
			public int dwInstanceIndex;

			// Token: 0x0400EC59 RID: 60505
			public string szCounterName;
		}

		// Token: 0x0200249E RID: 9374
		[StructLayout(LayoutKind.Explicit)]
		public struct CValue
		{
			// Token: 0x0400EC5A RID: 60506
			[FieldOffset(0)]
			public int longValue;

			// Token: 0x0400EC5B RID: 60507
			[FieldOffset(0)]
			public double doubleValue;

			// Token: 0x0400EC5C RID: 60508
			[FieldOffset(0)]
			public long largeValue;

			// Token: 0x0400EC5D RID: 60509
			[FieldOffset(0)]
			public IntPtr AnsiStringValue;

			// Token: 0x0400EC5E RID: 60510
			[FieldOffset(0)]
			public IntPtr WideStringValue;
		}

		// Token: 0x0200249F RID: 9375
		public struct PDH_FMT_COUNTERVALUE
		{
			// Token: 0x0400EC5F RID: 60511
			public uint CStatus;

			// Token: 0x0400EC60 RID: 60512
			public SPPdh.CValue Value;
		}

		// Token: 0x020024A0 RID: 9376
		public struct PDH_FMT_COUNTERVALUE_ITEM
		{
			// Token: 0x0400EC61 RID: 60513
			public string szName;

			// Token: 0x0400EC62 RID: 60514
			public SPPdh.PDH_FMT_COUNTERVALUE FmtValue;
		}

		// Token: 0x020024A1 RID: 9377
		[SuppressUnmanagedCodeSecurity]
		internal class UnsafeNativeMethods
		{
			// Token: 0x06016EEA RID: 93930
			[DllImport("pdh.dll", CharSet = CharSet.Auto)]
			public static extern SPPdh.PDH_STATUS PdhOpenQuery(string szDataSource, int dwUserData, out SPPdh.SPPerformanceCounterQuerySafeHandle phQuery);

			// Token: 0x06016EEB RID: 93931
			[DllImport("pdh.dll", CharSet = CharSet.Ansi)]
			public static extern SPPdh.PDH_STATUS PdhMakeCounterPath(SPPdh.PDH_COUNTER_PATH_ELEMENTS pCounterPathElements, StringBuilder szFullPathBuffer, ref int pcchBufferSize, int dwFlags);

			// Token: 0x06016EEC RID: 93932
			[DllImport("pdh.dll", CharSet = CharSet.Ansi)]
			public static extern SPPdh.PDH_STATUS PdhCollectQueryData(SPPdh.SPPerformanceCounterQuerySafeHandle hQuery);

			// Token: 0x06016EED RID: 93933
			[DllImport("pdh.dll", CharSet = CharSet.Ansi)]
			public static extern SPPdh.PDH_STATUS PdhAddEnglishCounter(SPPdh.SPPerformanceCounterQuerySafeHandle hQuery, string szFullCounterPath, int dwUserData, out SPPdh.SPPerformanceCounterSafeHandle phCounter);

			// Token: 0x06016EEE RID: 93934
			[DllImport("pdh.dll", CharSet = CharSet.Ansi)]
			public static extern SPPdh.PDH_STATUS PdhGetFormattedCounterValue(SPPdh.SPPerformanceCounterSafeHandle hCounter, SPPdh.PDH_FMT_TYPE dwFormat, out int lpdwType, out SPPdh.PDH_FMT_COUNTERVALUE pValue);

			// Token: 0x06016EEF RID: 93935
			[DllImport("pdh.dll", CharSet = CharSet.Ansi)]
			public static extern SPPdh.PDH_STATUS PdhGetFormattedCounterArray(SPPdh.SPPerformanceCounterSafeHandle hCounter, SPPdh.PDH_FMT_TYPE dwFormat, out int lpdwBufferSize, out int lpdwBufferCount, IntPtr ItemBuffer);

			// Token: 0x06016EF0 RID: 93936
			[DllImport("pdh.dll", CharSet = CharSet.Ansi)]
			internal static extern SPPdh.PDH_STATUS PdhRemoveCounter(IntPtr hCounter);

			// Token: 0x06016EF1 RID: 93937
			[DllImport("pdh.dll", CharSet = CharSet.Ansi)]
			internal static extern SPPdh.PDH_STATUS PdhCloseQuery(IntPtr hQuery);

			// Token: 0x06016EF2 RID: 93938
			[DllImport("pdh.dll", CharSet = CharSet.Unicode)]
			public unsafe static extern SPPdh.PDH_STATUS PdhEnumObjects(string szDataSource, string szMachineName, char* buf, ref int pcchBufferLength, SPPdh.PERF_DETAIL_LEVEL dwDetailLevel, bool bRefresh);

			// Token: 0x06016EF3 RID: 93939
			[DllImport("pdh.dll", CharSet = CharSet.Unicode)]
			public unsafe static extern SPPdh.PDH_STATUS PdhEnumObjectItems(string szDataSource, string szMachineName, string szObjectName, char* mszCounterList, ref int pcchCounterListLength, char* mszInstanceList, ref int pcchInstanceListLength, SPPdh.PERF_DETAIL_LEVEL dwDetailLevel, int dwFlags);

			// Token: 0x06016EF4 RID: 93940
			[DllImport("pdh.dll", CharSet = CharSet.Unicode)]
			public static extern SPPdh.PDH_STATUS PdhLookupPerfIndexByName(string szMachineName, string buf, ref int perfIndx);

			// Token: 0x06016EF5 RID: 93941
			[DllImport("pdh.dll", CharSet = CharSet.Unicode)]
			public unsafe static extern SPPdh.PDH_STATUS PdhLookupPerfNameByIndex(string szMachineName, int dwNameIndex, char* szNameBuffer, ref int pcchNameBufferSize);
		}
	}
}
