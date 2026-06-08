using System;
using System.Data;
using System.ServiceModel;
using System.Web.Services;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Interfaces;

namespace Microsoft.Office.Project.Server.Wcf.Implementation;

[ServiceBehavior(Name = "UserData")]
[WebService(Namespace = "http://schemas.microsoft.com/office/project/server/webservices/UserData/", Name = "UserData", Description = "Contains the UserData web service for Microsoft Project Server.")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class UserDataImpl : BusinessObjectWrapperBase, IUserData
{
	internal UserDataImpl(IPlatformContext context, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(context, "UserData", errorConversionDelegate)
	{
	}

	internal UserDataImpl(Func<IPlatformContext> contextFactory, BusinessObjectMethodInvocation.ConvertContextErrorsIntoExceptionDelegate errorConversionDelegate)
		: base(contextFactory, "UserData", errorConversionDelegate)
	{
	}

	[OperationBehavior]
	[WebMethod]
	public Guid UserDataGetResourceIdFromClaimsAccount(string userClaimsAccount)
	{
		Guid retval = default(Guid);
		base.Invoker.InvokeBusinessObjectMethod("GetResourceIdFromClaimsAccount", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.GetResourceIdFromClaimsAccount(userClaimsAccount);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataRedactUserByResourceId(Guid userUid, string updateName, bool redactTimesheet)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("RedactUserByResourceId", new Action[4]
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
				UserData userData = new UserData(base.Context);
				retval = userData.RedactUserByResourceId(userUid, updateName, redactTimesheet);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataRedactUserByClaimsAccount(string userClaimsAccount, string updateName, bool redactTimesheet)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("RedactUserByClaimsAccount", new Action[4]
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
				UserData userData = new UserData(base.Context);
				retval = userData.RedactUserByClaimsAccount(userClaimsAccount, updateName, redactTimesheet);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public Guid[] UserDataExportTimesheetList(Guid userUid)
	{
		Guid[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportUserTimesheetList", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportUserTimesheetList(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportTimesheetsDetails(Guid userUid, Guid[] timesheetUids)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportUserTimesheetDetails", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportUserTimesheetDetails(userUid, timesheetUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportReportingTimesheets(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportUserReportingTimesheets", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportUserReportingTimesheets(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public Guid[] UserDataExportReportingTimesheetList(Guid userUid)
	{
		Guid[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportUserReportingTimesheetList", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportUserReportingTimesheetList(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportReportingTimesheetDetails(Guid userUid, Guid[] timesheetUids)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportUserReportingTimesheetDetails", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportUserReportingTimesheetDetails(userUid, timesheetUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportStatusReports(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportUserStatusReports", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportUserStatusReports(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportDrivers(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportDrivers", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportDrivers(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportPrioritizations(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportPrioritizations", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportPrioritizations(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportAnalyses(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportAnalyses", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportAnalyses(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportResource(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportResourceData", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportResourceData(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportReportingResource(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportReportingResourceData", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportReportingResourceData(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportAdminAudit(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportAdminAuditData", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportAdminAuditData(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportRules(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportRulesData", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportRulesData(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportSecurity(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportSecurityData", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportSecurityData(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportWorkflow(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportWorkflowData", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportWorkflowData(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportCustomFields(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportCustomFields", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportCustomFields(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportLookupTables(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportLookupTables", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportLookupTables(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportCalendars(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportCalendars", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportCalendars(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportDelegations(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportDelegations", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportDelegations(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportQueueJobs(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportQueueJobs", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportQueueJobs(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportUnsubscribedAlerts(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportUnsubscribedAlerts", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportUnsubscribedAlerts(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportSubscribedReminders(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportSubscribedReminders", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportSubscribedReminders(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportReminderEmails(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportReminderEmails", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportReminderEmails(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportDraftProject(Guid userUid, Guid projectUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UserDataExportDraftProject", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.UserDataExportDraftProject(userUid, projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportPubProject(Guid userUid, Guid projectUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UserDataExportPubProject", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.UserDataExportPubProject(userUid, projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportReportingProject(Guid userUid, Guid projectUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UserDataExportReportingProject", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.UserDataExportReportingProject(userUid, projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportReportingProjectBaseline(Guid userUid, Guid projectUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UserDataExportReportingProjectBaseline", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.UserDataExportReportingProjectBaseline(userUid, projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet UserDataExportDraftProjectList(Guid userUid)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UserDataExportDraftProjectList", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.UserDataExportDraftProjectList(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet UserDataExportPublishedProjectList(Guid userUid)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UserDataExportPublishedProjectList", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.UserDataExportPublishedProjectList(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public DataSet UserDataExportReportingProjectList(Guid userUid)
	{
		DataSet retval = null;
		base.Invoker.InvokeBusinessObjectMethod("UserDataExportReportingProjectList", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.UserDataExportReportingProjectList(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportIssuesRisksDeliverablesDocumentsByGuid(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportIssuesRisksDeliverablesDocumentsByGuid", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportIssuesRisksDeliverablesDocumentsByGuid(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportIssuesRisksDeliverablesDocumentsByResClaims(string userClaimsAccount)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportIssuesRisksDeliverablesDocumentsByResClaims", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportIssuesRisksDeliverablesDocumentsByResClaims(userClaimsAccount);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public Guid[] UserDataExportAssignmentsHistoryList(Guid userUid)
	{
		Guid[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportAssignmentsHistoryList", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportAssignmentsHistoryList(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportAssignmentsHistoryDetails(Guid userUid, Guid[] transactionUids)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportAssignmentsHistory", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportAssignmentsHistory(userUid, transactionUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportUserProperties(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportUserProperties", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportUserProperties(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportAssignmentsSubmitted(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportAssignmentsSubmitted", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportAssignmentsSubmitted(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportAssignmentsSaved(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportAssignmentsSaved", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportAssignmentsSaved(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public Guid[] UserDataExportEngagementList(Guid userUid)
	{
		Guid[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportEngagementList", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportEngagementList(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportEngagementsDetails(Guid userUid, Guid[] engagementUids)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportEngagements", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportEngagements(userUid, engagementUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public Guid[] UserDataExportDraftResourcePlanList(Guid userUid)
	{
		Guid[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportDraftResourcePlanDataList", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportDraftResourcePlanDataList(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportDraftResourcePlansDetails(Guid userUid, Guid[] projectUids)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportDraftResourcePlanData", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportDraftResourcePlanData(userUid, projectUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public Guid[] UserDataExportPublishedResourcePlanList(Guid userUid)
	{
		Guid[] retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportPublishedResourcePlanDataList", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportPublishedResourcePlanDataList(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportPublishedResourcePlansDetails(Guid userUid, Guid[] projectUids)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportPublishedResourcePlanData", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportPublishedResourcePlanData(userUid, projectUids);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportReportingResourcePlans(Guid userUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportReportingResourcePlanData", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportReportingResourcePlanData(userUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportReportingProjectTasks(Guid userUid, Guid projectUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportReportingProjectTasks", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportReportingProjectTasks(userUid, projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportReportingProjectAssignments(Guid userUid, Guid projectUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportReportingProjectAssignments", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportReportingProjectAssignments(userUid, projectUid);
			}
		});
		return retval;
	}

	[OperationBehavior]
	[WebMethod]
	public string UserDataExportReportingProjectResources(Guid userUid, Guid projectUid)
	{
		string retval = null;
		base.Invoker.InvokeBusinessObjectMethod("ExportReportingProjectResources", new Action[2]
		{
			delegate
			{
				base.Invoker.CheckLicense();
			},
			delegate
			{
				UserData userData = new UserData(base.Context);
				retval = userData.ExportReportingProjectResources(userUid, projectUid);
			}
		});
		return retval;
	}
}
