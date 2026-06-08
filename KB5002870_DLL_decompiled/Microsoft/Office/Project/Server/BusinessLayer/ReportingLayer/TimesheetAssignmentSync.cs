using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

internal class TimesheetAssignmentSync : IBulkSyncAction
{
	private IPlatformContext Context;

	private bool IsPartOfRefresh;

	public void SetContext(IPlatformContext platformContext, bool isRefreshAction)
	{
		Context = platformContext;
		IsPartOfRefresh = isRefreshAction;
	}

	public void Execute()
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		ReportingTimesheetDal reportingTimesheet = Context.Dal.Reporting.ReportingTimesheet;
		Dictionary<Guid, Guid> dictionary = new Dictionary<Guid, Guid>();
		try
		{
			Context.Dal.BeginTransaction();
			reportingTimesheet.SetAllPeriodsNotInTimesheetProject();
			Context.Dal.CommitTransaction();
		}
		catch (Exception inner)
		{
			Context.Dal.RollbackTransaction();
			throw new BulkSyncException(ExistingActions.TimesheetAssignmentSync, "Transfering period level task in the timesheet project failed", inner);
		}
		ReportingEntitiesListDataSet allTimesheetsList = reportingTimesheet.GetAllTimesheetsList();
		foreach (ReportingEntitiesListDataSet.ListOfEntitiesRow listOfEntity in allTimesheetsList.ListOfEntities)
		{
			Guid entityUID = listOfEntity.EntityUID;
			Guid periodForTimesheet = reportingTimesheet.GetPeriodForTimesheet(entityUID);
			try
			{
				Context.Dal.BeginTransaction();
				reportingTimesheet.TransferTimesheetAssignments(entityUID);
				Context.Dal.CommitTransaction();
				dictionary[periodForTimesheet] = periodForTimesheet;
			}
			catch (Exception ex)
			{
				Context.Error.SendTraceTag(1634629686u, ULSCat.msoulscat_PS_ProjectReporting, ULSTraceLevel.High, "[RDS] Transfering timesheet assignments for timesheet {0} failed. Error: {1}", entityUID, ex);
				if (num > 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(entityUID.ToString(string.Empty, CultureInfo.InvariantCulture));
				num++;
				Context.Dal.RollbackTransaction();
			}
		}
		foreach (Guid key in dictionary.Keys)
		{
			QueueSystem.SendTimesheetProjectAggregationMessage(Context, key, IsPartOfRefresh);
		}
		if (stringBuilder.Length > 0)
		{
			throw new BulkSyncException(ExistingActions.TimesheetAssignmentSync, string.Format(CultureInfo.InvariantCulture, "Transfering work admin assignments for some timesheets failed. The list of timesheets that had failures is: {0}", new object[1] { stringBuilder.ToString() }));
		}
	}
}
