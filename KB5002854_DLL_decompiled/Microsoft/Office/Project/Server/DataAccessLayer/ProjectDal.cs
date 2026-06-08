using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.Caching;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.SvrDataEdit;
using Microsoft.SqlServer.Server;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class ProjectDal : ProjectDalBase
{
	private class PrimaryKeyInfo
	{
		public string SqlName;

		public Guid Value;

		public int Ordinal;

		public PrimaryKeyInfo(string sqlName, Guid value, int ordinal)
		{
			SqlName = sqlName;
			Value = value;
			Ordinal = ordinal;
		}

		public static bool Contains(PrimaryKeyInfo[] info, int ordinal)
		{
			for (int i = 0; i < info.Length; i++)
			{
				if (info[i].Ordinal == ordinal)
				{
					return true;
				}
			}
			return false;
		}
	}

	private class AttributeCommon
	{
		public string SqlName;

		public SchedulingDataTypes Type;

		public long Property;

		public MspConversionType MspConversionType;

		public AttributeCommon(string sqlName)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			SqlName = sqlName;
			MspConversionType = (MspConversionType)0;
		}

		public AttributeCommon(string sqlName, SchedulingDataTypes type, long property, MspConversionType mspConversionType, MspFieldTypes mspFieldTypes)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			SqlName = sqlName;
			Type = type;
			Property = property;
			MspConversionType = mspConversionType;
		}
	}

	private class AttributeInfo
	{
		public AttributeCommon[] Attribute;

		public PropertyInfo[] Property;

		public AttributeInfo(Schema schema, SchedulingDataTypes type, int ordinalCount)
		{
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			Attribute = new AttributeCommon[ordinalCount];
			Property = new PropertyInfo[ordinalCount];
			for (int i = 0; i < ordinalCount; i++)
			{
				SchedulingDataAttribute val = schema.Attribute(type, i);
				Attribute[i] = new AttributeCommon(val.SqlName, val.Type, val.Property, val.MspConversionType, val.MspFieldTypes);
				Property[i] = schema.Property(type, val.Name);
			}
		}

		public AttributeInfo(Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Schema schema, NodeConsistencyDataTypes type, int ordinalCount)
		{
			Attribute = new AttributeCommon[ordinalCount];
			Property = new PropertyInfo[ordinalCount];
			for (int i = 0; i < ordinalCount; i++)
			{
				NodeConsistencyDataAttribute nodeConsistencyDataAttribute = schema.Attribute(type, i);
				Attribute[i] = new AttributeCommon(nodeConsistencyDataAttribute.SqlName);
				Property[i] = schema.Property(type, nodeConsistencyDataAttribute.Name);
			}
		}
	}

	private class ProjectDalLocal
	{
		private Schema _schema;

		private Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Schema _schemaNC;

		private DateTime _sqlNow;

		private bool _scheduleChanged;

		private SchedulingData _schedulingData;

		private int _revisionCounter;

		private Guid _projectUid;

		public Schema Schema => _schema;

		public Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Schema SchemaNC => _schemaNC;

		public DateTime SqlNow => _sqlNow;

		public bool ScheduleChanged
		{
			get
			{
				return _scheduleChanged;
			}
			set
			{
				_scheduleChanged = value;
			}
		}

		public SchedulingData SchedulingData => _schedulingData;

		public int RevisionCounter => _revisionCounter;

		public Guid ProjectUid => _projectUid;

		public ProjectDalLocal(SchedulingData schedulingData, int revisionCounter)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			_schema = new Schema();
			_schemaNC = new Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Schema();
			_sqlNow = PSDBUtility.SqlNow();
			_projectUid = schedulingData.ProjectUid;
			_schedulingData = schedulingData;
			_revisionCounter = revisionCounter;
		}
	}

	internal static class DataEditCaching
	{
		private const string _cachingEnabledKeySuffix = "isEnabled";

		internal static ConcurrentDictionary<Guid, HashSet<string>> cacheKeysByCorrelation = new ConcurrentDictionary<Guid, HashSet<string>>();

		internal static void FlushCache(IPJContext context)
		{
			if (cacheKeysByCorrelation.TryRemove(context.CorrelationId, out var value))
			{
				value.Apply(delegate(string k)
				{
					dataEditCache.Remove(k);
				});
			}
			else
			{
				ULS.SendTraceTag(23459905u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Did not find any cache keys to clear for correlation {0}", context.CorrelationId);
			}
		}

		internal static bool IsCachingEnabledForRequest(IPJContext context)
		{
			object cacheValue = GetCacheValue(context, DataStoreEnum.PublishedStore, "isEnabled");
			if (cacheValue != null)
			{
				return (bool)cacheValue;
			}
			return false;
		}

		internal static object GetCacheValue(IPJContext context, DataStoreEnum store, params string[] keySuffixes)
		{
			string cacheKey = GetCacheKey(context, store, keySuffixes);
			if (dataEditCache.Contains(cacheKey))
			{
				object obj = dataEditCache.Get(cacheKey);
				if (obj is DataSet)
				{
					return ((DataSet)obj).Copy();
				}
				if (obj is DataTable)
				{
					return ((DataTable)obj).Copy();
				}
				return obj;
			}
			return null;
		}

		private static string GetCacheKey(IPJContext context, DataStoreEnum store, params string[] keySuffixes)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}_DataEditCaching_{1}_{2}", new object[3]
			{
				context.CorrelationId,
				store,
				string.Join("_", keySuffixes)
			});
		}

		internal static void SetCacheValue(IPJContext context, object value, DataStoreEnum store, params string[] keySuffixes)
		{
			bool flag = keySuffixes.Length == 1 && keySuffixes[0] == "isEnabled";
			if (!IsCachingEnabledForRequest(context) && !flag)
			{
				return;
			}
			string cacheKey = GetCacheKey(context, store, keySuffixes);
			bool flag2 = true;
			if (value is DataSet)
			{
				flag2 = false;
				DataSet dataSet = (DataSet)value;
				for (int i = 0; i < dataSet.Tables.Count; i++)
				{
					if (flag2)
					{
						break;
					}
					if (dataSet.Tables[i].Rows.Count > 0)
					{
						flag2 = true;
					}
				}
			}
			if (flag2)
			{
				if (dataEditCache.Contains(cacheKey))
				{
					dataEditCache.Remove(cacheKey);
				}
				cacheKeysByCorrelation.GetOrAdd(context.CorrelationId, (Guid _) => new HashSet<string>());
				if (!cacheKeysByCorrelation[context.CorrelationId].Contains(cacheKey))
				{
					cacheKeysByCorrelation[context.CorrelationId].Add(cacheKey);
				}
				if (value is DataSet)
				{
					value = ((DataSet)value).Copy();
				}
				if (value is DataTable)
				{
					value = ((DataTable)value).Copy();
				}
				ULS.SendTraceTag(8747145u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Caching data for key {0}", cacheKey);
				CacheItemPolicy cacheItemPolicy = new CacheItemPolicy();
				cacheItemPolicy.SlidingExpiration = TimeSpan.FromSeconds(30.0);
				CacheItemPolicy policy = cacheItemPolicy;
				dataEditCache.Add(cacheKey, value, policy);
			}
			else
			{
				ULS.SendTraceTag(8747146u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Not caching data for key {0} because dataset is empty", cacheKey);
			}
		}

		internal static void SetCachingForRequest(IPJContext context, bool enable)
		{
			SetCacheValue(context, enable, DataStoreEnum.PublishedStore, "isEnabled");
		}
	}

	internal enum ProjectFieldEnum
	{
		AllFields
	}

	internal sealed class ProjectFilter
	{
		private Guid projectUid;

		private StringBuilder sqlCommandString;

		private List<string> _tableNames = new List<string>();

		private IProjectServerSqlSessionProvider _sessionProvider;

		private DataStoreEnum Store { get; set; }

		public bool HasColumns => sqlCommandString.Length == 0;

		public ProjectFilter(Guid projectUid, IProjectServerSqlSessionProvider sessionProvider)
		{
			this.projectUid = projectUid;
			sqlCommandString = new StringBuilder();
			Store = DataStoreEnum.WorkingStore;
			_sessionProvider = sessionProvider;
		}

		public void FillDataSet(DAL dal, DataSet dataset)
		{
			using SqlCommand sqlCommand = new SqlCommand(sqlCommandString.ToString());
			dal.Working.Project.FillTypedDataSet(dataset, _tableNames.ToArray(), sqlCommand);
		}

		public void SelectColumns(Entity entity, string columnNames)
		{
			SelectColumns(entity, columnNames, baseline: false);
		}

		public void SelectColumns(Entity entity, string columnNames, bool baseline)
		{
			if (string.IsNullOrEmpty(columnNames))
			{
				return;
			}
			if (entity == EntityCollection.Entities.ProjectEntity)
			{
				if (baseline)
				{
					throw new NotSupportedException("Project baselines not supported.");
				}
				_tableNames.Add("Project");
				sqlCommandString.Append(string.Concat("SELECT PROJ_UID,", columnNames, " FROM [", Store.GetSchemaName(_sessionProvider), "].MSP_TVF_PROJECTS(@siteId) WHERE PROJ_UID ='", projectUid, "' "));
			}
			else if (entity == EntityCollection.Entities.TaskEntity)
			{
				_tableNames.Add("Task");
				if (!baseline)
				{
					sqlCommandString.Append(string.Concat("SELECT TASK_UID,", columnNames, " FROM [", Store.GetSchemaName(_sessionProvider), "].MSP_TVF_TASKS(@siteId) WHERE PROJ_UID ='", projectUid, "' "));
				}
				else
				{
					sqlCommandString.Append(string.Concat("SELECT TASK_UID,", columnNames, " FROM [", Store.GetSchemaName(_sessionProvider), "].MSP_TVF_TASK_BASELINES(@siteId) WHERE PROJ_UID ='", projectUid, "' "));
				}
			}
			else if (entity == EntityCollection.Entities.ResourceEntity)
			{
				_tableNames.Add("Resource");
				if (!baseline)
				{
					sqlCommandString.Append(string.Concat("SELECT RES_UID,", columnNames, " FROM [", Store.GetSchemaName(_sessionProvider), "].MSP_TVF_PROJECT_RESOURCES(@siteId) WHERE PROJ_UID ='", projectUid, "' "));
				}
				else
				{
					sqlCommandString.Append(string.Concat("SELECT RES_UID,", columnNames, " FROM [", Store.GetSchemaName(_sessionProvider), "].MSP_TVF_PROJECT_RESOURCE_BASELINES(@siteId) WHERE PROJ_UID ='", projectUid, "' "));
				}
			}
			else
			{
				if (entity != EntityCollection.Entities.AssignmentEntity)
				{
					throw new NotSupportedException("Unsupported entity.");
				}
				_tableNames.Add("Assignment");
				if (baseline)
				{
					throw new NotSupportedException("Assignment baselines not supported.");
				}
				sqlCommandString.Append(string.Concat("SELECT ASSN_UID,", columnNames, " FROM [", Store.GetSchemaName(_sessionProvider), "].MSP_TVF_ASSIGNMENTS(@siteId) WHERE PROJ_UID ='", projectUid, "' "));
			}
		}
	}

	private const int threadSleep = 500;

	private const int retryNum = 10;

	internal const string SP_CheckProjectNameExists = "MSP_PROJECT_CHECK_PROJECT_NAME_EXISTS";

	internal const string SP_CheckProjectVersionExists = "MSP_PROJECT_CHECK_PROJECT_VERSION_EXISTS";

	internal const string SP_GetEGlobalProjUID = "MSP_PROJECT_GET_EGLOBAL_PROJ_UID";

	internal const string SP_GetprojectUidFromProjectName = "MSP_PROJECT_GET_PROJECT_UID_FROM_PROJECT_NAME";

	internal const string SP_ReadChangeData = "MSP_DATAEDIT_GET_CHANGE_DATA";

	internal const string SP_SetAssignmentData = "MSP_DATAEDIT_SET_ASSIGNMENT_DATA";

	internal const string SP_SetAssignmentSavedData = "MSP_DATAEDIT_SET_ASSIGNMENTSAVED_DATA";

	internal const string SP_SetAssignmentSubmittedData = "MSP_DATAEDIT_SET_ASSIGNMENT_SUBMITTED_DATA";

	internal const string SP_SetTaskData = "MSP_DATAEDIT_SET_TASK_DATA";

	internal const string SP_SetTaskSavedData = "MSP_DATAEDIT_SET_TASKSAVED_DATA";

	internal const string SP_SetTaskSubmittedData = "MSP_DATAEDIT_SET_TASK_SUBMITTED_DATA";

	internal const long ProjectNonSqlChanges = 3521632L;

	internal const long TaskNonSqlChanges = 2539347874292224L;

	internal const long ResourceNonSqlChanges = 8590098906L;

	internal const long AssignmentNonSqlChanges = 3298564641128L;

	private const string _getLinkDataStoredProc = "MSP_DATAEDIT_GET_LINK_DATA";

	private const string _getAllLinksWhereTaskIsPred = "MSP_DATAEDIT_GET_LINK_DATA_WHERE_TASK_PRED";

	private const string _getAllLinksWhereTaskIsSucc = "MSP_DATAEDIT_GET_LINK_DATA_WHERE_TASK_SUCC";

	private static MemoryCache dataEditCache = PSMemoryCache.Default;

	public static readonly string TableNameProject = "Project";

	public static readonly string TableNameTask = "Task";

	public static readonly string TableNameAssignment = "Assignment";

	public static readonly string TableNameResource = "Resource";

	public static readonly string TableNameProjectResource = "ProjectResource";

	public static readonly string TableNameDependency = "Dependency";

	public static readonly string TableNameCalendar = "Calendar";

	public static readonly string TableNameCustomFieldsProject = "ProjectCustomFields";

	public static readonly string TableNameCustomFieldsTask = "TaskCustomFields";

	public static readonly string TableNameCustomFieldsResource = "ProjectResourceCustomFields";

	public static readonly string TableNameCustomFieldsAssignment = "AssignmentCustomFields";

	public static readonly string TableNameNameInfo = "NameInfo";

	public static readonly string TableNameProjectTeam = "ProjectTeam";

	private static readonly string _getProjectsStoredProc = "MSP_DATAEDIT_GET_PROJECTS";

	private static readonly string _getProjectDataStoredProc = "MSP_DATAEDIT_GET_PROJECT_DATA";

	private static readonly string _getTaskDataStoredProc = "MSP_DATAEDIT_GET_TASK_DATA";

	private static readonly string _getTaskSavedDataStoredProc = "MSP_DATAEDIT_GET_TASKSAVED_DATA";

	private static readonly string _getTaskSubmittedDataStoredProc = "MSP_DATAEDIT_GET_TASKSUBMITTED_DATA";

	private static readonly string _getResourceDataStoredProc = "MSP_DATAEDIT_GET_RESOURCE_DATA";

	private static readonly string _getEnterpriseResourceDataStoredProc = "MSP_DATAEDIT_GET_ENTERPRISE_RESOURCE_DATA";

	private static readonly string _getAssignmentDataStoredProc = "MSP_DATAEDIT_GET_ASSIGNMENT_DATA";

	private static readonly string _getAssignmentSavedDataStoredProc = "MSP_DATAEDIT_GET_ASSIGNMENTSAVED_DATA";

	private static readonly string _getAssignmentSubmittedDataStoredProc = "MSP_DATAEDIT_GET_ASSIGNMENTSUBMITTED_DATA";

	private static readonly string _getAssignmentBaselines = "MSP_DATAEDIT_GET_ASSIGNMENT_BASELINES";

	private static readonly string _getTaskBaselines = "MSP_DATAEDIT_GET_TASK_BASELINES";

	private static readonly string _getResourceBaselines = "MSP_DATAEDIT_GET_RESOURCE_BASELINES";

	private static readonly string _getCalendarDataStoredProc = "MSP_DATAEDIT_GET_CALENDAR_DATA";

	private static readonly string _getProjectItemsStoredProc = "MSP_DATAEDIT_GET_PROJECT_ITEMS";

	private static readonly string _getAssignmentsForTaskStoredProc = "MSP_DATAEDIT_GET_ASSIGNMENTS_FOR_TASK";

	private static readonly string _getAssignmentsForResourceStoredProc = "MSP_DATAEDIT_GET_ASSIGNMENTS_FOR_RESOURCE";

	private static readonly string _getAssignmentsSavedForTaskStoredProc = "MSP_DATAEDIT_GET_ASSIGNMENTSSAVED_FOR_TASK";

	private static readonly string _getAssignmentsSavedForResourceStoredProc = "MSP_DATAEDIT_GET_ASSIGNMENTSSAVED_FOR_RESOURCE";

	private static readonly string _getActiveAssignmentsSavedForResourceStoredProc = "MSP_DATAEDIT_GET_ACTIVEASSIGNMENTSSAVED_FOR_RESOURCE";

	private static readonly string _getActiveAssignmentsForResourceStoredProc = "MSP_DATAEDIT_GET_ACTIVEASSIGNMENTS_FOR_RESOURCE";

	private static readonly string _getProjectNodeConsistencyDataStoredProc = "MSP_DATAEDIT_GET_ALL_PROJECT_DATA";

	private static readonly string _getProjectSchedulingDataStoredProc = "MSP_DATAEDIT_GET_PROJECT_SCHEDULING_DATA";

	private static readonly string _getEntGlobalStoredProc = "MSP_DATAEDIT_GET_GLOBAL";

	private static readonly string _getTaskChildren = "MSP_DATAEDIT_GET_CHILDREN_FOR_TASK";

	private static readonly string _getAllEnterpriseCalendarDataStoredProc = "MSP_DATAEDIT_GET_ALL_ENTERPRISE_BASE_CALENDAR_DATA";

	private static readonly string _getEnterpriseCalendarDataStoredProc = "MSP_DATAEDIT_GET_ENTERPRISE_CALENDAR_DATA";

	private static readonly string _getTopLevelSummaryTasksForProject = "MSP_DATAEDIT_GET_TOP_LEVEL_SUMMARY_TASKS_FOR_PROJECT";

	private static readonly string _getAvailableTasksForResIDByProject = "MSP_DATAEDIT_GET_AVAILABLE_TASKS_FOR_RESID_BY_PROJECT";

	private static readonly string _deleteProject = "MSP_SSP_DELETE_PROJECT_DATA";

	private static readonly string _readProjectDataStoredProc = "MSP_SSP_READ_PROJECT_DATA";

	private static readonly string _readProjectDataUpdatedStoredProc = "MSP_SSP_READ_PROJECT_DATA_1";

	private static readonly string _readCustomFieldDataStoredProc = "MSP_SSP_READ_CUSTOMFIELD_DATA";

	private static readonly string _readProjectTeamDataStoredProc = "MSP_SSP_READ_PROJECTTEAM_DATA";

	private static readonly string _readSyncProjectTeamDataStoredProc = "MSP_SSP_READ_SYNC_PROJECTTEAM_DATA";

	private static readonly string _checkExistenceStoredProc = "MSP_SSP_CHECK_EXISTENCE";

	private static readonly string _updateAssignmentOwners = "MSP_SSP_UPDATE_ASSIGNMENT_OWNERS";

	private static readonly string _getProjectSummaryTask = "MSP_SSP_TASK_GET_PROJECT_SUMMARY_TASK";

	private static readonly string _getProjectExternalTasks = "MSP_SSP_TASK_GET_PROJECT_EXTERNAL_TASKS";

	private static readonly string _getProjectExternalLinks = "MSP_SSP_GET_PROJECT_EXTERNAL_LINKS";

	private static readonly string _getResourcesForAssignmentOwner = "MSP_SSP_GET_RESOURCES_FOR_ASSN_OWNER";

	private static readonly string _getProjectEntAssignmentsWithActuals = "MSP_SSP_GET_PROJECT_ENT_ASSIGNMENTS_WITH_ACTUALS";

	private static readonly string _getProjectSubProjects = "MSP_SSP_TASK_GET_PROJECT_SUB_PROJECTS";

	private static readonly string _getAllOutlineInfo = "MSP_SSP_GET_ALL_OUTLINE_INFO";

	private static readonly string _getSessionInfo = "MSP_SSP_GET_SESSION_INFO";

	private static readonly string _updateEnterpriseCalendar = "MSP_SSP_UPDATE_ENTERPRISE_CALENDAR";

	private static readonly string _getCostResources = "MSP_SSP_ListCostResources";

	private static readonly string _getAssignmentsWithSummaryTasks = "MSP_SSP_ListAssignmentsWithSummaryTasks";

	private static readonly string _getAssignmentWithSpecificTask = "MSP_SSP_CheckAssignmentWithSpecificTask";

	private static readonly string _readCalendarInfo = "MSP_SSP_READ_CALENDAR_DATA";

	private static readonly string _readFrontEndData = "MSP_SSP_READ_FRONT_END_DATA";

	private static readonly string _readAvailableProjects = "MSP_PROJECT_GET_PROJECTS_FOR_WEBPROJ";

	private static readonly string _updateProjectAncestorRollups = "MSP_PROJECT_UPDATE_ROLLUPS_STALE_FLAGS";

	private static readonly string _readProjectCount = "MSP_PROJECT_READ_PROJECT_COUNT";

	private static readonly string _averageTaskCount = "MSP_PROJECT_ReadAverageTaskCount";

	private static readonly string _paramProjectUid = "@PROJ_UID";

	private static readonly string _paramTaskUid = "@TASK_UID";

	private static readonly string _paramTaskCustomFieldUid = "@TASK_CF_UID";

	private static readonly string _paramProjectIDList = "@PROJECT_ID_LIST";

	private static readonly string _paramTaskIDList = "@TASK_ID_LIST";

	private static readonly string _paramResourceIDList = "@RESOURCE_ID_LIST";

	private static readonly string _paramItemUid = "@ITEM_UID";

	private static readonly string _paramProjectName = "@PROJ_NAME";

	private static readonly string _paramFilter = "@FILTER";

	private static readonly string _paramDeletedDate = "@DELETED_DATE";

	private static readonly string _paramResourceUid = "@RES_UID";

	private static readonly string _paramProjectChildUid = "@projUID";

	private static readonly string _paramLcid = "@LCID";

	private static readonly TableInfo projectImpactValuesTableInfo = new TableInfo("ProjectImpactValues", "MSP_PROJECT_IMPACT_VALUES", new string[3] { "PROJ_UID", "DRIVER_UID", "LT_STRUCT_UID" }, new string[2] { "PROJ_UID", "DRIVER_UID" }, hasShadowTable: false, hasTimestamps: false);

	private static TableInfo _calendarTableInfo = new TableInfo("Calendars", "MSP_CALENDARS", new string[6] { "CAL_UID", "CAL_NAME", "CAL_BASE_UID", "CAL_IS_BASE_CAL", "CAL_INFO", "MOD_REV_COUNTER" }, new string[1] { "CAL_UID" }, hasShadowTable: false, hasTimestamps: true);

	public static TableInfo FrontEndDataTableInfo = new TableInfo("MSP_PROJECT_FRONT_END", new string[2] { "PFE_OBJECT_NAME", "PFE_OBJECT_DATA" }, new string[4] { "PROJ_UID", "PFE_UID", "MD_ENT_TYPE_UID", "PFE_PROPERTIES" });

	internal ProjectDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	internal void UpdateProjectImpactValuesViaADONET(Guid projectUid, ProjectImpactDataSet pids)
	{
		try
		{
			_dal.BeginTransaction();
			UpdateDataTable(projectImpactValuesTableInfo, pids.ProjectImpactValues);
			UpdateProjectLastSavedDate(projectUid);
			_dal.CommitTransaction();
		}
		catch (SqlException)
		{
			_dal.RollbackTransaction();
			throw;
		}
	}

	public void DeleteProject(Guid projectUid)
	{
		_dal.BeginTransaction();
		try
		{
			ExecuteStoredProcedureNoResult(_deleteProject, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter(_paramDeletedDate, DateTime.UtcNow, DbType.DateTime, ParameterDirection.Input));
		}
		catch (Exception)
		{
			_dal.RollbackTransaction();
			throw;
		}
		_dal.CommitTransaction();
	}

	public DataSet GetAllOutlineInfo(Guid projectUid)
	{
		return ExecuteStoredProcedureDataSet(_getAllOutlineInfo, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input));
	}

	public bool DoesTaskHaveAssignment(Guid projectUid, Guid taskUid)
	{
		bool result = false;
		using (IProjectServerDataReader projectServerDataReader = ExecuteStoredProcedureDataReader(_getAssignmentWithSpecificTask, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter(_paramTaskUid, taskUid, DbType.Guid, ParameterDirection.Input)))
		{
			if (projectServerDataReader.HasRows)
			{
				result = true;
			}
		}
		return result;
	}

	public void GetProjectSummaryTask(Guid projectUid, ref Guid projectSummaryTask)
	{
		projectSummaryTask = Guid.Empty;
		using IProjectServerDataReader projectServerDataReader = ExecuteStoredProcedureDataReader(_getProjectSummaryTask, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input));
		if (projectServerDataReader.Read())
		{
			int ordinal = projectServerDataReader.GetOrdinal("PROJ_SUMMARY_TASK_UID");
			if (ordinal != -1)
			{
				projectSummaryTask = projectServerDataReader.GetGuid(ordinal);
			}
		}
	}

	public Hashtable GetProjectSubProjects(Guid projectUid)
	{
		Hashtable hashtable = new Hashtable();
		using (IProjectServerDataReader projectServerDataReader = ExecuteStoredProcedureDataReader(_getProjectSubProjects, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input)))
		{
			int ordinal = projectServerDataReader.GetOrdinal("TASK_UID");
			if (ordinal != -1)
			{
				while (projectServerDataReader.Read())
				{
					hashtable[projectServerDataReader.GetGuid(ordinal)] = null;
				}
			}
		}
		return hashtable;
	}

	public Hashtable GetResourcesForAssignmentOwner()
	{
		Hashtable hashtable = new Hashtable();
		using (IProjectServerDataReader projectServerDataReader = ExecuteStoredProcedureDataReader(_getResourcesForAssignmentOwner))
		{
			int ordinal = projectServerDataReader.GetOrdinal("RES_UID");
			if (ordinal != -1)
			{
				while (projectServerDataReader.Read())
				{
					hashtable[projectServerDataReader.GetGuid(ordinal)] = null;
				}
			}
		}
		return hashtable;
	}

	public Hashtable GetProjectExternalTasks(Guid projectUid)
	{
		Hashtable hashtable = new Hashtable();
		using (IProjectServerDataReader projectServerDataReader = ExecuteStoredProcedureDataReader(_getProjectExternalTasks, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input)))
		{
			int ordinal = projectServerDataReader.GetOrdinal("TASK_UID");
			if (ordinal != -1)
			{
				while (projectServerDataReader.Read())
				{
					hashtable[projectServerDataReader.GetGuid(ordinal)] = null;
				}
			}
		}
		return hashtable;
	}

	public Hashtable GetProjectExternalLinks(Guid projectUid)
	{
		Hashtable hashtable = new Hashtable();
		using (IProjectServerDataReader projectServerDataReader = ExecuteStoredProcedureDataReader(_getProjectExternalLinks, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input)))
		{
			int ordinal = projectServerDataReader.GetOrdinal("LINK_UID");
			if (ordinal != -1)
			{
				while (projectServerDataReader.Read())
				{
					hashtable[projectServerDataReader.GetGuid(ordinal)] = null;
				}
			}
		}
		return hashtable;
	}

	public Hashtable GetProjectEntObjectsWithActuals(Guid projectUid)
	{
		Hashtable hashtable = new Hashtable();
		DataSet dataSet = ExecuteStoredProcedureDataSet(_getProjectEntAssignmentsWithActuals, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input));
		if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables[0].Rows.Count > 0)
		{
			for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
			{
				if (!hashtable.ContainsKey(dataSet.Tables[0].Rows[i]["ASSN_UID"]))
				{
					hashtable[dataSet.Tables[0].Rows[i]["ASSN_UID"]] = null;
				}
				if (!hashtable.ContainsKey(dataSet.Tables[0].Rows[i]["TASK_UID"]))
				{
					hashtable[dataSet.Tables[0].Rows[i]["TASK_UID"]] = null;
				}
			}
		}
		return hashtable;
	}

	public double GetLastResourceInsertInfo(Guid projectUid)
	{
		double result = 1.0;
		object obj = ExecuteStoredProcedureScalar("MSP_SSP_GET_LAST_RESOURCE_INFO", DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projectUid, DbType.Guid, ParameterDirection.Input));
		if (obj != DBNull.Value)
		{
			result = System.Convert.ToDouble(obj, CultureInfo.InvariantCulture);
		}
		return result;
	}

	public int GetResourceUniqueId(Guid projectUid)
	{
		int result = 0;
		object obj = ExecuteStoredProcedureScalar("MSP_SSP_GET_RESOURCE_UNIQUE_ID", DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projectUid, DbType.Guid, ParameterDirection.Input));
		if (obj != DBNull.Value)
		{
			result = System.Convert.ToInt32(obj, CultureInfo.InvariantCulture);
		}
		return result;
	}

	public int GetTaskUniqueId(Guid projectUid)
	{
		int result = 0;
		object obj = ExecuteStoredProcedureScalar("MSP_SSP_GET_TASK_UNIQUE_ID", DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projectUid, DbType.Guid, ParameterDirection.Input));
		if (obj != DBNull.Value)
		{
			result = System.Convert.ToInt32(obj, CultureInfo.InvariantCulture);
		}
		return result;
	}

	public DataSet GetCostResourceInfo(Guid projectUid)
	{
		return ExecuteStoredProcedureDataSet(_getCostResources, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input));
	}

	public DataSet GetAssignmentsWithSummaryTasks(Guid projectUid)
	{
		return ExecuteStoredProcedureDataSet(_getAssignmentsWithSummaryTasks, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input));
	}

	public DataSet GetTopLevelSummaryTasksForProject(Guid projectUid)
	{
		return ExecuteStoredProcedureDataSet(_getTopLevelSummaryTasksForProject, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input));
	}

	public DataSet GetAvailableTasksForResIDByProject(Guid projectUid, Guid resourceUID, Guid taskUID)
	{
		return ExecuteStoredProcedureDataSet(_getAvailableTasksForResIDByProject, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter(_paramResourceUid, resourceUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter(_paramTaskUid, taskUID, DbType.Guid, ParameterDirection.Input));
	}

	public int GetProjectType(Guid projectUid)
	{
		ProjectDataSet projectInfo = GetProjectInfo(projectUid);
		return GetProjectType(projectInfo);
	}

	internal int GetProjectType(ProjectDataSet projDs)
	{
		int result = -1;
		if (projDs != null && projDs.Project.Count > 0)
		{
			result = projDs.Project[0].PROJ_TYPE;
		}
		return result;
	}

	public string GetProjectName(Guid projectUid)
	{
		ProjectDataSet projectDataSet = ReadProject(projectUid, 1024);
		return projectDataSet.Project[0].PROJ_NAME;
	}

	public void SetProjectEditedFlag(Guid projectUid)
	{
		ExecuteStoredProcedureNoResult("MSP_SSP_SET_PROJECT_EDITED_FLAG", DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projectUid, DbType.Guid, ParameterDirection.Input));
	}

	public bool IsProtectedActuals()
	{
		return _dal.Operational.Admin.ReadActualsProtected();
	}

	public int ReadProjectCount()
	{
		object obj = ExecuteStoredProcedureScalar(_readProjectCount);
		if (obj is DBNull)
		{
			_dal.Context.Error.SendTraceTag(305117u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.Medium, "Stored procedure {0} does not return any rows ", _readProjectCount);
			return 0;
		}
		if (obj is int)
		{
			return (int)obj;
		}
		throw new FormatException(string.Format(CultureInfo.InvariantCulture, "Stored procedure {0} does not return an Int32 value", new object[1] { _readProjectCount }));
	}

	public bool IsMasterProject(Guid projUID)
	{
		return (int)ExecuteStoredProcedureScalar("MSP_PROJECT_IsMasterProject", DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUID, DbType.Guid, ParameterDirection.Input)) > 0;
	}

	public DataSet CheckExistence(string projectName, Guid projectUid)
	{
		return ExecuteStoredProcedureDataSet(_checkExistenceStoredProc, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectName, projectName, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input));
	}

	public void WriteCalendarsViaADONET(DataSet rds)
	{
		UpdateDataTables(new TableInfo[1] { _calendarTableInfo }, rds);
	}

	public DataSet ReadEnterpriseCalendars(Guid[] calendarGuids, bool isBaseCalendar)
	{
		return GetEnterpriseBaseCalendarData(calendarGuids.ToSet(), isBaseCalendar);
	}

	public DataSet ReadCalendars(Guid projectUid)
	{
		return ExecuteStoredProcedureDataSet(_readCalendarInfo, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input));
	}

	public DataSet ReadFrontEndData(Guid projectUid)
	{
		return ExecuteStoredProcedureDataSet(_readFrontEndData, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input));
	}

	public void UpdateProjectAncestorRollups(Guid projectUid)
	{
		ExecuteStoredProcedureNoResult(_updateProjectAncestorRollups, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectChildUid, projectUid, DbType.Guid, ParameterDirection.Input));
	}

	public void WriteFrontEndData(DataSet dataset)
	{
		UpdateDataTable(FrontEndDataTableInfo, dataset.Tables[0], DataRowState.Added, 0);
	}

	public DataTable GetDefinedCustomFields(Guid projectUid)
	{
		return ExecuteStoredProcedureDataSet("MSP_SSP_GET_PROJECT_DEFINED_CUSTOM_FIELDS", DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projectUid, DbType.Guid, ParameterDirection.Input)).Tables[0];
	}

	public static void SetReadOnlyColumns(ProjectDataSet dataset)
	{
		SetReadOnlyColumns(dataset.Project, new ProjectDataSet.ProjectDataTable());
		SetReadOnlyColumns(dataset.Task, new ProjectDataSet.TaskDataTable());
		SetReadOnlyColumns(dataset.Assignment, new ProjectDataSet.AssignmentDataTable());
		SetReadOnlyColumns(dataset.ProjectResource, new ProjectDataSet.ProjectResourceDataTable());
	}

	public static void SetReadOnlyColumns(DataTable tableToSet, DataTable tablePattern)
	{
		for (int i = 0; i < tablePattern.Columns.Count; i++)
		{
			if (tablePattern.Columns[i].ReadOnly)
			{
				DataColumn dataColumn = tableToSet.Columns[tablePattern.Columns[i].ColumnName];
				if (dataColumn != null && !dataColumn.ReadOnly)
				{
					dataColumn.ReadOnly = true;
				}
			}
		}
	}

	internal void ClearCachedProjectData()
	{
		_dal.Context.Error.SendTraceTag(2450245u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Extra SQL roundtrips expected: Clearing the ProjectDal.SqlInMemoryDataCache for this request because some of the cached data has changed (e.g. checking out a project).");
		_sqlDataCache.ClearAllCachedData();
	}

	public ProjectDataSet ReadProject(Guid projectUid, int filter)
	{
		SqlInMemoryDataCache.SqlCacheKey cacheKey = _sqlDataCache.CreateCacheKeyForSqlStoredProcedure(_readProjectDataStoredProc, projectUid, filter);
		if (_sqlDataCache.TryGetCachedData(cacheKey, out var cachedData))
		{
			return (ProjectDataSet)cachedData;
		}
		ProjectDataSet projectDataSet = new ProjectDataSet();
		List<string> tableNamesForProjectDS = GetTableNamesForProjectDS(filter);
		string storedProcedureName = _readProjectDataStoredProc;
		if (UpdateSVPAndCVPCalculationInReadProjectDatabaseUpgrade.IsInstalled(_dal))
		{
			storedProcedureName = _readProjectDataUpdatedStoredProc;
		}
		FillTypedDataSet(projectDataSet, tableNamesForProjectDS.ToArray(), storedProcedureName, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter(_paramFilter, filter, DbType.Int32, ParameterDirection.Input));
		SetReadOnlyColumns(projectDataSet);
		return (ProjectDataSet)_sqlDataCache.CacheData(cacheKey, projectDataSet);
	}

	public BatchResultForQuery<ProjectDataSet> ReadProject(ISqlBatchRequest batch, Guid projectUid, int filter)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter(_paramFilter, filter, DbType.Int32, ParameterDirection.Input);
		List<string> tableNamesForProjectDS = GetTableNamesForProjectDS(filter);
		using SqlCommand command = CreateStoredProcedureCommand(_readProjectDataStoredProc, sqlParameter, sqlParameter2);
		return batch.RequestExecuteTypedDataSet<BatchResultForQuery<ProjectDataSet>, ProjectDataSet>(command, tableNamesForProjectDS);
	}

	private static List<string> GetTableNamesForProjectDS(int filter)
	{
		List<string> list = new List<string>();
		if ((filter & 1) != 0 || (filter & 0x400) != 0)
		{
			list.Add(TableNameProject);
		}
		if ((filter & 2) != 0)
		{
			list.Add(TableNameTask);
		}
		if ((filter & 4) != 0 || (filter & 0x800) != 0)
		{
			list.Add(TableNameProjectResource);
		}
		if ((filter & 8) != 0 || (filter & 0x200) != 0)
		{
			list.Add(TableNameAssignment);
		}
		if ((filter & 0x10) != 0)
		{
			list.Add(TableNameDependency);
		}
		if ((filter & 0x20) != 0)
		{
			list.Add(TableNameCustomFieldsProject);
		}
		if ((filter & 0x40) != 0)
		{
			list.Add(TableNameCustomFieldsTask);
		}
		if ((filter & 0x80) != 0)
		{
			list.Add(TableNameCustomFieldsResource);
		}
		if ((filter & 0x100) != 0 || (filter & 0x1000) != 0)
		{
			list.Add(TableNameCustomFieldsAssignment);
		}
		return list;
	}

	public ProjectDataSet ReadCustomFields(Guid projectUid, string projectPropIDs, string taskPropIDs, string resourcePropIDs)
	{
		ProjectDataSet projectDataSet = new ProjectDataSet();
		FillTypedDataSet(projectDataSet, new string[3] { TableNameCustomFieldsProject, TableNameCustomFieldsTask, TableNameCustomFieldsResource }, _readCustomFieldDataStoredProc, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter(_paramProjectIDList, projectPropIDs, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter(_paramTaskIDList, taskPropIDs, DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter(_paramResourceIDList, resourcePropIDs, DbType.String, ParameterDirection.Input));
		return projectDataSet;
	}

	public ProjectTeamDataSet ReadProjectTeam(Guid projectUid)
	{
		ProjectTeamDataSet projectTeamDataSet = new ProjectTeamDataSet();
		FillTypedDataSet(projectTeamDataSet, new string[1] { TableNameProjectTeam }, _readProjectTeamDataStoredProc, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input));
		return projectTeamDataSet;
	}

	public ProjectTeamDataSet ReadSyncProjectTeam(Guid projectUid)
	{
		ProjectTeamDataSet projectTeamDataSet = new ProjectTeamDataSet();
		FillTypedDataSet(projectTeamDataSet, new string[1] { TableNameProjectTeam }, _readSyncProjectTeamDataStoredProc, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input));
		return projectTeamDataSet;
	}

	public NameInfoDataSet ListProjects()
	{
		NameInfoDataSet nameInfoDataSet = new NameInfoDataSet();
		FillTypedDataSet(nameInfoDataSet, new string[1] { TableNameNameInfo }, _readAvailableProjects);
		return nameInfoDataSet;
	}

	public void GetSessionInfo(Guid projectUid, ref Guid sessionID, ref string sessionDescription)
	{
		sessionID = Guid.Empty;
		sessionDescription = null;
		using IProjectServerDataReader projectServerDataReader = ExecuteStoredProcedureDataReader(_getSessionInfo, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input));
		if (projectServerDataReader.Read())
		{
			int ordinal = projectServerDataReader.GetOrdinal("PROJ_SESSION_UID");
			int ordinal2 = projectServerDataReader.GetOrdinal("PROJ_SESSION_DESCRIPTION");
			if (ordinal != -1 && ordinal2 != -1)
			{
				sessionID = projectServerDataReader.GetGuid(ordinal);
				sessionDescription = projectServerDataReader.GetString(ordinal2);
			}
		}
	}

	public void UpdateAssignmentOwners(Guid projectUid, Guid resUid)
	{
		ExecuteStoredProcedureNoResult(_updateAssignmentOwners, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter(_paramResourceUid, resUid, DbType.Guid, ParameterDirection.Input));
	}

	private static bool GetNormalizedValue(object objVal, AttributeCommon attribute, out object normalizedValue)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I8
		normalizedValue = null;
		if (objVal == null)
		{
			return false;
		}
		Type type = objVal.GetType();
		if (type == typeof(DBNull))
		{
			return false;
		}
		if ((long)attribute.Type == 4 && attribute.Property == 32)
		{
			objVal = Microsoft.Office.Project.Server.BusinessLayer.Convert.ToDatabase.FromWebProj.Units(objVal);
		}
		return GetNormalizedValue(objVal, type, out normalizedValue);
	}

	private static bool GetNormalizedValue(object objVal, Type objType, out object normalizedValue)
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		normalizedValue = null;
		switch (objType.Name)
		{
		case "AbsDateTime":
		{
			DateTime dateTime2 = AbsDateTime.op_Implicit((AbsDateTime)objVal);
			if (dateTime2 != DateTime.MinValue && dateTime2 != WinConst.s_min_date)
			{
				normalizedValue = dateTime2;
			}
			break;
		}
		case "DateTime":
		{
			DateTime dateTime = (DateTime)objVal;
			if (dateTime != DateTime.MinValue && dateTime != WinConst.s_min_date)
			{
				normalizedValue = dateTime;
			}
			break;
		}
		case "RelTime":
			normalizedValue = ((RelTime)objVal).Units;
			break;
		case "Guid":
		{
			Guid guid = (Guid)objVal;
			if (guid == Guid.Empty)
			{
				return false;
			}
			normalizedValue = guid;
			break;
		}
		case "DependencyType":
		case "TaskType":
		case "ResourceType":
		case "Accrual":
			normalizedValue = (int)objVal;
			break;
		case "Double":
			normalizedValue = System.Convert.ToDouble(objVal, CultureInfo.InvariantCulture);
			break;
		case "BasicCalendar":
		case "CalendarExternalData":
			return false;
		default:
			normalizedValue = objVal;
			break;
		}
		return true;
	}

	private static SqlDbType GetNormalizedType(Type objType)
	{
		switch (objType.Name)
		{
		case "AbsDateTime":
		case "DateTime":
			return SqlDbType.DateTime;
		case "RelTime":
			return SqlDbType.Int;
		case "Guid":
			return SqlDbType.UniqueIdentifier;
		case "Boolean":
			return SqlDbType.Bit;
		case "Int32":
			return SqlDbType.Int;
		case "Int16":
			return SqlDbType.SmallInt;
		case "Double":
			return SqlDbType.Decimal;
		case "Int64":
			return SqlDbType.BigInt;
		case "String":
			return SqlDbType.NVarChar;
		case "DependencyType":
		case "TaskType":
		case "ResourceType":
		case "Accrual":
			return SqlDbType.SmallInt;
		default:
		{
			string message = string.Format(CultureInfo.InvariantCulture, "Invalid type '{0}' specified for conversion to SQL.", new object[1] { objType.Name });
			throw new ArgumentException(message);
		}
		}
	}

	private static object GetValue(object entityObject, int ordinal)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		object result = null;
		if (entityObject is Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Project)
		{
			result = GetValueForProjectNC((Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Project)entityObject, ordinal);
		}
		else if (entityObject is Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Task)
		{
			result = GetValueForTaskNC((Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Task)entityObject, ordinal);
		}
		else if (entityObject is Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Resource)
		{
			result = GetValueForResourceNC((Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Resource)entityObject, ordinal);
		}
		else if (entityObject is Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Assignment)
		{
			result = GetValueForAssignmentNC((Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Assignment)entityObject, ordinal);
		}
		else if (entityObject is Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Calendar)
		{
			result = GetValueForCalendarNC((Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Calendar)entityObject, ordinal);
		}
		else if (entityObject is ProjectExternalData)
		{
			result = GetValueForProject((ProjectExternalData)entityObject, ordinal);
		}
		else if (entityObject is TaskExternalData)
		{
			result = GetValueForTask((TaskExternalData)entityObject, ordinal);
		}
		else if (entityObject is ResourceExternalData)
		{
			result = GetValueForResource((ResourceExternalData)entityObject, ordinal);
		}
		else if (entityObject is AssignmentExternalData)
		{
			result = GetValueForAssignment((AssignmentExternalData)entityObject, ordinal);
		}
		else if (entityObject is DependencyExternalData)
		{
			result = GetValueForDependency((DependencyExternalData)entityObject, ordinal);
		}
		return result;
	}

	private static object GetValueForProjectNC(Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Project entity, int ordinal)
	{
		object result = null;
		switch ((ProjectPropertyOrdinal)ordinal)
		{
		case ProjectPropertyOrdinal.Guid:
			result = entity.guid;
			break;
		case ProjectPropertyOrdinal.Current:
			result = entity.dtCurrent;
			break;
		case ProjectPropertyOrdinal.MinutesPerDay:
			result = entity.minsPerDay;
			break;
		case ProjectPropertyOrdinal.MoveActualIfLater:
			result = entity.fMoveActualIfLater;
			break;
		case ProjectPropertyOrdinal.MoveRemainingToStatus:
			result = entity.fMoveRemainingToStatus;
			break;
		case ProjectPropertyOrdinal.MoveRemainingIfEarlier:
			result = entity.fMoveRemainingIfEarlier;
			break;
		case ProjectPropertyOrdinal.MoveActualToStatus:
			result = entity.fMoveActualToStatus;
			break;
		case ProjectPropertyOrdinal.NewTasksAreManual:
			result = entity.fNewTasksAreManual;
			break;
		case ProjectPropertyOrdinal.TaskType:
			result = entity.taskType;
			break;
		case ProjectPropertyOrdinal.FirstDayOfWeek:
			result = entity.firstDayOfWeek;
			break;
		}
		return result;
	}

	private static object GetValueForTaskNC(Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Task entity, int ordinal)
	{
		object result = null;
		switch ((TaskPropertyOrdinal)ordinal)
		{
		case TaskPropertyOrdinal.Guid:
			result = entity.guid;
			break;
		case TaskPropertyOrdinal.IsSummary:
			result = entity.fSummary;
			break;
		case TaskPropertyOrdinal.IsSubProject:
			result = entity.fSubProj;
			break;
		case TaskPropertyOrdinal.IsMilestone:
			result = entity.fMilestone;
			break;
		case TaskPropertyOrdinal.ParentGuid:
			result = entity.parentGuid;
			break;
		case TaskPropertyOrdinal.CostIsValid:
			result = entity.fCostIsValid;
			break;
		case TaskPropertyOrdinal.PublishedGuid:
			result = entity.publishedGuid;
			break;
		case TaskPropertyOrdinal.FreeformStartString:
			result = entity.freeformStartString;
			break;
		case TaskPropertyOrdinal.FreeformFinishString:
			result = entity.freeformFinishString;
			break;
		case TaskPropertyOrdinal.FreeformDurationString:
			result = entity.freeformDurationString;
			break;
		case TaskPropertyOrdinal.DurFormat:
			result = entity.durFormat;
			break;
		case TaskPropertyOrdinal.ConstraintDate:
			result = entity.dtConstraint;
			break;
		case TaskPropertyOrdinal.ConstraintType:
			result = entity.consType;
			break;
		}
		return result;
	}

	private static object GetValueForResourceNC(Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Resource entity, int ordinal)
	{
		object result = null;
		switch ((ResourcePropertyOrdinal)ordinal)
		{
		case ResourcePropertyOrdinal.Guid:
			result = entity.guid;
			break;
		case ResourcePropertyOrdinal.From:
			result = entity.dtFrom;
			break;
		case ResourcePropertyOrdinal.To:
			result = entity.dtTo;
			break;
		case ResourcePropertyOrdinal.CostIsValid:
			result = entity.fCostIsValid;
			break;
		case ResourcePropertyOrdinal.BookingType:
			result = entity.bookingType;
			break;
		case ResourcePropertyOrdinal.IsTeam:
			result = entity.isTeam;
			break;
		case ResourcePropertyOrdinal.DefaultOwnerGuid:
			result = entity.defaultOwnerGuid;
			break;
		}
		return result;
	}

	private static object GetValueForAssignmentNC(Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Assignment entity, int ordinal)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		object result = null;
		switch ((AssignmentPropertyOrdinal)ordinal)
		{
		case AssignmentPropertyOrdinal.Guid:
			result = entity.guid;
			break;
		case AssignmentPropertyOrdinal.CostIsValid:
			result = entity.fCostIsValid;
			break;
		case AssignmentPropertyOrdinal.LevelingDelay:
			result = entity.levelingDelay;
			break;
		case AssignmentPropertyOrdinal.StatusManager:
			result = entity.mgrGuid;
			break;
		case AssignmentPropertyOrdinal.ManagerUpdated:
			result = entity.mgrUpdated;
			break;
		case AssignmentPropertyOrdinal.OwnerGuid:
			result = entity.ownerGuid;
			break;
		}
		return result;
	}

	private static object GetValueForCalendarNC(Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Calendar entity, int ordinal)
	{
		object result = null;
		switch ((CalendarPropertyOrdinal)ordinal)
		{
		case CalendarPropertyOrdinal.Guid:
			result = entity.guid;
			break;
		case CalendarPropertyOrdinal.BaseCalendarGuid:
			result = entity.baseCalGuid;
			break;
		case CalendarPropertyOrdinal.IsBase:
			result = entity.fIsBase;
			break;
		}
		return result;
	}

	private static object GetValueForProject(ProjectExternalData entity, int ordinal)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected I4, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		object result = null;
		ProjectPropertyOrdinal val = (ProjectPropertyOrdinal)ordinal;
		switch ((int)val)
		{
		case 0:
			result = entity.Guid;
			break;
		case 1:
			result = entity.CalendarGuid;
			break;
		case 2:
			result = entity.Start;
			break;
		case 3:
			result = entity.Finish;
			break;
		case 4:
			result = entity.Status;
			break;
		case 5:
			result = entity.Priority;
			break;
		case 6:
			result = entity.SubstituteResources;
			break;
		case 7:
			result = entity.TasksHonorConstraints;
			break;
		case 8:
			result = entity.MultipleCriticalPaths;
			break;
		case 9:
			result = entity.CriticalSlackLimit;
			break;
		case 10:
			result = entity.LevelEntireProject;
			break;
		case 11:
			result = entity.LevelStart;
			break;
		case 12:
			result = entity.LevelEnd;
			break;
		case 13:
			result = entity.OptimizeForConstraint;
			break;
		case 14:
			result = entity.ScheduledFromStart;
			break;
		case 15:
			result = entity.Cost;
			break;
		case 16:
			result = entity.Work;
			break;
		case 17:
			result = entity.EditableActualCosts;
			break;
		case 18:
			result = entity.InsertedProjectsLikeSummary;
			break;
		case 19:
			result = entity.DefaultCalendar;
			break;
		case 20:
			result = entity.Current;
			break;
		case 21:
			result = entity.ProjectSummaryTaskGuid;
			break;
		case 22:
			result = entity.ExternallyEdited;
			break;
		}
		return result;
	}

	private static object GetValueForTask(TaskExternalData entity, int ordinal)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected I4, but got Unknown
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		object result = null;
		TaskPropertyOrdinal val = (TaskPropertyOrdinal)ordinal;
		switch ((int)val)
		{
		case 0:
			result = entity.Guid;
			break;
		case 1:
			result = entity.Start;
			break;
		case 2:
			result = entity.Finish;
			break;
		case 3:
			result = entity.ProjectGuid;
			break;
		case 4:
			result = entity.CalendarGuid;
			break;
		case 5:
			result = entity.Deadline;
			break;
		case 6:
			result = entity.Priority;
			break;
		case 7:
			result = entity.OutlineLevel;
			break;
		case 8:
			result = entity.ParentOutlineGuid;
			break;
		case 9:
			result = entity.MaxTaskSplits;
			break;
		case 65:
			result = entity.LevelingAdjustsAssignment;
			break;
		case 11:
			result = entity.Estimated;
			break;
		case 12:
			result = entity.IsOverallocated;
			break;
		case 13:
			result = entity.BasisType;
			break;
		case 14:
			result = entity.IgnoreResourceCalendar;
			break;
		case 15:
			result = entity.Duration;
			break;
		case 16:
			result = entity.LevelingDelay;
			break;
		case 17:
			result = entity.IsDurationElapsed;
			break;
		case 18:
			result = entity.ActualCost;
			break;
		case 19:
			result = entity.FixedCost;
			break;
		case 20:
			result = entity.Cost;
			break;
		case 21:
			result = entity.FixedCostAccrual;
			break;
		case 22:
			result = entity.PercentComplete;
			break;
		case 23:
			result = entity.EarlyStart;
			break;
		case 24:
			result = entity.EarlyFinish;
			break;
		case 25:
			result = entity.LateStart;
			break;
		case 26:
			result = entity.LateFinish;
			break;
		case 27:
			result = entity.PreleveledStart;
			break;
		case 28:
			result = entity.PreleveledFinish;
			break;
		case 29:
			result = entity.ActualStart;
			break;
		case 30:
			result = entity.ActualFinish;
			break;
		case 31:
			result = entity.Resume;
			break;
		case 32:
			result = entity.Stop;
			break;
		case 33:
			result = entity.GhostType;
			break;
		case 34:
			result = entity.StartSlack;
			break;
		case 35:
			result = entity.FinishSlack;
			break;
		case 36:
			result = entity.FreeSlack;
			break;
		case 37:
			result = entity.TotalSlack;
			break;
		case 38:
			result = entity.IsCritical;
			break;
		case 39:
			result = entity.GhostProjectGuid;
			break;
		case 40:
			result = entity.GhostTaskGuid;
			break;
		case 41:
			result = entity.PercentWorkComplete;
			break;
		case 42:
			result = entity.Status;
			break;
		case 43:
			result = entity.Work;
			break;
		case 44:
			result = entity.OvertimeWork;
			break;
		case 45:
			result = entity.ActualDuration;
			break;
		case 46:
			result = entity.ActualWork;
			break;
		case 47:
			result = entity.TaskType;
			break;
		case 48:
			result = entity.StartOffset;
			break;
		case 49:
			result = entity.Id;
			break;
		case 50:
			result = entity.CompleteThrough;
			break;
		case 51:
			result = entity.Progress;
			break;
		case 52:
			result = entity.ActualOvertimeCost;
			break;
		case 53:
			result = entity.ActualOvertimeWork;
			break;
		case 54:
			result = entity.EffortDriven;
			break;
		case 55:
			result = entity.OvertimeCost;
			break;
		case 56:
			result = entity.RemainingOvertimeCost;
			break;
		case 57:
			result = entity.RemainingOvertimeWork;
			break;
		case 58:
			result = entity.RemainingCost;
			break;
		case 59:
			result = entity.RemainingDuration;
			break;
		case 60:
			result = entity.RemainingWork;
			break;
		case 61:
			result = entity.RegularWork;
			break;
		case 62:
			result = entity.AssignmentRollup;
			break;
		case 63:
			result = entity.BudgetWork;
			break;
		case 64:
			result = entity.BudgetCost;
			break;
		case 66:
			result = entity.IsFreeform;
			break;
		case 67:
			result = entity.IsActive;
			break;
		case 68:
			result = (entity.IsFreeform ? entity.FreeformStart : entity.Start);
			break;
		case 69:
			result = (entity.IsFreeform ? entity.FreeformFinish : entity.Finish);
			break;
		case 70:
			result = (entity.IsFreeform ? entity.FreeformDuration : entity.Duration);
			break;
		case 71:
			result = entity.Rolledup;
			break;
		case 72:
			result = entity.External;
			break;
		}
		return result;
	}

	private static object GetValueForResource(ResourceExternalData entity, int ordinal)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected I4, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		object result = null;
		ResourcePropertyOrdinal val = (ResourcePropertyOrdinal)ordinal;
		switch ((int)val)
		{
		case 0:
			result = entity.Guid;
			break;
		case 1:
			result = entity.CalendarGuid;
			break;
		case 2:
			result = entity.IsOverallocated;
			break;
		case 3:
			result = entity.IsGeneric;
			break;
		case 4:
			result = entity.IsUnassigned;
			break;
		case 5:
			result = entity.MaxUnits;
			break;
		case 6:
			result = entity.Contour;
			break;
		case 7:
			result = entity.Usage;
			break;
		case 8:
			result = entity.Type;
			break;
		case 9:
			result = entity.Work;
			break;
		case 10:
			result = entity.Cost;
			break;
		case 11:
			result = entity.CostPerUse;
			break;
		case 12:
			result = entity.StandardRate;
			break;
		case 13:
			result = entity.OvertimeRate;
			break;
		case 14:
			result = entity.AccrueAt;
			break;
		case 15:
			result = entity.CostRateTable;
			break;
		case 16:
			result = entity.CanLevel;
			break;
		case 17:
			result = entity.OutSource;
			break;
		case 18:
			result = entity.ActualCost;
			break;
		case 19:
			result = entity.ActualOvertimeCost;
			break;
		case 20:
			result = entity.OvertimeCost;
			break;
		case 21:
			result = entity.RemainingCost;
			break;
		case 22:
			result = entity.RemainingOvertimeCost;
			break;
		case 23:
			result = entity.PeakUnits;
			break;
		case 24:
			result = entity.OvertimeWork;
			break;
		case 25:
			result = entity.ActualOvertimeWork;
			break;
		case 26:
			result = entity.ActualWork;
			break;
		case 27:
			result = entity.RemainingOvertimeWork;
			break;
		case 28:
			result = entity.RemainingWork;
			break;
		case 29:
			result = entity.RegularWork;
			break;
		case 30:
			result = entity.Id;
			break;
		case 33:
			result = entity.IsBudget;
			break;
		case 31:
			result = entity.BudgetWork;
			break;
		case 32:
			result = entity.BudgetCost;
			break;
		case 34:
			result = entity.Start;
			break;
		case 35:
			result = entity.Finish;
			break;
		case 36:
			result = ((entity.Work != 0) ? ((object)(int)((double)entity.ActualWork * 100.0 / (double)entity.Work + 0.5)) : ((object)0));
			break;
		}
		return result;
	}

	private static object GetValueForAssignment(AssignmentExternalData entity, int ordinal)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected I4, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		object result = null;
		AssignmentPropertyOrdinal val = (AssignmentPropertyOrdinal)ordinal;
		switch ((int)val)
		{
		case 0:
			result = entity.Guid;
			break;
		case 1:
			result = entity.ProjectGuid;
			break;
		case 2:
			result = entity.TaskGuid;
			break;
		case 3:
			result = entity.AssignedProjectGuid;
			break;
		case 4:
			result = entity.AssignedResourceGuid;
			break;
		case 5:
			result = entity.RequestedProjectGuid;
			break;
		case 6:
			result = entity.RequestedResourceGuid;
			break;
		case 7:
			result = entity.Work;
			break;
		case 8:
			result = entity.HowToAssign;
			break;
		case 9:
			result = entity.Delay;
			break;
		case 10:
			result = entity.Start;
			break;
		case 11:
			result = entity.Finish;
			break;
		case 12:
			result = entity.ActualWorkContour;
			break;
		case 13:
			result = entity.CostRateTable;
			break;
		case 14:
			result = entity.Units;
			break;
		case 15:
			result = entity.ActualCost;
			break;
		case 16:
			result = entity.Cost;
			break;
		case 17:
			result = entity.RemainingWorkContour;
			break;
		case 18:
			result = entity.AssignAtRequestedUnits;
			break;
		case 19:
			result = entity.IsOverallocated;
			break;
		case 20:
			result = entity.OvertimeWork;
			break;
		case 21:
			result = entity.PercentWorkComplete;
			break;
		case 22:
			result = entity.ActualOvertimeWorkContour;
			break;
		case 23:
			result = entity.ActualCostContour;
			break;
		case 24:
			result = entity.LevelingDelay;
			break;
		case 25:
			result = entity.ActualStart;
			break;
		case 26:
			result = entity.ActualFinish;
			break;
		case 27:
			result = entity.ActualOvertimeCost;
			break;
		case 28:
			result = entity.ActualOvertimeWork;
			break;
		case 29:
			result = entity.ActualWork;
			break;
		case 30:
			result = entity.OvertimeCost;
			break;
		case 31:
			result = entity.RemainingOvertimeCost;
			break;
		case 32:
			result = entity.RemainingOvertimeWork;
			break;
		case 33:
			result = entity.RemainingCost;
			break;
		case 34:
			result = entity.RemainingWork;
			break;
		case 35:
			result = entity.RegularWork;
			break;
		case 36:
			result = entity.Stop;
			break;
		case 37:
			result = entity.Resume;
			break;
		case 38:
			result = entity.BudgetWork;
			break;
		case 39:
			result = entity.BudgetCost;
			break;
		case 42:
			result = entity.MaterialRateFormat;
			break;
		case 45:
			result = entity.SysIgnoreResourceCalendar;
			break;
		}
		return result;
	}

	private static object GetValueForDependency(DependencyExternalData entity, int ordinal)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected I4, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		object result = null;
		DependencyPropertyOrdinal val = (DependencyPropertyOrdinal)ordinal;
		switch ((int)val)
		{
		case 0:
			result = entity.Guid;
			break;
		case 1:
			result = entity.ProjectGuid;
			break;
		case 2:
			result = entity.TaskGuid;
			break;
		case 3:
			result = entity.PredecessorProjectGuid;
			break;
		case 4:
			result = entity.PredecessorTaskGuid;
			break;
		case 5:
			result = entity.LeadLagTime;
			break;
		case 6:
			result = entity.LeadLagType;
			break;
		case 7:
			result = entity.Type;
			break;
		}
		return result;
	}

	private SqlCommand GetColumnNamesAndValues(ProjectDalLocal projectDalLocal, AttributeInfo attributeInfo, PrimaryKeyInfo[] keyInfo, object entity, string tableName, int ordinalCount, int revisionCounter)
	{
		return GetColumnNamesAndValues(projectDalLocal, attributeInfo, keyInfo, entity, tableName, ordinalCount, revisionCounter, fCostResource: false);
	}

	private SqlCommand GetColumnNamesAndValues(ProjectDalLocal projectDalLocal, AttributeInfo attributeInfo, PrimaryKeyInfo[] keyInfo, object entity, string tableName, int ordinalCount, int revisionCounter, bool fCostResource)
	{
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Invalid comparison between Unknown and I4
		if (entity == null)
		{
			return null;
		}
		int num = keyInfo.Length - 1;
		tableName = PSDatabaseUtility.GetSiteSelectionSqlFunctionCall(tableName);
		tableName = SchemaQualifiedUtilities.EnsureDatabaseObjectIsSchemaQualified(_store.GetSchemaName(_dal), tableName);
		StringBuilder stringBuilder = new StringBuilder();
		List<SqlParameter> list = new List<SqlParameter>();
		stringBuilder.Append("UPDATE " + tableName + " SET ");
		for (int i = 0; i < keyInfo.Length; i++)
		{
			list.Add(DAL.SubDal.CreateStoredProcedureParameter("@p" + i, keyInfo[i].Value, DbType.Guid, ParameterDirection.Input));
		}
		for (int j = 0; j < ordinalCount; j++)
		{
			if (entity is Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Task && (j == 13 || j == 8 || j == 9))
			{
				continue;
			}
			AttributeCommon attributeCommon = attributeInfo.Attribute[j];
			PropertyInfo propertyInfo = attributeInfo.Property[j];
			if (!(propertyInfo != null) || string.IsNullOrEmpty(attributeCommon.SqlName) || (fCostResource && entity is AssignmentExternalData && (int)attributeCommon.MspConversionType == 8))
			{
				continue;
			}
			object value = GetValue(entity, j);
			value = Microsoft.Office.Project.Server.BusinessLayer.Convert.ToDatabase.FromWebProj.Convert(attributeCommon.MspConversionType, value);
			object normalizedValue = null;
			bool flag = false;
			if (entity is Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Task && (j == 10 || j == 11 || j == 12))
			{
				flag = true;
				normalizedValue = value;
			}
			if ((flag || GetNormalizedValue(value, attributeCommon, out normalizedValue)) && !PrimaryKeyInfo.Contains(keyInfo, j))
			{
				if (num++ >= keyInfo.Length)
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(attributeCommon.SqlName + " = @p" + num);
				SqlDbType normalizedType = GetNormalizedType(propertyInfo.PropertyType);
				SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@p" + num, (normalizedValue == null) ? DBNull.Value : normalizedValue, normalizedType, ParameterDirection.Input);
				if (entity is TaskExternalData && j == 49)
				{
					sqlParameter.SqlDbType = SqlDbType.Decimal;
					sqlParameter.Precision = 25;
					sqlParameter.Scale = 10;
				}
				else if (normalizedType == SqlDbType.Decimal)
				{
					sqlParameter.Precision = Math.Max(sqlParameter.Precision, (byte)25);
					sqlParameter.Scale = Math.Max(sqlParameter.Scale, (byte)6);
				}
				list.Add(sqlParameter);
			}
		}
		stringBuilder.Append(", MOD_DATE = @p" + (num + 1) + ", MOD_REV_COUNTER = @p" + (num + 2));
		list.Add(DAL.SubDal.CreateStoredProcedureParameter("@p" + (num + 1), projectDalLocal.SqlNow, DbType.DateTime, ParameterDirection.Input));
		list.Add(DAL.SubDal.CreateStoredProcedureParameter("@p" + (num + 2), revisionCounter, DbType.Int32, ParameterDirection.Input));
		stringBuilder.Append(" WHERE ");
		for (int k = 0; k < keyInfo.Length; k++)
		{
			if (k > 0)
			{
				stringBuilder.Append(" AND ");
			}
			stringBuilder.Append(keyInfo[k].SqlName + " = @p" + k);
		}
		if (num != keyInfo.Length - 1)
		{
			return CreateSqlCommand(stringBuilder.ToString(), list.ToArray());
		}
		return null;
	}

	private T GetColumnNamesAndValues<T>(ProjectDalLocal projectDalLocal, AttributeInfo attributeInfo, PrimaryKeyInfo[] keyInfo, object entity, string tableName, int ordinalCount) where T : IIndexableUdt, new()
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		T result = new T();
		for (int i = 0; i < keyInfo.Length; i++)
		{
			string sqlName = keyInfo[i].SqlName;
			object value = keyInfo[i].Value;
			result[sqlName] = value;
		}
		for (int j = 0; j < ordinalCount; j++)
		{
			if (entity is Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Task && (j == 13 || j == 8 || j == 9))
			{
				continue;
			}
			AttributeCommon attributeCommon = attributeInfo.Attribute[j];
			PropertyInfo propertyInfo = attributeInfo.Property[j];
			if (!(propertyInfo != null) || string.IsNullOrEmpty(attributeCommon.SqlName))
			{
				continue;
			}
			object value2 = GetValue(entity, j);
			value2 = Microsoft.Office.Project.Server.BusinessLayer.Convert.ToDatabase.FromWebProj.Convert(attributeCommon.MspConversionType, value2);
			object normalizedValue = null;
			bool flag = false;
			if (entity is Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency.Task && (j == 10 || j == 11 || j == 12))
			{
				flag = true;
				normalizedValue = value2;
			}
			if ((!flag && !GetNormalizedValue(value2, attributeCommon, out normalizedValue)) || PrimaryKeyInfo.Contains(keyInfo, j))
			{
				continue;
			}
			try
			{
				if (normalizedValue != null && normalizedValue.GetType() == typeof(double))
				{
					normalizedValue = System.Convert.ToDecimal((double)normalizedValue);
				}
				string sqlName2 = attributeCommon.SqlName;
				object value3 = normalizedValue;
				result[sqlName2] = value3;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6890018u, ULSCat.msoulscat_PS_Database, ULSTraceLevel.High, "Unable to convert field: {0}, exception: {1}", attributeInfo.Attribute[j].SqlName, ex);
			}
		}
		return result;
	}

	[ReflectionPermission(SecurityAction.Demand, Unrestricted = true)]
	private IEnumerable<SqlCommand> GetSqlForEntitySave(ProjectDalLocal projectDalLocal, SchedulingDataTypes type, ModificationData modData)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I8
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Invalid comparison between Unknown and I8
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Invalid comparison between Unknown and I8
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Invalid comparison between Unknown and I8
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Invalid comparison between Unknown and I8
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Invalid comparison between Unknown and I8
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Invalid comparison between Unknown and I8
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Invalid comparison between Unknown and I8
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Invalid comparison between Unknown and I8
		Guid projectUid = projectDalLocal.ProjectUid;
		SchedulingEngineData engineData = projectDalLocal.SchedulingData.EngineData;
		int revisionCounter = projectDalLocal.RevisionCounter;
		List<SqlCommand> list = new List<SqlCommand>();
		if ((long)type == 1)
		{
			AttributeInfo attributeInfo = new AttributeInfo(projectDalLocal.Schema, (SchedulingDataTypes)1, 23);
			for (int i = 0; i < modData.Projects.Count; i++)
			{
				Guid guid = modData.Projects[i].Guid;
				if ((-3521633 & modData.Projects[i].Changes) != 0)
				{
					projectDalLocal.ScheduleChanged = true;
					list.Add(GetColumnNamesAndValues(projectDalLocal, attributeInfo, new PrimaryKeyInfo[1]
					{
						new PrimaryKeyInfo("PROJ_UID", guid, 0)
					}, engineData.Projects[guid], "MSP_PROJECTS", 23, revisionCounter));
				}
			}
		}
		if ((long)type == 2)
		{
			AttributeInfo attributeInfo2 = new AttributeInfo(projectDalLocal.Schema, (SchedulingDataTypes)2, 73);
			for (int j = 0; j < modData.Tasks.Count; j++)
			{
				Guid guid = modData.Tasks[j].Guid;
				if ((-2539347874292225L & modData.Tasks[j].Changes) != 0)
				{
					projectDalLocal.ScheduleChanged = true;
					list.Add(GetColumnNamesAndValues(projectDalLocal, attributeInfo2, new PrimaryKeyInfo[2]
					{
						new PrimaryKeyInfo("TASK_UID", guid, 0),
						new PrimaryKeyInfo("PROJ_UID", projectUid, -1)
					}, engineData.Tasks[guid], "MSP_TASKS", 73, revisionCounter));
				}
			}
		}
		if ((long)type == 4)
		{
			AttributeInfo attributeInfo3 = new AttributeInfo(projectDalLocal.Schema, (SchedulingDataTypes)4, 37);
			for (int k = 0; k < modData.Resources.Count; k++)
			{
				Guid guid = modData.Resources[k].Guid;
				if ((-8590098907L & modData.Resources[k].Changes) != 0)
				{
					projectDalLocal.ScheduleChanged = true;
					list.Add(GetColumnNamesAndValues(projectDalLocal, attributeInfo3, new PrimaryKeyInfo[2]
					{
						new PrimaryKeyInfo("RES_UID", guid, 0),
						new PrimaryKeyInfo("PROJ_UID", projectUid, -1)
					}, engineData.Resources[guid], "MSP_PROJECT_RESOURCES", 37, revisionCounter));
				}
			}
		}
		if ((long)type == 8)
		{
			AttributeInfo attributeInfo4 = new AttributeInfo(projectDalLocal.Schema, (SchedulingDataTypes)8, 46);
			string text = "MSP_TVF_ASSIGNMENTS(@siteId)";
			for (int l = 0; l < modData.Assignments.Count; l++)
			{
				Guid guid = modData.Assignments[l].Guid;
				if ((-3298564641129L & modData.Assignments[l].Changes) != 0)
				{
					AssignmentProperties val = (AssignmentProperties)modData.Assignments[l].Changes;
					if ((long)(val & 0x400) != 0 || (long)(val & 0x800) != 0 || (val & 0x1000000000L) != 0 || (val & 0x2000000000L) != 0)
					{
						list.Add(CreateSqlCommand(string.Format(CultureInfo.InvariantCulture, "UPDATE [" + _store.GetSchemaName(_dal) + "]." + text + " SET ASSN_TD_MOD_COUNTER={0} WHERE ASSN_UID='{1}'", new object[2] { projectDalLocal.RevisionCounter, guid }), (SqlParameter[])null));
					}
					projectDalLocal.ScheduleChanged = true;
					list.Add(GetColumnNamesAndValues(projectDalLocal, attributeInfo4, new PrimaryKeyInfo[1]
					{
						new PrimaryKeyInfo("ASSN_UID", guid, 0)
					}, engineData.Assignments[guid], "MSP_ASSIGNMENTS", 46, revisionCounter));
				}
			}
		}
		if ((long)type == 32)
		{
			AttributeInfo attributeInfo5 = new AttributeInfo(projectDalLocal.Schema, (SchedulingDataTypes)32, 8);
			for (int m = 0; m < modData.Dependencies.Count; m++)
			{
				Guid guid = modData.Dependencies[m].Guid;
				projectDalLocal.ScheduleChanged = true;
				list.Add(GetColumnNamesAndValues(projectDalLocal, attributeInfo5, new PrimaryKeyInfo[1]
				{
					new PrimaryKeyInfo("LINK_UID", guid, 0)
				}, engineData.Dependencies[guid], "MSP_LINKS", 8, revisionCounter));
			}
		}
		return list;
	}

	[ReflectionPermission(SecurityAction.Demand, Unrestricted = true)]
	private IEnumerable<SqlCommand> GetSqlForEntitySave(ProjectDalLocal projectDalLocal, NodeConsistencyDataTypes type)
	{
		Guid projectUid = projectDalLocal.ProjectUid;
		SchedulingData schedulingData = projectDalLocal.SchedulingData;
		int revisionCounter = projectDalLocal.RevisionCounter;
		List<SqlCommand> list = new List<SqlCommand>();
		if (type == NodeConsistencyDataTypes.Project)
		{
			AttributeInfo attributeInfo = new AttributeInfo(projectDalLocal.SchemaNC, type, 10);
			AttributeInfo attributeInfo2 = new AttributeInfo(projectDalLocal.Schema, (SchedulingDataTypes)1, 23);
			foreach (IProjectNodeConsistency project in schedulingData.NodeConsistencyData.Projects)
			{
				if (project.IsDirty)
				{
					Guid guid = project.guid;
					list.Add(GetColumnNamesAndValues(projectDalLocal, attributeInfo, new PrimaryKeyInfo[1]
					{
						new PrimaryKeyInfo("PROJ_UID", guid, 0)
					}, schedulingData.NodeConsistencyData.Projects[guid], "MSP_PROJECTS", 10, revisionCounter));
					list.Add(GetColumnNamesAndValues(projectDalLocal, attributeInfo2, new PrimaryKeyInfo[1]
					{
						new PrimaryKeyInfo("PROJ_UID", guid, 0)
					}, schedulingData.EngineData.Projects[guid], "MSP_PROJECTS", 23, revisionCounter));
				}
			}
		}
		if (type == NodeConsistencyDataTypes.Task)
		{
			AttributeInfo attributeInfo3 = new AttributeInfo(projectDalLocal.SchemaNC, type, 16);
			AttributeInfo attributeInfo4 = new AttributeInfo(projectDalLocal.Schema, (SchedulingDataTypes)2, 73);
			foreach (ITaskNodeConsistency task in schedulingData.NodeConsistencyData.Tasks)
			{
				if (task.IsDirty && !task.fNull)
				{
					Guid guid = task.guid;
					list.Add(GetColumnNamesAndValues(projectDalLocal, attributeInfo3, new PrimaryKeyInfo[2]
					{
						new PrimaryKeyInfo("TASK_UID", guid, 0),
						new PrimaryKeyInfo("PROJ_UID", projectUid, -1)
					}, schedulingData.NodeConsistencyData.Tasks[guid], "MSP_TASKS", 16, revisionCounter));
					list.Add(GetColumnNamesAndValues(projectDalLocal, attributeInfo4, new PrimaryKeyInfo[2]
					{
						new PrimaryKeyInfo("TASK_UID", guid, 0),
						new PrimaryKeyInfo("PROJ_UID", projectUid, -1)
					}, schedulingData.EngineData.Tasks[guid], "MSP_TASKS", 73, revisionCounter));
				}
			}
		}
		if (type == NodeConsistencyDataTypes.Resource)
		{
			AttributeInfo attributeInfo5 = new AttributeInfo(projectDalLocal.SchemaNC, type, 7);
			AttributeInfo attributeInfo6 = new AttributeInfo(projectDalLocal.Schema, (SchedulingDataTypes)4, 37);
			foreach (IResourceNodeConsistency resource in schedulingData.NodeConsistencyData.Resources)
			{
				if (resource.IsDirty)
				{
					Guid guid = resource.guid;
					list.Add(GetColumnNamesAndValues(projectDalLocal, attributeInfo5, new PrimaryKeyInfo[2]
					{
						new PrimaryKeyInfo("RES_UID", guid, 0),
						new PrimaryKeyInfo("PROJ_UID", projectUid, -1)
					}, schedulingData.NodeConsistencyData.Resources[guid], "MSP_PROJECT_RESOURCES", 7, revisionCounter));
					list.Add(GetColumnNamesAndValues(projectDalLocal, attributeInfo6, new PrimaryKeyInfo[2]
					{
						new PrimaryKeyInfo("RES_UID", guid, 0),
						new PrimaryKeyInfo("PROJ_UID", projectUid, -1)
					}, schedulingData.EngineData.Resources[guid], "MSP_PROJECT_RESOURCES", 37, revisionCounter));
				}
			}
		}
		if (type == NodeConsistencyDataTypes.Assignment)
		{
			AttributeInfo attributeInfo7 = new AttributeInfo(projectDalLocal.SchemaNC, type, 6);
			AttributeInfo attributeInfo8 = new AttributeInfo(projectDalLocal.Schema, (SchedulingDataTypes)8, 46);
			List<AssignmentExternalFieldsUdtRecord> list2 = new List<AssignmentExternalFieldsUdtRecord>();
			List<AssignmentNodeConsistencyFieldsUdtRecord> list3 = new List<AssignmentNodeConsistencyFieldsUdtRecord>();
			foreach (IAssignmentNodeConsistency assignment in schedulingData.NodeConsistencyData.Assignments)
			{
				if (assignment.IsDirty)
				{
					Guid guid = assignment.guid;
					list3.Add(GetColumnNamesAndValues<AssignmentNodeConsistencyFieldsUdtRecord>(projectDalLocal, attributeInfo7, new PrimaryKeyInfo[2]
					{
						new PrimaryKeyInfo("ASSN_UID", guid, 0),
						new PrimaryKeyInfo("PROJ_UID", projectUid, -1)
					}, schedulingData.NodeConsistencyData.Assignments[guid], "MSP_ASSIGNMENTS", 6));
					list2.Add(GetColumnNamesAndValues<AssignmentExternalFieldsUdtRecord>(projectDalLocal, attributeInfo8, new PrimaryKeyInfo[1]
					{
						new PrimaryKeyInfo("ASSN_UID", guid, 0)
					}, schedulingData.EngineData.Assignments[guid], "MSP_ASSIGNMENTS", 46));
				}
			}
			ISqlBatchRequest sqlBatchRequest = _dal.GetSqlBatchRequest("WriteNCData");
			UpdateAssignmentNodeConsistencyFieldsDataTable(sqlBatchRequest, list3, revisionCounter);
			UpdateAssignmentExternalFieldsDataTable(sqlBatchRequest, list2, revisionCounter);
			sqlBatchRequest.ProcessRequests();
		}
		if (type == NodeConsistencyDataTypes.Calendar)
		{
			AttributeInfo attributeInfo9 = new AttributeInfo(projectDalLocal.SchemaNC, type, 3);
			foreach (ICalendarNodeConsistency calendar in schedulingData.NodeConsistencyData.Calendars)
			{
				if (calendar.IsDirty)
				{
					Guid guid = calendar.guid;
					list.Add(GetColumnNamesAndValues(projectDalLocal, attributeInfo9, new PrimaryKeyInfo[2]
					{
						new PrimaryKeyInfo("CAL_UID", guid, 0),
						new PrimaryKeyInfo("PROJ_UID", projectUid, -1)
					}, schedulingData.NodeConsistencyData.Calendars[guid], "MSP_PROJECT_CALENDARS", 3, revisionCounter));
				}
			}
		}
		return list;
	}

	[ReflectionPermission(SecurityAction.Demand, Unrestricted = true)]
	private void GetSqlForProjectSave(ProjectDalLocal projectDalLocal, ModificationData modData, int revisionCounter)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		SchedulingEngineData engineData = projectDalLocal.SchedulingData.EngineData;
		if (engineData != null && ((ISchedulingEngineDataTable)engineData.Projects).Count + ((ISchedulingEngineDataTable)engineData.Tasks).Count + ((ISchedulingEngineDataTable)engineData.Resources).Count + ((ISchedulingEngineDataTable)engineData.Assignments).Count + ((ISchedulingEngineDataTable)engineData.Dependencies).Count != 0)
		{
			ISqlBatchRequest saveProjectBatch = _dal.GetSqlBatchRequest("GetSqlForProjectSave");
			List<SqlCommand> list = new List<SqlCommand>();
			SchedulingDataTypes[] array = (SchedulingDataTypes[])(object)new SchedulingDataTypes[5]
			{
				(SchedulingDataTypes)1,
				(SchedulingDataTypes)2,
				(SchedulingDataTypes)4,
				(SchedulingDataTypes)8,
				(SchedulingDataTypes)32
			};
			foreach (SchedulingDataTypes type in array)
			{
				list.AddRange(GetSqlForEntitySave(projectDalLocal, type, modData));
			}
			list.Where((SqlCommand cmd) => cmd != null).Apply(delegate(SqlCommand cmd)
			{
				saveProjectBatch.RequestExecuteNonQuery(cmd);
			});
			saveProjectBatch.ProcessRequests();
		}
	}

	[ReflectionPermission(SecurityAction.Demand, Unrestricted = true)]
	private bool GetSqlForNodeConsistencySave(ProjectDalLocal projectDalLocal, int revisionCounter)
	{
		SchedulingData schedulingData = projectDalLocal.SchedulingData;
		if (schedulingData.NodeConsistencyData == null)
		{
			return false;
		}
		if (schedulingData.NodeConsistencyData.Projects.Count + schedulingData.NodeConsistencyData.Tasks.Count + schedulingData.NodeConsistencyData.Resources.Count + schedulingData.NodeConsistencyData.Assignments.Count + schedulingData.NodeConsistencyData.Calendars.Count == 0)
		{
			return false;
		}
		List<SqlCommand> list = new List<SqlCommand>();
		NodeConsistencyDataTypes[] array = new NodeConsistencyDataTypes[5]
		{
			NodeConsistencyDataTypes.Project,
			NodeConsistencyDataTypes.Task,
			NodeConsistencyDataTypes.Resource,
			NodeConsistencyDataTypes.Assignment,
			NodeConsistencyDataTypes.Calendar
		};
		foreach (NodeConsistencyDataTypes type in array)
		{
			list.AddRange(GetSqlForEntitySave(projectDalLocal, type));
		}
		if (list.Any((SqlCommand cmd) => cmd != null))
		{
			ISqlBatchRequest saveProjectNCBatch = _dal.GetSqlBatchRequest("GetSqlForNodeConsistencySave");
			list.Where((SqlCommand cmd) => cmd != null).Apply(delegate(SqlCommand cmd)
			{
				saveProjectNCBatch.RequestExecuteNonQuery(cmd);
			});
			saveProjectNCBatch.ProcessRequests();
			return true;
		}
		return false;
	}

	public void SaveAssignmentResource(ProjectDataSet dataset, int revisionCounter)
	{
		if (dataset.Assignment.Rows.Count > 0)
		{
			UpdateDataTableIgnoreNullValues(EntityData.Assignment.TableInfo, dataset.Assignment, DataRowState.Modified, revisionCounter);
		}
	}

	public void SaveBookingType(ProjectDataSet dataset, int revisionCounter)
	{
		if (dataset.ProjectResource.Rows.Count > 0)
		{
			UpdateDataTableIgnoreNullValues(EntityData.ResourceBookingTypeTableInfo, dataset.ProjectResource, DataRowState.Modified, revisionCounter);
		}
	}

	public void HandleTaskNullFields(ProjectDataSet dataset, int revisionCounter)
	{
		bool flag = false;
		DataTable dataTable = new DataTable("MSP_TASKS");
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataColumn column = new DataColumn("PROJ_UID", typeof(Guid));
		dataTable.Columns.Add(column);
		column = new DataColumn("TASK_UID", typeof(Guid));
		dataTable.Columns.Add(column);
		column = new DataColumn("TASK_CONSTRAINT_DATE", typeof(DateTime));
		dataTable.Columns.Add(column);
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		dataSet.Tables.Add(dataTable);
		for (int i = 0; i < dataset.Task.Rows.Count; i++)
		{
			ProjectDataSet.TaskRow taskRow = dataset.Task[i];
			if (!taskRow.IsTASK_CONSTRAINT_TYPENull() && (taskRow.TASK_CONSTRAINT_TYPE == 0 || taskRow.TASK_CONSTRAINT_TYPE == 1))
			{
				DataRow dataRow = dataSet.Tables["MSP_TASKS"].NewRow();
				dataSet.Tables["MSP_TASKS"].Rows.Add(dataRow);
				dataRow.AcceptChanges();
				dataRow["PROJ_UID"] = taskRow.PROJ_UID;
				dataRow["TASK_UID"] = taskRow.TASK_UID;
				dataRow["TASK_CONSTRAINT_DATE"] = DBNull.Value;
				flag = true;
			}
		}
		if (flag)
		{
			UpdateDataTable(EntityData.Task.TableInfo, dataSet.Tables["MSP_TASKS"], DataRowState.Modified, revisionCounter);
		}
	}

	public void HandleTaskNullFields(SchedulingEngineData engineData, ModificationData modData, int revisionCounter)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (modData == null)
		{
			return;
		}
		DataTable dataTable = new DataTable("MSP_TASKS");
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataColumn column = new DataColumn("PROJ_UID", typeof(Guid));
		dataTable.Columns.Add(column);
		column = new DataColumn("TASK_UID", typeof(Guid));
		dataTable.Columns.Add(column);
		column = new DataColumn("TASK_ACT_FINISH", typeof(DateTime));
		dataTable.Columns.Add(column);
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		dataSet.Tables.Add(dataTable);
		for (int i = 0; i < modData.Tasks.Count; i++)
		{
			Guid guid = modData.Tasks[i].Guid;
			ITask val = engineData.Tasks[guid];
			if (AbsDateTime.op_Implicit(val.ActualFinish) == DateTime.MinValue || AbsDateTime.op_Implicit(val.ActualFinish) == WinConst.s_min_date)
			{
				DataRow dataRow = dataSet.Tables["MSP_TASKS"].NewRow();
				dataSet.Tables["MSP_TASKS"].Rows.Add(dataRow);
				dataRow.AcceptChanges();
				dataRow["PROJ_UID"] = val.ProjectGuid;
				dataRow["TASK_UID"] = val.Guid;
				dataRow["TASK_ACT_FINISH"] = DBNull.Value;
				flag = true;
			}
		}
		if (flag)
		{
			UpdateDataTable(EntityData.Task.TableInfo, dataSet.Tables["MSP_TASKS"], DataRowState.Modified, revisionCounter);
		}
	}

	public void HandleAssignmentNullFields(SchedulingEngineData engineData, ModificationData modData, int revisionCounter)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (modData == null)
		{
			return;
		}
		DataTable dataTable = new DataTable("MSP_ASSIGNMENTS");
		dataTable.Locale = CultureInfo.InvariantCulture;
		DataColumn column = new DataColumn("PROJ_UID", typeof(Guid));
		dataTable.Columns.Add(column);
		column = new DataColumn("ASSN_UID", typeof(Guid));
		dataTable.Columns.Add(column);
		column = new DataColumn("ASSN_ACT_FINISH", typeof(DateTime));
		dataTable.Columns.Add(column);
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		dataSet.Tables.Add(dataTable);
		for (int i = 0; i < modData.Assignments.Count; i++)
		{
			Guid guid = modData.Assignments[i].Guid;
			IAssignment val = engineData.Assignments[guid];
			if (AbsDateTime.op_Implicit(val.ActualFinish) == DateTime.MinValue || AbsDateTime.op_Implicit(val.ActualFinish) == WinConst.s_min_date)
			{
				DataRow dataRow = dataSet.Tables["MSP_ASSIGNMENTS"].NewRow();
				dataSet.Tables["MSP_ASSIGNMENTS"].Rows.Add(dataRow);
				dataRow.AcceptChanges();
				dataRow["PROJ_UID"] = val.ProjectGuid;
				dataRow["ASSN_UID"] = val.Guid;
				dataRow["ASSN_ACT_FINISH"] = DBNull.Value;
				flag = true;
			}
		}
		if (flag)
		{
			UpdateDataTable(EntityData.Assignment.TableInfo, dataSet.Tables["MSP_ASSIGNMENTS"], DataRowState.Modified, revisionCounter);
		}
	}

	private void SaveEnterpriseResources(Guid projectUid, ProjectDataSet dataset, int revisionCounter)
	{
		Hashtable hashtable = new Hashtable(dataset.ProjectResource.Rows.Count);
		for (int i = 0; i < dataset.ProjectResource.Rows.Count; i++)
		{
			ProjectDataSet.ProjectResourceRow projectResourceRow = dataset.ProjectResource[i];
			if (projectResourceRow["RES_IS_ENTERPRISE_RESOURCE"] != DBNull.Value && (bool)projectResourceRow["RES_IS_ENTERPRISE_RESOURCE"])
			{
				hashtable[projectResourceRow.RES_UID] = null;
			}
		}
		if (hashtable.Count > 0)
		{
			AddEnterpriseResources(projectUid, hashtable.Keys.Cast<Guid>().ToSet(), revisionCounter);
		}
	}

	private void SaveEnterpriseCalendars(Guid projectUid, ProjectDataSet dataset, int revisionCounter)
	{
		Hashtable hashtable = new Hashtable();
		for (int i = 0; i < dataset.Project.Rows.Count; i++)
		{
			ProjectDataSet.ProjectRow projectRow = dataset.Project[i];
			if (!projectRow.IsCAL_UIDNull())
			{
				hashtable[projectRow.CAL_UID] = null;
			}
		}
		for (int j = 0; j < dataset.Task.Rows.Count; j++)
		{
			ProjectDataSet.TaskRow taskRow = dataset.Task[j];
			if (!taskRow.IsTASK_CAL_UIDNull())
			{
				hashtable[taskRow.TASK_CAL_UID] = null;
			}
		}
		if (hashtable.Count > 0)
		{
			AddEnterpriseCalendars(projectUid, hashtable.Keys.Cast<Guid>().ToSet(), revisionCounter);
		}
	}

	private void SaveUserChanges(ProjectDalLocal projectDalLocal, DataRowState operation)
	{
		Guid projectUid = projectDalLocal.ProjectUid;
		_dal.Context.Error.SendTraceTag(947154290u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP:       Entering SaveUserChanges.", projectUid);
		ProjectDataSet userData = projectDalLocal.SchedulingData.UserData;
		int revisionCounter = projectDalLocal.RevisionCounter;
		if (userData.Project.Rows.Count > 0)
		{
			UpdateDataTableIgnoreNullValues(EntityData.Project.TableInfo, userData.Project, operation, revisionCounter);
		}
		if (userData.Task.Rows.Count > 0)
		{
			UpdateDataTableIgnoreNullValues(EntityData.Task.TableInfo, userData.Task, operation, revisionCounter);
		}
		if (userData.ProjectResource.Rows.Count > 0)
		{
			UpdateDataTableIgnoreNullValues(EntityData.Resource.TableInfo, userData.ProjectResource, operation, revisionCounter);
		}
		if (userData.Assignment.Rows.Count > 0)
		{
			UpdateDataTableIgnoreNullValues(EntityData.Assignment.TableInfo, userData.Assignment, DataRowState.Added | DataRowState.Modified, revisionCounter);
		}
		if (userData.Dependency.Rows.Count > 0)
		{
			UpdateDataTableIgnoreNullValues(EntityData.DependencyTableInfo, userData.Dependency, operation, revisionCounter);
		}
		if (userData.Tables["MSP_PROJECT_CALENDARS"] != null && userData.Tables["MSP_PROJECT_CALENDARS"].Rows.Count > 0)
		{
			UpdateDataTableIgnoreNullValues(EntityData.CalendarTableInfo, userData.Tables["MSP_PROJECT_CALENDARS"], operation, revisionCounter);
		}
		SaveEnterpriseResources(projectUid, userData, revisionCounter);
		SaveEnterpriseCalendars(projectUid, userData, revisionCounter);
		UpdateCustomFieldsForProject(projectUid, userData, revisionCounter);
		if ((operation & DataRowState.Added) != 0 && userData.Assignment.Rows.Count > 0)
		{
			HandleCustomFieldsForGenericResources(projectUid, userData.Assignment, revisionCounter);
		}
		if ((operation & DataRowState.Modified) != 0)
		{
			HandleTaskNullFields(userData, revisionCounter);
		}
		_dal.Context.Error.SendTraceTag(947154291u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP:       Exiting SaveUserChanges.", projectUid);
	}

	public void UpdateCustomFieldsForProject(Guid projectUid, ProjectDataSet dataset, int revisionCount)
	{
		_dal.Context.Error.SendTraceTag(947154292u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP:       Entering UpdateCustomFieldsForProject.", projectUid);
		if (dataset != null)
		{
			if (dataset.ProjectCustomFields != null && dataset.ProjectCustomFields.Rows.Count > 0)
			{
				UpdateDataTable(EntityData.ProjectCustomFieldsTableInfo, dataset.ProjectCustomFields, revisionCount);
			}
			if (dataset.TaskCustomFields != null && dataset.TaskCustomFields.Rows.Count > 0)
			{
				IList<TaskCustFieldValuesAddModUdtRecord> additions = TaskCustFieldValuesAddModUdtRecord.FromTable(dataset.TaskCustomFields.GetChanges(DataRowState.Added), new string[0]);
				IList<TaskCustFieldValuesAddModUdtRecord> updates = TaskCustFieldValuesAddModUdtRecord.FromTable(dataset.TaskCustomFields.GetChanges(DataRowState.Modified), new string[0]);
				IList<TaskCustFieldValuesDeleteUdtRecord> deletions = TaskCustFieldValuesDeleteUdtRecord.FromTable(new DataView(dataset.TaskCustomFields, null, null, DataViewRowState.Deleted).ToTable(), new string[0]);
				UpdateTaskCustomFieldValues(additions, updates, deletions, revisionCount);
			}
			if (dataset.ProjectResourceCustomFields != null && dataset.ProjectResourceCustomFields.Rows.Count > 0)
			{
				UpdateDataTable(EntityData.ProjectResourceCustomFieldsTableInfo, dataset.ProjectResourceCustomFields, revisionCount);
			}
			if (dataset.AssignmentCustomFields != null && dataset.AssignmentCustomFields.Rows.Count > 0)
			{
				IList<AssnCustFieldValuesAddModUdtRecord> additions2 = AssnCustFieldValuesAddModUdtRecord.FromTable(dataset.AssignmentCustomFields.GetChanges(DataRowState.Added), new string[0]);
				IList<AssnCustFieldValuesAddModUdtRecord> updates2 = AssnCustFieldValuesAddModUdtRecord.FromTable(dataset.AssignmentCustomFields.GetChanges(DataRowState.Modified), new string[0]);
				IList<AssnCustFieldValuesDeleteUdtRecord> deletions2 = AssnCustFieldValuesDeleteUdtRecord.FromTable(new DataView(dataset.AssignmentCustomFields, null, null, DataViewRowState.Deleted).ToTable(), new string[0]);
				UpdateAssignmentCustomFieldValues(additions2, updates2, deletions2, revisionCount);
			}
			DataTable dataTable = dataset.Tables["LocalCustomFieldDefinitions"];
			if (dataTable != null && dataTable.Rows.Count > 0)
			{
				UpdateDataTable(EntityData.LocalCustomFieldDefinitions, dataTable, revisionCount);
			}
			DataTable dataTable2 = dataset.Tables["LookupTables"];
			if (dataTable2 != null && dataTable2.Rows.Count > 0)
			{
				UpdateDataTable(EntityData.LocalLookupTables, dataTable2, revisionCount);
			}
			DataTable dataTable3 = dataset.Tables["LookupTableMasks"];
			if (dataTable3 != null && dataTable3.Rows.Count > 0)
			{
				UpdateDataTable(EntityData.LocalLookupTableMasks, dataTable3, revisionCount);
			}
			DataTable dataTable4 = dataset.Tables["LookupTableTrees"];
			if (dataTable4 != null && dataTable4.Rows.Count > 0)
			{
				UpdateDataTable(EntityData.LocalLookupTableTrees, dataTable4, revisionCount);
			}
		}
		_dal.Context.Error.SendTraceTag(947154293u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP:       Exiting UpdateCustomFieldsForProject.", projectUid);
	}

	private void HandleCustomFieldsForGenericResources(Guid projectUid, ProjectDataSet.AssignmentDataTable table, int revisionCounter)
	{
		Hashtable hashtable = new Hashtable();
		for (int i = 0; i < table.Rows.Count; i++)
		{
			ProjectDataSet.AssignmentRow assignmentRow = table[i];
			hashtable[assignmentRow.RES_UID] = null;
		}
		string resUids = PSDBUtility.GuidArrayToCommaDelimitedString(hashtable);
		ResourceDataSet resourceDataSet = _dal.Resource.ReadMinimalDataByUIDList(resUids);
		hashtable.Clear();
		foreach (ResourceDataSet.ResourcesRow resource in resourceDataSet.Resources)
		{
			if (WinProjPropertyValue.IsGenericResource((short)resource.RES_TYPE))
			{
				hashtable[resource.RES_UID] = null;
			}
		}
		if (hashtable.Count > 0)
		{
			WriteCustomFieldsForGenericResources(projectUid, hashtable.Keys.Cast<Guid>().ToSet(), revisionCounter);
		}
	}

	private void SaveNodeConsistencyChanges(ProjectDalLocal projectDalLocal)
	{
		Guid projectUid = projectDalLocal.ProjectUid;
		_dal.Context.Error.SendTraceTag(947154294u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP:       Entering SaveNodeConsistencyChanges.", projectUid);
		if (GetSqlForNodeConsistencySave(projectDalLocal, projectDalLocal.RevisionCounter))
		{
			SaveContourDataChanges(projectDalLocal);
		}
		_dal.Context.Error.SendTraceTag(947154295u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP:       Exiting SaveNodeConsistencyChanges.", projectUid);
	}

	private void SaveSchedulingEngineChanges(ProjectDalLocal projectDalLocal, ModificationData modData)
	{
		Guid projectUid = projectDalLocal.ProjectUid;
		_dal.Context.Error.SendTraceTag(947154296u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP:       Entering SaveSchedulingEngineChanges.", projectUid);
		if (modData != null)
		{
			GetSqlForProjectSave(projectDalLocal, modData, projectDalLocal.RevisionCounter);
		}
		HandleTaskNullFields(projectDalLocal.SchedulingData.EngineData, modData, projectDalLocal.RevisionCounter);
		HandleAssignmentNullFields(projectDalLocal.SchedulingData.EngineData, modData, projectDalLocal.RevisionCounter);
		_dal.Context.Error.SendTraceTag(947154297u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP:       Exiting SaveSchedulingEngineChanges.", projectUid);
	}

	private void SaveTaskIDs(ProjectDalLocal projectDalLocal)
	{
		Guid projectUid = projectDalLocal.ProjectUid;
		_dal.Context.Error.SendTraceTag(947154298u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP:       Entering SaveTaskIDs.", projectUid);
		SchedulingEngineData engineData = projectDalLocal.SchedulingData.EngineData;
		if (engineData == null)
		{
			return;
		}
		Guid[] array = ((IQueryGuid)engineData.Tasks).QueryGuids();
		SortedList<double, ITask> sortedList = new SortedList<double, ITask>(array.Length);
		ISqlBatchRequest sqlBatchRequest = _dal.GetSqlBatchRequest("SaveTaskIDs");
		string text = "MSP_TVF_TASKS(@siteId)";
		for (int i = 0; i < array.Length; i++)
		{
			sortedList[engineData.Tasks[array[i]].Id] = engineData.Tasks[array[i]];
		}
		for (int j = 0; j < array.Length; j++)
		{
			if (!ProjectMain.IsDummyGuid(array[j]))
			{
				sqlBatchRequest.RequestExecuteNonQuery(CreateSqlCommand(string.Format(CultureInfo.InvariantCulture, "UPDATE [" + _store.GetSchemaName(_dal) + "]." + text + " SET TASK_ID={0} WHERE TASK_UID='{1}'", new object[2]
				{
					sortedList.Values.IndexOf(sortedList[engineData.Tasks[array[j]].Id]) - 1,
					array[j]
				})));
			}
		}
		sqlBatchRequest.RequestExecuteNonQuery(CreateSqlCommand(string.Format(CultureInfo.InvariantCulture, "UPDATE [" + _store.GetSchemaName(_dal) + "]." + text + " SET TASK_ID={0} WHERE PROJ_UID ='{1}' AND TASK_TYPE = 1000", new object[2] { -1, projectUid })));
		sqlBatchRequest.ProcessRequests();
		_dal.Context.Error.SendTraceTag(947154480u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP:       Exiting SaveTaskIDs.", projectUid);
	}

	private Hashtable ReadAssignmentContourData(Hashtable guidList)
	{
		Hashtable hashtable = new Hashtable();
		IProjectServerDataReader projectServerDataReader = ReadAssignmentContourData_New(guidList.Keys.Cast<Guid>().ToSet());
		try
		{
			WebProjIProjectServerDataReader webProjIProjectServerDataReader = new WebProjIProjectServerDataReader(projectServerDataReader);
			int ordinal = webProjIProjectServerDataReader.GetOrdinal("ASSN_UID");
			int ordinal2 = webProjIProjectServerDataReader.GetOrdinal("ASSN_CONTOUR_DATA");
			if (ordinal == -1 || ordinal2 == -1)
			{
				throw new ArgumentException("Bad ordinals. SQL sproc must have changed. Should never get here!");
			}
			webProjIProjectServerDataReader.CreateValues(2);
			while (webProjIProjectServerDataReader.Read())
			{
				if (((WebProjGenericDataReader)webProjIProjectServerDataReader).IsValidData(ordinal2))
				{
					hashtable[((WebProjGenericDataReader)webProjIProjectServerDataReader).GetGuid(ordinal)] = ((WebProjGenericDataReader)webProjIProjectServerDataReader).GetByteArray(ordinal2);
				}
				else
				{
					hashtable[((WebProjGenericDataReader)webProjIProjectServerDataReader).GetGuid(ordinal)] = null;
				}
			}
			return hashtable;
		}
		finally
		{
			projectServerDataReader.Close();
		}
	}

	public static bool GetAssignmentContourData(ByteArray contourData, CturWork actualWork, CturWork remainingWork, CturWork actualOvertimeWork, CturWork budgetWork, CturCost budgetCost, ContourExceptions actualExceptions, ContourExceptions remainingExceptions, CturCost actualCost, ProjectContourType contourChanges, out ByteArray newContourData)
	{
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected O, but got Unknown
		bool result = true;
		ArrayList arrayList = new ArrayList();
		ByteArray byteArray = ByteArrayConvert.SetActualWorkContour(actualWork);
		ByteArray byteArray2 = ByteArrayConvert.SetRemainingWorkContour(remainingWork);
		ByteArray byteArray3 = ByteArrayConvert.SetActualWorkContour(actualOvertimeWork);
		ByteArray byteArray4 = ByteArrayConvert.SetActualExceptionsContour(actualExceptions);
		ByteArray val = ByteArrayConvert.SetActualExceptionsContour(remainingExceptions);
		ByteArray byteArray5 = null;
		ByteArray byteArray6 = null;
		ByteArray byteArray7 = ByteArrayConvert.SetActualCostContour(actualCost);
		CheckForChange(contourChanges, ProjectContourType.AssignmentActualWork, SchedulingDal._Pid_ActualWorkTable, arrayList);
		CheckForChange(contourChanges, ProjectContourType.AssignmentRemainingWork, SchedulingDal._Pid_RemainingWorkTable, arrayList);
		CheckForChange(contourChanges, ProjectContourType.AssignmentActualOvertimeWork, SchedulingDal._Pid_ActualOvertimeWorkTable, arrayList);
		arrayList.Add(SchedulingDal._Pid_ActualExceptions);
		if (val != null)
		{
			arrayList.Add(SchedulingDal._Pid_RemainingWorkExceptions);
		}
		CheckForChange(contourChanges, ProjectContourType.AssignmentBudgetWork, SchedulingDal._Pid_BudgetWorkTable, arrayList);
		CheckForChange(contourChanges, ProjectContourType.AssignmentBudgetCost, SchedulingDal._Pid_BudgetCostTable, arrayList);
		CheckForChange(contourChanges, ProjectContourType.AssignmentActualCost, 144u, arrayList);
		int num = 0;
		int num2 = (int)WebProjGenericDataReader.CONTOUR_START;
		if (contourData != null)
		{
			num = (int)WebProjGenericDataReader.GetSizeOfPidsFromContourData(contourData, arrayList);
			num2 = contourData.Data.Length;
		}
		int num3 = num2 - num;
		num3 += ByteCount(contourChanges, ProjectContourType.AssignmentActualWork, byteArray);
		num3 += ByteCount(contourChanges, ProjectContourType.AssignmentRemainingWork, byteArray2);
		num3 += ByteCount(contourChanges, ProjectContourType.AssignmentActualOvertimeWork, byteArray3);
		num3 += ByteCount(contourChanges, contourChanges, byteArray4);
		num3 += ByteCount(contourChanges, contourChanges, val);
		num3 += ByteCount(contourChanges, ProjectContourType.AssignmentBudgetWork, byteArray5);
		num3 += ByteCount(contourChanges, ProjectContourType.AssignmentBudgetCost, byteArray6);
		num3 += ByteCount(contourChanges, ProjectContourType.AssignmentActualCost, byteArray7);
		newContourData = new ByteArray(num3);
		try
		{
			uint endOffset = WebProjGenericDataReader.CopyAndSkipPids(contourData, newContourData, arrayList);
			endOffset = AppendByteArray(contourChanges, ProjectContourType.AssignmentActualWork, newContourData, byteArray, endOffset, SchedulingDal._Pid_ActualWorkTable);
			endOffset = AppendByteArray(contourChanges, ProjectContourType.AssignmentRemainingWork, newContourData, byteArray2, endOffset, SchedulingDal._Pid_RemainingWorkTable);
			endOffset = AppendByteArray(contourChanges, ProjectContourType.AssignmentActualOvertimeWork, newContourData, byteArray3, endOffset, SchedulingDal._Pid_ActualOvertimeWorkTable);
			endOffset = AppendByteArray(contourChanges, contourChanges, newContourData, byteArray4, endOffset, SchedulingDal._Pid_ActualExceptions);
			endOffset = AppendByteArray(contourChanges, contourChanges, newContourData, val, endOffset, SchedulingDal._Pid_RemainingWorkExceptions);
			endOffset = AppendByteArray(contourChanges, ProjectContourType.AssignmentBudgetWork, newContourData, byteArray5, endOffset, SchedulingDal._Pid_BudgetWorkTable);
			endOffset = AppendByteArray(contourChanges, ProjectContourType.AssignmentBudgetCost, newContourData, byteArray6, endOffset, SchedulingDal._Pid_BudgetCostTable);
			endOffset = AppendByteArray(contourChanges, ProjectContourType.AssignmentActualCost, newContourData, byteArray7, endOffset, 144u);
		}
		catch (IndexOutOfRangeException)
		{
			result = false;
			newContourData = null;
		}
		return result;
	}

	public static void CheckForChange(ProjectContourType contourChanges, ProjectContourType contourType, uint pid, ArrayList pidsToReplace)
	{
		if ((contourChanges & contourType) != 0)
		{
			pidsToReplace.Add(pid);
		}
	}

	public static uint AppendByteArray(ProjectContourType contourChanges, ProjectContourType contourType, ByteArray newContourData, ByteArray byteArray, uint endOffset, uint pid)
	{
		if ((contourChanges & contourType) != 0 && byteArray != null)
		{
			return WebProjGenericDataReader.AppendByteArray(newContourData, byteArray, endOffset, pid);
		}
		return endOffset;
	}

	private static int ByteCount(ProjectContourType contourChanges, ProjectContourType contourType, ByteArray byteArray)
	{
		if ((contourChanges & contourType) != 0 && byteArray != null)
		{
			return (int)WebProjGenericDataReader.PID_AND_SIZE + ((byteArray != null && byteArray.Data != null) ? byteArray.Data.Length : 0);
		}
		return 0;
	}

	private void SaveContourDataChanges(ProjectDalLocal projectDalLocal)
	{
		SchedulingData schedulingData = projectDalLocal.SchedulingData;
		SaveResourceContourDataChanges(projectDalLocal, schedulingData);
		SaveAssignmentContourDataChanges(projectDalLocal, schedulingData);
	}

	private void SaveAssignmentContourDataChanges(ProjectDalLocal projectDalLocal, SchedulingData schedulingData)
	{
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Expected O, but got Unknown
		Hashtable hashtable = ReadAssignmentContourData(schedulingData.NodeConsistencyData.Assignments.Data);
		List<AssignmentContourUdtRecord> list = new List<AssignmentContourUdtRecord>();
		foreach (IAssignmentNodeConsistency assignment in schedulingData.NodeConsistencyData.Assignments)
		{
			IAssignment val = schedulingData.EngineData.Assignments[assignment.guid];
			if (val == null)
			{
				continue;
			}
			IAssignmentNodeConsistency assignmentNodeConsistency2 = schedulingData.NodeConsistencyData.Assignments[assignment.guid];
			if (assignmentNodeConsistency2 == null || !assignmentNodeConsistency2.fCost || projectDalLocal.RevisionCounter <= 1)
			{
				CturWork cturWork = null;
				if (val.RemainingOvertimeWork != 0)
				{
					WorkContour val2 = val.RemainingWorkContour.Clone();
					cturWork = Microsoft.Office.Project.Server.BusinessLayer.Convert.ToDataEdit.FromWebProj.ToCturWork(val2.AddScalar(-val.RemainingOvertimeWork));
				}
				else
				{
					cturWork = Microsoft.Office.Project.Server.BusinessLayer.Convert.ToDataEdit.FromWebProj.ToCturWork(val.RemainingWorkContour);
				}
				FixedWorkContour val3 = val.ActualWorkContour;
				if (val.ActualOvertimeWorkContour != null && val3 != null)
				{
					val3 = val3.Subtract(val.ActualOvertimeWorkContour, false);
				}
				CturWork actualWork = Microsoft.Office.Project.Server.BusinessLayer.Convert.ToDataEdit.FromWebProj.ToCturWork(val3);
				CturWork actualOvertimeWork = Microsoft.Office.Project.Server.BusinessLayer.Convert.ToDataEdit.FromWebProj.ToCturWork(val.ActualOvertimeWorkContour);
				CturWork budgetWork = Microsoft.Office.Project.Server.BusinessLayer.Convert.ToDataEdit.FromWebProj.ToCturWork(val.BudgetWorkContour);
				CturCost budgetCost = Microsoft.Office.Project.Server.BusinessLayer.Convert.ToDataEdit.FromWebProj.ToCturCost(val.BudgetCostContour);
				ContourExceptions actualExceptions = new ContourExceptions(val.actualExceptions);
				ByteArray contourData = (ByteArray)hashtable[assignment.guid];
				AssignmentContourUdtRecord assignmentContourRecord = GetAssignmentContourRecord(assignment, val, cturWork, actualWork, actualOvertimeWork, budgetWork, budgetCost, actualExceptions, contourData);
				list.Add(assignmentContourRecord);
			}
		}
		WriteAssignmentContourDataTable(list, projectDalLocal.RevisionCounter);
	}

	private static AssignmentContourUdtRecord GetAssignmentContourRecord(IAssignmentNodeConsistency row, IAssignment assignment, CturWork remainingWork, CturWork actualWork, CturWork actualOvertimeWork, CturWork budgetWork, CturCost budgetCost, ContourExceptions actualExceptions, ByteArray contourData)
	{
		GetAssignmentContourData(contourData, actualWork, remainingWork, actualOvertimeWork, budgetWork, budgetCost, actualExceptions, row.remainingExcept, row.hcostActual, row.ContourChanges, out var newContourData);
		AssignmentContourUdtRecord assignmentContourUdtRecord = new AssignmentContourUdtRecord();
		assignmentContourUdtRecord.ASSN_UID = row.guid;
		assignmentContourUdtRecord.ASSN_CONTOUR_DATA = newContourData.Data;
		assignmentContourUdtRecord.PROJ_UID = assignment.ProjectGuid;
		return assignmentContourUdtRecord;
	}

	private void SaveResourceContourDataChanges(ProjectDalLocal dalLocal, SchedulingData schedulingData)
	{
		List<ResourceContourUdtRecord> list = new List<ResourceContourUdtRecord>();
		foreach (IResourceNodeConsistency resource in schedulingData.NodeConsistencyData.Resources)
		{
			IResource val = schedulingData.EngineData.Resources[resource.guid];
			if (val != null && val.Contour != null)
			{
				ResourceContourUdtRecord resourceContourUdtRecord = new ResourceContourUdtRecord();
				resourceContourUdtRecord.PROJ_UID = schedulingData.ProjectUid;
				resourceContourUdtRecord.RES_UID = resource.guid;
				resourceContourUdtRecord.RES_AVAILABILITY = WebProjDataReader.SetAvailabilityContour(val.Contour).Data;
				list.Add(resourceContourUdtRecord);
			}
		}
		WriteResourceContourDataTable(list, dalLocal.RevisionCounter);
	}

	private static bool RequiresEarnedValueRecalc(ProjectDalLocal projectDalLocal, ProjectDataSet dataset)
	{
		if (projectDalLocal.ScheduleChanged)
		{
			return true;
		}
		for (int i = 0; i < dataset.Task.Rows.Count; i++)
		{
			ProjectDataSet.TaskRow taskRow = dataset.Task[i];
			if (!taskRow.IsTASK_FIXED_COSTNull() || !taskRow.IsTASK_ACT_COSTNull() || !taskRow.IsTASK_FIXED_COST_ACCRUALNull())
			{
				return true;
			}
		}
		for (int j = 0; j < dataset.ProjectResource.Rows.Count; j++)
		{
			ProjectDataSet.ProjectResourceRow projectResourceRow = dataset.ProjectResource[j];
			if (!projectResourceRow.IsRES_STD_RATENull() || !projectResourceRow.IsRES_OVT_RATENull() || !projectResourceRow.IsRES_COST_PER_USENull())
			{
				return true;
			}
		}
		return false;
	}

	private void HandleStaleFlags(ProjectDalLocal projectDalLocal, bool hasWbsChanged)
	{
		Guid projectUid = projectDalLocal.ProjectUid;
		Microsoft.Office.Project.Server.Library.Project.StaleFlags staleFlags = (Microsoft.Office.Project.Server.Library.Project.StaleFlags)0;
		_dal.Context.Error.SendTraceTag(947154481u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP:       Entering HandleStaleFlags.", projectUid);
		if (hasWbsChanged)
		{
			staleFlags |= Microsoft.Office.Project.Server.Library.Project.StaleFlags.WBS;
		}
		if (RequiresEarnedValueRecalc(projectDalLocal, projectDalLocal.SchedulingData.UserData))
		{
			staleFlags |= Microsoft.Office.Project.Server.Library.Project.StaleFlags.EarnedValue;
		}
		if (staleFlags != 0)
		{
			SetProjectStaleFlags(projectDalLocal.ProjectUid, (int)staleFlags, 16);
			if ((staleFlags & Microsoft.Office.Project.Server.Library.Project.StaleFlags.EarnedValue) != 0)
			{
				UpdateProjectAncestorRollups(projectDalLocal.ProjectUid);
			}
		}
		_dal.Context.Error.SendTraceTag(947154482u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP:       Exiting HandleStaleFlags.", projectUid);
	}

	private static void SplitIntoEntities(Hashtable deletedEntities, Hashtable tasks, Hashtable resources, Hashtable assignments, Hashtable dependencies)
	{
		if (deletedEntities == null)
		{
			return;
		}
		foreach (Guid key in deletedEntities.Keys)
		{
			switch ((ProjectExistence.RowType)deletedEntities[key])
			{
			case ProjectExistence.RowType.Assignment:
				assignments[key] = string.Empty;
				break;
			case ProjectExistence.RowType.Dependency:
				dependencies[key] = string.Empty;
				break;
			case ProjectExistence.RowType.Resource:
				resources[key] = string.Empty;
				break;
			case ProjectExistence.RowType.Task:
				tasks[key] = string.Empty;
				break;
			}
		}
	}

	public void RecalcOptIndices(Guid projectUid, int revisionRank, int revisionCounter)
	{
		DataSet allOutlineInfo = _dal.Working.Project.GetAllOutlineInfo(projectUid);
		if (allOutlineInfo == null || allOutlineInfo.Tables.Count < 1 || allOutlineInfo.Tables[0].Rows.Count <= 1)
		{
			return;
		}
		_dal.Context.Error.SendTraceTag(845312822u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Entering RecalcOptIndices: {0}.", projectUid);
		Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(_dal.Context);
		project.AcquireWriteLock(projectUid, _dal.Context.ResId, _dal.Context.ResId, getPendingLock: false, DataStoreEnum.WorkingStore, ignoreCheckout: true);
		if (_dal.Context.Error.HasErrors)
		{
			return;
		}
		_dal.BeginTransaction();
		try
		{
			DataTable dataTable = allOutlineInfo.Tables[0];
			int count = dataTable.Rows.Count;
			DateTime dateTime = PSDBUtility.SqlNow();
			ISqlBatchRequest sqlBatchRequest = _dal.GetSqlBatchRequest("RecalcOptIndices");
			string text = "MSP_TVF_TASKS(@siteId)";
			int num = 0;
			for (int i = 1; i < count; i++)
			{
				DataRow dataRow = dataTable.Rows[i];
				double num2 = i + 1;
				if (num2 != (double)(decimal)dataRow["TASK_OPTINDX"])
				{
					sqlBatchRequest.RequestExecuteNonQuery(CreateSqlCommand(string.Format(CultureInfo.InvariantCulture, "UPDATE [" + _store.GetSchemaName(_dal) + "]." + text + " SET TASK_OPTINDX={0},MOD_REV_COUNTER={1},MOD_DATE='{2}' WHERE TASK_UID='{3}'", num2, revisionCounter, dateTime, (Guid)dataRow["TASK_UID"])));
					num++;
				}
			}
			if (num > 0)
			{
				sqlBatchRequest.ProcessRequests();
				UpdateProjectLastSavedDate(projectUid);
				_dal.Working.Project.SetProjectEditedFlag(projectUid);
				Microsoft.Office.Project.Server.BusinessLayer.Project.SetCurrentProjectRevisionCounter(_dal.Context, projectUid, revisionRank, revisionCounter);
			}
		}
		catch (Exception ex)
		{
			_dal.Context.Error.SendTraceTag(845312823u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "{0}", ex);
			_dal.RollbackTransaction();
			project.ReleaseWriteLock(projectUid, _dal.Context.ResId, _dal.Context.ResId, DataStoreEnum.WorkingStore, ignoreCheckout: true);
			throw;
		}
		_dal.CommitTransaction();
		project.ReleaseWriteLock(projectUid, _dal.Context.ResId, _dal.Context.ResId, DataStoreEnum.WorkingStore, ignoreCheckout: true);
		_dal.Context.Error.SendTraceTag(845312824u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Exiting RecalcOptIndices: {0}.", projectUid);
	}

	public void SaveProject(SchedulingData schedulingData, ProjectDataSet formulaCalcedData, ModificationData modData, Hashtable deletedEntities, DataRowState operation, int revisionCounter, ProjectMain.ProjectLocks projectLock, bool hasWbsChanged)
	{
		_dal.Context.Error.SendTraceTag(947154483u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Entering SaveProject: {0}.", schedulingData.ProjectUid);
		ProjectDalLocal projectDalLocal = new ProjectDalLocal(schedulingData, revisionCounter);
		Microsoft.Office.Project.Server.BusinessLayer.Project project = new Microsoft.Office.Project.Server.BusinessLayer.Project(_dal.Context);
		Guid resId = _dal.Context.ResId;
		bool flag = false;
		if (projectLock != ProjectMain.ProjectLocks.CreateStub && projectLock != ProjectMain.ProjectLocks.New)
		{
			for (int i = 0; i < 10; i++)
			{
				if (i > 0)
				{
					_dal.Context.Error.ClearAllErrors();
					Thread.Sleep(500);
				}
				project.AcquireWriteLock(schedulingData.ProjectUid, _dal.Context.ResId, resId, getPendingLock: false, DataStoreEnum.WorkingStore, ignoreCheckout: true);
				if (!_dal.Context.Error.HasErrors)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return;
			}
		}
		bool flag2 = false;
		_dal.Context.Error.SendTraceTag(947154484u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, flag2 ? "SSP:    Beginning SQL transaction." : "SSP:    Beginning Save.", schedulingData.ProjectUid);
		if (flag2)
		{
			_dal.BeginTransaction();
		}
		try
		{
			if (schedulingData.UserData != null)
			{
				SaveUserChanges(projectDalLocal, operation);
			}
			SaveNodeConsistencyChanges(projectDalLocal);
			SaveSchedulingEngineChanges(projectDalLocal, modData);
			if (operation != DataRowState.Modified)
			{
				SaveTaskIDs(projectDalLocal);
			}
			_dal.Working.Project.UpdateAssignmentOwners(projectDalLocal.ProjectUid, _dal.Context.ResId);
			HandleStaleFlags(projectDalLocal, hasWbsChanged);
			UpdateCustomFieldsForProject(schedulingData.ProjectUid, formulaCalcedData, revisionCounter);
			UpdateProjectLastSavedDate(projectDalLocal.ProjectUid);
			if (deletedEntities != null && deletedEntities.Count > 0)
			{
				Hashtable hashtable = new Hashtable();
				Hashtable hashtable2 = new Hashtable();
				Hashtable hashtable3 = new Hashtable();
				Hashtable hashtable4 = new Hashtable();
				SplitIntoEntities(deletedEntities, hashtable, hashtable2, hashtable3, hashtable4);
				DeleteProjectEntities(projectDalLocal.ProjectUid, hashtable4.Keys.Cast<Guid>().ToSet(), hashtable3.Keys.Cast<Guid>().ToSet(), hashtable.Keys.Cast<Guid>().ToSet(), hashtable2.Keys.Cast<Guid>().ToSet(), PSDBUtility.SqlNow(), revisionCounter);
			}
		}
		catch (Exception ex)
		{
			if (flag2)
			{
				_dal.RollbackTransaction();
			}
			if (flag)
			{
				project.ReleaseWriteLock(schedulingData.ProjectUid, _dal.Context.ResId, resId, DataStoreEnum.WorkingStore, ignoreCheckout: true);
			}
			_dal.Context.Error.SendTraceTag(947154485u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, flag2 ? "SSP:    SQL transaction rolled back." : "SSP:    SQL transaction failed.", schedulingData.ProjectUid);
			_dal.Context.Error.SendTraceTag(947154486u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, ex.GetStringForULS());
			throw;
		}
		if (_dal.Context.Error.HasErrors)
		{
			if (flag2)
			{
				_dal.RollbackTransaction();
				_dal.Context.Error.SendTraceTag(947154487u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP:    SQL transaction rolled back.", schedulingData.ProjectUid);
			}
			if (flag)
			{
				project.ReleaseWriteLock(schedulingData.ProjectUid, _dal.Context.ResId, resId, DataStoreEnum.WorkingStore, ignoreCheckout: true);
			}
			return;
		}
		if (flag2)
		{
			_dal.CommitTransaction();
			_dal.Context.Error.SendTraceTag(947154488u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP:    SQL transaction committed.", schedulingData.ProjectUid);
		}
		if (flag)
		{
			project.ReleaseWriteLock(schedulingData.ProjectUid, _dal.Context.ResId, resId, DataStoreEnum.WorkingStore, ignoreCheckout: true);
		}
		_dal.Context.Error.SendTraceTag(947154489u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "SSP: Exiting SaveProject: {0}.", schedulingData.ProjectUid);
	}

	internal void FixupTasksForP12CompatibilityMode(Guid projectUid, int modRevCounter)
	{
		ExecuteStoredProcedureNoResult("MSP_PROJECT_FIXUP_TASKS_FOR_P12_COMPATIBILITY_MODE", DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projectUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MOD_REV_COUNTER", modRevCounter, DbType.Int32, ParameterDirection.Input));
	}

	internal void FixupProjectSummaryTaskUid(Guid projectUid)
	{
		ExecuteStoredProcedureNoResult("MSP_PROJECT_FIXUP_WINPROJ_PROJ_SUMMARY_TASK_UID", DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projectUid, DbType.Guid, ParameterDirection.Input));
	}

	public DataSet GetProjectData(Guid projectUid, Guid itemId, ProjectDataType type)
	{
		return GetProjectData(new Guid[1] { projectUid }, new Guid[1] { itemId }, type)[projectUid.ToString() + itemId.ToString()];
	}

	public Dictionary<string, DataSet> GetProjectData(Guid[] projectUids, Guid[] itemIds, ProjectDataType type)
	{
		int num = 2;
		string storedProc;
		switch (type)
		{
		case ProjectDataType.Project:
			storedProc = _getProjectDataStoredProc;
			num = 1;
			break;
		case ProjectDataType.Task:
			storedProc = _getTaskDataStoredProc;
			break;
		case ProjectDataType.TaskSaved:
			storedProc = _getTaskSavedDataStoredProc;
			break;
		case ProjectDataType.TaskSubmitted:
			storedProc = _getTaskSubmittedDataStoredProc;
			break;
		case ProjectDataType.Resource:
			storedProc = _getResourceDataStoredProc;
			break;
		case ProjectDataType.EnterpriseResource:
			storedProc = _getEnterpriseResourceDataStoredProc;
			break;
		case ProjectDataType.EnterpriseCalendar:
			storedProc = _getEnterpriseCalendarDataStoredProc;
			break;
		case ProjectDataType.Assignment:
			storedProc = _getAssignmentDataStoredProc;
			break;
		case ProjectDataType.AssignmentSaved:
			storedProc = _getAssignmentSavedDataStoredProc;
			break;
		case ProjectDataType.AssignmentSubmitted:
			storedProc = _getAssignmentSubmittedDataStoredProc;
			break;
		case ProjectDataType.Calendar:
			storedProc = _getCalendarDataStoredProc;
			break;
		case ProjectDataType.AssignmentsForTask:
			storedProc = _getAssignmentsForTaskStoredProc;
			break;
		case ProjectDataType.AssignmentsForResource:
			storedProc = _getAssignmentsForResourceStoredProc;
			break;
		case ProjectDataType.AssignmentsSavedForTask:
			storedProc = _getAssignmentsSavedForTaskStoredProc;
			break;
		case ProjectDataType.AssignmentsSavedForResource:
			storedProc = _getAssignmentsSavedForResourceStoredProc;
			break;
		case ProjectDataType.ActiveAssignmentsSavedForResource:
			storedProc = _getActiveAssignmentsSavedForResourceStoredProc;
			break;
		case ProjectDataType.ActiveAssignmentsForResource:
			storedProc = _getActiveAssignmentsForResourceStoredProc;
			break;
		case ProjectDataType.Global:
			storedProc = _getEntGlobalStoredProc;
			num = 0;
			break;
		case ProjectDataType.TaskChildren:
			storedProc = _getTaskChildren;
			break;
		case ProjectDataType.ProjectsList:
			storedProc = _getProjectsStoredProc;
			num = 0;
			break;
		case ProjectDataType.AllEnterpriseCalendars:
			storedProc = _getAllEnterpriseCalendarDataStoredProc;
			num = 0;
			break;
		case ProjectDataType.ProjectItems:
			storedProc = _getProjectItemsStoredProc;
			num = 1;
			break;
		case ProjectDataType.ProjectSchedulingData:
			storedProc = _getProjectSchedulingDataStoredProc;
			num = 1;
			break;
		case ProjectDataType.AssignmentBaselines:
			storedProc = _getAssignmentBaselines;
			break;
		case ProjectDataType.TaskBaselines:
			storedProc = _getTaskBaselines;
			break;
		case ProjectDataType.ResourceBaselines:
			storedProc = _getResourceBaselines;
			break;
		case ProjectDataType.Link:
			storedProc = "MSP_DATAEDIT_GET_LINK_DATA";
			break;
		case ProjectDataType.AllPreds:
			storedProc = "MSP_DATAEDIT_GET_LINK_DATA_WHERE_TASK_PRED";
			break;
		case ProjectDataType.AllSucc:
			storedProc = "MSP_DATAEDIT_GET_LINK_DATA_WHERE_TASK_SUCC";
			break;
		default:
			return null;
		}
		List<string> list = new List<string>();
		list.Add(storedProc);
		object obj = null;
		string batchName = string.Format(CultureInfo.InvariantCulture, "ProjectData: {0}: {1}", new object[2] { _store, type });
		switch (num)
		{
		case 0:
		{
			DataSet dataSet2 = new DataSet();
			dataSet2.Locale = CultureInfo.InvariantCulture;
			string key3 = projectUids[0].ToString() + itemIds[0].ToString();
			obj = DataEditCaching.GetCacheValue(_dal.Context, _store, list.ToArray());
			if (obj != null)
			{
				Dictionary<string, DataSet> dictionary = new Dictionary<string, DataSet>();
				dictionary.Add(key3, (DataSet)obj);
				return dictionary;
			}
			FillTypedDataSet(dataSet2, new string[0], storedProc);
			DataEditCaching.SetCacheValue(_dal.Context, dataSet2, _store, list.ToArray());
			Dictionary<string, DataSet> dictionary2 = new Dictionary<string, DataSet>();
			dictionary2.Add(key3, dataSet2);
			return dictionary2;
		}
		case 1:
		{
			Dictionary<string, DataSet> result2 = new Dictionary<string, DataSet>();
			string[] array = type switch
			{
				ProjectDataType.ProjectItems => new string[4] { TableNameTask, TableNameAssignment, TableNameResource, TableNameCalendar }, 
				ProjectDataType.ProjectSchedulingData => new string[7] { TableNameProject, TableNameTask, TableNameAssignment, TableNameResource, TableNameCalendar, TableNameCustomFieldsTask, TableNameDependency }, 
				_ => new string[0], 
			};
			if (projectUids.Count() == 1)
			{
				Guid guid5 = projectUids[0];
				List<string> list3 = new List<string>(list);
				string key4 = guid5.ToString() + Guid.Empty.ToString();
				List<SqlParameter> list4 = new List<SqlParameter>(2);
				list4.Add(DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, guid5, DbType.Guid, ParameterDirection.Input));
				if (type == ProjectDataType.ProjectSchedulingData)
				{
					list4.Add(DAL.SubDal.CreateStoredProcedureParameter(_paramLcid, _dal.Context.LCID, DbType.Int32, ParameterDirection.Input));
					list3.Add(_dal.Context.LCID.ToString(CultureInfo.InvariantCulture));
				}
				list3.Add(guid5.ToString());
				obj = DataEditCaching.GetCacheValue(_dal.Context, _store, list3.ToArray());
				if (obj != null)
				{
					result2[key4] = (DataSet)obj;
				}
				else
				{
					SqlCommand sqlCommand3 = CreateStoredProcedureCommand(storedProc, list4.ToArray());
					DataSet dataSet3 = new DataSet();
					FillTypedDataSet(dataSet3, array, sqlCommand3);
					result2[key4] = dataSet3;
					DataEditCaching.SetCacheValue(_dal.Context, dataSet3, _store, list3.ToArray());
				}
			}
			else
			{
				ISqlBatchRequest sqlBatchRequest2 = _dal.GetSqlBatchRequest(batchName);
				int num3 = 0;
				for (int num4 = 0; num4 < projectUids.Length; num4++)
				{
					Guid guid6 = projectUids[num4];
					List<string> cacheSuffix2 = new List<string>(list);
					List<SqlParameter> list5 = new List<SqlParameter>(2);
					list5.Add(DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, guid6, DbType.Guid, ParameterDirection.Input));
					if (type == ProjectDataType.ProjectSchedulingData)
					{
						list5.Add(DAL.SubDal.CreateStoredProcedureParameter(_paramLcid, _dal.Context.LCID, DbType.Int32, ParameterDirection.Input));
						cacheSuffix2.Add(_dal.Context.LCID.ToString(CultureInfo.InvariantCulture));
					}
					cacheSuffix2.Add(guid6.ToString());
					string key5 = guid6.ToString() + Guid.Empty.ToString();
					obj = DataEditCaching.GetCacheValue(_dal.Context, _store, cacheSuffix2.ToArray());
					if (obj != null)
					{
						result2[key5] = (DataSet)obj;
						continue;
					}
					SqlCommand command = CreateStoredProcedureCommand(storedProc, list5.ToArray());
					sqlBatchRequest2.RequestExecuteDataSet(command, array, null, delegate(BatchResultForQuery<DataSet> ds)
					{
						ULS.SendTraceTag(20744390u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Executing callback code after executing {0} sproc", storedProc);
						result2[key5] = ds.DataSet;
						DataEditCaching.SetCacheValue(_dal.Context, ds.DataSet, _store, cacheSuffix2.ToArray());
					});
					num3++;
				}
				if (num3 > 0)
				{
					sqlBatchRequest2.ProcessRequests();
				}
			}
			return result2;
		}
		default:
		{
			ISqlBatchRequest sqlBatchRequest = _dal.GetSqlBatchRequest(batchName);
			Dictionary<string, DataSet> result = new Dictionary<string, DataSet>();
			int num2 = 0;
			if (projectUids.Length != itemIds.Length)
			{
				throw new InvalidOperationException("ProjectUid and ItemIds arrays must be the same length.");
			}
			if (projectUids.Count() == 1)
			{
				Guid guid = projectUids[0];
				Guid guid2 = itemIds[0];
				string key = guid.ToString() + guid2.ToString();
				List<string> list2 = new List<string>(list);
				list2.Add(guid.ToString());
				list2.Add(guid2.ToString());
				obj = DataEditCaching.GetCacheValue(_dal.Context, _store, list2.ToArray());
				if (obj != null)
				{
					result[key] = (DataSet)obj;
				}
				else
				{
					SqlCommand sqlCommand = CreateStoredProcedureCommand(storedProc);
					sqlCommand.Parameters.Add(DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, guid, DbType.Guid, ParameterDirection.Input));
					sqlCommand.Parameters.Add(DAL.SubDal.CreateStoredProcedureParameter(_paramItemUid, guid2, DbType.Guid, ParameterDirection.Input));
					DataSet dataSet = new DataSet();
					FillTypedDataSet(dataSet, new string[0], sqlCommand);
					result[key] = dataSet;
					DataEditCaching.SetCacheValue(_dal.Context, dataSet, _store, list2.ToArray());
				}
			}
			else
			{
				for (int i = 0; i < projectUids.Length; i++)
				{
					Guid guid3 = projectUids[i];
					Guid guid4 = itemIds[i];
					string key2 = guid3.ToString() + guid4.ToString();
					List<string> cacheSuffix = new List<string>(list);
					cacheSuffix.Add(guid3.ToString());
					cacheSuffix.Add(guid4.ToString());
					obj = DataEditCaching.GetCacheValue(_dal.Context, _store, cacheSuffix.ToArray());
					if (obj != null)
					{
						result[key2] = (DataSet)obj;
						continue;
					}
					SqlCommand sqlCommand2 = CreateStoredProcedureCommand(storedProc);
					sqlCommand2.Parameters.Add(DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, guid3, DbType.Guid, ParameterDirection.Input));
					sqlCommand2.Parameters.Add(DAL.SubDal.CreateStoredProcedureParameter(_paramItemUid, guid4, DbType.Guid, ParameterDirection.Input));
					sqlBatchRequest.RequestExecuteDataSet(sqlCommand2, null, null, delegate(BatchResultForQuery<DataSet> ds)
					{
						ULS.SendTraceTag(20744391u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Executing callback code after executing {0} sproc", storedProc);
						result[key2] = ds.DataSet;
						DataEditCaching.SetCacheValue(_dal.Context, ds.DataSet, _store, cacheSuffix.ToArray());
					});
					num2++;
				}
				if (num2 > 0)
				{
					sqlBatchRequest.ProcessRequests();
				}
			}
			return result;
		}
		}
	}

	public new CalendarTableDataSet GetEnterpriseStandardCalendar()
	{
		object obj = DataEditCaching.GetCacheValue(_dal.Context, _store, "GlobalStandardCalendar");
		if (obj == null)
		{
			obj = base.GetEnterpriseStandardCalendar();
			DataEditCaching.SetCacheValue(_dal.Context, obj, _store, "GlobalStandardCalendar");
		}
		return (CalendarTableDataSet)obj;
	}

	public DataSet GetAllProjectData(Guid projectUid, Guid[] taskCustomFieldID, int lcid)
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		string[] tables = new string[6] { TableNameProject, TableNameTask, TableNameAssignment, TableNameResource, TableNameCalendar, TableNameCustomFieldsTask };
		FillTypedDataSet(dataSet, tables, _getProjectNodeConsistencyDataStoredProc, DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, projectUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter(_paramTaskCustomFieldUid, PSDBUtility.GuidArrayToCommaDelimitedString(taskCustomFieldID), DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter(_paramLcid, lcid, DbType.Int32, ParameterDirection.Input));
		return dataSet;
	}

	public int UpdateProjectData(string storedProcedureName, ArrayList param)
	{
		return ExecuteStoredProcedureNoResult(storedProcedureName, (SqlParameter[])param.ToArray(typeof(SqlParameter)));
	}

	public bool CheckProjectNameExists(string projName)
	{
		return CheckProjectNameExists(projName, Guid.Empty);
	}

	public bool CheckProjectNameExists(string projName, Guid excludeprojectUid)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@ProjName", projName, DbType.String, ParameterDirection.Input);
		if (projName == null)
		{
			sqlParameter.Value = DBNull.Value;
		}
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@ExcludeProjectUID", excludeprojectUid, DbType.Guid, ParameterDirection.Input);
		if (Guid.Empty == excludeprojectUid)
		{
			sqlParameter2.Value = DBNull.Value;
		}
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@ProjNameExists", 0, DbType.Boolean, ParameterDirection.Output);
		SqlParameter[] parameters = new SqlParameter[3] { sqlParameter, sqlParameter2, sqlParameter3 };
		ExecuteStoredProcedureNoResult("MSP_PROJECT_CHECK_PROJECT_NAME_EXISTS", parameters);
		return (bool)sqlParameter3.Value;
	}

	public CustomFieldDataSet ReadProjectsLocalCustomFieldDefinitionsTyped(IEnumerable<Guid> projectUids, IEnumerable<Guid> customFieldUids)
	{
		CustomFieldDataSet customFieldDataSet = null;
		customFieldDataSet = new CustomFieldDataSet();
		customFieldDataSet.CustomFields.Constraints.Clear();
		customFieldDataSet.CustomFields.PrimaryKey = new DataColumn[2]
		{
			customFieldDataSet.CustomFields.Columns.Add("PROJ_UID", typeof(Guid)),
			customFieldDataSet.CustomFields.Columns["MD_PROP_UID"]
		};
		customFieldDataSet.Tables["CustomFields"].Columns.Remove(customFieldDataSet.Tables["CustomFields"].Columns["MD_PROP_IS_WORKFLOW_CONTROLLED"]);
		customFieldDataSet.Tables["CustomFields"].Columns.Remove(customFieldDataSet.Tables["CustomFields"].Columns["MD_PROP_IS_MULTILINE_TEXT"]);
		customFieldDataSet.Tables["CustomFields"].Columns.Remove(customFieldDataSet.Tables["CustomFields"].Columns["MD_PROP_DESCRIPTION"]);
		customFieldDataSet.Tables["CustomFields"].Columns.Remove(customFieldDataSet.Tables["CustomFields"].Columns["MD_PROP_DEPARTMENT_UID"]);
		customFieldDataSet.Tables["CustomFields"].Columns.Remove(customFieldDataSet.Tables["CustomFields"].Columns["MD_PROP_COPY_ON_REASSIGNMENT"]);
		customFieldDataSet.Tables["CustomFields"].Columns.Remove(customFieldDataSet.Tables["CustomFields"].Columns["MD_PROP_CHECKOUTBY"]);
		customFieldDataSet.Tables["CustomFields"].Columns.Remove(customFieldDataSet.Tables["CustomFields"].Columns["MD_PROP_CHECKOUTDATE"]);
		customFieldDataSet.Tables["CustomFields"].Columns.Remove(customFieldDataSet.Tables["CustomFields"].Columns["MOD_DATE"]);
		FillTypedDataSet(customFieldDataSet, new string[1] { "CustomFields" }, "MSP_PROJECT_ReadProjectsLocalCustomFieldDefinitions", CreateStoredProcedureTableParameter("@PROJ_UIDS", DAL.SubDal.IEnumerableToSqlDataRecords(projectUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray"), CreateStoredProcedureTableParameter("@MD_PROP_UIDS", DAL.SubDal.IEnumerableToSqlDataRecords(customFieldUids, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray"));
		return customFieldDataSet;
	}

	public DataTable ReadProjectsLocalCustomFieldDefinitionsTyped(Guid projUid)
	{
		string storedProcedureName = "MSP_PROJECT_ReadProjectLocalCustomFieldDefinitions";
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, DbType.Guid, ParameterDirection.Input);
		SqlCommand selectCommand = CreateStoredProcedureCommand(storedProcedureName, sqlParameter);
		DataTable dataTable = new DataTable("LocalCustomFieldDefinitions");
		FillDataTable(selectCommand, dataTable);
		return dataTable;
	}

	public LookupTableDataSet ReadProjectLookupTablesSimpleByUidsTyped(string LT_UIDs, string PROJ_UIDs)
	{
		return ReadOrSearchProjectLookupTablesSimpleByUidsTyped(LT_UIDs, PROJ_UIDs, null);
	}

	public LookupTableDataSet ReadOrSearchProjectLookupTablesSimpleByUidsTyped(string LT_UIDs, string PROJ_UIDs, string QUERY)
	{
		LookupTableDataSet lookupTableDataSet = null;
		lookupTableDataSet = new LookupTableDataSet();
		lookupTableDataSet.EnforceConstraints = false;
		lookupTableDataSet.LookupTableMasks.Constraints.Clear();
		lookupTableDataSet.LookupTableMasks.PrimaryKey = new DataColumn[3]
		{
			lookupTableDataSet.LookupTableMasks.Columns.Add("PROJ_UID", typeof(Guid)),
			lookupTableDataSet.LookupTableMasks.Columns["LT_UID"],
			lookupTableDataSet.LookupTableMasks.Columns["LT_MASK_STRUCT_LEVEL"]
		};
		lookupTableDataSet.LookupTableTrees.Constraints.Remove("LookupTableTreesLookupTableTrees");
		lookupTableDataSet.LookupTableTrees.Constraints.Clear();
		lookupTableDataSet.LookupTableTrees.PrimaryKey = new DataColumn[2]
		{
			lookupTableDataSet.LookupTableTrees.Columns.Add("PROJ_UID", typeof(Guid)),
			lookupTableDataSet.LookupTableTrees.Columns["LT_STRUCT_UID"]
		};
		lookupTableDataSet.LookupTableTrees.Columns.Remove(lookupTableDataSet.LookupTableTrees.Columns["LT_VALUE_DEFAULT_WEIGHT"]);
		lookupTableDataSet.LookupTableTrees.Columns.Remove(lookupTableDataSet.LookupTableTrees.Columns["LT_VALUE_DEFAULT_BACK_COLOR"]);
		lookupTableDataSet.LookupTableTrees.Columns.Remove(lookupTableDataSet.LookupTableTrees.Columns["LT_VALUE_DEFAULT_FORE_COLOR"]);
		lookupTableDataSet.LookupTables.Constraints.Clear();
		lookupTableDataSet.LookupTables.PrimaryKey = new DataColumn[2]
		{
			lookupTableDataSet.LookupTables.Columns.Add("PROJ_UID", typeof(Guid)),
			lookupTableDataSet.LookupTables.Columns["LT_UID"]
		};
		lookupTableDataSet.LookupTables.Columns.Remove(lookupTableDataSet.LookupTables.Columns["LT_NAME"]);
		lookupTableDataSet.LookupTables.Columns.Remove(lookupTableDataSet.LookupTables.Columns["LT_CHECKOUTDATE"]);
		lookupTableDataSet.LookupTables.Columns.Remove(lookupTableDataSet.LookupTables.Columns["LT_CHECKOUTBY"]);
		SqlParameter[] array = new SqlParameter[3]
		{
			DAL.SubDal.CreateStoredProcedureParameter("@LT_UIDS", LT_UIDs, DbType.AnsiString, ParameterDirection.Input),
			DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UIDS", PROJ_UIDs, DbType.AnsiString, ParameterDirection.Input),
			null
		};
		if (string.IsNullOrEmpty(QUERY))
		{
			array[2] = DAL.SubDal.CreateStoredProcedureParameter("@QUERY", DBNull.Value, DbType.AnsiString, ParameterDirection.Input);
		}
		else
		{
			array[2] = DAL.SubDal.CreateStoredProcedureParameter("@QUERY", QUERY, DbType.AnsiString, ParameterDirection.Input);
		}
		FillTypedDataSet(lookupTableDataSet, new string[3] { "LookupTables", "LookupTableMasks", "LookupTableTrees" }, "MSP_Outline_ReadProjectLookupTables_Simple_ByUids", array);
		return lookupTableDataSet;
	}

	public bool CheckProjectExists(Guid projUID)
	{
		ISet<Guid> projUids = new Guid[1] { projUID }.ToSet();
		return CheckProjectsExist(projUids);
	}

	public bool CheckProjectVersionExists(Guid projUID)
	{
		if (projUID == Guid.Empty)
		{
			throw new ArgumentNullException("projUID");
		}
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUID, DbType.Guid, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_EXISTS", 0, DbType.Boolean, ParameterDirection.Output);
		SqlParameter[] parameters = new SqlParameter[2] { sqlParameter, sqlParameter2 };
		ExecuteStoredProcedureNoResult("MSP_PROJECT_CHECK_PROJECT_VERSION_EXISTS", parameters);
		return (bool)sqlParameter2.Value;
	}

	public Guid GetprojectUidFromProjectName(string projName)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter(_paramProjectName, projName, DbType.String, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, DBNull.Value, DbType.Guid, ParameterDirection.Output);
		SqlParameter[] parameters = new SqlParameter[2] { sqlParameter, sqlParameter2 };
		ExecuteStoredProcedureNoResult("MSP_PROJECT_GET_PROJECT_UID_FROM_PROJECT_NAME", parameters);
		Guid result = Guid.Empty;
		if (DBNull.Value != sqlParameter2.Value)
		{
			result = (Guid)sqlParameter2.Value;
		}
		return result;
	}

	public Guid GetEnterpriseGlobalProjectUID()
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter(_paramProjectUid, DBNull.Value, DbType.Guid, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_PROJECT_GET_EGLOBAL_PROJ_UID", sqlParameter);
		Guid result = Guid.Empty;
		if (DBNull.Value != sqlParameter.Value)
		{
			result = (Guid)sqlParameter.Value;
		}
		return result;
	}

	internal void UpdateWinprojProjectVersion(Guid projectGuid, decimal projectVersion)
	{
		ExecuteStoredProcedureNoResult("MSP_PROJECT_UPDATE_WINPROJ_PROJECT_VERSION", DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projectGuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@PROJ_WINPROJ_VERSION_NUMBER", projectVersion, DbType.Decimal, ParameterDirection.Input));
	}

	public void UpdateWSSListItemForTasks(Guid projectUid, List<TaskToWSSListItemMapping> taskUpdates)
	{
		UpdateWSSListItemForTasks(projectUid, ToTaskToWSSListItemUdt(taskUpdates));
	}

	private IEnumerable<TaskToWSSListItemsUdtRecord> ToTaskToWSSListItemUdt(List<TaskToWSSListItemMapping> taskUpdates)
	{
		TaskToWSSListItemsUdtRecord udtRecord = new TaskToWSSListItemsUdtRecord();
		foreach (TaskToWSSListItemMapping update in taskUpdates)
		{
			udtRecord.TASK_UID = update.TASK_UID;
			udtRecord.WSS_LISTITEM_UID = update.WSS_LISTITEM_UID;
			yield return udtRecord;
		}
	}

	public DataSet GetParentsOfProject(Guid projUID)
	{
		DataSet dataSet = null;
		dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		FillTypedDataSet(dataSet, new string[0], "MSP_GET_PARENTS_OF_PROJECT", DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUID, DbType.Guid, ParameterDirection.Input));
		if (dataSet != null)
		{
			dataSet.Tables[0].TableName = "projects";
		}
		return dataSet;
	}

	public DataSet GetExtraParentsOfProject(Guid projUID, Guid parentUID)
	{
		DataSet dataSet = null;
		dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		FillTypedDataSet(dataSet, new string[0], "MSP_GET_EXTRA_PARENTS_OF_PROJECT", DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@parentUID", parentUID, DbType.Guid, ParameterDirection.Input));
		if (dataSet != null)
		{
			dataSet.Tables[0].TableName = "projects";
		}
		return dataSet;
	}

	public DataSet GetHierarchyConflicts(Guid projUID)
	{
		DataSet dataSet = null;
		dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		FillTypedDataSet(dataSet, new string[0], "MSP_GET_HIERARCHY_CONFLICTS", DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUID, DbType.Guid, ParameterDirection.Input));
		if (dataSet != null)
		{
			dataSet.Tables[0].TableName = "projects";
		}
		return dataSet;
	}

	public DataSet GetHierarchy(Guid projUID)
	{
		DataSet dataSet = null;
		dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		FillTypedDataSet(dataSet, new string[0], "MSP_GET_PROJECT_HIERARCHY", DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUID, DbType.Guid, ParameterDirection.Input));
		if (dataSet != null)
		{
			dataSet.Tables[0].TableName = "projects";
		}
		return dataSet;
	}

	public DataSet GetWorkPubHierarchyConflicts(Guid projUID)
	{
		DataSet dataSet = null;
		dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		FillTypedDataSet(dataSet, new string[0], "MSP_GET_WORK_PUB_HIERARCHY_CONFLICTS", DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUID, DbType.Guid, ParameterDirection.Input));
		if (dataSet != null)
		{
			dataSet.Tables[0].TableName = "projects";
		}
		return dataSet;
	}

	public DataSet GetPendPubHierarchyConflicts(Guid projUID)
	{
		DataSet dataSet = null;
		dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		FillTypedDataSet(dataSet, new string[0], "MSP_GET_PEND_PUB_HIERARCHY_CONFLICTS", DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUID, DbType.Guid, ParameterDirection.Input));
		if (dataSet != null)
		{
			dataSet.Tables[0].TableName = "projects";
		}
		return dataSet;
	}

	public int LockHierarchyForPublish(Guid projUID)
	{
		int num = -1;
		return ExecuteStoredProcedureReturnVal("MSP_ENSURE_HIERARCHY_FOR_PUBLISH", DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUID, DbType.Guid, ParameterDirection.Input));
	}

	public int UnlockHierarchyForPublish(Guid projUID)
	{
		int num = -1;
		return ExecuteStoredProcedureReturnVal("MSP_UNLOCK_HIERARCHY_FOR_PUBLISH", DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUID, DbType.Guid, ParameterDirection.Input));
	}

	public int UpdatePublishStaleFlags(Guid projUID)
	{
		int num = -1;
		return ExecuteStoredProcedureNoResult("MSP_UPDATE_PUBLISH_STALE_FLAGS", DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUID, DbType.Guid, ParameterDirection.Input));
	}

	public virtual int SetAssignmentsSavedConflictFlag(Guid ProjUID)
	{
		int num = -1;
		return ExecuteStoredProcedureNoResult("MSP_PUBLISH_ASSIGNMENTS_SAVED_CONFLICT_FLAG", DAL.SubDal.CreateStoredProcedureParameter("@projUID", ProjUID, DbType.Guid, ParameterDirection.Input));
	}

	public virtual int GetPublishStatus(Guid ProjUID)
	{
		int num = 0;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@status", num, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_PUBLISH_GET_STAGE_STATUS", DAL.SubDal.CreateStoredProcedureParameter("@projUID", ProjUID, DbType.Guid, ParameterDirection.Input), sqlParameter);
		return (int)sqlParameter.Value;
	}

	public virtual int UpdateProjectVersionDescription(Guid versionUID, string description)
	{
		int num = -1;
		return ExecuteStoredProcedureNoResult("MSP_UPDATE_PROJ_VERSION_DESCRIPTION", DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@description", description, DbType.String, ParameterDirection.Input));
	}

	public virtual int MakeArchivePermanent(Guid versionUID, bool isPermanent)
	{
		int num = -1;
		return ExecuteStoredProcedureNoResult("MSP_MAKE_ARCHIVE_PERMANENT", DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@isPermanent", isPermanent, DbType.Boolean, ParameterDirection.Input));
	}

	public ProjectArchiveRetentionDataSet GetProjectsWithRetentionPolicy()
	{
		ProjectArchiveRetentionDataSet projectArchiveRetentionDataSet = null;
		projectArchiveRetentionDataSet = new ProjectArchiveRetentionDataSet();
		FillTypedDataSet(projectArchiveRetentionDataSet, new string[0], "MSP_PROJECT_ReadProjectsWithCustomArchiveRetentionPolicy");
		return projectArchiveRetentionDataSet;
	}

	public DataSet GetProjectsToArchive()
	{
		DataSet dataSet = null;
		dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		FillTypedDataSet(dataSet, new string[0], "MSP_GET_PROJECTS_TO_ARCHIVE");
		if (dataSet != null)
		{
			dataSet.Tables[0].TableName = "Projects";
		}
		return dataSet;
	}

	public virtual void GetProjectUIDForVersionUID(out Guid projectUid, Guid versionUID)
	{
		projectUid = Guid.Empty;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projectUID", projectUid, DbType.Guid, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_ARCHIVE_GET_PROJUID_FOR_VERSIONUID", sqlParameter, DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUID, DbType.Guid, ParameterDirection.Input));
		if (sqlParameter.Value is Guid)
		{
			projectUid = (Guid)sqlParameter.Value;
		}
	}

	public virtual bool CanRestoreTable(string tableName)
	{
		bool flag = false;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@canRestore", flag, DbType.Boolean, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_CAN_RESTORE_" + tableName, sqlParameter);
		return (bool)sqlParameter.Value;
	}

	public virtual bool ValidateVersion(Guid projectUid, Guid versionUID)
	{
		bool flag = false;
		int num = -1;
		num = (int)ExecuteStoredProcedureScalar("MSP_VALIDATE_VERSION", DAL.SubDal.CreateStoredProcedureParameter("@projectUID", projectUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUID, DbType.Guid, ParameterDirection.Input));
		return num == 1;
	}

	internal string ReadProjectVersionName(Guid projectUid, Guid versionUID)
	{
		string empty = string.Empty;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projectName", empty, SqlDbType.NVarChar, 255, ParameterDirection.Output);
		ExecuteStoredProcedureScalar("MSP_RESTORE_READ_PROJECT_VERSION_NAME", DAL.SubDal.CreateStoredProcedureParameter("@projectUID", projectUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@versionUID", versionUID, DbType.Guid, ParameterDirection.Input), sqlParameter);
		return (DBNull.Value == sqlParameter.Value) ? string.Empty : ((string)sqlParameter.Value);
	}

	public virtual int GetRevCountersForProjectRestore(Guid projUID, out int revNextSeed, out int revRank)
	{
		int num = -1;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@revNextSeed", 0, DbType.Int32, ParameterDirection.Output);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@revRank", 0, DbType.Int32, ParameterDirection.Output);
		num = ExecuteStoredProcedureNoResult("MSP_GET_REVCOUNTERS_FOR_PROJECT_RESTORE", DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUID, DbType.Guid, ParameterDirection.Input), sqlParameter, sqlParameter2);
		revNextSeed = (int)sqlParameter.Value;
		revRank = (int)sqlParameter2.Value;
		return num;
	}

	public static void ReadFormulaData(DAL dal, ProjectFilter filter, DataSet dataset)
	{
		if (!filter.HasColumns)
		{
			filter.FillDataSet(dal, dataset);
		}
	}

	public ChangeLog ReadAssignmentChanges(Guid assignmentUID)
	{
		IProjectServerDataReader reader = ExecuteStoredProcedureDataReader("MSP_DATAEDIT_GET_CHANGE_DATA", DAL.SubDal.CreateStoredProcedureParameter("@ITEM_UID", assignmentUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@ITEMTYPE", 0, DbType.Int32, ParameterDirection.Input));
		return GetChangeData(reader, 0);
	}

	public ChangeLog ReadTaskChanges(Guid taskUID)
	{
		IProjectServerDataReader reader = ExecuteStoredProcedureDataReader("MSP_DATAEDIT_GET_CHANGE_DATA", DAL.SubDal.CreateStoredProcedureParameter("@ITEM_UID", taskUID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@ITEMTYPE", 2, DbType.Int32, ParameterDirection.Input));
		return GetChangeData(reader, 1);
	}

	private static ChangeLog GetChangeData(IProjectServerDataReader reader, int column)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		ChangeLog result = null;
		if (reader != null)
		{
			if (reader.Read() && reader.GetValue(column) != null && reader.GetValue(column) is byte[] array)
			{
				result = ChangeLog.FromBytes(new ByteArray(array));
			}
			reader.Close();
		}
		return result;
	}

	public void AcquireNextRevisionCounter(Guid projUid, out int revRank, out int revCount)
	{
		revCount = 0;
		revRank = 0;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@proj_uid", projUid, DbType.Guid, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@rev_next_seed", 0, DbType.Int32, ParameterDirection.Output);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@rev_rank", 0, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_COUNTER_AcquireNextProjectRevisionCounter", sqlParameter, sqlParameter2, sqlParameter3);
		revCount = (int)sqlParameter2.Value;
		revRank = (int)sqlParameter3.Value;
	}

	public int CleanupAssignmentLookupTableCustomFieldValues(Guid PROJ_UID, int MOD_REV_COUNTER, DateTime MOD_DATE, out bool valuesDeleted)
	{
		int num = -1;
		valuesDeleted = false;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@VALUES_DELETED", valuesDeleted, DbType.Boolean, ParameterDirection.Output);
		num = ExecuteStoredProcedureNoResult("MSP_PROJECT_CleanupAssignmentLookupTableCustomFieldValues", DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", PROJ_UID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MOD_REV_COUNTER", MOD_REV_COUNTER, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MOD_DATE", MOD_DATE, DbType.DateTime, ParameterDirection.Input), sqlParameter);
		valuesDeleted = (bool)sqlParameter.Value;
		return num;
	}

	public int CleanupProjectLookupTableCustomFieldValues(Guid PROJ_UID, int MOD_REV_COUNTER, DateTime MOD_DATE, out bool valuesDeleted)
	{
		int num = -1;
		valuesDeleted = false;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@VALUES_DELETED", valuesDeleted, DbType.Boolean, ParameterDirection.Output);
		num = ExecuteStoredProcedureNoResult("MSP_PROJECT_CleanupProjectLookupTableCustomFieldValues", DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", PROJ_UID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MOD_REV_COUNTER", MOD_REV_COUNTER, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MOD_DATE", MOD_DATE, DbType.DateTime, ParameterDirection.Input), sqlParameter);
		valuesDeleted = (bool)sqlParameter.Value;
		return num;
	}

	public int DeleteOrphanedAssignments(Guid PROJ_UID, int MOD_REV_COUNTER, DateTime MOD_DATE, out bool valuesDeleted)
	{
		int num = -1;
		valuesDeleted = false;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@VALUES_DELETED", valuesDeleted, DbType.Boolean, ParameterDirection.Output);
		num = ExecuteStoredProcedureNoResult("MSP_PROJECT_DeleteOrphanedAssignments", DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", PROJ_UID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MOD_REV_COUNTER", MOD_REV_COUNTER, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MOD_DATE", MOD_DATE, DbType.DateTime, ParameterDirection.Input), sqlParameter);
		valuesDeleted = (bool)sqlParameter.Value;
		return num;
	}

	public int CleanupResourceLookupTableCustomFieldValues(Guid PROJ_UID, int MOD_REV_COUNTER, DateTime MOD_DATE, out bool valuesDeleted)
	{
		int num = -1;
		valuesDeleted = false;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@VALUES_DELETED", valuesDeleted, DbType.Boolean, ParameterDirection.Output);
		num = ExecuteStoredProcedureNoResult("MSP_PROJECT_CleanupResourceLookupTableCustomFieldValues", DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", PROJ_UID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MOD_REV_COUNTER", MOD_REV_COUNTER, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MOD_DATE", MOD_DATE, DbType.DateTime, ParameterDirection.Input), sqlParameter);
		valuesDeleted = (bool)sqlParameter.Value;
		return num;
	}

	public int CleanupTaskLookupTableCustomFieldValues(Guid PROJ_UID, int MOD_REV_COUNTER, DateTime MOD_DATE, out bool valuesDeleted)
	{
		int num = -1;
		valuesDeleted = false;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@VALUES_DELETED", valuesDeleted, DbType.Boolean, ParameterDirection.Output);
		num = ExecuteStoredProcedureNoResult("MSP_PROJECT_CleanupTaskLookupTableCustomFieldValues", DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", PROJ_UID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MOD_REV_COUNTER", MOD_REV_COUNTER, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MOD_DATE", MOD_DATE, DbType.DateTime, ParameterDirection.Input), sqlParameter);
		valuesDeleted = (bool)sqlParameter.Value;
		return num;
	}

	public int DeleteCustomFieldValuesForDeletedAssignmentCustomFields(Guid PROJ_UID, int MOD_REV_COUNTER, DateTime MOD_DATE, out bool valuesDeleted)
	{
		int num = -1;
		valuesDeleted = false;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@VALUES_DELETED", valuesDeleted, DbType.Boolean, ParameterDirection.Output);
		num = ExecuteStoredProcedureNoResult("MSP_PROJECT_DELETE_CUSTOM_FIELD_VALUES_FOR_DELETED_ASSN_CUSTOM_FILEDS", DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", PROJ_UID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MOD_REV_COUNTER", MOD_REV_COUNTER, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MOD_DATE", MOD_DATE, DbType.DateTime, ParameterDirection.Input), sqlParameter);
		valuesDeleted = (bool)sqlParameter.Value;
		return num;
	}

	public int DeleteCustomFieldValuesForDeletedProjectCustomFields(Guid PROJ_UID, int MOD_REV_COUNTER, DateTime MOD_DATE, out bool valuesDeleted)
	{
		int num = -1;
		valuesDeleted = false;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@VALUES_DELETED", valuesDeleted, DbType.Boolean, ParameterDirection.Output);
		num = ExecuteStoredProcedureNoResult("MSP_PROJECT_DELETE_CUSTOM_FIELD_VALUES_FOR_DELETED_PROJ_CUSTOM_FILEDS", DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", PROJ_UID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MOD_REV_COUNTER", MOD_REV_COUNTER, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MOD_DATE", MOD_DATE, DbType.DateTime, ParameterDirection.Input), sqlParameter);
		valuesDeleted = (bool)sqlParameter.Value;
		return num;
	}

	public int DeleteCustomFieldValuesForDeletedResourceCustomFields(Guid PROJ_UID, int MOD_REV_COUNTER, DateTime MOD_DATE, out bool valuesDeleted)
	{
		int num = -1;
		valuesDeleted = false;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@VALUES_DELETED", valuesDeleted, DbType.Boolean, ParameterDirection.Output);
		num = ExecuteStoredProcedureNoResult("MSP_PROJECT_DELETE_CUSTOM_FIELD_VALUES_FOR_DELETED_RES_CUSTOM_FILEDS", DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", PROJ_UID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MOD_REV_COUNTER", MOD_REV_COUNTER, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MOD_DATE", MOD_DATE, DbType.DateTime, ParameterDirection.Input), sqlParameter);
		valuesDeleted = (bool)sqlParameter.Value;
		return num;
	}

	public int DeleteCustomFieldValuesForDeletedTaskCustomFields(Guid PROJ_UID, int MOD_REV_COUNTER, DateTime MOD_DATE, out bool valuesDeleted)
	{
		int num = -1;
		valuesDeleted = false;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@VALUES_DELETED", valuesDeleted, DbType.Boolean, ParameterDirection.Output);
		num = ExecuteStoredProcedureNoResult("MSP_PROJECT_DELETE_CUSTOM_FIELD_VALUES_FOR_DELETED_TASK_CUSTOM_FILEDS", DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", PROJ_UID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MOD_REV_COUNTER", MOD_REV_COUNTER, DbType.Int32, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MOD_DATE", MOD_DATE, DbType.DateTime, ParameterDirection.Input), sqlParameter);
		valuesDeleted = (bool)sqlParameter.Value;
		return num;
	}

	public void DeletePublishedProjectCustomFieldValuesShadowTables(Guid projUid, int lastPubRevCounter)
	{
		if (DeletePubCustomFieldValuesShadowDatabaseUpgrade.IsInstalled(_dal))
		{
			DeletePublishedProjectCustomFieldValuesShadow(projUid, lastPubRevCounter);
		}
	}

	public void DeletePublishedProjectResourcePlanCustomFieldValuesShadowTables(Guid projUid, int lastPubResPlanRevCounter)
	{
		if (DeletePubCustomFieldValuesShadowDatabaseUpgrade.IsInstalled(_dal))
		{
			DeletePublishedProjectResourcePlanCustomFieldValuesShadow(projUid, lastPubResPlanRevCounter);
		}
	}

	public DataTable ReadTaskBaselineValues(Guid projUid, int[] baselineList)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, DbType.Guid, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@baselineList", PSDBUtility.IntArrayToCommaDelimitedString(baselineList), DbType.String, ParameterDirection.Input);
		DataSet dataSet = ExecuteStoredProcedureDataSet("MSP_PROJECT_GetTaskBaselineValues", sqlParameter, sqlParameter2);
		return dataSet.Tables[0];
	}

	public DataTable ReadResourceBaselineValues(Guid projUid, int[] baselineList)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@projUID", projUid, DbType.Guid, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@baselineList", PSDBUtility.IntArrayToCommaDelimitedString(baselineList), DbType.String, ParameterDirection.Input);
		DataSet dataSet = ExecuteStoredProcedureDataSet("MSP_PROJECT_GetResourceBaselineValues", sqlParameter, sqlParameter2);
		return dataSet.Tables[0];
	}

	internal void ClearManagerUpdatedFlags(Guid projectID)
	{
		ExecuteStoredProcedureNoResult("MSP_PROJECT_ClearMgrUpdatedFlags", DAL.SubDal.CreateStoredProcedureParameter("@projUID", projectID, DbType.Guid, ParameterDirection.Input));
	}

	public ReportingProjectCommitDataSet GetReportingProjectCommittedData(Guid? ProjectUID)
	{
		ReportingProjectCommitDataSet reportingProjectCommitDataSet = null;
		reportingProjectCommitDataSet = new ReportingProjectCommitDataSet();
		FillTypedDataSet(reportingProjectCommitDataSet, new string[1] { "CommittedDecisionsData" }, "MSP_GetProjectCommitedDataForReporting", DAL.SubDal.CreateStoredProcedureParameter("@ProjectUID", (!ProjectUID.HasValue) ? DBNull.Value : ((object)ProjectUID), DbType.Guid, ParameterDirection.Input));
		return reportingProjectCommitDataSet;
	}

	internal void UpdateEnterpriseCalendar(Guid projectUid, CalendarUpdatesDataSet.CalendarsRow calRow, int revCounter)
	{
		ExecuteStoredProcedureNoResult(_updateEnterpriseCalendar, DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projectUid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@CAL_UID", calRow.CAL_UID, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@CAL_NAME", calRow.IsCAL_NAMENull() ? ((IConvertible)DBNull.Value) : ((IConvertible)calRow.CAL_NAME), DbType.String, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@CAL_IS_BASE_CAL", calRow.CAL_IS_BASE_CAL, DbType.Boolean, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@CAL_BASE_UID", calRow.IsCAL_BASE_UIDNull() ? DBNull.Value : ((object)calRow.CAL_BASE_UID), DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@CAL_INFO", calRow.IsCAL_INFONull() ? ((object)DBNull.Value) : ((object)calRow.CAL_INFO), DbType.Binary, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@CREATED_DATE", calRow.CREATED_DATE, DbType.DateTime, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MOD_DATE", calRow.MOD_DATE, DbType.DateTime, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@REV_COUNTER", revCounter, DbType.Int32, ParameterDirection.Input));
	}

	internal int ReadAverageTaskCount()
	{
		object obj = ExecuteStoredProcedureScalar(_averageTaskCount);
		if (obj is DBNull)
		{
			return 0;
		}
		if (obj is int)
		{
			return (int)obj;
		}
		throw new FormatException(string.Format(CultureInfo.InvariantCulture, "Stored procedure {0} does not return an Int32 value", new object[1] { _averageTaskCount }));
	}

	public new DataSet ExportUserProjectList(Guid resUid)
	{
		if (FixExportUserProjectListDatabaseUpgrade.IsInstalled(_dal))
		{
			return base.ExportUserProjectList(resUid);
		}
		string cmdText = "\r\nDECLARE @Projects AS TABLE \r\n(\r\nPROJ_UID uniqueidentifier\r\nPRIMARY KEY CLUSTERED (PROJ_UID)\r\n);\r\n\r\nINSERT INTO @Projects\r\nSELECT * FROM (\r\n  SELECT PROJ_UID\r\n  FROM BUILDSCHEMA.MSP_TVF_PROJECTS_#NOLOCK(@siteId)\r\n  WHERE WRES_UID = @resUid\r\n   AND PROJ_TYPE IN (0, 5, 6)\r\n   AND PROJ_IS_VISIBILITY_MODE = 0\r\n  UNION\r\n  SELECT ASSN.PROJ_UID AS PROJ_UID\r\n  FROM BUILDSCHEMA.MSP_TVF_ASSIGNMENTS_#NOLOCK(@siteId) AS ASSN\r\n  INNER JOIN BUILDSCHEMA.MSP_TVF_PROJECTS_#NOLOCK(@siteId) AS PROJ\r\n    ON ASSN.PROJ_UID = PROJ.PROJ_UID\r\n  WHERE (ASSN.RES_UID = @resUid OR ASSN.WRES_UID_MANAGER = @resUid OR ASSN.RES_UID_OWNER = @resUid)\r\n   AND PROJ.PROJ_TYPE IN (0, 5, 6)\r\n   AND PROJ.PROJ_IS_VISIBILITY_MODE = 0\r\n) AS Projects\r\n\r\nSELECT\r\n     P.SiteId,\r\n     P.PROJ_UID,\r\n     P.PROJ_NAME \r\nFROM BUILDSCHEMA.MSP_TVF_PROJECTS_#NOLOCK(@siteId) P\r\nINNER JOIN @Projects p2 on p.PROJ_UID = p2.PROJ_UID\r\n".Replace("BUILDSCHEMA", base.SchemaName);
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.Parameters.Add(DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input));
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], sqlCommand);
		return dataSet;
	}

	public new DataSet ExportUserResourcePlanList(Guid resUid)
	{
		if (SplitUserDataForExportDatabaseUpgrade.IsInstalled(_dal))
		{
			return base.ExportUserResourcePlanList(resUid);
		}
		string cmdText = "\r\n    DECLARE @Projects pjpub.UniqueGuidArray\r\n    \r\n    CREATE TABLE #TempResourcePlans\r\n    (\r\n        PROJ_UID uniqueIdentifier NOT NULL,\r\n        CREATED_DATE datetime\r\n    )\r\n    \r\n    CREATE CLUSTERED INDEX IX_TempResourcePlans ON #TempResourcePlans (PROJ_UID,CREATED_DATE)\r\n\r\n    -- get list of resource plans where resId is owner of plan, resource on plan or has plan checked out\r\n    INSERT INTO #TempResourcePlans (PROJ_UID, CREATED_DATE)\r\n    SELECT DISTINCT\r\n        RP.PROJ_UID, RP.CREATED_DATE\r\n    FROM\r\n        BUILDSCHEMA.MSP_TVF_RESOURCE_PLANS_#NOLOCK(@siteId) AS RP\r\n    LEFT JOIN \r\n        BUILDSCHEMA.MSP_TVF_PROJECTS_#NOLOCK(@siteId) AS P ON RP.PROJ_UID = P.PROJ_UID\r\n    LEFT JOIN \r\n        BUILDSCHEMA.MSP_TVF_RESOURCE_PLAN_ASSIGNMENTS_#NOLOCK(@siteId) AS RPA ON RP.PROJ_UID = RPA.PROJ_UID\r\n    WHERE \r\n        P.WRES_UID = @resUid\r\n        OR RP.[RESPLAN_CHECKOUTBY]=@resUid \r\n        OR RPA.RES_UID=@resUid\r\n    \r\n    INSERT INTO @Projects (Item)\r\n    SELECT \r\n        PROJ_UID \r\n    FROM #TempResourcePlans\r\n    ORDER BY \r\n        CREATED_DATE\r\n        \r\n    SELECT Item from @Projects\r\n".Replace("BUILDSCHEMA", base.SchemaName);
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.Parameters.Add(DAL.SubDal.CreateStoredProcedureParameter("@resUid", resUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input));
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], sqlCommand);
		return dataSet;
	}

	public new DataSet ExportUserResourcePlansDetails(ISet<Guid> projects)
	{
		if (SplitUserDataForExportDatabaseUpgrade.IsInstalled(_dal))
		{
			return base.ExportUserResourcePlansDetails(projects);
		}
		string cmdText = "\r\n    -- Resource Plan information\r\n    SELECT \r\n        RP.[PROJ_UID] AS ProjectId,\r\n        P.[PROJ_NAME] AS ProjectName,\r\n        RP.[RESPLAN_UTILIZATION_TYPE] AS ResourcePlanUtilizationType,\r\n        RP.[RESPLAN_UTILIZATION_DATE] AS ResourcePlanUtilizationDate,\r\n        R1.[RES_UID] AS ResourceId,\r\n        R1.[RES_NAME] AS ResourceName,\r\n        RP.[RESPLAN_CHECKOUTBY] AS ResourcePlanCheckedOutById,\r\n        R.[RES_NAME] AS ResourcePlanCheckedOutByName,\r\n        RP.[RESPLAN_CHECKOUTDATE] AS ResourcePlanCheckoutDate,\r\n        RP.[RESPLAN_PUBLISH_STATUS] AS ResourcePlanPublishStatus,\r\n        RP.[PROJ_CURRENT_REV_COUNTER] AS ProjectCurrentRevCounter,\r\n        RP.[PROJ_CURRENT_REV_RANK] AS ProjectCurrentRevRank,\r\n        RP.[CREATED_DATE] AS ResourcePlanCreationDate,\r\n        RP.[MOD_DATE] AS ResourcePlanModDate,\r\n        RP.[CREATED_REV_COUNTER] AS ResourcePlanCreatedRevCounter,\r\n        RP.[MOD_REV_COUNTER] AS ResourcePlanModRevCounter,\r\n        RP.[RESPLAN_START_DATE] AS ResourcePlanStartDate,\r\n        RP.[RESPLAN_FINISH_DATE] AS ResourcePlanFinishDate\r\n    FROM \r\n        BUILDSCHEMA.MSP_TVF_RESOURCE_PLANS_#NOLOCK(@siteId) AS RP\r\n    INNER JOIN @projects RP2 \r\n        ON RP2.Item = RP.PROJ_UID\r\n    LEFT JOIN BUILDSCHEMA.MSP_TVF_PROJECTS_#NOLOCK(@siteId) AS P \r\n        ON RP.PROJ_UID = P.PROJ_UID\r\n    LEFT JOIN \r\n        pjpub.MSP_TVF_RESOURCES_#NOLOCK(@siteId) AS R\r\n        ON RP.[RESPLAN_CHECKOUTBY] = R.RES_UID\r\n    LEFT JOIN \r\n        pjpub.MSP_TVF_RESOURCES_#NOLOCK(@siteId) AS R1\r\n    ON P.[WRES_UID] = R1.RES_UID\r\n\r\n    -- Resource Plan Assignment information\r\n    SELECT \r\n        RPA.[PROJ_UID] AS ProjectId,\r\n       P.[PROJ_NAME] AS ProjectName,\r\n       RPA.[ASSN_UID] AS AssignmentId,\r\n       RPA.[RESERVED_DATA] AS ReservedData,\r\n       RPA.[ASSN_ACT_FINISH] AS AssignmentActualFinish,\r\n       RPA.[ASSN_ACT_START] AS AssignmentActualStart,\r\n       RPA.[ASSN_RES_TYPE] AS AssignmentResourceType,\r\n       RPA.[ASSN_IS_OVERALLOCATED] AS AssignmentIsOverAllocated,\r\n       RPA.[ASSN_WORK_CONTOUR] AS AssignmentWorkContour,\r\n       RPA.[ASSN_START_VAR] AS AssignmentStartVariance,\r\n       RPA.[ASSN_FINISH_VAR] AS AssignmentFinishVariance,\r\n       RPA.[ASSN_UPDATE_NEEDED] AS AssignmentUpdateNeeded,\r\n       RPA.[ASSN_HAS_LINKED_FIELDS] AS AssignmentHasLinkedFields,\r\n       RPA.[ASSN_IS_CONFIRMED] AS AssignmentIsConfirmed,\r\n       RPA.[ASSN_RESPONSE_PENDING] AS AssignmentResponsePending,\r\n       RPA.[ASSN_HAS_NOTES] AS AssignmentHasNotes,\r\n       RPA.[ASSN_TEAM_STATUS_PENDING] AS AssignmentTeamStatusPending,\r\n       RPA.[RES_UID] AS ResourceId,\r\n       R.[RES_NAME] AS ResourceName,\r\n       RPA.[ASSN_START_DATE] AS AssignmentStartDate,\r\n       RPA.[ASSN_FINISH_DATE] AS AssignmentFinishDate,\r\n       RPA.[ASSN_DELAY] AS AssignmentDelay,\r\n       RPA.[ASSN_DELAY_FMT] AS AssignmentDelayFMT,\r\n       RPA.[ASSN_LEVELING_DELAY] AS AssignmentLevelingDelay,\r\n       RPA.[ASSN_COST_RATE_TABLE] AS AssignmentCostRateTable,\r\n       RPA.[ASSN_MATERIAL_RATE_FMT] AS AssignmentMaterialRateFMT,\r\n       RPA.[ASSN_UNITS] AS AssignmentUnits,\r\n       RPA.[ASSN_WORK] AS AssignmentWork,\r\n       RPA.[ASSN_ACT_WORK] AS AssignmentActualWork,\r\n       RPA.[ASSN_REG_WORK] AS AssignmentRegularWork,\r\n       RPA.[ASSN_REM_WORK] AS AssignmentRemainingWork,\r\n       RPA.[ASSN_COST] AS AssignmentCost,\r\n       RPA.[ASSN_ACT_COST] AS AssignmentActualCost,\r\n       RPA.[ASSN_REM_COST] AS AssignmentRemainingCost,\r\n       RPA.[ASSN_OVT_WORK] AS AssignmentOvertimeWork,\r\n       RPA.[ASSN_ACT_OVT_WORK] AS AssignmentActualOvertimeWork,\r\n       RPA.[ASSN_REM_OVT_WORK] AS AssignmentRemainingOvertimeWork,\r\n       RPA.[ASSN_ACT_OVT_COST] AS AssignmentActualOvertimeCost,\r\n       RPA.[ASSN_REM_OVT_COST] AS AssignmentRemainingOvertimeCost,\r\n       RPA.[ASSN_RTF_NOTES] AS AssignmentRTFNotes,\r\n       RPA.[ASSN_BOOKING_TYPE] AS AssignmentBookingType,\r\n       RPA.[ASSN_TD_MOD_DATE] AS AssignmentTDModeDate,\r\n       RPA.[ASSN_TD_MOD_COUNTER] AS AssignmentTDModCounter,\r\n       RPA.[ASSN_OVT_COST] AS AssignmentOvertimeCost,\r\n       RPA.[ASSN_STOP_DATE] AS AssignmentStopDate,\r\n       RPA.[ASSN_RESUME_DATE] AS AssignmentResumeDate,\r\n       RPA.[CREATED_DATE] AS CreatedDate,\r\n       RPA.[MOD_DATE] AS ModDate,\r\n       RPA.[CREATED_REV_COUNTER] AS CreatedRevCounter,\r\n       RPA.[MOD_REV_COUNTER] AS ModRevCounter\r\n    FROM \r\n        BUILDSCHEMA.MSP_TVF_RESOURCE_PLAN_ASSIGNMENTS_#NOLOCK(@siteId) AS RPA\r\n    INNER JOIN @projects RP2 \r\n        ON RP2.Item = RPA.PROJ_UID\r\n    LEFT JOIN BUILDSCHEMA.MSP_TVF_PROJECTS_#NOLOCK(@siteId) P \r\n        ON RPA.PROJ_UID = P.PROJ_UID\r\n    LEFT JOIN pjpub.MSP_TVF_RESOURCES_#NOLOCK(@siteId) AS R \r\n        ON P.[WRES_UID] = R.RES_UID\r\n\r\n    SELECT\r\n        RPAC.[PROJ_UID] AS ProjectId,\r\n        RPAC.[ASSN_UID] AS AssignmentId,\r\n        RPAC.[MD_PROP_UID] AS MDPropUId,\r\n        CF.MD_PROP_NAME CustomFieldName,\r\n        CustomFieldValue = \r\n        CASE \r\n           WHEN RPAC.FIELD_TYPE_ENUM = 4 THEN CAST(RPAC.DATE_VALUE as sql_variant)\r\n           WHEN RPAC.FIELD_TYPE_ENUM = 6 THEN CAST(RPAC.DUR_VALUE/600.0 as sql_variant)\r\n           WHEN RPAC.FIELD_TYPE_ENUM = 17 THEN CAST(RPAC.FLAG_VALUE as sql_variant)\r\n           WHEN RPAC.FIELD_TYPE_ENUM = 9 THEN CAST(RPAC.NUM_VALUE/100.0 as sql_variant)\r\n           WHEN RPAC.FIELD_TYPE_ENUM = 15 THEN CAST(RPAC.NUM_VALUE as sql_variant)\r\n           WHEN RPAC.FIELD_TYPE_ENUM = 21 THEN CAST(RPAC.TEXT_VALUE as sql_variant)\r\n        END,\r\n        RPAC.[CREATED_DATE] AS CreatedDate,\r\n        RPAC.[MOD_DATE] AS ModDate\r\n    FROM\r\n        BUILDSCHEMA.MSP_TVF_RESOURCE_PLAN_ASSN_CUSTOM_FIELD_VALUES(@siteId) AS RPAC \r\n    INNER JOIN @projects RP2 ON RP2.Item = RPAC.PROJ_UID\r\n    INNER JOIN pjpub.MSP_TVF_CUSTOM_FIELDS_#NOLOCK(@siteId) AS CF \r\n        ON RPAC.MD_PROP_UID=CF.MD_PROP_UID_SECONDARY\r\n    WHERE CF.MD_LOOKUP_TABLE_UID is null\r\n    UNION\r\n    SELECT\r\n        RPAC.[PROJ_UID] AS ProjectId,\r\n        RPAC.[ASSN_UID] AS AssignmentId,\r\n        RPAC.[MD_PROP_UID] AS MDPropUId,\r\n        CF.MD_PROP_NAME CustomFieldName,\r\n        CustomFieldValue = \r\n        CASE \r\n           WHEN RPAC.FIELD_TYPE_ENUM = 4 THEN CAST(LTVAL.LT_VALUE_DATE as sql_variant)\r\n           WHEN RPAC.FIELD_TYPE_ENUM = 6 THEN CAST(LTVAL.LT_VALUE_DUR/600.0 as sql_variant)\r\n           WHEN RPAC.FIELD_TYPE_ENUM = 9 THEN CAST(LTVAL.LT_VALUE_NUM/100.0 as sql_variant)\r\n           WHEN RPAC.FIELD_TYPE_ENUM = 15 THEN CAST(LTVAL.LT_VALUE_NUM as sql_variant)\r\n           WHEN RPAC.FIELD_TYPE_ENUM = 21 THEN CAST(LTVAL.LT_VALUE_TEXT as sql_variant)\r\n        END,\r\n        RPAC.[CREATED_DATE] AS CreatedDate,\r\n        RPAC.[MOD_DATE] AS ModDate\r\n    FROM\r\n        BUILDSCHEMA.MSP_TVF_RESOURCE_PLAN_ASSN_CUSTOM_FIELD_VALUES(@siteId) AS RPAC \r\n    INNER JOIN @projects RP2 ON RP2.Item = RPAC.PROJ_UID\r\n    INNER JOIN pjpub.MSP_TVF_CUSTOM_FIELDS_#NOLOCK(@siteId) AS CF \r\n        ON RPAC.MD_PROP_UID=CF.MD_PROP_UID_SECONDARY\r\n    LEFT JOIN pjpub.MSP_TVF_LOOKUP_TABLE_VALUES_#NOLOCK(@siteId) AS LTVAL\r\n        ON RPAC.CODE_VALUE = LTVAL.LT_STRUCT_UID\r\n    WHERE CF.MD_LOOKUP_TABLE_UID is not null\r\n".Replace("BUILDSCHEMA", base.SchemaName);
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.Parameters.Add(CreateStoredProcedureTableParameter("@projects", DAL.SubDal.IEnumerableToSqlDataRecords(projects, new SqlMetaData("Item", SqlDbType.UniqueIdentifier)), "UniqueGuidArray"));
		DataSet dataSet = new DataSet();
		FillTypedDataSet(dataSet, new string[0], sqlCommand);
		dataSet.Tables[0].TableName = "ResourcePlans";
		dataSet.Tables[1].TableName = "ResourcePlanAssignments";
		dataSet.Tables[2].TableName = "ResourcePlanAssignmentCustomFields";
		return dataSet;
	}
}
