using System;
using Microsoft.Office.Project.DataEdit.Obj;

namespace Microsoft.Office.Project.Constants;

internal class AssnConst
{
	internal enum TrackingMode
	{
		s_track_hours_per_day = 1,
		s_track_pct_complete,
		s_track_total_hours
	}

	public const int TaskManagementIsDelegatedMask = 1;

	public static ProjProperty s_prop_assn_guid = new ProjProperty(1u, 251658241u, 16u, 5u, null);

	public static ProjProperty s_prop_assn_tguid = new ProjProperty(2u, 251658242u, 16u, 5u, null);

	public static ProjProperty s_prop_assn_rguid = new ProjProperty(3u, 251658243u, 16u, 5u, null);

	public static ProjProperty s_prop_assn_pguid = new ProjProperty(4u, 251658244u, 16u, 5u, null);

	public static ProjProperty s_prop_assn_mgrguid = new ProjProperty(5u, 251658245u, 16u, 5u, null);

	public static ProjProperty s_prop_assn_ownerguid = new ProjProperty(56u, 251658296u, 16u, 5u, null);

	public static ProjProperty s_prop_assn_sched_work = new ProjProperty(6u, 251658246u, 8u, 2u, null);

	public static ProjProperty s_prop_assn_ovt_work = new ProjProperty(7u, 251658247u, 8u, 2u, null);

	public static ProjProperty s_prop_assn_remaining_work = new ProjProperty(8u, 251658248u, 8u, 2u, null);

	public static ProjProperty s_prop_assn_remainingovt_work = new ProjProperty(9u, 251658249u, 8u, 2u, null);

	public static ProjProperty s_prop_assn_actual_work = new ProjProperty(10u, 251658250u, 8u, 2u, null);

	public static ProjProperty s_prop_assn_actualovt_work = new ProjProperty(11u, 251658251u, 8u, 2u, null);

	public static ProjProperty s_prop_assn_start_date = new ProjProperty(12u, 251658252u, 4u, 6u, null);

	public static ProjProperty s_prop_assn_finish_date = new ProjProperty(13u, 251658253u, 4u, 6u, null);

	public static ProjProperty s_prop_assn_stop_date = new ProjProperty(14u, 251658254u, 4u, 6u, null);

	public static ProjProperty s_prop_assn_resume_date = new ProjProperty(15u, 251658255u, 4u, 6u, null);

	public static ProjProperty s_prop_assn_actstart_date = new ProjProperty(16u, 251658256u, 4u, 6u, null);

	public static ProjProperty s_prop_assn_actfinish_date = new ProjProperty(17u, 251658257u, 4u, 6u, null);

	public static ProjProperty s_prop_assn_delay = new ProjProperty(18u, 251658258u, 4u, 3u, null);

	public static ProjProperty s_prop_assn_sched_cost = new ProjProperty(19u, 251658259u, 8u, 1u, null);

	public static ProjProperty s_prop_assn_ovt_cost = new ProjProperty(20u, 251658260u, 8u, 1u, null);

	public static ProjProperty s_prop_assn_remaining_cost = new ProjProperty(21u, 251658261u, 8u, 1u, null);

	public static ProjProperty s_prop_assn_remainingovt_cost = new ProjProperty(22u, 251658262u, 8u, 1u, null);

	public static ProjProperty s_prop_assn_actual_cost = new ProjProperty(23u, 251658263u, 8u, 1u, null);

	public static ProjProperty s_prop_assn_actualovt_cost = new ProjProperty(24u, 251658264u, 8u, 1u, null);

	public static ProjProperty s_prop_assn_remwork_table = new ProjProperty(25u, 251658265u, uint.MaxValue, 9u, null);

	public static ProjProperty s_prop_assn_actwork_table = new ProjProperty(26u, 251658266u, uint.MaxValue, 9u, null);

	public static ProjProperty s_prop_assn_actovtwork_table = new ProjProperty(27u, 251658267u, uint.MaxValue, 9u, null);

	public static ProjProperty s_prop_assn_cost_is_valid = new ProjProperty(28u, 251658268u, 2u, 4u, null);

	public static ProjProperty s_prop_assn_cost_is_edited = new ProjProperty(29u, 251658269u, 2u, 4u, null);

	public static ProjProperty s_prop_assn_tracking_mode = new ProjProperty(40u, 251658280u, 4u, 7u, null);

	public static ProjProperty s_prop_assn_status = new ProjProperty(41u, 251658281u, 16u, 5u, null);

	public static ProjProperty s_prop_assn_act_cost_table = new ProjProperty(30u, 251658270u, uint.MaxValue, 9u, null);

	public static ProjProperty s_prop_assn_act_exceptions = new ProjProperty(31u, 251658271u, uint.MaxValue, 9u, null);

	public static ProjProperty s_prop_assn_rate_table = new ProjProperty(32u, 251658272u, 2u, 10u, null);

	public static ProjProperty s_prop_assn_name = new ProjProperty(33u, 251658273u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_assn_pct_wrk_complete = new ProjProperty(34u, 251658274u, 8u, 11u, null);

	public static ProjProperty s_prop_assn_units = new ProjProperty(35u, 251658275u, 8u, 11u, null);

	public static ProjProperty s_prop_assn_actual_work_for_sra = new ProjProperty(10u, 251658250u, 8u, 2u, null);

	public static ProjProperty s_prop_assn_actualovt_work_for_sra = new ProjProperty(11u, 251658251u, 8u, 2u, null);

	public static ProjProperty s_prop_assn_actwork_table_for_sra = new ProjProperty(26u, 251658266u, uint.MaxValue, 9u, null);

	public static ProjProperty s_prop_assn_actovtwork_table_for_sra = new ProjProperty(27u, 251658267u, uint.MaxValue, 9u, null);

	public static ProjProperty s_prop_assn_budget_work = new ProjProperty(59u, 251658299u, 8u, 11u, null);

	public static ProjProperty s_prop_assn_budget_cost = new ProjProperty(60u, 251658300u, 8u, 11u, null);

	public static ProjProperty s_prop_assn_budget_work_table = new ProjProperty(61u, 251658301u, uint.MaxValue, 9u, null);

	public static ProjProperty s_prop_assn_budget_cost_table = new ProjProperty(62u, 251658302u, uint.MaxValue, 9u, null);

	public static ProjProperty s_prop_assn_regular_work = new ProjProperty(42u, 251658282u, 8u, 2u, null);

	public static ProjProperty s_prop_assn_regular_cost = new ProjProperty(43u, 251658283u, 8u, 1u, null);

	public static ProjProperty s_prop_assn_leveling_delay = new ProjProperty(44u, 251658284u, 4u, 3u, null);

	public static ProjProperty s_prop_assn_res_rate_scale = new ProjProperty(45u, 251658285u, 2u, 10u, null);

	public static ProjProperty s_prop_assn_update_needed = new ProjProperty(46u, 251658286u, 2u, 4u, null);

	public static ProjProperty s_prop_assn_submit_note = new ProjProperty(47u, 251658287u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_assn_is_deleted = new ProjProperty(48u, 251658288u, 2u, 4u, null);

	public static ProjProperty s_prop_assn_is_new = new ProjProperty(49u, 251658289u, 2u, 4u, null);

	public static ProjProperty s_prop_assn_approval_status = new ProjProperty(50u, 251658290u, 4u, 7u, null);

	public static ProjProperty s_prop_assn_is_updated = new ProjProperty(51u, 251658291u, 2u, 4u, null);

	public static ProjProperty s_prop_assn_is_in_conflict = new ProjProperty(52u, 251658292u, 2u, 4u, null);

	public static ProjProperty s_prop_assn_removed_by_res = new ProjProperty(53u, 251658293u, 2u, 4u, null);

	public static ProjProperty s_prop_assn_is_locked_by_mgr = new ProjProperty(54u, 251658294u, 2u, 4u, null);

	public static ProjProperty s_prop_assn_is_confirmed = new ProjProperty(55u, 251658295u, 2u, 4u, null);

	public static ProjProperty s_prop_assn_new_assn = new ProjProperty(57u, 251658297u, 2u, 4u, null);

	public static ProjProperty s_prop_assn_response_pending = new ProjProperty(58u, 251658298u, 2u, 4u, null);

	public static ProjProperty s_prop_assn_is_delegated = new ProjProperty(64u, 251658304u, 2u, 4u, null);

	public static ProjProperty s_prop_assn_task_management_flags = new ProjProperty(63u, 251658303u, 4u, 7u, null);

	public static ProjProperty s_prop_assn_booking_type = new ProjProperty(65u, 251658305u, 2u, 10u, null);

	public static ProjProperty s_prop_assn_material_rate_fmt = new ProjProperty(66u, 251658306u, 2u, 10u, null);

	public static ProjProperty s_prop_assn_has_linked_fields = new ProjProperty(67u, 251658307u, 2u, 4u, null);

	public static ProjProperty s_prop_assn_assn_res_type = new ProjProperty(68u, 251658308u, 2u, 4u, null);

	public static ProjProperty s_prop_assn_res_uid_owner = new ProjProperty(69u, 251658309u, 16u, 5u, null);

	public static ProjProperty s_prop_assn_proj_opt_currency_digits = new ProjProperty(70u, 251658310u, 4u, 7u, null);

	public static ProjProperty s_prop_assn_proj_opt_currency_position = new ProjProperty(71u, 251658311u, 4u, 7u, null);

	public static ProjProperty s_prop_assn_proj_opt_currency_symbol = new ProjProperty(72u, 251658312u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_assn_res_material_label = new ProjProperty(73u, 251658313u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_assn_res_booking_type = new ProjProperty(74u, 251658314u, 4u, 7u, null);

	public static ProjProperty s_prop_assn_res_type = new ProjProperty(75u, 251658315u, 4u, 7u, null);

	public static ProjProperty s_prop_assn_res_group = new ProjProperty(76u, 251658316u, uint.MaxValue, 8u, null);

	public static ProjProperty[] s_rg_assnprops = CreateAssnProps();

	public static uint[] SetDataOrdering = new uint[15]
	{
		251658275u, 251658252u, 251658253u, 251658258u, 251658284u, 251658256u, 251658257u, 251658250u, 251658248u, 251658282u,
		251658246u, 251658251u, 251658249u, 251658247u, 251658274u
	};

	private AssnConst()
	{
	}

	private static ProjProperty[] CreateAssnProps()
	{
		ProjProperty[] array = new ProjProperty[77]
		{
			null, s_prop_assn_guid, s_prop_assn_tguid, s_prop_assn_rguid, s_prop_assn_pguid, s_prop_assn_mgrguid, s_prop_assn_sched_work, s_prop_assn_ovt_work, s_prop_assn_remaining_work, s_prop_assn_remainingovt_work,
			s_prop_assn_actual_work, s_prop_assn_actualovt_work, s_prop_assn_start_date, s_prop_assn_finish_date, s_prop_assn_stop_date, s_prop_assn_resume_date, s_prop_assn_delay, s_prop_assn_actstart_date, s_prop_assn_actfinish_date, s_prop_assn_sched_cost,
			s_prop_assn_ovt_cost, s_prop_assn_remaining_cost, s_prop_assn_remainingovt_cost, s_prop_assn_actual_cost, s_prop_assn_actualovt_cost, s_prop_assn_remwork_table, s_prop_assn_actwork_table, s_prop_assn_actovtwork_table, s_prop_assn_cost_is_valid, s_prop_assn_cost_is_edited,
			s_prop_assn_act_cost_table, s_prop_assn_act_exceptions, s_prop_assn_rate_table, s_prop_assn_name, s_prop_assn_pct_wrk_complete, s_prop_assn_units, s_prop_assn_actual_work_for_sra, s_prop_assn_actualovt_work_for_sra, s_prop_assn_actwork_table_for_sra, s_prop_assn_actovtwork_table_for_sra,
			s_prop_assn_budget_work, s_prop_assn_budget_cost, s_prop_assn_budget_work_table, s_prop_assn_budget_cost_table, s_prop_assn_tracking_mode, s_prop_assn_status, s_prop_assn_regular_work, s_prop_assn_regular_cost, s_prop_assn_leveling_delay, s_prop_assn_update_needed,
			s_prop_assn_submit_note, s_prop_assn_is_deleted, s_prop_assn_is_new, s_prop_assn_approval_status, s_prop_assn_is_updated, s_prop_assn_is_in_conflict, s_prop_assn_removed_by_res, s_prop_assn_is_locked_by_mgr, s_prop_assn_res_rate_scale, s_prop_assn_is_confirmed,
			s_prop_assn_ownerguid, s_prop_assn_new_assn, s_prop_assn_response_pending, s_prop_assn_task_management_flags, s_prop_assn_is_delegated, s_prop_assn_booking_type, s_prop_assn_material_rate_fmt, s_prop_assn_has_linked_fields, s_prop_assn_assn_res_type, s_prop_assn_res_uid_owner,
			s_prop_assn_proj_opt_currency_digits, s_prop_assn_proj_opt_currency_position, s_prop_assn_proj_opt_currency_symbol, s_prop_assn_res_material_label, s_prop_assn_res_booking_type, s_prop_assn_res_type, s_prop_assn_res_group
		};
		Array.Sort(array, new ProjPropComparer());
		return array;
	}
}
