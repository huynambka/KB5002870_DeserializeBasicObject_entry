using System;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "TimeSheet")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/TimeSheet/", Name = "TimeSheet", Description = "Contains the TimeSheet web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class TimeSheetImpl : BusinessObjectWrapperBase, ITimeSheet
{
	internal TimeSheetImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "TimeSheet", errorConversionDelegate)
	{
	}

	internal TimeSheetImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "TimeSheet", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public TimesheetListDataSet ReadTimesheetList(Guid resUID, DateTime startDate, DateTime finishDate, int select)
	{
		TimesheetListDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTimesheetList", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				TimeSheet timeSheet = new TimeSheet(base.Context);
				retval = timeSheet.ReadTimesheetList(resUID, startDate, finishDate, select);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public TimesheetDataSet ReadTimesheetByPeriod(Guid resUID, Guid periodUID, TimesheetEnum.Navigation select)
	{
		TimesheetDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTimesheetByPeriod", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				TimeSheet timeSheet = new TimeSheet(base.Context);
				retval = timeSheet.ReadTimesheetByPeriod(resUID, periodUID, select);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public TimesheetDataSet ReadTimesheet(Guid tsUID)
	{
		TimesheetDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTimesheet", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				TimeSheet timeSheet = new TimeSheet(base.Context);
				retval = timeSheet.ReadTimesheet(tsUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public ResourceDataSet ReadTimesheetApprovers(Guid tsUID)
	{
		ResourceDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTimesheetApprovers", new Action[3]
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
				TimeSheet timeSheet = new TimeSheet(base.Context);
				retval = timeSheet.ReadTimesheetApprovers(tsUID);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public TimesheetListDataSet ReadResourceLateTimesheets(DateTime date)
	{
		TimesheetListDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadResourceLateTimesheets", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				TimeSheet timeSheet = new TimeSheet(base.Context);
				retval = timeSheet.ReadResourceLateTimesheets(date);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public TimesheetListDataSet ReadLateTimesheets(DateTime date)
	{
		TimesheetListDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadLateTimesheets", new Action[3]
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
				TimeSheet timeSheet = new TimeSheet(base.Context);
				retval = timeSheet.ReadLateTimesheets(date);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueDeleteTimesheet(Guid jobUID, Guid tsUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueDeleteTimesheet", new Action[4]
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
				TimeSheet timeSheet = new TimeSheet(base.Context);
				timeSheet.QueueDeleteTimesheet(jobUID, tsUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueSubmitTimesheet(Guid jobUID, Guid tsUID, Guid approverUID, string comment)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueSubmitTimesheet", new Action[4]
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
				TimeSheet timeSheet = new TimeSheet(base.Context);
				timeSheet.QueueSubmitTimesheet(jobUID, tsUID, approverUID, comment);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueReviewTimesheet(Guid jobUID, Guid tsUID, Guid nextApproverUID, string comment, TimesheetEnum.Action action)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueReviewTimesheet", new Action[4]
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
				TimeSheet timeSheet = new TimeSheet(base.Context);
				timeSheet.QueueReviewTimesheet(jobUID, tsUID, nextApproverUID, comment, action);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueRecallTimesheet(Guid jobUID, Guid tsUID)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueRecallTimesheet", new Action[4]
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
				TimeSheet timeSheet = new TimeSheet(base.Context);
				timeSheet.QueueRecallTimesheet(jobUID, tsUID);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueUpdateTimesheet(Guid jobUID, Guid tsUID, TimesheetDataSet dsDelta)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueUpdateTimesheet", new Action[4]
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
				TimeSheet timeSheet = new TimeSheet(base.Context);
				timeSheet.QueueUpdateTimesheet(jobUID, tsUID, dsDelta);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void ApproveNonProjectTime(Guid[] approvedTimesheetLines, Guid[] rejectedTimesheetLines)
	{
		base.Invoker.InvokeBusinessObjectMethod("ApproveNonProjectTime", new Action[4]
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
				TimeSheet timeSheet = new TimeSheet(base.Context);
				timeSheet.ApproveNonProjectTime(approvedTimesheetLines, rejectedTimesheetLines);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void PrepareTimesheetLine(Guid tsUID, ref TimesheetDataSet dsDelta, Guid[] tlsNeedFill)
	{
		TimesheetDataSet dsDelta_ = dsDelta;
		base.Invoker.InvokeBusinessObjectMethod("PrepareTimesheetLine", new Action[4]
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
				TimeSheet timeSheet = new TimeSheet(base.Context);
				timeSheet.PrepareTimesheetLine(tsUID, ref dsDelta_, tlsNeedFill);
			}
		});
		dsDelta = dsDelta_;
	}

	[OperationBehavior]
	[WebMethod]
	public void SubmitTimesheetLines(Guid[] timesheetLines, string comment)
	{
		base.Invoker.InvokeBusinessObjectMethod("SubmitTimesheetLines", new Action[4]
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
				TimeSheet timeSheet = new TimeSheet(base.Context);
				timeSheet.SubmitTimesheetLines(timesheetLines, comment);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public void CreateTimesheet(TimesheetDataSet dsDelta, TimesheetEnum.PreloadType preloadType)
	{
		base.Invoker.InvokeBusinessObjectMethod("CreateTimesheet", new Action[4]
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
				TimeSheet timeSheet = new TimeSheet(base.Context);
				timeSheet.CreateTimesheet(dsDelta, preloadType);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public TimesheetListDataSet ReadTimesheetsPendingApproval(DateTime start, DateTime finish, Guid[] resUIDs)
	{
		TimesheetListDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTimesheetsPendingApproval", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				TimeSheet timeSheet = new TimeSheet(base.Context);
				retval = timeSheet.ReadTimesheetsPendingApproval(start, finish, resUIDs);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public TimesheetListDataSet ReadReviewedTimesheets(DateTime start, DateTime finish, Guid[] resUIDs)
	{
		TimesheetListDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadReviewedTimesheets", new Action[3]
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
				TimeSheet timeSheet = new TimeSheet(base.Context);
				retval = timeSheet.ReadReviewedTimesheets(start, finish, resUIDs);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public TimesheetListDataSet ReadTimesheetsToAdjust(DateTime start, DateTime finish, Guid[] resUIDs)
	{
		TimesheetListDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadTimesheetsToAdjust", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				TimeSheet timeSheet = new TimeSheet(base.Context);
				retval = timeSheet.ReadTimesheetsToAdjust(start, finish, resUIDs);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void QueueCleanUpTimesheets(DateTime start, DateTime finish)
	{
		base.Invoker.InvokeBusinessObjectMethod("QueueCleanUpTimesheets", new Action[5]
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
				TimeSheet timeSheet = new TimeSheet(base.Context);
				timeSheet.QueueCleanUpTimesheets(start, finish);
			}
		});
	}

	[OperationBehavior]
	[WebMethod]
	public ProjectTimesheetLinesDataSet ReadProjectTimesheetLines(Guid periodUID, TimesheetEnum.ProjectTimesheetLineQueryType qryType)
	{
		ProjectTimesheetLinesDataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ReadProjectTimesheetLines", new Action[3]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ApproveProjectTimesheetLine);
			},
			delegate
			{
				TimeSheet timeSheet = new TimeSheet(base.Context);
				retval = timeSheet.ReadProjectTimesheetLines(periodUID, qryType);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public void ApproveProjectTimesheetLines(Guid[] approvedTimesheetLines, Guid[] rejectedTimesheetLines, string comment)
	{
		base.Invoker.InvokeBusinessObjectMethod("ApproveProjectTimesheetLines", new Action[5]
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
				base.Invoker.CheckPermissions(false, true, PSSecurityGlobalPermission.ApproveProjectTimesheetLine);
			},
			delegate
			{
				TimeSheet timeSheet = new TimeSheet(base.Context);
				timeSheet.ApproveProjectTimesheetLines(approvedTimesheetLines, rejectedTimesheetLines, comment);
			}
		});
	}
}
