using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Contours;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Scheduling;

namespace Microsoft.Office.Project.DataEdit.Engagements;

[Serializable]
internal class EngagementVersion
{
	private uint _startDatePropId;

	private uint _finishDatePropId;

	private uint _maxUnitsPropId;

	private uint _workPropId;

	private uint _contourPropId;

	private uint _segmentsPropId;

	private uint _revisionCounterPropId;

	private uint _customContourPropId;

	private EngagementDataType _dataType;

	private ContourConst.ExceptionType _exceptionType;

	private DateTime _startDate;

	private DateTime _finishDate;

	private double _maxUnits;

	private double _work;

	private CturWork _contour;

	private List<EngagementSegment> _segments;

	private EngagementNode _engagement;

	private int _revisionCounter;

	private ContourExceptions _exceptions;

	private bool? isCustomContour;

	private bool _contourIsBuilt;

	internal EngagementDataType DataType => _dataType;

	internal ContourConst.ExceptionType ExceptionType => _exceptionType;

	internal DateTime StartDate
	{
		get
		{
			return _startDate;
		}
		set
		{
			_engagement.SetInternal(_startDatePropId, ref _startDate, value);
		}
	}

	internal DateTime FinishDate
	{
		get
		{
			return _finishDate;
		}
		set
		{
			_engagement.SetInternal(_finishDatePropId, ref _finishDate, value);
		}
	}

	internal double MaxUnits
	{
		get
		{
			return _maxUnits;
		}
		set
		{
			_engagement.SetInternal(_maxUnitsPropId, ref _maxUnits, value);
		}
	}

	internal double Work
	{
		get
		{
			return _work;
		}
		set
		{
			_engagement.SetInternal(_workPropId, ref _work, value);
		}
	}

	internal CturWork Contour
	{
		get
		{
			if (!_contourIsBuilt)
			{
				SegmentsToContour();
			}
			return _contour;
		}
		set
		{
			if (value != _contour)
			{
				_engagement.SetDirty((int)_contourPropId, fset: true);
				_contour = value;
				_contourIsBuilt = true;
			}
		}
	}

	internal List<EngagementSegment> Segments
	{
		get
		{
			return _segments;
		}
		set
		{
			if (value != _segments)
			{
				_engagement.SetDirty((int)_segmentsPropId, fset: true);
				_segments = value;
			}
		}
	}

	internal bool CustomContour
	{
		get
		{
			if (!isCustomContour.HasValue)
			{
				SegmentsToContour();
				CheckCustomContourFlag();
			}
			return isCustomContour.Value;
		}
		set
		{
			_engagement.SetDirty((int)_customContourPropId, fset: true);
			isCustomContour = value;
		}
	}

	internal int RevisionCounter
	{
		get
		{
			return _revisionCounter;
		}
		set
		{
			_engagement.SetInternal(_revisionCounterPropId, ref _revisionCounter, value);
		}
	}

	internal ContourExceptions Exceptions
	{
		get
		{
			return _exceptions;
		}
		set
		{
			_exceptions = value;
		}
	}

	internal EngagementVersion(EngagementNode engagement, EngagementDataType version, DateTime startDate, DateTime finishDate, double maxUnits, double work, CturWork contour, List<EngagementSegment> segments, int revisionCounter)
		: this(engagement, version)
	{
		_startDate = startDate;
		_finishDate = finishDate;
		_maxUnits = maxUnits;
		_work = work;
		_contourIsBuilt = contour != null;
		_contour = ((contour != null) ? contour : new CturWork());
		_segments = ((segments != null) ? segments : new List<EngagementSegment>());
		_revisionCounter = revisionCounter;
	}

	internal EngagementVersion(EngagementNode engagement, EngagementDataType version)
	{
		_engagement = engagement;
		isCustomContour = null;
		switch (version)
		{
		case EngagementDataType.Draft:
			_startDatePropId = 17u;
			_finishDatePropId = 18u;
			_maxUnitsPropId = 19u;
			_workPropId = 20u;
			_contourPropId = 33u;
			_segmentsPropId = 33u;
			_revisionCounterPropId = 30u;
			_customContourPropId = 36u;
			_dataType = EngagementDataType.Draft;
			_exceptionType = ContourConst.ExceptionType.s_exception_type_engagement_draft;
			break;
		case EngagementDataType.Proposed:
			_startDatePropId = 21u;
			_finishDatePropId = 22u;
			_maxUnitsPropId = 23u;
			_workPropId = 24u;
			_contourPropId = 34u;
			_segmentsPropId = 34u;
			_revisionCounterPropId = 31u;
			_customContourPropId = 37u;
			_dataType = EngagementDataType.Proposed;
			_exceptionType = ContourConst.ExceptionType.s_exception_type_engagement_proposed;
			break;
		case EngagementDataType.Committed:
			_startDatePropId = 25u;
			_finishDatePropId = 26u;
			_maxUnitsPropId = 27u;
			_workPropId = 28u;
			_segmentsPropId = 35u;
			_contourPropId = 35u;
			_revisionCounterPropId = 32u;
			_customContourPropId = 38u;
			_dataType = EngagementDataType.Committed;
			_exceptionType = ContourConst.ExceptionType.s_exception_type_engagement_committed;
			break;
		}
		Clear();
	}

	internal void Clear()
	{
		_startDate = WinConst.s_bad_date;
		_finishDate = WinConst.s_bad_date;
		_maxUnits = 10000.0;
		_work = WinConst.s_zero_work;
		_contour = new CturWork();
		_segments = new List<EngagementSegment>();
		_revisionCounter = 0;
		_exceptions = new ContourExceptions();
	}

	internal object GetPeriodEngagementWork(DateTime dtStart, DateTime dtEnd)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if (Contour == null)
		{
			return null;
		}
		if (dtStart > FinishDate || dtEnd < StartDate)
		{
			return -1E-06;
		}
		if (dtStart < StartDate)
		{
			dtStart = StartDate;
		}
		if (dtEnd > FinishDate)
		{
			dtEnd = FinishDate;
		}
		RelTime timeStart_ = _engagement.CalendarFunctionality.WorkTimeBetween(StartDate, dtStart, Exceptions);
		RelTime timeEnd_ = _engagement.CalendarFunctionality.WorkTimeBetween(StartDate, dtEnd, Exceptions);
		return Contour.GetValueBetween(timeStart_, timeEnd_, WinConst.s_zero_duration);
	}

	internal object GetPeriodEngagementUnits(DateTime dtStart, DateTime dtEnd)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		if (Contour == null)
		{
			return null;
		}
		if (dtStart > FinishDate || dtEnd < StartDate)
		{
			return -1.0;
		}
		if (dtStart < StartDate)
		{
			dtStart = StartDate;
		}
		if (dtEnd > FinishDate)
		{
			dtEnd = FinishDate;
		}
		RelTime timeStart_ = _engagement.CalendarFunctionality.WorkTimeBetween(StartDate, dtStart, Exceptions);
		RelTime timeEnd_ = _engagement.CalendarFunctionality.WorkTimeBetween(StartDate, dtEnd, Exceptions);
		return Contour.GetMaxUnitsLoadBetween(timeStart_, timeEnd_);
	}

	internal RelTime GetDuration()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return _engagement.CalendarFunctionality.WorkTimeBetween(StartDate, FinishDate, Exceptions);
	}

	private void ScalarUpdated()
	{
		ScalarsToContour();
		ContourToSegments();
		CheckCustomContourFlag();
	}

	private void ContourUpdated()
	{
		ContourToSegments();
		ContourToScalars();
		CheckCustomContourFlag();
	}

	private void CheckCustomContourFlag()
	{
		CustomContour = ((Int64Contour)Contour).SegmentCount > 1;
	}

	internal void ImportSegmentsFrom(EngagementVersion copyFrom)
	{
		_segments = copyFrom.Segments.Select((EngagementSegment seg) => (EngagementSegment)seg.Clone()).ToList();
		SegmentsToContour();
		ContourToScalars();
	}

	internal void ImportContourFrom(EngagementVersion copyFrom)
	{
		_contour = copyFrom.Contour.Clone();
		ContourToSegments();
		ContourToScalars();
	}

	internal void ScalarsToContour()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		List<Int64ContourSegment> list = new List<Int64ContourSegment>();
		Exceptions.ClearExcepions();
		RelTime duration = GetDuration();
		list.Add(new Int64ContourSegment(RelTime.op_Implicit(0), duration, (long)Work, MaxUnits * 16.0));
		CturWork contour = new CturWork(list.ToArray(), StartDate, FinishDate);
		Contour = contour;
		LimitExceptionsToScalarBoundaries();
	}

	internal void ContourToScalars()
	{
		StartDate = ((Int64Contour)Contour).startDate;
		FinishDate = ((Int64Contour)Contour).finishDate;
		Work = Contour.TotalValue;
		MaxUnits = CommonFunc.ComputeUnitsFromLoad(Contour.MaxLoad);
		LimitExceptionsToScalarBoundaries();
	}

	private void LimitExceptionsToScalarBoundaries()
	{
		Exceptions.RemoveExceptionsBetween(WinConst.s_min_date, StartDate);
		Exceptions.RemoveExceptionsBetween(FinishDate, WinConst.s_max_date);
	}

	internal void ContourToSegments()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		Segments.Clear();
		for (int i = 0; i < ((Int64Contour)Contour).SegmentCount; i++)
		{
			Int64ContourSegment val = ((Int64Contour)Contour).Segment(i);
			RelTime segStart = val.SegStart;
			RelTime segEnd = val.SegEnd;
			DateTime dateEnd = _engagement.CalendarFunctionality.GetDateEnd(_engagement, ((Int64Contour)Contour).startDate, segStart, Exceptions);
			dateEnd = _engagement.CalendarFunctionality.GetNextStartDate(dateEnd, Exceptions);
			DateTime dateEnd2 = _engagement.CalendarFunctionality.GetDateEnd(_engagement, ((Int64Contour)Contour).startDate, segEnd, Exceptions);
			dateEnd2 = _engagement.CalendarFunctionality.GetPrevFinishDate(dateEnd2, Exceptions);
			double segValue = val.SegValue;
			double units = val.Units;
			EngagementSegment item = new EngagementSegment(dateEnd, dateEnd2, units, segValue);
			Segments.Add(item);
		}
	}

	internal void SegmentsToContour()
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		_contourIsBuilt = true;
		_contour.ClearContour();
		Exceptions.ClearExcepions();
		_engagement.CalendarFunctionality.SetUseCache(useCache: true);
		if (Segments.Count == 0)
		{
			return;
		}
		DateTime dateTime = Segments.Select((EngagementSegment row) => row.Start).Min();
		DateTime finishDate = Segments.Select((EngagementSegment row) => row.Finish).Max();
		foreach (EngagementSegment segment in Segments)
		{
			CreateExceptionIfRequired(segment.Start, segment.Finish, segment.Work);
			RelTime timeStart = _engagement.CalendarFunctionality.WorkTimeBetween(dateTime, segment.Start, Exceptions);
			RelTime timeEnd = _engagement.CalendarFunctionality.WorkTimeBetween(dateTime, segment.Finish, Exceptions);
			_contour.SetValueBetween(timeStart, timeEnd, segment.Work);
		}
		((Int64Contour)_contour).startDate = dateTime;
		((Int64Contour)_contour).finishDate = finishDate;
		_contour.CollapseContour(delegate(RelTime durStart, RelTime durFinish)
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			DateTime dateEnd = _engagement.CalendarFunctionality.GetDateEnd(_engagement, ((Int64Contour)_contour).startDate, durStart, Exceptions);
			DateTime dateEnd2 = _engagement.CalendarFunctionality.GetDateEnd(_engagement, ((Int64Contour)_contour).startDate, durFinish, Exceptions);
			return _engagement.CalendarFunctionality != null && ((CalendarFunctionality)_engagement.CalendarFunctionality).WorkTimeBetween(dateEnd, dateEnd2) == RelTime.Zero;
		});
		_engagement.CalendarFunctionality.SetUseCache(useCache: false);
		StartDate = dateTime;
		FinishDate = finishDate;
	}

	private void CreateException(DateTime dtStart, DateTime dtEnd)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		Exceptions.AddException(dtStart, dtEnd);
		CturWork contour = Contour;
		DateTime startDate = StartDate;
		DateTime finishDate = FinishDate;
		if ((startDate <= dtStart && dtStart < finishDate) || (startDate < dtEnd && dtEnd <= finishDate))
		{
			DateTime dateTime = CommonFunc.Max(dtStart, startDate);
			DateTime dateTime2 = CommonFunc.Min(dtEnd, finishDate);
			if (dateTime2 > dateTime && contour != null)
			{
				RelTime val = ((!(dateTime <= startDate)) ? _engagement.CalendarFunctionality.WorkTimeBetween(startDate, dateTime, Exceptions) : RelTime.Zero);
				RelTime timeEnd = val + new RelTime(dateTime2 - dateTime);
				contour?.InsertValue(val, timeEnd, 0.0, (ContourSegmentFlags)0);
			}
		}
		else if (dtEnd <= startDate)
		{
			RelTime timeEnd2 = new RelTime(dtEnd - dtStart) + ((CalendarFunctionality)_engagement.CalendarFunctionality).WorkTimeBetween(dtEnd, startDate);
			StartDate = dtStart;
			contour?.InsertValue(RelTime.Zero, timeEnd2, 0.0, (ContourSegmentFlags)0);
		}
	}

	internal bool CreateExceptionIfRequired(DateTime dtStart, DateTime dtEnd, double work)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (work == 0.0)
		{
			return false;
		}
		RelTime val = _engagement.CalendarFunctionality.WorkTimeBetween(dtStart, dtEnd, Exceptions);
		if (val != RelTime.Zero)
		{
			return false;
		}
		DayInfo defaultDay = ((CalendarFunctionality)_engagement.CalendarFunctionality.StandardCalendar.calInfo).GetDefaultDay();
		if (dtEnd.TimeOfDay == new TimeSpan(0, 0, 0))
		{
			dtEnd = dtEnd.Subtract(new TimeSpan(0, 0, 1));
		}
		DateTime dateTime = dtStart.Date;
		while (dateTime.Date <= dtEnd.Date)
		{
			for (int i = 0; i < defaultDay.ShiftCount; i++)
			{
				short shiftStart = defaultDay.GetShift(i).ShiftStart;
				short shiftEnd = defaultDay.GetShift(i).ShiftEnd;
				if (shiftEnd == WinConst.s_mins_per_day)
				{
					CreateException(dateTime.AddMinutes(shiftStart), dateTime.AddDays(1.0));
				}
				else
				{
					CreateException(dateTime.AddMinutes(shiftStart), dateTime.AddMinutes(shiftEnd));
				}
			}
			dateTime = dateTime.AddDays(1.0);
		}
		return true;
	}

	internal void SetStartDate(DateTime newStartDate)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		RelTime duration = GetDuration();
		newStartDate = _engagement.CalendarFunctionality.GetNextStartDate(newStartDate, Exceptions);
		DateTime dateEnd = ((CalendarFunctionality)_engagement.CalendarFunctionality).GetDateEnd(newStartDate, duration);
		StartDate = newStartDate;
		FinishDate = dateEnd;
		double work = CommonFunc.ComputeWork(GetDuration(), MaxUnits);
		Work = work;
		ScalarUpdated();
	}

	internal int SetFinishDate(DateTime newFinishDate)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		newFinishDate = _engagement.CalendarFunctionality.GetPrevFinishDate(newFinishDate, Exceptions);
		if (newFinishDate < StartDate)
		{
			return 134234119;
		}
		if (StartDate == DateTime.MinValue)
		{
			return 134234126;
		}
		FinishDate = newFinishDate;
		double work = CommonFunc.ComputeWork(GetDuration(), MaxUnits);
		Work = work;
		ScalarUpdated();
		return 0;
	}

	internal void SetMaxUnits(double newMaxUnits)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		RelTime duration = GetDuration();
		double work = CommonFunc.ComputeWork(duration, newMaxUnits);
		MaxUnits = newMaxUnits;
		Work = work;
		ScalarUpdated();
	}

	internal void SetWork(double newWork)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		RelTime duration = GetDuration();
		double maxUnits = CommonFunc.ComputeUnits(newWork, duration, relativeDuration: true);
		Work = newWork;
		MaxUnits = maxUnits;
		ScalarUpdated();
	}

	internal int SetPeriodWork(DateTime dtStart, DateTime dtEnd, double work)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		if (Contour == null)
		{
			return 134217740;
		}
		CreateExceptionIfRequired(dtStart, dtEnd, work);
		dtStart = _engagement.CalendarFunctionality.GetNextStartDate(dtStart, Exceptions);
		dtEnd = _engagement.CalendarFunctionality.GetPrevFinishDate(dtEnd, Exceptions);
		if (((Int64Contour)Contour).SegmentCount == 0)
		{
			Contour.SetValueBetween(RelTime.op_Implicit(0), _engagement.CalendarFunctionality.WorkTimeBetween(dtStart, dtEnd, Exceptions), work);
			((Int64Contour)Contour).startDate = dtStart;
			((Int64Contour)Contour).finishDate = dtEnd;
		}
		else
		{
			DateTime startDate = StartDate;
			DateTime finishDate = FinishDate;
			if (dtStart < startDate && startDate < dtEnd)
			{
				dtStart = startDate;
			}
			if (dtStart < finishDate && finishDate < dtEnd)
			{
				dtEnd = finishDate;
			}
			RelTime timeStart;
			RelTime timeEnd;
			if (dtStart >= startDate)
			{
				timeStart = _engagement.CalendarFunctionality.WorkTimeBetween(startDate, dtStart, Exceptions);
				timeEnd = _engagement.CalendarFunctionality.WorkTimeBetween(startDate, dtEnd, Exceptions);
			}
			else
			{
				timeStart = WinConst.s_zero_duration;
				timeEnd = _engagement.CalendarFunctionality.WorkTimeBetween(dtStart, dtEnd, Exceptions);
				RelTime timeEnd2 = _engagement.CalendarFunctionality.WorkTimeBetween(dtStart, startDate, Exceptions);
				Contour.InsertValue(WinConst.s_zero_duration, timeEnd2, WinConst.s_zero_work, (ContourSegmentFlags)0);
			}
			Contour.SetValueBetween(timeStart, timeEnd, work);
			((Int64Contour)Contour).startDate = new DateTime(Math.Min(dtStart.Ticks, startDate.Ticks));
			((Int64Contour)Contour).finishDate = new DateTime(Math.Max(dtEnd.Ticks, finishDate.Ticks));
		}
		ContourUpdated();
		return 0;
	}

	internal int SetPeriodUnits(DateTime dtStart, DateTime dtEnd, double units)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		RelTime val = _engagement.CalendarFunctionality.WorkTimeBetween(dtStart, dtEnd, Exceptions);
		if (((RelTime)(ref val)).IsZero)
		{
			DateTime dateTime = dtStart.Date;
			while (dateTime < dtEnd)
			{
				DayInfo standardWeekDayInfo = ((BasicCalendar)_engagement.CalendarFunctionality).GetStandardWeekDayInfo((int)dateTime.DayOfWeek, true);
				val += ((standardWeekDayInfo == null) ? RelTime.Zero : RelTime.FromMinutes((int)standardWeekDayInfo.TotalWork));
				dateTime = dateTime.AddDays(1.0);
			}
			if (((RelTime)(ref val)).IsZero)
			{
				DayInfo defaultDay = ((CalendarFunctionality)_engagement.CalendarFunctionality.StandardCalendar.calInfo).GetDefaultDay();
				DateTime dateTime2 = dtStart.Date;
				while (dateTime2 < dtEnd)
				{
					val += ((defaultDay == null) ? RelTime.Zero : RelTime.FromMinutes((int)defaultDay.TotalWork));
					dateTime2 = dateTime2.AddDays(1.0);
				}
			}
		}
		double work = (double)((RelTime)(ref val)).ToWork() * units;
		return SetPeriodWork(dtStart, dtEnd, work);
	}
}
