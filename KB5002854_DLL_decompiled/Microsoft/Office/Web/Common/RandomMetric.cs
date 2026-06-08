using System;

namespace Microsoft.Office.Web.Common;

public class RandomMetric : Metric
{
	private uint _randomValueToBeLogged;

	private Random _random;

	private int _probability;

	private const int RandMax = 100;

	public RandomMetric(MetricId name, int probability = 1)
		: base(name)
	{
		_probability = probability;
		_random = new Random();
	}

	public override void AddToRandom(uint valueToAdd)
	{
		if (_random.Next(101) <= _probability)
		{
			_randomValueToBeLogged = valueToAdd;
		}
	}

	public override string SummaryForLogging()
	{
		return $"[{base.Id}: {_randomValueToBeLogged}]";
	}
}
