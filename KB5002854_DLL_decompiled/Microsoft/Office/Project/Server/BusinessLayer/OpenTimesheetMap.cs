using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class OpenTimesheetMap
{
	private struct OpenRange
	{
		public DateTime start;

		public DateTime end;

		public OpenRange(DateTime start, DateTime end)
		{
			this.start = start;
			this.end = end;
		}
	}

	private IPlatformContext _context;

	private DAL _dal;

	private bool _allOpen;

	private TimesheetListDataSet _ds;

	private List<OpenRange> _openRanges;

	private bool _lockFuture;

	public OpenTimesheetMap(IPlatformContext context, DateTime startDate, DateTime finishDate, StatusingSettingsDataSet stSettingsDS)
	{
		_context = context;
		_dal = context.Dal;
		_lockFuture = stSettingsDS != null && stSettingsDS.StatusingSettings.Count > 0 && (stSettingsDS.StatusingSettings[0].IsWADMIN_TS_IS_FUTURE_REP_ALLOWEDNull() || !stSettingsDS.StatusingSettings[0].WADMIN_TS_IS_FUTURE_REP_ALLOWED);
		if (stSettingsDS == null || stSettingsDS.StatusingSettings.Count == 0 || !stSettingsDS.StatusingSettings[0].WADMIN_TS_TIED_MODE)
		{
			_allOpen = true;
			return;
		}
		_ds = _dal.Operational.Timesheet.ReadTimeSheetsBetweenDates(_context.ResId, startDate, finishDate, 32);
		if (_ds.Timesheets.Rows.Count == 0)
		{
			_allOpen = true;
		}
		_openRanges = new List<OpenRange>();
		OpenRange item = new OpenRange(DateTime.MinValue, DateTime.MaxValue);
		foreach (DataRow timesheet in _ds.Timesheets)
		{
			DateTime start = (DateTime)timesheet["WPRD_START_DATE"];
			DateTime dateTime = (DateTime)timesheet["WPRD_FINISH_DATE"];
			if ((byte)timesheet["WPRD_STATE_ENUM"] == 0)
			{
				if (item.start == DateTime.MinValue)
				{
					item.start = start;
				}
				item.end = dateTime.AddSeconds(1.0);
			}
			else if (item.start != DateTime.MinValue)
			{
				_openRanges.Add(item);
				item = new OpenRange(DateTime.MinValue, DateTime.MaxValue);
			}
		}
		if (item.start != DateTime.MinValue)
		{
			_openRanges.Add(item);
		}
	}

	public bool IsOpen(DateTime startDate, DateTime finishDate)
	{
		if (_allOpen)
		{
			return true;
		}
		if (_lockFuture && startDate > PlatformContextUtility.GetCurrentDateTime(_context))
		{
			return false;
		}
		foreach (OpenRange openRange in _openRanges)
		{
			if (openRange.start <= startDate && openRange.end >= finishDate)
			{
				return true;
			}
		}
		return false;
	}
}
