using System;
using System.Collections.Generic;
using System.Threading;

namespace Microsoft.AnalysisServices.Common.Diagnostics;

internal static class POWER_PIVOT_TRACE
{
	internal enum TraceComponents
	{
		BackEnd,
		FrontEnd
	}

	private static PowerPivotComponentTrace m_BackEndTrace;

	private static PowerPivotComponentTrace m_FrontEndTrace;

	public static PowerPivotComponentTrace BackEnd => GetTrace(ref m_BackEndTrace, TraceComponents.BackEnd);

	public static PowerPivotComponentTrace FrontEnd => GetTrace(ref m_FrontEndTrace, TraceComponents.FrontEnd);

	internal static Dictionary<TraceComponents, Guid> TraceComponentsGuid { get; private set; }

	static POWER_PIVOT_TRACE()
	{
		TraceComponentsGuid = new Dictionary<TraceComponents, Guid>
		{
			{
				TraceComponents.BackEnd,
				new Guid("2b2b41a7-d79c-4e4d-a942-af253b96a92e")
			},
			{
				TraceComponents.FrontEnd,
				new Guid("260f606c-26ab-4f97-85c6-426e96b9749f")
			}
		};
	}

	private static PowerPivotComponentTrace GetTrace(ref PowerPivotComponentTrace cachedComponentTraceObject, TraceComponents component)
	{
		PowerPivotComponentTrace powerPivotComponentTrace = cachedComponentTraceObject;
		if (powerPivotComponentTrace == null)
		{
			powerPivotComponentTrace = new PowerPivotComponentTrace(component);
			Interlocked.CompareExchange(ref cachedComponentTraceObject, powerPivotComponentTrace, null);
		}
		return cachedComponentTraceObject;
	}
}
