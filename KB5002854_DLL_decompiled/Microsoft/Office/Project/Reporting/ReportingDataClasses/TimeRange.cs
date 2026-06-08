using System;

namespace Microsoft.Office.Project.Reporting.ReportingDataClasses;

internal class TimeRange
{
	public const int IntervalLengthMinutesMinutes = 1;

	public const int IntervalLengthMinutesHour = 60;

	public const int IntervalLengthMinutesDay = 1440;

	private DateTime m_dtStart;

	private DateTime m_dtEnd;

	private int m_nIntervalLengthMinutes;

	public DateTime Start => m_dtStart;

	public DateTime End => m_dtEnd;

	public TimeSpan Size => End - Start;

	public TimeRange(DateTime dtStart, DateTime dtEnd, int nIntervalLengthMinutes)
	{
		switch (nIntervalLengthMinutes)
		{
		case 1440:
			m_dtStart = new DateTime(dtStart.Year, dtStart.Month, dtStart.Day);
			m_dtEnd = new DateTime(dtEnd.Year, dtEnd.Month, dtEnd.Day);
			break;
		case 60:
			m_dtStart = new DateTime(dtStart.Year, dtStart.Month, dtStart.Day, dtStart.Hour, 0, 0);
			m_dtEnd = new DateTime(dtEnd.Year, dtEnd.Month, dtEnd.Day, dtEnd.Hour, 0, 0);
			break;
		case 1:
			m_dtStart = new DateTime(dtStart.Year, dtStart.Month, dtStart.Day, dtStart.Hour, dtStart.Minute, 0);
			m_dtEnd = new DateTime(dtEnd.Year, dtEnd.Month, dtEnd.Day, dtEnd.Hour, dtEnd.Minute, 0);
			break;
		default:
			throw new ArgumentException("Attempt to create TimeRange with an invalid time unit. nIntervalLengthMinutes = " + nIntervalLengthMinutes);
		}
		m_nIntervalLengthMinutes = nIntervalLengthMinutes;
	}

	public int GetStartRange(TimeRange tr, out TimeRange startRange)
	{
		DateTime dateTime = ((Start <= tr.Start) ? Start : tr.Start);
		DateTime dateTime2 = ((Start >= tr.Start) ? Start : tr.Start);
		dateTime2 = ((!((dateTime2 - dateTime).TotalMinutes >= (double)m_nIntervalLengthMinutes)) ? dateTime : dateTime2.AddMinutes(-m_nIntervalLengthMinutes));
		startRange = new TimeRange(dateTime, dateTime2, m_nIntervalLengthMinutes);
		return (int)((Start - tr.Start).TotalMinutes / (double)m_nIntervalLengthMinutes);
	}

	public int GetEndRange(TimeRange tr, out TimeRange endRange)
	{
		DateTime dateTime = ((End <= tr.End) ? End : tr.End);
		DateTime dateTime2 = ((End >= tr.End) ? End : tr.End);
		dateTime = ((!((dateTime2 - dateTime).TotalMinutes >= (double)m_nIntervalLengthMinutes)) ? dateTime2 : dateTime.AddMinutes(m_nIntervalLengthMinutes));
		endRange = new TimeRange(dateTime, dateTime2, m_nIntervalLengthMinutes);
		return (int)((tr.End - End).TotalMinutes / (double)m_nIntervalLengthMinutes);
	}
}
