using System.Diagnostics;
using System.Globalization;

namespace Microsoft.AnalysisServices.Common.Diagnostics;

internal class PowerPivotComponentTrace : IPowerPivotComponentTrace
{
	private readonly TraceProvider m_TraceProvider;

	public POWER_PIVOT_TRACE.TraceComponents Component { get; private set; }

	public PowerPivotComponentTrace(POWER_PIVOT_TRACE.TraceComponents component)
	{
		Component = component;
		m_TraceProvider = new TraceProvider(POWER_PIVOT_TRACE.TraceComponentsGuid[component], mUseSequenceNumbers: true);
	}

	public override void Trace(TraceLevel traceLevel, string format, params object[] arg)
	{
		if (IsTraceLevelEnabled(traceLevel))
		{
			m_TraceProvider.TraceMessage(traceLevel.ToString(), Component.ToString(), string.Format(CultureInfo.InvariantCulture, format, arg));
		}
	}

	public override bool IsTraceLevelEnabled(TraceLevel traceLevel)
	{
		return m_TraceProvider.IsTraceLevelEnabled(traceLevel);
	}

	public TraceLevel GetTraceLevel()
	{
		if (!m_TraceProvider.Enabled)
		{
			return TraceLevel.Off;
		}
		if (IsTraceLevelEnabled(TraceLevel.Verbose))
		{
			return TraceLevel.Verbose;
		}
		if (IsTraceLevelEnabled(TraceLevel.Info))
		{
			return TraceLevel.Info;
		}
		if (IsTraceLevelEnabled(TraceLevel.Warning))
		{
			return TraceLevel.Warning;
		}
		if (IsTraceLevelEnabled(TraceLevel.Error))
		{
			return TraceLevel.Error;
		}
		return TraceLevel.Off;
	}
}
