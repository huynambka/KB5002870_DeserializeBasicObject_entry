using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Workflow;
using Microsoft.SharePoint.WorkflowServices;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class WorkflowCleanupJob : IProjectInstanceLevelTimerJob, IProjectServerTimerJob
{
	internal sealed class CompletedInstancesMap
	{
		internal Guid workflowInstanceId;

		internal SPWorkflowState wfState;

		internal string errorMessage;

		internal int errorResponseCode;
	}

	[Flags]
	private enum HttpErrorCode
	{
		BadRequest = 0x190,
		Unauthorized = 0x191,
		Forbidden = 0x193,
		NotFound = 0x194,
		MethodNotAllowed = 0x195,
		Conflict = 0x199,
		InternalServerError = 0x1F4,
		ServiceUnavailable = 0x1F7
	}

	internal const string ErrorMessage = "ErrorMessage";

	internal const string ErrorResponseCode = "ErrorResponseCode";

	public const string RequestRetrying = "HttpRequestRetrying";

	private IPlatformContext _context;

	public bool IsReadOnlySafe => false;

	public string Description => PSResourceManager.Administration.GetString("timerjob_workflowcleanupjob_description");

	public string DisplayName => PSResourceManager.Administration.GetString("timerjob_workflowcleanupjob_title");

	public string Name => "WorkflowCleanupJob";

	public SPSchedule Schedule => ServiceApplicationLevelTimerJob.DefaultDailySchedule;

	public void Execute(IPlatformContext context)
	{
		_context = context;
		_context.Error.SendTraceTag(1946467u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Entering Project Server Workflow Cleanup timer job");
		try
		{
			CleanUpEPTs();
			CleanUpWorkflowInstances();
		}
		catch (Exception ex)
		{
			_context.Error.SendTraceTag(1946496u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Exception occurred in Project Server Workflow Cleanup timer job: {0}", ex);
			throw;
		}
		_context.Error.SendTraceTag(1946497u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Exiting Project Server Workflow Cleanup timer job");
	}

	internal void CleanUpEPTs()
	{
		Workflow workflow = new Workflow(_context);
		WorkflowDataSet workflowDataSet = workflow.ReadEnterpriseProjectTypeList();
		IEnumerable<Guid> workflowAssociationsUids = (from row in workflowDataSet.EnterpriseProjectType.OfType<WorkflowDataSet.EnterpriseProjectTypeRow>()
			where !row.IsWORKFLOW_ASSOCIATION_UIDNull()
			select row.WORKFLOW_ASSOCIATION_UID).Distinct();
		Dictionary<Guid, WFAInfo> workflowAssociationDetails = GetWorkflowAssociationDetails(workflowAssociationsUids);
		foreach (WorkflowDataSet.EnterpriseProjectTypeRow row in workflowDataSet.EnterpriseProjectType.Rows)
		{
			try
			{
				if (row.IsWORKFLOW_ASSOCIATION_UIDNull())
				{
					continue;
				}
				WFAInfo wFAInfo = workflowAssociationDetails[row.WORKFLOW_ASSOCIATION_UID];
				if (!wFAInfo.ValidAssociation)
				{
					_context.Error.SendTraceTag(378510u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Workflow association: {0} has been removed or disabled for active Enterprise Project Type: {1}.", row.WORKFLOW_ASSOCIATION_NAME, row.ENTERPRISE_PROJECT_TYPE_UID);
					row.SetWORKFLOW_ASSOCIATION_UIDNull();
					row.SetWORKFLOW_ASSOCIATION_NAMENull();
					WorkflowDataSet workflowDataSet2 = new WorkflowDataSet();
					workflowDataSet2.EnterpriseProjectType.ImportRow(row);
					foreach (WorkflowDataSet.EnterpriseProjectTypePDPsRow row2 in workflowDataSet.EnterpriseProjectTypePDPs.Rows)
					{
						if (row2.ENTERPRISE_PROJECT_TYPE_UID == row.ENTERPRISE_PROJECT_TYPE_UID)
						{
							workflowDataSet2.EnterpriseProjectTypePDPs.ImportRow(row2);
							if (row2.IS_CREATE_PDP)
							{
								WorkflowDataSet.EnterpriseProjectTypePDPsRow enterpriseProjectTypePDPsRow2 = workflowDataSet2.EnterpriseProjectTypePDPs.NewEnterpriseProjectTypePDPsRow();
								enterpriseProjectTypePDPsRow2.ItemArray = row2.ItemArray;
								enterpriseProjectTypePDPsRow2.IS_CREATE_PDP = false;
								workflowDataSet2.EnterpriseProjectTypePDPs.AddEnterpriseProjectTypePDPsRow(enterpriseProjectTypePDPsRow2);
							}
							workflow.UpdateEnterpriseProjectType(workflowDataSet2, useTransaction: true);
						}
					}
				}
				else if (string.Compare(row.WORKFLOW_ASSOCIATION_NAME, wFAInfo.Name, StringComparison.Ordinal) != 0)
				{
					row.WORKFLOW_ASSOCIATION_NAME = wFAInfo.Name;
					workflow.UpdateEnterpriseProjectType(workflowDataSet);
				}
			}
			catch (Exception ex)
			{
				_context.Error.SendTraceTag(34359299u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Exception occurred while cleaning up EPT {0}, Exception thrown : {1}", row.ENTERPRISE_PROJECT_TYPE_UID, ex);
			}
		}
	}

	private Dictionary<Guid, SPWorkflowState> GetCompletedWorkflowInstances(Dictionary<Guid, int> wfInstances)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		Dictionary<Guid, SPWorkflowState> completedInstancesMap = new Dictionary<Guid, SPWorkflowState>();
		SPWorkflowState terminatedState = (SPWorkflowState)140;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Expected O, but got Unknown
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Expected I4, but got Unknown
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			Workflow workflow = new Workflow(_context);
			if (workflow != null)
			{
				using (new Workflow.ServiceScope(workflow, null))
				{
					foreach (KeyValuePair<Guid, int> wfInstance in wfInstances)
					{
						SPWorkflowState val = (SPWorkflowState)0;
						if (wfInstance.Value == Workflow.WorkflowEngineVersionMTW)
						{
							WorkflowInstanceService spwfInstanceProvider;
							WorkflowInstance workflow4Instance = workflow.GetWorkflow4Instance(wfInstance.Key, out spwfInstanceProvider);
							if (workflow4Instance != null)
							{
								WorkflowStatus status = workflow4Instance.Status;
								switch (status - 2)
								{
								case 3:
									val = (SPWorkflowState)128;
									break;
								case 0:
								case 2:
									val = (SPWorkflowState)8;
									break;
								case 4:
									val = (SPWorkflowState)4;
									break;
								}
							}
							else
							{
								_context.Error.SendTraceTag(1888533u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "[WorkflowCleanupJob] WorkflowInstance {0} is not found by Sharepoint WorkflowService InstanceProvider.", wfInstance.Key);
							}
						}
						else
						{
							SPWorkflow val2 = new SPWorkflow(workflow.ServiceWeb, wfInstance.Key);
							try
							{
								if ((val2.InternalState & terminatedState) != 0)
								{
									val = val2.InternalState;
								}
							}
							catch (ArgumentException)
							{
								val = (SPWorkflowState)8;
							}
						}
						if ((int)val != 0)
						{
							completedInstancesMap.Add(wfInstance.Key, val);
						}
					}
					return;
				}
			}
			_context.Error.SendTraceTag(1888534u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "[WorkflowCleanupJob] GetCompletedWorkflowInstances could not create Workflow object.");
		});
		return completedInstancesMap;
	}

	private List<CompletedInstancesMap> GetCompletedWorkflowInstances2(Dictionary<Guid, int> wfInstances)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		List<CompletedInstancesMap> completedInstancesMap = new List<CompletedInstancesMap>();
		SPWorkflowState terminatedState = (SPWorkflowState)140;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Expected O, but got Unknown
			//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Expected I4, but got Unknown
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			Workflow workflow = new Workflow(_context);
			if (workflow != null)
			{
				using (new Workflow.ServiceScope(workflow, null))
				{
					foreach (KeyValuePair<Guid, int> wfInstance in wfInstances)
					{
						SPWorkflowState val = (SPWorkflowState)0;
						string text = string.Empty;
						int num = -1;
						if (wfInstance.Value == Workflow.WorkflowEngineVersionMTW)
						{
							WorkflowInstanceService spwfInstanceProvider;
							WorkflowInstance workflow4InstanceWithErrorInfo = workflow.GetWorkflow4InstanceWithErrorInfo(wfInstance.Key, out spwfInstanceProvider);
							if (workflow4InstanceWithErrorInfo != null)
							{
								if (workflow4InstanceWithErrorInfo.Properties.ContainsKey("ErrorMessage"))
								{
									text = workflow4InstanceWithErrorInfo.Properties["ErrorMessage"];
								}
								WorkflowStatus status = workflow4InstanceWithErrorInfo.Status;
								switch (status - 1)
								{
								case 4:
									val = (SPWorkflowState)128;
									break;
								case 1:
								case 3:
									val = (SPWorkflowState)8;
									break;
								case 5:
									val = (SPWorkflowState)4;
									break;
								case 0:
									val = ((!string.IsNullOrEmpty(text)) ? ((SPWorkflowState)64) : ((SPWorkflowState)2));
									break;
								}
								if (workflow4InstanceWithErrorInfo.Properties.ContainsKey("ErrorResponseCode"))
								{
									num = ConvertErrorResponseCodeStringToInt(workflow4InstanceWithErrorInfo.Properties["ErrorResponseCode"]);
								}
								if (num < 0)
								{
									num = GetErrorCodeFromFailureInfo(text);
									ULS.SendTraceTag(25256402u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "[WorkflowCleanupJob] Wf instance with id={0} has the following workflowState={1} and errorMessage={2} and errorResponseCode={3}.", workflow4InstanceWithErrorInfo.Id, val, text, num);
								}
							}
							else
							{
								_context.Error.SendTraceTag(24962564u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "[WorkflowCleanupJob] WorkflowInstance {0} is not found by Sharepoint WorkflowService InstanceProvider.", wfInstance.Key);
							}
						}
						else
						{
							SPWorkflow val2 = new SPWorkflow(workflow.ServiceWeb, wfInstance.Key);
							try
							{
								if ((val2.InternalState & terminatedState) != 0)
								{
									val = val2.InternalState;
								}
							}
							catch (ArgumentException)
							{
								val = (SPWorkflowState)8;
							}
						}
						if ((int)val != 0)
						{
							CompletedInstancesMap item = new CompletedInstancesMap
							{
								wfState = val,
								workflowInstanceId = wfInstance.Key,
								errorMessage = text,
								errorResponseCode = num
							};
							completedInstancesMap.Add(item);
						}
					}
					return;
				}
			}
			_context.Error.SendTraceTag(24962565u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "[WorkflowCleanupJob] GetCompletedWorkflowInstances could not create Workflow object.");
		});
		return completedInstancesMap;
	}

	internal void CleanUpWorkflowInstances()
	{
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Invalid comparison between Unknown and I4
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Invalid comparison between Unknown and I4
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Invalid comparison between Unknown and I4
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Invalid comparison between Unknown and I4
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Invalid comparison between Unknown and I4
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		WorkflowDataSet workflowDataSet = _context.Dal.Operational.Workflow.ReadActiveWorkflowInstances();
		Dictionary<Guid, int> wfInstances = workflowDataSet.WorkflowInstance.OfType<WorkflowDataSet.WorkflowInstanceRow>().ToDictionary((WorkflowDataSet.WorkflowInstanceRow row) => row.WORKFLOW_INSTANCE_UID, (WorkflowDataSet.WorkflowInstanceRow row) => row.GetValue<int>("WORKFLOW_ENGINE_VERSION"));
		Dictionary<Guid, Guid> dictionary = workflowDataSet.WorkflowInstance.OfType<WorkflowDataSet.WorkflowInstanceRow>().ToDictionary((WorkflowDataSet.WorkflowInstanceRow row) => row.WORKFLOW_INSTANCE_UID, (WorkflowDataSet.WorkflowInstanceRow row) => row.PROJ_UID);
		SPWorkflowState val = (SPWorkflowState)140;
		Workflow workflow = new Workflow(_context);
		if (Workflow.ShouldUseAdditionalWorkflowFields(_context))
		{
			List<CompletedInstancesMap> completedWorkflowInstances = GetCompletedWorkflowInstances2(wfInstances);
			{
				foreach (CompletedInstancesMap item in completedWorkflowInstances)
				{
					try
					{
						Guid workflowInstanceId = item.workflowInstanceId;
						SPWorkflowState wfState = item.wfState;
						Guid guid = dictionary[workflowInstanceId];
						WorkflowDataSet workflowDataSet2 = _context.Dal.Operational.Workflow.ReadWorkflowStatus(guid, readPhasesAndStages: false);
						if (workflowDataSet2.WorkflowStatus.Count == 0 || workflowDataSet2.WorkflowInstance.Count != 1)
						{
							continue;
						}
						DataView defaultView = workflowDataSet2.WorkflowStatus.DefaultView;
						defaultView.RowFilter = Microsoft.Office.Project.Server.Library.Workflow.InStageRowFilterString;
						if (defaultView.Count != 1)
						{
							continue;
						}
						WorkflowDataSet.WorkflowStatusRow workflowStatusRow = defaultView[0].Row as WorkflowDataSet.WorkflowStatusRow;
						if ((int)wfState == 4)
						{
							workflowStatusRow.STAGE_STATUS = 6;
							workflowStatusRow.STAGE_COMPLETION_DATE = DateTime.UtcNow;
						}
						else if ((int)wfState != 64 && (int)wfState != 2)
						{
							workflowStatusRow.STAGE_STATUS = 5;
							workflowStatusRow.STAGE_INFO = PSResourceManager.PSI.GetString("WORKFLOW_SHARED_STAGE_STATUS_COMPLETED_WITH_ERRORS_MESSAGE");
							workflowStatusRow.STAGE_COMPLETION_DATE = DateTime.UtcNow;
						}
						WorkflowDataSet.WorkflowInstanceRow workflowInstanceRow = workflowDataSet2.WorkflowInstance[0];
						if (!string.IsNullOrEmpty(item.errorMessage))
						{
							workflowInstanceRow.WORKFLOW_ERROR = item.errorMessage;
							if (item.errorResponseCode != -1)
							{
								workflowInstanceRow.WORKFLOW_ERROR_RESPONSE_CODE = item.errorResponseCode;
								ULS.SendTraceTag(25256403u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "[CleanUpWorkflowInstances] Updating WorkflowInstanceUid: {0} to error message={1} and error response code={2}", workflowInstanceRow.WORKFLOW_INSTANCE_UID, workflowInstanceRow.WORKFLOW_ERROR, workflowInstanceRow.WORKFLOW_ERROR_RESPONSE_CODE);
							}
							else
							{
								workflowInstanceRow.SetWORKFLOW_ERROR_RESPONSE_CODENull();
								ULS.SendTraceTag(25256404u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "[CleanUpWorkflowInstances] Updating WorkflowInstanceUid: {0} to error message={1} and setting error response code to null", workflowInstanceRow.WORKFLOW_INSTANCE_UID, workflowInstanceRow.WORKFLOW_ERROR);
							}
							_context.Dal.Operational.Workflow.UpdateWorkflowInstanceViaADONET(workflowDataSet2);
						}
						else if ((int)wfState == 2 && !workflowInstanceRow.IsWORKFLOW_ERRORNull() && !workflowInstanceRow.IsWORKFLOW_ERROR_RESPONSE_CODENull())
						{
							workflowInstanceRow.SetWORKFLOW_ERRORNull();
							workflowInstanceRow.WORKFLOW_ERROR_RESPONSE_CODE = 202;
							ULS.SendTraceTag(25256405u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "[CleanUpWorkflowInstances] Clearing out error message and error response code for resumed WorkflowInstanceUid: {0}", workflowInstanceRow.WORKFLOW_INSTANCE_UID);
							_context.Dal.Operational.Workflow.UpdateWorkflowInstanceViaADONET(workflowDataSet2);
						}
						workflow.UpdateWorkflowStatus(workflowDataSet2);
						if (wfState == val)
						{
							_context.Dal.Operational.Workflow.DeleteAllEventsForInstance(workflowInstanceId);
							_context.Error.SendTraceTag(24962568u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Workflow instance: {0} for Project: {1} is no longer in progress.", workflowInstanceId, guid);
						}
					}
					catch (Exception ex)
					{
						_context.Error.SendTraceTag(34359300u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Exception occurred while cleaning up workflow instance {0}, Exception thrown : {1}", item.workflowInstanceId, ex);
					}
				}
				return;
			}
		}
		Dictionary<Guid, SPWorkflowState> completedWorkflowInstances2 = GetCompletedWorkflowInstances(wfInstances);
		foreach (KeyValuePair<Guid, SPWorkflowState> item2 in completedWorkflowInstances2)
		{
			try
			{
				Guid key = item2.Key;
				SPWorkflowState value = item2.Value;
				Guid guid2 = dictionary[key];
				WorkflowDataSet workflowDataSet3 = _context.Dal.Operational.Workflow.ReadWorkflowStatus(guid2, readPhasesAndStages: false);
				if (workflowDataSet3.WorkflowStatus.Count == 0)
				{
					continue;
				}
				DataView defaultView2 = workflowDataSet3.WorkflowStatus.DefaultView;
				defaultView2.RowFilter = Microsoft.Office.Project.Server.Library.Workflow.InStageRowFilterString;
				if (defaultView2.Count == 1)
				{
					WorkflowDataSet.WorkflowStatusRow workflowStatusRow2 = defaultView2[0].Row as WorkflowDataSet.WorkflowStatusRow;
					if ((value & val) == 4)
					{
						workflowStatusRow2.STAGE_STATUS = 6;
					}
					else
					{
						workflowStatusRow2.STAGE_STATUS = 5;
						workflowStatusRow2.STAGE_INFO = PSResourceManager.PSI.GetString("WORKFLOW_SHARED_STAGE_STATUS_COMPLETED_WITH_ERRORS_MESSAGE");
					}
					workflowStatusRow2.STAGE_COMPLETION_DATE = DateTime.UtcNow;
					workflow.UpdateWorkflowStatus(workflowDataSet3);
					_context.Dal.Operational.Workflow.DeleteAllEventsForInstance(key);
					_context.Error.SendTraceTag(378511u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Workflow instance: {0} for Project: {1} is no longer in progress.", key, guid2);
				}
			}
			catch (Exception ex2)
			{
				_context.Error.SendTraceTag(34359301u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Exception occurred while cleaning up workflow instance {0}, Exception thrown : {1}", item2.Key, ex2);
			}
		}
	}

	private Dictionary<Guid, WFAInfo> GetWorkflowAssociationDetails(IEnumerable<Guid> workflowAssociationsUids)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		Dictionary<Guid, WFAInfo> EPTWorkflowAssocMap = new Dictionary<Guid, WFAInfo>();
		Workflow workflow = new Workflow(_context);
		using (new Workflow.ServiceScope(workflow, null))
		{
			workflow.TryGetWorkflowServicesSubscriptionProvider(out var spwfSubscriptionProvider);
			using IEnumerator<Guid> enumerator = workflowAssociationsUids.GetEnumerator();
			while (enumerator.MoveNext())
			{
				CodeToRunElevated val = null;
				Guid associationUid = enumerator.Current;
				WorkflowSubscription val2 = null;
				if (spwfSubscriptionProvider != null)
				{
					val2 = spwfSubscriptionProvider.GetSubscription(associationUid);
				}
				if (val2 == null)
				{
					if (val == null)
					{
						val = (CodeToRunElevated)delegate
						{
							SPWeb val3 = _context.Site.OpenWeb(_context.PWAWebId);
							try
							{
								if (val3 != null)
								{
									SPWorkflowAssociation val4 = val3.WorkflowAssociations[associationUid];
									if (val4 == null || !val4.Enabled)
									{
										EPTWorkflowAssocMap.Add(associationUid, new WFAInfo
										{
											ValidAssociation = false
										});
									}
									else
									{
										EPTWorkflowAssocMap.Add(associationUid, new WFAInfo
										{
											Name = val4.Name,
											ValidAssociation = true
										});
									}
								}
								else
								{
									_context.Error.SendTraceTag(1589528u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "[WorkflowCleanupJob] GetWorkflowAssociationDetails could not open PWA web to get workflow association {0} details.", associationUid);
								}
							}
							finally
							{
								((IDisposable)val3)?.Dispose();
							}
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val);
				}
				else
				{
					EPTWorkflowAssocMap.Add(associationUid, new WFAInfo
					{
						Name = val2.Name,
						ValidAssociation = true
					});
				}
			}
		}
		return EPTWorkflowAssocMap;
	}

	private int GetErrorCodeFromFailureInfo(string errorMessage)
	{
		int result = -1;
		if (!string.IsNullOrEmpty(errorMessage))
		{
			try
			{
				Regex regex = new Regex("HTTP\\s?([0-9]{3})", RegexOptions.Multiline);
				Match match = regex.Match(errorMessage);
				if (match.Success && match.Groups.Count > 0)
				{
					string value = match.Groups[1].Value;
					if (int.TryParse(value, out result))
					{
						ULS.SendTraceTag(25256406u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Matched error code: {0} from error message: {1} is being parsed to int as: {2}", errorMessage, value, result);
					}
					else
					{
						ULS.SendTraceTag(25256407u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Unable to parse error code: {0} from error message: {1} to int", errorMessage, value);
					}
				}
				else
				{
					ULS.SendTraceTag(24962570u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Did not find an HTTP error code in message: {0}", errorMessage);
				}
			}
			catch (RegexMatchTimeoutException ex)
			{
				ULS.SendTraceTag(25256408u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Failed to perform regex match due to timeout for errorMessage = {0}. Continuing. Exception ={1}", errorMessage, ex);
			}
			catch (FormatException ex2)
			{
				ULS.SendTraceTag(25256409u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Exception while trying to get HTTP error code from errorMessage = {0}. Continuing. Exception = {1}", errorMessage, ex2);
			}
		}
		return result;
	}

	private int ConvertErrorResponseCodeStringToInt(string responseCodeString)
	{
		int result = -1;
		if (!string.IsNullOrEmpty(responseCodeString))
		{
			try
			{
				HttpErrorCode httpErrorCode = (HttpErrorCode)Enum.Parse(typeof(HttpErrorCode), responseCodeString);
				if (Enum.IsDefined(typeof(HttpErrorCode), httpErrorCode))
				{
					result = (int)httpErrorCode;
				}
			}
			catch (ArgumentException ex)
			{
				ULS.SendTraceTag(25256410u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Not able to convert HTTP error code for ErrorResponseCode = {0}. Continuing. Exception = {1}", responseCodeString, ex);
			}
		}
		return result;
	}
}
