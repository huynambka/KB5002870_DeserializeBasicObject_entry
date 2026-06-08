using System;

namespace Microsoft.Office.Project.Server.Schema;

public class CalendarFieldTracker : FieldTracker
{
	private int fieldsUsed;

	private string[] qualifiedFieldNames = new string[30]
	{
		"CalendarExceptionsCAL_UID", "CalendarExceptionsFinish", "CalendarExceptionsName", "CalendarExceptionsRecurrenceDays", "CalendarExceptionsRecurrenceFrequency", "CalendarExceptionsRecurrenceMonth", "CalendarExceptionsRecurrenceMonthDay", "CalendarExceptionsRecurrencePosition", "CalendarExceptionsRecurrenceType", "CalendarExceptionsRES_UID",
		"CalendarExceptionsShift1Finish", "CalendarExceptionsShift1Start", "CalendarExceptionsShift2Finish", "CalendarExceptionsShift2Start", "CalendarExceptionsShift3Finish", "CalendarExceptionsShift3Start", "CalendarExceptionsShift4Finish", "CalendarExceptionsShift4Start", "CalendarExceptionsShift5Finish", "CalendarExceptionsShift5Start",
		"CalendarExceptionsStart", "CalendarsCAL_CHECKOUTBY", "CalendarsCAL_CHECKOUTDATE", "CalendarsCAL_IS_STANDARD_CAL", "CalendarsCAL_NAME", "CalendarsCAL_UID", "CalendarsCalendarUniqueIdToDuplicate", "CalendarsCREATED_DATE", "CalendarsMOD_DATE", "ResourcesBaseCalendarUniqueId"
	};

	public bool CheckForFieldInResourceDataSetResources => (fieldsUsed & 0x20000000) != 0;

	public bool CheckForFieldInResourceDataSetCalendarExceptions => (fieldsUsed & 0x1FFFFE) != 0;

	public bool CheckForFieldInCalendarDataSetCalendars => (fieldsUsed & 0x1FE00000) != 0;

	public bool CheckForFieldInCalendarDataSetCalendarExceptions => (fieldsUsed & 0x1FFDFF) != 0;

	public bool AddField(string tableName, string fieldName)
	{
		int num = Array.BinarySearch(qualifiedFieldNames, tableName + fieldName);
		if (num < 0)
		{
			return false;
		}
		AddField((CalendarFields)num);
		return true;
	}

	public void AddField(CalendarFields field)
	{
		fieldsUsed |= 1 << (int)field;
	}

	public override bool CheckForField(string tableName, string fieldName)
	{
		int num = Array.BinarySearch(qualifiedFieldNames, tableName + fieldName);
		if (num < 0)
		{
			return false;
		}
		CheckForField((CalendarFields)num);
		return true;
	}

	public bool CheckForField(CalendarFields field)
	{
		return (fieldsUsed & (1 << (int)field)) != 0;
	}

	public void AddAllFieldsInResourceDataSetResources()
	{
		fieldsUsed |= 536870912;
	}

	public void AddAllFieldsInResourceDataSetCalendarExceptions()
	{
		fieldsUsed |= 2097150;
	}

	public void AddAllFieldsInCalendarDataSetCalendars()
	{
		fieldsUsed |= 534773760;
	}

	public void AddAllFieldsInCalendarDataSetCalendarExceptions()
	{
		fieldsUsed |= 2096639;
	}
}
