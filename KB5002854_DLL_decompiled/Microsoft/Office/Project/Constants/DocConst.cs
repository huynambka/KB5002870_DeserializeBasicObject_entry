using Microsoft.Office.Project.DataEdit.Obj;

namespace Microsoft.Office.Project.Constants;

internal static class DocConst
{
	internal enum TrackingMode
	{
		s_track_server_default,
		s_track_hours_per_day,
		s_track_pct_complete,
		s_track_total_hours
	}

	internal static readonly ProjProperty s_prop_doc_guid = new ProjProperty(1u, 33554433u, 16u, 5u, null);

	internal static readonly ProjProperty s_prop_doc_name = new ProjProperty(2u, 33554434u, uint.MaxValue, 8u, null);

	internal static readonly ProjProperty s_prop_doc_type = new ProjProperty(3u, 33554435u, 4u, 7u, null);

	internal static readonly ProjProperty s_prop_doc_prop_author = new ProjProperty(4u, 33554436u, uint.MaxValue, 8u, null);

	internal static readonly ProjProperty s_prop_doc_cal_uid = new ProjProperty(5u, 33554437u, 16u, 5u, null);

	internal static readonly ProjProperty s_prop_doc_prop_category = new ProjProperty(6u, 33554438u, uint.MaxValue, 8u, null);

	internal static readonly ProjProperty s_prop_doc_prop_company = new ProjProperty(7u, 33554439u, uint.MaxValue, 8u, null);

	internal static readonly ProjProperty s_prop_doc_prop_keywords = new ProjProperty(8u, 33554440u, uint.MaxValue, 8u, null);

	internal static readonly ProjProperty s_prop_doc_prop_manager = new ProjProperty(9u, 33554441u, uint.MaxValue, 8u, null);

	internal static readonly ProjProperty s_prop_doc_prop_subject = new ProjProperty(10u, 33554442u, uint.MaxValue, 8u, null);

	internal static readonly ProjProperty s_prop_doc_prop_title = new ProjProperty(11u, 33554443u, uint.MaxValue, 8u, null);

	internal static readonly ProjProperty s_prop_doc_opt_calc_act_costs = new ProjProperty(12u, 33554444u, 2u, 4u, null);

	internal static readonly ProjProperty s_prop_doc_opt_critical_slack_limit = new ProjProperty(13u, 33554445u, 4u, 7u, null);

	internal static readonly ProjProperty s_prop_doc_opt_currency_digits = new ProjProperty(14u, 33554446u, 4u, 7u, null);

	internal static readonly ProjProperty s_prop_doc_opt_currency_position = new ProjProperty(15u, 33554447u, 4u, 7u, null);

	internal static readonly ProjProperty s_prop_doc_opt_currency_symbol = new ProjProperty(16u, 33554448u, uint.MaxValue, 8u, null);

	internal static readonly ProjProperty s_prop_doc_opt_currency_code = new ProjProperty(17u, 33554449u, uint.MaxValue, 8u, null);

	internal static readonly ProjProperty s_prop_doc_opt_new_tasks_are_effort_driven = new ProjProperty(18u, 33554450u, 2u, 4u, null);

	internal static readonly ProjProperty s_prop_doc_info_current_date = new ProjProperty(19u, 33554451u, 4u, 6u, null);

	internal static readonly ProjProperty s_prop_doc_opt_def_fix_cost_accrual = new ProjProperty(20u, 33554452u, 4u, 7u, null);

	internal static readonly ProjProperty s_prop_doc_opt_def_ovt_rate = new ProjProperty(21u, 33554453u, 8u, 11u, null);

	internal static readonly ProjProperty s_prop_doc_opt_def_std_rate = new ProjProperty(22u, 33554454u, 8u, 11u, null);

	internal static readonly ProjProperty s_prop_doc_opt_def_task_type = new ProjProperty(23u, 33554455u, 4u, 7u, null);

	internal static readonly ProjProperty s_prop_doc_wproj_tracking_method = new ProjProperty(24u, 33554456u, 4u, 7u, null);

	internal static readonly ProjProperty s_prop_doc_opt_dur_entry_fmt = new ProjProperty(25u, 33554457u, 4u, 7u, null);

	internal static readonly ProjProperty s_prop_doc_info_finish_date = new ProjProperty(26u, 33554458u, 4u, 6u, null);

	internal static readonly ProjProperty s_prop_doc_opt_honor_constraints = new ProjProperty(27u, 33554459u, 2u, 4u, null);

	internal static readonly ProjProperty s_prop_doc_opt_mult_critical_paths = new ProjProperty(28u, 33554460u, 2u, 4u, null);

	internal static readonly ProjProperty s_prop_doc_info_sched_from = new ProjProperty(29u, 33554461u, 2u, 4u, null);

	internal static readonly ProjProperty s_prop_doc_opt_split_in_progress = new ProjProperty(30u, 33554462u, 2u, 4u, null);

	internal static readonly ProjProperty s_prop_doc_opt_spread_act_costs = new ProjProperty(31u, 33554463u, 2u, 4u, null);

	internal static readonly ProjProperty s_prop_doc_opt_spread_pct_complete = new ProjProperty(32u, 33554464u, 2u, 4u, null);

	internal static readonly ProjProperty s_prop_doc_info_start_date = new ProjProperty(33u, 33554465u, 4u, 6u, null);

	internal static readonly ProjProperty s_prop_doc_info_status_date = new ProjProperty(34u, 33554466u, 4u, 6u, null);

	internal static readonly ProjProperty s_prop_doc_opt_task_updates_res = new ProjProperty(35u, 33554467u, 2u, 4u, null);

	internal static readonly ProjProperty s_prop_doc_opt_work_entry_fmt = new ProjProperty(36u, 33554468u, 4u, 7u, null);

	internal static readonly ProjProperty s_prop_doc_opt_new_task_est = new ProjProperty(37u, 33554469u, 2u, 4u, null);

	internal static readonly ProjProperty s_prop_doc_protected_actuals_synch = new ProjProperty(38u, 33554470u, 2u, 4u, null);

	internal static readonly ProjProperty s_prop_doc_opt_fy_start_month = new ProjProperty(39u, 33554471u, 2u, 10u, null);

	internal static readonly ProjProperty s_prop_doc_opt_fy_use_start_yr = new ProjProperty(40u, 33554472u, 2u, 4u, null);

	internal static readonly ProjProperty s_prop_doc_opt_minutes_per_day = new ProjProperty(41u, 33554473u, 4u, 7u, null);

	internal static readonly ProjProperty s_prop_doc_opt_minutes_per_week = new ProjProperty(42u, 33554474u, 4u, 7u, null);

	internal static readonly ProjProperty s_prop_doc_opt_days_per_month = new ProjProperty(43u, 33554475u, 2u, 10u, null);

	internal static readonly ProjProperty s_prop_doc_opt_move_actual_if_later = new ProjProperty(44u, 33554476u, 2u, 4u, null);

	internal static readonly ProjProperty s_prop_doc_opt_move_actual_to_status = new ProjProperty(45u, 33554477u, 2u, 4u, null);

	internal static readonly ProjProperty s_prop_doc_new_tasks_are_manual = new ProjProperty(57u, 33554489u, 2u, 4u, null);

	internal static readonly ProjProperty s_prop_doc_opt_move_remaining_if_earlier = new ProjProperty(46u, 33554478u, 2u, 4u, null);

	internal static readonly ProjProperty s_prop_doc_opt_move_remaining_to_status = new ProjProperty(47u, 33554479u, 2u, 4u, null);

	internal static readonly ProjProperty s_prop_doc_opt_show_est_dur = new ProjProperty(48u, 33554480u, 2u, 4u, null);

	internal static readonly ProjProperty s_prop_doc_opt_week_start_day = new ProjProperty(49u, 33554481u, 2u, 10u, null);

	internal static readonly ProjProperty s_prop_doc_projectownerid = new ProjProperty(50u, 33554482u, 16u, 5u, null);

	internal static readonly ProjProperty s_prop_doc_wproj_description = new ProjProperty(51u, 33554483u, uint.MaxValue, 8u, null);

	internal static readonly ProjProperty s_prop_doc_baseline_cal_uid = new ProjProperty(52u, 33554484u, 16u, 5u, null);

	internal static readonly ProjProperty s_prop_doc_elapsed_cal_uid = new ProjProperty(53u, 33554485u, 16u, 5u, null);

	internal static readonly ProjProperty s_prop_doc_apply_log_on_load = new ProjProperty(54u, 33554486u, 2u, 4u, null);

	internal static readonly ProjProperty s_prop_doc_load_change_log_on_load = new ProjProperty(55u, 33554487u, 2u, 4u, null);

	internal static readonly ProjProperty s_prop_doc_default_fca = new ProjProperty(56u, 33554488u, 2u, 10u, null);

	internal static readonly ProjProperty[] s_rg_docprops = new ProjProperty[58]
	{
		null, s_prop_doc_guid, s_prop_doc_name, s_prop_doc_type, s_prop_doc_prop_author, s_prop_doc_cal_uid, s_prop_doc_prop_category, s_prop_doc_prop_company, s_prop_doc_prop_keywords, s_prop_doc_prop_manager,
		s_prop_doc_prop_subject, s_prop_doc_prop_title, s_prop_doc_opt_calc_act_costs, s_prop_doc_opt_critical_slack_limit, s_prop_doc_opt_currency_digits, s_prop_doc_opt_currency_position, s_prop_doc_opt_currency_symbol, s_prop_doc_opt_currency_code, s_prop_doc_opt_new_tasks_are_effort_driven, s_prop_doc_info_current_date,
		s_prop_doc_opt_def_fix_cost_accrual, s_prop_doc_opt_def_ovt_rate, s_prop_doc_opt_def_std_rate, s_prop_doc_opt_def_task_type, s_prop_doc_wproj_tracking_method, s_prop_doc_opt_dur_entry_fmt, s_prop_doc_info_finish_date, s_prop_doc_opt_honor_constraints, s_prop_doc_opt_mult_critical_paths, s_prop_doc_info_sched_from,
		s_prop_doc_opt_split_in_progress, s_prop_doc_opt_spread_act_costs, s_prop_doc_opt_spread_pct_complete, s_prop_doc_info_start_date, s_prop_doc_info_status_date, s_prop_doc_opt_task_updates_res, s_prop_doc_opt_work_entry_fmt, s_prop_doc_opt_new_task_est, s_prop_doc_protected_actuals_synch, s_prop_doc_opt_fy_start_month,
		s_prop_doc_opt_fy_use_start_yr, s_prop_doc_opt_minutes_per_day, s_prop_doc_opt_minutes_per_week, s_prop_doc_opt_days_per_month, s_prop_doc_opt_move_actual_if_later, s_prop_doc_opt_move_actual_to_status, s_prop_doc_new_tasks_are_manual, s_prop_doc_opt_move_remaining_if_earlier, s_prop_doc_opt_move_remaining_to_status, s_prop_doc_opt_show_est_dur,
		s_prop_doc_opt_week_start_day, s_prop_doc_projectownerid, s_prop_doc_wproj_description, s_prop_doc_baseline_cal_uid, s_prop_doc_elapsed_cal_uid, s_prop_doc_apply_log_on_load, s_prop_doc_load_change_log_on_load, s_prop_doc_default_fca
	};
}
