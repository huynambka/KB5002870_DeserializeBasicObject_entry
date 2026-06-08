using System;
using System.Collections;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Reporting;

public interface IReportDataSource : IDisposable
{
	bool HasMoreData { get; }

	void StartQuery(SPSite site, Hashtable query);

	void StartReport(Hashtable parameters);

	string[] GetNextDataRow();
}
