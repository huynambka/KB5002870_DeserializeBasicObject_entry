using System.Collections.Generic;

namespace Microsoft.Office.Web.Common;

public class ListMetric : Metric
{
	private List<List<uint>> _valuesStreams;

	private uint _streamWidth;

	public ListMetric(MetricId name, uint streamWidth)
		: base(name)
	{
		_valuesStreams = new List<List<uint>>();
		_streamWidth = streamWidth;
	}

	public override void AddToLists(params uint[] valuesToAdd)
	{
		if (valuesToAdd.Length != _streamWidth)
		{
			Log.ShipAssertTag(2925717u, (LogCategory)385, false, "Metric: The {0} metric has a stream width of {1}, but we are trying to set {2} values.  Choosing to not record the following values: {3}", base.Id, _streamWidth, valuesToAdd.Length, string.Join(", ", valuesToAdd));
		}
		else
		{
			List<uint> item = new List<uint>(valuesToAdd);
			_valuesStreams.Add(item);
		}
	}

	public override string SummaryForLogging()
	{
		List<string> list = new List<string>();
		foreach (List<uint> valuesStream in _valuesStreams)
		{
			list.Add(string.Format("({0})", string.Join(",", valuesStream)));
		}
		return string.Format("[{0}: {1}] ", base.Id, string.Join(",", list));
	}
}
