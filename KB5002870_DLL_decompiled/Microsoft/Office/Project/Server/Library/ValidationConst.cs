using System;

namespace Microsoft.Office.Project.Server.Library;

public class ValidationConst
{
	public const int MAX_FIELD_DESC_LEN = 1000;

	public const int MAX_EPT_DESC_FIELD_DESC_LEN = 512;

	public const int MAX_FIELD_NAME_LEN = 255;

	public const int MAX_ASSN_NOTES_LEN = 4095;

	public const int MAX_PDP_FIELD_DESC_LEN = 4000;

	public const int s_work_scaling_factor = 100;

	public const int s_dur_multiplier = 10;

	public const int s_units_multiplier = 10000;

	public const int s_uninited_units = 9999;

	public const int s_cost_multiplier = 100;

	public const int s_work_multiplier = 1000;

	public const double s_workcost_multiplier = 1.0 / 600.0;

	public const int s_max_day = 60631;

	public const int s_ticks_per_proj_dur = 60000000;

	public const int s_proj_dur_to_rel_dur = 60000000;

	public const long s_max_duration_long = 346896000L;

	public const int s_max_units = 100000000;

	public const double s_bad_work = -1E-06;

	public const double s_max_work = 99999999999999.0;

	public const int s_cal_units_per_hour = 600;

	public const int s_cal_units_per_minute = 10;

	public static readonly DateTime MinProjectDate = new DateTime(1984, 1, 1);

	public static readonly DateTime MaxProjectDate = new DateTime(1984, 1, 1).AddDays(60630.0).AddTicks(863940000000L);

	public static readonly decimal MinProjectCost = -99999999999999m;

	public static readonly decimal MaxProjectCost = 99999999999999m;

	public static readonly double MinProjectWork = 0.0;

	public static readonly double MaxProjectWork = 99999999999999.0;

	public static readonly double MinProjectDuration = 0.0;

	public static readonly double MaxProjectDuration = 346896000.0;

	public static readonly int MinProjectUnits = 0;

	public static readonly int MaxProjectUnits = 100000000;
}
