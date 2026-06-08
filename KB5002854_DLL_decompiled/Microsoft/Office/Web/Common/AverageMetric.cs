using System;

namespace Microsoft.Office.Web.Common;

public class AverageMetric : Metric
{
	private uint _total;

	private uint _count;

	private double Average => (double)_total / (double)_count;

	public AverageMetric(MetricId name)
		: base(name)
	{
	}

	public override void AddToAverage(uint valueToAdd)
	{
		checked
		{
			_total += valueToAdd;
			_count++;
		}
	}

	public override string SummaryForLogging()
	{
		return $"[{base.Id}: {Math.Round(Average, 3)}] ";
	}
}
