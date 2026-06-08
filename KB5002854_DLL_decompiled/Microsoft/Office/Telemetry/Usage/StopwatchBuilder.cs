using System;

namespace Microsoft.Office.Telemetry.Usage;

public sealed class StopwatchBuilder : IStopwatchBuilder
{
	private class DefaultStopwatchBuilder : IStopwatchBuilder
	{
		public IStopwatch MakeStopwatch(TelemetryOperation operation, string target)
		{
			return new Stopwatch(operation, target);
		}

		public IStopwatch MakeAndStartStopwatch(TelemetryOperation operation, string target)
		{
			IStopwatch stopwatch = MakeStopwatch(operation, target);
			stopwatch.Start();
			return stopwatch;
		}

		public void BindStopwatchBuilderFactory(Func<IStopwatchBuilder> factory)
		{
		}
	}

	private IStopwatchBuilder _factory = new DefaultStopwatchBuilder();

	public IStopwatch MakeStopwatch(TelemetryOperation operation, string target)
	{
		return _factory.MakeStopwatch(operation, target);
	}

	public IStopwatch MakeAndStartStopwatch(TelemetryOperation operation, string target)
	{
		return _factory.MakeAndStartStopwatch(operation, target);
	}

	public void BindStopwatchBuilderFactory(Func<IStopwatchBuilder> factory)
	{
		_factory = factory();
	}
}
