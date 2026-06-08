using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.DataServer;

internal sealed class PdhPerformanceCounter : IDisposable
{
	internal static class Pdh
	{
		internal enum PDH_STATUS : uint
		{
			PDH_CSTATUS_VALID_DATA = 0u,
			PDH_CSTATUS_NEW_DATA = 1u,
			PDH_CSTATUS_NO_MACHINE = 2147485648u,
			PDH_CSTATUS_NO_INSTANCE = 2147485649u,
			PDH_MORE_DATA = 2147485650u,
			PDH_CSTATUS_ITEM_NOT_VALIDATED = 2147485651u,
			PDH_RETRY = 2147485652u,
			PDH_NO_DATA = 2147485653u,
			PDH_CALC_NEGATIVE_DENOMINATOR = 2147485654u,
			PDH_CALC_NEGATIVE_TIMEBASE = 2147485655u,
			PDH_CALC_NEGATIVE_VALUE = 2147485656u,
			PDH_DIALOG_CANCELLED = 2147485657u,
			PDH_END_OF_LOG_FILE = 2147485658u,
			PDH_ASYNC_QUERY_TIMEOUT = 2147485659u,
			PDH_CANNOT_SET_DEFAULT_REALTIME_DATASOURCE = 2147485660u,
			PDH_UNABLE_MAP_NAME_FILES = 2147486677u,
			PDH_PLA_VALIDATION_WARNING = 2147486707u,
			PDH_CSTATUS_NO_OBJECT = 3221228472u,
			PDH_CSTATUS_NO_COUNTER = 3221228473u,
			PDH_CSTATUS_INVALID_DATA = 3221228474u,
			PDH_MEMORY_ALLOCATION_FAILURE = 3221228475u,
			PDH_INVALID_HANDLE = 3221228476u,
			PDH_INVALID_ARGUMENT = 3221228477u,
			PDH_FUNCTION_NOT_FOUND = 3221228478u,
			PDH_CSTATUS_NO_COUNTERNAME = 3221228479u,
			PDH_CSTATUS_BAD_COUNTERNAME = 3221228480u,
			PDH_INVALID_BUFFER = 3221228481u,
			PDH_INSUFFICIENT_BUFFER = 3221228482u,
			PDH_CANNOT_CONNECT_MACHINE = 3221228483u,
			PDH_INVALID_PATH = 3221228484u,
			PDH_INVALID_INSTANCE = 3221228485u,
			PDH_INVALID_DATA = 3221228486u,
			PDH_NO_DIALOG_DATA = 3221228487u,
			PDH_CANNOT_READ_NAME_STRINGS = 3221228488u,
			PDH_LOG_FILE_CREATE_ERROR = 3221228489u,
			PDH_LOG_FILE_OPEN_ERROR = 3221228490u,
			PDH_LOG_TYPE_NOT_FOUND = 3221228491u,
			PDH_NO_MORE_DATA = 3221228492u,
			PDH_ENTRY_NOT_IN_LOG_FILE = 3221228493u,
			PDH_DATA_SOURCE_IS_LOG_FILE = 3221228494u,
			PDH_DATA_SOURCE_IS_REAL_TIME = 3221228495u,
			PDH_UNABLE_READ_LOG_HEADER = 3221228496u,
			PDH_FILE_NOT_FOUND = 3221228497u,
			PDH_FILE_ALREADY_EXISTS = 3221228498u,
			PDH_NOT_IMPLEMENTED = 3221228499u,
			PDH_STRING_NOT_FOUND = 3221228500u,
			PDH_UNKNOWN_LOG_FORMAT = 3221228502u,
			PDH_UNKNOWN_LOGSVC_COMMAND = 3221228503u,
			PDH_LOGSVC_QUERY_NOT_FOUND = 3221228504u,
			PDH_LOGSVC_NOT_OPENED = 3221228505u,
			PDH_WBEM_ERROR = 3221228506u,
			PDH_ACCESS_DENIED = 3221228507u,
			PDH_LOG_FILE_TOO_SMALL = 3221228508u,
			PDH_INVALID_DATASOURCE = 3221228509u,
			PDH_INVALID_SQLDB = 3221228510u,
			PDH_NO_COUNTERS = 3221228511u,
			PDH_SQL_ALLOC_FAILED = 3221228512u,
			PDH_SQL_ALLOCCON_FAILED = 3221228513u,
			PDH_SQL_EXEC_DIRECT_FAILED = 3221228514u,
			PDH_SQL_FETCH_FAILED = 3221228515u,
			PDH_SQL_ROWCOUNT_FAILED = 3221228516u,
			PDH_SQL_MORE_RESULTS_FAILED = 3221228517u,
			PDH_SQL_CONNECT_FAILED = 3221228518u,
			PDH_SQL_BIND_FAILED = 3221228519u,
			PDH_CANNOT_CONNECT_WMI_SERVER = 3221228520u,
			PDH_PLA_COLLECTION_ALREADY_RUNNING = 3221228521u,
			PDH_PLA_ERROR_SCHEDULE_OVERLAP = 3221228522u,
			PDH_PLA_COLLECTION_NOT_FOUND = 3221228523u,
			PDH_PLA_ERROR_SCHEDULE_ELAPSED = 3221228524u,
			PDH_PLA_ERROR_NOSTART = 3221228525u,
			PDH_PLA_ERROR_ALREADY_EXISTS = 3221228526u,
			PDH_PLA_ERROR_TYPE_MISMATCH = 3221228527u,
			PDH_PLA_ERROR_FILEPATH = 3221228528u,
			PDH_PLA_SERVICE_ERROR = 3221228529u,
			PDH_PLA_VALIDATION_ERROR = 3221228530u,
			PDH_PLA_ERROR_NAME_TOO_LONG = 3221228532u,
			PDH_INVALID_SQL_LOG_FORMAT = 3221228533u,
			PDH_COUNTER_ALREADY_IN_QUERY = 3221228534u,
			PDH_BINARY_LOG_CORRUPT = 3221228535u,
			PDH_LOG_SAMPLE_TOO_SMALL = 3221228536u,
			PDH_OS_LATER_VERSION = 3221228537u,
			PDH_OS_EARLIER_VERSION = 3221228538u,
			PDH_INCORRECT_APPEND_TIME = 3221228539u,
			PDH_UNMATCHED_APPEND_COUNTER = 3221228540u,
			PDH_SQL_ALTER_DETAIL_FAILED = 3221228541u,
			PDH_QUERY_PERF_DATA_TIMEOUT = 3221228542u
		}

		internal enum PERF_DETAIL_LEVEL
		{
			PERF_DETAIL_NOVICE = 100,
			PERF_DETAIL_ADVANCED = 200,
			PERF_DETAIL_EXPERT = 300,
			PERF_DETAIL_WIZARD = 400
		}

		[Flags]
		internal enum PDH_FMT_TYPE
		{
			PDH_FMT_RAW = 0x10,
			PDH_FMT_ANSI = 0x20,
			PDH_FMT_UNICODE = 0x40,
			PDH_FMT_LONG = 0x100,
			PDH_FMT_DOUBLE = 0x200,
			PDH_FMT_LARGE = 0x400,
			PDH_FMT_NOSCALE = 0x1000,
			PDH_FMT_1000 = 0x2000,
			PDH_FMT_NODATA = 0x4000,
			PDH_FMT_NOCAP100 = 0x8000
		}

		[StructLayout(LayoutKind.Explicit)]
		public struct CValue
		{
			[FieldOffset(0)]
			public int LongValue;

			[FieldOffset(0)]
			public double DoubleValue;

			[FieldOffset(0)]
			public long LargeValue;

			[FieldOffset(0)]
			public IntPtr AnsiStringValue;

			[FieldOffset(0)]
			public IntPtr WideStringValue;
		}

		public struct PDH_FMT_COUNTERVALUE
		{
			public uint CStatus;

			public CValue Value;
		}

		public struct PDH_COUNTER_PATH_ELEMENTS
		{
			public string MachineName;

			public string ObjectName;

			public string InstanceName;

			public string ParentInstance;

			public int InstanceIndex;

			public string CounterName;
		}

		internal sealed class PdhPerformanceCounterSafeHandle : SafeHandle
		{
			public override bool IsInvalid
			{
				get
				{
					if (!base.IsClosed)
					{
						return handle == IntPtr.Zero;
					}
					return true;
				}
			}

			private PdhPerformanceCounterSafeHandle()
				: base(IntPtr.Zero, ownsHandle: true)
			{
			}

			protected override bool ReleaseHandle()
			{
				CheckReturnValue(UnsafeNativeMethods.PdhRemoveCounter(handle), throwOnError: false, "PdhRemoveCounter");
				return true;
			}
		}

		internal sealed class PdhPerformanceCounterQuerySafeHandle : SafeHandle
		{
			public override bool IsInvalid
			{
				get
				{
					if (!base.IsClosed)
					{
						return handle == IntPtr.Zero;
					}
					return true;
				}
			}

			private PdhPerformanceCounterQuerySafeHandle()
				: base(IntPtr.Zero, ownsHandle: true)
			{
			}

			protected override bool ReleaseHandle()
			{
				CheckReturnValue(UnsafeNativeMethods.PdhCloseQuery(handle), throwOnError: false, "PdhCloseQuery");
				return true;
			}
		}

		[SuppressUnmanagedCodeSecurity]
		internal class UnsafeNativeMethods
		{
			[DllImport("pdh.dll", CharSet = CharSet.Auto)]
			public static extern PDH_STATUS PdhOpenQuery(string szDataSource, int dwUserData, out PdhPerformanceCounterQuerySafeHandle phQuery);

			[DllImport("pdh.dll", CharSet = CharSet.Ansi)]
			public static extern PDH_STATUS PdhMakeCounterPath(PDH_COUNTER_PATH_ELEMENTS pCounterPathElements, StringBuilder szFullPathBuffer, ref int pcchBufferSize, int dwFlags);

			[DllImport("pdh.dll", CharSet = CharSet.Ansi)]
			public static extern PDH_STATUS PdhCollectQueryData(PdhPerformanceCounterQuerySafeHandle hQuery);

			[DllImport("pdh.dll", CharSet = CharSet.Ansi)]
			public static extern PDH_STATUS PdhAddEnglishCounter(PdhPerformanceCounterQuerySafeHandle hQuery, string szFullCounterPath, int dwUserData, out PdhPerformanceCounterSafeHandle phCounter);

			[DllImport("pdh.dll", CharSet = CharSet.Ansi)]
			public static extern PDH_STATUS PdhGetFormattedCounterValue(PdhPerformanceCounterSafeHandle counterHandle, PDH_FMT_TYPE dwFormat, out int lpdwType, out PDH_FMT_COUNTERVALUE pValue);

			[DllImport("pdh.dll", CharSet = CharSet.Ansi)]
			public static extern PDH_STATUS PdhRemoveCounter(IntPtr counterHandle);

			[DllImport("pdh.dll", CharSet = CharSet.Ansi)]
			public static extern PDH_STATUS PdhCloseQuery(IntPtr hQuery);
		}

		private const string PdhDll = "pdh.dll";

		public static void CheckReturnValue(PDH_STATUS status, string methodNameForTracing)
		{
			CheckReturnValue(status, throwOnError: true, methodNameForTracing);
		}

		public static void CheckReturnValue(PDH_STATUS status, bool throwOnError, string methodNameForTracing)
		{
			if (status != PDH_STATUS.PDH_CSTATUS_VALID_DATA && status != PDH_STATUS.PDH_CSTATUS_NEW_DATA)
			{
				ULS.SendTraceTag(78618u, UlsInformation.CalculationServer, ULSTraceLevel.Verbose, "The Performance Counter OS (pdh) {0} method call failed with error code {1}.", methodNameForTracing, status);
			}
			if (status != PDH_STATUS.PDH_MORE_DATA && status != PDH_STATUS.PDH_CSTATUS_VALID_DATA && status != PDH_STATUS.PDH_CSTATUS_NO_OBJECT && status != PDH_STATUS.PDH_NO_DATA)
			{
				ULS.SendTraceTag(78619u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "The Performance Counter OS (pdh) {0} method call failed with error code {1}.", methodNameForTracing, status);
				if (throwOnError)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "The Performance Counter OS (pdh) {0} method call failed with error code {1}.", new object[2] { methodNameForTracing, status }));
				}
			}
		}
	}

	private const int MAX_COUNTER_NAME = 1024;

	private const int MAX_CATEGORY_NAME = 1024;

	private const int MAX_INSTANCE_NAME = 1024;

	private const int MAX_COUNTER_PATH = 2048;

	private Pdh.PDH_COUNTER_PATH_ELEMENTS m_elements = default(Pdh.PDH_COUNTER_PATH_ELEMENTS);

	private Pdh.PdhPerformanceCounterQuerySafeHandle m_query;

	private List<Pdh.PdhPerformanceCounterSafeHandle> m_counters = new List<Pdh.PdhPerformanceCounterSafeHandle>();

	private bool m_finalizeSuppressed;

	public string FullPath => string.Format(CultureInfo.InvariantCulture, "\\\\{0}\\{1}\\{2}\\{3}", MachineName, CategoryName, InstanceName, CounterName);

	private string CategoryName
	{
		get
		{
			return m_elements.ObjectName;
		}
		set
		{
			m_elements.ObjectName = value;
		}
	}

	private string CounterName
	{
		get
		{
			return m_elements.CounterName;
		}
		set
		{
			m_elements.CounterName = value;
		}
	}

	private string InstanceName
	{
		get
		{
			return m_elements.InstanceName;
		}
		set
		{
			m_elements.InstanceName = value;
		}
	}

	private string MachineName
	{
		get
		{
			if (m_elements.MachineName != null)
			{
				return m_elements.MachineName;
			}
			return Environment.MachineName;
		}
		set
		{
			m_elements.MachineName = value;
		}
	}

	public PdhPerformanceCounter()
		: this(null, null)
	{
	}

	public PdhPerformanceCounter(string categoryName, string counterName)
		: this(categoryName, counterName, null)
	{
	}

	public PdhPerformanceCounter(string categoryName, string counterName, string instanceName)
		: this(categoryName, counterName, instanceName, null)
	{
	}

	public PdhPerformanceCounter(string categoryName, string counterName, string instanceName, string machineName)
	{
		CategoryName = categoryName;
		CounterName = counterName;
		InstanceName = instanceName;
		MachineName = machineName;
		Initialize();
	}

	~PdhPerformanceCounter()
	{
		Close();
	}

	public float NextValue()
	{
		Pdh.CheckReturnValue(Pdh.UnsafeNativeMethods.PdhCollectQueryData(m_query), "PdhCollectQueryData");
		int lpdwType;
		Pdh.PDH_FMT_COUNTERVALUE pValue;
		Pdh.PDH_STATUS pDH_STATUS = Pdh.UnsafeNativeMethods.PdhGetFormattedCounterValue(m_counters[0], Pdh.PDH_FMT_TYPE.PDH_FMT_DOUBLE, out lpdwType, out pValue);
		if (pDH_STATUS == Pdh.PDH_STATUS.PDH_INVALID_DATA)
		{
			Thread.Sleep(1000);
			Pdh.CheckReturnValue(Pdh.UnsafeNativeMethods.PdhCollectQueryData(m_query), "PdhCollectQueryData");
			pDH_STATUS = Pdh.UnsafeNativeMethods.PdhGetFormattedCounterValue(m_counters[0], Pdh.PDH_FMT_TYPE.PDH_FMT_DOUBLE, out lpdwType, out pValue);
		}
		Pdh.CheckReturnValue(pDH_STATUS, "PdhGetFormattedCounterValue");
		return (float)pValue.Value.DoubleValue;
	}

	public void Dispose()
	{
		if (m_counters != null)
		{
			foreach (Pdh.PdhPerformanceCounterSafeHandle counter in m_counters)
			{
				counter.Dispose();
			}
			m_counters.Clear();
		}
		if (m_query != null)
		{
			m_query.Dispose();
			m_query = null;
		}
		GC.SuppressFinalize(this);
		m_finalizeSuppressed = true;
	}

	public void Close()
	{
		Dispose();
	}

	private void Initialize()
	{
		if (m_query == null)
		{
			Pdh.CheckReturnValue(Pdh.UnsafeNativeMethods.PdhOpenQuery(null, 0, out m_query), "PdhOpenQuery");
			int pcchBufferSize = 2048;
			StringBuilder stringBuilder = new StringBuilder(pcchBufferSize);
			Pdh.CheckReturnValue(Pdh.UnsafeNativeMethods.PdhMakeCounterPath(m_elements, stringBuilder, ref pcchBufferSize, 0), "PdhMakeCounterPath");
			Pdh.CheckReturnValue(Pdh.UnsafeNativeMethods.PdhAddEnglishCounter(m_query, stringBuilder.ToString(), 0, out var phCounter), "PdhAddEnglishCounter");
			m_counters.Add(phCounter);
			Pdh.CheckReturnValue(Pdh.UnsafeNativeMethods.PdhCollectQueryData(m_query), throwOnError: false, "PdhCollectQueryData");
			if (m_finalizeSuppressed)
			{
				GC.ReRegisterForFinalize(this);
			}
		}
	}
}
