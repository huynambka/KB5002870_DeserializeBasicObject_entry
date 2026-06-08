using System;
using System.Collections;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.SvrDataEdit;

internal interface IReportingResourceSerializer
{
	ReportingResourceTimephasedDataSet GetResourceTimephasedData(Guid[] resourceUIDs, bool[] validResourceFlagArray, ReportingResourceChangeType resourceChangeType, ArrayList timeRangeArray, int nIntervalLengthMinutes);
}
