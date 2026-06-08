using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Server.Infrastructure;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class StatusReports : BusinessObject
{
	private Security _securityWorkerObject;

	public StatusReports(IPlatformContext context)
		: base(context)
	{
	}

	public void CreateRequest(StatusReportsDataSet ds)
	{
		_context.Error.SendTraceTag(926185573u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering CreateRequest"));
		if (ds.Reports[0].SR_MGR_RES_UID != _context.ResId)
		{
			_context.Error.AddGeneralErrorTag(880425315u, ULSCat.msoulscat_PS_ProjectStatusReports, "Invalid Input", PSErrorID.GeneralRequestInvalidParameter);
			_context.Error.SendTraceTag(926185574u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving CreateRequest"));
			return;
		}
		if (ds.Reports.Count > 1)
		{
			_context.Error.AddGeneralErrorTag(947481714u, ULSCat.msoulscat_PS_ProjectStatusReports, "This method does not support multiple Status Report requests", PSErrorID.GeneralRequestInvalidParameter);
			_context.Error.SendTraceTag(926185575u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving CreateRequest"));
			return;
		}
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		StatusReportsPreRequestCreateEventArgs e = new StatusReportsPreRequestCreateEventArgs(ds);
		e = serverEventManager.StatusReports.FireRequestCreating(_context, e);
		if (_context.Error.HasErrors)
		{
			_context.Error.SendTraceTag(926185576u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving CreateRequest"));
			return;
		}
		ResourceDataSet resourceDataSet = _context.Dal.Resource.ReadMatchingResourceInfo(ds.Reports[0].SR_MGR_RES_UID, string.Empty);
		string columnAsString = PSDataTable.GetColumnAsString(resourceDataSet.Resources[0], "RES_NAME");
		string sR_NAME = ds.Reports[0].SR_NAME;
		StatusFreq sfreq;
		try
		{
			sfreq = new StatusFreq(ds.Frequencies);
		}
		catch (ArgumentOutOfRangeException)
		{
			_context.Error.AddGeneralErrorTag(842232944u, ULSCat.msoulscat_PS_ProjectServerGeneral, "One or more invalid frequency parameters were passed to the StatusReportsCreateRequest method", PSErrorID.GeneralRequestInvalidParameter);
			_context.Error.SendTraceTag(926185577u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving CreateRequest"));
			throw;
		}
		DateTime dueDate = GetDueDate(sfreq);
		Notifications notifications = new Notifications(_context);
		foreach (StatusReportsDataSet.RequestsRow request in ds.Requests)
		{
			StatusReportRequestChangedNotificationData notificationData = new StatusReportRequestChangedNotificationData(_context, null, request.SR_REQ_RECEIVER_RES_UID, dueDate, columnAsString, sR_NAME, StatusReportRequestChangedNotificationData.ChangeMode.Added);
			notifications.SendNotification(notificationData, applySubscriptionMatching: true);
		}
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)239, (ProjectEntity)23);
		_context.Dal.Operational.StatusReports.UpdateStatusReportsDataSetToDatabase(ds);
		StatusReportsPostRequestCreateEventArgs e2 = new StatusReportsPostRequestCreateEventArgs(ds.Reports[0].SR_UID);
		serverEventManager.StatusReports.FireRequestCreated(_context, e2);
		_context.Error.SendTraceTag(926185578u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving CreateRequest"));
	}

	public StatusReportsDataSet ReadRequests(Guid[] srUid, SRConstants.ReadMode readMode, bool ReadInactive)
	{
		_context.Error.SendTraceTag(926185579u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering ReadRequests"));
		int readScope = (ReadInactive ? (-1) : 0);
		StatusReportsDataSet statusReportsDataSet = _context.Dal.Operational.StatusReports.ReadRequests(PSDBUtility.GuidArrayToCommaDelimitedString(srUid), _context.ResId, (int)readMode, readScope);
		if (readMode == SRConstants.ReadMode.Sender)
		{
			foreach (StatusReportsDataSet.ReportsRow report in statusReportsDataSet.Reports)
			{
				if (report.SR_MGR_RES_UID != _context.ResId)
				{
					_context.Error.AddGeneralErrorTag(913061742u, ULSCat.msoulscat_PS_ProjectStatusReports, "User does not have sufficient priviledges to read specified requests in Sender read mode", PSErrorID.GeneralSecurityAccessDenied);
					_context.Error.SendTraceTag(926185580u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving ReadRequests"));
					return null;
				}
			}
		}
		else
		{
			foreach (StatusReportsDataSet.RequestsRow request in statusReportsDataSet.Requests)
			{
				if (request.SR_REQ_IS_NEW_REQUEST)
				{
					request.SR_REQ_IS_NEW_REQUEST = false;
				}
			}
			if (statusReportsDataSet.HasChanges(DataRowState.Modified))
			{
				_context.Dal.Operational.StatusReports.UpdateStatusReportsDataSetToDatabase(statusReportsDataSet);
			}
		}
		_context.Error.SendTraceTag(926185581u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving ReadRequests"));
		return statusReportsDataSet;
	}

	public StatusReportsDataSet ReadRequestSummaries(SRConstants.ReadMode readMode)
	{
		if (readMode == SRConstants.ReadMode.Sender)
		{
			return ReadSentRequests();
		}
		return ReadReceivedRequests();
	}

	public void UpdateRequest(StatusReportsDataSet dsNew)
	{
		_context.Error.SendTraceTag(926185582u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering UpdateRequests"));
		if (dsNew.Reports.Count > 1)
		{
			_context.Error.AddGeneralErrorTag(947481715u, ULSCat.msoulscat_PS_ProjectStatusReports, "This method does not support multiple Status Report requests", PSErrorID.GeneralRequestInvalidParameter);
			_context.Error.SendTraceTag(926185583u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving UpdateRequests"));
			return;
		}
		Guid sR_UID = dsNew.Reports[0].SR_UID;
		StatusReportsDataSet statusReportsDataSet = _context.Dal.Operational.StatusReports.ReadRequests(sR_UID.ToString(string.Empty, CultureInfo.InvariantCulture), _context.ResId, 0, 0);
		if (statusReportsDataSet.Reports[0].SR_MGR_RES_UID != _context.ResId)
		{
			_context.Error.AddGeneralErrorTag(880425319u, ULSCat.msoulscat_PS_ProjectStatusReports, "User is not the owner of this report and cannot update it", PSErrorID.GeneralSecurityAccessDenied);
			_context.Error.SendTraceTag(926185584u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving UpdateRequests"));
			return;
		}
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		StatusReportsPreRequestUpdateEventArgs e = new StatusReportsPreRequestUpdateEventArgs(dsNew);
		e = serverEventManager.StatusReports.FireRequestUpdating(_context, e);
		if (_context.Error.HasErrors)
		{
			_context.Error.SendTraceTag(926185585u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving UpdateRequests"));
			return;
		}
		bool flag = dsNew.Requests.Count > 0;
		bool flag2 = dsNew.Reports[0].SR_NAME != statusReportsDataSet.Reports[0].SR_NAME || dsNew.Reports[0].SR_IS_ENABLED != statusReportsDataSet.Reports[0].SR_IS_ENABLED || dsNew.Reports[0].SR_FORMAT != statusReportsDataSet.Reports[0].SR_FORMAT || dsNew.Frequencies.Count > 0;
		if (flag || flag2)
		{
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			ArrayList arrayList3 = new ArrayList();
			statusReportsDataSet.Requests.Merge(dsNew.Requests);
			foreach (StatusReportsDataSet.RequestsRow request in statusReportsDataSet.Requests)
			{
				if (request.RowState == DataRowState.Added || (request.RowState == DataRowState.Modified && request.SR_REQ_IS_ENABLED))
				{
					arrayList.Add(request.SR_REQ_RECEIVER_RES_UID);
				}
				else if (request.RowState == DataRowState.Modified && !request.SR_REQ_IS_ENABLED)
				{
					arrayList2.Add(request.SR_REQ_RECEIVER_RES_UID);
				}
				else if (request.RowState == DataRowState.Unchanged && flag2)
				{
					arrayList3.Add(request.SR_REQ_RECEIVER_RES_UID);
				}
			}
			AuditLogger.LogAudit(_context, (SharePointAuditOperation)239, (ProjectEntity)23);
			_context.Dal.Operational.StatusReports.UpdateStatusReportsDataSetToDatabase(dsNew);
			if (dsNew.Frequencies.Count > 0)
			{
				StatusReportsDataSet statusReportsDataSet2 = _context.Dal.Operational.StatusReports.ResponseGetForUnmatching(sR_UID);
				StatusFreq statusFreq = new StatusFreq(_context.Dal.Operational.StatusReports.FrequencyGetAllForSr(sR_UID).Tables[0]);
				ArrayList allPeriods = statusFreq.GetAllPeriods();
				foreach (StatusReportsDataSet.ResponsesRow response in statusReportsDataSet2.Responses)
				{
					SrPeriod srPeriod = new SrPeriod(response.SR_RESP_PERIOD_START_DATE.Ticks, response.SR_RESP_PERIOD_FINISH_DATE.Ticks);
					if (allPeriods.BinarySearch(srPeriod) < 0)
					{
						if (response.SR_RESP_IS_MATCHING)
						{
							response.SR_RESP_IS_MATCHING = false;
						}
					}
					else if (!response.SR_RESP_IS_MATCHING)
					{
						response.SR_RESP_IS_MATCHING = true;
					}
				}
				_context.Dal.Operational.StatusReports.UpdateStatusReportsDataSetToDatabase(statusReportsDataSet2);
			}
			ResourceDataSet resourceDataSet = _context.Dal.Resource.ReadMatchingResourceInfo(dsNew.Reports[0].SR_MGR_RES_UID, string.Empty);
			string columnAsString = PSDataTable.GetColumnAsString(resourceDataSet.Resources[0], "RES_NAME");
			string sR_NAME = dsNew.Reports[0].SR_NAME;
			Notifications notifications = new Notifications(_context);
			if (arrayList.Count > 0)
			{
				foreach (Guid item in arrayList)
				{
					DateTime dueDate = GetDueDate(sR_UID, item);
					StatusReportRequestChangedNotificationData notificationData = new StatusReportRequestChangedNotificationData(_context, null, item, dueDate, columnAsString, sR_NAME, StatusReportRequestChangedNotificationData.ChangeMode.Added);
					notifications.SendNotification(notificationData, applySubscriptionMatching: true);
				}
			}
			if (arrayList3.Count > 0)
			{
				foreach (Guid item2 in arrayList3)
				{
					DateTime dueDate2 = GetDueDate(sR_UID, item2);
					StatusReportRequestChangedNotificationData notificationData2 = new StatusReportRequestChangedNotificationData(_context, null, item2, dueDate2, columnAsString, sR_NAME, StatusReportRequestChangedNotificationData.ChangeMode.Modified);
					notifications.SendNotification(notificationData2, applySubscriptionMatching: true);
				}
			}
			if (arrayList2.Count > 0)
			{
				foreach (Guid item3 in arrayList2)
				{
					DateTime dueDate3 = GetDueDate(sR_UID, item3);
					StatusReportRequestChangedNotificationData notificationData3 = new StatusReportRequestChangedNotificationData(_context, null, item3, dueDate3, columnAsString, sR_NAME, StatusReportRequestChangedNotificationData.ChangeMode.Deleted);
					notifications.SendNotification(notificationData3, applySubscriptionMatching: true);
				}
			}
		}
		StatusReportsPostRequestUpdateEventArgs e2 = new StatusReportsPostRequestUpdateEventArgs(sR_UID);
		serverEventManager.StatusReports.FireRequestUpdated(_context, e2);
		_context.Error.SendTraceTag(926185586u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving UpdateRequests"));
	}

	public void CreateResponse(StatusReportsDataSet ds)
	{
		_context.Error.SendTraceTag(926185587u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering CreateResponse"));
		if (ds.Responses[0].RES_UID != _context.ResId)
		{
			_context.Error.AddGeneralErrorTag(895903799u, ULSCat.msoulscat_PS_ProjectStatusReports, "User is not the owner of this response and cannot update it", PSErrorID.GeneralSecurityAccessDenied);
			_context.Error.SendTraceTag(926185588u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving CreateResponse"));
			return;
		}
		if (ds.Reports.Count > 1 || ds.Responses.Count > 1)
		{
			_context.Error.AddGeneralErrorTag(947481716u, ULSCat.msoulscat_PS_ProjectStatusReports, "This method does not support multiple Status Report responses", PSErrorID.GeneralRequestInvalidParameter);
			_context.Error.SendTraceTag(926185589u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving CreateResponse"));
			return;
		}
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		StatusReportsPreResponseCreateEventArgs e = new StatusReportsPreResponseCreateEventArgs(ds);
		e = serverEventManager.StatusReports.FireResponseCreating(_context, e);
		if (_context.Error.HasErrors)
		{
			_context.Error.SendTraceTag(926185590u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving CreateResponse"));
			return;
		}
		if (ds.Reports.Count == 0)
		{
			ValidatePeriod(ds.Responses[0], IsNew: true);
			if (_context.Error.HasErrors)
			{
				_context.Error.SendTraceTag(926185591u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving CreateResponse"));
				return;
			}
		}
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)239, (ProjectEntity)23);
		_context.Dal.Operational.StatusReports.UpdateStatusReportsDataSetToDatabase(ds);
		if (ds.Responses[0].SR_RESP_SUBMIT_STATUS == 3 || ds.Responses[0].SR_RESP_SUBMIT_STATUS == 4)
		{
			SendAlertSubmitResponse(ds.Responses[0].SR_RESP_UID, ResourceSubmitsStatusReportNotificationData.SubmitMode.New);
		}
		StatusReportsPostResponseCreateEventArgs e2 = new StatusReportsPostResponseCreateEventArgs(ds.Responses[0].SR_RESP_UID);
		serverEventManager.StatusReports.FireResponseCreated(_context, e2);
		_context.Error.SendTraceTag(926185592u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving CreateResponse"));
	}

	public StatusReportsDataSet ReadResponses(Guid[] srRespUid)
	{
		_context.Error.SendTraceTag(926185593u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering ReadResponses"));
		StatusReportsDataSet statusReportsDataSet = _context.Dal.Operational.StatusReports.ReadResponses(PSDBUtility.GuidArrayToCommaDelimitedString(srRespUid));
		foreach (StatusReportsDataSet.ResponsesRow response in statusReportsDataSet.Responses)
		{
			if (response.RES_UID != _context.ResId)
			{
				StatusReportsDataSet.DistributionRow distributionRow = statusReportsDataSet.Distribution.FindBySR_DISTR_RECIP_RES_UIDSR_RESP_UID(_context.ResId, response.SR_RESP_UID);
				if (distributionRow == null)
				{
					_context.Error.AddGeneralErrorTag(896872824u, ULSCat.msoulscat_PS_ProjectStatusReports, "User does not have sufficient priviledges to read specified responses", PSErrorID.GeneralSecurityAccessDenied);
					_context.Error.SendTraceTag(926185594u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving ReadResponses"));
					return null;
				}
			}
		}
		foreach (StatusReportsDataSet.SectionsRow section in statusReportsDataSet.Sections)
		{
			section.SR_SECTION_TEXT = SafeHtmlWrapper.MakeSafe(section.SR_SECTION_TEXT);
		}
		_context.Error.SendTraceTag(926185776u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving ReadResponses"));
		return statusReportsDataSet;
	}

	public void UpdateResponse(StatusReportsDataSet ds)
	{
		_context.Error.SendTraceTag(926185777u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering UpdateResponse"));
		int index = 0;
		if (ds.Responses.Count != 2 || ds.Responses[0].RowState != DataRowState.Modified || ds.Responses[1].RowState != DataRowState.Deleted)
		{
			if (ds.Responses.Count == 2 && ds.Responses[0].RowState == DataRowState.Deleted && ds.Responses[1].RowState == DataRowState.Modified)
			{
				index = 1;
			}
			else if (ds.Responses.Count > 1)
			{
				_context.Error.AddGeneralErrorTag(947481717u, ULSCat.msoulscat_PS_ProjectStatusReports, "This method does not support multiple Status Report responses", PSErrorID.GeneralRequestInvalidParameter);
				_context.Error.SendTraceTag(926185778u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving UpdateResponse"));
				return;
			}
		}
		StatusReportsDataSet statusReportsDataSet = _context.Dal.Operational.StatusReports.ReadResponses(ds.Responses[index].SR_RESP_SENT_UID.ToString(string.Empty, CultureInfo.InvariantCulture));
		if (statusReportsDataSet.Responses[0].RES_UID != _context.ResId)
		{
			_context.Error.AddGeneralErrorTag(913061743u, ULSCat.msoulscat_PS_ProjectStatusReports, "User is not the owner of this response and cannot update it", PSErrorID.GeneralSecurityAccessDenied);
			_context.Error.SendTraceTag(926185779u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving UpdateResponse"));
			return;
		}
		if (ds.Reports.Count > 1)
		{
			_context.Error.AddGeneralErrorTag(947481718u, ULSCat.msoulscat_PS_ProjectStatusReports, "This method does not support multiple Status Report responses", PSErrorID.GeneralRequestInvalidParameter);
			_context.Error.SendTraceTag(926185780u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving UpdateResponse"));
			return;
		}
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		StatusReportsPreResponseUpdateEventArgs e = new StatusReportsPreResponseUpdateEventArgs(ds);
		e = serverEventManager.StatusReports.FireResponseUpdating(_context, e);
		if (_context.Error.HasErrors)
		{
			_context.Error.SendTraceTag(926185781u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving UpdateResponse"));
			return;
		}
		if (!ds.Reports[0].SR_IS_UNREQUESTED)
		{
			ValidatePeriod(ds.Responses[index], IsNew: false);
		}
		if (_context.Error.HasErrors)
		{
			_context.Error.SendTraceTag(926185782u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving UpdateResponse"));
			return;
		}
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)239, (ProjectEntity)23);
		_context.Dal.Operational.StatusReports.UpdateStatusReportsDataSetToDatabase(ds);
		if (ds.Responses[index].SR_RESP_SUBMIT_STATUS == 3 || ds.Responses[index].SR_RESP_SUBMIT_STATUS == 4)
		{
			SendAlertSubmitResponse(ds.Responses[index].SR_RESP_UID, ResourceSubmitsStatusReportNotificationData.SubmitMode.Updated);
		}
		StatusReportsPostResponseUpdateEventArgs e2 = new StatusReportsPostResponseUpdateEventArgs(ds.Responses[index].SR_RESP_UID);
		serverEventManager.StatusReports.FireResponseUpdated(_context, e2);
		_context.Error.SendTraceTag(926185783u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving UpdateResponse"));
	}

	public StatusReportsDataSet ReadAvailablePeriods(Guid srUid, Guid resUid)
	{
		_context.Error.SendTraceTag(926185784u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering ReadAvailablePeriods"));
		StatusReportsDataSet statusReportsDataSet = _context.Dal.Operational.StatusReports.ReadRequests(srUid.ToString(string.Empty, CultureInfo.InvariantCulture), resUid, 1, 0);
		bool flag = false;
		bool flag2 = false;
		flag = statusReportsDataSet.Reports.Count != 0 && _context.ResId == statusReportsDataSet.Reports[0].SR_MGR_RES_UID;
		if (!flag)
		{
			flag2 = statusReportsDataSet.Reports.Count != 0 && _context.ResId == statusReportsDataSet.Requests[0].SR_REQ_RECEIVER_RES_UID;
		}
		if (flag || flag2)
		{
			_context.Error.SendTraceTag(926185785u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving ReadAvailablePeriods"));
			return GetAvailablePeriods(srUid, resUid);
		}
		_context.Error.AddGeneralErrorTag(913061744u, ULSCat.msoulscat_PS_ProjectStatusReports, "User does not have sufficient priviledges to request this data or there is no data for the specified input", PSErrorID.GeneralSecurityAccessDenied);
		_context.Error.SendTraceTag(926185825u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving ReadAvailablePeriods"));
		return null;
	}

	public DataSet ReadMergedResponses(string csvRespUid)
	{
		_context.Error.SendTraceTag(926185826u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering ReadMergedResponses"));
		DataSet dataSet = _context.Dal.Operational.StatusReports.ReadMergedResponses(csvRespUid, _context.ResId);
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			row["SR_SECTION_TEXT"] = SafeHtmlWrapper.MakeSafe(PSDataTable.GetColumnAsString(row, "SR_SECTION_TEXT"));
		}
		_context.Error.SendTraceTag(926185827u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving ReadMergedResponses"));
		return dataSet;
	}

	public DataSet ReadMatchingResponses(Guid srUid)
	{
		_context.Error.SendTraceTag(926185828u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering ReadMatchingResponses"));
		StatusReportsDataSet statusReportsDataSet = _context.Dal.Operational.StatusReports.ReadRequests(srUid.ToString(string.Empty, CultureInfo.InvariantCulture), _context.ResId, 0, 0);
		if (statusReportsDataSet.Reports[0].SR_MGR_RES_UID != _context.ResId)
		{
			_context.Error.AddGeneralErrorTag(913061746u, ULSCat.msoulscat_PS_ProjectStatusReports, "User does not have sufficient priviledges to call this method", PSErrorID.GeneralSecurityAccessDenied);
			_context.Error.SendTraceTag(926185829u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving ReadMatchingResponses"));
			return null;
		}
		DataSet dataSet = _context.Dal.Operational.StatusReports.ResponseGetMatching(srUid);
		DateTime columnAsDateTime = PSDataTable.GetColumnAsDateTime(dataSet.Tables[0].Rows[0], "SR_RESP_PERIOD_START_DATE");
		DateTime columnAsDateTime2 = PSDataTable.GetColumnAsDateTime(dataSet.Tables[0].Rows[0], "SR_RESP_PERIOD_FINISH_DATE");
		if (dataSet.Tables[2].Rows.Count > 0)
		{
			StatusFreq statusFreq = new StatusFreq(_context.Dal.Operational.StatusReports.ReadRequests(srUid.ToString(string.Empty, CultureInfo.InvariantCulture), _context.ResId, 1, 0).Frequencies);
			ArrayList periodsForDateSpan = statusFreq.GetPeriodsForDateSpan(columnAsDateTime, columnAsDateTime2);
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add(new DataColumn("start", typeof(DateTime)));
			dataTable.Columns.Add(new DataColumn("end", typeof(DateTime)));
			foreach (SrPeriod item in periodsForDateSpan)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow[0] = item.Start;
				dataRow[1] = item.End;
				dataTable.Rows.Add(dataRow);
			}
			dataSet.Tables.Add(dataTable);
		}
		_context.Error.SendTraceTag(926185830u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving ReadMatchingResponses"));
		return dataSet;
	}

	public DataSet ReadUnmatchedResponses(Guid srUid)
	{
		_context.Error.SendTraceTag(926185831u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering ReadUnmatchedResponses"));
		StatusReportsDataSet statusReportsDataSet = _context.Dal.Operational.StatusReports.ReadRequests(srUid.ToString(string.Empty, CultureInfo.InvariantCulture), _context.ResId, 0, 0);
		if (statusReportsDataSet.Reports[0].SR_MGR_RES_UID != _context.ResId)
		{
			_context.Error.AddGeneralErrorTag(947350841u, ULSCat.msoulscat_PS_ProjectStatusReports, "User does not have sufficient priviledges to call this method", PSErrorID.GeneralSecurityAccessDenied);
			_context.Error.SendTraceTag(926185832u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving ReadUnmatchedResponses"));
			return null;
		}
		_context.Error.SendTraceTag(926185833u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving ReadUnmatchedResponses"));
		return _context.Dal.Operational.StatusReports.ResponseGetUnmatched(srUid);
	}

	public void MatchResponses(StatusReportsDataSet dsMatched)
	{
		_context.Error.SendTraceTag(926185834u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering MatchResponses"));
		StringBuilder stringBuilder = new StringBuilder();
		foreach (StatusReportsDataSet.ResponsesRow response in dsMatched.Responses)
		{
			stringBuilder.Append(response.SR_RESP_UID.ToString(string.Empty, CultureInfo.InvariantCulture) + ",");
		}
		string csv = stringBuilder.ToString().Substring(0, stringBuilder.Length - 1);
		if (!PSDataTable.GetColumnAsBoolean(_context.Dal.Operational.StatusReports.IsReportOwner(_context.ResId, csv).Tables[0].Rows[0], "IsOwner"))
		{
			_context.Error.AddGeneralErrorTag(913061748u, ULSCat.msoulscat_PS_ProjectStatusReports, "User does not have sufficient priviledges to read specified responses", PSErrorID.GeneralSecurityAccessDenied);
			_context.Error.SendTraceTag(926185835u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving MatchResponses"));
			return;
		}
		foreach (StatusReportsDataSet.ResponsesRow response2 in dsMatched.Responses)
		{
			ValidatePeriod(response2, IsNew: true);
			if (!_context.Error.HasErrors)
			{
				StatusReportsDataSet statusReportsDataSet = ReadResponses(new Guid[1] { response2.SR_RESP_UID });
				statusReportsDataSet.Responses[0].SR_RESP_PERIOD_START_DATE = response2.SR_RESP_PERIOD_START_DATE;
				statusReportsDataSet.Responses[0].SR_RESP_PERIOD_FINISH_DATE = response2.SR_RESP_PERIOD_FINISH_DATE;
				statusReportsDataSet.Responses[0].SR_RESP_IS_MATCHING = true;
				_context.Dal.Operational.StatusReports.UpdateStatusReportsDataSetToDatabase(statusReportsDataSet);
				continue;
			}
			break;
		}
		_context.Error.SendTraceTag(926185836u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving MatchResponses"));
	}

	public int GetMyOverdueStatusReportsCount()
	{
		_context.Error.SendTraceTag(926185837u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering GetMyOverdueStatusReportsCount"));
		StatusReportsDataSet statusReportsDataSet = ReadArchivePageData();
		DateTime todaysDate = PlatformContextUtility.GetTodaysDate(_context);
		string filterExpression = "(SR_RESP_PERIOD_FINISH_DATE < '" + todaysDate.ToString("d", CultureInfo.InvariantCulture) + "') AND ((SR_RESP_SUBMIT_STATUS = " + 0 + ") OR (SR_RESP_SUBMIT_STATUS = " + 1 + "))";
		DataRow[] array = statusReportsDataSet.Responses.Select(filterExpression);
		_context.Error.SendTraceTag(926185838u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving GetMyOverdueStatusReportsCount"));
		return array.Length;
	}

	public StatusReportsDataSet ReadArchivePageData()
	{
		_context.Error.SendTraceTag(926185839u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering ReadArchivePageData"));
		StatusReportsDataSet statusReportsDataSet = _context.Dal.Operational.StatusReports.ResponseGetLeafResponses(_context.ResId);
		StatusReportsDataSet statusReportsDataSet2 = new StatusReportsDataSet();
		StatusReportsDataSet.ResponsesDataTable responses = statusReportsDataSet2.Responses;
		DateTime todaysDate = PlatformContextUtility.GetTodaysDate(_context);
		foreach (StatusReportsDataSet.ReportsRow report in statusReportsDataSet.Reports)
		{
			if (report.SR_IS_UNREQUESTED)
			{
				continue;
			}
			ArrayList allPeriodsForRes = GetAllPeriodsForRes(report.SR_UID, _context.ResId);
			foreach (SrPeriod item in allPeriodsForRes)
			{
				if (item.End >= todaysDate)
				{
					break;
				}
				bool flag = false;
				if (statusReportsDataSet.Responses.Count > 0)
				{
					foreach (StatusReportsDataSet.ResponsesRow row in statusReportsDataSet.Responses.Rows)
					{
						if (row.SR_RESP_PERIOD_START_DATE == item.Start && row.SR_RESP_PERIOD_FINISH_DATE == item.End)
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag && item.End < todaysDate)
				{
					Guid guid = PSUtility.NewSequentialUid();
					responses.AddResponsesRow(guid, report.SR_UID, _context.ResId, item.Start, item.End, 0, DateTime.MinValue, guid, 0, SR_RESP_IS_MATCHING: true, SR_RESP_IS_NEW_RESPONSE: true);
				}
			}
		}
		statusReportsDataSet.Responses.Merge(responses);
		statusReportsDataSet.Responses.AcceptChanges();
		_context.Error.SendTraceTag(926185840u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving ReadArchivePageData"));
		return statusReportsDataSet;
	}

	public DataSet ReadDefaultSections()
	{
		_context.Error.SendTraceTag(926185841u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering ReadDefaultSections"));
		DataSet result = _context.Dal.Operational.StatusReports.ReadDefaultSections(_context.ContextInfo.LanguageCulture.LCID);
		_context.Error.SendTraceTag(926185842u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving ReadDefaultSections"));
		return result;
	}

	public DataSet ReadMiscResponses()
	{
		_context.Error.SendTraceTag(926185843u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering ReadMiscResponses"));
		DataSet result = _context.Dal.Operational.StatusReports.ResponseGetMisc(_context.ResId);
		_context.Error.SendTraceTag(926185844u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving ReadMiscResponses"));
		return result;
	}

	public void DisableUserData(Guid[] resUid)
	{
		_context.Dal.Operational.StatusReports.DisableUserData(PSDBUtility.GuidArrayToCommaDelimitedString(resUid));
	}

	public Security GetSecurityWorkerObject()
	{
		if (_securityWorkerObject == null)
		{
			_securityWorkerObject = new Security(_context);
		}
		return _securityWorkerObject;
	}

	private ArrayList GetAllPeriodsForRes(Guid srUid, Guid resUid)
	{
		if (resUid == Guid.Empty)
		{
			resUid = _context.ResId;
		}
		StatusFreq statusFreq = new StatusFreq(_context.Dal.Operational.StatusReports.FrequencyGetAllForSr(srUid).Tables[0]);
		ArrayList allPeriods = statusFreq.GetAllPeriods();
		DateTime columnAsDateTime = PSDataTable.GetColumnAsDateTime(_context.Dal.Operational.StatusReports.GetRequestCreatedDate(srUid, resUid).Tables[0].Rows[0], "CREATED_DATE");
		ArrayList arrayList = new ArrayList();
		foreach (SrPeriod item in allPeriods)
		{
			if (item.End >= columnAsDateTime)
			{
				arrayList.Add(item);
			}
		}
		return arrayList;
	}

	private StatusReportsDataSet GetAvailablePeriods(Guid srUid, Guid resUid)
	{
		ArrayList allPeriodsForRes = GetAllPeriodsForRes(srUid, resUid);
		StatusReportsDataSet statusReportsDataSet = _context.Dal.Operational.StatusReports.ResponseGetAllForSrRes(srUid, resUid);
		foreach (StatusReportsDataSet.ResponsesRow response in statusReportsDataSet.Responses)
		{
			allPeriodsForRes.Remove(new SrPeriod(response.SR_RESP_PERIOD_START_DATE.Ticks, response.SR_RESP_PERIOD_FINISH_DATE.Ticks));
		}
		statusReportsDataSet = new StatusReportsDataSet();
		foreach (SrPeriod item in allPeriodsForRes)
		{
			statusReportsDataSet.Periods.AddPeriodsRow(item.Start, item.End);
		}
		return statusReportsDataSet;
	}

	private void ValidatePeriod(StatusReportsDataSet.ResponsesRow response, bool IsNew)
	{
		StatusFreq statusFreq = new StatusFreq(_context.Dal.Operational.StatusReports.FrequencyGetAllForSr(response.SR_UID).Tables[0]);
		SrPeriod srPeriod = new SrPeriod(response.SR_RESP_PERIOD_START_DATE.Ticks, response.SR_RESP_PERIOD_FINISH_DATE.Ticks);
		ArrayList allPeriods = statusFreq.GetAllPeriods();
		if (allPeriods.BinarySearch(srPeriod) < 0)
		{
			_context.Error.AddGeneralErrorTag(880425323u, ULSCat.msoulscat_PS_ProjectStatusReports, "StatusReports", PSErrorID.StatusReportsPeriodUnmatched);
		}
		else
		{
			if (!IsNew)
			{
				return;
			}
			StatusReportsDataSet statusReportsDataSet = _context.Dal.Operational.StatusReports.ResponseGetAllForSrRes(response.SR_UID, response.RES_UID);
			foreach (StatusReportsDataSet.ResponsesRow response2 in statusReportsDataSet.Responses)
			{
				if (srPeriod.Start == response2.SR_RESP_PERIOD_START_DATE && srPeriod.End == response2.SR_RESP_PERIOD_FINISH_DATE)
				{
					_context.Error.AddGeneralErrorTag(880425324u, ULSCat.msoulscat_PS_ProjectStatusReports, "StatusReports", PSErrorID.StatusReportsPeriodUnavailable);
					break;
				}
			}
		}
	}

	private DateTime GetDueDate(Guid srUid, Guid resUid)
	{
		DateTime result = DateTime.MinValue;
		DateTime todaysDate = PlatformContextUtility.GetTodaysDate(_context);
		StatusReportsDataSet availablePeriods = GetAvailablePeriods(srUid, resUid);
		foreach (StatusReportsDataSet.PeriodsRow period in availablePeriods.Periods)
		{
			if (period.End >= todaysDate)
			{
				result = period.End;
				break;
			}
		}
		return result;
	}

	private DateTime GetDueDate(StatusFreq sfreq)
	{
		DateTime result = DateTime.MinValue;
		DateTime todaysDate = PlatformContextUtility.GetTodaysDate(_context);
		ArrayList allPeriods = sfreq.GetAllPeriods();
		foreach (SrPeriod item in allPeriods)
		{
			if (item.End >= todaysDate)
			{
				result = item.End;
				break;
			}
		}
		return result;
	}

	private StatusReportsDataSet ReadSentRequests()
	{
		return _context.Dal.Operational.StatusReports.ReportGetActiveForMgrUid(_context.ResId);
	}

	private StatusReportsDataSet ReadReceivedRequests()
	{
		StatusReportsDataSet statusReportsDataSet = _context.Dal.Operational.StatusReports.RequestGetActiveForResUid(_context.ResId);
		foreach (StatusReportsDataSet.RequestsRow request in statusReportsDataSet.Requests)
		{
			request.SR_REQ_DUE_DATE = GetDueDate(request.SR_UID, request.SR_REQ_RECEIVER_RES_UID);
			if (request.SR_REQ_DUE_DATE == DateTime.MinValue)
			{
				request.Delete();
			}
		}
		statusReportsDataSet.Requests.AcceptChanges();
		return statusReportsDataSet;
	}

	private void SendAlertSubmitResponse(Guid respUid, ResourceSubmitsStatusReportNotificationData.SubmitMode submitMode)
	{
		StatusReportsDataSet statusReportsDataSet = _context.Dal.Operational.StatusReports.ReadResponses(respUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		string sR_NAME = statusReportsDataSet.Reports[0].SR_NAME;
		string managerName = (statusReportsDataSet.Reports[0].SR_IS_UNREQUESTED ? string.Empty : statusReportsDataSet.Reports[0].RES_NAME);
		DateTime sR_RESP_PERIOD_FINISH_DATE = statusReportsDataSet.Responses[0].SR_RESP_PERIOD_FINISH_DATE;
		ResourceDataSet resourceDataSet = _context.Dal.Resource.ReadMatchingResourceInfo(_context.ResId, string.Empty);
		string columnAsString = PSDataTable.GetColumnAsString(resourceDataSet.Resources[0], "RES_NAME");
		Guid[] array = new Guid[statusReportsDataSet.Distribution.Count];
		for (int i = 0; i < statusReportsDataSet.Distribution.Count; i++)
		{
			ref Guid reference = ref array[i];
			reference = statusReportsDataSet.Distribution[i].SR_DISTR_RECIP_RES_UID;
		}
		List<NotificationData> listOfNotifications = ResourceSubmitsStatusReportNotificationData.GetListOfNotifications(_context, null, columnAsString, managerName, sR_NAME, sR_RESP_PERIOD_FINISH_DATE, array, submitMode);
		Notifications notifications = new Notifications(_context);
		notifications.SendNotifications(listOfNotifications, applySubscriptionMatching: true);
	}

	public void DeleteStatusReportsOlderThan(DateTime olderThanDate)
	{
		_context.Error.SendTraceTag(926185845u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Entering DeleteStatusReportsOlderThan"));
		ServerEventManager serverEventManager = ServerEventManager.GetServerEventManager(_context);
		StatusReportPreDeleteEventArgs e = new StatusReportPreDeleteEventArgs();
		e.olderThanDate = olderThanDate;
		e = serverEventManager.Admin.FireStatusReportsDeleting(_context, e);
		if (_context.Error.HasErrors)
		{
			_context.Error.SendTraceTag(926185846u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving DeleteStatusReportsOlderThan"));
			return;
		}
		AuditLogger.LogAudit(_context, (SharePointAuditOperation)239, (ProjectEntity)23);
		_context.Dal.Operational.Statusing.DeleteStatusReportsOlderThan(olderThanDate);
		StatusReportPostDeleteEventArgs e2 = new StatusReportPostDeleteEventArgs();
		e2.olderThanDate = olderThanDate;
		serverEventManager.Admin.FireStatusReportsDeleted(_context, e2);
		_context.Error.SendTraceTag(926185847u, ULSCat.msoulscat_PS_ProjectStatusReports, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Leaving DeleteStatusReportsOlderThan"));
	}

	public DataSet ReadUsersForStatusReports()
	{
		DataSet dataSet = _context.Dal.Resource.ReadResourcesForResPicker(3, Guid.Empty, "%");
		for (int num = dataSet.Tables[0].Columns.Count - 1; num >= 0; num--)
		{
			DataColumn dataColumn = dataSet.Tables[0].Columns[num];
			if (dataColumn.ColumnName != "RES_UID" && dataColumn.ColumnName != "RES_NAME")
			{
				dataSet.Tables[0].Columns.Remove(dataColumn);
				break;
			}
		}
		dataSet.AcceptChanges();
		return dataSet;
	}
}
