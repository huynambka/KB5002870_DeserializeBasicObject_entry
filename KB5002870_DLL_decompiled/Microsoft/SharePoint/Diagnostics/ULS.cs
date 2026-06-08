using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Diagnostics.Eventing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Diagnostics.Service;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.Diagnostics;

internal static class ULS
{
	internal delegate void SendStronglyTypedEventFunction(ULSEventBase eventID, params object[] data);

	internal class CorrelationContext
	{
		private const int ItemCount = 18;

		private readonly object[] Items;

		public Guid ContextId
		{
			get
			{
				ValidateItems();
				return (Guid)Items[0];
			}
			private set
			{
				Items[0] = value;
			}
		}

		public Stack<Guid> GuidStack
		{
			get
			{
				ValidateItems();
				return (Stack<Guid>)Items[1];
			}
			private set
			{
				Items[1] = value;
			}
		}

		public ULSTraceLevel TraceLevelOverride
		{
			get
			{
				ValidateItems();
				return (ULSTraceLevel)Items[2];
			}
			set
			{
				Items[2] = (int)value;
			}
		}

		public int TraceLevelOverrideRegAPI
		{
			get
			{
				ValidateItems();
				return (int)Items[3];
			}
			set
			{
				Items[3] = value;
			}
		}

		public DateTime LastTracedTime
		{
			get
			{
				ValidateItems();
				return (DateTime)Items[4];
			}
			set
			{
				Items[4] = value;
			}
		}

		public DateTime LastSkippedTraceTime
		{
			get
			{
				ValidateItems();
				return (DateTime)Items[5];
			}
			set
			{
				Items[5] = value;
			}
		}

		public uint LastSkippedTraceTagID
		{
			get
			{
				ValidateItems();
				return (uint)Items[6];
			}
			set
			{
				Items[6] = value;
			}
		}

		public uint LastSkippedTraceCategoryID
		{
			get
			{
				ValidateItems();
				return (uint)Items[7];
			}
			set
			{
				Items[7] = value;
			}
		}

		public int LastSkippedTraceLevel
		{
			get
			{
				ValidateItems();
				return (int)Items[8];
			}
			set
			{
				Items[8] = value;
			}
		}

		public string LastSkippedTraceOutput
		{
			get
			{
				ValidateItems();
				return (string)Items[9];
			}
			set
			{
				Items[9] = value;
			}
		}

		public Guid CorrelationOverride
		{
			get
			{
				ValidateItems();
				return (Guid)Items[10];
			}
			set
			{
				Items[10] = value;
			}
		}

		public StringBuilder MicroTraceTags
		{
			get
			{
				ValidateItems();
				return (StringBuilder)Items[11];
			}
			set
			{
				Items[11] = value;
			}
		}

		public Stopwatch LastMicroTraceTime
		{
			get
			{
				ValidateItems();
				return (Stopwatch)Items[12];
			}
			set
			{
				Items[12] = value;
			}
		}

		public uint LastCachedTraceTagID
		{
			get
			{
				ValidateItems();
				return (uint)Items[13];
			}
			set
			{
				Items[13] = value;
			}
		}

		public Stopwatch LastCachedTraceTime
		{
			get
			{
				ValidateItems();
				return (Stopwatch)Items[14];
			}
			set
			{
				Items[14] = value;
			}
		}

		public List<Tuple<uint, uint, long>> LargeGaps
		{
			get
			{
				ValidateItems();
				return (List<Tuple<uint, uint, long>>)Items[15];
			}
			set
			{
				Items[15] = value;
			}
		}

		public bool CacheVerboseTrace
		{
			get
			{
				ValidateItems();
				return (bool)Items[16];
			}
			set
			{
				Items[16] = value;
			}
		}

		public bool NeedFlushTraceCache
		{
			get
			{
				ValidateItems();
				return (bool)Items[17];
			}
			set
			{
				Items[17] = value;
			}
		}

		private CorrelationContext()
		{
			Items = new object[18];
			ContextId = Guid.NewGuid();
			GuidStack = new Stack<Guid>();
			TraceLevelOverride = (ULSTraceLevel)0;
			TraceLevelOverrideRegAPI = 0;
			LastTracedTime = DateTime.UtcNow;
			LastSkippedTraceTime = DateTime.MaxValue;
			LastSkippedTraceTagID = 0u;
			LastSkippedTraceCategoryID = ULSCatBase.msoulscat_Unknown.Id;
			LastSkippedTraceLevel = 200;
			LastSkippedTraceOutput = null;
			CorrelationOverride = Guid.Empty;
			MicroTraceTags = null;
			LastMicroTraceTime = new Stopwatch();
			LastCachedTraceTagID = 0u;
			LastCachedTraceTime = new Stopwatch();
			LargeGaps = new List<Tuple<uint, uint, long>>();
			CacheVerboseTrace = false;
			NeedFlushTraceCache = false;
		}

		private CorrelationContext(object[] items)
		{
			ShipAssertTag(963917929u, ULSCat.msoulscat_ULS, items.Length >= 18);
			Items = items;
		}

		private void ValidateItems()
		{
			if (Items.Length < 18 || !(Items[0] is Guid) || !(Items[1] is Stack<Guid>) || !(Items[2] is int) || !(Items[3] is int) || !(Items[4] is DateTime) || !(Items[5] is DateTime) || !(Items[6] is uint) || !(Items[7] is uint) || !(Items[8] is int) || (Items[9] != null && !(Items[9] is string)) || !(Items[10] is Guid) || (Items[11] != null && !(Items[11] is StringBuilder)) || !(Items[12] is Stopwatch) || !(Items[13] is uint) || !(Items[14] is Stopwatch) || !(Items[15] is List<Tuple<uint, uint, long>>) || !(Items[16] is bool) || !(Items[17] is bool))
			{
				ContextId = Guid.NewGuid();
				GuidStack = new Stack<Guid>();
				TraceLevelOverride = (ULSTraceLevel)0;
				TraceLevelOverrideRegAPI = 0;
				LastTracedTime = DateTime.UtcNow;
				LastSkippedTraceTime = DateTime.MaxValue;
				LastSkippedTraceTagID = 0u;
				LastSkippedTraceCategoryID = ULSCatBase.msoulscat_Unknown.Id;
				LastSkippedTraceLevel = 200;
				LastSkippedTraceOutput = null;
				CorrelationOverride = Guid.Empty;
				MicroTraceTags = null;
				LastMicroTraceTime = new Stopwatch();
				LastCachedTraceTagID = 0u;
				LastCachedTraceTime = new Stopwatch();
				LargeGaps = new List<Tuple<uint, uint, long>>();
				CacheVerboseTrace = false;
				NeedFlushTraceCache = false;
			}
		}

		public static CorrelationContext FromCurrentContext()
		{
			HttpContext current = HttpContext.Current;
			if (current != null)
			{
				return FromHttpContext(current);
			}
			OperationContext current2 = OperationContext.Current;
			if (current2 != null)
			{
				SPServiceDiagnosticsContext sPServiceDiagnosticsContext = current2.Extensions.Find<SPServiceDiagnosticsContext>();
				if (sPServiceDiagnosticsContext != null)
				{
					return FromSPServiceDiagnosticsContext(sPServiceDiagnosticsContext);
				}
			}
			return null;
		}

		private static CorrelationContext FromHttpContext(HttpContext context)
		{
			CorrelationContext correlationContext = null;
			if (context != null)
			{
				if (!(context.Items["Microsoft.SharePoint.Diagnostics.CorrelationContext"] is object[] array) || array.Length < 18)
				{
					correlationContext = new CorrelationContext();
					context.Items["Microsoft.SharePoint.Diagnostics.CorrelationContext"] = correlationContext.Items;
				}
				else
				{
					correlationContext = new CorrelationContext(array);
				}
			}
			return correlationContext;
		}

		private static CorrelationContext FromSPServiceDiagnosticsContext(SPServiceDiagnosticsContext context)
		{
			CorrelationContext correlationContext = null;
			if (context != null)
			{
				if (!(context.Items["Microsoft.SharePoint.Diagnostics.CorrelationContext"] is object[] array) || array.Length < 18)
				{
					correlationContext = new CorrelationContext();
					context.Items["Microsoft.SharePoint.Diagnostics.CorrelationContext"] = correlationContext.Items;
				}
				else
				{
					correlationContext = new CorrelationContext(array);
				}
			}
			return correlationContext;
		}
	}

	private enum PerfmonAction
	{
		Set,
		Increment
	}

	internal class PerfmonQueryHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		internal PerfmonQueryHandle()
			: base(ownsHandle: true)
		{
		}

		protected override bool ReleaseHandle()
		{
			if (!EnsureInitialized(fTracing: false))
			{
				return false;
			}
			if (handle != IntPtr.Zero)
			{
				NativeMethods.Call_ULSPerfmonCloseQuery(handle);
				handle = IntPtr.Zero;
				return true;
			}
			return false;
		}
	}

	[SuppressUnmanagedCodeSecurity]
	private static class NativeDll
	{
		[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Ansi, ThrowOnUnmappableChar = true)]
		internal static extern IntPtr LoadLibraryEx(string dllFilePath, IntPtr file, uint flags);

		[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Ansi, ThrowOnUnmappableChar = true)]
		public static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool FreeLibrary(IntPtr hModule);

		[DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
		public static extern uint GetLastError();
	}

	[SuppressUnmanagedCodeSecurity]
	private static class NativeMethods
	{
		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_ULSSendFormattedTrace(uint tagID, uint categoryID, ULSTraceLevel level, string output, bool forceTrace);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_ULSProxySendFormattedTrace(uint tagID, string proxyExeName, ulong originTimestamp, uint categoryID, ULSTraceLevel level, string output, bool forceTrace);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_TraceCacheFlush();

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_TurnOnThreadCache();

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_TurnOffThreadCache();

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_ULSSendCustomTrace(uint tag, string category, string area, ULSTraceLevel level, string output);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_DoMappedEventAp(uint tagID, uint eventID, byte[] args);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate int Delegate_ULSGetMappedEventId(uint eventID);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_ULSFlushTrace();

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_ULSSendExceptionVTag(uint tagID, uint categoryID, IntPtr pep, ref BucketParameters pBucketParameters, string wzExtraFiles, string output, byte[] args);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate bool Delegate_ULSSendWatsonBucket(ref BucketParameters pBucketParameters, string wzExtraFiles);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate byte Delegate_ULSShouldWatson();

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate byte Delegate_ULSCheckWIL(uint tagID);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate byte Delegate_ULSShouldReportException();

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_ULSReportWatsonAssert(uint tagID, uint categoryID, string formatted, string additionalFiles);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_ULSSetErrorReportingAutomaticUpload(bool enabled);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_ULSInitialize(IntPtr unused);

		public delegate IntPtr ULSPreProcessTraceCallback([MarshalAs(UnmanagedType.U4)] uint tagID, [MarshalAs(UnmanagedType.LPWStr)] string category, [MarshalAs(UnmanagedType.U4)] ULSTraceLevel level, [MarshalAs(UnmanagedType.LPWStr)] string output);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_ULSSetPreProcessTraceCallback(ULSPreProcessTraceCallback callback);

		public delegate void ULSSendTraceCallback([MarshalAs(UnmanagedType.U4)] uint tagID, [MarshalAs(UnmanagedType.LPWStr)] string category, [MarshalAs(UnmanagedType.U4)] ULSTraceLevel level, [MarshalAs(UnmanagedType.LPWStr)] string output);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_ULSSetSendTraceCallback(ULSSendTraceCallback callback);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal unsafe delegate bool Delegate_ULSGetConfig(ref byte* traceThrottles, ref byte* eventThrottles);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal unsafe delegate bool Delegate_ULSGetInternalConfig(ref SafeWaitHandle sqmSessionEvent, ref bool* enableTraceCache, ref uint hTraceLevelOverride, ref uint hTraceLevelOverrideRegAPI);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate int Delegate_ULSPerfmonInstanceCreate(uint poid, string name);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_DoPerfmon(uint pcid, long lValue, PerfmonAction pcvo);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_ULSPerfmonInstanceClose(int instanceHandle);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate int Delegate_ULSPerfmonInstanceGetMaxNameLength();

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_DoPerfmonInstance(int instanceHandle, uint pcid, long lValue, PerfmonAction pcvo);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate PerfmonQueryHandle Delegate_ULSPerfmonOpenQuery(uint pcid, int instanceHandle);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_ULSPerfmonCloseQuery(IntPtr hQueryHandle);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate bool Delegate_ULSPerfmonGetLongLongValue(PerfmonQueryHandle hQueryHandle, out long value);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate bool Delegate_ULSPerfmonGetDoubleValue(PerfmonQueryHandle hQueryHandle, out double value);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_ULSCorrelationStart(ref Guid pguid);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_ULSCorrelationEnd();

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_ULSCorrelationGet(ref Guid pguid);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_ULSCorrelationGetVisibleID(ref Guid pguid);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_ULSCorrelationSet(Guid[] guids, int count);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_ULSCorrelationAdd(string key, string value);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_ULSTraceLevelOverrideStart(ULSTraceLevel level);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate bool Delegate_ULSGetOverrideTraceLevel(ref ULSTraceLevel level);

		[UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet = CharSet.Unicode)]
		internal delegate void Delegate_ULSTraceLevelOverrideStop();

		internal const uint TLS_OUT_OF_INDEXES = uint.MaxValue;

		private static Dictionary<string, Delegate> delegates = new Dictionary<string, Delegate>();

		private static Delegate GetDelegate(string name, Type delegateType)
		{
			if (!delegates.TryGetValue(name, out var value))
			{
				IntPtr procAddress = NativeDll.GetProcAddress(hModule, name);
				if (procAddress == IntPtr.Zero)
				{
					uint lastError = NativeDll.GetLastError();
					throw new InvalidOperationException($"Error in loading the function {name}, error: {lastError}");
				}
				value = Marshal.GetDelegateForFunctionPointer(procAddress, delegateType);
				delegates.Add(name, value);
			}
			return value;
		}

		internal static void Call_ULSSendFormattedTrace(uint tagID, uint categoryID, ULSTraceLevel level, string output, bool forceTrace)
		{
			Delegate_ULSSendFormattedTrace delegate_ULSSendFormattedTrace = (Delegate_ULSSendFormattedTrace)GetDelegate("ULSSendFormattedTrace", typeof(Delegate_ULSSendFormattedTrace));
			delegate_ULSSendFormattedTrace(tagID, categoryID, level, output, forceTrace);
		}

		internal static void Call_ULSProxySendFormattedTrace(uint tagID, string proxyExeName, ulong originTimestamp, uint categoryID, ULSTraceLevel level, string output, bool forceTrace)
		{
			Delegate_ULSProxySendFormattedTrace delegate_ULSProxySendFormattedTrace = (Delegate_ULSProxySendFormattedTrace)GetDelegate("ULSProxySendFormattedTrace", typeof(Delegate_ULSProxySendFormattedTrace));
			delegate_ULSProxySendFormattedTrace(tagID, proxyExeName, originTimestamp, categoryID, level, output, forceTrace);
		}

		internal static void Call_TraceCacheFlush()
		{
			Delegate_TraceCacheFlush delegate_TraceCacheFlush = (Delegate_TraceCacheFlush)GetDelegate("TraceCacheFlush", typeof(Delegate_TraceCacheFlush));
			delegate_TraceCacheFlush();
		}

		internal static void Call_TurnOnThreadCache()
		{
			Delegate_TurnOnThreadCache delegate_TurnOnThreadCache = (Delegate_TurnOnThreadCache)GetDelegate("TurnOnThreadCache", typeof(Delegate_TurnOnThreadCache));
			delegate_TurnOnThreadCache();
		}

		internal static void Call_TurnOffThreadCache()
		{
			Delegate_TurnOffThreadCache delegate_TurnOffThreadCache = (Delegate_TurnOffThreadCache)GetDelegate("TurnOffThreadCache", typeof(Delegate_TurnOffThreadCache));
			delegate_TurnOffThreadCache();
		}

		internal static void Call_ULSSendCustomTrace(uint tag, string category, string area, ULSTraceLevel level, string output)
		{
			Delegate_ULSSendCustomTrace delegate_ULSSendCustomTrace = (Delegate_ULSSendCustomTrace)GetDelegate("ULSSendCustomTrace", typeof(Delegate_ULSSendCustomTrace));
			delegate_ULSSendCustomTrace(tag, category, area, level, output);
		}

		internal static void Call_DoMappedEventAp(uint tagID, uint eventID, byte[] args)
		{
			Delegate_DoMappedEventAp delegate_DoMappedEventAp = (Delegate_DoMappedEventAp)GetDelegate("DoMappedEventAp", typeof(Delegate_DoMappedEventAp));
			delegate_DoMappedEventAp(tagID, eventID, args);
		}

		internal static int Call_ULSGetMappedEventId(uint eventID)
		{
			Delegate_ULSGetMappedEventId delegate_ULSGetMappedEventId = (Delegate_ULSGetMappedEventId)GetDelegate("ULSGetMappedEventId", typeof(Delegate_ULSGetMappedEventId));
			return delegate_ULSGetMappedEventId(eventID);
		}

		internal static void Call_ULSFlushTrace()
		{
			Delegate_ULSFlushTrace delegate_ULSFlushTrace = (Delegate_ULSFlushTrace)GetDelegate("ULSFlushTrace", typeof(Delegate_ULSFlushTrace));
			delegate_ULSFlushTrace();
		}

		internal static void Call_ULSSendExceptionVTag(uint tagID, uint categoryID, IntPtr pep, ref BucketParameters pBucketParameters, string wzExtraFiles, string output, byte[] args)
		{
			Delegate_ULSSendExceptionVTag delegate_ULSSendExceptionVTag = (Delegate_ULSSendExceptionVTag)GetDelegate("ULSSendExceptionVTag", typeof(Delegate_ULSSendExceptionVTag));
			delegate_ULSSendExceptionVTag(tagID, categoryID, pep, ref pBucketParameters, wzExtraFiles, output, args);
		}

		internal static bool Call_ULSSendWatsonBucket(ref BucketParameters pBucketParameters, string wzExtraFiles)
		{
			Delegate_ULSSendWatsonBucket delegate_ULSSendWatsonBucket = (Delegate_ULSSendWatsonBucket)GetDelegate("ULSSendWatsonBucket", typeof(Delegate_ULSSendWatsonBucket));
			return delegate_ULSSendWatsonBucket(ref pBucketParameters, wzExtraFiles);
		}

		internal static byte Call_ULSShouldWatson()
		{
			Delegate_ULSShouldWatson delegate_ULSShouldWatson = (Delegate_ULSShouldWatson)GetDelegate("ULSShouldWatson", typeof(Delegate_ULSShouldWatson));
			return delegate_ULSShouldWatson();
		}

		internal static byte Call_ULSCheckWIL(uint tagID)
		{
			Delegate_ULSCheckWIL delegate_ULSCheckWIL = (Delegate_ULSCheckWIL)GetDelegate("ULSCheckWIL", typeof(Delegate_ULSCheckWIL));
			return delegate_ULSCheckWIL(tagID);
		}

		internal static byte Call_ULSShouldReportException()
		{
			Delegate_ULSShouldReportException ex = (Delegate_ULSShouldReportException)GetDelegate("ULSShouldReportException", typeof(Delegate_ULSShouldReportException));
			return ex();
		}

		internal static void Call_ULSReportWatsonAssert(uint tagID, uint categoryID, string formatted, string additionalFiles)
		{
			Delegate_ULSReportWatsonAssert delegate_ULSReportWatsonAssert = (Delegate_ULSReportWatsonAssert)GetDelegate("ULSReportWatsonAssert", typeof(Delegate_ULSReportWatsonAssert));
			delegate_ULSReportWatsonAssert(tagID, categoryID, formatted, additionalFiles);
		}

		internal static void Call_ULSSetErrorReportingAutomaticUpload(bool enabled)
		{
			Delegate_ULSSetErrorReportingAutomaticUpload delegate_ULSSetErrorReportingAutomaticUpload = (Delegate_ULSSetErrorReportingAutomaticUpload)GetDelegate("ULSSetErrorReportingAutomaticUpload", typeof(Delegate_ULSSetErrorReportingAutomaticUpload));
			delegate_ULSSetErrorReportingAutomaticUpload(enabled);
		}

		internal static void Call_ULSInitialize(IntPtr unused)
		{
			Delegate_ULSInitialize delegate_ULSInitialize = (Delegate_ULSInitialize)GetDelegate("ULSInitialize", typeof(Delegate_ULSInitialize));
			delegate_ULSInitialize(unused);
		}

		internal static void Call_ULSSetPreProcessTraceCallback(ULSPreProcessTraceCallback callback)
		{
			Delegate_ULSSetPreProcessTraceCallback delegate_ULSSetPreProcessTraceCallback = (Delegate_ULSSetPreProcessTraceCallback)GetDelegate("ULSSetPreProcessTraceCallback", typeof(Delegate_ULSSetPreProcessTraceCallback));
			delegate_ULSSetPreProcessTraceCallback(callback);
		}

		internal static void Call_ULSSetSendTraceCallback(ULSSendTraceCallback callback)
		{
			Delegate_ULSSetSendTraceCallback delegate_ULSSetSendTraceCallback = (Delegate_ULSSetSendTraceCallback)GetDelegate("ULSSetSendTraceCallback", typeof(Delegate_ULSSetSendTraceCallback));
			delegate_ULSSetSendTraceCallback(callback);
		}

		internal unsafe static bool Call_ULSGetConfig(ref byte* traceThrottles, ref byte* eventThrottles)
		{
			Delegate_ULSGetConfig delegate_ULSGetConfig = (Delegate_ULSGetConfig)GetDelegate("ULSGetConfig", typeof(Delegate_ULSGetConfig));
			return delegate_ULSGetConfig(ref traceThrottles, ref eventThrottles);
		}

		internal unsafe static bool Call_ULSGetInternalConfig(ref SafeWaitHandle sqmSessionEvent, ref bool* enableTraceCache, ref uint hTraceLevelOverride, ref uint hTraceLevelOverrideRegAPI)
		{
			Delegate_ULSGetInternalConfig delegate_ULSGetInternalConfig = (Delegate_ULSGetInternalConfig)GetDelegate("ULSGetInternalConfig", typeof(Delegate_ULSGetInternalConfig));
			return delegate_ULSGetInternalConfig(ref sqmSessionEvent, ref enableTraceCache, ref hTraceLevelOverride, ref hTraceLevelOverrideRegAPI);
		}

		internal static int Call_ULSPerfmonInstanceCreate(uint poid, string name)
		{
			Delegate_ULSPerfmonInstanceCreate delegate_ULSPerfmonInstanceCreate = (Delegate_ULSPerfmonInstanceCreate)GetDelegate("ULSPerfmonInstanceCreate", typeof(Delegate_ULSPerfmonInstanceCreate));
			return delegate_ULSPerfmonInstanceCreate(poid, name);
		}

		internal static void Call_DoPerfmon(uint pcid, long lValue, PerfmonAction pcvo)
		{
			Delegate_DoPerfmon delegate_DoPerfmon = (Delegate_DoPerfmon)GetDelegate("DoPerfmon", typeof(Delegate_DoPerfmon));
			delegate_DoPerfmon(pcid, lValue, pcvo);
		}

		internal static void Call_ULSPerfmonInstanceClose(int instanceHandle)
		{
			Delegate_ULSPerfmonInstanceClose delegate_ULSPerfmonInstanceClose = (Delegate_ULSPerfmonInstanceClose)GetDelegate("ULSPerfmonInstanceClose", typeof(Delegate_ULSPerfmonInstanceClose));
			delegate_ULSPerfmonInstanceClose(instanceHandle);
		}

		internal static int Call_ULSPerfmonInstanceGetMaxNameLength()
		{
			Delegate_ULSPerfmonInstanceGetMaxNameLength delegate_ULSPerfmonInstanceGetMaxNameLength = (Delegate_ULSPerfmonInstanceGetMaxNameLength)GetDelegate("ULSPerfmonInstanceGetMaxNameLength", typeof(Delegate_ULSPerfmonInstanceGetMaxNameLength));
			return delegate_ULSPerfmonInstanceGetMaxNameLength();
		}

		internal static void Call_DoPerfmonInstance(int instanceHandle, uint pcid, long lValue, PerfmonAction pcvo)
		{
			Delegate_DoPerfmonInstance delegate_DoPerfmonInstance = (Delegate_DoPerfmonInstance)GetDelegate("DoPerfmonInstance", typeof(Delegate_DoPerfmonInstance));
			delegate_DoPerfmonInstance(instanceHandle, pcid, lValue, pcvo);
		}

		internal static PerfmonQueryHandle Call_ULSPerfmonOpenQuery(uint pcid, int instanceHandle)
		{
			Delegate_ULSPerfmonOpenQuery delegate_ULSPerfmonOpenQuery = (Delegate_ULSPerfmonOpenQuery)GetDelegate("ULSPerfmonOpenQuery", typeof(Delegate_ULSPerfmonOpenQuery));
			return delegate_ULSPerfmonOpenQuery(pcid, instanceHandle);
		}

		internal static void Call_ULSPerfmonCloseQuery(IntPtr hQueryHandle)
		{
			Delegate_ULSPerfmonCloseQuery delegate_ULSPerfmonCloseQuery = (Delegate_ULSPerfmonCloseQuery)GetDelegate("ULSPerfmonCloseQuery", typeof(Delegate_ULSPerfmonCloseQuery));
			delegate_ULSPerfmonCloseQuery(hQueryHandle);
		}

		internal static bool Call_ULSPerfmonGetLongLongValue(PerfmonQueryHandle hQueryHandle, out long value)
		{
			Delegate_ULSPerfmonGetLongLongValue delegate_ULSPerfmonGetLongLongValue = (Delegate_ULSPerfmonGetLongLongValue)GetDelegate("ULSPerfmonGetLongLongValue", typeof(Delegate_ULSPerfmonGetLongLongValue));
			return delegate_ULSPerfmonGetLongLongValue(hQueryHandle, out value);
		}

		internal static bool Call_ULSPerfmonGetDoubleValue(PerfmonQueryHandle hQueryHandle, out double value)
		{
			Delegate_ULSPerfmonGetDoubleValue delegate_ULSPerfmonGetDoubleValue = (Delegate_ULSPerfmonGetDoubleValue)GetDelegate("ULSPerfmonGetDoubleValue", typeof(Delegate_ULSPerfmonGetDoubleValue));
			return delegate_ULSPerfmonGetDoubleValue(hQueryHandle, out value);
		}

		internal static void Call_ULSCorrelationStart(ref Guid pguid)
		{
			Delegate_ULSCorrelationStart delegate_ULSCorrelationStart = (Delegate_ULSCorrelationStart)GetDelegate("ULSCorrelationStart", typeof(Delegate_ULSCorrelationStart));
			delegate_ULSCorrelationStart(ref pguid);
		}

		internal static void Call_ULSCorrelationEnd()
		{
			Delegate_ULSCorrelationEnd delegate_ULSCorrelationEnd = (Delegate_ULSCorrelationEnd)GetDelegate("ULSCorrelationEnd", typeof(Delegate_ULSCorrelationEnd));
			delegate_ULSCorrelationEnd();
		}

		internal static void Call_ULSCorrelationGet(ref Guid pguid)
		{
			Delegate_ULSCorrelationGet delegate_ULSCorrelationGet = (Delegate_ULSCorrelationGet)GetDelegate("ULSCorrelationGet", typeof(Delegate_ULSCorrelationGet));
			delegate_ULSCorrelationGet(ref pguid);
		}

		internal static void Call_ULSCorrelationGetVisibleID(ref Guid pguid)
		{
			Delegate_ULSCorrelationGetVisibleID delegate_ULSCorrelationGetVisibleID = (Delegate_ULSCorrelationGetVisibleID)GetDelegate("ULSCorrelationGetVisibleID", typeof(Delegate_ULSCorrelationGetVisibleID));
			delegate_ULSCorrelationGetVisibleID(ref pguid);
		}

		internal static void Call_ULSCorrelationSet(Guid[] guids, int count)
		{
			Delegate_ULSCorrelationSet delegate_ULSCorrelationSet = (Delegate_ULSCorrelationSet)GetDelegate("ULSCorrelationSet", typeof(Delegate_ULSCorrelationSet));
			delegate_ULSCorrelationSet(guids, count);
		}

		internal static void Call_ULSCorrelationAdd(string key, string value)
		{
			Delegate_ULSCorrelationAdd delegate_ULSCorrelationAdd = (Delegate_ULSCorrelationAdd)GetDelegate("ULSCorrelationAdd", typeof(Delegate_ULSCorrelationAdd));
			delegate_ULSCorrelationAdd(key, value);
		}

		internal static void Call_ULSTraceLevelOverrideStart(ULSTraceLevel level)
		{
			Delegate_ULSTraceLevelOverrideStart delegate_ULSTraceLevelOverrideStart = (Delegate_ULSTraceLevelOverrideStart)GetDelegate("ULSTraceLevelOverrideStart", typeof(Delegate_ULSTraceLevelOverrideStart));
			delegate_ULSTraceLevelOverrideStart(level);
		}

		internal static bool Call_ULSGetOverrideTraceLevel(ref ULSTraceLevel level)
		{
			Delegate_ULSGetOverrideTraceLevel delegate_ULSGetOverrideTraceLevel = (Delegate_ULSGetOverrideTraceLevel)GetDelegate("ULSGetOverrideTraceLevel", typeof(Delegate_ULSGetOverrideTraceLevel));
			return delegate_ULSGetOverrideTraceLevel(ref level);
		}

		internal static void Call_ULSTraceLevelOverrideStop()
		{
			Delegate_ULSTraceLevelOverrideStop delegate_ULSTraceLevelOverrideStop = (Delegate_ULSTraceLevelOverrideStop)GetDelegate("ULSTraceLevelOverrideStop", typeof(Delegate_ULSTraceLevelOverrideStop));
			delegate_ULSTraceLevelOverrideStop();
		}

		[DllImport("Dbghelp.dll", CharSet = CharSet.Unicode)]
		internal static extern uint GetTimestampForLoadedLibrary(IntPtr hModule);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		internal static extern IntPtr TlsGetValue(uint dwTlsIndex);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		internal static extern uint TlsSetValue(uint dwTlsIndex, IntPtr value);
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	public struct BucketParameters
	{
		public int fInited;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
		public char[] eventTypeName;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
		public char[] p1;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
		public char[] p2;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
		public char[] p3;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
		public char[] p4;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
		public char[] p5;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
		public char[] p6;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
		public char[] p7;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
		public char[] p8;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 255)]
		public char[] p9;

		public uint dw1;

		public uint dw2;

		public uint dw3;

		public uint dw4;

		public uint dw5;

		public uint dw6;

		public uint dw7;

		public uint dw8;

		public uint dw9;
	}

	internal sealed class ULSProxyOriginData
	{
		public string ExeName;

		public DateTime Timestamp;

		public bool ForceTrace = true;
	}

	public struct ClientScriptExceptionParams
	{
		public string ProductName;

		public string ProductVersion;

		public string ErrorMessage;

		public string ErrorFile;

		public int ErrorLine;

		public int ErrorColumn;

		public string ClientInfo;

		public string CallStack;

		public int Delay;

		public string OriginalFileName;
	}

	private const ULSTraceLevel ULSTraceLevelCriticalEvent = (ULSTraceLevel)1;

	private const ULSTraceLevel ULSTraceLevelException = (ULSTraceLevel)4;

	private const ULSTraceLevel ULSTraceLevelAssert = (ULSTraceLevel)6;

	private const ULSTraceLevel ULSTraceLevelWarningEvent = (ULSTraceLevel)8;

	private const ULSTraceLevel ULSTraceLevelInformationalEvent = (ULSTraceLevel)18;

	private const int MAX_CORRELATION_NESTINGLEVEL = 32;

	private const int InitializeAttemptCountMax = 3;

	private const int MAX_CLIENT_SCRIPT_REPORT_SIZE = 6144;

	private const int MAX_THROTTLING_CONFIG_SIZE = 2048;

	private const int MAX_CATEGORY_COUNT_PER_PROVIDER = 4096;

	private const int MAX_MESSAGE_STRING_LENGTH = 96000;

	private const int BUCKET_STRING_LENGTH = 255;

	private const string _nativeDll = "onetnative.dll";

	private const string _regPath = "SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0";

	private const string _regName = "Location";

	private const string _pathAppend = "\\Bin";

	private static readonly object _syncRoot = new object();

	private static IntPtr hModule = IntPtr.Zero;

	private static string dllPath = string.Empty;

	private static PreProcessTraceHandler _onPreProcessTrace;

	private static readonly object _onPreProcessTraceLock = new object();

	[ThreadStatic]
	private static NativeMethods.ULSPreProcessTraceCallback _preProcessTraceCallback;

	private static int s_InitializeAttemptCount;

	[ThreadStatic]
	private static int s_threadInSendException;

	[ThreadStatic]
	private static int s_threadInAssert;

	[ThreadStatic]
	private static int s_threadInSendTrace;

	[ThreadStatic]
	private static bool s_cacheTrace = false;

	[ThreadStatic]
	private static bool s_needFlushTraceCache = false;

	[ThreadStatic]
	private static Guid s_CurrentContextId;

	private static bool s_fULSInitialized;

	private static DateTime s_LastClientScriptReport = DateTime.MinValue;

	private static readonly TimeSpan s_ClientScriptReportInterval = TimeSpan.FromMinutes(1.0);

	private static object s_clientScriptSyncRoot = new object();

	private unsafe static byte* rgTraceEnabled = null;

	private unsafe static byte* rgEventEnabled = null;

	private unsafe static bool* pfEnableTraceCache = null;

	private static uint hTraceLevelOverride = uint.MaxValue;

	private static uint hTraceLevelOverrideRegAPI = uint.MaxValue;

	private static readonly AutoResetEvent nativeSqmSessionEvent = new AutoResetEvent(initialState: false);

	private static DateTime FILETIMEMIN = new DateTime(1601, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	private static int MaxLoggingGap = 50;

	private static bool ExpandForcedLoggingMessages = false;

	private static bool ExpandForcedLoggingCachedMessages = false;

	private static uint MicroTraceiTag = TaggingUtilities.GetiTagFromTag("uls4");

	[ThreadStatic]
	private static NativeMethods.ULSSendTraceCallback _sendTraceCallback;

	private static Hashtable buckets = new Hashtable(256);

	public static event PreProcessTraceHandler OnPreProcessTrace
	{
		add
		{
			lock (_onPreProcessTraceLock)
			{
				if (_onPreProcessTrace == null || _onPreProcessTrace.GetInvocationList().Length == 0)
				{
					_onPreProcessTrace = (PreProcessTraceHandler)Delegate.Combine(_onPreProcessTrace, value);
				}
			}
		}
		remove
		{
			lock (_onPreProcessTraceLock)
			{
				_onPreProcessTrace = (PreProcessTraceHandler)Delegate.Remove(_onPreProcessTrace, value);
			}
		}
	}

	public static event EventHandler NewSQMSession;

	internal static event SendTraceHandler OnSendTrace;

	private static IntPtr LoadDll(string fileName)
	{
		IntPtr intPtr = NativeDll.LoadLibraryEx(fileName, IntPtr.Zero, 2560u);
		if (intPtr == IntPtr.Zero)
		{
			throw new InvalidOperationException($"Error in loading the DLL {fileName}");
		}
		return intPtr;
	}

	public static void ConfigRefresh()
	{
	}

	public static void TurnOnThreadCache()
	{
		if (!EnsureInitialized(fTracing: false))
		{
			return;
		}
		s_cacheTrace = true;
		CorrelationContext correlationContext = CorrelationContext.FromCurrentContext();
		if (correlationContext != null)
		{
			correlationContext.CacheVerboseTrace = true;
		}
		try
		{
			NativeMethods.Call_TurnOnThreadCache();
		}
		catch (Exception ex)
		{
			SendExceptionTag(5595601u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static void TurnOffThreadCache()
	{
		if (!EnsureInitialized(fTracing: false))
		{
			return;
		}
		s_cacheTrace = false;
		CorrelationContext correlationContext = CorrelationContext.FromCurrentContext();
		if (correlationContext != null)
		{
			correlationContext.CacheVerboseTrace = false;
		}
		try
		{
			NativeMethods.Call_TurnOffThreadCache();
		}
		catch (Exception ex)
		{
			SendExceptionTag(5595602u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static void TraceCacheFlush()
	{
		if (!EnsureInitialized(fTracing: false) || !s_needFlushTraceCache)
		{
			return;
		}
		try
		{
			NativeMethods.Call_TraceCacheFlush();
		}
		catch (Exception ex)
		{
			SendExceptionTag(5595603u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static void MarkNeedFlushTraceCacheOnError()
	{
		if (EnsureInitialized(fTracing: false))
		{
			s_needFlushTraceCache = true;
			CorrelationContext correlationContext = CorrelationContext.FromCurrentContext();
			if (correlationContext != null)
			{
				correlationContext.NeedFlushTraceCache = true;
			}
		}
	}

	public static void UnMarkNeedFlushTraceCacheOnError()
	{
		if (EnsureInitialized(fTracing: false))
		{
			s_needFlushTraceCache = false;
			CorrelationContext correlationContext = CorrelationContext.FromCurrentContext();
			if (correlationContext != null)
			{
				correlationContext.NeedFlushTraceCache = false;
			}
		}
	}

	private static void DoInitialize()
	{
		try
		{
			ULSEventBase.s_SendFunction = SendStronglyTypedEvent;
			Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
			{
				lock (_syncRoot)
				{
					DoInitializeImpl();
				}
			});
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309425u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static void Initialize()
	{
	}

	private unsafe static void DoInitializeImpl()
	{
		try
		{
			if (rgTraceEnabled == null)
			{
				StartInit();
				NativeMethods.Call_ULSInitialize(IntPtr.Zero);
				CompleteInit();
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309426u, ULSCat.msoulscat_ULS, ex);
		}
	}

	[EnvironmentPermission(SecurityAction.Assert, Unrestricted = true)]
	[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.Read)]
	[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0")]
	private static void StartInit()
	{
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Shared Tools\\Web Server Extensions\\16.0", writable: false);
			if (registryKey == null)
			{
				return;
			}
			string text = registryKey.GetValue("Location") as string;
			if (text == null)
			{
				return;
			}
			if (!Directory.Exists(text) && File.Exists(text))
			{
				text = Path.GetDirectoryName(text);
			}
			if (hModule == IntPtr.Zero)
			{
				dllPath = Path.Combine(text, "\\Bin".Trim('\\'), "onetnative.dll");
				hModule = LoadDll(dllPath);
				if (hModule == IntPtr.Zero)
				{
					throw new InvalidOperationException($"Error in loading the module {dllPath}");
				}
			}
			text += "\\Bin;";
			string environmentVariable = Environment.GetEnvironmentVariable("PATH");
			if (environmentVariable.IndexOf(text, StringComparison.OrdinalIgnoreCase) == -1)
			{
				environmentVariable = text + ";" + environmentVariable;
				Environment.SetEnvironmentVariable("PATH", environmentVariable);
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309427u, ULSCat.msoulscat_ULS, ex);
		}
	}

	private unsafe static void CompleteInit()
	{
		try
		{
			SafeWaitHandle sqmSessionEvent = new SafeWaitHandle(IntPtr.Zero, ownsHandle: true);
			NativeMethods.Call_ULSGetConfig(ref rgTraceEnabled, ref rgEventEnabled);
			NativeMethods.Call_ULSGetInternalConfig(ref sqmSessionEvent, ref pfEnableTraceCache, ref hTraceLevelOverride, ref hTraceLevelOverrideRegAPI);
			if (!sqmSessionEvent.IsInvalid)
			{
				nativeSqmSessionEvent.SafeWaitHandle = sqmSessionEvent;
				ThreadPool.RegisterWaitForSingleObject(nativeSqmSessionEvent, OnNewSqmSession, null, -1, executeOnlyOnce: false);
			}
			string environmentVariable = Environment.GetEnvironmentVariable("_ULS_MAX_LOGGING_GAP_IN_MILLISECONDS_");
			if (!string.IsNullOrEmpty(environmentVariable) && int.TryParse(environmentVariable, out var result))
			{
				MaxLoggingGap = result;
			}
			string environmentVariable2 = Environment.GetEnvironmentVariable("_ULS_EXPAND_FORCED_LOGGING_MESSAGES_");
			if (!string.IsNullOrEmpty(environmentVariable2) && bool.TryParse(environmentVariable2, out var result2))
			{
				ExpandForcedLoggingMessages = result2;
			}
			string environmentVariable3 = Environment.GetEnvironmentVariable("_ULS_EXPAND_FORCED_LOGGING_CACHED_MESSAGES_");
			if (!string.IsNullOrEmpty(environmentVariable3) && bool.TryParse(environmentVariable3, out var result3))
			{
				ExpandForcedLoggingCachedMessages = result3;
			}
			s_fULSInitialized = true;
			CollectSqmSession();
			try
			{
				ExWatsonSetup.Instance.RegisterWatson();
			}
			catch (Exception ex)
			{
				SendTraceTag(6641376u, ULSCat.msoulscat_ULS, ULSTraceLevel.Monitorable, "RegisterWatson encountered an Error. {0}.", ex.Message);
			}
		}
		catch (Exception ex2)
		{
			SendExceptionTag(930309428u, ULSCat.msoulscat_ULS, ex2);
		}
	}

	public static bool WaitForInitialization(int timeoutMs)
	{
		if (EnsureInitialized(fTracing: false))
		{
			return true;
		}
		if (s_InitializeAttemptCount >= 3)
		{
			return false;
		}
		DateTime utcNow = DateTime.UtcNow;
		while ((DateTime.UtcNow - utcNow).TotalMilliseconds < (double)timeoutMs)
		{
			Thread.Sleep(10);
			if (EnsureInitialized(fTracing: false))
			{
				return true;
			}
			if (s_InitializeAttemptCount >= 3)
			{
				return false;
			}
		}
		return false;
	}

	private static bool EnsureInitialized(bool fTracing)
	{
		if (!s_fULSInitialized)
		{
			if (s_InitializeAttemptCount >= 3)
			{
				return false;
			}
			if (Monitor.IsEntered(_syncRoot))
			{
				return false;
			}
			if (!Monitor.TryEnter(_syncRoot))
			{
				return false;
			}
			try
			{
				if (s_InitializeAttemptCount < 3)
				{
					Interlocked.Increment(ref s_InitializeAttemptCount);
					DoInitialize();
				}
			}
			finally
			{
				Monitor.Exit(_syncRoot);
			}
			if (!s_fULSInitialized)
			{
				return false;
			}
		}
		if (!fTracing)
		{
			return true;
		}
		HttpContext current = HttpContext.Current;
		CorrelationContext correlationContext = CorrelationContext.FromCurrentContext();
		if (correlationContext != null && correlationContext.ContextId != s_CurrentContextId)
		{
			Guid guid = s_CurrentContextId;
			s_CurrentContextId = correlationContext.ContextId;
			if (hTraceLevelOverride != uint.MaxValue)
			{
				NativeMethods.TlsSetValue(hTraceLevelOverride, (IntPtr)(long)correlationContext.TraceLevelOverride);
			}
			if (hTraceLevelOverrideRegAPI != uint.MaxValue)
			{
				NativeMethods.TlsSetValue(hTraceLevelOverrideRegAPI, (IntPtr)correlationContext.TraceLevelOverrideRegAPI);
			}
			s_cacheTrace = correlationContext.CacheVerboseTrace;
			s_needFlushTraceCache = correlationContext.NeedFlushTraceCache;
			if (correlationContext.CacheVerboseTrace)
			{
				NativeMethods.Call_TurnOnThreadCache();
			}
			else
			{
				NativeMethods.Call_TurnOffThreadCache();
			}
			Guid[] array = correlationContext.GuidStack.ToArray();
			NativeMethods.Call_ULSCorrelationSet(array, array.Length);
			EnsureManagedActivityId();
			if (guid != Guid.Empty && ShouldTrace(ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Verbose))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("Thread change");
				stringBuilder.AppendFormat("; resetting trace level override to {0}", correlationContext.TraceLevelOverride);
				stringBuilder.Append("; resetting correlation to");
				if (array.Length == 0)
				{
					stringBuilder.Append(" empty list");
				}
				else
				{
					Guid[] array2 = array;
					foreach (Guid guid2 in array2)
					{
						stringBuilder.AppendFormat(" {0}", guid2);
					}
				}
				SendTraceTag(963076917u, ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Verbose, stringBuilder.ToString());
			}
			if (correlationContext.GuidStack.Count == 0)
			{
				Guid id = correlationContext.CorrelationOverride;
				if (id != Guid.Empty)
				{
					EventProvider.SetActivityId(ref id);
				}
			}
		}
		if (_onPreProcessTrace != null)
		{
			if (_preProcessTraceCallback == null)
			{
				_preProcessTraceCallback = PreProcessTrace;
			}
		}
		else
		{
			_preProcessTraceCallback = null;
		}
		try
		{
			NativeMethods.Call_ULSSetPreProcessTraceCallback(_preProcessTraceCallback);
		}
		catch (EntryPointNotFoundException)
		{
		}
		if (current != null && current.Trace.IsEnabled)
		{
			if (_sendTraceCallback == null)
			{
				_sendTraceCallback = SendTraceToHttpContext;
			}
			NativeMethods.Call_ULSSetSendTraceCallback(_sendTraceCallback);
		}
		else
		{
			_sendTraceCallback = null;
			NativeMethods.Call_ULSSetSendTraceCallback(_sendTraceCallback);
		}
		return true;
	}

	private static IntPtr PreProcessTrace(uint tagID, string category, ULSTraceLevel level, string output)
	{
		try
		{
			PreProcessTraceHandler onPreProcessTrace = _onPreProcessTrace;
			if (onPreProcessTrace != null)
			{
				string text = onPreProcessTrace(ref tagID, ref category, ref level, ref output);
				if (text != null)
				{
					byte[] bytes = Encoding.Unicode.GetBytes(text + '\0');
					IntPtr intPtr = Marshal.AllocHGlobal(bytes.Length);
					Marshal.Copy(bytes, 0, intPtr, bytes.Length);
					return intPtr;
				}
			}
		}
		catch (Exception ex)
		{
			SendTraceTag(1902401u, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "ULSPreProcessTrace callback raised an exception: {0}", ex);
		}
		return (IntPtr)0;
	}

	private static void OnNewSqmSession(object state, bool timedOut)
	{
		try
		{
			lock (_syncRoot)
			{
			}
			SendTraceTag(930309429u, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "Received SQM session notification");
			if (ULS.NewSQMSession != null)
			{
				ULS.NewSQMSession(typeof(ULS), new EventArgs());
			}
			CollectSqmSession();
		}
		catch (Exception ex)
		{
			SendTraceTag(1700882483u, ULSCat.msoulscat_ULS, ULSTraceLevel.Monitorable, ex.ToString());
		}
	}

	private unsafe static byte GetThrottlingConfig(uint categoryID, byte* rgConfigEnabled)
	{
		if (rgConfigEnabled == null)
		{
			return 0;
		}
		if (categoryID == 0)
		{
			return *rgConfigEnabled;
		}
		int num = 1;
		ushort num2 = (ushort)((categoryID & 0xFFFF000) >> 12);
		while (rgConfigEnabled[num] != 0 || rgConfigEnabled[num + 1] != 0)
		{
			ushort num3 = (ushort)((rgConfigEnabled[num + 1] << 8) + rgConfigEnabled[num]);
			ushort num4 = (ushort)((rgConfigEnabled[num + 3] << 8) + rgConfigEnabled[num + 2]);
			if (num4 >= 4096)
			{
				return *rgConfigEnabled;
			}
			if (num2 == num3)
			{
				ushort num5 = (ushort)(categoryID & 0xFFF);
				if (num5 >= num4)
				{
					return *rgConfigEnabled;
				}
				return rgConfigEnabled[num + 4 + num5];
			}
			num += 4 + num4;
			if (num >= 2044)
			{
				return *rgConfigEnabled;
			}
		}
		return *rgConfigEnabled;
	}

	public static bool ShouldTrace(ULSCatBase categoryID, ULSTraceLevel level)
	{
		bool wasAutoForced;
		return ShouldTrace(categoryID, level, autoForceAfterMaxLoggingGap: false, out wasAutoForced);
	}

	private unsafe static bool ShouldTrace(ULSCatBase categoryID, ULSTraceLevel level, bool autoForceAfterMaxLoggingGap, out bool wasAutoForced)
	{
		wasAutoForced = false;
		if (!EnsureInitialized(fTracing: false))
		{
			return false;
		}
		try
		{
			if (rgTraceEnabled == null)
			{
				return false;
			}
			if (pfEnableTraceCache != null && *pfEnableTraceCache && ULSTraceLevel.Verbose >= level)
			{
				return true;
			}
			if (categoryID == null)
			{
				categoryID = ULSCat.msoulscat_Unknown;
			}
			byte throttlingConfig = GetThrottlingConfig(categoryID.Id, rgTraceEnabled);
			if ((byte)level <= throttlingConfig)
			{
				return true;
			}
			CorrelationContext correlationContext = CorrelationContext.FromCurrentContext();
			if (correlationContext != null)
			{
				if (level <= correlationContext.TraceLevelOverride)
				{
					return true;
				}
				if (autoForceAfterMaxLoggingGap && correlationContext.LastTracedTime.AddMilliseconds(MaxLoggingGap) < DateTime.UtcNow)
				{
					wasAutoForced = true;
					return true;
				}
				return false;
			}
			if (hTraceLevelOverride != uint.MaxValue)
			{
				int num = NativeMethods.TlsGetValue(hTraceLevelOverride).ToInt32();
				if (num > 0)
				{
					return (int)level <= num;
				}
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309432u, ULSCat.msoulscat_ULS, ex);
		}
		return false;
	}

	public unsafe static bool ShouldEvent(ULSCatBase categoryID, ULSEventSeverity severity)
	{
		if (!EnsureInitialized(fTracing: false))
		{
			return false;
		}
		try
		{
			if (rgEventEnabled == null)
			{
				return false;
			}
			if (categoryID == null)
			{
				categoryID = ULSCat.msoulscat_Unknown;
			}
			byte throttlingConfig = GetThrottlingConfig(categoryID.Id, rgEventEnabled);
			return throttlingConfig >= (byte)severity;
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309473u, ULSCat.msoulscat_ULS, ex);
			return false;
		}
	}

	public static bool ShouldWatson()
	{
		try
		{
			if (!EnsureInitialized(fTracing: false))
			{
				return false;
			}
			return NativeMethods.Call_ULSShouldWatson() != 0;
		}
		catch (Exception)
		{
			return true;
		}
	}

	public static void SendMappedEventTag(uint tagID, ULSEventBase eventID, params object[] data)
	{
		SendMappedEventImpl(fAllowBinaryTypes: false, tagID, eventID, data);
	}

	private static void SendStronglyTypedEvent(ULSEventBase eventID, params object[] data)
	{
		SendMappedEventImpl(fAllowBinaryTypes: true, 0u, eventID, data);
	}

	private static void SendMappedEventImpl(bool fAllowBinaryTypes, uint tagID, ULSEventBase eventID, params object[] data)
	{
		GCHandle[] handles = null;
		try
		{
			if (EnsureInitialized(fTracing: true))
			{
				if (eventID == null)
				{
					SendTraceTag(963327032u, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Skipping SendMappedEvent because eventID is null");
					return;
				}
				GetParamData(fAllowBinaryTypes, data, out var result, out handles, null);
				NativeMethods.Call_DoMappedEventAp(tagID, eventID.Id, result);
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309475u, ULSCat.msoulscat_ULS, ex);
		}
		finally
		{
			FreeHandles(handles);
		}
	}

	public static int GetMappedEventId(ULSEventBase eventID)
	{
		try
		{
			if (!EnsureInitialized(fTracing: false) || eventID == null)
			{
				return 0;
			}
			return NativeMethods.Call_ULSGetMappedEventId(eventID.Id);
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309476u, ULSCat.msoulscat_ULS, ex);
		}
		return 0;
	}

	public static void CorrelationCloseExistingAndStartNew(Guid guid)
	{
		try
		{
			if (!EnsureInitialized(fTracing: true))
			{
				return;
			}
			SendTraceTag(2208077u, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "Clearing all existing correlation context from this thread");
			CorrelationContext correlationContext = CorrelationContext.FromCurrentContext();
			if (correlationContext != null)
			{
				lock (correlationContext.GuidStack)
				{
					correlationContext.GuidStack.Clear();
				}
			}
			Guid[] array = new Guid[0];
			NativeMethods.Call_ULSCorrelationSet(array, array.Length);
			CorrelationStart(guid);
		}
		catch (Exception ex)
		{
			SendExceptionTag(2208078u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static void CorrelationStart()
	{
		CorrelationStart(Guid.NewGuid());
	}

	public static void CorrelationStart(Guid guid)
	{
		try
		{
			if (!EnsureInitialized(fTracing: true))
			{
				return;
			}
			if (guid == Guid.Empty)
			{
				guid = Guid.NewGuid();
			}
			CorrelationContext correlationContext = CorrelationContext.FromCurrentContext();
			if (correlationContext != null)
			{
				lock (correlationContext.GuidStack)
				{
					if (correlationContext.GuidStack.Count + 1 >= 32)
					{
						SendTraceTag(2208080u, ULSCat.msoulscat_ULS, ULSTraceLevel.Monitorable, "Correlation stack exceeded threshold, clearing the oldest items from the stack");
						Guid[] array = new Guid[16];
						for (int i = 0; i < array.Length; i++)
						{
							ref Guid reference = ref array[i];
							reference = correlationContext.GuidStack.Pop();
						}
						correlationContext.GuidStack.Clear();
						for (int num = array.Length - 1; num > 0; num--)
						{
							correlationContext.GuidStack.Push(array[num]);
						}
						Guid[] array2 = correlationContext.GuidStack.ToArray();
						NativeMethods.Call_ULSCorrelationSet(array2, array2.Length);
					}
					correlationContext.GuidStack.Push(guid);
					if (correlationContext.GuidStack.Count == 1)
					{
						correlationContext.CorrelationOverride = guid;
					}
				}
			}
			NativeMethods.Call_ULSCorrelationStart(ref guid);
			EnsureManagedActivityId();
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309477u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static void CorrelationEnd()
	{
		try
		{
			if (!EnsureInitialized(fTracing: true))
			{
				return;
			}
			NativeMethods.Call_ULSCorrelationEnd();
			CorrelationContext correlationContext = CorrelationContext.FromCurrentContext();
			if (correlationContext == null)
			{
				return;
			}
			RefreshTraceOverrideInCorrelationContext(correlationContext);
			lock (correlationContext.GuidStack)
			{
				if (correlationContext.GuidStack.Count > 0)
				{
					correlationContext.GuidStack.Pop();
				}
				if (correlationContext.GuidStack.Count <= 0)
				{
					_ = Guid.Empty;
				}
				else
				{
					correlationContext.GuidStack.Peek();
				}
				CorrelationGet();
				if (correlationContext.GuidStack.Count == 0)
				{
					Guid id = correlationContext.CorrelationOverride;
					if (id != Guid.Empty)
					{
						EventProvider.SetActivityId(ref id);
					}
				}
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309478u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static Guid CorrelationGet()
	{
		Guid pguid = Guid.Empty;
		try
		{
			if (!EnsureInitialized(fTracing: true))
			{
				return pguid;
			}
			NativeMethods.Call_ULSCorrelationGet(ref pguid);
		}
		catch (Exception ex)
		{
			SendExceptionTag(845901167u, ULSCat.msoulscat_ULS, ex);
		}
		return pguid;
	}

	public static Guid CorrelationGetVisibleID()
	{
		Guid pguid = Guid.Empty;
		try
		{
			if (!EnsureInitialized(fTracing: true))
			{
				return pguid;
			}
			NativeMethods.Call_ULSCorrelationGetVisibleID(ref pguid);
		}
		catch (Exception ex)
		{
			SendExceptionTag(1635282230u, ULSCat.msoulscat_ULS, ex);
		}
		return pguid;
	}

	private static void RefreshTraceOverrideInCorrelationContext(CorrelationContext correlationContext)
	{
		if (correlationContext != null)
		{
			if (hTraceLevelOverride != uint.MaxValue)
			{
				int traceLevelOverride = NativeMethods.TlsGetValue(hTraceLevelOverride).ToInt32();
				correlationContext.TraceLevelOverride = (ULSTraceLevel)traceLevelOverride;
			}
			if (hTraceLevelOverrideRegAPI != uint.MaxValue)
			{
				int traceLevelOverrideRegAPI = NativeMethods.TlsGetValue(hTraceLevelOverrideRegAPI).ToInt32();
				correlationContext.TraceLevelOverrideRegAPI = traceLevelOverrideRegAPI;
			}
		}
	}

	public static void CorrelationAdd(string key, string value)
	{
		try
		{
			if (EnsureInitialized(fTracing: true))
			{
				NativeMethods.Call_ULSCorrelationAdd(key, value);
				CorrelationContext correlationContext = CorrelationContext.FromCurrentContext();
				RefreshTraceOverrideInCorrelationContext(correlationContext);
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(1836544869u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static void TraceLevelOverrideStart(ULSTraceLevel level)
	{
		try
		{
			if (EnsureInitialized(fTracing: true))
			{
				NativeMethods.Call_ULSTraceLevelOverrideStart(level);
				CorrelationContext correlationContext = CorrelationContext.FromCurrentContext();
				if (correlationContext != null)
				{
					correlationContext.TraceLevelOverride = level;
				}
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(846608487u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static bool GetOverrideTraceLevel(ref ULSTraceLevel level)
	{
		try
		{
			if (!EnsureInitialized(fTracing: true))
			{
				return false;
			}
			CorrelationContext correlationContext = CorrelationContext.FromCurrentContext();
			if (correlationContext != null)
			{
				level = correlationContext.TraceLevelOverride;
				return true;
			}
			return NativeMethods.Call_ULSGetOverrideTraceLevel(ref level);
		}
		catch (Exception ex)
		{
			SendExceptionTag(291036u, ULSCat.msoulscat_ULS, ex);
		}
		return false;
	}

	public static void TraceLevelOverrideStop()
	{
		try
		{
			if (EnsureInitialized(fTracing: true))
			{
				NativeMethods.Call_ULSTraceLevelOverrideStop();
				CorrelationContext correlationContext = CorrelationContext.FromCurrentContext();
				RefreshTraceOverrideInCorrelationContext(correlationContext);
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(846608488u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static void FlushTrace()
	{
		try
		{
			if (EnsureInitialized(fTracing: false))
			{
				NativeMethods.Call_ULSFlushTrace();
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309479u, ULSCat.msoulscat_ULS, ex);
		}
	}

	private static void CacheTraceGap(CorrelationContext context, uint tagID)
	{
		if (context == null)
		{
			return;
		}
		Stopwatch lastCachedTraceTime = context.LastCachedTraceTime;
		List<Tuple<uint, uint, long>> largeGaps = context.LargeGaps;
		uint lastCachedTraceTagID = context.LastCachedTraceTagID;
		lock (lastCachedTraceTime)
		{
			long elapsedMilliseconds = lastCachedTraceTime.ElapsedMilliseconds;
			if (largeGaps.Count == 0 || largeGaps[0].Item3 < elapsedMilliseconds)
			{
				largeGaps.Clear();
				largeGaps.Add(Tuple.Create(lastCachedTraceTagID, tagID, elapsedMilliseconds));
			}
			lastCachedTraceTime.Restart();
			context.LastCachedTraceTagID = tagID;
		}
	}

	private static void CacheMicroTrace(CorrelationContext context, uint tagID, ULSTraceLevel level)
	{
		if (context == null || (context.MicroTraceTags != null && context.MicroTraceTags.Length >= 10000))
		{
			return;
		}
		Stopwatch lastMicroTraceTime = context.LastMicroTraceTime;
		StringBuilder stringBuilder = context.MicroTraceTags;
		if (!ShouldTrace(ULSCat.msoulscat_ULS_MicroTrace, level))
		{
			return;
		}
		lock (lastMicroTraceTime)
		{
			long elapsedMilliseconds = lastMicroTraceTime.ElapsedMilliseconds;
			if (stringBuilder == null)
			{
				stringBuilder = (context.MicroTraceTags = new StringBuilder(4000));
			}
			else
			{
				stringBuilder.Append(',');
			}
			stringBuilder.Append(elapsedMilliseconds);
			stringBuilder.Append(' ');
			stringBuilder.Append(TaggingUtilities.GetTagFromiTag(tagID));
			lastMicroTraceTime.Restart();
		}
	}

	private static void CacheTraceId(uint tagID, ULSTraceLevel level)
	{
		CorrelationContext context = CorrelationContext.FromCurrentContext();
		CacheTraceGap(context, tagID);
		CacheMicroTrace(context, tagID, level);
	}

	private static void CacheSkippedTrace(uint tagID, ULSCatBase categoryID, ULSTraceLevel level, string output, params object[] data)
	{
		CorrelationContext correlationContext = CorrelationContext.FromCurrentContext();
		if (correlationContext != null)
		{
			correlationContext.LastSkippedTraceTime = DateTime.UtcNow;
			correlationContext.LastSkippedTraceTagID = tagID;
			correlationContext.LastSkippedTraceCategoryID = categoryID.Id;
			correlationContext.LastSkippedTraceLevel = (int)level;
			correlationContext.LastSkippedTraceOutput = (ExpandForcedLoggingCachedMessages ? GetFormattedString(output, data) : output);
		}
	}

	private static void HandleLoggingGaps()
	{
		CorrelationContext correlationContext = CorrelationContext.FromCurrentContext();
		if (correlationContext != null)
		{
			if (correlationContext.LastSkippedTraceTime != DateTime.MaxValue && correlationContext.LastTracedTime.AddMilliseconds(MaxLoggingGap) < DateTime.UtcNow)
			{
				string output = string.Concat("[Forced due to logging gap, cached @ ", correlationContext.LastSkippedTraceTime.ToLocalTime().ToString("MM/dd/yyyy HH:mm:ss.ff", CultureInfo.InvariantCulture), ", Original Level: ", (ULSTraceLevel)correlationContext.LastSkippedTraceLevel, "] ", correlationContext.LastSkippedTraceOutput);
				SendTraceImpl(correlationContext.LastSkippedTraceTagID, new ULSCatBase(correlationContext.LastSkippedTraceCategoryID), ULSTraceLevel.High, output, null);
			}
			correlationContext.LastSkippedTraceTime = DateTime.MaxValue;
			correlationContext.LastTracedTime = DateTime.UtcNow;
		}
	}

	private static void SendTraceData(uint tagID, ULSProxyOriginData originData, ULSCatBase categoryID, ULSTraceLevel level, string output, params object[] data)
	{
		CacheTraceId(tagID, level);
		bool wasAutoForced = false;
		if ((originData == null || !originData.ForceTrace) && !ShouldTrace(categoryID, level, autoForceAfterMaxLoggingGap: true, out wasAutoForced))
		{
			CacheSkippedTrace(tagID, categoryID, level, output, data);
			return;
		}
		HandleLoggingGaps();
		if (wasAutoForced)
		{
			output = string.Concat("[Forced due to logging gap, Original Level: ", level, "] ", output);
			level = ULSTraceLevel.High;
			if (!ExpandForcedLoggingMessages)
			{
				data = null;
			}
		}
		SendTraceImpl(tagID, originData, categoryID, level, output, data);
	}

	public static Tuple<uint, uint, long> GetLongestGapFromContext()
	{
		Tuple<uint, uint, long> result = new Tuple<uint, uint, long>(0u, 0u, 0L);
		CorrelationContext correlationContext = CorrelationContext.FromCurrentContext();
		if (correlationContext != null)
		{
			long num = -1L;
			for (int i = 0; i < correlationContext.LargeGaps.Count; i++)
			{
				Tuple<uint, uint, long> tuple = correlationContext.LargeGaps[i];
				if (tuple.Item3 > num)
				{
					result = tuple;
					num = tuple.Item3;
				}
			}
		}
		return result;
	}

	public static string FlushMicroTrace()
	{
		string text = null;
		CorrelationContext correlationContext = CorrelationContext.FromCurrentContext();
		if (correlationContext != null)
		{
			try
			{
				int num = 0;
				ULSTraceLevel[] array = new ULSTraceLevel[5]
				{
					ULSTraceLevel.VerboseEx,
					ULSTraceLevel.Verbose,
					ULSTraceLevel.Medium,
					ULSTraceLevel.High,
					ULSTraceLevel.Monitorable
				};
				while (!ShouldTrace(ULSCat.msoulscat_ULS_MicroTrace, array[num]))
				{
					num++;
					if (num >= array.Length)
					{
						num = 2;
						break;
					}
				}
				lock (correlationContext.LastMicroTraceTime)
				{
					text = ((correlationContext.MicroTraceTags == null) ? "(none)" : correlationContext.MicroTraceTags.ToString());
					SendTraceImpl(MicroTraceiTag, ULSCat.msoulscat_ULS_MicroTrace, array[num], "Micro Trace Tags: " + text, null);
				}
			}
			catch
			{
				SendTraceImpl(MicroTraceiTag, ULSCat.msoulscat_ULS_MicroTrace, ULSTraceLevel.Medium, "Micro Trace Tags: (failed)", null);
			}
			finally
			{
				correlationContext.MicroTraceTags = null;
			}
		}
		return text;
	}

	public static void SendTraceTag(uint tagID, ULSCatBase categoryID, ULSTraceLevel level)
	{
		try
		{
			SendTraceData(tagID, null, categoryID, level, string.Empty, null);
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309483u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static void SendTraceTag(uint tagID, ULSCatBase categoryID, ULSTraceLevel level, string output)
	{
		try
		{
			SendTraceData(tagID, null, categoryID, level, output, null);
		}
		catch (Exception ex)
		{
			SendExceptionTag(946682211u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static void SendTraceTag(uint tagID, ULSCatBase categoryID, ULSTraceLevel level, string output, params object[] data)
	{
		try
		{
			SendTraceData(tagID, null, categoryID, level, output, data);
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309485u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static void SendProxyTraceTag(uint tagID, string exeName, DateTime timestamp, ULSCatBase categoryID, ULSTraceLevel level, string output, params object[] data)
	{
		try
		{
			SendTraceData(tagID, new ULSProxyOriginData
			{
				ExeName = exeName,
				Timestamp = timestamp
			}, categoryID, level, output, data);
		}
		catch (Exception ex)
		{
			SendExceptionTag(3784914u, ULSCat.msoulscat_ULS, ex);
		}
	}

	private static void InitializeCriticalTraceMonitor()
	{
		SPCriticalTraceCounter.Initialize();
	}

	private static void InitializeCriticalTraceMonitor(uint tagID, ULSTraceLevel level)
	{
		SPCriticalTraceCounter.Initialize(tagID, (int)level);
	}

	private static void SendTraceImpl(uint tagID, ULSCatBase categoryID, ULSTraceLevel level, string output, object[] data)
	{
		SendTraceImpl(tagID, null, categoryID, level, output, data);
	}

	private static void SendTraceImpl(uint tagID, ULSProxyOriginData originData, ULSCatBase categoryID, ULSTraceLevel level, string output, object[] data)
	{
		try
		{
			s_threadInSendTrace++;
			if (s_threadInSendTrace > 2)
			{
				return;
			}
			if (ULS.OnSendTrace != null)
			{
				ULS.OnSendTrace(ref tagID, ref categoryID, ref level, ref output);
			}
			InitializeCriticalTraceMonitor(tagID, level);
			if (EnsureInitialized(fTracing: true))
			{
				string formattedString = GetFormattedString(output, data);
				if (categoryID == null)
				{
					categoryID = ULSCat.msoulscat_Unknown;
				}
				if (originData != null)
				{
					NativeMethods.Call_ULSProxySendFormattedTrace(tagID, originData.ExeName, (ulong)(originData.Timestamp.Ticks - new DateTime(1601, 1, 1).Ticks), categoryID.Id, level, formattedString, forceTrace: false);
				}
				else
				{
					NativeMethods.Call_ULSSendFormattedTrace(tagID, categoryID.Id, level, formattedString, forceTrace: false);
				}
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(945906538u, ULSCat.msoulscat_ULS, ex);
		}
		finally
		{
			s_threadInSendTrace--;
		}
	}

	internal static void __ULSSendCustomTrace(uint tagID, string categoryName, string areaName, ULSTraceLevel level, string formatString, params object[] data)
	{
		if (!EnsureInitialized(fTracing: true))
		{
			return;
		}
		string formattedString = GetFormattedString(formatString, data);
		try
		{
			NativeMethods.Call_ULSSendCustomTrace(tagID, categoryName, areaName, level, formattedString);
		}
		catch (Exception ex)
		{
			SendExceptionTag(1718104176u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static void SendTraceWithCallStackTag(uint tagID, ULSCatBase categoryID, ULSTraceLevel level)
	{
		try
		{
			if (ShouldTrace(categoryID, level))
			{
				SendTraceWithCallstackImpl(tagID, categoryID, level, null, null);
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(1630763365u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static void SendTraceWithCallStackTag(uint tagID, ULSCatBase categoryID, ULSTraceLevel level, string output)
	{
		try
		{
			if (ShouldTrace(categoryID, level))
			{
				SendTraceWithCallstackImpl(tagID, categoryID, level, output, null);
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(1630763366u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static void SendTraceWithCallStackTag(uint tagID, ULSCatBase categoryID, ULSTraceLevel level, string output, params object[] data)
	{
		try
		{
			if (ShouldTrace(categoryID, level))
			{
				SendTraceWithCallstackImpl(tagID, categoryID, level, output, data);
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(1630763367u, ULSCat.msoulscat_ULS, ex);
		}
	}

	private static void SendTraceWithCallstackImpl(uint tagID, ULSCatBase categoryID, ULSTraceLevel level, string output, object[] data)
	{
		try
		{
			StackTrace stackTrace = new StackTrace(2);
			string text = " StackTrace:" + stackTrace.ToString();
			text = text.Replace("{", "{{");
			text = text.Replace("}", "}}");
			output = ((!string.IsNullOrEmpty(output)) ? (output + text) : text);
			SendTraceImpl(tagID, categoryID, level, output, data);
		}
		catch (Exception ex)
		{
			SendExceptionTag(1630763368u, ULSCat.msoulscat_ULS, ex);
		}
	}

	private static void SendTraceToHttpContext(uint tagID, string category, ULSTraceLevel level, string output)
	{
		try
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				return;
			}
			SPCriticalTraceCounter.AddDataToScope(tagID, category, (int)level, output);
			if (current.Trace.IsEnabled)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "Tag({0}) {1}", new object[2]
				{
					EventIdToString(tagID),
					output
				});
				if (level <= ULSTraceLevel.Unexpected)
				{
					current.Trace.Warn(category, message);
				}
				else
				{
					current.Trace.Write(category, message);
				}
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309486u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static void SetErrorReportingAutomaticUpload(bool enabled)
	{
		if (!EnsureInitialized(fTracing: false))
		{
			return;
		}
		try
		{
			NativeMethods.Call_ULSSetErrorReportingAutomaticUpload(enabled);
		}
		catch (Exception ex)
		{
			SendExceptionTag(946549615u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static void SendWatsonOnExceptionTag(uint tagID, ULSCatBase categoryID, string output, bool fRethrowException, TryBlock tryBlock, CatchBlock catchBlock, FinallyBlock finallyBlock)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		if (tryBlock != null)
		{
			TryBlock val = (TryBlock)Delegate.CreateDelegate(typeof(TryBlock), tryBlock.Target, tryBlock.Method);
			CatchBlock val2 = null;
			if (catchBlock != null)
			{
				val2 = (CatchBlock)Delegate.CreateDelegate(typeof(CatchBlock), catchBlock.Target, catchBlock.Method);
			}
			FinallyBlock val3 = null;
			if (finallyBlock != null)
			{
				val3 = (FinallyBlock)Delegate.CreateDelegate(typeof(FinallyBlock), finallyBlock.Target, finallyBlock.Method);
			}
			FirstChanceHandler.ExceptionFilter(fRethrowException, val, (FilterBlock)delegate(Exception ex)
			{
				SendExceptionTag(tagID, categoryID, ex, output);
				return true;
			}, val2, val3);
		}
	}

	private static void CopyStringToBucketParameter(out char[] parameter, string sourceString)
	{
		parameter = new char[255];
		sourceString.CopyTo(0, parameter, 0, Math.Min(255, sourceString.Length));
	}

	private static uint GetTimestampForModule(Module module)
	{
		uint result = uint.MaxValue;
		IntPtr hINSTANCE = Marshal.GetHINSTANCE(module);
		if (hINSTANCE != IntPtr.Zero)
		{
			result = NativeMethods.GetTimestampForLoadedLibrary(hINSTANCE);
		}
		return result;
	}

	private static string GetCustomExceptionStringRepresentation(Exception ex)
	{
		string result = ex.GetType().Name;
		if (ex is SPException ex2)
		{
			uint errorCode = (uint)ex2.ErrorCode;
			result = string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2]
			{
				ex2.GetType().Name,
				errorCode.ToString("X8", CultureInfo.InvariantCulture)
			});
		}
		return result;
	}

	private static void PopulateBucketParameters(uint tagID, Exception ex, out BucketParameters bucketParams)
	{
		bucketParams = default(BucketParameters);
		if (ex != null)
		{
			StackTrace stackTrace = new StackTrace(ex, fNeedFileInfo: false);
			StackFrame frame;
			if (stackTrace.FrameCount > 0 && (frame = stackTrace.GetFrame(0)) != null)
			{
				bool flag = frame.GetILOffset() != -1;
				bool flag2 = Marshal.GetExceptionPointers() != IntPtr.Zero;
				if (flag || !flag2)
				{
					MethodBase method;
					Module module;
					Assembly assembly;
					if (null != (method = frame.GetMethod()) && null != (module = method.Module) && null != (assembly = module.Assembly))
					{
						AssemblyName name = assembly.GetName();
						if (name == null)
						{
							bucketParams.dw3 = uint.MaxValue;
							bucketParams.dw4 = uint.MaxValue;
						}
						else
						{
							if (assembly.ManifestModule == module)
							{
								CopyStringToBucketParameter(out bucketParams.p3, name.Name);
							}
							else
							{
								CopyStringToBucketParameter(out bucketParams.p3, name.Name + "+" + module.Name);
							}
							FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(assembly.Location);
							if (versionInfo != null && versionInfo.FileVersion != null)
							{
								bucketParams.dw4 = (uint)((versionInfo.FileMajorPart << 24) | (versionInfo.FileMinorPart << 16) | versionInfo.FileBuildPart);
							}
							else
							{
								bucketParams.dw4 = uint.MaxValue;
							}
						}
						bucketParams.dw5 = GetTimestampForModule(module);
						bucketParams.dw6 = (uint)(method.MetadataToken & 0xFFFFFF);
						bucketParams.dw7 = (uint)frame.GetILOffset();
					}
					string sourceString = ex.GetType().Name;
					SqlException ex2 = null;
					COMException ex3 = null;
					if (ex is SqlException ex4)
					{
						sourceString = string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2}", new object[3]
						{
							ex4.GetType().Name,
							ex4.Number,
							ex4.State
						});
					}
					else if (ex is COMException ex5)
					{
						uint errorCode = (uint)ex5.ErrorCode;
						sourceString = string.Format(CultureInfo.InvariantCulture, "{0}:{1}", new object[2]
						{
							ex5.GetType().Name,
							errorCode.ToString("X8", CultureInfo.InvariantCulture)
						});
					}
					else
					{
						try
						{
							sourceString = GetCustomExceptionStringRepresentation(ex);
						}
						catch (FileNotFoundException)
						{
							SendTraceTag(1647933553u, ULSCat.msoulscat_ULS, ULSTraceLevel.Medium, "use exception type name as P8 param because some dependency dlls cannot be found");
						}
					}
					CopyStringToBucketParameter(out bucketParams.p8, sourceString);
				}
			}
		}
		bucketParams.dw9 = tagID;
		bucketParams.fInited = 1;
	}

	public static void SendExceptionTag(uint tagID, ULSCatBase categoryID, Exception ex)
	{
		SendExceptionExTag(tagID, categoryID, ex, null, string.Empty);
	}

	public static void SendExceptionTag(uint tagID, ULSCatBase categoryID, Exception ex, string output, params object[] data)
	{
		SendExceptionExTag(tagID, categoryID, ex, null, output, data);
	}

	public static void SendExceptionExTag(uint tagID, ULSCatBase categoryID, Exception ex, string files, string output, params object[] data)
	{
		try
		{
			s_threadInSendException++;
			if (s_threadInSendException > 2)
			{
				return;
			}
			if (!ShouldWatson())
			{
				try
				{
					ExWatsonSetup.Instance.SendWatsonReport(ex);
				}
				catch (Exception ex2)
				{
					SendTraceTag(6641377u, ULSCat.msoulscat_ULS, ULSTraceLevel.Monitorable, "SendWatsonReport encountered an Error. {0}.", ex2.Message);
				}
			}
			if (CheckWatsonSuppression(tagID, categoryID, ex))
			{
				return;
			}
			InitializeCriticalTraceMonitor();
			if (!EnsureInitialized(fTracing: true))
			{
				return;
			}
			string dumpFileName = null;
			if (NativeMethods.Call_ULSShouldReportException() != 0)
			{
				dumpFileName = TextMiniDump(ex, tagID);
			}
			if (!string.IsNullOrEmpty(dumpFileName))
			{
				files = ((!string.IsNullOrEmpty(files)) ? (files + "|" + dumpFileName) : dumpFileName);
			}
			string formattedString = GetFormattedString(output, data);
			ReportWatsonException(tagID, categoryID, files, formattedString, ex);
			Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
			{
				if (!string.IsNullOrEmpty(dumpFileName) && File.Exists(dumpFileName))
				{
					File.Delete(dumpFileName);
				}
			});
		}
		catch (Exception ex3)
		{
			SendExceptionTag(862546535u, ULSCat.msoulscat_ULS, ex3);
		}
		finally
		{
			s_threadInSendException--;
		}
	}

	private static bool IsValidTimeframe(string text, int delay)
	{
		int hashCode = text.GetHashCode();
		if (buckets[hashCode] != null && ((DateTime)buckets[hashCode]).Add(new TimeSpan(delay / 60, delay % 60, 0)) > DateTime.Now)
		{
			return false;
		}
		buckets[hashCode] = DateTime.Now;
		return true;
	}

	private static XmlReader GetReaderForXmlFragment(string fragment)
	{
		if (string.IsNullOrEmpty(fragment))
		{
			return null;
		}
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.XmlResolver = null;
		xmlReaderSettings.IgnoreWhitespace = true;
		xmlReaderSettings.CloseInput = true;
		return XmlReader.Create(new StringReader(fragment), xmlReaderSettings);
	}

	private static void ParseClientInfo(string clientInfo, out string language, out string browserName, out string browserVersion)
	{
		language = null;
		browserName = null;
		browserVersion = null;
		using (XmlReader xmlReader = GetReaderForXmlFragment(clientInfo))
		{
			if (xmlReader == null || !xmlReader.IsStartElement("client"))
			{
				return;
			}
			bool flag = false;
			bool flag2 = false;
			while ((!flag || !flag2) && xmlReader.Read())
			{
				if (xmlReader.NodeType == XmlNodeType.Element)
				{
					if (!flag && xmlReader.Name == "language")
					{
						flag = true;
						language = xmlReader.ReadElementContentAsString();
					}
					if (!flag2 && xmlReader.Name == "browser")
					{
						flag2 = true;
						browserName = xmlReader.GetAttribute("name");
						browserVersion = xmlReader.GetAttribute("version");
					}
				}
			}
		}
		if ((string.IsNullOrEmpty(browserName) || string.IsNullOrEmpty(browserVersion)) && HttpContext.Current != null && HttpContext.Current.Request != null && HttpContext.Current.Request.Browser != null)
		{
			browserName = HttpContext.Current.Request.Browser.Browser;
			browserVersion = HttpContext.Current.Request.Browser.Version;
		}
		if ((string.IsNullOrEmpty(language) || (language.Length != 2 && (language.Length != 5 || language[2] != '-'))) && HttpContext.Current != null && HttpContext.Current.Request != null && HttpContext.Current.Request.UserLanguages != null && HttpContext.Current.Request.UserLanguages.Length > 0)
		{
			language = HttpContext.Current.Request.UserLanguages[0];
		}
	}

	private static void ParseCallstack(string callStack, out string functionName)
	{
		functionName = null;
		using XmlReader xmlReader = GetReaderForXmlFragment(callStack);
		if (xmlReader == null || !xmlReader.IsStartElement("stack") || !xmlReader.ReadToDescendant("function") || xmlReader.GetAttribute("depth") != "0")
		{
			return;
		}
		functionName = xmlReader.GetAttribute("signature");
		if (!string.IsNullOrEmpty(functionName))
		{
			int num = functionName.IndexOf('(');
			switch (num)
			{
			case 0:
				functionName = "anonymous";
				break;
			default:
				functionName = functionName.Substring(0, num);
				break;
			case -1:
				break;
			}
		}
	}

	private static string SanitizeParameter(string input)
	{
		char[] array = new char[16]
		{
			':', '\\', '/', '<', '>', '"', '|', '*', '?', '&',
			',', '%', ' ', '^', '`', '#'
		};
		string[] array2 = new string[23]
		{
			"CON", "PRN", "AUX", "CLOCK$", "NUL", "COM1", "COM2", "COM3", "COM4", "COM5",
			"COM6", "COM7", "COM8", "COM9", "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6",
			"LPT7", "LPT8", "LPT9"
		};
		StringBuilder stringBuilder = new StringBuilder(input);
		if (Array.Exists(array2, (string a) => input.StartsWith(a, StringComparison.OrdinalIgnoreCase) && (a.Length == input.Length || (input.Length > a.Length && input[a.Length] == '.'))))
		{
			stringBuilder[0] = 'X';
		}
		for (int num = 0; num < stringBuilder.Length; num++)
		{
			if (char.IsControl(stringBuilder[num]) || Array.IndexOf(array, stringBuilder[num]) != -1)
			{
				stringBuilder[num] = '_';
			}
		}
		return stringBuilder.ToString();
	}

	private static string[] GetParametersFromClientScriptException(ClientScriptExceptionParams cse)
	{
		if (cse.CallStack == null)
		{
			cse.CallStack = string.Empty;
		}
		if (cse.ClientInfo == null)
		{
			cse.ClientInfo = string.Empty;
		}
		if (cse.ErrorFile == null)
		{
			cse.ErrorFile = string.Empty;
		}
		if (cse.ErrorMessage == null)
		{
			cse.ErrorMessage = string.Empty;
		}
		if (cse.OriginalFileName == null)
		{
			cse.OriginalFileName = string.Empty;
		}
		if (cse.ProductName == null)
		{
			cse.ProductName = string.Empty;
		}
		if (cse.ProductVersion == null)
		{
			cse.ProductVersion = string.Empty;
		}
		if (cse.CallStack.Length + cse.ClientInfo.Length + cse.ErrorFile.Length + cse.ErrorMessage.Length + cse.OriginalFileName.Length + cse.ProductName.Length + cse.ProductVersion.Length > 6144)
		{
			SendTraceTag(1668641584u, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "ULSClientScriptException14 ignored; incoming data size exceeded limit");
			return null;
		}
		ParseCallstack(cse.CallStack, out var functionName);
		ParseClientInfo(cse.ClientInfo, out var language, out var browserName, out var browserVersion);
		string text = cse.ProductVersion;
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split('.');
			if (array.Length > 3)
			{
				array[3] = "0";
				text = string.Join(".", array, 0, 4);
			}
		}
		string[] array2 = new string[8]
		{
			cse.ProductName,
			text,
			cse.ErrorLine.ToString(CultureInfo.InvariantCulture),
			(language != null && language.StartsWith("en", StringComparison.OrdinalIgnoreCase)) ? cse.ErrorMessage : "NON-ENGLISH",
			browserName,
			browserVersion,
			null,
			cse.ErrorColumn.ToString(CultureInfo.InvariantCulture)
		};
		string text2 = null;
		if (!string.IsNullOrEmpty(cse.OriginalFileName))
		{
			text2 = cse.OriginalFileName;
		}
		else if (!string.IsNullOrEmpty(cse.ErrorFile) && (cse.ErrorFile.EndsWith(".js", StringComparison.OrdinalIgnoreCase) || cse.ErrorFile.EndsWith(".axd", StringComparison.OrdinalIgnoreCase)))
		{
			text2 = cse.ErrorFile;
		}
		if (!string.IsNullOrEmpty(text2) && !string.IsNullOrEmpty(functionName))
		{
			array2[6] = text2 + " " + functionName;
		}
		else if (!string.IsNullOrEmpty(text2))
		{
			array2[6] = text2;
		}
		else if (!string.IsNullOrEmpty(functionName))
		{
			array2[6] = functionName;
		}
		if (string.IsNullOrEmpty(array2[6]))
		{
			array2[2] = null;
		}
		for (int i = 0; i < array2.Length; i++)
		{
			if (string.IsNullOrEmpty(array2[i]))
			{
				array2[i] = "MISSING";
			}
			else
			{
				array2[i] = SanitizeParameter(array2[i]);
			}
		}
		return array2;
	}

	public static string[] SendClientScriptWatsonException(ClientScriptExceptionParams cse)
	{
		if (!ShouldWatson())
		{
			return null;
		}
		string[] parametersFromClientScriptException = GetParametersFromClientScriptException(cse);
		if (parametersFromClientScriptException == null)
		{
			return null;
		}
		string text = string.Join(";", parametersFromClientScriptException);
		SendTraceTag(2020631409u, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "ULSClientScriptException14 parameters: {0}", text);
		if (DateTime.Now - s_LastClientScriptReport < s_ClientScriptReportInterval || !Monitor.TryEnter(s_clientScriptSyncRoot))
		{
			SendTraceTag(1664627313u, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "ULSClientScriptException14 ignored; incoming rate exceeded throttle");
			return null;
		}
		try
		{
			if (IsValidTimeframe(text, cse.Delay))
			{
				string tempFileName = null;
				Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
				{
					tempFileName = GetTempFileName();
					if (tempFileName != null)
					{
						XmlWriterSettings settings = new XmlWriterSettings
						{
							Encoding = Encoding.UTF8,
							Indent = true
						};
						using XmlWriter xmlWriter = XmlWriter.Create(tempFileName, settings);
						xmlWriter.WriteStartDocument();
						xmlWriter.WriteStartElement("exception");
						xmlWriter.WriteAttributeString("source", "javascript");
						xmlWriter.WriteAttributeString("version", "1.0");
						xmlWriter.WriteStartElement("message");
						xmlWriter.WriteString(cse.ErrorMessage);
						xmlWriter.WriteEndElement();
						xmlWriter.WriteStartElement("line");
						xmlWriter.WriteString(cse.ErrorLine.ToString(CultureInfo.InvariantCulture));
						xmlWriter.WriteEndElement();
						xmlWriter.WriteStartElement("file");
						xmlWriter.WriteString(cse.ErrorFile);
						xmlWriter.WriteEndElement();
						xmlWriter.WriteStartElement("productVersion");
						xmlWriter.WriteString(cse.ProductVersion);
						xmlWriter.WriteEndElement();
						xmlWriter.WriteStartElement("timestamp");
						xmlWriter.WriteString(DateTimeOffset.Now.ToString("o", CultureInfo.InvariantCulture));
						xmlWriter.WriteEndElement();
						using (XmlReader xmlReader = GetReaderForXmlFragment(cse.ClientInfo))
						{
							if (xmlReader != null)
							{
								xmlWriter.WriteNode(xmlReader, defattr: false);
							}
						}
						using (XmlReader xmlReader2 = GetReaderForXmlFragment(cse.CallStack))
						{
							if (xmlReader2 != null)
							{
								xmlWriter.WriteNode(xmlReader2, defattr: false);
							}
						}
						xmlWriter.WriteEndElement();
						xmlWriter.WriteEndDocument();
					}
				});
				BucketParameters pBucketParameters = default(BucketParameters);
				CopyStringToBucketParameter(out pBucketParameters.eventTypeName, "ULSClientScriptException14");
				CopyStringToBucketParameter(out pBucketParameters.p1, parametersFromClientScriptException[0]);
				CopyStringToBucketParameter(out pBucketParameters.p2, parametersFromClientScriptException[1]);
				CopyStringToBucketParameter(out pBucketParameters.p3, parametersFromClientScriptException[2]);
				CopyStringToBucketParameter(out pBucketParameters.p4, parametersFromClientScriptException[3]);
				CopyStringToBucketParameter(out pBucketParameters.p5, parametersFromClientScriptException[4]);
				CopyStringToBucketParameter(out pBucketParameters.p6, parametersFromClientScriptException[5]);
				CopyStringToBucketParameter(out pBucketParameters.p7, parametersFromClientScriptException[6]);
				CopyStringToBucketParameter(out pBucketParameters.p8, parametersFromClientScriptException[7]);
				NativeMethods.Call_ULSSendWatsonBucket(ref pBucketParameters, tempFileName);
				s_LastClientScriptReport = DateTime.Now;
			}
			else
			{
				SendTraceTag(2020631410u, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "Skipping sending of the same bucket because of timeframe");
			}
			return parametersFromClientScriptException;
		}
		catch (Exception ex)
		{
			SendTraceTag(862352761u, ULSCat.msoulscat_ULS, ULSTraceLevel.Verbose, "Not reporting client exception due to a problem with the error report: {0}", ex);
		}
		finally
		{
			Monitor.Exit(s_clientScriptSyncRoot);
		}
		return null;
	}

	public static void ShipAssertTag(uint tagID, ULSCatBase categoryID, bool condition, string output, params object[] data)
	{
		AssertImpl(tagID, categoryID, condition, output, data);
	}

	public static void ShipAssertTag(uint tagID, ULSCatBase categoryID, bool condition)
	{
		AssertImpl(tagID, categoryID, condition, null, null);
	}

	[Conditional("DEBUG")]
	public static void AssertTag(uint tagID, ULSCatBase categoryID, bool condition, string output, params object[] data)
	{
		AssertImpl(tagID, categoryID, condition, output, data);
	}

	[Conditional("DEBUG")]
	public static void AssertTag(uint tagID, ULSCatBase categoryID, bool condition)
	{
		AssertImpl(tagID, categoryID, condition, null, null);
	}

	public static void PerfmonEvent(PCIDBase pcid)
	{
		try
		{
			if (EnsureInitialized(fTracing: false))
			{
				if (pcid == null)
				{
					SendTraceTag(963327033u, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Skipping PerfmonEvent because pcid is null");
				}
				else
				{
					NativeMethods.Call_DoPerfmon(pcid.Id, 1L, PerfmonAction.Increment);
				}
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309489u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static void PerfmonSet(PCIDBase pcid, long value)
	{
		try
		{
			if (EnsureInitialized(fTracing: false))
			{
				if (pcid == null)
				{
					SendTraceTag(963327073u, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Skipping PerfmonSet because pcid is null");
				}
				else
				{
					NativeMethods.Call_DoPerfmon(pcid.Id, value, PerfmonAction.Set);
				}
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309490u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static void PerfmonIncrement(PCIDBase pcid, long value)
	{
		try
		{
			if (EnsureInitialized(fTracing: false))
			{
				if (pcid == null)
				{
					SendTraceTag(963327074u, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Skipping PerfmonIncrement because pcid is null");
				}
				else
				{
					NativeMethods.Call_DoPerfmon(pcid.Id, value, PerfmonAction.Increment);
				}
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309491u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static int PerfmonInstanceGetMaxNameLength()
	{
		try
		{
			if (!EnsureInitialized(fTracing: false))
			{
				return 0;
			}
			return NativeMethods.Call_ULSPerfmonInstanceGetMaxNameLength() - 1;
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309494u, ULSCat.msoulscat_ULS, ex);
			return 0;
		}
	}

	public static int PerfmonInstanceCreate(POIDBase poid, string name)
	{
		try
		{
			if (!WaitForInitialization(30000))
			{
				return 0;
			}
			if (poid == null)
			{
				SendTraceTag(963327075u, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Skipping PerfmonInstanceCreate because poid is null");
				return 0;
			}
			int newInstance = 0;
			Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
			{
				newInstance = NativeMethods.Call_ULSPerfmonInstanceCreate(poid.Id, name);
			});
			return newInstance;
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309495u, ULSCat.msoulscat_ULS, ex);
			return 0;
		}
	}

	public static void PerfmonInstanceEvent(int instanceHandle, PCIDBase pcid)
	{
		try
		{
			if (EnsureInitialized(fTracing: false))
			{
				if (pcid == null)
				{
					SendTraceTag(963327076u, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Skipping PerfmonInstanceEvent because pcid is null");
				}
				else
				{
					NativeMethods.Call_DoPerfmonInstance(instanceHandle, pcid.Id, 1L, PerfmonAction.Increment);
				}
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309496u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static void PerfmonInstanceSet(int instanceHandle, PCIDBase pcid, long value)
	{
		try
		{
			if (EnsureInitialized(fTracing: false))
			{
				if (pcid == null)
				{
					SendTraceTag(963327077u, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Skipping PerfmonInstanceSet because pcid is null");
				}
				else
				{
					NativeMethods.Call_DoPerfmonInstance(instanceHandle, pcid.Id, value, PerfmonAction.Set);
				}
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309497u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static void PerfmonInstanceIncrement(int instanceHandle, PCIDBase pcid, long value)
	{
		try
		{
			if (EnsureInitialized(fTracing: false))
			{
				if (pcid == null)
				{
					SendTraceTag(963327078u, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Skipping PerfmonInstanceIncrement because pcid is null");
				}
				else
				{
					NativeMethods.Call_DoPerfmonInstance(instanceHandle, pcid.Id, value, PerfmonAction.Increment);
				}
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309498u, ULSCat.msoulscat_ULS, ex);
		}
	}

	public static void PerfmonInstanceClose(int instanceHandle)
	{
		try
		{
			if (EnsureInitialized(fTracing: false))
			{
				NativeMethods.Call_ULSPerfmonInstanceClose(instanceHandle);
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309682u, ULSCat.msoulscat_ULS, ex);
		}
	}

	internal static PerfmonQueryHandle PerfmonOpenQuery(PCIDBase pcid, int instanceHandle)
	{
		try
		{
			if (!EnsureInitialized(fTracing: false))
			{
				return null;
			}
			if (pcid == null)
			{
				SendTraceTag(963862832u, ULSCat.msoulscat_ULS, ULSTraceLevel.Unexpected, "Skipping PerfmonOpenQuery because pcid is null");
				return null;
			}
			return NativeMethods.Call_ULSPerfmonOpenQuery(pcid.Id, instanceHandle);
		}
		catch (Exception ex)
		{
			SendExceptionTag(963862833u, ULSCat.msoulscat_ULS, ex);
			return null;
		}
	}

	internal static void PerfmonCloseQuery(PerfmonQueryHandle hQueryHandle)
	{
		try
		{
			if (EnsureInitialized(fTracing: false))
			{
				hQueryHandle.Dispose();
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(963862834u, ULSCat.msoulscat_ULS, ex);
		}
	}

	internal static bool PerfmonGetLongValue(PerfmonQueryHandle hQueryHandle, out long value)
	{
		value = 0L;
		try
		{
			if (!EnsureInitialized(fTracing: false))
			{
				return false;
			}
			if (hQueryHandle == null || hQueryHandle.IsInvalid)
			{
				return false;
			}
			return NativeMethods.Call_ULSPerfmonGetLongLongValue(hQueryHandle, out value);
		}
		catch (Exception ex)
		{
			SendExceptionTag(963862835u, ULSCat.msoulscat_ULS, ex);
			return false;
		}
	}

	internal static bool PerfmonGetDoubleValue(PerfmonQueryHandle hQueryHandle, out double value)
	{
		value = 0.0;
		try
		{
			if (!EnsureInitialized(fTracing: false))
			{
				return false;
			}
			if (hQueryHandle == null || hQueryHandle.IsInvalid)
			{
				return false;
			}
			return NativeMethods.Call_ULSPerfmonGetDoubleValue(hQueryHandle, out value);
		}
		catch (Exception ex)
		{
			SendExceptionTag(963862836u, ULSCat.msoulscat_ULS, ex);
			return false;
		}
	}

	public unsafe static string DumpConfig()
	{
		if (!EnsureInitialized(fTracing: false))
		{
			return "";
		}
		try
		{
			if (rgEventEnabled == null || rgTraceEnabled == null)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("\t id:0 event:{0} trace:{1}\r\n", *rgEventEnabled, *rgTraceEnabled);
			int num = 1;
			while (rgEventEnabled[num] != 0 && rgTraceEnabled[num] != 0)
			{
				uint num2 = (ushort)((rgEventEnabled[num + 1] << 8) + rgEventEnabled[num]);
				ushort num3 = (ushort)((rgEventEnabled[num + 3] << 8) + rgEventEnabled[num + 2]);
				num += 4;
				for (ushort num4 = 0; num4 < num3; num4++)
				{
					uint num5 = (num2 << 12) + num4;
					stringBuilder.AppendFormat("\t id:0x{0:X} event:{1} trace:{2}\r\n", num5, rgEventEnabled[num], rgTraceEnabled[num]);
					num++;
				}
			}
			return stringBuilder.ToString();
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309683u, ULSCat.msoulscat_ULS, ex);
			return string.Empty;
		}
	}

	private static void EnsureManagedActivityId()
	{
		if (EnsureInitialized(fTracing: true))
		{
			Guid pguid = Guid.Empty;
			NativeMethods.Call_ULSCorrelationGetVisibleID(ref pguid);
			Trace.CorrelationManager.ActivityId = pguid;
		}
	}

	private static void AssertImpl(uint tagID, ULSCatBase categoryID, bool condition, string output, params object[] data)
	{
		if (condition)
		{
			return;
		}
		try
		{
			s_threadInAssert++;
			if (s_threadInAssert > 2)
			{
				return;
			}
			InitializeCriticalTraceMonitor();
			if (!EnsureInitialized(fTracing: true))
			{
				return;
			}
			StackTrace stackTrace = new StackTrace(2);
			string text = " StackTrace:" + stackTrace.ToString();
			string formatted = GetFormattedString(output, data);
			formatted += text;
			if (categoryID == null)
			{
				categoryID = ULSCat.msoulscat_Unknown;
			}
			NativeMethods.Call_ULSSendFormattedTrace(tagID, categoryID.Id, (ULSTraceLevel)6, formatted, forceTrace: false);
			byte b = 0;
			b = NativeMethods.Call_ULSCheckWIL(tagID);
			string fileName = null;
			if (b != 0)
			{
				fileName = TextMiniDump(null, tagID);
			}
			Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
			{
				NativeMethods.Call_ULSReportWatsonAssert(tagID, categoryID.Id, formatted, fileName);
				if (!string.IsNullOrEmpty(fileName) && File.Exists(fileName))
				{
					File.Delete(fileName);
				}
			});
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309684u, ULSCat.msoulscat_ULS, ex);
		}
		finally
		{
			s_threadInAssert--;
		}
	}

	private static void FreeHandles(GCHandle[] handles)
	{
		try
		{
			if (handles == null)
			{
				return;
			}
			for (int i = 0; i < handles.Length; i++)
			{
				if (handles[i].IsAllocated)
				{
					handles[i].Free();
				}
			}
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309685u, ULSCat.msoulscat_ULS, ex);
		}
	}

	private static string GetFormattedString(string formatString, object[] data)
	{
		string empty = string.Empty;
		if (string.IsNullOrEmpty(formatString))
		{
			empty = string.Empty;
		}
		else if (data == null || data.Length == 0)
		{
			empty = formatString;
		}
		else
		{
			try
			{
				empty = string.Format(CultureInfo.InvariantCulture, formatString, data);
			}
			catch (FormatException)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (object obj in data)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0} ", new object[1] { obj.ToString() });
				}
				formatString = string.Format(CultureInfo.InvariantCulture, "{0}.  Available parameters: {1}.", new object[2]
				{
					formatString,
					stringBuilder.ToString()
				});
				empty = formatString;
			}
			catch (ArgumentNullException)
			{
				for (int j = 0; j < data.Length; j++)
				{
					if (data[j] == null)
					{
						data[j] = string.Empty;
					}
				}
				empty = string.Format(CultureInfo.InvariantCulture, formatString, data);
			}
		}
		empty = empty.Replace('\0', ' ');
		if (empty.Length > 95999)
		{
			empty = empty.Substring(0, 95999);
		}
		return empty;
	}

	[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.PathDiscovery)]
	private static void GetParamData(bool fAllowBinaryTypes, object[] paramData, out byte[] result, out GCHandle[] handles, string additionalData)
	{
		result = null;
		handles = null;
		try
		{
			if (paramData == null)
			{
				if (additionalData == null)
				{
					result = new byte[IntPtr.Size];
					for (int i = 0; i < result.Length; i++)
					{
						result[i] = 0;
					}
					handles = new GCHandle[0];
					return;
				}
				paramData = new object[0];
			}
			MemoryStream memoryStream = new MemoryStream((paramData.Length + 1) * 8);
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			handles = new GCHandle[paramData.Length + 1];
			bool flag = IntPtr.Size == 4;
			for (int j = 0; j < paramData.Length; j++)
			{
				object obj = paramData[j];
				if (obj == null)
				{
					if (flag)
					{
						binaryWriter.Write(IntPtr.Zero.ToInt32());
					}
					else
					{
						binaryWriter.Write(IntPtr.Zero.ToInt64());
					}
					continue;
				}
				switch ((obj is Enum) ? TypeCode.String : Type.GetTypeCode(obj.GetType()))
				{
				case TypeCode.DBNull:
					if (flag)
					{
						int value3 = 0;
						binaryWriter.Write(value3);
					}
					else
					{
						long value4 = 0L;
						binaryWriter.Write(value4);
					}
					continue;
				case TypeCode.Empty:
				case TypeCode.Boolean:
				case TypeCode.Char:
				case TypeCode.SByte:
				case TypeCode.Byte:
				case TypeCode.Int16:
				case TypeCode.UInt16:
				case TypeCode.Int32:
					if (flag)
					{
						int value = Convert.ToInt32(obj, NumberFormatInfo.InvariantInfo);
						binaryWriter.Write(value);
					}
					else
					{
						long value2 = Convert.ToInt64(obj, NumberFormatInfo.InvariantInfo);
						binaryWriter.Write(value2);
					}
					continue;
				case TypeCode.UInt32:
					if (flag)
					{
						uint value6 = Convert.ToUInt32(obj, NumberFormatInfo.InvariantInfo);
						binaryWriter.Write(value6);
					}
					else
					{
						ulong value7 = Convert.ToUInt64(obj, NumberFormatInfo.InvariantInfo);
						binaryWriter.Write(value7);
					}
					continue;
				case TypeCode.Single:
				case TypeCode.Double:
				case TypeCode.Decimal:
				{
					double value8 = Convert.ToDouble(obj, NumberFormatInfo.InvariantInfo);
					binaryWriter.Write(value8);
					continue;
				}
				case TypeCode.Int64:
				{
					long value9 = Convert.ToInt64(obj, NumberFormatInfo.InvariantInfo);
					binaryWriter.Write(value9);
					continue;
				}
				case TypeCode.UInt64:
				{
					ulong value5 = Convert.ToUInt64(obj, NumberFormatInfo.InvariantInfo);
					binaryWriter.Write(value5);
					continue;
				}
				}
				if (fAllowBinaryTypes)
				{
					if (!(obj is Guid))
					{
						if (obj is DateTime)
						{
							DateTime dateTime = DateTime.SpecifyKind((DateTime)obj, DateTimeKind.Unspecified);
							if (dateTime < FILETIMEMIN)
							{
								SendTraceTag(1664692594u, ULSCat.msoulscat_ULS, ULSTraceLevel.High, "Input date time is out of range. Using the lowest possible value {0} instead.", FILETIMEMIN.ToString());
								dateTime = FILETIMEMIN;
							}
							binaryWriter.Write(dateTime.ToFileTimeUtc());
							continue;
						}
						obj = obj.ToString();
					}
				}
				else
				{
					obj = obj.ToString();
				}
				GCHandle gCHandle = GCHandle.Alloc(obj, GCHandleType.Pinned);
				IntPtr intPtr = gCHandle.AddrOfPinnedObject();
				handles[j] = gCHandle;
				if (flag)
				{
					binaryWriter.Write(intPtr.ToInt32());
				}
				else
				{
					binaryWriter.Write(intPtr.ToInt64());
				}
			}
			if (additionalData != null)
			{
				GCHandle gCHandle2 = GCHandle.Alloc(additionalData, GCHandleType.Pinned);
				IntPtr intPtr2 = gCHandle2.AddrOfPinnedObject();
				handles[paramData.Length] = gCHandle2;
				if (flag)
				{
					binaryWriter.Write(intPtr2.ToInt32());
				}
				else
				{
					binaryWriter.Write(intPtr2.ToInt64());
				}
			}
			result = memoryStream.GetBuffer();
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309687u, ULSCat.msoulscat_ULS, ex);
		}
	}

	private static ULSTraceLevel EventSeverityToTraceSeverity(ULSEventSeverity severity)
	{
		switch (severity)
		{
		case ULSEventSeverity.Critical:
		case ULSEventSeverity.Error:
			return (ULSTraceLevel)1;
		case ULSEventSeverity.Warning:
			return (ULSTraceLevel)8;
		case ULSEventSeverity.Informational:
			return (ULSTraceLevel)18;
		case ULSEventSeverity.Verbose:
			return ULSTraceLevel.Verbose;
		default:
			return (ULSTraceLevel)18;
		}
	}

	private static string GetTempFileName()
	{
		string tempPath = Path.GetTempPath();
		int id = Process.GetCurrentProcess().Id;
		int managedThreadId = Thread.CurrentThread.ManagedThreadId;
		for (uint num = 0u; num < 32; num++)
		{
			uint num2 = (uint)(int)DateTime.Now.Ticks + num;
			string path = string.Format(CultureInfo.InvariantCulture, "callstack-{0}-{1}-{2}.txt", new object[3]
			{
				num2.ToString("x", CultureInfo.InvariantCulture),
				id.ToString("x", CultureInfo.InvariantCulture),
				managedThreadId.ToString("x", CultureInfo.InvariantCulture)
			});
			path = Path.Combine(tempPath, path);
			if (!File.Exists(path))
			{
				return path;
			}
		}
		return null;
	}

	private static string TextMiniDump(Exception e, uint tagId)
	{
		string fileName = null;
		try
		{
			Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
			{
				fileName = GetTempFileName();
				if (fileName != null)
				{
					XmlWriterSettings settings = new XmlWriterSettings
					{
						Indent = true
					};
					using XmlWriter xmlWriter = XmlWriter.Create(fileName, settings);
					StackTrace stackTrace = new StackTrace();
					xmlWriter.WriteStartElement("exception");
					xmlWriter.WriteAttributeString("source", "managed");
					xmlWriter.WriteAttributeString("version", "1.0");
					xmlWriter.WriteElementString("tag", EventIdToString(tagId));
					if (e != null)
					{
						xmlWriter.WriteElementString("message", e.Message);
						xmlWriter.WriteElementString("source", e.Source);
						xmlWriter.WriteElementString("tostring", e.ToString());
						if (e.HelpLink != null)
						{
							xmlWriter.WriteElementString("helplink", e.HelpLink);
						}
						if (e.InnerException != null)
						{
							xmlWriter.WriteElementString("innerexception", e.InnerException.ToString());
						}
						xmlWriter.WriteElementString("stacktrace", e.StackTrace);
						if (e.TargetSite != null)
						{
							xmlWriter.WriteElementString("targetsite", e.TargetSite.ToString());
						}
					}
					xmlWriter.WriteStartElement("stack");
					for (int i = 0; i < stackTrace.FrameCount; i++)
					{
						StackFrame frame = stackTrace.GetFrame(i);
						xmlWriter.WriteStartElement("function");
						xmlWriter.WriteAttributeString("depth", i.ToString());
						xmlWriter.WriteAttributeString("signature", frame.GetMethod().ToString());
						if (!string.IsNullOrEmpty(frame.GetFileName()))
						{
							xmlWriter.WriteAttributeString("file", frame.GetFileName());
						}
						if (frame.GetFileLineNumber() > 0)
						{
							xmlWriter.WriteAttributeString("line", frame.GetFileLineNumber().ToString());
						}
						if (frame.GetFileColumnNumber() > 0)
						{
							xmlWriter.WriteAttributeString("column", frame.GetFileColumnNumber().ToString());
						}
						if (frame.GetILOffset() > 0)
						{
							xmlWriter.WriteAttributeString("offset", frame.GetILOffset().ToString());
						}
						xmlWriter.WriteEndElement();
					}
					xmlWriter.WriteEndElement();
					xmlWriter.WriteEndElement();
					xmlWriter.Close();
				}
			});
		}
		catch (DirectoryNotFoundException ex)
		{
			SendTraceTag(3445636u, ULSCat.msoulscat_ULS, ULSTraceLevel.Monitorable, "TextMiniDump threw exception: {0}", ex);
		}
		catch (Exception ex2)
		{
			SendExceptionTag(930309688u, ULSCat.msoulscat_ULS, ex2);
		}
		return fileName;
	}

	private static void ReportWatsonException(uint tagID, ULSCatBase categoryID, string fileName, string formattedString, Exception ex)
	{
		Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
		{
			GCHandle[] handles = null;
			try
			{
				if (ex is HttpUnhandledException && ex.InnerException != null)
				{
					ex = ex.InnerException;
				}
				PopulateBucketParameters(tagID, ex, out var bucketParams);
				if (categoryID == null)
				{
					categoryID = ULSCat.msoulscat_Unknown;
				}
				string text = string.Empty;
				if (ex != null)
				{
					text = ex.ToString();
				}
				if (ex is SqlException)
				{
					SqlException ex2 = ex as SqlException;
					StringBuilder stringBuilder = new StringBuilder(text);
					if (!string.IsNullOrEmpty(ex2.Source))
					{
						stringBuilder.Append(" Source: " + ex2.Source);
					}
					if (!string.IsNullOrEmpty(ex2.Server))
					{
						stringBuilder.Append(" Server: " + ex2.Server);
					}
					if (!string.IsNullOrEmpty(ex2.Procedure))
					{
						stringBuilder.Append(" Procedure: " + ex2.Procedure);
					}
					if (ex2.LineNumber != 0)
					{
						stringBuilder.Append(" LineNumber: " + ex2.LineNumber);
					}
					text = stringBuilder.ToString();
				}
				GetParamData(fAllowBinaryTypes: false, null, out var result, out handles, formattedString + " " + text);
				NativeMethods.Call_ULSSendExceptionVTag(tagID, categoryID.Id, Marshal.GetExceptionPointers(), ref bucketParams, fileName, "%s", result);
			}
			finally
			{
				FreeHandles(handles);
			}
		});
	}

	private static bool CheckWatsonSuppression(uint tagID, ULSCatBase categoryID, Exception ex)
	{
		bool flag = false;
		flag = ShouldSuppressWatsonReporting(tagID, categoryID, ex);
		if (flag)
		{
			SendTraceTag(tagID, categoryID, (ULSTraceLevel)4, "(Watson Reporting Cancelled) {0}", ex.ToString());
		}
		return flag;
	}

	internal static string EventIdToString(uint tagId)
	{
		try
		{
			if (tagId <= 65535)
			{
				return tagId.ToString("0000", CultureInfo.InvariantCulture);
			}
			return TaggingUtilities.GetTagFromiTag(tagId);
		}
		catch (Exception ex)
		{
			SendExceptionTag(930309689u, ULSCat.msoulscat_ULS, ex);
			return tagId.ToString(CultureInfo.InvariantCulture);
		}
	}

	private static bool ShouldSuppressWatsonReporting(uint tagID, ULSCatBase categoryID, Exception ex)
	{
		if (ex is ThreadAbortException)
		{
			return true;
		}
		return false;
	}

	private static void CollectSqmSession()
	{
	}
}
