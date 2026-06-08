using System;
using System.Collections;
using System.IO;

namespace Microsoft.Office.RecordsManagement.Reporting;

public interface IReportGenerator : IDisposable
{
	int MinRows { get; }

	int MaxRows { get; }

	void StartReport(Stream stmTemplate, Hashtable parameters);

	void InjectDataRow(string[] rgstrColData);

	void EndReport();

	Stream OpenReportStream();
}
