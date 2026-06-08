using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.DataEdit.Util;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ResourceCapacityTranslationAdapter : IResourceCapacity, IEnumerable<ITimephasedIntervalData>, IEnumerable
{
	private IResourceCapacity _wrappedCapacity;

	private ITimephasedWorkUnitTranslator _translator;

	private Func<DateTime, ITimephasedInterval> _intervalRetriever;

	public Guid ResourceUid => _wrappedCapacity.ResourceUid;

	public string ResourceName => _wrappedCapacity.ResourceName;

	internal ResourceCapacityTranslationAdapter(IResourceCapacity capacity, ITimephasedWorkUnitTranslator translator, Func<DateTime, ITimephasedInterval> intervalRetriever)
	{
		_wrappedCapacity = capacity;
		_translator = translator;
		_intervalRetriever = intervalRetriever;
	}

	public IEnumerator<ITimephasedIntervalData> GetEnumerator()
	{
		return _wrappedCapacity.Select((ITimephasedIntervalData d) => new TimephasedIntervalDataTranslationAdapter(d, _translator, _intervalRetriever)).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
