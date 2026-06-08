using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Reporting.ReportingDataClasses;

internal class ReportingLookupTableData
{
	public ReportingLookupTableDataSet m_lookupTableData;

	public DBRevision m_transferRevision;

	public ReportingLookupTableData(DBRevision transferRevision)
	{
		m_transferRevision = transferRevision;
	}
}
