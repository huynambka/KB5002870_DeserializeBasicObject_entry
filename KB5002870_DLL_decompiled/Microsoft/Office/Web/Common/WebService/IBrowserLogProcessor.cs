using System;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.WebService;

public interface IBrowserLogProcessor : IDisposable
{
	void ProcessLogRecords(IEnumerable<BrowserUlsLogRecord> logRecords);
}
