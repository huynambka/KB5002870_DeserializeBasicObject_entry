using System;
using System.Data;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class PCSLoadData : IDisposable
{
	public bool canSaveProtectedBaseline;

	public bool canSaveUnprotectedBaseline;

	private bool _fLockedProjects;

	private bool _fWriteLocked;

	private Guid _sessionGuid;

	private IPlatformContext _siteContext;

	private BatchResultForQuery<DataSet> _calendarRevisionCounters;

	private BatchResultForQuery<DataSet> _lookupTableRevisionCounters;

	private BatchResultForQuery<DataSet> _customFieldRevisionCounters;

	private BatchResultForQuery<ProjectDataSet> _projectInfo;

	private BatchResultForQuery<ProjectDataSet> _eglobalProjectInfo;

	private WinProjDalBase.GetLatestEGlobalRevisionCounters_BatchResult _dsRevisions;

	private WinProjDalBase.GetProjectTaskAndResMaxUniqueId_BatchResult _dsUIDs;

	public int eglobalRank => _dsRevisions.RevRank;

	public int eglobalRevision => _dsRevisions.RevSeed;

	public int taskMaxUID => _dsUIDs.TaskMaxUniqueId;

	public int resourceMaxUID => _dsUIDs.ResourceMaxUniqueId;

	public DataSet calendarRevisionCounters => _calendarRevisionCounters.DataSet;

	public DataSet lookupTableRevisionCounters => _lookupTableRevisionCounters.DataSet;

	public DataSet customFieldRevisionCounters => _customFieldRevisionCounters.DataSet;

	public ProjectDataSet projectInfo => _projectInfo.DataSet;

	public ProjectDataSet eglobalProjectInfo => _eglobalProjectInfo.DataSet;

	public PCSLoadData(IPlatformContext siteContext, Guid projectGuid, int lcid, ProjectOptions projectOptions, ISqlBatchRequest batchRequest)
	{
		_fLockedProjects = false;
		_fWriteLocked = false;
		_siteContext = siteContext;
		ProjectDal project = siteContext.Dal.Working.Project;
		ProjectDal project2 = siteContext.Dal.Operational.Project;
		WinProjDal winProj = siteContext.Dal.Operational.WinProj;
		_calendarRevisionCounters = winProj.GetLatestBaseCalendarRevisionCounters(batchRequest);
		_lookupTableRevisionCounters = winProj.GetLatestLookupTableRevisionCounters(batchRequest, lcid);
		_customFieldRevisionCounters = winProj.GetLatestCustomFieldRevisionCounters(batchRequest);
		if (UseTaskListSyncFlagForProjectDatabaseUpgrade.IsInstalled(siteContext.Dal) && !KillSwitch.ProjectNeedsTaskSyncKillSwitch_IsActivated)
		{
			_projectInfo = project.GetBasicProjectInfo(batchRequest, projectGuid, null, null);
		}
		else
		{
			_projectInfo = project.GetBasicProjectInfo_Obsolete(batchRequest, projectGuid, null, null);
		}
		if (projectOptions != null)
		{
			project.GetProjectInfo(batchRequest, projectGuid, delegate(BatchResultForQuery<ProjectDataSet> batchResult)
			{
				ProjectDataSet.ProjectRow projectRow = batchResult.DataSet.Project[0];
				if (!projectRow.IsPROJ_NEW_TASKS_ARE_MANUALNull())
				{
					projectOptions.PROJ_NEW_TASKS_ARE_MANUAL = projectRow.PROJ_NEW_TASKS_ARE_MANUAL;
				}
				if (!projectRow.IsPROJ_OPT_CALC_ACT_COSTSNull())
				{
					projectOptions.PROJ_OPT_CALC_ACT_COSTS = projectRow.PROJ_OPT_CALC_ACT_COSTS;
				}
			});
		}
		if (UseTaskListSyncFlagForProjectDatabaseUpgrade.IsInstalled(siteContext.Dal) && !KillSwitch.ProjectNeedsTaskSyncKillSwitch_IsActivated)
		{
			_eglobalProjectInfo = project2.GetBasicProjectInfo(batchRequest, Guid.Empty, null, 2);
		}
		else
		{
			_eglobalProjectInfo = project2.GetBasicProjectInfo_Obsolete(batchRequest, Guid.Empty, null, 2);
		}
		canSaveProtectedBaseline = siteContext.Security.AccessCheckProject(PSSecurityCategoryPermission.SaveProtectedBaseline, projectGuid);
		canSaveUnprotectedBaseline = siteContext.Security.AccessCheckGlobal(PSSecurityGlobalPermission.SaveUnprotectedBaseline);
		_dsRevisions = winProj.GetLatestEGlobalRevisionCounters(batchRequest);
		_dsUIDs = siteContext.Dal.Working.WinProj.GetProjectTaskAndResMaxUniqueId(batchRequest, projectGuid);
	}

	public void AcquireLocks(Guid sessionGuid, bool keepWriteLock)
	{
		if (!_siteContext.IsReadOnly)
		{
			_sessionGuid = sessionGuid;
			_fWriteLocked = keepWriteLock;
			BatchResultForQuery<DataSet> batchResultForQuery = null;
			BatchResultForQuery<DataSet> batchResultForQuery2 = null;
			Guid pROJ_UID = projectInfo.Project[0].PROJ_UID;
			Guid pROJ_UID2 = eglobalProjectInfo.Project[0].PROJ_UID;
			Project project = new Project(_siteContext);
			ISqlBatchRequest sqlBatchRequest = _siteContext.Dal.GetSqlBatchRequest("Lock projects for Load");
			batchResultForQuery2 = _siteContext.Dal.Operational.Project.AcquireReadLock(sqlBatchRequest, pROJ_UID2);
			if (keepWriteLock)
			{
				batchResultForQuery = _siteContext.Dal.Working.Project.UpdateWriteLock(sqlBatchRequest, pROJ_UID, _siteContext.ResId, sessionGuid, acquireWritePendingLock: false, ignoreCheckOut: true);
				sqlBatchRequest.ProcessRequests();
				project.CheckWriteLockForDataSet(batchResultForQuery.DataSet, pROJ_UID, _siteContext.ResId, sessionGuid, DataStoreEnum.WorkingStore, ignoreCheckout: true, checkExistence: false);
			}
			else
			{
				batchResultForQuery = _siteContext.Dal.Working.Project.AcquireReadLock(sqlBatchRequest, pROJ_UID);
				sqlBatchRequest.ProcessRequests();
				project.ValidateReadLockForDataSet(batchResultForQuery.DataSet, pROJ_UID, DataStoreEnum.WorkingStore, validateExistence: false);
			}
			project.ValidateReadLockForDataSet(batchResultForQuery2.DataSet, pROJ_UID2, DataStoreEnum.PublishedStore, validateExistence: false);
			_fLockedProjects = true;
		}
	}

	public void Dispose()
	{
		if (_fLockedProjects)
		{
			ISqlBatchRequest sqlBatchRequest = _siteContext.Dal.GetSqlBatchRequest("Unlock projects after PCS Load");
			Guid pROJ_UID = projectInfo.Project[0].PROJ_UID;
			Guid pROJ_UID2 = eglobalProjectInfo.Project[0].PROJ_UID;
			Project project = new Project(_siteContext);
			BatchResultForQuery<DataSet> batchResultForQuery = _siteContext.Dal.Operational.Project.ReleaseReadLock(sqlBatchRequest, pROJ_UID2);
			if (_fWriteLocked)
			{
				BatchResultForQuery<DataSet> batchResultForQuery2 = _siteContext.Dal.Working.Project.UpdateWriteLock(sqlBatchRequest, pROJ_UID, _siteContext.ResId, _sessionGuid, acquireWritePendingLock: false, ignoreCheckOut: true);
				sqlBatchRequest.ProcessRequests();
				project.CheckWriteLockForDataSet(batchResultForQuery2.DataSet, pROJ_UID, _siteContext.ResId, _sessionGuid, DataStoreEnum.WorkingStore, ignoreCheckout: true, checkExistence: false);
			}
			else
			{
				BatchResultForQuery<DataSet> batchResultForQuery3 = _siteContext.Dal.Working.Project.ReleaseReadLock(sqlBatchRequest, pROJ_UID);
				sqlBatchRequest.ProcessRequests();
				project.CheckReadLockForDataSet(batchResultForQuery3.DataSet, pROJ_UID, DataStoreEnum.WorkingStore, checkExistence: false);
			}
			project.CheckReadLockForDataSet(batchResultForQuery.DataSet, pROJ_UID, DataStoreEnum.WorkingStore, checkExistence: false);
		}
	}
}
