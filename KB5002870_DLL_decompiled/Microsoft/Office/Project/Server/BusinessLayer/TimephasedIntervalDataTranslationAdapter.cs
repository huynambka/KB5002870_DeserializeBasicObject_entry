using System;
using Microsoft.Office.Project.DataEdit.Util;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TimephasedIntervalDataTranslationAdapter : ITimephasedIntervalData
{
	private ITimephasedIntervalData _wrappedData;

	private ITimephasedWorkUnitTranslator _translator;

	private Func<DateTime, ITimephasedInterval> _intervalRetriever;

	public DateTime Date => _wrappedData.Date;

	public double Value => _translator.Translate(_wrappedData.Value, _intervalRetriever(Date));

	internal TimephasedIntervalDataTranslationAdapter(ITimephasedIntervalData data, ITimephasedWorkUnitTranslator translator, Func<DateTime, ITimephasedInterval> intervalRetriever)
	{
		_wrappedData = data;
		_translator = translator;
		_intervalRetriever = intervalRetriever;
	}
}
