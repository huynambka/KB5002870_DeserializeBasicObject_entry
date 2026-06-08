namespace Microsoft.Office.Web.Common;

public class BoolMetric : Metric
{
	private bool _value;

	public BoolMetric(MetricId name)
		: base(name)
	{
	}

	public override void SetValue(bool value)
	{
		_value = value;
	}

	public bool GetValue()
	{
		return _value;
	}

	public override string SummaryForLogging()
	{
		return $"[{base.Id}: {_value}] ";
	}
}
