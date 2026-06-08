using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Reporting.ReportingDataClasses;

internal class NonTimephasedResourceData
{
	public ReportingResourceDataSet m_resourceDataset;

	public ReportingCustomFieldCodeDataSet m_customFieldValuesCode;

	public ReportingCustomFieldDateTimeDataSet m_customFieldValuesDate;

	public ReportingCustomFieldDecimalDataSet m_customFieldValuesDuration;

	public ReportingCustomFieldBooleanDataSet m_customFieldValuesFlag;

	public ReportingCustomFieldDecimalDataSet m_customFieldValuesNumber;

	public ReportingCustomFieldStringDataSet m_customFieldValuesText;
}
