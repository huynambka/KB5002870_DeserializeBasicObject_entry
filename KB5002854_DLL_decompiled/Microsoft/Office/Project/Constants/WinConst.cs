using System;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Constants;

internal class WinConst
{
	public const uint s_decimal_size = 16u;

	public const uint s_guid_size = 16u;

	public const uint s_double_size = 8u;

	public const uint s_date_size = 4u;

	public const uint s_long_size = 4u;

	public const uint s_dur_size = 4u;

	public const uint s_bool_size = 2u;

	public const uint s_word_size = 2u;

	public const uint s_bad_size = uint.MaxValue;

	public const uint s_wtype_cost = 1u;

	public const uint s_wtype_work = 2u;

	public const uint s_wtype_dur = 3u;

	public const uint s_wtype_bool = 4u;

	public const uint s_wtype_guid = 5u;

	public const uint s_wtype_date = 6u;

	public const uint s_wtype_long = 7u;

	public const uint s_wtype_string = 8u;

	public const uint s_wtype_userdefined = 9u;

	public const uint s_wtype_word = 10u;

	public const uint s_wtype_double = 11u;

	public const uint s_wtype_perioddata = 12u;

	public const uint s_wtype_lt_value = 14u;

	public const uint s_wtype_cf_value = 15u;

	public const uint s_wtype_lt_value_array = 16u;

	public const uint s_wtype_decimal = 17u;

	public const uint s_bad_uindex = uint.MaxValue;

	public const int s_bad_index = -1;

	public const uint s_bad_pid = uint.MaxValue;

	public const int s_type_proj = 0;

	public const int s_type_task = 1;

	public const int s_type_rsc = 2;

	public const int s_type_assn = 3;

	public const int s_type_cal = 4;

	public const int s_type_outl = 5;

	public const int s_type_link = 6;

	public const int s_type_doc = 7;

	public const int s_type_engagement = 8;

	public const int s_type_obj_invalid = -1;

	public const int s_work_scaling_factor = 100;

	public const int s_dur_multiplier = 10;

	public const int s_units_multiplier = 10000;

	public const int s_uninited_units = 9999;

	public const int s_cost_multiplier = 100;

	public const int s_work_multiplier = 1000;

	public const double s_workcost_multiplier = 0.1;

	public const double s_rate_multiplier = 600.0;

	public const double s_min_cost = -99999999999999.0;

	public const double s_max_cost = 99999999999999.0;

	public const double s_units_default = 1.0;

	public const int s_24_hour_capacity = 144000000;

	public const int s_ticks_per_proj_dur = 60000000;

	public const long s_max_duration_long = 873100800L;

	public const double s_max_units = 600000000000.0;

	public const double s_bad_work = -1E-06;

	public const double BadUnits = -1.0;

	public const double s_max_work = 99999999999999.0;

	public const int s_cal_units_per_minute = 10;

	public const int s_cal_units_per_hour = 600;

	public const int s_cal_units_per_day = 14400;

	public const int s_cal_units_per_week = 100800;

	public const short s_baseline_max = 10;

	public const int s_max_name_length = 255;

	public const int s_max_assn_notes_length = 4095;

	public const int s_max_task_outline_level = 200;

	public static RelTime s_max_duration = RelTime.FromMinutes(87310080);

	public static RelTime s_bad_duration = RelTime.FromMinutes(87311520);

	public static RelTime s_zero_duration = new RelTime(0);

	public static DateTime s_bad_date = Microsoft.Office.Project.Library.Constants.BadDate;

	public static Guid s_bad_guid = Guid.Empty;

	public static Guid s_null_guid = new Guid(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0);

	public static Guid s_unassigned_guid = new Guid("A0CB8B78-2A8C-436D-0000-0000000000FF");

	public static Guid s_cal_default_guid = new Guid("A0CB8B7A-2A8C-436D-0000-0000000000FF");

	public static int s_max_day = 60631;

	public static DateTime s_min_date = new DateTime(1984, 1, 1, 0, 0, 0);

	public static DateTime s_max_date = s_min_date.AddDays(s_max_day).AddTicks(863940000000L);

	public static int s_max_shifts = 5;

	public static int s_mins_per_day = 1440;

	public static DateTime s_contour_start_date = new DateTime(1983, 12, 31, 0, 0, 0);

	public static DateTime s_contour_end_date = new DateTime(2150, 1, 1, 23, 59, 0);

	public static DateTime s_min_availibility_date = new DateTime(1984, 1, 1, 0, 0, 0);

	public static DateTime s_max_availibility_date = new DateTime(2149, 12, 31, 23, 59, 54);

	public static double s_zero_work = 0.0;

	public static double ZeroUnits = 0.0;

	public static double s_zero_cost;

	private WinConst()
	{
	}

	public static string GetEntityType(int entityType)
	{
		switch (entityType)
		{
		case 1:
			return "Task";
		case 2:
			return "Resource";
		case 0:
			return "Project";
		case 3:
			return "Assignment";
		case 4:
			return "Calendar";
		case 6:
			return "Link";
		case 7:
			return "Document";
		case 8:
			return "Engagement";
		default:
			ULS.SendTraceTag(6867077u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.High, "Unknown Entity Type {0}", entityType);
			return string.Empty;
		}
	}
}
