using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.WorkflowServices;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "558ee349-7165-4962-9ad0-1ada68978876", ClientLibraryTargets = ClientLibraryTargets.RESTful, ObjectUrlPathPropertyName = "UrlPath", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(ProjectWorkflowInstanceObjectFactory), SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')")]
public class ProjectWorkflowInstance : PJClientCallable
{
	private WorkflowDataSet.WorkflowInstanceRow _workflowInstanceRow;

	private WorkflowDataSet.WorkflowStatusRow _workflowStatusRow;

	private Lazy<WorkflowInstance> _workflowInstance;

	private Lazy<Uri> _urlPath;

	private ProjectWorkflowInstanceCollection _parentCollection;

	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(6)
	{
		{ "WORKFLOW_INSTANCE_UID", "Id" },
		{ "WORKFLOW_OWNER", "WorkflowInstanceOwner" },
		{ "WORKFLOW_ERROR", "WorkflowError" },
		{ "WORKFLOW_ERROR_RESPONSE_CODE", "WorkflowErrorResponseCode" },
		{ "PROJ_UID", "Project" },
		{ "WORKFLOW_CREATED_DATE", "CreatedDate" }
	});

	[ClientCallableProperty]
	[FilterMapping("GetFilterMappingForId")]
	public Guid Id => base.ClientId;

	[ClientCallableProperty]
	public WorkflowInstance WorkflowInstance => _parentCollection.WorkflowInstanceProvider.GetByGuid(base.ClientId);

	public string ObjectId => base.ClientId.ToString();

	public Uri UrlPath => _urlPath.Value;

	[ClientCallableProperty]
	public DateTime CreatedDate
	{
		get
		{
			if (!_workflowInstanceRow.IsWORKFLOW_CREATED_DATENull())
			{
				return _workflowInstanceRow.WORKFLOW_CREATED_DATE;
			}
			return default(DateTime);
		}
	}

	[ClientCallableProperty]
	[FilterMapping("GetFilterMappingForLastSubmittedDate")]
	public DateTime LastSubmittedDate
	{
		get
		{
			if (_workflowStatusRow == null || _workflowStatusRow.IsSUBMITTED_DATENull())
			{
				return default(DateTime);
			}
			return _workflowStatusRow.SUBMITTED_DATE;
		}
	}

	[ClientCallableProperty]
	[FilterMapping("GetFilterMappingForWorkflowInstanceOwner")]
	public SPUser WorkflowInstanceOwner
	{
		get
		{
			if (!_workflowInstanceRow.IsWORKFLOW_OWNERNull())
			{
				return UsersCollection.Instance.GetSPUserByResourceUid(_workflowInstanceRow.WORKFLOW_OWNER);
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public string WorkflowError
	{
		get
		{
			if (!_workflowInstanceRow.IsWORKFLOW_ERRORNull())
			{
				return _workflowInstanceRow.WORKFLOW_ERROR;
			}
			return null;
		}
	}

	[ClientCallableProperty]
	public int WorkflowErrorResponseCode
	{
		get
		{
			if (!_workflowInstanceRow.IsWORKFLOW_ERROR_RESPONSE_CODENull())
			{
				return _workflowInstanceRow.WORKFLOW_ERROR_RESPONSE_CODE;
			}
			return 0;
		}
	}

	[ClientCallableProperty]
	[FilterMapping("GetFilterMappingForWorkflowState")]
	public Workflow.StageStatus WorkflowState
	{
		get
		{
			if (_workflowStatusRow != null)
			{
				return (Workflow.StageStatus)_workflowStatusRow.STAGE_STATUS;
			}
			return Workflow.StageStatus.NotStarted;
		}
	}

	[ClientCallableProperty]
	public Project Project => ProjectCollection.Instance.GetByGuid(_workflowInstanceRow.PROJ_UID);

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	internal ProjectWorkflowInstance(WorkflowDataSet.WorkflowInstanceRow workflowInstanceRow, ProjectWorkflowInstanceCollection instanceCollection)
	{
		_parentCollection = instanceCollection;
		_workflowInstanceRow = workflowInstanceRow;
		_workflowStatusRow = GetStatusRowForInstance(workflowInstanceRow);
		base.ClientId = workflowInstanceRow.WORKFLOW_INSTANCE_UID;
		InitializeWorkflowInstance(_workflowInstanceRow.WORKFLOW_INSTANCE_UID);
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { "ProjectServer/ProjectWorkflowInstances", base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
	}

	private ProjectWorkflowInstance()
	{
	}

	[ClientCallableMethod]
	public WorkflowInstance RestartWorkflow()
	{
		return RestartWorkflow(() => CallPSITag(0u, (PSI psi) => psi.CSOMWebService.RestartWorkflow(_workflowInstanceRow.PROJ_UID)));
	}

	[ClientCallableMethod]
	public WorkflowInstance RestartWorkflowSkipToStage(Guid stageId)
	{
		try
		{
			return RestartWorkflow(() => CallPSITag(0u, (PSI psi) => psi.CSOMWebService.RestartWorkflowSkipToStage(_workflowInstanceRow.PROJ_UID, stageId)));
		}
		catch (PJClientCallableException ex)
		{
			PSErrorID pSErrorCode = (PSErrorID)ex.PSErrorCode;
			if (pSErrorCode == PSErrorID.WorkflowInvalidWorkflowStageUid)
			{
				throw GetPJClientCallableExceptionWithCustomMessage(pSErrorCode, "WORKFLOW_CSOM_STAGE_NOT_FOUND", stageId);
			}
			throw ex;
		}
	}

	public static Filter.FieldOperator GetFilterMappingForWorkflowState(Filter.FieldOperationType operation, object operand)
	{
		if (operation != Filter.FieldOperationType.Equal && operation != Filter.FieldOperationType.NotEqual)
		{
			throw new ArgumentException($"Invalid operation type {operation}");
		}
		if (!int.TryParse(operand.ToString(), out var result))
		{
			throw new ArgumentException($"Invalid integer value {operand}");
		}
		return new Filter.FieldOperator(operation, "STAGE_STATUS", result);
	}

	public static Filter.FieldOperator GetFilterMappingForWorkflowInstanceOwner(Filter.FieldOperationType operation, string property, object operand)
	{
		throw new NotImplementedException();
	}

	public static Filter.FieldOperator GetFilterMappingForId(Filter.FieldOperationType operation, object operand)
	{
		if (operation != Filter.FieldOperationType.Equal && operation != Filter.FieldOperationType.NotEqual)
		{
			throw new ArgumentException($"Invalid operation type {operation}");
		}
		if (!Guid.TryParse(operand.ToString(), out var result))
		{
			throw new ArgumentException($"Invalid Guid value {operand}");
		}
		return new Filter.FieldOperator(operation, "WORKFLOW_INSTANCE_UID", result);
	}

	public static Filter.FieldOperator GetFilterMappingForLastSubmittedDate(Filter.FieldOperationType operation, object operand)
	{
		if (!(operand is DateTime))
		{
			throw new ArgumentException($"Invalid DateTime value {operand}");
		}
		return new Filter.FieldOperator(operation, Filter.MatchType.SingleValue, new Filter.Field("MSP_WORKFLOW_STATUS", "SUBMITTED_DATE"), (DateTime)operand);
	}

	private WorkflowInstance RestartWorkflow(Func<Guid> restartDelegate)
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, _workflowInstanceRow.PROJ_UID);
		try
		{
			Guid workflowInstanceId = restartDelegate();
			return _parentCollection.WorkflowInstanceProvider.ReinitializeForInstance(workflowInstanceId);
		}
		catch (PJClientCallableException ex)
		{
			throw ImproveExceptionMessage(ex);
		}
	}

	private void InitializeWorkflowInstance(Guid workflowInstanceId)
	{
		_workflowInstance = new Lazy<WorkflowInstance>(() => (!(workflowInstanceId != Guid.Empty) || WorkflowInstanceService.Current == null) ? null : WorkflowInstanceService.Current.GetInstance(workflowInstanceId));
	}

	private static WorkflowDataSet.WorkflowStatusRow GetStatusRowForInstance(WorkflowDataSet.WorkflowInstanceRow instanceRow)
	{
		WorkflowDataSet workflowDataSet = (WorkflowDataSet)instanceRow.Table.DataSet;
		if (instanceRow != null && !instanceRow.IsWORKFLOW_INSTANCE_UIDNull())
		{
			DataRow[] array = workflowDataSet.WorkflowStatus.Select($"WORKFLOW_INSTANCE_UID = '{instanceRow.WORKFLOW_INSTANCE_UID}' AND PROJ_UID = '{instanceRow.PROJ_UID}'");
			if (array.Length > 0)
			{
				if (array.Length > 1)
				{
					ULS.SendTraceTag(25236233u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "More than one 'current' stage found using the expected filter criteria of stage status values. Returning first match");
				}
				return array[0] as WorkflowDataSet.WorkflowStatusRow;
			}
			ULS.SendTraceTag(25236234u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "No current stage found using the expected filter criteria of stage status values.");
		}
		return null;
	}

	private PJClientCallableException ImproveExceptionMessage(PJClientCallableException ex)
	{
		PSErrorID pSErrorCode = (PSErrorID)ex.PSErrorCode;
		switch (pSErrorCode)
		{
		case PSErrorID.GeneralSecurityAccessDenied:
			return GetPJClientCallableExceptionWithCustomMessage(pSErrorCode, "WORKFLOW_CSOM_MISSING_MANAGE_WORKFLOW_PERMISSIONS");
		case PSErrorID.GeneralCategoryPermissionDenied:
			return GetPJClientCallableExceptionWithCustomMessage(pSErrorCode, "WORKFLOW_CSOM_MISSING_OPEN_AND_SAVE_PROJECT_PERMISSIONS", _workflowInstanceRow.PROJ_UID);
		case PSErrorID.CICOCheckedOutToOtherUser:
			return GetPJClientCallableExceptionWithCustomMessage(pSErrorCode, "WORKFLOW_CSOM_PROJECT_CHECKED_OUT_TO_ANOTHER_USER", _workflowInstanceRow.PROJ_UID);
		case PSErrorID.EnterpriseProjectTypeInvalidEnterpriseProjectTypeUid:
			return GetPJClientCallableExceptionWithCustomMessage(pSErrorCode, "WORKFLOW_CSOM_ENTERPRISE_PROJECT_TYPE_FOR_PROJECT_NOT_FOUND", _workflowInstanceRow.PROJ_UID);
		case PSErrorID.GeneralWSSContentDBNotWritable:
			return GetPJClientCallableExceptionWithCustomMessage(pSErrorCode, "WORKFLOW_CSOM_RESTART_FAILED_DUE_TO_READ_ONLY_MODE", _workflowInstanceRow.PROJ_UID);
		case PSErrorID.WorkflowMultipleStagesInProgress:
			return GetPJClientCallableExceptionWithCustomMessage(pSErrorCode, "WORKFLOW_CSOM_MULTIPLE_STAGES_IN_PROGRESS");
		case PSErrorID.WorkflowCannotStartWorkflow:
		case PSErrorID.WorkflowCannotCleanUpWorkflow:
			return GetPJClientCallableExceptionWithCustomMessage(pSErrorCode, "WORKFLOW_CSOM_RESTART_FAILED", _workflowInstanceRow.PROJ_UID);
		case PSErrorID.EnterpriseProjectTypeInvalidWorkflowAssociationUid:
			return GetPJClientCallableExceptionWithCustomMessage(pSErrorCode, "WORKFLOW_CSOM_ENTERPRISE_PROJECT_TYPE_INVALID_WORKFLOW_ASSOCIATION", _workflowInstanceRow.PROJ_UID);
		default:
			return ex;
		}
	}
}
