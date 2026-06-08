using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class TaskPlanLinksDataSetExtensions
{
	internal static TaskPlanLinkDalBase.TaskPlanLinkInfoUdtRecord ToTaskPlanLinkInfoUdt(this TaskPlanLinksDataSet.TaskPlanLinksRow taskPlanLinkRow)
	{
		TaskPlanLinkDalBase.TaskPlanLinkInfoUdtRecord taskPlanLinkInfoUdtRecord = new TaskPlanLinkDalBase.TaskPlanLinkInfoUdtRecord();
		taskPlanLinkInfoUdtRecord.PROJ_UID = taskPlanLinkRow.PROJ_UID;
		taskPlanLinkInfoUdtRecord.TASK_UID = taskPlanLinkRow.TASK_UID;
		taskPlanLinkInfoUdtRecord.GROUP_UID = taskPlanLinkRow.GROUP_UID;
		taskPlanLinkInfoUdtRecord.PLAN_UID = taskPlanLinkRow.PLAN_UID;
		return taskPlanLinkInfoUdtRecord;
	}
}
