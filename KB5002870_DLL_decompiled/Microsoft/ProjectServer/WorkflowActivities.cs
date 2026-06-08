using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.InProc;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "7601F2AA-A0F0-43d5-B109-5E228ABC0809")]
public class WorkflowActivities : PJClientCallable
{
	internal const string UrlSegment = "WorkflowActivities";

	internal const string UrlPath = "ProjectServer/WorkflowActivities";

	internal static WorkflowActivities Instance => PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new WorkflowActivities()).Value;

	private WorkflowActivities()
	{
	}

	private static string GetElevatedScopeName(string caller)
	{
		return string.Format(CultureInfo.InvariantCulture, "WorkflowElevated: {0}", new object[1] { caller });
	}

	protected TResult CallElevatedPSI<TResult>(string caller, Func<PSI, TResult> psiBody, Func<InProc, TResult> inprocBody)
	{
		TResult result = default(TResult);
		CallElevatedPSI(caller, delegate(PSI psi)
		{
			result = psiBody(psi);
		}, delegate(InProc inproc)
		{
			result = inprocBody(inproc);
		});
		return result;
	}

	protected void CallElevatedPSI(string caller, Action<PSI> psiBody, Action<InProc> inprocBody)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		if (AppPermission.CurrentRequest != null && AppPermission.Check(AppPermissions.Scope.Workflow, AppPermissions.Right.Elevate))
		{
			SPMonitoredScope val = new SPMonitoredScope(GetElevatedScopeName(caller));
			try
			{
				using (SPSecurity.CreateAppPrincipalSuppressionScope())
				{
					using InProc obj = new InProc(base.Context.Site.Url, Thread.CurrentPrincipal.Identity);
					inprocBody(obj);
					return;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		CallPSITag(1667298u, caller, psiBody);
	}

	[ClientCallableMethod]
	public Guid CreateProjectFromListItem(Guid webId, Guid listId, int itemId, Guid eptId)
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, default(Guid));
		try
		{
			CreateProjectFromListItemResultInfo createProjectFromListItemResultInfo = CallPSITag(24663503u, (PSI psi) => psi.CSOMWebService.CreateProjectFromListItem(webId, listId, itemId, eptId));
			ICollection<string> errors = createProjectFromListItemResultInfo.Errors;
			if (errors.Count > 0)
			{
				throw new PJClientCallableException(PSErrorID.WorkflowFailedToCreateProjectFromIdea);
			}
			return createProjectFromListItemResultInfo.projUid;
		}
		catch (PJClientCallableException ex)
		{
			switch (ex.PSErrorCode)
			{
			case 20010:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.GeneralSecurityAccessDenied, "WORKFLOW_CSOM_MISSING_NEW_PROJECT_PERMISSION");
			case 35120:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowActivityInvalidArgument, "WORKFLOW_CSOM_IDEA_NOT_FOUND_ON_CREATE", webId, listId, itemId);
			case 35125:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowFailedToCreateProjectFromIdea, "WORKFLOW_CSOM_FAILED_TO_CREATE_PROJECT_FROM_LIST_ITEM");
			default:
				ULS.SendTraceTag(24663504u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "CreateProjectFromListItem: The following PSErrorCode does not have a custom error message: {0} - {1}", ex.PSErrorCode, ex.PSErrorName);
				throw;
			}
		}
	}

	[ClientCallableMethod]
	public void UpdateIdeaListItemStatus(Guid projectId, string status)
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, projectId);
		try
		{
			CallPSITag(24663505u, delegate(PSI psi)
			{
				psi.CSOMWebService.UpdateIdeaListItemStatus(projectId, status);
			});
		}
		catch (PJClientCallableException ex)
		{
			switch (ex.PSErrorCode)
			{
			case 20022:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.GeneralCategoryPermissionDenied, "WORKFLOW_CSOM_MISSING_OPEN_PROJECT_PERMISSION", projectId);
			case 35120:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowActivityInvalidArgument, "WORKFLOW_CSOM_IDEA_NOT_FOUND_ON_UPDATE", projectId);
			default:
				ULS.SendTraceTag(24663506u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "UpdateIdeaListItemStatus: The following PSErrorCode does not have a custom error message: {0} - {1}", ex.PSErrorCode, ex.PSErrorName);
				throw;
			}
		}
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read)]
	public double ReadCurrencyProperty(Guid projectId, string propertyId)
	{
		return (double)ReadProjectProperty(projectId, propertyId, (SPFieldType)10);
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read)]
	public DateTime ReadDateTimeProperty(Guid projectId, string propertyId)
	{
		return (DateTime)ReadProjectProperty(projectId, propertyId, (SPFieldType)4);
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read)]
	public int ReadIntegerProperty(Guid projectId, string propertyId)
	{
		return (int)ReadProjectProperty(projectId, propertyId, (SPFieldType)1);
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read)]
	public bool ReadBooleanProperty(Guid projectId, string propertyId)
	{
		return (bool)ReadProjectProperty(projectId, propertyId, (SPFieldType)8);
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read)]
	public double ReadNumberProperty(Guid projectId, string propertyId)
	{
		return (double)ReadProjectProperty(projectId, propertyId, (SPFieldType)9);
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read)]
	public string ReadTextProperty(Guid projectId, string propertyId)
	{
		return (string)ReadProjectProperty(projectId, propertyId, (SPFieldType)2);
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read)]
	public Guid ReadGuidProperty(Guid projectId, string propertyId)
	{
		return (Guid)ReadProjectProperty(projectId, propertyId, (SPFieldType)14);
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read)]
	public string ReadProjectProperty(Guid projectId, string propertyId)
	{
		object obj = ReadProjectProperty(projectId, propertyId, (SPFieldType)0);
		return obj.ToString();
	}

	private object ReadProjectProperty(Guid projectId, string propertyId, SPFieldType type)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Invalid comparison between Unknown and I4
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Invalid comparison between Unknown and I4
		ProjectCollection.CheckBasicProjectAppPermission(write: false, projectId);
		string text = string.Empty;
		try
		{
			WorkflowDesignerField field = GetDesignerField(propertyId, type);
			text = field.PropertyName;
			object obj = CallPSITag(24663507u, (PSI psi) => psi.CSOMWebService.ReadProjectProperty(projectId, field.PropertyName, field.MdPropUid));
			if (obj == null && (int)type != 2)
			{
				throw new PJClientCallableException(PSErrorID.WorkflowCustomFieldOrPropertyValueIsNull);
			}
			if ((int)type == 2 && obj is Guid guid)
			{
				return guid.ToString("D", CultureInfo.InvariantCulture);
			}
			return field.ConvertValueToWorkflowType(obj);
		}
		catch (PJClientCallableException ex)
		{
			switch (ex.PSErrorCode)
			{
			case 20022:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.GeneralCategoryPermissionDenied, "WORKFLOW_CSOM_MISSING_OPEN_PROJECT_PERMISSION", projectId);
			case 35120:
				if (!string.IsNullOrEmpty(text))
				{
					throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowActivityInvalidArgument, "WORKFLOW_CSOM_PROPERTY_NOT_FOUND", text);
				}
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowActivityInvalidArgument, "WORKFLOW_CSOM_CUSTOM_FIELD_NOT_FOUND", propertyId);
			case 1000:
			case 1009:
			case 1028:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.ProjectNotFound, "WORKFLOW_CSOM_PROJECT_NOT_FOUND", projectId);
			case 1030:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.ProjectHasWriteLock, "WORKFLOW_CSOM_CANNOT_OPEN_PROJECT_HAS_WRITE_LOCK", projectId);
			case 35124:
				if (!string.IsNullOrEmpty(text))
				{
					throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowCustomFieldOrPropertyValueIsNull, "WORKFLOW_CSOM_PROPERTY_HAS_NO_VALUE", text, projectId);
				}
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowCustomFieldOrPropertyValueIsNull, "WORKFLOW_CSOM_CUSTOM_FIELD_HAS_NO_VALUE", propertyId, projectId);
			default:
				ULS.SendTraceTag(24663508u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "ReadProjectProperty: The following PSErrorCode does not have a custom error message: {0} - {1}", ex.PSErrorCode, ex.PSErrorName);
				throw;
			}
		}
	}

	[ClientCallableMethod]
	public void UpdateCurrencyProperty(Guid projectId, string propertyId, double value)
	{
		UpdateProjectProperty(projectId, propertyId, (SPFieldType)10, value);
	}

	[ClientCallableMethod]
	public void UpdateDateTimeProperty(Guid projectId, string propertyId, DateTime value)
	{
		UpdateProjectProperty(projectId, propertyId, (SPFieldType)4, value);
	}

	[ClientCallableMethod]
	public void UpdateIntegerProperty(Guid projectId, string propertyId, int value)
	{
		UpdateProjectProperty(projectId, propertyId, (SPFieldType)1, value);
	}

	[ClientCallableMethod]
	public void UpdateBooleanProperty(Guid projectId, string propertyId, bool value)
	{
		UpdateProjectProperty(projectId, propertyId, (SPFieldType)8, value);
	}

	[ClientCallableMethod]
	public void UpdateNumberProperty(Guid projectId, string propertyId, double value)
	{
		UpdateProjectProperty(projectId, propertyId, (SPFieldType)9, value);
	}

	[ClientCallableMethod]
	public void UpdateTextProperty(Guid projectId, string propertyId, string value)
	{
		UpdateProjectProperty(projectId, propertyId, (SPFieldType)2, value);
	}

	[ClientCallableMethod]
	public void UpdateGuidProperty(Guid projectId, string propertyId, Guid value)
	{
		UpdateProjectProperty(projectId, propertyId, (SPFieldType)14, value);
	}

	private void UpdateProjectProperty(Guid projectId, string propertyId, SPFieldType type, object value)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		ProjectCollection.CheckBasicProjectAppPermission(write: true, projectId);
		string text = string.Empty;
		try
		{
			WorkflowDesignerField field = GetDesignerField(propertyId, type);
			text = field.PropertyName;
			CallPSITag(24663509u, delegate(PSI psi)
			{
				psi.CSOMWebService.UpdateProjectProperty(projectId, field.PropertyName, field.MdPropUid, field.ConvertWorkflowTypeToValue(value), PSUtility.NewSequentialUid());
			});
		}
		catch (PJClientCallableException ex)
		{
			switch (ex.PSErrorCode)
			{
			case 20022:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.GeneralCategoryPermissionDenied, "WORKFLOW_CSOM_MISSING_OPEN_AND_SAVE_PROJECT_PERMISSIONS", projectId);
			case 20010:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.GeneralSecurityAccessDenied, "WORKFLOW_CSOM_MISSING_CHECKIN_PROJECT_PERMISSION", projectId);
			case 35120:
				if (!string.IsNullOrEmpty(text))
				{
					throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowActivityInvalidArgument, "WORKFLOW_CSOM_PROPERTY_NOT_FOUND", text);
				}
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowActivityInvalidArgument, "WORKFLOW_CSOM_CUSTOM_FIELD_NOT_FOUND", propertyId);
			case 1000:
			case 1028:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.ProjectNotFound, "WORKFLOW_CSOM_PROJECT_NOT_FOUND", projectId);
			case 10100:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.CICOCheckedOutToOtherUser, "WORKFLOW_CSOM_PROJECT_CHECKED_OUT_TO_ANOTHER_USER", projectId);
			case 10102:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.CICONotCheckedOut, "WORKFLOW_CSOM_PROJECT_NOT_CHECKED_OUT", projectId);
			case 10103:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.CICOCheckedOutInOtherSession, "WORKFLOW_CSOM_PROJECT_CHECKED_OUT_IN_ANOTHER_SESSION", projectId);
			case 9133:
			case 9135:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.ProjectUpdateDatabaseException, "WORKFLOW_CSOM_PROJECT_UPDATE_FAILED", projectId);
			case 23009:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.ProjectCheckinFailed, "WORKFLOW_CSOM_ENQUEUE_CHECK_IN_JOB_FAILED", projectId);
			case 23008:
				if (!string.IsNullOrEmpty(text))
				{
					throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.ProjectCheckinFailure, "WORKFLOW_CSOM_PROJECT_CHECK_IN_FAILED_AFTER_UPDATE_PROPERTY", projectId, text);
				}
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.ProjectCheckinFailure, "WORKFLOW_CSOM_PROJECT_CHECK_IN_FAILED_AFTER_UPDATE_FIELD", projectId, propertyId);
			default:
				ULS.SendTraceTag(24663510u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "UpdateProjectProperty: The following PSErrorCode does not have a custom error message: {0} - {1}", ex.PSErrorCode, ex.PSErrorName);
				throw;
			}
		}
	}

	private static WorkflowDesignerField GetDesignerField(string propertyId, SPFieldType type)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		WorkflowDesignerField byId = WorkflowDesigner.Instance.Fields.GetById(propertyId);
		if (byId == null || ((int)type != 0 && type != byId.SPFieldType && ((int)type != 14 || !byId.IsLookupField) && ((int)type != 2 || (int)byId.SPFieldType != 14)))
		{
			throw new PJClientCallableException(PSErrorID.WorkflowActivityInvalidArgument);
		}
		return byId;
	}

	[ClientCallableMethod]
	public void UpdateProjectStageStatus(Guid projectId, Guid stageId, string statusInformation, UpdateProjectStageStatusFieldValue stageStatusValue, bool append)
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, projectId);
		try
		{
			CallPSITag(24663511u, delegate(PSI psi)
			{
				psi.CSOMWebService.UpdateProjectStageStatus(projectId, stageId, statusInformation, (int)stageStatusValue, append);
			});
		}
		catch (PJClientCallableException ex)
		{
			switch (ex.PSErrorCode)
			{
			case 20022:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.GeneralCategoryPermissionDenied, "WORKFLOW_CSOM_MISSING_OPEN_AND_SAVE_PROJECT_PERMISSIONS", projectId);
			case 35112:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowInvalidStageStatusValue, "WORKFLOW_CSOM_STAGE_STATUS_INVALID", stageStatusValue);
			case 35102:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowOnlyProjectsHaveWorkflow, "WORKFLOW_CSOM_PROJECT_CANNOT_HAVE_WORKFLOW", projectId);
			case 10000:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.GeneralItemDoesNotExist, "WORKFLOW_CSOM_STAGE_NOT_FOUND", stageId);
			case 35105:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowNoWorkflowForProject, "WORKFLOW_CSOM_PROJECT_DOES_NOT_HAVE_WORKFLOW", projectId);
			case 35119:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowMultipleStagesInProgress, "WORKFLOW_CSOM_MULTIPLE_STAGES_IN_PROGRESS");
			case 35122:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowNoStageInProgress, "WORKFLOW_CSOM_NEED_ONE_STAGE_IN_PROGRESS");
			case 35104:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowInvalidStageForProject, "WORKFLOW_CSOM_STAGE_NOT_IN_CURRENT_WORKFLOW", stageId, projectId);
			case 35118:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowInvalidCurrentStage, "WORKFLOW_CSOM_CANNOT_UPDATE_STATUS_ON_STAGE_THAT_IS_NOT_IN_PROGRESS", stageId, projectId);
			case 35101:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowStatusCannotUpdateStatus, "WORKFLOW_CSOM_CANNOT_UPDATE_STATUS_FOR_STAGE", stageId, projectId);
			default:
				ULS.SendTraceTag(24663512u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "UpdateProjectStageStatus: The following PSErrorCode does not have a custom error message: {0} - {1}", ex.PSErrorCode, ex.PSErrorName);
				throw;
			}
		}
	}

	[ClientCallableMethod]
	public void EnterProjectStage(Guid projectId, Guid stageId)
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, projectId);
		try
		{
			CallElevatedPSI(PJClientCallable<UpdateTracker>.CurrentMethod, delegate(PSI psi)
			{
				psi.CSOMWebService.EnterProjectStage(projectId, stageId);
			}, delegate(InProc inproc)
			{
				inproc.PWA.EnterProjectStage(projectId, stageId);
			});
		}
		catch (PJClientCallableException ex)
		{
			switch (ex.PSErrorCode)
			{
			case 20022:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.GeneralCategoryPermissionDenied, "WORKFLOW_CSOM_MISSING_OPEN_AND_SAVE_PROJECT_PERMISSIONS", projectId);
			case 35102:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowOnlyProjectsHaveWorkflow, "WORKFLOW_CSOM_PROJECT_CANNOT_HAVE_WORKFLOW", projectId);
			case 35105:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowNoWorkflowForProject, "WORKFLOW_CSOM_PROJECT_DOES_NOT_HAVE_WORKFLOW", projectId);
			case 10000:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.GeneralItemDoesNotExist, "WORKFLOW_CSOM_STAGE_NOT_FOUND", stageId);
			case 35119:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowMultipleStagesInProgress, "WORKFLOW_CSOM_MULTIPLE_STAGES_IN_PROGRESS");
			case 35122:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowNoStageInProgress, "WORKFLOW_CSOM_NEED_ONE_STAGE_IN_PROGRESS");
			case 35120:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowActivityInvalidArgument, "WORKFLOW_CSOM_STAGE_EXISTS_MULTIPLE_TIMES_IN_WORKFLOW_STATUS_LIST", stageId, projectId);
			case 35101:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowStatusCannotUpdateStatus, "WORKFLOW_CSOM_CANNOT_UPDATE_STATUS_FOR_STAGE", stageId, projectId);
			default:
				ULS.SendTraceTag(24663513u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "EnterProjectStage: The following PSErrorCode does not have a custom error message: {0} - {1}", ex.PSErrorCode, ex.PSErrorName);
				throw;
			}
		}
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read)]
	public ReadyToLeaveProjectStageValue ReadyToLeaveProjectStage(Guid projectId)
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: false, projectId);
		try
		{
			return CallElevatedPSI(PJClientCallable<UpdateTracker>.CurrentMethod, (PSI psi) => (ReadyToLeaveProjectStageValue)psi.CSOMWebService.ReadyToLeaveProjectStage(projectId), (InProc inproc) => (ReadyToLeaveProjectStageValue)inproc.PWA.ReadyToLeaveProjectStage(projectId));
		}
		catch (PJClientCallableException ex)
		{
			int pSErrorCode = ex.PSErrorCode;
			if (pSErrorCode == 20022)
			{
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.GeneralCategoryPermissionDenied, "WORKFLOW_CSOM_MISSING_OPEN_PROJECT_PERMISSION", projectId);
			}
			ULS.SendTraceTag(24663514u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "ReadyToLeaveProjectStage: The following PSErrorCode does not have a custom error message: {0} - {1}", ex.PSErrorCode, ex.PSErrorName);
			throw;
		}
	}

	[ClientCallableMethod]
	public void LeaveProjectStage(Guid projectId)
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, projectId);
		try
		{
			CallElevatedPSI(PJClientCallable<UpdateTracker>.CurrentMethod, delegate(PSI psi)
			{
				psi.CSOMWebService.LeaveProjectStage(projectId, bUseWorkflowCompleted: true);
			}, delegate(InProc inproc)
			{
				inproc.PWA.LeaveProjectStage(projectId, bUseWorkflowCompleted: true);
			});
		}
		catch (PJClientCallableException ex)
		{
			switch (ex.PSErrorCode)
			{
			case 20022:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.GeneralCategoryPermissionDenied, "WORKFLOW_CSOM_MISSING_OPEN_PROJECT_PERMISSION", projectId);
			case 35102:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowOnlyProjectsHaveWorkflow, "WORKFLOW_CSOM_PROJECT_CANNOT_HAVE_WORKFLOW", projectId);
			case 35105:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowNoWorkflowForProject, "WORKFLOW_CSOM_PROJECT_DOES_NOT_HAVE_WORKFLOW", projectId);
			case 35119:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowMultipleStagesInProgress, "WORKFLOW_CSOM_MULTIPLE_STAGES_IN_PROGRESS");
			case 35101:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.WorkflowStatusCannotUpdateStatus, "WORKFLOW_CSOM_CANNOT_UPDATE_STATUS", projectId);
			default:
				ULS.SendTraceTag(24663515u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "LeaveProjectStage: The following PSErrorCode does not have a custom error message: {0} - {1}", ex.PSErrorCode, ex.PSErrorName);
				throw;
			}
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The draft project should already be checked out when Publish is called.", ErrorType = typeof(PJClientCallableException), ErrorCode = 10102)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableExceptionConstraint(FixedId = "c", Condition = "The input argument jobId should not be empty Guid.", ErrorType = typeof(PJClientCallableException), ErrorCode = 6)]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	public void PublishWithJobId(Guid projectId, Guid jobId)
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, base.ClientId);
		if (jobId == Guid.Empty)
		{
			throw new PJClientCallableException(PSErrorID.GeneralRequestInvalidParameter);
		}
		try
		{
			CallElevatedPSI(PJClientCallable<UpdateTracker>.CurrentMethod, (PSI psi) => psi.CSOMWebService.ProjectQueuePublish(jobId, projectId, fullPublish: true, string.Empty), (InProc inproc) => inproc.PWA.ProjectQueuePublish(jobId, projectId, fullPublish: true, string.Empty));
		}
		catch (PJClientCallableException ex)
		{
			switch (ex.PSErrorCode)
			{
			case 26034:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.GeneralDalDatabaseIsReadOnly, "WORKFLOW_CSOM_PROJECT_PUBLISH_FAILED_DUE_TO_READ_ONLY_MODE", projectId);
			case 20010:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.GeneralSecurityAccessDenied, "WORKFLOW_CSOM_MISSING_PUBLISH_PROJECT_PERMISSION", projectId);
			case 6:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.GeneralRequestInvalidParameter, "WORKFLOW_CSOM_INVALID_JOB_ID", jobId);
			case 23007:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.ProjectPublishEnqueueFailure, "WORKFLOW_CSOM_ENQUEUE_PUBLISH_JOB_FAILED", projectId);
			case 23002:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.ProjectPublishFailed, "WORKFLOW_CSOM_PUBLISH_PROJECT_FAILED", projectId);
			case 1009:
			case 1028:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.ProjectDoesNotExist, "WORKFLOW_CSOM_PROJECT_NOT_FOUND", projectId);
			default:
				ULS.SendTraceTag(24663516u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "PublishWithJobId: The following PSErrorCode does not have a custom error message: {0} - {1}", ex.PSErrorCode, ex.PSErrorName);
				throw;
			}
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The input argument jobId should not be empty Guid.", ErrorType = typeof(PJClientCallableException), ErrorCode = 6)]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	public void CheckInWithJobId(Guid projId, Guid jobId, bool force)
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, projId);
		if (jobId == Guid.Empty)
		{
			throw new PJClientCallableException(PSErrorID.GeneralRequestInvalidParameter);
		}
		try
		{
			CallElevatedPSI(PJClientCallable<UpdateTracker>.CurrentMethod, delegate(PSI psi)
			{
				psi.CSOMWebService.ProjectQueueCheckInProject(jobId, projId, force, PSUtility.NewSequentialUid(), string.Empty);
			}, delegate(InProc inproc)
			{
				inproc.PWA.ProjectQueueCheckInProject(jobId, projId, force, PSUtility.NewSequentialUid(), string.Empty);
			});
		}
		catch (PJClientCallableException ex)
		{
			switch (ex.PSErrorCode)
			{
			case 20010:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.GeneralSecurityAccessDenied, "WORKFLOW_CSOM_MISSING_CHECKIN_PROJECT_PERMISSION", projId);
			case 6:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.GeneralRequestInvalidParameter, "WORKFLOW_CSOM_INVALID_JOB_ID", jobId);
			case 1009:
			case 1028:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.ProjectDoesNotExist, "WORKFLOW_CSOM_PROJECT_NOT_FOUND", projId);
			case 10100:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.CICOCheckedOutToOtherUser, "WORKFLOW_CSOM_PROJECT_CHECKED_OUT_TO_ANOTHER_USER", projId);
			case 10102:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.CICONotCheckedOut, "WORKFLOW_CSOM_PROJECT_NOT_CHECKED_OUT", projId);
			case 10103:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.CICOCheckedOutInOtherSession, "WORKFLOW_CSOM_PROJECT_CHECKED_OUT_IN_ANOTHER_SESSION", projId);
			case 23009:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.ProjectCheckinFailed, "WORKFLOW_CSOM_ENQUEUE_CHECK_IN_JOB_FAILED", projId);
			case 23008:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.ProjectCheckinFailure, "WORKFLOW_CSOM_PROJECT_CHECK_IN_FAILED", projId);
			default:
				ULS.SendTraceTag(24663517u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "CheckInWithJobId: The following PSErrorCode does not have a custom error message: {0} - {1}", ex.PSErrorCode, ex.PSErrorName);
				throw;
			}
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify the project.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The input argument jobId should not be empty Guid.", ErrorType = typeof(PJClientCallableException), ErrorCode = 6)]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	public void PublishSummaryWithJobId(Guid projId, Guid jobId)
	{
		ProjectCollection.CheckBasicProjectAppPermission(write: true, projId);
		if (jobId == Guid.Empty)
		{
			throw new PJClientCallableException(PSErrorID.GeneralRequestInvalidParameter);
		}
		try
		{
			CallElevatedPSI(PJClientCallable<UpdateTracker>.CurrentMethod, (PSI psi) => psi.CSOMWebService.ProjectQueuePublishSummary(jobId, projId), (InProc inproc) => inproc.PWA.ProjectQueuePublishSummary(jobId, projId));
		}
		catch (PJClientCallableException ex)
		{
			switch (ex.PSErrorCode)
			{
			case 26034:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.GeneralDalDatabaseIsReadOnly, "WORKFLOW_CSOM_PROJECT_PUBLISH_FAILED_DUE_TO_READ_ONLY_MODE", projId);
			case 20010:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.GeneralSecurityAccessDenied, "WORKFLOW_CSOM_MISSING_EDIT_PROJECT_PROPERTIES_OR_SAVE_OR_PUBLISH_PROJECT_PERMISSIONS", projId);
			case 6:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.GeneralRequestInvalidParameter, "WORKFLOW_CSOM_INVALID_JOB_ID", jobId);
			case 23011:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.ProjectPublishSummaryEnqueueFailure, "WORKFLOW_CSOM_ENQUEUE_PUBLISH_SUMMARY_JOB_FAILED", projId);
			case 23012:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.ProjectPublishSummaryFailed, "WORKFLOW_CSOM_PUBLISH_SUMMARY_FAILED", projId);
			case 1009:
			case 1028:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.ProjectDoesNotExist, "WORKFLOW_CSOM_PROJECT_NOT_FOUND", projId);
			case 10100:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.CICOCheckedOutToOtherUser, "WORKFLOW_CSOM_PROJECT_CHECKED_OUT_TO_ANOTHER_USER", projId);
			case 10102:
				throw GetPJClientCallableExceptionWithCustomMessage(PSErrorID.CICONotCheckedOut, "WORKFLOW_CSOM_PROJECT_NOT_CHECKED_OUT", projId);
			default:
				ULS.SendTraceTag(24663518u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "PublishSummaryWithJobId: The following PSErrorCode does not have a custom error message: {0} - {1}", ex.PSErrorCode, ex.PSErrorName);
				throw;
			}
		}
	}
}
