using System.Collections;
using Microsoft.SharePoint;

namespace Microsoft.Office.RecordsManagement.Reporting;

public interface IReportingQuery
{
	object[][,] RetrieveData(SPSite site, Hashtable query);
}
