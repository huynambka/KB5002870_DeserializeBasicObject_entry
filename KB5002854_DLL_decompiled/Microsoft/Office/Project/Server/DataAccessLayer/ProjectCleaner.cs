using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal sealed class ProjectCleaner : ProjectOperationsManager<EntityCleaner>
{
	private const int publishingStatus = -1;

	private bool _shouldCleanShadowTables;

	private bool _isRepublishing;

	private bool _isRestoring;

	private bool _deletingFromPublishedStore;

	private bool _deletingFromVersionsStore;

	private IPlatformContext _context;

	private EntityCleaner projectCleaner
	{
		get
		{
			if (_isRepublishing)
			{
				return new EntityCleaner(ProjectDatabaseEntity.Project, _projectDal.DeleteProjectShadow, _projectDal.ResetProjectRevisionCounters);
			}
			return new EntityCleaner(ProjectDatabaseEntity.Project, _projectDal.DeleteProjectShadow, _projectDal.DeleteProjects);
		}
	}

	private EntityCleaner frontEndCleaner => new EntityCleaner(ProjectDatabaseEntity.FrontEnd, _projectDal.DeleteProjectFrontEndShadow, _projectDal.DeleteProjectFrontEnd);

	private EntityCleaner localCustomFieldsCleaner => new EntityCleaner(ProjectDatabaseEntity.ProjectCustomField, _projectDal.DeleteProjectCustomFieldsShadow, _projectDal.DeleteProjectCustomFields);

	private EntityCleaner cfValuesCleaner => new EntityCleaner(ProjectDatabaseEntity.ProjectCustomFieldValue, _projectDal.DeleteProjectCustomFieldValuesShadow, _projectDal.DeleteProjectCustomFieldValues);

	private EntityCleaner calendarCleaner => new EntityCleaner(ProjectDatabaseEntity.ProjectCalendar, _projectDal.DeleteProjectCalendarsShadow, _projectDal.DeleteProjectCalendars);

	private EntityCleaner linksCleaner => new EntityCleaner(ProjectDatabaseEntity.ProjectLinks, _projectDal.DeleteProjectLinksShadow, _projectDal.DeleteProjectLinks);

	private EntityCleaner hierarchyCleaner
	{
		get
		{
			if (DeleteHierarchyAndFixProjectTypeDatabaseUpgrade.IsInstalled(_context.Dal) && !KillSwitch.FixSubProjectTypeOnMasterDeleteKillSwitch_IsActivated)
			{
				return new EntityCleaner(ProjectDatabaseEntity.ProjectHierarchy, _projectDal.DeleteProjectHierarchiesShadow, _projectDal.DeleteProjectHierarchies);
			}
			return new EntityCleaner(ProjectDatabaseEntity.ProjectHierarchy, _projectDal.DeleteProjectHierarchiesShadow, _projectDal.DeleteProjectHierarchies_Obsolete);
		}
	}

	private EntityCleaner projResCleaner => new EntityCleaner(ProjectDatabaseEntity.ProjectResource, _projectDal.DeleteProjectResourcesShadow, _projectDal.DeleteProjectResources);

	private EntityCleaner projResCfValuesCleaner => new EntityCleaner(ProjectDatabaseEntity.ProjectResourceCustomFieldValues, _projectDal.DeleteProjectResourceCustomFieldValuesShadow, _projectDal.DeleteProjectResourceCustomFieldValues);

	private EntityCleaner projResBaselinesCleaner => new EntityCleaner(ProjectDatabaseEntity.ProjectResourceBaseline, _projectDal.DeleteProjectResourceBaselinesShadow, _projectDal.DeleteProjectResourceBaselines);

	private EntityCleaner tasksCleaner => new EntityCleaner(ProjectDatabaseEntity.ProjectTask, _projectDal.DeleteProjectTasksShadow, _projectDal.DeleteProjectTasks);

	private EntityCleaner taskCfValuesCleaner => new EntityCleaner(ProjectDatabaseEntity.TaskCustomFieldValues, _projectDal.DeleteProjectTaskCustomFieldValuesShadow, _projectDal.DeleteProjectTaskCustomFieldValues);

	private EntityCleaner taskBaselinesCleaner => new EntityCleaner(ProjectDatabaseEntity.TaskBaseline, _projectDal.DeleteProjectTaskBaselinesShadow, _projectDal.DeleteProjectTaskBaselines);

	private EntityCleaner tasksSubmittedCleaner => new EntityCleaner(ProjectDatabaseEntity.TaskSubmitted, null, _projectDal.DeleteProjectTasksSubmitted);

	private EntityCleaner tasksSavedCleaner => new EntityCleaner(ProjectDatabaseEntity.TaskSaved, null, _projectDal.DeleteProjectTasksSaved);

	private EntityCleaner assignmentsCleaner => new EntityCleaner(ProjectDatabaseEntity.Assignment, _projectDal.DeleteProjectAssignmentsShadow, _projectDal.DeleteProjectAssignments);

	private EntityCleaner assignmentCfValuesCleaner => new EntityCleaner(ProjectDatabaseEntity.AssignmentCustomFieldValues, _projectDal.DeleteProjectAssignmentCustomFieldValuesShadow, _projectDal.DeleteProjectAssignmentCustomFieldValues);

	private EntityCleaner assignmentsSavedCfValuesCleaner => new EntityCleaner(ProjectDatabaseEntity.AssignmentCustomFieldValuesSaved, null, _projectDal.DeleteProjectAssignmentCustomFieldValuesSaved);

	private EntityCleaner assignmentsSubmittedCfValuesCleaner => new EntityCleaner(ProjectDatabaseEntity.AssignmentCustomFieldValuesSubmitted, null, _projectDal.DeleteProjectAssignmentCustomFieldValuesSubmitted);

	private EntityCleaner assignmentBaselineCleaner => new EntityCleaner(ProjectDatabaseEntity.AssignmentBaseline, _projectDal.DeleteProjectAssignmentBaselinesShadow, _projectDal.DeleteProjectAssignmentBaselines);

	private EntityCleaner assignmentsSubmittedCleaner => new EntityCleaner(ProjectDatabaseEntity.AssignmentSubmitted, null, _projectDal.DeleteProjectAssignmentsSubmitted);

	private EntityCleaner assignmentsSavedCleaner => new EntityCleaner(ProjectDatabaseEntity.AssignmentSaved, null, _projectDal.DeleteProjectAssignmentsSaved);

	private EntityCleaner lookupTablesCleaner => new EntityCleaner(ProjectDatabaseEntity.ProjectLookupTable, _projectDal.DeleteProjectLookupTablesShadow, _projectDal.DeleteProjectLookupTables);

	private EntityCleaner lookupTableMasksCleaner => new EntityCleaner(ProjectDatabaseEntity.ProjectLookupTableMask, _projectDal.DeleteProjectLookupTableMasksShadow, _projectDal.DeleteProjectLookupTableMasks);

	private EntityCleaner lookupTableStructuresCleaner => new EntityCleaner(ProjectDatabaseEntity.ProjectLookupTableStructure, _projectDal.DeleteProjectLookupTableStructuresShadow, _projectDal.DeleteProjectLookupTableStructures);

	private EntityCleaner impactValueCleaner => new EntityCleaner(ProjectDatabaseEntity.ProjectImpactValues, null, _projectDal.DeleteProjectImpactValues);

	private EntityCleaner transactionsCleaner => new EntityCleaner(ProjectDatabaseEntity.AssignmentTransactions, null, _projectDal.DeleteProjectAssignmentTransactions);

	private EntityCleaner transactionCommentsCleaner => new EntityCleaner(ProjectDatabaseEntity.AssignmentTransactionsComments, null, _projectDal.DeleteProjectAssignmentTransactionComments);

	private EntityCleaner resourcePlanCleaner => new EntityCleaner(ProjectDatabaseEntity.ResourcePlans, _projectDal.DeleteProjectResourcePlanShadow, _projectDal.DeleteProjectResourcePlan);

	private EntityCleaner resourcePlanAssignmentsCleaner => new EntityCleaner(ProjectDatabaseEntity.ResourcePlanAssignments, _projectDal.DeleteProjectResourcePlanAssignmentsShadow, _projectDal.DeleteProjectResourcePlanAssignments);

	private EntityCleaner resourcePlanAssignmentCustomFieldValuesCleaner => new EntityCleaner(ProjectDatabaseEntity.ResourcePlanAssignmentCustomFieldValues, _projectDal.DeleteProjectResourcePlanCustomFieldValuesShadow, _projectDal.DeleteProjectResourcePlanAssignmentCustomFieldValues);

	private EntityCleaner engagementsCleaner => new EntityCleaner(ProjectDatabaseEntity.Engagements, null, _projectDal.DeleteProjectEngagementSegments);

	private EntityCleaner analysesResultsCleaner => new EntityCleaner(ProjectDatabaseEntity.AnalysesResults, null, _projectDal.DeleteProjectAnalysesResults);

	private EntityCleaner entityLinksCleaner => new EntityCleaner(ProjectDatabaseEntity.EntityLinks, null, _projectDal.DeleteEntityLinksForProjectDelete);

	private EntityCleaner taskPlanLinksCleaner => new EntityCleaner(ProjectDatabaseEntity.TaskPlanLinks, null, _projectDal.DeleteTaskPlanLinksForProjectDelete);

	private EntityCleaner backendContainersCleaner => new EntityCleaner(ProjectDatabaseEntity.BackendContainers, null, _projectDal.DeleteAllBackendContainers);

	protected override IEnumerable<EntityCleaner> _entityOperations
	{
		get
		{
			HashSet<EntityCleaner> hashSet = new HashSet<EntityCleaner>();
			hashSet.Add(projectCleaner);
			hashSet.Add(frontEndCleaner);
			hashSet.Add(localCustomFieldsCleaner);
			hashSet.Add(cfValuesCleaner);
			hashSet.Add(calendarCleaner);
			hashSet.Add(linksCleaner);
			hashSet.Add(projResCleaner);
			hashSet.Add(projResCfValuesCleaner);
			hashSet.Add(projResBaselinesCleaner);
			hashSet.Add(tasksCleaner);
			hashSet.Add(taskCfValuesCleaner);
			hashSet.Add(taskBaselinesCleaner);
			hashSet.Add(assignmentsCleaner);
			hashSet.Add(assignmentCfValuesCleaner);
			hashSet.Add(assignmentBaselineCleaner);
			hashSet.Add(impactValueCleaner);
			hashSet.Add(lookupTablesCleaner);
			hashSet.Add(lookupTableStructuresCleaner);
			hashSet.Add(lookupTableMasksCleaner);
			HashSet<EntityCleaner> hashSet2 = hashSet;
			if (WinProj.TaskBoardSupportEnabled(_context))
			{
				hashSet2.Add(backendContainersCleaner);
			}
			if (_deletingFromPublishedStore)
			{
				hashSet2.UnionWith(new HashSet<EntityCleaner> { tasksSubmittedCleaner, tasksSavedCleaner, assignmentsSubmittedCleaner, assignmentsSavedCleaner, assignmentsSubmittedCfValuesCleaner, assignmentsSavedCfValuesCleaner });
				if (!_isRepublishing)
				{
					hashSet2.UnionWith(new HashSet<EntityCleaner> { transactionsCleaner, transactionCommentsCleaner, engagementsCleaner, analysesResultsCleaner, entityLinksCleaner });
					if (TaskLinkingToPlanDatabaseUpgrade.IsInstalled(base.ProjectServerSqlSessionProvider))
					{
						hashSet2.Add(taskPlanLinksCleaner);
					}
				}
			}
			if (!_isRestoring && !_deletingFromVersionsStore)
			{
				hashSet2.UnionWith(new HashSet<EntityCleaner> { hierarchyCleaner, resourcePlanCleaner, resourcePlanAssignmentsCleaner, resourcePlanAssignmentCustomFieldValuesCleaner });
			}
			return hashSet2;
		}
	}

	private ProjectCleaner(IPlatformContext context, DataStoreEnum dataStore, Guid projUid, bool republishing = false, bool restoring = false)
		: base(context, dataStore, projUid)
	{
		_shouldCleanShadowTables = dataStore == DataStoreEnum.PublishedStore || dataStore == DataStoreEnum.WorkingStore;
		_isRepublishing = republishing;
		_isRestoring = restoring;
		_context = context;
		if (_isRepublishing && dataStore != DataStoreEnum.PublishedStore)
		{
			throw new NotSupportedException("Invalid _dataStore specified for ProjectCleaner. Only the Published store is currently supported if 'republishing' is set to TRUE.");
		}
		if (_isRestoring && dataStore != DataStoreEnum.WorkingStore)
		{
			throw new NotSupportedException("Invalid _dataStore specified for ProjectCleaner. Only the Working store is currently supported if 'restoring' is set to TRUE.");
		}
		_deletingFromPublishedStore = dataStore == DataStoreEnum.PublishedStore;
		_deletingFromVersionsStore = dataStore == DataStoreEnum.VersionsStore;
	}

	public static ProjectCleaner GetInstance(IPlatformContext context, DataStoreEnum dataStore, Guid projUid, bool republishing = false, bool restoring = false)
	{
		return new ProjectCleaner(context, dataStore, projUid, republishing, restoring);
	}

	protected override void AddOperationMethodsToBatch()
	{
		if (_isRepublishing)
		{
			_projectDal.SetPublishStatus(_batchRequest, _projectUid, -1);
		}
		List<EntityCleaner> source = _entityOperations.OrderByDescending((EntityCleaner po) => po.TopologicalOrder).ToList();
		if (_shouldCleanShadowTables)
		{
			source.Where((EntityCleaner pso) => pso.DeleteShadowMethod != null).Apply(delegate(EntityCleaner pso)
			{
				pso.DeleteShadowMethod(_batchRequest, _projectUid);
			});
		}
		source.Where((EntityCleaner pso) => pso.DeleteMethod != null).Apply(delegate(EntityCleaner pso)
		{
			pso.DeleteMethod(_batchRequest, _projectUid);
		});
	}
}
