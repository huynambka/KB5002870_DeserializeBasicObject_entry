using System;

namespace AngleSharp.Css.Values;

public sealed class StepsTimingFunction : ITimingFunction
{
	private readonly int _intervals;

	private readonly bool _start;

	public int Intervals => _intervals;

	public bool IsStart => _start;

	public StepsTimingFunction(int intervals, bool start = false)
	{
		_intervals = Math.Max(1, intervals);
		_start = start;
	}
}
