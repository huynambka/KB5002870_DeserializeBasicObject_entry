using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Services.Protocols;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Internal;

namespace Microsoft.ProjectServer;

internal static class DataSetProvider
{
	internal const int RESOURCE_THRESHOLD = 1000;

	internal const int PROJECT_THRESHOLD = 20;

	internal const int ENGAGEMENT_TIMEPHASED_THRESHOLD = 20;

	internal const int THRESHOLD_BYPASS = -1;

	private static Guid ProjectEntityCustomFieldValuesUseTableRelations_KillSwitch = new Guid("0e530583-b65c-4ca9-bb3f-47b5188c72c2");

	private static string _enterpriseResourcesDataSetCacheKey = typeof(EnterpriseResourceCollection).Name;

	private static string _statusAssignmentsDataSetCacheKey = typeof(StatusAssignmentCollection).Name;

	private static string _resourceEngagementsDataSetCacheKey = typeof(ResourceEngagementCollection).Name;

	private static string _projectEngagementsDataSetCacheKey = typeof(ProjectEngagementCollection).Name;

	private static string _resourceEngagementCommentsDataSetCacheKey = typeof(ResourceEngagementComment).Name;

	private static string _projectEngagementCommentsDataSetCacheKey = typeof(ProjectEngagementComment).Name;

	private static string _engagementUidsRequestingTimephasedCacheKey = typeof(EngagementTimephasedCollection).Name;

	private static string _projectSummaryDraftDataSetCacheKey = $"{typeof(ProjectCollection).Name}_{DataStoreEnum.WorkingStore}";

	private static string _projectSummaryPublishedDataSetCacheKey = $"{typeof(ProjectCollection).Name}_{DataStoreEnum.PublishedStore}";

	private static string _projectEntityLinksDataSetCacheKey = typeof(ProjectEntityLinksCollection).Name;

	private static string _taskEntityLinksDataSetCacheKey = typeof(TaskEntityLinksCollection).Name;

	private static string _taskPlanLinksDataSetCacheKey = typeof(TaskPlanLink).Name;

	private static string _projectDataSetCacheKeyFormatString = "project{0}DataSetCacheKey";

	private static string _workflowDataSetCacheKey = typeof(ProjectWorkflowInstance).Name;

	private static string _enterpriseCustomFields_CacheKey = "EnterpriseCustomFields";

	private static string _enterpriseLookupTables_CacheKey = "EnterpriseLookupTables";

	private static string _localLookupTables_Draft_Dataset_CacheKey = "LocalLookupTables_Draft";

	private static string _localLookupTables_Published_Dataset_CacheKey = "LocalLookupTables_Published";

	private static string _localCustomFields_Draft_Dataset_CacheKey = "LocalCustomFields_Draft";

	private static string _localCustomFields_Published_Dataset_CacheKey = "LocalCustomFields_Published";

	private static string _userPermissionDataSetCacheKey = "UserPermissions";

	internal static Dictionary<string, ISet<string>> _dependentCacheEntries = new Dictionary<string, ISet<string>>
	{
		{
			_projectSummaryPublishedDataSetCacheKey,
			new HashSet<string>
			{
				string.Format(_projectDataSetCacheKeyFormatString, DataStoreEnum.PublishedStore),
				_projectEntityLinksDataSetCacheKey,
				_taskEntityLinksDataSetCacheKey,
				_taskPlanLinksDataSetCacheKey,
				_projectEngagementsDataSetCacheKey,
				_localCustomFields_Published_Dataset_CacheKey,
				_localLookupTables_Published_Dataset_CacheKey,
				_userPermissionDataSetCacheKey,
				_workflowDataSetCacheKey
			}
		},
		{
			_projectSummaryDraftDataSetCacheKey,
			new HashSet<string>
			{
				string.Format(_projectDataSetCacheKeyFormatString, DataStoreEnum.WorkingStore),
				_localCustomFields_Draft_Dataset_CacheKey,
				_localLookupTables_Draft_Dataset_CacheKey,
				_userPermissionDataSetCacheKey
			}
		},
		{
			string.Format(_projectDataSetCacheKeyFormatString, DataStoreEnum.PublishedStore),
			new HashSet<string> { _taskEntityLinksDataSetCacheKey, _taskPlanLinksDataSetCacheKey }
		},
		{
			_enterpriseResourcesDataSetCacheKey,
			new HashSet<string> { _statusAssignmentsDataSetCacheKey, _resourceEngagementsDataSetCacheKey, _userPermissionDataSetCacheKey }
		},
		{
			_resourceEngagementsDataSetCacheKey,
			new HashSet<string> { _resourceEngagementCommentsDataSetCacheKey }
		},
		{
			_projectEngagementsDataSetCacheKey,
			new HashSet<string> { _projectEngagementCommentsDataSetCacheKey }
		}
	};

	internal static void DeleteEntriesFromCacheByKeys(params string[] keys)
	{
		foreach (string key in keys)
		{
			PJClientCallableContext.Cache.Remove(key);
			DeleteDependentEntriesFromCacheByParentKey(key);
		}
	}

	private static void DeleteDependentEntriesFromCacheByParentKey(string key)
	{
		if (_dependentCacheEntries.TryGetValue(key, out var value) && value.Any())
		{
			DeleteEntriesFromCacheByKeys(value.ToArray());
		}
	}

	private static Guid[] GetResourceIdsAndEnforceThreshold(int thresholdNumber)
	{
		Guid[] array = (PJClientCallableContext.Cache[_enterpriseResourcesDataSetCacheKey] as ResourceDataSet).Resources.Rows.OfType<ResourceDataSet.ResourcesRow>().ToSet((ResourceDataSet.ResourcesRow row) => row.RES_UID).ToArray();
		if (array.Length > 1000)
		{
			throw new PJClientCallableException($"Too many resources: {array.Length}. You cannot load dependent objects for more than {thresholdNumber} resources. Use a filter to restrict your query.");
		}
		return array;
	}

	internal static StatusingDataSet ReadStatusForResource(Guid guid, PSI psi)
	{
		StatusingDataSet ds = ReadAndCacheStatusForAllResources(psi);
		return GetStatusForAResource(guid, ds);
	}

	private static StatusingDataSet ReadAndCacheStatusForAllResources(PSI psi)
	{
		StatusingDataSet statusingDataSet = PJClientCallableContext.Cache[_statusAssignmentsDataSetCacheKey] as StatusingDataSet;
		if (statusingDataSet == null)
		{
			Guid[] resourceIdsAndEnforceThreshold = GetResourceIdsAndEnforceThreshold(1000);
			statusingDataSet = psi.CSOMWebService.ReadStatusForResources(resourceIdsAndEnforceThreshold);
			PJClientCallableContext.Cache.Add(_statusAssignmentsDataSetCacheKey, statusingDataSet);
		}
		return statusingDataSet;
	}

	private static StatusingDataSet GetStatusForAResource(Guid guid, StatusingDataSet ds)
	{
		StatusingDataSet result = ds.Clone() as StatusingDataSet;
		try
		{
			(from r in ds.Assignments.OfType<StatusingDataSet.AssignmentsRow>()
				where r.RES_UID == guid
				select r).Apply(delegate(StatusingDataSet.AssignmentsRow row)
			{
				result.Assignments.ImportRow(row);
				result.Tasks.ImportRow(ds.Tasks.FindByPROJ_UIDTASK_UID(row.PROJ_UID, row.TASK_UID));
			});
			result.AcceptChanges();
		}
		catch (ConstraintException ex)
		{
			ULS.SendExceptionTag(17659741u, ULSCat.msoulscat_PS_ProjectStatus, ex);
			throw;
		}
		return result;
	}

	internal static EngagementDataSet ReadEngagementsForResource(Guid resId, PSI psi)
	{
		EngagementDataSet eds = ReadAndCacheEngagementsForAllResources(psi);
		return GetEngagementsForAResource(resId, eds);
	}

	private static EngagementDataSet ReadAndCacheEngagementsForAllResources(PSI psi)
	{
		EngagementDataSet engagementDataSet = PJClientCallableContext.Cache[_resourceEngagementsDataSetCacheKey] as EngagementDataSet;
		if (engagementDataSet == null)
		{
			Guid[] resourceIdsAndEnforceThreshold = GetResourceIdsAndEnforceThreshold(1000);
			engagementDataSet = psi.CSOMWebService.ReadEngagementMetadataForResources(resourceIdsAndEnforceThreshold);
			PJClientCallableContext.Cache.Add(_resourceEngagementsDataSetCacheKey, engagementDataSet);
		}
		return engagementDataSet;
	}

	private static EngagementDataSet GetEngagementsForAResource(Guid resId, EngagementDataSet eds)
	{
		return GetEngagementsByMatchingPredicate((EngagementDataSet.EngagementsRow egmt) => egmt.RES_UID == resId, eds);
	}

	internal static EngagementDataSet ReadEngagementsForProject(Guid projId, PSI psi)
	{
		EngagementDataSet eds = ReadAndCacheEngagementsForAllProjects(psi);
		return GetEngagementsForAProject(projId, eds);
	}

	private static EngagementDataSet ReadAndCacheEngagementsForAllProjects(PSI psi)
	{
		EngagementDataSet engagementDataSet = PJClientCallableContext.Cache[_projectEngagementsDataSetCacheKey] as EngagementDataSet;
		if (engagementDataSet == null)
		{
			Guid[] projectIdsAndEnforceThreshold = GetProjectIdsAndEnforceThreshold(DataStoreEnum.WorkingStore, 20);
			engagementDataSet = psi.CSOMWebService.ReadEngagementMetadataForProjects(projectIdsAndEnforceThreshold);
			PJClientCallableContext.Cache.Add(_projectEngagementsDataSetCacheKey, engagementDataSet);
		}
		return engagementDataSet;
	}

	private static EngagementDataSet GetEngagementsForAProject(Guid projId, EngagementDataSet eds)
	{
		return GetEngagementsByMatchingPredicate((EngagementDataSet.EngagementsRow egmt) => egmt.PROJ_UID == projId, eds);
	}

	private static EngagementDataSet GetEngagementsByMatchingPredicate(Func<EngagementDataSet.EngagementsRow, bool> match, EngagementDataSet eds)
	{
		EngagementDataSet result = eds.Clone() as EngagementDataSet;
		try
		{
			(from egmtRow in eds.Engagements.OfType<EngagementDataSet.EngagementsRow>()
				where match(egmtRow)
				select egmtRow).Apply(delegate(EngagementDataSet.EngagementsRow egmtRow)
			{
				result.Engagements.ImportRow(egmtRow);
				egmtRow.GetEngagementCommentsRows().Apply(delegate(EngagementDataSet.EngagementCommentsRow commentRow)
				{
					result.EngagementComments.ImportRow(commentRow);
				});
			});
			result.AcceptChanges();
		}
		catch (ConstraintException ex)
		{
			ULS.SendExceptionTag(19142478u, ULSCat.msoulscat_PS_Engagements, ex);
			throw;
		}
		return result;
	}

	internal static EngagementDataSet ReadCommentsForResourceEngagement(Guid egmtUid, PSI psi)
	{
		EngagementDataSet ds = ReadAndCacheCommentsForEngagements(_resourceEngagementsDataSetCacheKey, _resourceEngagementCommentsDataSetCacheKey, psi);
		return GetCommentsForAnEngagement(egmtUid, ds);
	}

	internal static EngagementDataSet ReadCommentsForProjectEngagement(Guid egmtUid, PSI psi)
	{
		EngagementDataSet ds = ReadAndCacheCommentsForEngagements(_projectEngagementsDataSetCacheKey, _projectEngagementCommentsDataSetCacheKey, psi);
		return GetCommentsForAnEngagement(egmtUid, ds);
	}

	internal static EngagementDataSet ReadTimephasedDataForEngagements(Guid[] egmtUids, DateTime rangeStart, DateTime rangeEng, TimeScaleClass.TimeScale timescale, ResourceEngagements.Status[] contourTypes, PSI psi)
	{
		HashSet<Guid> hashSet = PJClientCallableContext.Cache[_engagementUidsRequestingTimephasedCacheKey] as HashSet<Guid>;
		if (hashSet == null)
		{
			hashSet = new HashSet<Guid>();
			PJClientCallableContext.Cache[_engagementUidsRequestingTimephasedCacheKey] = hashSet;
		}
		foreach (Guid item in egmtUids)
		{
			hashSet.Add(item);
		}
		if (hashSet.Count > 20)
		{
			throw new PJClientCallableException($"Timephased data requested for too many engagements: {hashSet.Count}. You cannot request timephased data for more than {20} engagements in a single request. Use multiple requests to retrieve this data.");
		}
		return psi.CSOMWebService.ReadTimephasedDataForEngagements(egmtUids, rangeStart, rangeEng, timescale, contourTypes);
	}

	private static EngagementDataSet ReadAndCacheCommentsForEngagements(string engagementCacheKey, string commentCacheKey, PSI psi)
	{
		EngagementDataSet engagementDataSet = PJClientCallableContext.Cache[engagementCacheKey] as EngagementDataSet;
		if (PJClientCallableContext.Cache[commentCacheKey] == null)
		{
			Guid[] engagementUIDs = engagementDataSet.Engagements.OfType<EngagementDataSet.EngagementsRow>().ToSet((EngagementDataSet.EngagementsRow egmt) => egmt.EGMT_UID).ToArray();
			EngagementDataSet engagementDataSet2 = psi.CSOMWebService.ReadCommentsForEngagements(engagementUIDs);
			engagementDataSet.EngagementComments.Merge(engagementDataSet2.EngagementComments);
			PJClientCallableContext.Cache[engagementCacheKey] = engagementDataSet;
			PJClientCallableContext.Cache[commentCacheKey] = new object();
		}
		return engagementDataSet;
	}

	private static EngagementDataSet GetCommentsForAnEngagement(Guid egmtUid, EngagementDataSet ds)
	{
		EngagementDataSet result = ds.Clone() as EngagementDataSet;
		EngagementDataSet.EngagementsRow engagementsRow = ds.Engagements.FindByEGMT_UID(egmtUid);
		result.Engagements.ImportRow(engagementsRow);
		engagementsRow.GetEngagementCommentsRows().Apply(delegate(EngagementDataSet.EngagementCommentsRow commentRow)
		{
			result.EngagementComments.ImportRow(commentRow);
		});
		result.AcceptChanges();
		return result;
	}

	internal static EntityLinksDataSet ReadEntityLinksForProject(Guid guid, PSI psi)
	{
		EntityLinksDataSet entityLinksDataSet = PJClientCallableContext.Cache[_projectEntityLinksDataSetCacheKey] as EntityLinksDataSet;
		if (entityLinksDataSet == null)
		{
			entityLinksDataSet = ReadAndCacheEntityLinksForAllProjects(psi);
			PJClientCallableContext.Cache.Add(_projectEntityLinksDataSetCacheKey, entityLinksDataSet);
		}
		return GetEntityLinksForAnEntity(guid, entityLinksDataSet);
	}

	private static EntityLinksDataSet ReadAndCacheEntityLinksForAllProjects(PSI psi)
	{
		Guid[] projectIdsAndEnforceThreshold = GetProjectIdsAndEnforceThreshold(DataStoreEnum.PublishedStore, 20);
		return psi.CSOMWebService.ReadEntityLinksForEntities(projectIdsAndEnforceThreshold);
	}

	private static EntityLinksDataSet GetEntityLinksForAnEntity(Guid guid, EntityLinksDataSet ds)
	{
		EntityLinksDataSet resultDS = new EntityLinksDataSet();
		(from row in ds.EntityLinks.OfType<EntityLinksDataSet.EntityLinksRow>()
			where row.ENTITY_UID == guid
			select row).Apply(delegate(EntityLinksDataSet.EntityLinksRow row)
		{
			resultDS.EntityLinks.ImportRow(row);
		});
		resultDS.AcceptChanges();
		return resultDS;
	}

	internal static EntityLinksDataSet ReadEntityLinksForTask(Guid guid, PSI psi)
	{
		EntityLinksDataSet entityLinksDataSet = PJClientCallableContext.Cache[_taskEntityLinksDataSetCacheKey] as EntityLinksDataSet;
		if (entityLinksDataSet == null)
		{
			entityLinksDataSet = ReadAndCacheEntityLinksForAllTasksInAllProjects(psi);
			PJClientCallableContext.Cache.Add(_taskEntityLinksDataSetCacheKey, entityLinksDataSet);
		}
		return GetEntityLinksForAnEntity(guid, entityLinksDataSet);
	}

	private static EntityLinksDataSet ReadAndCacheEntityLinksForAllTasksInAllProjects(PSI psi)
	{
		Guid[] projectIdsAndEnforceThreshold = GetProjectIdsAndEnforceThreshold(DataStoreEnum.PublishedStore, 20);
		Guid[] entityUids = projectIdsAndEnforceThreshold.SelectMany((Guid projId) => from task in ProjectReadProject(psi, projId, DataStoreEnum.PublishedStore).Task.OfType<ProjectDataSet.TaskRow>()
			select task.TASK_UID).ToArray();
		return psi.CSOMWebService.ReadEntityLinksForEntities(entityUids);
	}

	internal static ResourceDataSet ReadResources(PSI psi, string filterXml)
	{
		ResourceDataSet resourceDataSet = InitResourceDataset(psi, filterXml);
		DeleteDependentEntriesFromCacheByParentKey(_enterpriseResourcesDataSetCacheKey);
		if (!(PJClientCallableContext.Cache[_enterpriseResourcesDataSetCacheKey] is ResourceDataSet resourceDataSet2))
		{
			PJClientCallableContext.Cache.Add(_enterpriseResourcesDataSetCacheKey, resourceDataSet);
		}
		else
		{
			resourceDataSet2.Merge(resourceDataSet);
			PJClientCallableContext.Cache[_enterpriseResourcesDataSetCacheKey] = resourceDataSet2;
		}
		return resourceDataSet;
	}

	internal static bool ReadResourceByLoginName(PSI psi, string loginName, Guid projectId, out ResourceDataSet result)
	{
		result = null;
		bool result2 = false;
		try
		{
			result2 = psi.CSOMWebService.ReadResourceByLoginName(loginName, projectId, out result);
		}
		catch (PJClientCallableException ex)
		{
			PSErrorID pSErrorCode = (PSErrorID)ex.PSErrorCode;
			if (pSErrorCode != PSErrorID.GeneralSecurityAccessDenied)
			{
				throw;
			}
		}
		return result2;
	}

	private static ResourceDataSet InitResourceDataset(PSI psi, string filterXML)
	{
		ResourceDataSet resourceDataSet = new ResourceDataSet();
		try
		{
			ResourceDataSet dataSet = psi.CSOMWebService.ReadResourcesByProjectUidList(new Guid[0], filterXML);
			resourceDataSet.Merge(dataSet);
		}
		catch (PJClientCallableException ex)
		{
			PSErrorID pSErrorCode = (PSErrorID)ex.PSErrorCode;
			if (pSErrorCode != PSErrorID.GeneralSecurityAccessDenied)
			{
				throw;
			}
		}
		return resourceDataSet;
	}

	internal static ResourceDataSet ReadUserAccounts(PSI psi)
	{
		List<string> list = new List<string>();
		list.Add("RES_UID");
		list.Add("RES_TYPE");
		list.Add("WRES_ACCOUNT");
		List<string> resourceFields = list;
		Filter filter = FilterTemplateForResourceSummaryFields.CreateFilter(resourceFields);
		return psi.CSOMWebService.ReadResourcesByProjectUidList(new Guid[0], filter.GetXml());
	}

	internal static void ProjectReadProjectSummariesWithFilter(PSI psi, out ProjectDataSet draftProjects, out ProjectDataSet publishedProjects, Guid[] projects, Microsoft.Office.Project.Server.Library.Project.ProjectType[] _validProjectTypes, string filterXML)
	{
		ProjectDataSet projectDataSet = PJClientCallableContext.Cache[_projectSummaryDraftDataSetCacheKey] as ProjectDataSet;
		ProjectDataSet projectDataSet2 = PJClientCallableContext.Cache[_projectSummaryPublishedDataSetCacheKey] as ProjectDataSet;
		psi.CSOMWebService.ProjectReadProjectSummariesWithFilter(out draftProjects, out publishedProjects, projects, _validProjectTypes, new DataStoreEnum[2]
		{
			DataStoreEnum.WorkingStore,
			DataStoreEnum.PublishedStore
		}, filterXML);
		if (projectDataSet == null || projectDataSet2 == null)
		{
			PJClientCallableContext.Cache[_projectSummaryDraftDataSetCacheKey] = draftProjects;
			PJClientCallableContext.Cache[_projectSummaryPublishedDataSetCacheKey] = publishedProjects;
			return;
		}
		projectDataSet.Merge(draftProjects);
		projectDataSet2.Merge(publishedProjects);
		PJClientCallableContext.Cache[_projectSummaryDraftDataSetCacheKey] = projectDataSet;
		PJClientCallableContext.Cache[_projectSummaryPublishedDataSetCacheKey] = projectDataSet2;
		DeleteDependentEntriesFromCacheByParentKey(_projectSummaryPublishedDataSetCacheKey);
		DeleteDependentEntriesFromCacheByParentKey(_projectSummaryDraftDataSetCacheKey);
	}

	internal static ProjectDataSet ProjectReadProject(PSI psi, Guid projectId, DataStoreEnum dataStore)
	{
		ProjectDataSet dataSet = ReadAndCacheProjectDataSet(projectId, psi, dataStore);
		return dataSet.ExtractSingleProject(projectId);
	}

	private static Guid[] GetProjectIdsAndEnforceThreshold(DataStoreEnum dataStore, int thresholdNumber)
	{
		string empty = string.Empty;
		empty = dataStore switch
		{
			DataStoreEnum.WorkingStore => _projectSummaryDraftDataSetCacheKey, 
			DataStoreEnum.PublishedStore => _projectSummaryPublishedDataSetCacheKey, 
			_ => throw new ArgumentException("Invalid DataStore. Only Working and Published are supported"), 
		};
		Guid[] array = ((!(PJClientCallableContext.Cache[empty] is ProjectDataSet projectDataSet)) ? new Guid[0] : projectDataSet.Project.OfType<ProjectDataSet.ProjectRow>().ToSet((ProjectDataSet.ProjectRow row) => row.PROJ_UID).ToArray());
		if (thresholdNumber == -1)
		{
			ULS.SendTraceTag(25236231u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Bypassing threshold check for {0} projects.", array.Length);
		}
		else if (array.Length > thresholdNumber)
		{
			throw new PJClientCallableException($"Too many projects: {array.Length}. You cannot load dependent objects for more than {thresholdNumber} projects. Use a filter to restrict your query.");
		}
		return array;
	}

	private static ProjectDataSet ReadAndCacheProjectDataSet(Guid projectId, PSI psi, DataStoreEnum dataStore)
	{
		string key = string.Format(_projectDataSetCacheKeyFormatString, dataStore);
		ProjectDataSet projectDataSet = PJClientCallableContext.Cache[key] as ProjectDataSet;
		if (projectDataSet == null || projectDataSet.Project.FindByPROJ_UID(projectId) == null)
		{
			Guid[] projectIdsAndEnforceThreshold = GetProjectIdsAndEnforceThreshold(dataStore, 20);
			projectDataSet = psi.CSOMWebService.ProjectReadProjects(projectIdsAndEnforceThreshold, dataStore);
			if (!SPKillSwitch.IsActivated(ProjectEntityCustomFieldValuesUseTableRelations_KillSwitch, "1/12/2017", ""))
			{
				projectDataSet.EnsureCustomFieldDataRelationships();
			}
			PJClientCallableContext.Cache[key] = projectDataSet;
		}
		return projectDataSet;
	}

	private static void CopyDataTable(DataTable source, DataTable destination)
	{
		destination.BeginLoadData();
		foreach (DataRow row in source.Rows)
		{
			DataRow dataRow2 = destination.NewRow();
			foreach (DataColumn column in destination.Columns)
			{
				if (source.Columns.Contains(column.ColumnName) && row[column.ColumnName] != DBNull.Value)
				{
					dataRow2[column] = row[column.ColumnName];
				}
			}
			destination.Rows.Add(dataRow2);
		}
		destination.EndLoadData();
	}

	internal static CustomFieldDataSet GetEnterpriseCustomFieldDefinitions(PSI psi)
	{
		CustomFieldDataSet customFieldDataSet = PJClientCallableContext.Cache[_enterpriseCustomFields_CacheKey] as CustomFieldDataSet;
		if (customFieldDataSet == null)
		{
			customFieldDataSet = psi.CSOMWebService.ReadCustomFieldsByProjectUidList(new Guid[0]);
			customFieldDataSet.Merge(psi.CSOMWebService.ReadCustomFieldsByResoucesResCanView());
			PJClientCallableContext.Cache[_enterpriseCustomFields_CacheKey] = customFieldDataSet;
		}
		return customFieldDataSet;
	}

	internal static LookupTableDataSet GetEnterpriseLookupTableDefinitions(PSI psi, int lcid)
	{
		LookupTableDataSet lookupTableDataSet = PJClientCallableContext.Cache[_enterpriseLookupTables_CacheKey] as LookupTableDataSet;
		if (lookupTableDataSet == null)
		{
			lookupTableDataSet = psi.CSOMWebService.ReadLookupTablesByProjectUidList(new Guid[0], lcid);
			lookupTableDataSet.Merge(psi.CSOMWebService.ReadLookupTablesByResourcesResCanView(lcid));
			PJClientCallableContext.Cache[_enterpriseLookupTables_CacheKey] = lookupTableDataSet;
		}
		return lookupTableDataSet;
	}

	internal static LookupTableDataSet ReadLocalLookupTableDefinitionsForProject(PSI psi, Guid projectUid, bool isDraftProject)
	{
		LocalLookupTableDataSet multipleProjects = ReadAndCacheLocalLookupTableDefinitionsForAllProjects(psi, isDraftProject);
		LocalLookupTableDataSet localLookupTableDataSet = multipleProjects.ExtractSingleProject(projectUid);
		LookupTableDataSet lookupTableDataSet = new LookupTableDataSet();
		DataColumn dataColumn = new DataColumn("LT_NAME", typeof(string));
		dataColumn.DefaultValue = string.Empty;
		localLookupTableDataSet.LookupTables.Columns.Add(dataColumn);
		CopyDataTable(localLookupTableDataSet.LookupTables, lookupTableDataSet.LookupTables);
		CopyDataTable(localLookupTableDataSet.LookupTableMasks, lookupTableDataSet.LookupTableMasks);
		CopyDataTable(localLookupTableDataSet.LookupTableTrees, lookupTableDataSet.LookupTableTrees);
		return lookupTableDataSet;
	}

	internal static LocalLookupTableDataSet ReadAndCacheLocalLookupTableDefinitionsForAllProjects(PSI psi, bool isDraftProject)
	{
		string key = (isDraftProject ? _localLookupTables_Draft_Dataset_CacheKey : _localLookupTables_Published_Dataset_CacheKey);
		LocalLookupTableDataSet localLookupTableDataSet = PJClientCallableContext.Cache[key] as LocalLookupTableDataSet;
		if (localLookupTableDataSet == null)
		{
			DataStoreEnum dataStore = ((!isDraftProject) ? DataStoreEnum.PublishedStore : DataStoreEnum.WorkingStore);
			Guid[] projectIdsAndEnforceThreshold = GetProjectIdsAndEnforceThreshold(dataStore, 20);
			localLookupTableDataSet = psi.CSOMWebService.ReadLocalLookupTables(projectIdsAndEnforceThreshold, dataStore);
			PJClientCallableContext.Cache[key] = localLookupTableDataSet;
		}
		return localLookupTableDataSet;
	}

	internal static CustomFieldDataSet ReadLocalCustomFieldDefinitionsForProject(PSI psi, Guid projectUid, bool isDraftProject)
	{
		LocalCustomFieldDataSet multipleProjects = ReadAndCacheLocalCustomFieldDefinitionsForAllProjects(psi, isDraftProject);
		LocalCustomFieldDataSet localCustomFieldDataSet = multipleProjects.ExtractSingleProject(projectUid);
		CustomFieldDataSet customFieldDataSet = new CustomFieldDataSet();
		CopyDataTable(localCustomFieldDataSet.CustomFields, customFieldDataSet.CustomFields);
		return customFieldDataSet;
	}

	internal static LocalCustomFieldDataSet ReadAndCacheLocalCustomFieldDefinitionsForAllProjects(PSI psi, bool isDraftProject)
	{
		string key = (isDraftProject ? _localCustomFields_Draft_Dataset_CacheKey : _localCustomFields_Published_Dataset_CacheKey);
		LocalCustomFieldDataSet localCustomFieldDataSet = PJClientCallableContext.Cache[key] as LocalCustomFieldDataSet;
		if (localCustomFieldDataSet == null)
		{
			DataStoreEnum dataStore = ((!isDraftProject) ? DataStoreEnum.PublishedStore : DataStoreEnum.WorkingStore);
			Guid[] projectIdsAndEnforceThreshold = GetProjectIdsAndEnforceThreshold(dataStore, 20);
			localCustomFieldDataSet = psi.CSOMWebService.ReadLocalCustomFieldDefinitions(projectIdsAndEnforceThreshold, dataStore);
			PJClientCallableContext.Cache[key] = localCustomFieldDataSet;
		}
		return localCustomFieldDataSet;
	}

	internal static TaskPlanLinksDataSet ReadTaskPlanLinksByTaskUid(Guid taskUid, PSI psi)
	{
		TaskPlanLinksDataSet taskPlanLinksDataSet = PJClientCallableContext.Cache[_taskPlanLinksDataSetCacheKey] as TaskPlanLinksDataSet;
		if (taskPlanLinksDataSet == null)
		{
			taskPlanLinksDataSet = ReadAndCacheTaskPlanLinksForAllTasksInAllProjects(psi);
			PJClientCallableContext.Cache.Add(_taskPlanLinksDataSetCacheKey, taskPlanLinksDataSet);
		}
		TaskPlanLinksDataSet resultDS = new TaskPlanLinksDataSet();
		(from row in taskPlanLinksDataSet.TaskPlanLinks.OfType<TaskPlanLinksDataSet.TaskPlanLinksRow>()
			where row.TASK_UID == taskUid
			select row).Apply(delegate(TaskPlanLinksDataSet.TaskPlanLinksRow row)
		{
			resultDS.TaskPlanLinks.ImportRow(row);
		});
		resultDS.AcceptChanges();
		return resultDS;
	}

	private static TaskPlanLinksDataSet ReadAndCacheTaskPlanLinksForAllTasksInAllProjects(PSI psi)
	{
		Guid[] projectIdsAndEnforceThreshold = GetProjectIdsAndEnforceThreshold(DataStoreEnum.PublishedStore, 20);
		return psi.CSOMWebService.ReadTaskPlanLinksByProjectUids(projectIdsAndEnforceThreshold);
	}

	internal static PermissionBitmask ReadPermissions(PermissionMapping.PermissionType type, Guid objectId)
	{
		IDictionary<Guid, PermissionBitmask> dictionary = PJClientCallableContext.Cache[_userPermissionDataSetCacheKey] as Dictionary<Guid, PermissionBitmask>;
		ISet<Guid> set = new HashSet<Guid>();
		if (dictionary == null)
		{
			dictionary = new Dictionary<Guid, PermissionBitmask>();
		}
		if (!dictionary.ContainsKey(objectId))
		{
			switch (type)
			{
			case PermissionMapping.PermissionType.Global:
				dictionary.Add(Guid.Empty, PJClientCallableContext.PJContext.Security.GetGlobalPermissions());
				break;
			case PermissionMapping.PermissionType.Project:
			{
				set = GetProjectIdsAndEnforceThreshold(DataStoreEnum.PublishedStore, 20).ToSet();
				IDictionary<Guid, PermissionBitmask> projectsPermissions = PJClientCallableContext.PJContext.Security.GetProjectPermissions(set);
				dictionary = projectsPermissions.Concat(dictionary.Where((KeyValuePair<Guid, PermissionBitmask> x) => !projectsPermissions.Keys.Contains(x.Key))).ToDictionary((KeyValuePair<Guid, PermissionBitmask> kvp) => kvp.Key, (KeyValuePair<Guid, PermissionBitmask> kvp) => kvp.Value);
				break;
			}
			case PermissionMapping.PermissionType.Resource:
			{
				set = GetResourceIdsAndEnforceThreshold(1000).ToSet();
				IDictionary<Guid, PermissionBitmask> resourcesPermissions = PJClientCallableContext.PJContext.Security.GetResourcePermissions(set);
				dictionary = resourcesPermissions.Concat(dictionary.Where((KeyValuePair<Guid, PermissionBitmask> x) => !resourcesPermissions.Keys.Contains(x.Key))).ToDictionary((KeyValuePair<Guid, PermissionBitmask> kvp) => kvp.Key, (KeyValuePair<Guid, PermissionBitmask> kvp) => kvp.Value);
				break;
			}
			default:
				throw new ArgumentException("Invalid permission type.");
			}
		}
		PJClientCallableContext.Cache[_userPermissionDataSetCacheKey] = dictionary;
		return dictionary[objectId];
	}

	internal static WorkflowDataSet ReadWorkflowInstancesForFilter(PSI psi, Filter filter)
	{
		WorkflowDataSet workflowDataSet = PJClientCallableContext.Cache[_workflowDataSetCacheKey] as WorkflowDataSet;
		WorkflowDataSet workflowDataSet2 = ReadWorkflowDataAndHandleNotSupportedException(() => psi.CSOMWebService.ReadWorkflowInstancesWithFilter(filter.GetXml()));
		if (workflowDataSet == null)
		{
			PJClientCallableContext.Cache.Add(_workflowDataSetCacheKey, workflowDataSet2);
			workflowDataSet = workflowDataSet2;
		}
		else
		{
			workflowDataSet.Merge(workflowDataSet2);
			PJClientCallableContext.Cache[_workflowDataSetCacheKey] = workflowDataSet;
		}
		return workflowDataSet;
	}

	internal static WorkflowDataSet ReadWorkflowInstancesForProjects(PSI psi, Guid[] projIds)
	{
		if (projIds == null)
		{
			projIds = GetProjectIdsAndEnforceThreshold(DataStoreEnum.PublishedStore, -1).Concat(GetProjectIdsAndEnforceThreshold(DataStoreEnum.WorkingStore, -1)).Distinct().ToArray();
		}
		if (projIds.Length > 20)
		{
			ULS.SendTraceTag(25236232u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "CSOM DataSetProvider threshold bypass: Reading workflow instances for {0} projects.", projIds.Length);
		}
		WorkflowDataSet workflowDataSet = PJClientCallableContext.Cache[_workflowDataSetCacheKey] as WorkflowDataSet;
		WorkflowDataSet workflowDataSet2 = ReadWorkflowDataAndHandleNotSupportedException(() => psi.CSOMWebService.ReadWorkflowInstancesForProjects(projIds));
		if (workflowDataSet == null)
		{
			PJClientCallableContext.Cache.Add(_workflowDataSetCacheKey, workflowDataSet2);
			workflowDataSet = workflowDataSet2;
		}
		else
		{
			workflowDataSet.Merge(workflowDataSet2);
			PJClientCallableContext.Cache[_workflowDataSetCacheKey] = workflowDataSet;
		}
		return workflowDataSet2;
	}

	private static WorkflowDataSet ReadWorkflowDataAndHandleNotSupportedException(Func<WorkflowDataSet> delegateFunc)
	{
		try
		{
			return delegateFunc();
		}
		catch (SoapException ex)
		{
			PSClientError pSClientError = new PSClientError(ex);
			PSErrorInfo pSErrorInfo = pSClientError.GetAllErrors().FirstOrDefault();
			if (pSErrorInfo != null && pSErrorInfo.ErrorAttributes.Length > 0 && pSErrorInfo.ErrorAttributes[0].StartsWith("System.NotSupportedException", StringComparison.OrdinalIgnoreCase))
			{
				throw new PJClientCallableException(pSErrorInfo.ErrId, "The API for reading Workflow Instances is not supported on this site.");
			}
			throw ex;
		}
	}
}
