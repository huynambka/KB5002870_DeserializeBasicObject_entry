using System;

namespace Microsoft.Office.Project.Library;

public static class Constants
{
	public const double MaxUnitsTolerance = 0.001;

	public const double ContourWorkTolerance = 0.001;

	public const double HundredPercent = 100.0;

	public const double CostResourceStandardRate = 166.66666666666666;

	public const double UnitsTolerance = 0.01;

	public const double TimephasedDataTolerance = 1E-10;

	public const double UnitsEpsilon = 1E-10;

	public const double MinNonzeroUnits = 0.001;

	public static readonly long TicksPerUnit = 60000000L;

	public static readonly int UnitsPerMinute = 10;

	public static readonly int UnitsPerHour = 600;

	public static readonly int UnitsPerDay = 14400;

	public static readonly int WorkUnitsPerTimeUnit = 100;

	public static readonly int WorkUnitsPerCostUnit = 10 * WorkUnitsPerTimeUnit;

	public static readonly double WinProjIntegralUnitsPerCostRateValue = 1.6666666666666667;

	public static readonly long TicksPerWinProjTimeUnits = 60000000L;

	public static readonly int WinProjWorkUnitsPerWebProjUnit = 1000 / (UnitsPerMinute * WorkUnitsPerTimeUnit);

	public static readonly int WebProjTimeUnitsPerWinProjUnit = 1;

	public static readonly int WebProjCostUnitsPerWinProjUnit = 1;

	public static readonly int WinProjIntegralUnitsPerCostValue = 100;

	public static readonly int MaxCalendarShifts = 5;

	public static readonly int MaxExceptionShiftsP11 = 3;

	public static readonly int MaxExceptionShiftsP12 = 5;

	public static readonly double WinProjLoadUnitsPerWebProjUnit = 160000.0;

	public static readonly int MaterialWorkMultiplier = UnitsPerHour * WorkUnitsPerTimeUnit;

	public static readonly DateTime WinProjBaseDate = new DateTime(1983, 12, 31, 0, 0, 0);

	public static readonly int MaxDay = 60631;

	public static readonly DateTime BadDate = new DateTime(1, 1, 1, 0, 0, 0);

	public static readonly DateTime BadDate2 = GeneralConvert.DateTimeFromWinProjDate(uint.MaxValue);

	public static readonly DateTime MinDate = new DateTime(1984, 1, 1, 0, 0, 0);

	public static readonly DateTime MaxDate = MinDate.AddDays(MaxDay).AddTicks(864000000000L - TicksPerWinProjTimeUnits);
}
