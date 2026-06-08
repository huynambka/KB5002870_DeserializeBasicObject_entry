using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Analytics;

internal class InsertedSignalsLogSessionFactory : IInsertedSignalsLogSessionFactory
{
	private readonly InsertionPoint _insertionPoint;

	private readonly IInsertedSignalsLogger _logger;

	public InsertedSignalsLogSessionFactory(InsertionPoint insertionPoint, IInsertedSignalsLogger logger)
	{
		_insertionPoint = insertionPoint;
		_logger = logger;
	}

	public InsertedSignalsLogSession CreateLogSession(IEnumerable<AnalyticsSignal> signals)
	{
		return new InsertedSignalsLogSession(_insertionPoint, signals, _logger);
	}
}
