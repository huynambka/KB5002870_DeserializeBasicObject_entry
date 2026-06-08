using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.ReportingLayer;

[Serializable]
internal class RefreshStorageData
{
	private Guid m_epmRefreshTrackingUid;

	private Guid m_wssRefreshTrackingUid;

	private Guid m_timesheetRefreshTrackingUid;

	private RefreshEpmStage m_epmStage;

	private RefreshWssStage m_wssStage;

	private RefreshTimesheetStage m_timesheetStage;

	private bool m_errorOccuredInEpm;

	private bool m_errorOccuredInWss;

	private bool m_errorOccuredInTimesheet;

	private bool m_duplicateMessageExists;

	internal Guid EpmRefreshTrackingUid => m_epmRefreshTrackingUid;

	internal Guid WssRefreshTrackingUid => m_wssRefreshTrackingUid;

	internal Guid TimesheetRefreshTrackingUid => m_timesheetRefreshTrackingUid;

	internal RefreshEpmStage EpmStage
	{
		get
		{
			return m_epmStage;
		}
		set
		{
			m_epmStage = value;
		}
	}

	internal RefreshWssStage WssStage
	{
		get
		{
			return m_wssStage;
		}
		set
		{
			m_wssStage = value;
		}
	}

	internal RefreshTimesheetStage TimesheetStage
	{
		get
		{
			return m_timesheetStage;
		}
		set
		{
			m_timesheetStage = value;
		}
	}

	internal bool DuplicateMessagePosted
	{
		get
		{
			return m_duplicateMessageExists;
		}
		set
		{
			if (!m_duplicateMessageExists)
			{
				m_duplicateMessageExists = value;
			}
		}
	}

	internal bool ErrorOccuredInEpm
	{
		get
		{
			return m_errorOccuredInEpm;
		}
		set
		{
			m_errorOccuredInEpm = value;
		}
	}

	internal bool ErrorOccuredInWss
	{
		get
		{
			return m_errorOccuredInWss;
		}
		set
		{
			m_errorOccuredInWss = value;
		}
	}

	internal bool ErrorOccuredInTimesheet
	{
		get
		{
			return m_errorOccuredInTimesheet;
		}
		set
		{
			m_errorOccuredInTimesheet = value;
		}
	}

	internal RefreshStorageData()
	{
		SetNewEpmRefreshTrackingUid();
		SetNewWssRefreshTrackingUid();
		SetNewTimesheetRefreshTrackingUid();
		m_epmStage = RefreshEpmStage.Starting;
		m_wssStage = RefreshWssStage.Starting;
		m_timesheetStage = RefreshTimesheetStage.Starting;
	}

	internal void SetNewEpmRefreshTrackingUid()
	{
		m_epmRefreshTrackingUid = PSUtility.NewSequentialUid();
	}

	internal void SetNewWssRefreshTrackingUid()
	{
		m_wssRefreshTrackingUid = PSUtility.NewSequentialUid();
	}

	internal void SetNewTimesheetRefreshTrackingUid()
	{
		m_timesheetRefreshTrackingUid = PSUtility.NewSequentialUid();
	}

	internal bool ErrorOccured()
	{
		if (!ErrorOccuredInEpm && !ErrorOccuredInWss)
		{
			return ErrorOccuredInTimesheet;
		}
		return true;
	}
}
