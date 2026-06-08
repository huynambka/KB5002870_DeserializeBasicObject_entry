using System.Collections.Generic;

namespace Microsoft.Office.Web.Common;

internal class StringListMetric : Metric
{
	private List<string> _stringList;

	private bool _storeDuplicateValues;

	public StringListMetric(MetricId name, bool storeDuplicateValues = true)
		: base(name)
	{
		_stringList = new List<string>();
		_storeDuplicateValues = storeDuplicateValues;
	}

	public override void AddStringToList(string valueToAdd)
	{
		if (_storeDuplicateValues || !_stringList.Contains(valueToAdd))
		{
			_stringList.Add(valueToAdd);
		}
	}

	public override string SummaryForLogging()
	{
		return string.Format("[{0}: {1}] ", base.Id, string.Join(",", _stringList));
	}
}
