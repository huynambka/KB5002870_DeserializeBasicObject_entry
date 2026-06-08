using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using Microsoft.Win32;

namespace Microsoft.AnalysisServices.Common;

public static class PerformanceTrace
{
	public enum Events
	{
		CalcColAddEmpty = 1,
		CalcColChangeForm = 2,
		ColChangeType = 3,
		ColChangeDescContMenu = 4,
		ColChangeDescProp = 5,
		ColChangePrimKey = 6,
		ColDelete = 7,
		ColRenameDiag = 8,
		ColRenameProp = 9,
		ColRenameTableGrid = 10,
		EtwEvent = 11,
		ExcelModelUpdate = 12,
		HierarchyCreate = 13,
		KPICreate = 14,
		LoadOLEDBConnExcel = 15,
		MeasChangeFormatProp = 16,
		MeasChangeDescProp = 17,
		MeasCreate = 18,
		MeasEdit = 19,
		MeasRenameDiag = 20,
		MeasRenameProp = 21,
		ModelSaveVS = 22,
		ModelOpenVS = 23,
		ModelSaveExcel = 24,
		ObjDeleteDiag = 25,
		PartitCommit = 26,
		PartitPreview = 27,
		RelatCreate = 28,
		RelatEdit = 29,
		RelatDelete = 30,
		RolesCommit = 31,
		TablChangeDescProp = 32,
		TablDeleteSandbox = 33,
		TablImport = 34,
		TablPaste = 35,
		TablRefresh = 36,
		TablRefreshAll = 37,
		TablRenameDiag = 38,
		TablRenameProp = 39,
		UpdateHostClassificationsClient = 43,
		ViewSwitchTableGrid = 40,
		ViewSwitchDiag = 41,
		WindAddinOpenExcel = 42,
		CreatingCalculatedTable = 43,
		UpdatingCalculatedTable = 44
	}

	public class TraceEventListner
	{
		public Action<string> OnTraceBegin;

		public Action<string> OnTraceEnd;
	}

	private const string PerformaceTracePathRegKey = "PerformanceTracePath";

	private const string Begin = "begin";

	private const string End = "end";

	private const string TraceMessagePattern = "{0},{1},{2},{3}";

	private static object initializeLock = new object();

	private static bool initialized = false;

	private static bool tracingEnabled = false;

	private static TraceListener traceListener = null;

	private static TraceEventListner _traveEventListener = null;

	internal static string RegistryKeyRoot { get; set; }

	public static TraceEventListner traveEventListener
	{
		get
		{
			return _traveEventListener;
		}
		set
		{
			_traveEventListener = value;
		}
	}

	public static void Initialize(string registryKeyRoot)
	{
		RegistryKeyRoot = registryKeyRoot;
		Initialize();
	}

	public static void Initialize()
	{
		lock (initializeLock)
		{
			if (initialized)
			{
				return;
			}
			RegistryKey registryKey = null;
			try
			{
				registryKey = Registry.CurrentUser.OpenSubKey(RegistryKeyRoot);
				if (registryKey != null)
				{
					string text = Convert.ToString(registryKey.GetValue("PerformanceTracePath"), CultureInfo.InvariantCulture);
					tracingEnabled = !string.IsNullOrEmpty(text) && Directory.Exists(text);
					if (tracingEnabled)
					{
						string fileName = Path.Combine(text, string.Format(CultureInfo.InvariantCulture, "asclient-trace-{0}.txt", DateTime.Now.Ticks));
						traceListener = new TextWriterTraceListener(fileName);
					}
				}
			}
			catch (Exception)
			{
				tracingEnabled = false;
			}
			finally
			{
				registryKey?.Close();
				initialized = true;
			}
		}
	}

	private static void TraceWrite(string state, Events performanceEvent, string details, long? ticks)
	{
		if (!tracingEnabled || traceListener == null)
		{
			return;
		}
		try
		{
			long num = ticks ?? DateTime.Now.Ticks;
			lock (traceListener)
			{
				traceListener.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0},{1},{2},{3}", state, performanceEvent, num, details));
				traceListener.Flush();
			}
		}
		catch
		{
		}
	}

	private static void TraceWrite(string state, Events performanceEvent)
	{
		TraceWrite(state, performanceEvent, string.Empty, null);
	}

	public static void TraceBegin(Events performanceEvent, string details, long? ticks)
	{
		TraceWrite("begin", performanceEvent, details, ticks);
	}

	public static void TraceBegin(Events performanceEvent)
	{
		TraceBegin(performanceEvent, string.Empty, null);
		if (traveEventListener != null)
		{
			traveEventListener.OnTraceBegin(performanceEvent.ToString());
		}
	}

	public static void TraceEnd(Events performanceEvent, string details, long? ticks)
	{
		if (traveEventListener != null)
		{
			traveEventListener.OnTraceEnd(performanceEvent.ToString());
		}
		TraceWrite("end", performanceEvent, details, ticks);
	}

	public static void TraceEnd(Events performanceEvent)
	{
		TraceEnd(performanceEvent, string.Empty, null);
	}
}
