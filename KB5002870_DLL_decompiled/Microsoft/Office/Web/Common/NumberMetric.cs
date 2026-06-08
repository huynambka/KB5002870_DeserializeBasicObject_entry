namespace Microsoft.Office.Web.Common;

public class NumberMetric : Metric
{
	public uint _value;

	public NumberMetric(MetricId name)
		: base(name)
	{
	}

	public static NumberMetric operator ++(NumberMetric numberMetric)
	{
		checked
		{
			numberMetric._value++;
			return numberMetric;
		}
	}

	public override void SetValue(uint value)
	{
		_value = value;
	}

	public uint GetValue()
	{
		return _value;
	}

	public override string SummaryForLogging()
	{
		return $"[{base.Id}: {_value}] ";
	}
}
