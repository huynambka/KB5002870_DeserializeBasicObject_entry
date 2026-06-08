using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class DepartmentalEPTFiltering
{
	internal static WorkflowDataSet FilterDataSet(WorkflowDataSet workflowDataSet, DepartmentsDataSet userDepartments)
	{
		if (UserHasAssignedDepartments(userDepartments))
		{
			return FilterOutEPtsThatDontMatchUserDepartments(workflowDataSet, userDepartments);
		}
		return RemoveAllEPTsWithDepartments(workflowDataSet);
	}

	private static WorkflowDataSet FilterOutEPtsThatDontMatchUserDepartments(WorkflowDataSet workflowDS, DepartmentsDataSet userDepartments)
	{
		IEnumerable<Guid> userDepartmentUidList = from row in userDepartments.Departments.OfType<DepartmentsDataSet.DepartmentsRow>()
			select row.DEPARTMENT_UID;
		IEnumerable<Guid> first = (from row in workflowDS.EnterpriseProjectTypeDepartments.OfType<WorkflowDataSet.EnterpriseProjectTypeDepartmentsRow>()
			select row.DEPARTMENT_UID).Distinct();
		IEnumerable<Guid> departmentsUserCannotSeeList = first.Except(userDepartmentUidList);
		List<Guid> list = (from row in workflowDS.EnterpriseProjectTypeDepartments.OfType<WorkflowDataSet.EnterpriseProjectTypeDepartmentsRow>()
			where departmentsUserCannotSeeList.Contains(row.DEPARTMENT_UID)
			select row.ENTERPRISE_PROJECT_TYPE_UID).Except(from row in workflowDS.EnterpriseProjectTypeDepartments.OfType<WorkflowDataSet.EnterpriseProjectTypeDepartmentsRow>()
			where userDepartmentUidList.Contains(row.DEPARTMENT_UID)
			select row.ENTERPRISE_PROJECT_TYPE_UID).Distinct().ToList();
		foreach (Guid item in list)
		{
			RemoveEPTFromDataSet(workflowDS, item);
		}
		return workflowDS;
	}

	private static void RemoveEPTFromDataSet(WorkflowDataSet workflowDS, Guid eptUid)
	{
		foreach (WorkflowDataSet.EnterpriseProjectTypePDPsRow enterpriseProjectTypePDP in workflowDS.EnterpriseProjectTypePDPs)
		{
			if (enterpriseProjectTypePDP.ENTERPRISE_PROJECT_TYPE_UID == eptUid)
			{
				enterpriseProjectTypePDP.Delete();
			}
		}
		foreach (WorkflowDataSet.EnterpriseProjectTypeDepartmentsRow enterpriseProjectTypeDepartment in workflowDS.EnterpriseProjectTypeDepartments)
		{
			if (enterpriseProjectTypeDepartment.ENTERPRISE_PROJECT_TYPE_UID == eptUid)
			{
				enterpriseProjectTypeDepartment.Delete();
			}
		}
		workflowDS.EnterpriseProjectType.FindByENTERPRISE_PROJECT_TYPE_UID(eptUid)?.Delete();
		workflowDS.AcceptChanges();
	}

	private static WorkflowDataSet RemoveAllEPTsWithDepartments(WorkflowDataSet workflowDS)
	{
		List<Guid> list = (from row in workflowDS.EnterpriseProjectTypeDepartments.OfType<WorkflowDataSet.EnterpriseProjectTypeDepartmentsRow>()
			select row.ENTERPRISE_PROJECT_TYPE_UID).Distinct().ToList();
		foreach (Guid item in list)
		{
			RemoveEPTFromDataSet(workflowDS, item);
		}
		return workflowDS;
	}

	private static bool UserHasAssignedDepartments(DepartmentsDataSet usersDepartments)
	{
		if (usersDepartments != null && usersDepartments.Departments != null)
		{
			return usersDepartments.Departments.Count > 0;
		}
		return false;
	}
}
