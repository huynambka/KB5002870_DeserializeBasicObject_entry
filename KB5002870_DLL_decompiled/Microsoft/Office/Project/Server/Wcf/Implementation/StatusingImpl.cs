using System;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "Statusing")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/Statusing/", Name = "Statusing", Description = "Contains the Statusing web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class StatusingImpl : BusinessObjectWrapperBase, IStatusing
{
	internal StatusingImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "Statusing", errorConversionDelegate)
	{
	}

	internal StatusingImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "Statusing", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteStatusingInformationForProject(Guid[] projectID, DateTime minDate, DateTime maxDate)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteStatusingInformationForProject", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.CleanupProjectServerDatabase);
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				statusing.DeleteStatusingInformationForProject(projectID, minDate, maxDate);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public StatusApprovalDataSet ReadStatusApprovalsSubmitted(bool includeTasks)
	{
		StatusApprovalDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadStatusApprovalsSubmitted", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadStatusApprovalsSubmitted(includeTasks);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public StatusApprovalTransactionDetailsDataSet ReadTransactionDetails(Guid updateID)
	{
		StatusApprovalTransactionDetailsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTransactionDetails", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadTransactionDetails(updateID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public StatusApprovalTransactionDetailsDataSet ReadStatusApprovalDetails(Guid assignmentID)
	{
		StatusApprovalTransactionDetailsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadStatusApprovalDetails", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadStatusApprovalDetails(assignmentID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateStatusApprovals(StatusApprovalDataSet dataSet)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateStatusApprovals", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				statusing.UpdateStatusApprovals(dataSet);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public StatusTransactionDataSet QueueApplyStatusApprovals(Guid jobID, string comment)
	{
		StatusTransactionDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("QueueApplyStatusApprovals", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.QueueApplyStatusApprovals(jobID, comment);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public StatusApprovalDataSet ReadStatusApprovalsInProcess(Guid userID)
	{
		StatusApprovalDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadStatusApprovalsInProcess", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadStatusApprovalsInProcess(userID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void DeleteStatusApprovalHistories(Guid[] historyUids)
	{
		base.Invoker.InvokeBusinessObjectMethod("DeleteStatusApprovalHistories", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ViewApprovals);
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				statusing.DeleteStatusApprovalHistories(historyUids);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void UpdateStatus(string changexml)
	{
		base.Invoker.InvokeBusinessObjectMethod("UpdateStatus", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				statusing.UpdateStatus(changexml);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void SubmitStatus(Guid[] updateGuids, string comment)
	{
		base.Invoker.InvokeBusinessObjectMethod("SubmitStatus", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				statusing.SubmitStatus(updateGuids, comment);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public int SetAssignmentWorkData(string changeXML)
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("SetAssignmentWorkData", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.SetAssignmentWorkData(changeXML);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateNewAssignment(string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, bool fAddToTimesheet, bool fSubmit, string sComment)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateNewAssignment", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				statusing.CreateNewAssignment(sName, projGuid, taskGuid, assnGuid, sumTaskGuid, dtStart, dtFinish, fAddToTimesheet, fSubmit, sComment);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public StatusingAssignmentDependenciesDataSet ReadAssignmentDependencies(Guid p0)
	{
		StatusingAssignmentDependenciesDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadAssignmentDependencies", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadAssignmentDependencies(p0);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public SummaryTaskPathDataSet ReadSummaryTaskPath(Guid p0)
	{
		SummaryTaskPathDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadSummaryTaskPath", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadSummaryTaskPath(p0);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public StatusingDataSet ReadStatus(Guid assnid, DateTime mindate, DateTime maxdate)
	{
		StatusingDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadStatus", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadStatus(assnid, mindate, maxdate);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public StatusingDataSet ReadTeamStatus()
	{
		StatusingDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTeamStatus", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadTeamStatus();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public StatusingTimephasedActualsDataSet ReadStatusTimephasedData(Guid projid, Guid assnid, DateTime start, DateTime end, long intervalInMinutes)
	{
		StatusingTimephasedActualsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadStatusTimephasedData", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadStatusTimephasedData(projid, assnid, start, end, intervalInMinutes);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void DelegateAssignments(DelegationDataSet assignmentDataSet, DateTime startDate, string comment)
	{
		base.Invoker.InvokeBusinessObjectMethod("DelegateAssignments", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				statusing.DelegateAssignments(assignmentDataSet, startDate, comment);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void ImportTimesheet(Guid periodUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("ImportTimesheet", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				statusing.ImportTimesheet(periodUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueLockDownTasks(Guid jobUid, Guid projguid, ProjectDataSet delta)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueLockDownTasks", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				statusing.QueueLockDownTasks(jobUid, projguid, delta);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public StatusingAssignmentsDataSet ReadAssignments(Guid[] assnUIDs)
	{
		StatusingAssignmentsDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadAssignments", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.LogOn);
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadAssignments(assnUIDs);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public byte[] ReadPublishedNoteForTask(Guid taskid)
	{
		byte[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadPublishedNoteForTask", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadPublishedNoteForTask(taskid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public AssnHistoryDataSet ReadAssignmentHistory(Guid itemid, AssnHistoryItemType itemtype)
	{
		AssnHistoryDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadAssignmentHistory", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadAssignmentHistory(itemid, itemtype);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ScheduleDataSet ReadMySchedule(DateTime start, DateTime finish)
	{
		ScheduleDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadMySchedule", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadMySchedule(start, finish);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DelegationDataSet ReadAssignmentsForDelegation(DelegationFilterType filter, Guid filterParameter)
	{
		DelegationDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadAssignmentsForDelegation", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadAssignmentsForDelegation(filter, filterParameter);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ImportTimesheetDataSet ReadImportTimesheetData(Guid periodUID)
	{
		ImportTimesheetDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadImportTimesheetData", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadImportTimesheetData(periodUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public int GetNewTaskCount()
	{
		int retval = 0;
		base.Invoker.InvokeBusinessObjectMethod("GetNewTaskCount", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.GetNewTaskCount();
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public StatusingDataSet ReadStatusForResource(Guid resid, Guid assnid, DateTime mindate, DateTime maxdate)
	{
		StatusingDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadStatusForResource", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.StatusBrokerPermission);
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadStatusForResource(resid, assnid, mindate, maxdate);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void SubmitStatusForResource(Guid resid, Guid[] updateGuids, string comment)
	{
		base.Invoker.InvokeBusinessObjectMethod("SubmitStatusForResource", new Action[5]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.StatusBrokerPermission);
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				statusing.SubmitStatusForResource(resid, updateGuids, comment);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateNewAssignmentWithWork(string sName, Guid projGuid, Guid taskGuid, Guid assnGuid, Guid sumTaskGuid, DateTime dtStart, DateTime dtFinish, double actWork, bool fMilestone, bool fAddToTimesheet, bool fSubmit, string sComment)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateNewAssignmentWithWork", new Action[4]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.EnsureNotInReadOnlyMode();
			},
			delegate
			{
				base.Invoker.EnsureNotHttpGetRequest();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				statusing.CreateNewAssignmentWithWork(sName, projGuid, taskGuid, assnGuid, sumTaskGuid, dtStart, dtFinish, actWork, fMilestone, fAddToTimesheet, fSubmit, sComment);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public string ReadTaskDataForAwiopJSON(Guid assnUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTaskDataForAwiopJSON", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				Statusing statusing = new Statusing(base.Context);
				retval = statusing.ReadTaskDataForAwiopJSON(assnUid);
			}
		});
		return retval;
	}
}
