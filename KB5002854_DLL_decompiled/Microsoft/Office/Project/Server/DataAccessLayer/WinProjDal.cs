using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class WinProjDal : WinProjDalBase
{
	[Serializable]
	public class WinProjDalException : Exception
	{
		private IPlatformContext _context;

		private string _errorName;

		private PSErrorID _errorNum;

		internal PSErrorID ErrorNum => _errorNum;

		internal string ErrorName => _errorName;

		internal WinProjDalException(IPlatformContext context, string message, Exception innerEx, string errorName, PSErrorID errorNum, params object[] attributeValues)
			: base(message, innerEx)
		{
			_context = context;
			_errorName = errorName;
			_errorNum = errorNum;
			if (errorNum != PSErrorID.NoError)
			{
				_context.Error.AddGeneralErrorTag(880436085u, ULSCat.msoulscat_PS_ProjectOperations, errorName, errorNum, attributeValues);
			}
		}

		internal WinProjDalException(IPlatformContext context, string errorName, PSErrorID errorNum, params object[] attributeValues)
			: this(context, null, null, errorName, errorNum, attributeValues)
		{
		}

		internal WinProjDalException(IPlatformContext context, string message, string errorName, PSErrorID errorNum, params object[] attributeValues)
			: this(context, message, null, errorName, errorNum, attributeValues)
		{
		}

		internal WinProjDalException(IPlatformContext context, Exception innerEx, string errName, PSErrorID errorNum, params object[] attributeValues)
			: this(context, null, innerEx, errName, errorNum, attributeValues)
		{
		}
	}

	private class TaskCustomFieldValueChangeItem : CustomFieldValueChangeItem<TaskCustFieldValuesChangesUdtRecord>
	{
		internal override void ProcessParameters(List<SProcCommand.Parameter> parameters, BatchChangeType changeType)
		{
			TaskCustFieldValuesChangesUdtRecord taskCustFieldValuesChangesUdtRecord = new TaskCustFieldValuesChangesUdtRecord();
			taskCustFieldValuesChangesUdtRecord.OPERATION_TYPE = (int)changeType;
			foreach (SProcCommand.Parameter parameter in parameters)
			{
				if (parameter.Value != null && parameter.Value != DBNull.Value)
				{
					switch (parameter.Name.Substring(1))
					{
					case "CUSTOM_FIELD_UID":
						taskCustFieldValuesChangesUdtRecord.CUSTOM_FIELD_UID = (Guid)parameter.Value;
						break;
					case "PROJ_UID":
						taskCustFieldValuesChangesUdtRecord.PROJ_UID = (Guid)parameter.Value;
						break;
					case "TASK_UID":
						taskCustFieldValuesChangesUdtRecord.TASK_UID = (Guid)parameter.Value;
						break;
					case "MD_PROP_UID":
						taskCustFieldValuesChangesUdtRecord.MD_PROP_UID = (Guid)parameter.Value;
						break;
					case "MD_PROP_ID":
						taskCustFieldValuesChangesUdtRecord.MD_PROP_ID = GetParameterValue(parameter);
						break;
					case "FIELD_TYPE_ENUM":
						taskCustFieldValuesChangesUdtRecord.FIELD_TYPE_ENUM = GetParameterValue(parameter);
						break;
					case "FLAG_VALUE":
						taskCustFieldValuesChangesUdtRecord.FLAG_VALUE = (bool?)parameter.Value;
						break;
					case "DUR_VALUE":
						taskCustFieldValuesChangesUdtRecord.DUR_VALUE = GetNullIntParameterValue(parameter);
						break;
					case "NUM_VALUE":
						taskCustFieldValuesChangesUdtRecord.NUM_VALUE = (decimal?)parameter.Value;
						break;
					case "DUR_FMT":
						taskCustFieldValuesChangesUdtRecord.DUR_FMT = GetNullIntParameterValue(parameter);
						break;
					case "DATE_VALUE":
						taskCustFieldValuesChangesUdtRecord.DATE_VALUE = (DateTime?)parameter.Value;
						break;
					case "CODE_VALUE":
						taskCustFieldValuesChangesUdtRecord.CODE_VALUE = (Guid?)parameter.Value;
						break;
					case "TEXT_VALUE":
						taskCustFieldValuesChangesUdtRecord.TEXT_VALUE = (string)parameter.Value;
						break;
					case "INDICATOR_VALUE":
						taskCustFieldValuesChangesUdtRecord.INDICATOR_VALUE = GetNullIntParameterValue(parameter);
						break;
					case "CREATED_DATE":
						taskCustFieldValuesChangesUdtRecord.CREATED_DATE = (DateTime?)parameter.Value;
						break;
					case "CREATED_REV_COUNTER":
						taskCustFieldValuesChangesUdtRecord.CREATED_REV_COUNTER = GetNullIntParameterValue(parameter);
						break;
					case "MOD_DATE":
						taskCustFieldValuesChangesUdtRecord.MOD_DATE = (DateTime?)parameter.Value;
						break;
					case "MOD_REV_COUNTER":
						taskCustFieldValuesChangesUdtRecord.MOD_REV_COUNTER = GetNullIntParameterValue(parameter);
						break;
					case "DELETED_DATE":
						taskCustFieldValuesChangesUdtRecord.DELETED_DATE = (DateTime?)parameter.Value;
						break;
					case "DELETED_REV_COUNTER":
						taskCustFieldValuesChangesUdtRecord.DELETED_REV_COUNTER = GetNullIntParameterValue(parameter);
						break;
					default:
						throw new ArgumentException("More CF parameters are begin processed than expected");
					}
				}
			}
			base.Change = taskCustFieldValuesChangesUdtRecord;
		}
	}

	private class AssnCustomFieldValueChangeItem : CustomFieldValueChangeItem<AssnCustFieldValuesChangesUdtRecord>
	{
		internal override void ProcessParameters(List<SProcCommand.Parameter> parameters, BatchChangeType changeType)
		{
			AssnCustFieldValuesChangesUdtRecord assnCustFieldValuesChangesUdtRecord = new AssnCustFieldValuesChangesUdtRecord();
			assnCustFieldValuesChangesUdtRecord.OPERATION_TYPE = (int)changeType;
			foreach (SProcCommand.Parameter parameter in parameters)
			{
				if (parameter.Value != null && parameter.Value != DBNull.Value)
				{
					switch (parameter.Name.Substring(1))
					{
					case "CUSTOM_FIELD_UID":
						assnCustFieldValuesChangesUdtRecord.CUSTOM_FIELD_UID = (Guid)parameter.Value;
						break;
					case "PROJ_UID":
						assnCustFieldValuesChangesUdtRecord.PROJ_UID = (Guid)parameter.Value;
						break;
					case "ASSN_UID":
						assnCustFieldValuesChangesUdtRecord.ASSN_UID = (Guid)parameter.Value;
						break;
					case "MD_PROP_UID":
						assnCustFieldValuesChangesUdtRecord.MD_PROP_UID = (Guid)parameter.Value;
						break;
					case "MD_PROP_ID":
						assnCustFieldValuesChangesUdtRecord.MD_PROP_ID = GetParameterValue(parameter);
						break;
					case "FIELD_TYPE_ENUM":
						assnCustFieldValuesChangesUdtRecord.FIELD_TYPE_ENUM = GetParameterValue(parameter);
						break;
					case "FLAG_VALUE":
						assnCustFieldValuesChangesUdtRecord.FLAG_VALUE = (bool?)parameter.Value;
						break;
					case "DUR_VALUE":
						assnCustFieldValuesChangesUdtRecord.DUR_VALUE = GetNullIntParameterValue(parameter);
						break;
					case "NUM_VALUE":
						assnCustFieldValuesChangesUdtRecord.NUM_VALUE = (decimal?)parameter.Value;
						break;
					case "DUR_FMT":
						assnCustFieldValuesChangesUdtRecord.DUR_FMT = GetNullIntParameterValue(parameter);
						break;
					case "DATE_VALUE":
						assnCustFieldValuesChangesUdtRecord.DATE_VALUE = (DateTime?)parameter.Value;
						break;
					case "CODE_VALUE":
						assnCustFieldValuesChangesUdtRecord.CODE_VALUE = (Guid?)parameter.Value;
						break;
					case "TEXT_VALUE":
						assnCustFieldValuesChangesUdtRecord.TEXT_VALUE = (string)parameter.Value;
						break;
					case "INDICATOR_VALUE":
						assnCustFieldValuesChangesUdtRecord.INDICATOR_VALUE = GetNullIntParameterValue(parameter);
						break;
					case "CREATED_DATE":
						assnCustFieldValuesChangesUdtRecord.CREATED_DATE = (DateTime?)parameter.Value;
						break;
					case "CREATED_REV_COUNTER":
						assnCustFieldValuesChangesUdtRecord.CREATED_REV_COUNTER = GetNullIntParameterValue(parameter);
						break;
					case "MOD_DATE":
						assnCustFieldValuesChangesUdtRecord.MOD_DATE = (DateTime?)parameter.Value;
						break;
					case "MOD_REV_COUNTER":
						assnCustFieldValuesChangesUdtRecord.MOD_REV_COUNTER = GetNullIntParameterValue(parameter);
						break;
					case "DELETED_DATE":
						assnCustFieldValuesChangesUdtRecord.DELETED_DATE = (DateTime?)parameter.Value;
						break;
					case "DELETED_REV_COUNTER":
						assnCustFieldValuesChangesUdtRecord.DELETED_REV_COUNTER = GetNullIntParameterValue(parameter);
						break;
					default:
						throw new ArgumentException("More CF parameters are begin processed than expected");
					}
				}
			}
			base.Change = assnCustFieldValuesChangesUdtRecord;
		}
	}

	private abstract class CustomFieldChangesBatch<T>
	{
		protected WinProjDal _winprojDal;

		protected List<T> _changesList = new List<T>();

		internal CustomFieldChangesBatch(WinProjDal winprojDal)
		{
			_winprojDal = winprojDal;
		}

		internal void AddChangeItem(T item)
		{
			_changesList.Add(item);
		}

		internal abstract void DbFlush();
	}

	private sealed class AssignmentCustomFieldChangesBatch : CustomFieldChangesBatch<AssnCustFieldValuesChangesUdtRecord>
	{
		internal AssignmentCustomFieldChangesBatch(WinProjDal winprojDal)
			: base(winprojDal)
		{
		}

		internal override void DbFlush()
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Expected O, but got Unknown
			if (!_changesList.Any())
			{
				return;
			}
			SPMonitoredScope val = new SPMonitoredScope("AssnCustomFields - Flush");
			try
			{
				_winprojDal.UpdateAssnCustomFieldsValues(_changesList);
				_changesList.Clear();
			}
			catch (InvalidCastException ex)
			{
				ULS.SendTraceTag(7975001u, ULSCat.msoulscat_PS_ActiveCache, ULSTraceLevel.Unexpected, "Project Failed while Saving Assignments Custom fields to DB with this Error={0}", ex.Message);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}

		internal static AssnCustFieldValuesChangesUdtRecord CreateChangeItem(List<SProcCommand.Parameter> parameters, BatchChangeType changeType)
		{
			AssnCustomFieldValueChangeItem assnCustomFieldValueChangeItem = new AssnCustomFieldValueChangeItem();
			assnCustomFieldValueChangeItem.Initialize(parameters, changeType);
			return assnCustomFieldValueChangeItem.Change;
		}
	}

	private sealed class TaskCustomFieldChangesBatch : CustomFieldChangesBatch<TaskCustFieldValuesChangesUdtRecord>
	{
		internal TaskCustomFieldChangesBatch(WinProjDal winprojDal)
			: base(winprojDal)
		{
		}

		internal override void DbFlush()
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Expected O, but got Unknown
			if (!_changesList.Any())
			{
				return;
			}
			SPMonitoredScope val = new SPMonitoredScope("TaskCustomFields - Flush");
			try
			{
				_winprojDal.UpdateTaskCustomFieldsValues(_changesList);
				_changesList.Clear();
			}
			catch (InvalidCastException ex)
			{
				ULS.SendTraceTag(7975002u, ULSCat.msoulscat_PS_ActiveCache, ULSTraceLevel.Unexpected, "Project Failed while Saving Task Custom fields to DB with this Error={0}", ex.Message);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}

		internal static TaskCustFieldValuesChangesUdtRecord CreateChangeItem(List<SProcCommand.Parameter> parameters, BatchChangeType changeType)
		{
			TaskCustomFieldValueChangeItem taskCustomFieldValueChangeItem = new TaskCustomFieldValueChangeItem();
			taskCustomFieldValueChangeItem.Initialize(parameters, changeType);
			return taskCustomFieldValueChangeItem.Change;
		}
	}

	internal const int MaxResourceNamesToMatchBatchSize = 50;

	internal const string SP_ReadColumnTypes = "MSP_WINPROJ_READ_COLUMN_TYPES";

	internal const string SP_CreateCalendar = "MSP_WINPROJ_CREATE_PROJECT_CALENDAR";

	internal const string SP_CreateEnterpriseBaseCalendar = "MSP_WINPROJ_CREATE_ENTERPRISE_BASE_CALENDAR";

	internal const string SP_CreateProject = "MSP_WINPROJ_CREATE_PROJECT";

	internal const string SP_CreateResource = "MSP_WINPROJ_CREATE_PROJECT_RESOURCE";

	internal const string SP_CreateTask = "MSP_WINPROJ_CREATE_TASK";

	internal const string SP_CreateAssignment = "MSP_WINPROJ_CREATE_ASSIGNMENT";

	internal const string SP_CreateLink = "MSP_WINPROJ_CREATE_LINK";

	internal const string SP_CreateProjectFrontEnd = "MSP_WINPROJ_CREATE_PROJECT_FRONT_END";

	internal const string SP_CreateCustomField = "MSP_WINPROJ_CREATE_OR_UPDATE_LOCAL_CUSTOM_FIELD";

	internal const string SP_CreateLookupTable = "MSP_WINPROJ_CREATE_OR_UPDATE_PROJECT_LOOKUP_TABLE";

	internal const string SP_CreateLookupTableMask = "MSP_WINPROJ_CREATE_OR_UPDATE_PROJECT_LOOKUP_TABLE_MASK";

	internal const string SP_CreateLookupTableStructure = "MSP_WINPROJ_CREATE_PROJECT_LOOKUP_TABLE_STRUCTURE";

	internal const string SP_CreateOrUpdateAssignmentBaseline = "MSP_WINPROJ_CREATE_OR_UPDATE_ASSIGNMENT_BASELINE";

	internal const string SP_CreateOrUpdateResourceBaseline = "MSP_WINPROJ_CREATE_OR_UPDATE_RESOURCE_BASELINE";

	internal const string SP_CreateOrUpdateTaskBaseline = "MSP_WINPROJ_CREATE_OR_UPDATE_TASK_BASELINE";

	internal const string SP_CreateAssignmentCustomFieldValue = "MSP_WINPROJ_CREATE_ASSIGNMENT_CUSTOM_FIELD_VALUE";

	internal const string SP_CreateOrUpdateAssignmentCustomFieldValue = "MSP_WINPROJ_CREATE_OR_UPDATE_ASSIGNMENT_CUSTOM_FIELD_VALUE";

	internal const string SP_CreateResourceCustomFieldValue = "MSP_WINPROJ_CREATE_PROJECT_RESOURCE_CUSTOM_FIELD_VALUE";

	internal const string SP_CreateOrUpdateResourceCustomFieldValue = "MSP_WINPROJ_CREATE_OR_UPDATE_PROJECT_RESOURCE_CUSTOM_FIELD_VALUE";

	internal const string SP_CreateTaskCustomFieldValue = "MSP_WINPROJ_CREATE_TASK_CUSTOM_FIELD_VALUE";

	internal const string SP_CreateOrUpdateTaskCustomFieldValue = "MSP_WINPROJ_CREATE_OR_UPDATE_TASK_CUSTOM_FIELD_VALUE";

	internal const string SP_CreateProjectCustomFieldValue = "MSP_WINPROJ_CREATE_PROJECT_CUSTOM_FIELD_VALUE";

	internal const string SP_CreateOrUpdateProjectCustomFieldValue = "MSP_WINPROJ_CREATE_OR_UPDATE_PROJECT_CUSTOM_FIELD_VALUE";

	internal const string SP_UpdateProjectMultiValueCustomFieldValues = "MSP_WINPROJ_UPDATE_PROJECT_MULTIVALUE_CUSTOM_FIELD_VALUES";

	internal const string SP_UpdateResourceMultiValueCustomFieldValues = "MSP_WINPROJ_UPDATE_PROJECT_RESOURCE_MULTIVALUE_CUSTOM_FIELD_VALUES";

	internal const string SP_DeleteCalendars = "MSP_WINPROJ_DELETE_PROJECT_CALENDARS";

	internal const string SP_DeleteResources = "MSP_WINPROJ_DELETE_PROJECT_RESOURCES";

	internal const string SP_DeleteTasks = "MSP_WINPROJ_DELETE_TASKS";

	internal const string SP_DeleteAssignments = "MSP_WINPROJ_DELETE_ASSIGNMENTS";

	internal const string SP_DeleteLinks = "MSP_WINPROJ_DELETE_LINKS";

	internal const string SP_DeleteProjectFrontEnds = "MSP_WINPROJ_DELETE_PROJECT_FRONT_ENDS";

	internal const string SP_DeleteLookupTableStructures = "MSP_WINPROJ_DELETE_PROJECT_LOOKUP_TABLE_STRUCTURES";

	internal const string SP_DeleteCustomFieldValuesForAssignmentAndProp = "MSP_WINPROJ_DELETE_CUSTOM_FIELD_VALUES_FOR_ASSIGNMENT_AND_PROP";

	internal const string SP_DeleteCustomFieldValuesForTaskAndProp = "MSP_WINPROJ_DELETE_CUSTOM_FIELD_VALUES_FOR_TASK_AND_PROP";

	internal const string SP_DeleteCustomFieldValuesForResourceAndProp = "MSP_WINPROJ_DELETE_CUSTOM_FIELD_VALUES_FOR_PROJECT_RESOURCE_AND_PROP";

	internal const string SP_DeleteCustomFieldValuesForProjectAndProp = "MSP_WINPROJ_DELETE_CUSTOM_FIELD_VALUES_FOR_PROJECT_AND_PROP";

	internal const string SP_DeleteOldProjectLookupTables = "MSP_WINPROJ_DELETE_OLD_PROJECT_LOOKUP_TABLES";

	internal const string SP_DeleteOldProjectLookupTableMasks = "MSP_WINPROJ_DELETE_OLD_PROJECT_LOOKUP_TABLE_MASKS";

	internal const string SP_DeleteOldProjectCustomFields = "MSP_WINPROJ_DELETE_OLD_PROJECT_CUSTOM_FIELDS";

	internal const string SP_DeleteAssignmentBaseline = "MSP_WINPROJ_DELETE_ASSIGNMENT_BASELINE";

	internal const string SP_DeleteResourceBaseline = "MSP_WINPROJ_DELETE_RESOURCE_BASELINE";

	internal const string SP_DeleteTaskBaseline = "MSP_WINPROJ_DELETE_TASK_BASELINE";

	internal const string SP_ReadGlobalCustomFields = "MSP_WINPROJ_READ_GLOBAL_CUSTOM_FIELD_METADATA";

	internal const string SP_ReadLocalCustomFieldsForPids = "MSP_WINPROJ_READ_LOCAL_CUSTOM_FIELDS_FOR_PIDS";

	internal const string SP_ReadGlobalCustomFieldsForPids = "MSP_WINPROJ_READ_GLOBAL_CUSTOM_FIELDS_FOR_PIDS";

	internal const string SP_ReadGlobalLookupTables = "MSP_WINPROJ_READ_GLOBAL_LOOKUP_TABLES";

	internal const string SP_StartEGlobalProjUpdate = "MSP_WINPROJ_START_EGLOBAL_PROJ_UPDATE";

	internal const string SP_ReadEntResData = "MSP_WINPROJ_READ_ENT_RES_DATA";

	internal const string SP_SetProjectName = "MSP_WINPROJ_SET_PROJECT_NAME";

	internal const string SP_AppendNTextData = "MSP_WINPROJ_APPEND_NTEXT_DATA";

	internal const string SP_AppendBinaryData = "MSP_WINPROJ_APPEND_BINARY_DATA";

	internal const string SP_ExecuteSql = "sp_executesql";

	internal const string SP_UpdateTaskCalculatedFields = "MSP_WINPROJ_UPDATE_TASK_CALCULATED_FIELDS";

	internal const string SP_UpdateProjectLookupTableFullValue = "MSP_WINPROJ_UPDATE_PROJECT_LOOKUP_TABLE_FULL_VALUE";

	internal const string Param_Prefix = "@";

	internal const string Column_DeletionUidArray = "UIDS";

	internal const string Param_BINARY_DATA = "@BINARY_DATA";

	internal const string Param_CODE_VALUE = "@CODE_VALUE";

	internal const string Param_CODEVALUES = "@CODEVALUES";

	internal const string Param_CREATED_DATE = "@CREATED_DATE";

	internal const string Param_CREATED_REV_COUNTER = "@CREATED_REV_COUNTER";

	internal const string Param_CUSTOM_FIELD_UID = "@CUSTOM_FIELD_UID";

	internal const string Param_DATE_VALUE = "@DATE_VALUE";

	internal const string Param_DELETED_DATE = "@DELETED_DATE";

	internal const string Param_DELETED_REV_COUNTER = "@DELETED_REV_COUNTER";

	internal const string Param_DeletionUidArray = "@UIDS";

	internal const string Param_DUR_FMT = "@DUR_FMT";

	internal const string Param_DUR_VALUE = "@DUR_VALUE";

	internal const string Param_FIELD_TYPE_ENUM = "@FIELD_TYPE_ENUM";

	internal const string Param_FLAG_VALUE = "@FLAG_VALUE";

	internal const string Param_GET_ASSN_DATA = "@GET_ASSN_DATA";

	internal const string Param_GET_BASELINES = "@GET_BASELINES";

	internal const string Param_GET_CAL_DATA = "@GET_CAL_DATA";

	internal const string Param_GET_CUSTOM_FIELD_METADATA = "@GET_CUSTOM_FIELD_METADATA";

	internal const string Param_GET_CUSTOM_FIELD_VALUES = "@GET_CUSTOM_FIELD_VALUES";

	internal const string Param_GET_DELETIONS = "@GET_DELETIONS";

	internal const string Param_GET_LINK_DATA = "@GET_LINK_DATA";

	internal const string Param_GET_LOOKUP_TABLE_DATA = "@GET_LOOKUP_TABLE_DATA";

	internal const string Param_GET_LOOKUP_TABLE_MASK_DATA = "@GET_LOOKUP_TABLE_MASK_DATA";

	internal const string Param_GET_LOOKUP_TABLE_STRUCTURE_DATA = "@GET_LOOKUP_TABLE_STRUCTURE_DATA";

	internal const string Param_GET_PFE_COMMAND_BAR = "@GET_PFE_COMMAND_BAR";

	internal const string Param_GET_PFE_DRAWING = "@GET_PFE_DRAWING";

	internal const string Param_GET_PFE_EDIT_DB = "@GET_PFE_EDIT_DB";

	internal const string Param_GET_PFE_FILTER = "@GET_PFE_FILTER";

	internal const string Param_GET_PFE_GROUP = "@GET_PFE_GROUP";

	internal const string Param_GET_PFE_MAP = "@GET_PFE_MAP";

	internal const string Param_GET_PFE_REPORT = "@GET_PFE_REPORT";

	internal const string Param_GET_PFE_TABLE = "@GET_PFE_TABLE";

	internal const string Param_GET_PFE_UDM = "@GET_PFE_UDM";

	internal const string Param_GET_PFE_VBA = "@GET_PFE_VBA";

	internal const string Param_GET_PFE_VIEW = "@GET_PFE_VIEW";

	internal const string Param_GET_PROJECT_DATA = "@GET_PROJECT_DATA";

	internal const string Param_GET_RES_DATA = "@GET_RES_DATA";

	internal const string Param_GET_TASK_DATA = "@GET_TASK_DATA";

	internal const string Param_IMAGE_COLUMN_NAME = "@IMAGE_COLUMN_NAME";

	internal const string Param_INDICATOR_VALUE = "@INDICATOR_VALUE";

	internal const string Param_IS_OWNER = "@IS_OWNER";

	internal const string Param_LT_UID = "@LT_UID";

	internal const string Param_MAX_BASELINE_NUM = "@MAX_BASELINE_NUM";

	internal const string Param_MAX_MD_PROP_ID = "@MAX_MD_PROP_ID";

	internal const string Param_MD_ENT_TYPE_UID = "@MD_ENT_TYPE_UID";

	internal const string Param_MD_PROP_NAME = "@MD_PROP_NAME";

	internal const string Param_MD_PROP_ID = "@MD_PROP_ID";

	internal const string Param_MD_PROP_TYPE_ENUM = "@MD_PROP_TYPE_ENUM";

	internal const string Param_MD_PROP_UID = "@MD_PROP_UID";

	internal const string Param_MIN_MD_PROP_ID = "@MIN_MD_PROP_ID";

	internal const string Param_MOD_DATE = "@MOD_DATE";

	internal const string Param_MOD_REV_COUNTER = "@MOD_REV_COUNTER";

	internal const string Param_NTEXT_COLUMN_NAME = "@NTEXT_COLUMN_NAME";

	internal const string Param_NTEXT_DATA = "@NTEXT_DATA";

	internal const string Param_NUM_VALUE = "@NUM_VALUE";

	internal const string Param_params = "@params";

	internal const string Param_PROJ_CHECKOUTBY = "@PROJ_CHECKOUTBY";

	internal const string Param_PROJ_SESSION_UID = "@PROJ_SESSION_UID";

	internal const string Param_PROJ_SESSION_DESCRIPTION = "@PROJ_SESSION_DESCRIPTION";

	internal const string Param_PROJ_NAME = "@PROJ_NAME";

	internal const string Param_PROJ_TYPE = "@PROJ_TYPE";

	internal const string Param_PROJ_UID = "@PROJ_UID";

	internal const string Param_RES_UID = "@RES_UID";

	internal const string Param_RES_UIDS = "@RES_UIDS";

	internal const string Param_RES_NAME = "@RES_NAME";

	internal const string Param_REV_RANK = "@REV_RANK";

	internal const string Param_ROW_UID = "@ROW_UID";

	internal const string Param_ROW_UID_COLUMN_NAME = "@ROW_UID_COLUMN_NAME";

	internal const string Param_stmt = "@stmt";

	internal const string Param_TABLE_NAME = "@TABLE_NAME";

	internal const string Param_TEXT_VALUE = "@TEXT_VALUE";

	internal const string DataType_bit = "bit";

	internal const string DataType_datetime = "datetime";

	internal const string DataType_decimal = "decimal(25,6)";

	internal const string DataType_image = "image";

	internal const string DataType_int = "int";

	internal const string DataType_NAME = "NAME";

	internal const string DataType_ntext = "ntext";

	internal const string DataType_smallint = "smallint";

	internal const string DataType_sql_variant = "sql_variant";

	internal const string DataType_tinyint = "tinyint";

	internal const string DataType_uniqueidentifier = "uniqueidentifier";

	internal const string DataType_nvarchar = "nvarchar(255)";

	internal const string SQL_UpdateCalendarSuffix = " WHERE CAL_UID = @CAL_UID AND PROJ_UID = @PROJ_UID";

	internal const string SQL_UpdateProjectSuffix = " WHERE PROJ_UID = @PROJ_UID";

	internal const string SQL_UpdateResourceSuffix = " WHERE RES_UID = @RES_UID AND PROJ_UID = @PROJ_UID";

	internal const string SQL_UpdateTaskSuffix = " WHERE TASK_UID = @TASK_UID AND PROJ_UID = @PROJ_UID";

	internal const string SQL_UpdateLinkSuffix = " WHERE LINK_UID = @LINK_UID AND PROJ_UID = @PROJ_UID";

	internal const string SQL_UpdateAssignmentSuffix = " ,WASSN_MGR_UPDATED = 1 WHERE ASSN_UID = @ASSN_UID AND PROJ_UID = @PROJ_UID";

	internal const string SQL_UpdateProjectFrontEndSuffix = " WHERE PFE_UID = @PFE_UID AND PROJ_UID = @PROJ_UID";

	internal const string SQL_UpdateLookupTableStructureSuffix = " WHERE LT_STRUCT_UID = @LT_STRUCT_UID AND PROJ_UID = @PROJ_UID";

	private TaskCustomFieldChangesBatch _taskCustomFieldChangesBatch;

	private AssignmentCustomFieldChangesBatch _assnCustomFieldChangesBatch;

	internal ProjectDal ProjectDal => _store switch
	{
		DataStoreEnum.WorkingStore => _dal.Working.Project, 
		DataStoreEnum.PublishedStore => _dal.Operational.Project, 
		_ => throw new ArgumentException("Unsupported store: " + _store), 
	};

	internal DataStoreEnum Store => _store;

	internal DAL Dal => _dal;

	internal Guid UserGuid => _dal.Context.ResId;

	internal string SQL_UpdatePrefix(string tableName)
	{
		return string.Format(CultureInfo.InvariantCulture, "UPDATE {0}.{1} SET ", new object[2]
		{
			_store.GetSchemaName(_dal),
			PSDatabaseUtility.GetSiteSelectionSqlFunctionCall(tableName)
		});
	}

	internal WinProjDal(DAL dal, DataStoreEnum dataStore)
		: base(dal, dataStore)
	{
		_taskCustomFieldChangesBatch = new TaskCustomFieldChangesBatch(this);
		_assnCustomFieldChangesBatch = new AssignmentCustomFieldChangesBatch(this);
	}

	internal void ExecuteStoredProcedure(string spName, params SqlParameter[] parameters)
	{
		ExecuteStoredProcedureNoResult(spName, parameters);
	}

	internal PSErrorID StartEnterpriseGlobalProjectUpdate(Guid backupProjUID, DateTime backupDate, int revRank, int modRevCounter, decimal winprojProjectVersion)
	{
		ULSCat msoulscat_PS_ActiveCache = ULSCat.msoulscat_PS_ActiveCache;
		if (ULS.ShouldTrace(msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose))
		{
			_dal.Context.Error.SendTraceTag(1635087727u, msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose, "sp name = MSP_WINPROJ_START_EGLOBAL_PROJ_UPDATE");
		}
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID_BACKUP", backupProjUID, DbType.Guid, ParameterDirection.Input);
		if (ULS.ShouldTrace(msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose))
		{
			_dal.Context.Error.SendTraceTag(1635087728u, msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose, sqlParameter.ParameterName + " = " + sqlParameter.Value);
		}
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@USER_ID", UserGuid, DbType.Guid, ParameterDirection.Input);
		if (ULS.ShouldTrace(msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose))
		{
			_dal.Context.Error.SendTraceTag(1635087729u, msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose, sqlParameter2.ParameterName + " = " + sqlParameter2.Value);
		}
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@CURDATE", backupDate, DbType.DateTime, ParameterDirection.Input);
		if (ULS.ShouldTrace(msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose))
		{
			_dal.Context.Error.SendTraceTag(1635087730u, msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose, sqlParameter3.ParameterName + " = " + sqlParameter3.Value);
		}
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_NAME_SUFFIX", backupDate.ToString("-yyyyMMddhhmmss", CultureInfo.InvariantCulture), DbType.String, ParameterDirection.Input);
		if (ULS.ShouldTrace(msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose))
		{
			_dal.Context.Error.SendTraceTag(1635087731u, msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose, sqlParameter4.ParameterName + " = " + sqlParameter4.Value);
		}
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@REV_RANK", revRank, DbType.Int32, ParameterDirection.Input);
		if (ULS.ShouldTrace(msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose))
		{
			_dal.Context.Error.SendTraceTag(1635087732u, msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose, sqlParameter5.ParameterName + " = " + sqlParameter5.Value);
		}
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@MOD_REV_COUNTER", modRevCounter, DbType.Int32, ParameterDirection.Input);
		if (ULS.ShouldTrace(msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose))
		{
			_dal.Context.Error.SendTraceTag(1635087733u, msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose, sqlParameter6.ParameterName + " = " + sqlParameter6.Value);
		}
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_WINPROJ_VERSION_NUMBER", winprojProjectVersion, DbType.Decimal, ParameterDirection.Input);
		if (ULS.ShouldTrace(msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose))
		{
			_dal.Context.Error.SendTraceTag(859337330u, msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose, sqlParameter7.ParameterName + " = " + sqlParameter7.Value);
		}
		int num = ExecuteStoredProcedureReturnVal("MSP_WINPROJ_START_EGLOBAL_PROJ_UPDATE", sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7);
		return num switch
		{
			0 => PSErrorID.NoError, 
			1 => PSErrorID.ProjectNotCheckedoutToUser, 
			2 => PSErrorID.ProjectCheckedoutToOtherUser, 
			_ => throw new Exception(string.Format(CultureInfo.InvariantCulture, "Unknown SP return code: {0}", new object[1] { num })), 
		};
	}

	internal void AcquireNextEGlobalRevisionCounter(out int revRank, out int revCount)
	{
		revCount = 0;
		revRank = 0;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@rev_next_seed", 0, DbType.Int32, ParameterDirection.Output);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@rev_rank", 0, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_COUNTER_AcquireNextEGlobalRevisionCounter", sqlParameter, sqlParameter2);
		revCount = (int)sqlParameter.Value;
		revRank = (int)sqlParameter2.Value;
	}

	internal void GetLatestEGlobalRevisionCounter(out int revRank, out int revCount)
	{
		revCount = 0;
		revRank = 0;
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@rev_seed", 0, DbType.Int32, ParameterDirection.Output);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@rev_rank", 0, DbType.Int32, ParameterDirection.Output);
		ExecuteStoredProcedureNoResult("MSP_COUNTER_GetLatestEGlobalRevisionCounter", sqlParameter, sqlParameter2);
		revCount = (int)sqlParameter.Value;
		revRank = (int)sqlParameter2.Value;
	}

	internal void RolloverEGlobalRevisionCounter()
	{
		ExecuteStoredProcedureNoResult("MSP_COUNTER_RolloverEGlobalRevisionCounter");
	}

	internal void FlushCustomFieldValuesChanges()
	{
		_taskCustomFieldChangesBatch.DbFlush();
		_assnCustomFieldChangesBatch.DbFlush();
	}

	internal bool CheckForCustomFieldChange(SProcCommand item)
	{
		switch (item.SPName)
		{
		case "MSP_WINPROJ_CREATE_TASK_CUSTOM_FIELD_VALUE":
			_taskCustomFieldChangesBatch.AddChangeItem(TaskCustomFieldChangesBatch.CreateChangeItem(item.Parameters, BatchChangeType.Insert));
			break;
		case "MSP_WINPROJ_CREATE_OR_UPDATE_TASK_CUSTOM_FIELD_VALUE":
			_taskCustomFieldChangesBatch.AddChangeItem(TaskCustomFieldChangesBatch.CreateChangeItem(item.Parameters, BatchChangeType.InsertUpdate));
			break;
		case "MSP_WINPROJ_DELETE_CUSTOM_FIELD_VALUES_FOR_TASK_AND_PROP":
			_taskCustomFieldChangesBatch.AddChangeItem(TaskCustomFieldChangesBatch.CreateChangeItem(item.Parameters, BatchChangeType.Delete));
			break;
		case "MSP_WINPROJ_CREATE_ASSIGNMENT_CUSTOM_FIELD_VALUE":
			_assnCustomFieldChangesBatch.AddChangeItem(AssignmentCustomFieldChangesBatch.CreateChangeItem(item.Parameters, BatchChangeType.Insert));
			break;
		case "MSP_WINPROJ_DELETE_CUSTOM_FIELD_VALUES_FOR_ASSIGNMENT_AND_PROP":
			_assnCustomFieldChangesBatch.AddChangeItem(AssignmentCustomFieldChangesBatch.CreateChangeItem(item.Parameters, BatchChangeType.Delete));
			break;
		case "MSP_WINPROJ_CREATE_OR_UPDATE_ASSIGNMENT_CUSTOM_FIELD_VALUE":
			_assnCustomFieldChangesBatch.AddChangeItem(AssignmentCustomFieldChangesBatch.CreateChangeItem(item.Parameters, BatchChangeType.InsertUpdate));
			break;
		default:
			return false;
		}
		return true;
	}

	public DataSet ReadSelectedLocalCustomFieldsMetadata(Guid projUid, IEnumerable<Tuple<Guid, ContainerID>> cfMetadata)
	{
		List<CustomFieldsMetadataUdtRecord> customFieldsMetadataParamsAsUdtRecordsCollection = GetCustomFieldsMetadataParamsAsUdtRecordsCollection(cfMetadata);
		return ReadSelectedLocalCustomFieldsMetadata(projUid, customFieldsMetadataParamsAsUdtRecordsCollection);
	}

	public DataSet ReadSelectedCustomFieldsMetadata(Guid projUid, IEnumerable<Tuple<Guid, ContainerID>> localCfMetadata, IEnumerable<Tuple<Guid, ContainerID>> enterpriseCfMetadata)
	{
		List<CustomFieldsMetadataUdtRecord> customFieldsMetadataParamsAsUdtRecordsCollection = GetCustomFieldsMetadataParamsAsUdtRecordsCollection(localCfMetadata);
		List<CustomFieldsMetadataUdtRecord> customFieldsMetadataParamsAsUdtRecordsCollection2 = GetCustomFieldsMetadataParamsAsUdtRecordsCollection(enterpriseCfMetadata);
		return ReadSelectedCustomFieldsMetadata(projUid, customFieldsMetadataParamsAsUdtRecordsCollection, customFieldsMetadataParamsAsUdtRecordsCollection2);
	}

	public DataSet ReadSelectedGlobalCustomFieldsMetadata(IEnumerable<Tuple<Guid, ContainerID>> cfMetadata)
	{
		List<CustomFieldsMetadataUdtRecord> customFieldsMetadataParamsAsUdtRecordsCollection = GetCustomFieldsMetadataParamsAsUdtRecordsCollection(cfMetadata);
		return ReadSelectedGlobalCustomFieldsMetadata(customFieldsMetadataParamsAsUdtRecordsCollection);
	}

	public IProjectServerDataReader ReadProjectNonCoreDataForProject(Guid projUid, int modRevCounter, Dictionary<ContainerID, object> cntrIdMap, bool getCustomFieldValues, bool getBaselines, bool getDeletions, bool bcmMode, List<Guid> backendBinaryContainers)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("EXEC {0}.MSP_WINPROJ_READ_NON_CORE_DATA_FOR_PROJECT \r\n                    @siteId,@PROJ_UID,@MOD_REV_COUNTER,@GET_PROJECT_DATA,@GET_RES_DATA,@GET_TASK_DATA,@GET_ASSN_DATA,@GET_DELETIONS,@GET_BASELINES,@MAX_BASELINE_NUM,@GET_CUSTOM_FIELD_VALUES,@BCM", base.SchemaName).AppendLine();
		string format = (BackendContainersDataTransferDatabaseUpgrade.IsInstalled(_dal) ? "EXEC {0}.MSP_READ_BACKEND_CONTAINER_RECORDS_FOR_CONTAINER @siteId,@PROJ_UID,'{1}'" : "EXEC SP_EXECUTESQL N'SELECT PROJ_UID, CONTAINER_UID, CNTR_TYPE_UID, CNTR_TYPE_NAME, BINARY_DATA, CREATED_DATE, MOD_DATE \r\n                    FROM {0}.MSP_TVF_BACKEND_CONTAINERS(@siteId) T\r\n                    WHERE T.PROJ_UID = @PROJ_UID AND CNTR_TYPE_UID = @containerTypeId', \r\n                N'@siteId uniqueidentifier, @PROJ_UID uniqueidentifier, @containerTypeId uniqueidentifier', \r\n                @siteId, @PROJ_UID, '{1}'");
		foreach (Guid backendBinaryContainer in backendBinaryContainers)
		{
			stringBuilder.AppendFormat(format, base.SchemaName, backendBinaryContainer.ToString()).AppendLine();
		}
		ULS.SendTraceTag(24421319u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "ReadProjectNonCoreDataForProject: Generated SQL: {0}", stringBuilder.ToString());
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@siteId", _dal.Context.Site.ID, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter2 = DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projUid, SqlDbType.UniqueIdentifier, ParameterDirection.Input);
		SqlParameter sqlParameter3 = DAL.SubDal.CreateStoredProcedureParameter("@MOD_REV_COUNTER", modRevCounter, SqlDbType.Int, ParameterDirection.Input);
		SqlParameter sqlParameter4 = DAL.SubDal.CreateStoredProcedureParameter("@GET_PROJECT_DATA", cntrIdMap.ContainsKey(ContainerID.Project), SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter5 = DAL.SubDal.CreateStoredProcedureParameter("@GET_RES_DATA", cntrIdMap.ContainsKey(ContainerID.Resource), SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter6 = DAL.SubDal.CreateStoredProcedureParameter("@GET_TASK_DATA", cntrIdMap.ContainsKey(ContainerID.Task), SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter7 = DAL.SubDal.CreateStoredProcedureParameter("@GET_ASSN_DATA", cntrIdMap.ContainsKey(ContainerID.Assignment), SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter8 = DAL.SubDal.CreateStoredProcedureParameter("@GET_DELETIONS", getDeletions, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter9 = DAL.SubDal.CreateStoredProcedureParameter("@GET_BASELINES", getBaselines, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter10 = DAL.SubDal.CreateStoredProcedureParameter("@MAX_BASELINE_NUM", (short)11, SqlDbType.SmallInt, ParameterDirection.Input);
		SqlParameter sqlParameter11 = DAL.SubDal.CreateStoredProcedureParameter("@GET_CUSTOM_FIELD_VALUES", getCustomFieldValues, SqlDbType.Bit, ParameterDirection.Input);
		SqlParameter sqlParameter12 = DAL.SubDal.CreateStoredProcedureParameter("@BCM", bcmMode, SqlDbType.Bit, ParameterDirection.Input);
		using SqlCommand sqlCommand = CreateSqlCommand(stringBuilder.ToString(), sqlParameter, sqlParameter2, sqlParameter3, sqlParameter4, sqlParameter5, sqlParameter6, sqlParameter7, sqlParameter8, sqlParameter9, sqlParameter10, sqlParameter11, sqlParameter12);
		return ExecuteCommandDataReader(sqlCommand);
	}

	internal DataSet ReadColumnTypes()
	{
		return ExecuteStoredProcedureDataSet("MSP_WINPROJ_READ_COLUMN_TYPES", (SqlParameter[])null);
	}

	internal void ValidateData(string spName, Guid projGuid, int modRevCounter)
	{
		ExecuteStoredProcedureNoResult(spName, DAL.SubDal.CreateStoredProcedureParameter("@PROJ_UID", projGuid, DbType.Guid, ParameterDirection.Input), DAL.SubDal.CreateStoredProcedureParameter("@MOD_REV_COUNTER", modRevCounter, DbType.Int32, ParameterDirection.Input));
	}

	private static List<CustomFieldsMetadataUdtRecord> GetCustomFieldsMetadataParamsAsUdtRecordsCollection(IEnumerable<Tuple<Guid, ContainerID>> customFieldMetadataParameters)
	{
		return customFieldMetadataParameters.Select((Tuple<Guid, ContainerID> p) => new CustomFieldsMetadataUdtRecord
		{
			EntityTypeUid = p.Item1,
			ContainerId = (int)p.Item2
		}).ToList();
	}
}
