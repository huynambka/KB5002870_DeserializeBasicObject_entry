using System;

namespace Microsoft.Office.Project.Server.Schema;

[Flags]
public enum CalendarFields
{
	CalendarExceptionsCAL_UID = 0,
	CalendarExceptionsFinish = 1,
	CalendarExceptionsName = 2,
	CalendarExceptionsRecurrenceDays = 3,
	CalendarExceptionsRecurrenceFrequency = 4,
	CalendarExceptionsRecurrenceMonth = 5,
	CalendarExceptionsRecurrenceMonthDay = 6,
	CalendarExceptionsRecurrencePosition = 7,
	CalendarExceptionsRecurrenceType = 8,
	CalendarExceptionsRES_UID = 9,
	CalendarExceptionsShift1Finish = 0xA,
	CalendarExceptionsShift1Start = 0xB,
	CalendarExceptionsShift2Finish = 0xC,
	CalendarExceptionsShift2Start = 0xD,
	CalendarExceptionsShift3Finish = 0xE,
	CalendarExceptionsShift3Start = 0xF,
	CalendarExceptionsShift4Finish = 0x10,
	CalendarExceptionsShift4Start = 0x11,
	CalendarExceptionsShift5Finish = 0x12,
	CalendarExceptionsShift5Start = 0x13,
	CalendarExceptionsStart = 0x14,
	CalendarsCAL_CHECKOUTBY = 0x15,
	CalendarsCAL_CHECKOUTDATE = 0x16,
	CalendarsCAL_IS_STANDARD_CAL = 0x17,
	CalendarsCAL_NAME = 0x18,
	CalendarsCAL_UID = 0x19,
	CalendarsCalendarUniqueIdToDuplicate = 0x1A,
	CalendarsCREATED_DATE = 0x1B,
	CalendarsMOD_DATE = 0x1C,
	ResourcesBaseCalendarUniqueId = 0x1D
}
