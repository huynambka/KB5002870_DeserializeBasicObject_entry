using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal abstract class TimephasedWork : IEnumerable<ITimephasedIntervalData>, IEnumerable
{
	private IEnumerable<ITimephasedIntervalData> _timephasedData;

	protected TimephasedWork(IEnumerable<ITimephasedIntervalData> intervalData)
	{
		_timephasedData = intervalData;
	}

	public IEnumerator<ITimephasedIntervalData> GetEnumerator()
	{
		return _timephasedData.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
