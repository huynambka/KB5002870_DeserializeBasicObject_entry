using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.DataEdit.Util;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TimephasedWorkTranslationAdapter : ITimephasedWork, IEnumerable<ITimephasedIntervalData>, IEnumerable
{
	private ITimephasedWorkUnitTranslator _translator;

	private Func<DateTime, ITimephasedInterval> _intervalRetriever;

	internal ITimephasedWork WrappedObject { get; private set; }

	public Guid Id => WrappedObject.Id;

	public string Name => WrappedObject.Name;

	internal TimephasedWorkTranslationAdapter(ITimephasedWork work, ITimephasedWorkUnitTranslator translator, Func<DateTime, ITimephasedInterval> intervalRetriever)
	{
		WrappedObject = work;
		_translator = translator;
		_intervalRetriever = intervalRetriever;
	}

	public IEnumerator<ITimephasedIntervalData> GetEnumerator()
	{
		return WrappedObject.Select((ITimephasedIntervalData d) => new TimephasedIntervalDataTranslationAdapter(d, _translator, _intervalRetriever)).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
