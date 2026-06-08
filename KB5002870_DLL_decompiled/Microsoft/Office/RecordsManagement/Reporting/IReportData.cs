using System;
using System.IO;
using System.Web;

namespace Microsoft.Office.RecordsManagement.Reporting;

public interface IReportData : IDisposable
{
	Stream ReportStream { get; }

	bool GenerateNextReport();

	void TransmitReport(HttpContext context);

	byte[] GetBytes();
}
