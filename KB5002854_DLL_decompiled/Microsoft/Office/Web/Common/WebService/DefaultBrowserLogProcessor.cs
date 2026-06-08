using System;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.WebService;

public class DefaultBrowserLogProcessor : IBrowserLogProcessor, IDisposable
{
	public virtual void ProcessLogRecords(IEnumerable<BrowserUlsLogRecord> logRecords)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		foreach (BrowserUlsLogRecord logRecord in logRecords)
		{
			Log.ProxyTraceTag(logRecord.Tag, "Browser (0x0000)", DateTime.UtcNow, logRecord.Category, logRecord.Level, logRecord.ToString());
		}
	}

	public virtual void Dispose()
	{
		GC.SuppressFinalize(this);
	}
}
