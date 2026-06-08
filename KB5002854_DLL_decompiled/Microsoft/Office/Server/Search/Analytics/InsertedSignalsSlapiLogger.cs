using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Analytics;

internal class InsertedSignalsSlapiLogger : IInsertedSignalsLogger
{
	public void Log(InsertedSignalsLoggerData data)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		InsertedSignals val = new InsertedSignals(data.InsertionPointValue, data.NumberOfSignals, data.NumberOfCharactersInBatch, data.Exception, data.NumberOfWrittenSignals, data.InsertionTime, data.DurationInMilliseconds, data.IsClientError, data.SignalsSource, data.NumberOfDifferentUsers);
		SPSimpleUsageEventLog.WriteLog((SPSimpleUsageEvent)(object)val);
	}
}
