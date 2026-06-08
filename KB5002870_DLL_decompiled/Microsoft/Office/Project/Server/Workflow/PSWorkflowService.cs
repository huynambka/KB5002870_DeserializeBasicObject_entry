using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Services.Protocols;
using System.Workflow.Activities;
using System.Workflow.Runtime;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.Project.Server.Workflow;

[CLSCompliant(false)]
public class PSWorkflowService : PSWorkflowServiceBase, IPSWorkflowService, IPSWorkflowServiceEvents
{
	public event EventHandler<PSWProjectEventArgs> OnProjectCheckIn;

	public event EventHandler<ExternalDataEventArgs> OnProjectSubmit;

	public event EventHandler<PSWProjectEventArgs> OnProjectCommit;

	public void CleanupAfterWF(ProjectWorkflowContext workflowContext, bool error)
	{
		if (workflowContext == null)
		{
			throw new ArgumentNullException("workflowContext");
		}
		ULS.SendTraceTag(880243061u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Entering CleanupAfterWF for workflow: SiteId = {0} InstanceId = {1}", ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.SiteId, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.InstanceId);
		ExecuteWorkflowAction(workflowContext, delegate(PSI psi)
		{
			WorkflowDataSet workflowDataSet = psi.WorkflowWebService.ReadWorkflowStatus(workflowContext.ProjectUid, readAllStagesAndPhases: false);
			if (workflowDataSet.WorkflowStatus.Count != 0)
			{
				DataView defaultView = workflowDataSet.WorkflowStatus.DefaultView;
				defaultView.RowFilter = Microsoft.Office.Project.Server.Library.Workflow.InStageRowFilterString;
				if (defaultView.Count != 0)
				{
					WorkflowDataSet.WorkflowStatusRow workflowStatusRow = defaultView[0].Row as WorkflowDataSet.WorkflowStatusRow;
					if (error)
					{
						workflowStatusRow.STAGE_STATUS = 5;
						workflowStatusRow.STAGE_INFO = WorkflowHelper.GetString(workflowContext.LanguageCulture, "STATUS_WORKFLOW_COMPLETED_WITH_ERROR");
					}
					else
					{
						workflowStatusRow.STAGE_STATUS = 6;
					}
					workflowStatusRow.STAGE_COMPLETION_DATE = DateTime.UtcNow;
					psi.PWAWebService.WorkflowUpdateWorkflowStatus(workflowDataSet);
				}
			}
		});
		ULS.SendTraceTag(880243248u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Leaving CleanupAfterWF for workflow: SiteId = {0} InstanceId = {1}", ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.SiteId, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.InstanceId);
	}

	public void SetInitialStages(ProjectWorkflowContext workflowContext, DataSet stageInfo)
	{
		if (workflowContext == null)
		{
			throw new ArgumentNullException("workflowContext");
		}
		ULS.SendTraceTag(880243249u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Entering SetInitialStages for workflow: projectUid = {0}, SiteId = {1} InstanceId = {2}", workflowContext.ProjectUid, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.SiteId, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.InstanceId);
		ExecuteWorkflowAction(workflowContext, delegate(PSI psi)
		{
			psi.PWAWebService.WorkflowUpdateWorkflowStatus((WorkflowDataSet)stageInfo);
		});
		ULS.SendTraceTag(880243251u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Leaving SetInitialStages for workflow: projectUid = {0}, SiteId = {1} InstanceId = {2}", workflowContext.ProjectUid, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.SiteId, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.InstanceId);
	}

	private void HandleWorkflowActivityInvalidArgument(Action a)
	{
		try
		{
			a();
		}
		catch (SoapException e)
		{
			PSErrorInfo[] allErrors = new PSClientError(e).GetAllErrors();
			if (allErrors[0].ErrId != PSErrorID.WorkflowActivityInvalidArgument)
			{
				throw;
			}
		}
	}

	public void SetProjectProperty(ProjectWorkflowContext workflowContext, string propertyName, Guid mdPropUid, string textPropertyValue, decimal numericPropertyValue, DateTime dateTimePropertyValue, string durationPropertyValue, bool flagPropertyValue, Guid codePropertyValue, bool deleteValue, Guid jobUid)
	{
		if (workflowContext == null)
		{
			throw new ArgumentNullException("workflowContext");
		}
		ULS.SendTraceTag(880243252u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Entering SetProjectProperty for workflow: projectUid = {0}, SiteId = {1} InstanceId = {2}", workflowContext.ProjectUid, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.SiteId, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.InstanceId);
		if (!string.IsNullOrEmpty(propertyName))
		{
			string text = propertyName.ToUpperInvariant();
			if (text == ProjectPropertyIntrinsicField.Name.ToUpperInvariant())
			{
				propertyName = ProjectPropertyIntrinsicField.Name;
			}
			else if (text == ProjectPropertyIntrinsicField.Owner.ToUpperInvariant())
			{
				propertyName = ProjectPropertyIntrinsicField.Owner;
			}
			else if (text == ProjectPropertyIntrinsicField.StartDate.ToUpperInvariant())
			{
				propertyName = ProjectPropertyIntrinsicField.StartDate;
			}
			else if (text == "START_DATE")
			{
				propertyName = ProjectPropertyIntrinsicField.StartDate;
			}
		}
		ProjectPropertyValues propertyValue = null;
		if (!deleteValue)
		{
			propertyValue = new ProjectPropertyValues
			{
				TextValue = textPropertyValue,
				NumericValue = numericPropertyValue,
				DateTimeValue = dateTimePropertyValue,
				DurationValue = ParseDuration(durationPropertyValue, workflowContext),
				FlagValue = flagPropertyValue,
				CodeValue = codePropertyValue
			};
		}
		ExecuteWorkflowAction(workflowContext, delegate(PSI psi)
		{
			HandleWorkflowActivityInvalidArgument(delegate
			{
				psi.PWAWebService.UpdateProjectProperty(workflowContext.ProjectUid, propertyName, mdPropUid, propertyValue, jobUid);
			});
			ULS.SendTraceTag(83204u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Leaving SetProjectProperty for workflow: projectUid = {0}, SiteId = {1} InstanceId = {2}", workflowContext.ProjectUid, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.SiteId, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.InstanceId);
		});
	}

	public void SetProjectStage(ProjectWorkflowContext workflowContext, Guid stageUid, bool leavingStage)
	{
		if (workflowContext == null)
		{
			throw new ArgumentNullException("workflowContext");
		}
		ULS.SendTraceTag(880243253u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Entering SetProjectStage for workflow: projectUid = {0}, StageUid = {1}, SiteId = {2}, InstanceId = {3}", workflowContext.ProjectUid, stageUid, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.SiteId, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.InstanceId);
		if (workflowContext.SkipToStage && workflowContext.StageUid == stageUid)
		{
			workflowContext.SkipToStage = false;
			workflowContext.StageUid = Guid.Empty;
		}
		ExecuteWorkflowAction(workflowContext, delegate(PSI psi)
		{
			if (leavingStage)
			{
				WorkflowDataSet workflowDataSet = psi.WorkflowWebService.ReadWorkflowStatus(workflowContext.ProjectUid, readAllStagesAndPhases: false);
				if (workflowDataSet.WorkflowStatus.Count != 0)
				{
					DataView defaultView = workflowDataSet.WorkflowStatus.DefaultView;
					defaultView.RowFilter = $"STAGE_STATUS IN ({1}) ";
					if (defaultView.Count != 0)
					{
						WorkflowDataSet.WorkflowStatusRow workflowStatusRow = workflowDataSet.WorkflowStatus.FindByWORKFLOW_INSTANCE_UIDPROJ_UIDSTAGE_UID(((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.InstanceId, workflowContext.ProjectUid, stageUid);
						if (workflowStatusRow != null)
						{
							WorkflowDataSet.WorkflowStatusRow workflowStatusRow2 = (WorkflowDataSet.WorkflowStatusRow)defaultView[0].Row;
							if (workflowStatusRow2.STAGE_UID == stageUid)
							{
								workflowStatusRow.STAGE_STATUS = 3;
								psi.PWAWebService.WorkflowUpdateWorkflowStatus(workflowDataSet);
							}
						}
					}
				}
			}
			else
			{
				psi.PWAWebService.EnterProjectStage(workflowContext.ProjectUid, stageUid);
			}
		});
		ULS.SendTraceTag(880358521u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Leaving SetProjectStage for workflow: projectUid = {0}, StageUid={1}, SiteId = {2}, InstanceId = {3}", workflowContext.ProjectUid, stageUid, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.SiteId, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.InstanceId);
	}

	public bool CheckRequiredFields(ProjectWorkflowContext workflowContext, Guid stageUid, bool alwaysWait)
	{
		if (workflowContext == null)
		{
			throw new ArgumentNullException("workflowContext");
		}
		ULS.SendTraceTag(880243307u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Entering CheckRequiredFields for workflow: projectUid = {0}, SiteId = {1}, InstanceId = {2}", workflowContext.ProjectUid, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.SiteId, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.InstanceId);
		bool result = false;
		ExecuteWorkflowAction(workflowContext, delegate(PSI psi)
		{
			string text = null;
			switch (psi.PWAWebService.ReadyToLeaveProjectStage(workflowContext.ProjectUid))
			{
			case 0:
				text = (alwaysWait ? WorkflowHelper.GetString(workflowContext.LanguageCulture, "SET_STATUS_COMPLETED_ALWAYS_WAIT") : WorkflowHelper.GetString(workflowContext.LanguageCulture, "SET_STATUS_COMPLETED"));
				result = true;
				break;
			case 1:
				text = WorkflowHelper.GetString(workflowContext.LanguageCulture, "SET_STATUS_WAITING_CUSTOM_FIELDS_AND_DRIVERS");
				break;
			case 2:
				text = WorkflowHelper.GetString(workflowContext.LanguageCulture, "SET_STATUS_WAITING_STRATEGIC_IMPACT");
				break;
			case 3:
				text = WorkflowHelper.GetString(workflowContext.LanguageCulture, "SET_STATUS_WAITING_CUSTOM_FIELDS");
				break;
			default:
				throw new NotImplementedException("Unexpected result returned from ReadyToLeaveProjectStage.");
			}
			psi.WorkflowWebService.SetWorkflowStageStatusInformation(workflowContext.ProjectUid, stageUid, text, -1, append: false);
		});
		ULS.SendTraceTag(880243308u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Leaving CheckRequiredFields for workflow: projectUid = {0}, SiteId = {1}, InstanceId = {2}", workflowContext.ProjectUid, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.SiteId, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.InstanceId);
		return result;
	}

	public CompareProjectPropertyResult CompareProjectProperty(ProjectWorkflowContext workflowContext, string propertyName, Guid mdPropUid, ProjectPropertyCompareOperator compareOperator, string textPropertyValue, decimal numericPropertyValue, DateTime dateTimePropertyValue, string durationPropertyValue, bool flagPropertyValue, Guid codePropertyValue)
	{
		if (workflowContext == null)
		{
			throw new ArgumentNullException("workflowContext");
		}
		ULS.SendTraceTag(880243309u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Entering CompareProjectProperty for workflow: projectUid = {0}, SiteId = {1}, InstanceId = {2}", workflowContext.ProjectUid, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.SiteId, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.InstanceId);
		ProjectPropertyValues propertyValue = new ProjectPropertyValues
		{
			TextValue = textPropertyValue,
			NumericValue = numericPropertyValue,
			DateTimeValue = dateTimePropertyValue,
			DurationValue = ParseDuration(durationPropertyValue, workflowContext),
			FlagValue = flagPropertyValue,
			CodeValue = codePropertyValue
		};
		CompareProjectPropertyResult result = new CompareProjectPropertyResult
		{
			ValueNotSet = true
		};
		int? comparison = null;
		ExecuteWorkflowAction(workflowContext, delegate(PSI psi)
		{
			HandleWorkflowActivityInvalidArgument(delegate
			{
				switch (compareOperator)
				{
				case ProjectPropertyCompareOperator.Equal:
				case ProjectPropertyCompareOperator.NotEqual:
				case ProjectPropertyCompareOperator.LessThan:
				case ProjectPropertyCompareOperator.LessOrEqualThan:
				case ProjectPropertyCompareOperator.GreaterThan:
				case ProjectPropertyCompareOperator.GreaterOrEqualThan:
				{
					ref int? reference2 = ref comparison;
					reference2 = psi.PWAWebService.CompareProjectProperty(workflowContext.ProjectUid, propertyName, mdPropUid, propertyValue);
					break;
				}
				case ProjectPropertyCompareOperator.Contains:
				case ProjectPropertyCompareOperator.DoesNotContain:
				{
					bool flag = psi.PWAWebService.ProjectPropertyContains(workflowContext.ProjectUid, propertyName, mdPropUid, propertyValue);
					ref int? reference = ref comparison;
					reference = ((!flag) ? 1 : 0);
					break;
				}
				}
			});
		});
		if (comparison.HasValue)
		{
			result.ValueNotSet = false;
			switch (compareOperator)
			{
			case ProjectPropertyCompareOperator.Equal:
			case ProjectPropertyCompareOperator.Contains:
				result.CompareResult = comparison.Value == 0;
				break;
			case ProjectPropertyCompareOperator.NotEqual:
			case ProjectPropertyCompareOperator.DoesNotContain:
				result.CompareResult = comparison.Value != 0;
				break;
			case ProjectPropertyCompareOperator.LessThan:
				result.CompareResult = comparison.Value < 0;
				break;
			case ProjectPropertyCompareOperator.LessOrEqualThan:
				result.CompareResult = comparison.Value <= 0;
				break;
			case ProjectPropertyCompareOperator.GreaterThan:
				result.CompareResult = comparison.Value > 0;
				break;
			case ProjectPropertyCompareOperator.GreaterOrEqualThan:
				result.CompareResult = comparison.Value >= 0;
				break;
			}
		}
		ULS.SendTraceTag(880243317u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Leaving CompareProjectProperty for workflow: projectUid = {0}, SiteId = {1}, InstanceId = {2}", workflowContext.ProjectUid, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.SiteId, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.InstanceId);
		return result;
	}

	private int ParseDuration(string value, ITextConvCultureProvider culture)
	{
		int result = 0;
		if (value != null)
		{
			TextConverter textConverter = new TextConverter(culture);
			textConverter.Duration.TryParse(value, out result);
		}
		return result;
	}

	public string[] ReadProjectProperty(ProjectWorkflowContext workflowContext, string propertyName, Guid mdPropUid)
	{
		if (workflowContext == null)
		{
			throw new ArgumentNullException("workflowContext");
		}
		ULS.SendTraceTag(943093611u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Entering ReadProjectProperty for workflow: projectUid = {0}, SiteId = {1} InstanceId = {2}", workflowContext.ProjectUid, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.SiteId, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.InstanceId);
		string[] result = null;
		ExecuteWorkflowAction(workflowContext, delegate(PSI psi)
		{
			object value = null;
			HandleWorkflowActivityInvalidArgument(delegate
			{
				value = psi.PWAWebService.ReadProjectProperty(workflowContext.ProjectUid, propertyName, mdPropUid);
			});
			if (value != null)
			{
				if (value is List<object>)
				{
					result = ((List<object>)value).Select((object obj) => obj?.ToString()).ToArray();
				}
				else
				{
					result = new string[1] { value.ToString() };
				}
			}
		});
		ULS.SendTraceTag(943093612u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Leaving ReadProjectProperty for workflow: projectUid = {0}, SiteId = {1} InstanceId = {2}", workflowContext.ProjectUid, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.SiteId, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.InstanceId);
		return result;
	}

	public string[] ReadProjectSecurityGroupMembers(ProjectWorkflowContext workflowContext, Guid securityGroupUid, bool filterByDepartment)
	{
		if (workflowContext == null)
		{
			throw new ArgumentNullException("workflowContext");
		}
		ULS.SendTraceTag(963868268u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Entering ReadProjectSecurityGroupMembers for workflow: projectUid = {0}, SiteId = {1} InstanceId = {2}, securityGroupdId = {3}, filterByDepartment = {4}", workflowContext.ProjectUid, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.SiteId, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.InstanceId, securityGroupUid, filterByDepartment);
		string[] result = null;
		ExecuteWorkflowAction(workflowContext, delegate(PSI psi)
		{
			result = psi.PWAWebService.ReadProjectSecurityGroupMembers(workflowContext.ProjectUid, securityGroupUid, filterByDepartment);
			ULS.SendTraceTag(963868269u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Leaving ReadProjectSecurityGroupMembers for workflow: projectUid = {0}, SiteId = {1} InstanceId = {2}, securityGroupdId = {3}, filterByDepartment = {4}", workflowContext.ProjectUid, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.SiteId, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.InstanceId, securityGroupUid, filterByDepartment);
		});
		return result;
	}

	public QueueConstants.JobState CheckQueueProcessed(ProjectWorkflowContext workflowContext, Guid jobUid)
	{
		if (workflowContext == null)
		{
			throw new ArgumentNullException("workflowContext");
		}
		ULS.SendTraceTag(880243507u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Entering CheckQueueProcessed for workflow: projectUid = {0}, SiteId = {1} InstanceId = {2}", workflowContext.ProjectUid, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.SiteId, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.InstanceId);
		QueueConstants.JobState state = QueueConstants.JobState.Unknown;
		ExecuteWorkflowAction(workflowContext, delegate(PSI psi)
		{
			state = psi.QueueSystemWebService.GetJobCompletionState(jobUid, out var _);
		});
		return state;
	}

	public void RegisterForEvent(ProjectWorkflowContext workflowContext, Guid instanceUid, string eventName, Guid correlationId, Guid subscriptionUid)
	{
		if (workflowContext == null)
		{
			throw new ArgumentNullException("workflowContext");
		}
		ExecuteWorkflowAction(workflowContext, delegate(PSI psi)
		{
			psi.PWAWebService.WorkflowRegisterForEvent(instanceUid, eventName, correlationId, subscriptionUid);
		});
	}

	public void UnregisterForEvent(ProjectWorkflowContext workflowContext, Guid subscriptionUid)
	{
		if (workflowContext == null)
		{
			throw new ArgumentNullException("workflowContext");
		}
		ExecuteWorkflowAction(workflowContext, delegate(PSI psi)
		{
			psi.PWAWebService.WorkflowUnregisterForEvent(subscriptionUid);
		});
	}

	public int GetEventSubscriptionCount(ProjectWorkflowContext workflowContext, Guid instanceUid, string eventName, Guid correlationId)
	{
		if (workflowContext == null)
		{
			throw new ArgumentNullException("workflowContext");
		}
		int returnValue = 0;
		ExecuteWorkflowAction(workflowContext, delegate(PSI psi)
		{
			returnValue = psi.PWAWebService.WorkflowGetEventSubscriptionCount(instanceUid, eventName, correlationId);
		});
		return returnValue;
	}

	public void UpdateStageStatusInformation(ProjectWorkflowContext workflowContext, Guid stageUid, string statusInformation, UpdateProjectStageStatusFieldValue stageStatusValue, bool append)
	{
		if (workflowContext == null)
		{
			throw new ArgumentNullException("workflowContext");
		}
		ULS.SendTraceTag(880358710u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Entering UpdateStageStatusInformation for workflow: projectUid = {0}, stageUid = {1}, SiteId = {2} InstanceId = {3}", workflowContext.ProjectUid, stageUid, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.SiteId, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.InstanceId);
		ExecuteWorkflowAction(workflowContext, delegate(PSI psi)
		{
			psi.PWAWebService.UpdateProjectStageStatus(workflowContext.ProjectUid, stageUid, statusInformation, (int)stageStatusValue, append);
		});
		ULS.SendTraceTag(880358769u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Leaving UpdateStageStatusInformation for workflow: projectUid = {0}, stageUid = {1}, SiteId = {2} InstanceId = {3}", workflowContext.ProjectUid, stageUid, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.SiteId, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.InstanceId);
	}

	public void UpdateCurrentStageStatusInformation(ProjectWorkflowContext workflowContext, string statusInformation, UpdateProjectStageStatusFieldValue stageStatusValue, bool append)
	{
		if (workflowContext == null)
		{
			throw new ArgumentNullException("workflowContext");
		}
		ULS.SendTraceTag(964125043u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Entering UpdateStageStatusValue for workflow: projectUid = {0}, SiteId = {1} InstanceId = {2}", workflowContext.ProjectUid, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.SiteId, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.InstanceId);
		ExecuteWorkflowAction(workflowContext, delegate(PSI psi)
		{
			int num = stageStatusValue switch
			{
				UpdateProjectStageStatusFieldValue.WaitingForInput => 1, 
				UpdateProjectStageStatusFieldValue.WaitingForApproval => 2, 
				UpdateProjectStageStatusFieldValue.WorkflowProcessing => 3, 
				_ => -1, 
			};
			if (num != -1)
			{
				WorkflowDataSet workflowDataSet = psi.WorkflowWebService.ReadWorkflowStatus(workflowContext.ProjectUid, readAllStagesAndPhases: false);
				if (workflowDataSet.WorkflowStatus.Count != 0)
				{
					DataView defaultView = workflowDataSet.WorkflowStatus.DefaultView;
					defaultView.RowFilter = Microsoft.Office.Project.Server.Library.Workflow.InStageOrWithErrorRowFilterString;
					if (defaultView.Count > 0)
					{
						WorkflowDataSet.WorkflowStatusRow workflowStatusRow = defaultView[0].Row as WorkflowDataSet.WorkflowStatusRow;
						psi.WorkflowWebService.SetWorkflowStageStatusInformation(workflowContext.ProjectUid, workflowStatusRow.STAGE_UID, statusInformation, num, append);
					}
				}
			}
		});
		ULS.SendTraceTag(964125044u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Leaving UpdateStageStatusInformation for workflow: projectUid = {0}, SiteId = {1} InstanceId = {2}", workflowContext.ProjectUid, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.SiteId, ((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.InstanceId);
	}

	public override void CallEventHandler(Type eventType, string eventName, object[] eventData, SPWorkflow workflow, string identity, IPendingWork workHandler, object workItem)
	{
		if (workflow == null)
		{
			throw new ArgumentNullException("workflow");
		}
		if (string.IsNullOrEmpty(eventName))
		{
			return;
		}
		ULS.SendTraceTag(880245110u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Entering CallEventHandler for workflow: InstanceId = {0}, eventName = {1}", workflow.InstanceId, eventName);
		if (eventData != null)
		{
			if (eventName.Equals("OnProjectCheckIn", StringComparison.OrdinalIgnoreCase) && this.OnProjectCheckIn != null && eventData.Length == 1)
			{
				PSWProjectEventArgs e = new PSWProjectEventArgs(workflow.InstanceId, workHandler, workItem, (Guid)eventData[0]);
				this.OnProjectCheckIn(null, e);
			}
			else if (eventName.Equals("OnProjectCommit", StringComparison.OrdinalIgnoreCase) && this.OnProjectCommit != null && eventData.Length == 1)
			{
				PSWProjectEventArgs e2 = new PSWProjectEventArgs(workflow.InstanceId, workHandler, workItem, (Guid)eventData[0]);
				this.OnProjectCommit(null, e2);
			}
		}
		else if (eventName.Equals("OnProjectSubmit", StringComparison.OrdinalIgnoreCase) && this.OnProjectSubmit != null)
		{
			ExternalDataEventArgs e3 = new ExternalDataEventArgs(workflow.InstanceId, workHandler, workItem);
			this.OnProjectSubmit(null, e3);
		}
	}

	public override void BeforeWorkflowRun(SPWorkflow workflow, IPendingWork pendingWork)
	{
		if (workflow != null)
		{
			ULS.SendTraceTag(880245304u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Entering BeforeWorkflowRun for workflow: InstanceId = {0}", workflow.InstanceId);
		}
	}

	public override void AfterWorkflowRun(Guid instanceId)
	{
		ULS.SendTraceTag(880245347u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Entering AfterWorkflowRun for workflow: InstanceId = {0}", instanceId);
	}

	public override void CreateSubscription(MessageEventSubscription sub)
	{
	}

	public override void DeleteSubscription(Guid subID)
	{
	}
}
