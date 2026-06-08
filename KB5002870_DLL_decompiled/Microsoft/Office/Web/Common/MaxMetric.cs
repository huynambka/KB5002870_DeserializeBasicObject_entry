namespace Microsoft.Office.Web.Common;

public class MaxMetric : Metric
{
	private uint _max;

	public MaxMetric(MetricId name)
		: base(name)
	{
	}

	public override void AddToMax(uint valueToAdd)
	{
		if (_max < valueToAdd)
		{
			_max = valueToAdd;
		}
	}

	public override string SummaryForLogging()
	{
		return $"[{base.Id}: {_max}]";
	}
}
