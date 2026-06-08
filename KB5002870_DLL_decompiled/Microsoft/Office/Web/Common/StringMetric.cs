namespace Microsoft.Office.Web.Common;

public class StringMetric : Metric
{
	private readonly int _maxLength;

	private string _value;

	public StringMetric(MetricId name, int maxLength = 100)
		: base(name)
	{
		_maxLength = maxLength;
	}

	public override void SetValue(string value)
	{
		if (value != null && value.Length > _maxLength)
		{
			Log.TraceTag(3732820u, (LogCategory)385, Log.Level.Warning, "[MetricId: {0}] received a value that was too long [length: {1}] trimming to [maxValue: {2}] characters.", base.Id, value.Length, _maxLength);
			value = value.Substring(0, _maxLength);
		}
		_value = value;
	}

	public string GetValue()
	{
		return _value;
	}

	public override string SummaryForLogging()
	{
		return $"[{base.Id}: {_value}] ";
	}
}
