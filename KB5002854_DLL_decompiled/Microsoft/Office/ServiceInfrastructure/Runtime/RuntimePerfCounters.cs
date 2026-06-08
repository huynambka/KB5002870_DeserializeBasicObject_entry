using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using Microsoft.Office.ServiceInfrastructure.Definitions;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime;

[Export(typeof(IOsiPerfCountersDefinition))]
[GeneratedCode("otools/inc/osi/OsiPerfCounters.xslt", "16.0.0.0")]
public class RuntimePerfCounters : IOsiPerfCountersDefinition
{
	public static PerfCounterId OsiWatchdogResultReportTime;

	public static PerfCounterId OsiWatchdogResultReportTimeBase;

	public static PerfCounterId WfeHealthCriticalError;

	private static PerfCounterMetadata OsiWatchdogResultReportTimeMetadata;

	private static PerfCounterMetadata OsiWatchdogResultReportTimeMetadataBase;

	private static PerfCounterMetadata WfeHealthCriticalErrorMetadata;

	private static readonly List<OsiPerfCounterCategory> Categories;

	public IEnumerable<OsiPerfCounterCategory> DefinedPerfCounterCategories => Categories;

	public static bool TryGetPerfCounterByName(string name, out OsiPerfCounter pcid)
	{
		pcid = Categories.SelectMany((OsiPerfCounterCategory x) => x.Counters).FirstOrDefault((OsiPerfCounter x) => x.Symbol == name);
		return pcid != null;
	}

	private static void BuildCounterSet_OsiRuntime()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		OsiWatchdogResultReportTime = new PerfCounterId("OsiWatchdogResultReportTime");
		OsiWatchdogResultReportTimeBase = new PerfCounterId("OsiWatchdogResultReportTimeBase");
		WfeHealthCriticalError = new PerfCounterId("WfeHealthCriticalError");
	}

	private static void BuildCounterMetadataSet_OsiRuntime()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		OsiWatchdogResultReportTimeMetadata = new PerfCounterMetadata("OsiWatchdogResultReportTime", (PerfCounterType)2, "Services Infrastructure - Runtime", "OsiRuntime");
		OsiWatchdogResultReportTimeMetadataBase = new PerfCounterMetadata("OsiWatchdogResultReportTimeBase", (PerfCounterType)4, "Services Infrastructure - Runtime", "OsiRuntime");
		WfeHealthCriticalErrorMetadata = new PerfCounterMetadata("WfeHealthCriticalError", (PerfCounterType)0, "Services Infrastructure - Runtime", "OsiRuntime");
	}

	private static OsiPerfCounterCategory BuildOsiPerfCounterCategory_OsiRuntime()
	{
		OsiPerfCounterCategory osiPerfCounterCategory = new OsiPerfCounterCategory();
		osiPerfCounterCategory.Symbol = "OsiRuntime";
		osiPerfCounterCategory.FriendlyName = "Services Infrastructure - Runtime";
		osiPerfCounterCategory.FriendlyDescription = "The set of performance counters written to by the Services Infrastructure Runtime.";
		osiPerfCounterCategory.Counters = new OsiPerfCounter[3]
		{
			new OsiPerfCounter
			{
				Id = OsiWatchdogResultReportTime,
				Symbol = "OsiWatchdogResultReportTime",
				Kind = (PerfCounterType)2,
				FriendlyName = "Average Time to Report Watchdog Results",
				FriendlyDescription = "The average time taken (in seconds) to report watchdog results"
			},
			new OsiPerfCounter
			{
				Id = OsiWatchdogResultReportTimeBase,
				Symbol = "OsiWatchdogResultReportTimeBase",
				Kind = (PerfCounterType)4,
				FriendlyName = "Average Time to Report Watchdog ResultsBase",
				FriendlyDescription = "The average time taken (in seconds) to report watchdog resultsBase"
			},
			new OsiPerfCounter
			{
				Id = WfeHealthCriticalError,
				Symbol = "WfeHealthCriticalError",
				Kind = (PerfCounterType)0,
				FriendlyName = "Wfe health critical error count",
				FriendlyDescription = "Wfe health critical failure count"
			}
		};
		return osiPerfCounterCategory;
	}

	static RuntimePerfCounters()
	{
		BuildCounterSet_OsiRuntime();
		BuildCounterMetadataSet_OsiRuntime();
		Categories = new List<OsiPerfCounterCategory> { BuildOsiPerfCounterCategory_OsiRuntime() };
	}
}
