using System.Runtime.InteropServices;

namespace Microsoft.Office.Server.Search.Administration;

[StructLayout(LayoutKind.Explicit)]
internal struct TaskTrigger
{
	[FieldOffset(0)]
	internal ushort size;

	[FieldOffset(2)]
	internal ushort reserved;

	[FieldOffset(4)]
	internal ushort beginYear;

	[FieldOffset(6)]
	internal ushort beginMonth;

	[FieldOffset(8)]
	internal ushort beginDay;

	[FieldOffset(10)]
	internal ushort endYear;

	[FieldOffset(12)]
	internal ushort endMonth;

	[FieldOffset(14)]
	internal ushort endDay;

	[FieldOffset(16)]
	internal ushort startHour;

	[FieldOffset(18)]
	internal ushort startMinute;

	[FieldOffset(20)]
	internal uint duration;

	[FieldOffset(24)]
	internal uint interval;

	[FieldOffset(28)]
	internal uint flags;

	[FieldOffset(32)]
	internal uint type;

	[FieldOffset(36)]
	internal DailyTrigger dailyTrigger;

	[FieldOffset(36)]
	internal WeeklyTrigger weeklyTrigger;

	[FieldOffset(36)]
	internal MonthlyDateTrigger monthlyDateTrigger;

	[FieldOffset(36)]
	internal MonthlyDayOfWeekTrigger monthlyDayOfWeekTrigger;

	[FieldOffset(42)]
	internal ushort reserved2;

	[FieldOffset(44)]
	internal ushort randomInterval;
}
