using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class PDPDataProvider : PSCacheManager<PDPDataProviderInfo>
{
	private Guid _projectUid;

	private IPlatformContext _context;

	public override string Name => "PDPDataProvider";

	protected override string Key => _projectUid.ToString();

	public QueueStatusDataSet QueueStatus => base.Value.QueueStatus;

	public CustomFieldDataSet CustomFieldDS => base.Value.CustomFieldsDS;

	public WorkflowDataSet WorkflowDS => base.Value.WorkflowDS;

	public ProjectDataSet ProjectDS => base.Value.ProjectDS;

	public ProjectDataSet ProjectInfo => base.Value.ProjectInfo;

	public ProjectCheckedOutDataSet CheckedOutDS => base.Value.CheckedOutDS;

	public ResourceDataSet ActiveUserListDS => base.Value.ActiveUserListDS;

	public int ProjectType => ProjectInfo.Project[0].PROJ_TYPE;

	public bool ProjectHasWriteLock => ProjectInfo.Project[0].HAS_WRITE_LOCK;

	public string ProjectCurrency => base.Value.ProjectCurrency;

	public bool ProjectInVisibilityMode => base.Value.ProjectDS.Project[0].PROJ_IS_TASK_LIST;

	public DataSet PDPsForProjectDS_Obsolete => base.Value.PDPsForProjectDS_Obsolete;

	public Guid CurrentWorkflowStageUid => base.Value.CurrentWorkflowStageUid;

	public string CurrentWorkflowStageName => base.Value.CurrentWorkflowStageName;

	public Guid CurrentWorkflowStatusPdp => base.Value.CurrentWorkflowStatusPdp;

	public ProjectRoutingDataSet ProjectRoutingDS => base.Value.ProjectRoutingDS;

	public PDPDataProvider(IPlatformContext context, Guid projectUid)
	{
		if (projectUid == Guid.Empty)
		{
			throw new ArgumentException("projectUid cannot be empty");
		}
		_projectUid = projectUid;
		_context = context;
		base.Container = new PSMemoryCacheContainer();
	}

	protected override PDPDataProviderInfo PopulateValue()
	{
		ISqlBatchRequest sqlBatchRequest = _context.Dal.GetSqlBatchRequest("PDPDataProvider");
		BatchResultForQuery<ProjectDataSet> batchResultForQuery = _context.Dal.Working.Project.ReadProject(sqlBatchRequest, _projectUid, 1);
		BatchResultForQuery<WorkflowDataSet> batchResultForQuery2 = _context.Dal.Operational.Workflow.ReadWorkflowStatusPhasesAndStages(sqlBatchRequest, _projectUid);
		BatchResultForQuery<ProjectDataSet> projectInfo = _context.Dal.Project.GetProjectInfo(sqlBatchRequest, _projectUid);
		BatchResultForQuery<QueueStatusDataSet> statusOfJobsListForProjectDetailsWithPDPStatus = GetStatusOfJobsListForProjectDetailsWithPDPStatus(sqlBatchRequest);
		BatchResultForQuery<ProjectCheckedOutDataSet> batchResultForQuery3 = _context.Dal.Working.Project.VerifyProjectCheckedOut(sqlBatchRequest, _projectUid);
		BatchResultForQuery<CustomFieldDataSet> allCustomFields = GetAllCustomFields(sqlBatchRequest);
		BatchResultForQuery<ResourceDataSet> batchResultForQuery4 = _context.Dal.Resource.ReadUserListActive(sqlBatchRequest);
		WorkflowDalBase.ReadCurrentWorkflowStageForProject_BatchResult readCurrentWorkflowStageForProject_BatchResult = _context.Dal.Operational.Workflow.ReadCurrentWorkflowStageForProject(sqlBatchRequest, _projectUid);
		AdminDalBase.GetProjectCurrency_BatchResult projectCurrency = _context.Dal.Working.Admin.GetProjectCurrency(sqlBatchRequest, _projectUid);
		BatchResultForQuery<ProjectRoutingDataSet> projectRoutingInfo = GetProjectRoutingInfo(sqlBatchRequest);
		sqlBatchRequest.ProcessRequests();
		PDPDataProviderInfo pDPDataProviderInfo = new PDPDataProviderInfo();
		pDPDataProviderInfo.ProjectDS = batchResultForQuery.DataSet;
		pDPDataProviderInfo.ProjectInfo = projectInfo.DataSet;
		pDPDataProviderInfo.WorkflowDS = batchResultForQuery2.DataSet;
		pDPDataProviderInfo.QueueStatus = statusOfJobsListForProjectDetailsWithPDPStatus?.DataSet;
		pDPDataProviderInfo.CheckedOutDS = batchResultForQuery3.DataSet;
		pDPDataProviderInfo.ProjectCurrency = projectCurrency.ServerCurrency;
		pDPDataProviderInfo.ActiveUserListDS = batchResultForQuery4.DataSet;
		pDPDataProviderInfo.CustomFieldsDS = allCustomFields?.DataSet;
		pDPDataProviderInfo.CurrentWorkflowStageUid = readCurrentWorkflowStageForProject_BatchResult.CurrentStageUid;
		pDPDataProviderInfo.CurrentWorkflowStageName = readCurrentWorkflowStageForProject_BatchResult.CurrentStageName;
		pDPDataProviderInfo.CurrentWorkflowStatusPdp = readCurrentWorkflowStageForProject_BatchResult.CurrentStatusPdp;
		pDPDataProviderInfo.ProjectRoutingDS = projectRoutingInfo?.DataSet;
		return pDPDataProviderInfo;
	}

	private BatchResultForQuery<ProjectRoutingDataSet> GetProjectRoutingInfo(ISqlBatchRequest batch)
	{
		if (ProjectResPubIndexAddDatabaseUpgrade.IsInstalled(_context.Dal) && ProjectResDraftIndexAddDatabaseUpgrade.IsInstalled(_context.Dal) && !KillSwitch.PDPRoutingNoLockKillSwitch_IsActivated)
		{
			return _context.Dal.Operational.Workflow.GetProjectRoutingInfo2(batch, _context.ResId, new HashSet<Guid> { _projectUid });
		}
		return _context.Dal.Operational.Workflow.GetProjectRoutingInfo_Obsolete(batch, _context.ResId, new HashSet<Guid> { _projectUid });
	}

	private BatchResultForQuery<CustomFieldDataSet> GetAllCustomFields(ISqlBatchRequest batch)
	{
		return _context.Dal.CustomField.ReadAllCustomFields(batch);
	}

	private BatchResultForQuery<QueueStatusDataSet> GetStatusOfJobsListForProjectDetailsWithPDPStatus(ISqlBatchRequest batch)
	{
		DateTime todaysDate = PlatformContextUtility.GetTodaysDate(_context);
		DateTime startDate = todaysDate.AddDays(-1.0);
		DateTime endDate = todaysDate.AddDays(1.0);
		HashSet<int> msgTypeList = PDPQueueUtil.MessageTypesForPDPSavedAndCheckinStatus(includePDPStatus: true).Cast<int>().ToSet();
		HashSet<int> groupStateList = PDPQueueUtil.JobStatesForPDPSavedAndCheckinStatus(includePDPStatus: true).Cast<int>().ToSet();
		return _context.Dal.Queue.GetStatusOfJobsListForProjectDetails(batch, _projectUid, msgTypeList, groupStateList, startDate, endDate);
	}
}
