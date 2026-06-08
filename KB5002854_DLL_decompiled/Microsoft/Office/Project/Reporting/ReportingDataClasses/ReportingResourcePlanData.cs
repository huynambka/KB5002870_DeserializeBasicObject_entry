using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Reporting.ReportingDataClasses;

internal class ReportingResourcePlanData
{
	public bool m_fullSyncIsNeeded;

	public object m_resourcePlanUtilizationType;

	public object m_resourcePlanUtilizationDate;

	public ReportingAssignmentResourcePlanDataSet m_insertedResourcePlanAssignmentsData;

	public ReportingAssignmentResourcePlanDataSet m_updatedResourcePlanAssignmentsData;

	public ReportingAssignmentResourcePlanDeletedDataSet m_deletedResourcePlanAssignmentsList;

	public ReportingAssignmentListDataSet m_resourcePlanAssignmentGuidListForTimephasedDataChanges;

	public ReportingCustomFieldValueDeleteDataSet m_customFieldValuesDeleted;

	public ReportingCustomFieldCodeDataSet m_customFieldValuesCode;

	public ReportingCustomFieldDateTimeDataSet m_customFieldValuesDate;

	public ReportingCustomFieldDecimalDataSet m_customFieldValuesDuration;

	public ReportingCustomFieldBooleanDataSet m_customFieldValuesFlag;

	public ReportingCustomFieldDecimalDataSet m_customFieldValuesNumber;

	public ReportingCustomFieldStringDataSet m_customFieldValuesText;

	public ReportingResourcePlanData(DBRevision transferRevision)
	{
		m_fullSyncIsNeeded = false;
	}

	public ReportingResourcePlanData()
	{
	}

	public void FreeCustomFieldsDataSets()
	{
		m_customFieldValuesDeleted = null;
		m_customFieldValuesCode = null;
		m_customFieldValuesDate = null;
		m_customFieldValuesDuration = null;
		m_customFieldValuesFlag = null;
		m_customFieldValuesNumber = null;
		m_customFieldValuesText = null;
	}
}
