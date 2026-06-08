using System;
using System.Diagnostics;

namespace Microsoft.Office.Web.Common;

internal struct PerfCounterLogEntry
{
	private readonly string _measure;

	private readonly string _measurementName;

	private readonly PerformanceCounter _perfCounter;

	private readonly float _ceiling;

	private readonly Action<string, float> _recreateAction;

	internal string Measure => _measure;

	internal string MeasurementName => _measurementName;

	internal PerformanceCounter PerfCounter => _perfCounter;

	internal float Ceiling => _ceiling;

	internal Action<string, float> RecreateAction => _recreateAction;

	public PerfCounterLogEntry(string measure, string measurementName, PerformanceCounter perfCounter, float ceiling, Action<string, float> recreateAction)
	{
		_measure = measure;
		_measurementName = measurementName;
		_perfCounter = perfCounter;
		_ceiling = ceiling;
		_recreateAction = recreateAction;
	}
}
