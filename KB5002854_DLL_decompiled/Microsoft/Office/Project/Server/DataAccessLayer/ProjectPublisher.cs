using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal sealed class ProjectPublisher : ProjectOperationsManager<EntityPublisher>
{
	private const int publishingStatus = 1;

	private int _lastPublishRevisionCounter;

	private int _lastSummaryPublishRevisionCounter;

	private IPlatformContext _context;

	private EntityPublisher projPublisher => new EntityPublisher(ProjectDatabaseEntity.Project, _projectDal.PublishProjectsShadow, null, _projectDal.PublishProjectsUpdate, null);

	private EntityPublisher frontEndPublisher => new EntityPublisher(ProjectDatabaseEntity.FrontEnd, _projectDal.PublishProjectFrontEndShadow, _projectDal.PublishProjectFrontEndInsert, _projectDal.PublishProjectFrontEndUpdate, _projectDal.PublishProjectFrontEndDelete);

	private EntityPublisher localCustomFieldsPublisher => new EntityPublisher(ProjectDatabaseEntity.ProjectCustomField, _projectDal.PublishProjectCustomFieldsShadow, _projectDal.PublishProjectCustomFieldsInsert, _projectDal.PublishProjectCustomFieldsUpdate, _projectDal.PublishProjectCustomFieldsDelete);

	private EntityPublisher cfValuesPublisher => new EntityPublisher(ProjectDatabaseEntity.ProjectCustomFieldValue, _projectDal.PublishProjectCustomFieldValuesShadow, _projectDal.PublishProjectCustomFieldValuesInsert, _projectDal.PublishProjectCustomFieldValuesUpdate, _projectDal.PublishProjectCustomFieldValuesDelete, participatesInSummaryPublish: true);

	private EntityPublisher calendarPublisher => new EntityPublisher(ProjectDatabaseEntity.ProjectCalendar, _projectDal.PublishProjectCalendarsShadow, _projectDal.PublishProjectCalendarsInsert, _projectDal.PublishProjectCalendarsUpdate, _projectDal.PublishProjectCalendarsDelete);

	private EntityPublisher linksPublisher => new EntityPublisher(ProjectDatabaseEntity.ProjectLinks, _projectDal.PublishProjectLinksShadow, _projectDal.PublishProjectLinksInsert, _projectDal.PublishProjectLinksUpdate, _projectDal.PublishProjectLinksDelete);

	private EntityPublisher hierarchyPublisher => new EntityPublisher(ProjectDatabaseEntity.ProjectHierarchy, _projectDal.PublishProjectHierarchiesShadow, _projectDal.PublishProjectHierarchiesInsert, _projectDal.PublishProjectHierarchiesUpdate, _projectDal.PublishProjectHierarchiesDelete);

	private EntityPublisher projResPublisher => new EntityPublisher(ProjectDatabaseEntity.ProjectResource, _projectDal.PublishProjectResourcesShadow, _projectDal.PublishProjectResourcesInsert, _projectDal.PublishProjectResourcesUpdate, _projectDal.PublishProjectResourcesDelete);

	private EntityPublisher projResCfValuesPublisher => new EntityPublisher(ProjectDatabaseEntity.ProjectResourceCustomFieldValues, _projectDal.PublishProjectResourceCustomFieldValuesShadow, _projectDal.PublishProjectResourceCustomFieldValuesInsert, _projectDal.PublishProjectResourceCustomFieldValuesUpdate, _projectDal.PublishProjectResourceCustomFieldValuesDelete);

	private EntityPublisher projResBaselinesPublisher => new EntityPublisher(ProjectDatabaseEntity.ProjectResourceBaseline, _projectDal.PublishProjectResourceBaselinesShadow, _projectDal.PublishProjectResourceBaselinesInsert, _projectDal.PublishProjectResourceBaselinesUpdate, _projectDal.PublishProjectResourceBaselinesDelete);

	private EntityPublisher tasksPublisher => new EntityPublisher(ProjectDatabaseEntity.ProjectTask, _projectDal.PublishProjectTasksShadow, _projectDal.PublishProjectTasksInsert, _projectDal.PublishProjectTasksUpdate, _projectDal.PublishProjectTasksDelete);

	private EntityPublisher taskCfValuesPublisher => new EntityPublisher(ProjectDatabaseEntity.TaskCustomFieldValues, _projectDal.PublishProjectTaskCustomFieldValuesShadow, _projectDal.PublishProjectTaskCustomFieldValuesInsert, _projectDal.PublishProjectTaskCustomFieldValuesUpdate, _projectDal.PublishProjectTaskCustomFieldValuesDelete);

	private EntityPublisher taskBaselinesPublisher => new EntityPublisher(ProjectDatabaseEntity.TaskBaseline, _projectDal.PublishProjectTaskBaselinesShadow, _projectDal.PublishProjectTaskBaselinesInsert, _projectDal.PublishProjectTaskBaselinesUpdate, _projectDal.PublishProjectTaskBaselinesDelete);

	private EntityPublisher tasksSubmittedPublisher => new EntityPublisher(ProjectDatabaseEntity.TaskSubmitted, null, null, _projectDal.PublishProjectTasksSubmittedUpdate, _projectDal.PublishProjectTasksSubmittedDelete);

	private EntityPublisher tasksSavedPublisher => new EntityPublisher(ProjectDatabaseEntity.TaskSaved, null, _projectDal.PublishProjectTasksSavedInsert, _projectDal.PublishProjectTasksSavedUpdate, _projectDal.PublishProjectTasksSavedDelete);

	private EntityPublisher assignmentsPublisher => new EntityPublisher(ProjectDatabaseEntity.Assignment, _projectDal.PublishProjectAssignmentsShadow, _projectDal.PublishProjectAssignmentsInsert, _projectDal.PublishProjectAssignmentsUpdate, _projectDal.PublishProjectAssignmentsDelete);

	private EntityPublisher assignmentCfValuesPublisher => new EntityPublisher(ProjectDatabaseEntity.AssignmentCustomFieldValues, _projectDal.PublishProjectAssignmentCustomFieldValuesShadow, _projectDal.PublishProjectAssignmentCustomFieldValuesInsert, _projectDal.PublishProjectAssignmentCustomFieldValuesUpdate, _projectDal.PublishProjectAssignmentCustomFieldValuesDelete);

	private EntityPublisher assignmentsSavedCfValuesPublisher => new EntityPublisher(ProjectDatabaseEntity.AssignmentCustomFieldValuesSaved, null, _projectDal.PublishProjectAssignmentCustomFieldValuesSavedInsert, _projectDal.PublishProjectAssignmentCustomFieldValuesSavedUpdate, _projectDal.PublishProjectAssignmentCustomFieldValuesSavedDelete);

	private EntityPublisher assignmentBaselinePublisher => new EntityPublisher(ProjectDatabaseEntity.AssignmentBaseline, _projectDal.PublishProjectAssignmentBaselinesShadow, _projectDal.PublishProjectAssignmentBaselinesInsert, _projectDal.PublishProjectAssignmentBaselinesUpdate, _projectDal.PublishProjectAssignmentBaselinesDelete);

	private EntityPublisher assignmentsSubmittedPublisher
	{
		get
		{
			if (!KillSwitch.PublishAssignmentsSubmittedDeletesKillSwitch_IsActivated && PublishAssignmentsSubmittedDeletesDatabaseUpgrade.IsInstalled(_context.Dal))
			{
				return new EntityPublisher(ProjectDatabaseEntity.AssignmentSubmitted, null, null, _projectDal.PublishProjectAssignmentsSubmittedUpdate, _projectDal.PublishProjectAssignmentsSubmittedDelete);
			}
			return new EntityPublisher(ProjectDatabaseEntity.AssignmentSubmitted, null, null, _projectDal.PublishProjectAssignmentsSubmittedUpdate, _projectDal.PublishProjectAssignmentsSubmittedDelete_Obsolete);
		}
	}

	private EntityPublisher assignmentsSavedPublisher => new EntityPublisher(ProjectDatabaseEntity.AssignmentSaved, null, _projectDal.PublishProjectAssignmentsSavedInsert, _projectDal.PublishProjectAssignmentsSavedUpdate, _projectDal.PublishProjectAssignmentsSavedDelete);

	private EntityPublisher lookupTablesPublisher => new EntityPublisher(ProjectDatabaseEntity.ProjectLookupTable, _projectDal.PublishProjectLookupTablesShadow, _projectDal.PublishProjectLookupTablesInsert, _projectDal.PublishProjectLookupTablesUpdate, _projectDal.PublishProjectLookupTablesDelete);

	private EntityPublisher lookupTableMasksPublisher => new EntityPublisher(ProjectDatabaseEntity.ProjectLookupTableMask, _projectDal.PublishProjectLookupTableMasksShadow, _projectDal.PublishProjectLookupTableMasksInsert, _projectDal.PublishProjectLookupTableMasksUpdate, _projectDal.PublishProjectLookupTableMasksDelete);

	private EntityPublisher lookupTableStructuresPublisher => new EntityPublisher(ProjectDatabaseEntity.ProjectLookupTableStructure, _projectDal.PublishProjectLookupTableStructuresShadow, _projectDal.PublishProjectLookupTableStructuresInsert, _projectDal.PublishProjectLookupTableStructuresUpdate, _projectDal.PublishProjectLookupTableStructuresDelete);

	private EntityPublisher impactValuePublisher => new EntityPublisher(ProjectDatabaseEntity.ProjectImpactValues, null, null, _projectDal.PublishProjectImpactValuesUpdate, _projectDal.PublishProjectImpactValuesDelete, participatesInSummaryPublish: true);

	private EntityPublisher entityLinksPublisher => new EntityPublisher(ProjectDatabaseEntity.EntityLinks, null, null, null, _projectDal.DeleteEntityLinksForProjectPublish);

	private EntityPublisher taskPlanLinksPublisher => new EntityPublisher(ProjectDatabaseEntity.TaskPlanLinks, null, null, null, _projectDal.DeleteTaskPlanLinksForProjectPublish);

	private EntityPublisher backendContainersPublisher => new EntityPublisher(ProjectDatabaseEntity.BackendContainers, null, null, null, _projectDal.PublishProjectBackendBinaryCntrsUpdate);

	protected override IEnumerable<EntityPublisher> _entityOperations
	{
		get
		{
			HashSet<EntityPublisher> hashSet = new HashSet<EntityPublisher>();
			hashSet.Add(projPublisher);
			hashSet.Add(frontEndPublisher);
			hashSet.Add(localCustomFieldsPublisher);
			hashSet.Add(cfValuesPublisher);
			hashSet.Add(calendarPublisher);
			hashSet.Add(linksPublisher);
			hashSet.Add(hierarchyPublisher);
			hashSet.Add(projResPublisher);
			hashSet.Add(projResCfValuesPublisher);
			hashSet.Add(projResBaselinesPublisher);
			hashSet.Add(tasksPublisher);
			hashSet.Add(taskCfValuesPublisher);
			hashSet.Add(taskBaselinesPublisher);
			hashSet.Add(tasksSubmittedPublisher);
			hashSet.Add(tasksSavedPublisher);
			hashSet.Add(assignmentsPublisher);
			hashSet.Add(assignmentCfValuesPublisher);
			hashSet.Add(assignmentsSavedCfValuesPublisher);
			hashSet.Add(assignmentBaselinePublisher);
			hashSet.Add(assignmentsSubmittedPublisher);
			hashSet.Add(assignmentsSavedPublisher);
			hashSet.Add(impactValuePublisher);
			hashSet.Add(lookupTablesPublisher);
			hashSet.Add(lookupTableStructuresPublisher);
			hashSet.Add(lookupTableMasksPublisher);
			hashSet.Add(entityLinksPublisher);
			HashSet<EntityPublisher> hashSet2 = hashSet;
			if (TaskLinkingToPlanDatabaseUpgrade.IsInstalled(base.ProjectServerSqlSessionProvider))
			{
				hashSet2.Add(taskPlanLinksPublisher);
			}
			if (WinProj.TaskBoardSupportEnabled(_context) && BackendContainersDataTransferDatabaseUpgrade.IsInstalled(_context.Dal))
			{
				hashSet2.Add(backendContainersPublisher);
			}
			return hashSet2;
		}
	}

	private ProjectPublisher(IPlatformContext context, Guid projUid, int lastPubRev, int lastSummaryPubRev)
		: base(context, DataStoreEnum.PublishedStore, projUid)
	{
		_lastPublishRevisionCounter = lastPubRev;
		_lastSummaryPublishRevisionCounter = lastSummaryPubRev;
		_context = context;
	}

	public static ProjectPublisher GetInstance(IPlatformContext context, Guid projUid, int lastPubRev, int lastSummaryPubRev)
	{
		return new ProjectPublisher(context, projUid, lastPubRev, lastSummaryPubRev);
	}

	protected override void AddOperationMethodsToBatch()
	{
		_projectDal.PublishProjectsInsert(_batchRequest, _projectUid, _lastPublishRevisionCounter);
		_projectDal.SetPublishStatus(_batchRequest, _projectUid, 1);
		List<EntityPublisher> list = _entityOperations.OrderByDescending((EntityPublisher po) => po.TopologicalOrder).ToList();
		list.Where((EntityPublisher pso) => pso.PublishShadowMethod != null).Apply(delegate(EntityPublisher pso)
		{
			pso.PublishShadowMethod(_batchRequest, _projectUid, pso.ParticipatesInSummaryPublish ? _lastSummaryPublishRevisionCounter : _lastPublishRevisionCounter);
		});
		list.Where((EntityPublisher pso) => pso.PublishDeleteMethod != null).Apply(delegate(EntityPublisher pso)
		{
			pso.PublishDeleteMethod(_batchRequest, _projectUid, pso.ParticipatesInSummaryPublish ? _lastSummaryPublishRevisionCounter : _lastPublishRevisionCounter);
		});
		list.Reverse();
		list.Where((EntityPublisher pso) => pso.PublishInsertMethod != null).Apply(delegate(EntityPublisher pso)
		{
			pso.PublishInsertMethod(_batchRequest, _projectUid, pso.ParticipatesInSummaryPublish ? _lastSummaryPublishRevisionCounter : _lastPublishRevisionCounter);
		});
		list.Where((EntityPublisher pso) => pso.PublishUpdateMethod != null).Apply(delegate(EntityPublisher pso)
		{
			pso.PublishUpdateMethod(_batchRequest, _projectUid, pso.ParticipatesInSummaryPublish ? _lastSummaryPublishRevisionCounter : _lastPublishRevisionCounter);
		});
		_projectDal.ClearPendingPublish(_batchRequest, _projectUid);
	}
}
