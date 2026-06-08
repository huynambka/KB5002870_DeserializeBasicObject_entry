using Microsoft.Office.Server.Search.DelveApi.DataModel.Log;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Log;

internal interface ILogProcessor
{
	void ProcessLogs(LogEntry[] logEntries);
}
