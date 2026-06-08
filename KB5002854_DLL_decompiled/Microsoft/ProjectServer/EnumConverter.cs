using System;

namespace Microsoft.ProjectServer;

internal static class EnumConverter
{
	public static int ToInt(CalendarRecurrenceDays value)
	{
		return (int)value;
	}

	public static int ToInt(CalendarRecurrenceWeek value)
	{
		return (int)(value + -1);
	}

	public static int ToInt(AccrueAt value)
	{
		return (int)value;
	}

	public static int ToInt(BookingType value)
	{
		return (int)(value + -1);
	}

	public static int ToInt(CurrencySymbolPosition value)
	{
		return (int)(value + -1);
	}

	public static int ToInt(ConstraintType value)
	{
		return (int)(value + -1);
	}

	public static int ToInt(FixedCostAccrual value)
	{
		return (int)value;
	}

	public static int ToInt(CommittedDecisionResult value)
	{
		return (int)(value + -1);
	}

	public static int ToInt(StrategicImpactBehavior value)
	{
		return (int)(value + -1);
	}

	public static int ToInt(TimeSheetLineStatus value)
	{
		return (int)(value + -1);
	}

	public static int ToInt(TimeSheetStatus value)
	{
		return (int)(value + -1);
	}

	public static int ToInt(TimeSheetEntryMode value)
	{
		return (int)(value + -1);
	}

	public static int ToInt(CustomFieldRollupType value)
	{
		return (int)(value + -1);
	}

	public static int ToInt(EngagementStatus value)
	{
		EngagementStatus engagementStatus = value;
		if (engagementStatus == EngagementStatus.Reproposed)
		{
			value = EngagementStatus.Proposed;
		}
		return (int)value;
	}

	public static int ToInt(EngagementContourType value)
	{
		return (int)value;
	}

	public static int ToInt(EnterpriseProjectTypeSiteCreationOptions value)
	{
		return (int)(value + -1);
	}

	public static TEnum ToEnumValue<TEnum>(int value) where TEnum : struct
	{
		Type typeFromHandle = typeof(TEnum);
		if (typeFromHandle.Namespace == "Microsoft.ProjectServer")
		{
			switch (typeof(TEnum).Name)
			{
			case "CalendarRecurrenceDays":
				value = value;
				break;
			case "CalendarRecurrenceWeek":
				value -= -1;
				break;
			case "AccrueAt":
				value = value;
				break;
			case "BookingType":
				value -= -1;
				break;
			case "CurrencySymbolPosition":
				value -= -1;
				break;
			case "ConstraintType":
				value -= -1;
				break;
			case "FixedCostAccrual":
				value = value;
				break;
			case "CommittedDecisionResult":
				value -= -1;
				break;
			case "StrategicImpactBehavior":
				value -= -1;
				break;
			case "TimeSheetLineStatus":
				value -= -1;
				break;
			case "TimeSheetStatus":
				value -= -1;
				break;
			case "TimeSheetEntryMode":
				value -= -1;
				break;
			case "CustomFieldRollupType":
				value -= -1;
				break;
			case "EngagementStatus":
				value = value;
				break;
			case "EngagementContourType":
				value = value;
				break;
			case "EnterpriseProjectTypeSiteCreationOptions":
				value -= -1;
				break;
			}
		}
		return (TEnum)(object)value;
	}
}
