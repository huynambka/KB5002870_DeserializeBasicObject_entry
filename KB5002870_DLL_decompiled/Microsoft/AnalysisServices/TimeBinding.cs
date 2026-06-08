using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("FB05BD95-07DA-4e76-99A4-649C73E19F33")]
[TypeConverter("Microsoft.AnalysisServices.Design.TimeStructureTypeConverter, Microsoft.AnalysisServices.Design")]
public sealed class TimeBinding : Binding
{
	private DateTime calendarStartDate = DateTime.MinValue;

	private DateTime calendarEndDate = DateTime.MinValue;

	private int firstDayOfWeek = 1;

	private int calendarLanguage = 1033;

	private int fiscalFirstMonth = 1;

	private int fiscalFirstDayOfMonth = 1;

	private FiscalYearName fiscalYearName = FiscalYearName.NextCalendarYearName;

	private int reportingFirstMonth = 1;

	private int reportingFirstWeekOfMonth = 1;

	private ReportingWeekToMonthPattern reportingWeekToMonthPattern;

	private int manufacturingFirstMonth = 1;

	private int manufacturingFirstWeekOfMonth = 1;

	private int manufacturingExtraMonthQuarter = 4;

	[LocalizedDescription("PropertyDescription_TimeBinding_CalendarStartDate")]
	public DateTime CalendarStartDate
	{
		get
		{
			return calendarStartDate;
		}
		set
		{
			calendarStartDate = value;
		}
	}

	[LocalizedDescription("PropertyDescription_TimeBinding_CalendarEndDate")]
	public DateTime CalendarEndDate
	{
		get
		{
			return calendarEndDate;
		}
		set
		{
			calendarEndDate = value;
		}
	}

	[DefaultValue(1)]
	[Editor("Microsoft.AnalysisServices.Design.DayOfWeekPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedDescription("PropertyDescription_TimeBinding_FirstDayOfWeek")]
	public int FirstDayOfWeek
	{
		get
		{
			return firstDayOfWeek;
		}
		set
		{
			if (value < 1 || value > 7)
			{
				throw new ArgumentOutOfRangeException("value", value, SR.TimeBinding_DayOfWeek_OutOfRange);
			}
			firstDayOfWeek = value;
		}
	}

	[DefaultValue(1033)]
	[LocalizedDescription("PropertyDescription_TimeBinding_CalendarLanguage")]
	[TypeConverter("Microsoft.AnalysisServices.Design.CalendarLanguageTypeConverter, Microsoft.AnalysisServices.Design")]
	public int CalendarLanguage
	{
		get
		{
			return calendarLanguage;
		}
		set
		{
			calendarLanguage = value;
		}
	}

	[DefaultValue(1)]
	[Editor("Microsoft.AnalysisServices.Design.MonthOfYearPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedDescription("PropertyDescription_TimeBinding_FiscalFirstMonth")]
	public int FiscalFirstMonth
	{
		get
		{
			return fiscalFirstMonth;
		}
		set
		{
			if (value < 1 || value > 12)
			{
				throw new ArgumentOutOfRangeException("value", value, SR.TimeBinding_Month_OutOfRange);
			}
			fiscalFirstMonth = value;
		}
	}

	[DefaultValue(1)]
	[Editor("Microsoft.AnalysisServices.Design.DateOfMonthPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedDescription("PropertyDescription_TimeBinding_FiscalFirstDayOfMonth")]
	public int FiscalFirstDayOfMonth
	{
		get
		{
			return fiscalFirstDayOfMonth;
		}
		set
		{
			if (value < 1 || value > 31)
			{
				throw new ArgumentOutOfRangeException("value", value, SR.TimeBinding_DayOfMonth_OutOfRange);
			}
			fiscalFirstDayOfMonth = value;
		}
	}

	[DefaultValue(FiscalYearName.NextCalendarYearName)]
	[LocalizedDescription("PropertyDescription_TimeBinding_FiscalYearName")]
	public FiscalYearName FiscalYearName
	{
		get
		{
			return fiscalYearName;
		}
		set
		{
			fiscalYearName = value;
		}
	}

	[DefaultValue(1)]
	[Editor("Microsoft.AnalysisServices.Design.MonthOfYearPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedDescription("PropertyDescription_TimeBinding_ReportingFirstMonth")]
	public int ReportingFirstMonth
	{
		get
		{
			return reportingFirstMonth;
		}
		set
		{
			if (value < 1 || value > 12)
			{
				throw new ArgumentOutOfRangeException("value", value, SR.TimeBinding_Month_OutOfRange);
			}
			reportingFirstMonth = value;
		}
	}

	[DefaultValue(1)]
	[Editor("Microsoft.AnalysisServices.Design.WeekOfMonthPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedDescription("PropertyDescription_TimeBinding_ReportingFirstWeekOfMonth")]
	public int ReportingFirstWeekOfMonth
	{
		get
		{
			return reportingFirstWeekOfMonth;
		}
		set
		{
			if (value < 1 || value > 4)
			{
				throw new ArgumentOutOfRangeException("value", value, SR.TimeBinding_WeekOfMonth_OutOfRange);
			}
			reportingFirstWeekOfMonth = value;
		}
	}

	[DefaultValue(ReportingWeekToMonthPattern.Weeks445)]
	[LocalizedDescription("PropertyDescription_TimeBinding_ReportingWeekToMonthPattern")]
	public ReportingWeekToMonthPattern ReportingWeekToMonthPattern
	{
		get
		{
			return reportingWeekToMonthPattern;
		}
		set
		{
			reportingWeekToMonthPattern = value;
		}
	}

	[DefaultValue(1)]
	[Editor("Microsoft.AnalysisServices.Design.MonthOfYearPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedDescription("PropertyDescription_TimeBinding_ManufacturingFirstMonth")]
	public int ManufacturingFirstMonth
	{
		get
		{
			return manufacturingFirstMonth;
		}
		set
		{
			if (value < 1 || value > 12)
			{
				throw new ArgumentOutOfRangeException("value", value, SR.TimeBinding_Month_OutOfRange);
			}
			manufacturingFirstMonth = value;
		}
	}

	[DefaultValue(1)]
	[Editor("Microsoft.AnalysisServices.Design.WeekOfMonthPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedDescription("PropertyDescription_TimeBinding_ManufacturingFirstWeekOfMonth")]
	public int ManufacturingFirstWeekOfMonth
	{
		get
		{
			return manufacturingFirstWeekOfMonth;
		}
		set
		{
			if (value < 1 || value > 12)
			{
				throw new ArgumentOutOfRangeException("value", value, SR.TimeBinding_WeekOfMonth_OutOfRange);
			}
			manufacturingFirstWeekOfMonth = value;
		}
	}

	[DefaultValue(4)]
	[Editor("Microsoft.AnalysisServices.Design.WeekOfMonthPropertyTypeEditor, Microsoft.AnalysisServices.Design", typeof(UITypeEditor))]
	[LocalizedDescription("PropertyDescription_TimeBinding_ManufacturingExtraMonthQuarter")]
	public int ManufacturingExtraMonthQuarter
	{
		get
		{
			return manufacturingExtraMonthQuarter;
		}
		set
		{
			if (value < 1 || value > 4)
			{
				throw new ArgumentOutOfRangeException("value", value, SR.TimeBinding_Quarter_OutOfRange);
			}
			manufacturingExtraMonthQuarter = value;
		}
	}

	public TimeBinding CopyTo(TimeBinding obj)
	{
		CopyTo((Binding)obj);
		obj.CalendarStartDate = CalendarStartDate;
		obj.CalendarEndDate = CalendarEndDate;
		obj.FirstDayOfWeek = FirstDayOfWeek;
		obj.CalendarLanguage = CalendarLanguage;
		obj.FiscalFirstMonth = FiscalFirstMonth;
		obj.FiscalFirstDayOfMonth = FiscalFirstDayOfMonth;
		obj.FiscalYearName = FiscalYearName;
		obj.ReportingFirstMonth = ReportingFirstMonth;
		obj.ReportingFirstWeekOfMonth = ReportingFirstWeekOfMonth;
		obj.ReportingWeekToMonthPattern = ReportingWeekToMonthPattern;
		obj.ManufacturingFirstMonth = ManufacturingFirstMonth;
		obj.ManufacturingFirstWeekOfMonth = ManufacturingFirstWeekOfMonth;
		obj.ManufacturingExtraMonthQuarter = ManufacturingExtraMonthQuarter;
		return obj;
	}

	public override Binding Clone()
	{
		return CopyTo(new TimeBinding());
	}
}
