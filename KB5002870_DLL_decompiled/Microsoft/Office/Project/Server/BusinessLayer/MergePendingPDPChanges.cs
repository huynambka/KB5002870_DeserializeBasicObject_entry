using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class MergePendingPDPChanges : IMergePendingChanges
{
	protected readonly Guid ProjectUid;

	protected readonly Guid PDPUid;

	protected readonly Guid WebPartUid;

	protected readonly IPlatformContext Context;

	internal static IMergePendingChanges GetInstance(Guid projectUid, Guid pdpUid, Guid webPartUid, IPlatformContext context)
	{
		return new MergePendingPDPChanges(projectUid, pdpUid, webPartUid, context);
	}

	protected MergePendingPDPChanges(Guid projectUid, Guid pdpUid, Guid webPartUid, IPlatformContext context)
	{
		ProjectUid = projectUid;
		PDPUid = pdpUid;
		WebPartUid = webPartUid;
		Context = context;
	}

	private void MergeChangesFromQueueDataSet(ProjectCenterDataSet projectDataSet, ProjectDataSet queuedProjectDataSet)
	{
		ProjectCenterDataSet.ProjectSummariesRow projectSummariesRow = projectDataSet.ProjectSummaries[0];
		projectSummariesRow.PROJ_UID = ProjectUid;
		projectDataSet.ProjectSummaries.PROJ_NAMEColumn.ReadOnly = false;
		projectDataSet.ProjectSummaries.WRES_UIDColumn.ReadOnly = false;
		projectDataSet.ProjectSummaries.TASK_SCHED_STARTColumn.ReadOnly = false;
		if (queuedProjectDataSet.Project.Rows.Count > 0)
		{
			MergeIntrinsicProjectFields(projectSummariesRow, queuedProjectDataSet.Project[0]);
		}
		projectDataSet.ProjectSummaries.AcceptChanges();
		projectDataSet.ProjectSummaryCustomFields.Merge(queuedProjectDataSet.ProjectCustomFields);
		projectDataSet.ProjectSummaryCustomFields.AcceptChanges();
	}

	private static void MergeIntrinsicProjectFields(ProjectCenterDataSet.ProjectSummariesRow dr, ProjectDataSet.ProjectRow queuedProjectRow)
	{
		if (!queuedProjectRow.IsProjectOwnerIDNull())
		{
			dr.WRES_UID = queuedProjectRow.ProjectOwnerID;
		}
		if (!queuedProjectRow.IsPROJ_NAMENull())
		{
			dr.PROJ_NAME = queuedProjectRow.PROJ_NAME;
		}
		if (!queuedProjectRow.IsPROJ_INFO_START_DATENull())
		{
			dr.TASK_SCHED_START = queuedProjectRow.PROJ_INFO_START_DATE;
		}
		if (dr.Table.Columns["WPROJ_DESCRIPTION"] == null)
		{
			dr.Table.Columns.Add("WPROJ_DESCRIPTION", typeof(string));
		}
		if (!queuedProjectRow.IsWPROJ_DESCRIPTIONNull())
		{
			dr["WPROJ_DESCRIPTION"] = queuedProjectRow.WPROJ_DESCRIPTION;
		}
	}

	private Guid GetPendingJobId()
	{
		PDPQueueJobDataSet pdpQueueJobDS = Context.Dal.Working.Project.ReadPDPQueueJobUid(ProjectUid, PDPUid, WebPartUid);
		return pdpQueueJobDS.GetPendingJobId();
	}

	private bool ShouldContinueCheckingMessages(int messageId)
	{
		return messageId < 2;
	}

	public void MergeChanges(ProjectCenterDataSet projectDataSet)
	{
		Guid pendingJobId = GetPendingJobId();
		MergeChanges(projectDataSet, pendingJobId);
	}

	public void MergeChanges(ProjectCenterDataSet projectDataSet, Guid pendingJobUid)
	{
		if (!(pendingJobUid != Guid.Empty))
		{
			return;
		}
		QueueSystem queueSystem = new QueueSystem(Context);
		int num = 0;
		while (true)
		{
			object obj = queueSystem.ReadQueueMessage(pendingJobUid, num);
			if (obj == null)
			{
				if (!ShouldContinueCheckingMessages(num))
				{
					break;
				}
			}
			else if (obj is ProjectUpdateMessage projectUpdateMessage)
			{
				MergeChangesFromQueueDataSet(projectDataSet, projectUpdateMessage.ProjectDataSet);
			}
			num++;
		}
	}
}
