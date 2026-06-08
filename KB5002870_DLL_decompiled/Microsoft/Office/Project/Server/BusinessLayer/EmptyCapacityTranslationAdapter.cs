using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class EmptyCapacityTranslationAdapter : IResourceCapacity, IEnumerable<ITimephasedIntervalData>, IEnumerable
{
	private IEnumerable<ITimephasedIntervalData> wrapped;

	private string _resourceName;

	private Guid _resourceUid;

	public Guid ResourceUid => _resourceUid;

	public string ResourceName => _resourceName;

	internal EmptyCapacityTranslationAdapter(IEnumerable<DateTime> intervals, Guid resourceUid, string resourceName)
	{
		wrapped = intervals.Select((DateTime i) => new EmptyValueTimephasedData(i)).ToArray();
		_resourceUid = resourceUid;
		_resourceName = resourceName;
	}

	public IEnumerator<ITimephasedIntervalData> GetEnumerator()
	{
		return wrapped.Select((ITimephasedIntervalData r) => r).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
