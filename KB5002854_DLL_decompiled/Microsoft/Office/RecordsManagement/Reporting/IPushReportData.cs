using System;

namespace Microsoft.Office.RecordsManagement.Reporting;

public interface IPushReportData : IDisposable
{
	void WriteNextRow(string[] rgstrColData);

	void EndPushReport();
}
