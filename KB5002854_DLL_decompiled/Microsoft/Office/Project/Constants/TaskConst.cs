using Microsoft.Office.Project.DataEdit.Obj;

namespace Microsoft.Office.Project.Constants;

internal class TaskConst
{
	internal enum ConstraintType : short
	{
		s_tid_asap,
		s_tid_alap,
		s_tid_mso,
		s_tid_mfo,
		s_tid_snet,
		s_tid_snlt,
		s_tid_fnet,
		s_tid_fnlt,
		s_tid_bad_const
	}

	internal enum TaskType : short
	{
		s_tid_units,
		s_tid_duration,
		s_tid_work
	}

	internal enum DurationPolicy : short
	{
		s_dur_policy_ignore = 1,
		s_dur_policy_use,
		s_dur_policy_auto
	}

	public static ProjProperty s_prop_task_guid = new ProjProperty(1u, 184549377u, 16u, 5u, null);

	public static ProjProperty s_prop_task_calguid = new ProjProperty(2u, 184549378u, 16u, 5u, null);

	public static ProjProperty s_prop_task_constype = new ProjProperty(3u, 184549379u, 2u, 10u, null);

	public static ProjProperty s_prop_task_sched_work = new ProjProperty(4u, 184549380u, 8u, 2u, null);

	public static ProjProperty s_prop_task_ovt_work = new ProjProperty(5u, 184549381u, 8u, 2u, null);

	public static ProjProperty s_prop_task_remaining_work = new ProjProperty(6u, 184549382u, 8u, 2u, null);

	public static ProjProperty s_prop_task_remainingovt_work = new ProjProperty(7u, 184549383u, 8u, 2u, null);

	public static ProjProperty s_prop_task_actual_work = new ProjProperty(8u, 184549384u, 8u, 2u, null);

	public static ProjProperty s_prop_task_actualovt_work = new ProjProperty(9u, 184549385u, 8u, 2u, null);

	public static ProjProperty s_prop_task_start_date = new ProjProperty(10u, 184549386u, 4u, 6u, null);

	public static ProjProperty s_prop_task_finish_date = new ProjProperty(11u, 184549387u, 4u, 6u, null);

	public static ProjProperty s_prop_task_stop_date = new ProjProperty(12u, 184549388u, 4u, 6u, null);

	public static ProjProperty s_prop_task_resume_date = new ProjProperty(13u, 184549389u, 4u, 6u, null);

	public static ProjProperty s_prop_task_actstart_date = new ProjProperty(14u, 184549390u, 4u, 6u, null);

	public static ProjProperty s_prop_task_actfinish_date = new ProjProperty(15u, 184549391u, 4u, 6u, null);

	public static ProjProperty s_prop_task_delay = new ProjProperty(16u, 184549392u, 4u, 3u, null);

	public static ProjProperty s_prop_task_cons_date = new ProjProperty(17u, 184549393u, 4u, 6u, null);

	public static ProjProperty s_prop_task_deadline = new ProjProperty(18u, 184549394u, 4u, 6u, null);

	public static ProjProperty s_prop_task_sched_cost = new ProjProperty(19u, 184549395u, 8u, 1u, null);

	public static ProjProperty s_prop_task_ovt_cost = new ProjProperty(20u, 184549396u, 8u, 1u, null);

	public static ProjProperty s_prop_task_remaining_cost = new ProjProperty(21u, 184549397u, 8u, 1u, null);

	public static ProjProperty s_prop_task_remainingovt_cost = new ProjProperty(22u, 184549398u, 8u, 1u, null);

	public static ProjProperty s_prop_task_actual_cost = new ProjProperty(23u, 184549399u, 8u, 1u, null);

	public static ProjProperty s_prop_task_actualovt_cost = new ProjProperty(24u, 184549400u, 8u, 1u, null);

	public static ProjProperty s_prop_task_fixed_cost = new ProjProperty(25u, 184549401u, 8u, 1u, null);

	public static ProjProperty s_prop_task_fc_accrual = new ProjProperty(26u, 184549402u, 2u, 10u, null);

	public static ProjProperty s_prop_task_name = new ProjProperty(27u, 184549403u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_task_optindx = new ProjProperty(28u, 184549404u, 8u, 11u, null);

	public static ProjProperty s_prop_task_dur_total = new ProjProperty(29u, 184549405u, 4u, 3u, null);

	public static ProjProperty s_prop_task_dur_actual = new ProjProperty(30u, 184549406u, 4u, 3u, null);

	public static ProjProperty s_prop_task_dur_remaining = new ProjProperty(31u, 184549407u, 4u, 3u, null);

	public static ProjProperty s_prop_task_dur_format = new ProjProperty(32u, 184549408u, 2u, 10u, null);

	public static ProjProperty s_prop_task_cost_is_valid = new ProjProperty(33u, 184549409u, 2u, 4u, null);

	public static ProjProperty s_prop_task_pct_complete = new ProjProperty(34u, 184549410u, 8u, 11u, null);

	public static ProjProperty s_prop_task_pct_wrk_complete = new ProjProperty(35u, 184549411u, 8u, 11u, null);

	public static ProjProperty s_prop_task_phy_pct_complete = new ProjProperty(36u, 184549412u, 8u, 11u, null);

	public static ProjProperty s_prop_task_assn_rollup = new ProjProperty(37u, 184549413u, 2u, 4u, null);

	public static ProjProperty s_prop_task_is_elapsed = new ProjProperty(38u, 184549414u, 2u, 4u, null);

	public static ProjProperty s_prop_task_regular_work = new ProjProperty(39u, 184549415u, 8u, 2u, null);

	public static ProjProperty s_prop_task_regular_cost = new ProjProperty(40u, 184549416u, 8u, 1u, null);

	public static ProjProperty s_prop_task_type = new ProjProperty(41u, 184549417u, 2u, 10u, null);

	public static ProjProperty s_prop_published_notes = new ProjProperty(42u, 184549418u, uint.MaxValue, 9u, null);

	public static ProjProperty s_prop_published_guid = new ProjProperty(43u, 184549419u, 16u, 5u, null);

	public static ProjProperty s_prop_parent_guid = new ProjProperty(44u, 184549420u, 16u, 5u, null);

	public static ProjProperty s_prop_task_is_marked = new ProjProperty(45u, 184549421u, 2u, 4u, null);

	public static ProjProperty s_prop_task_new_task = new ProjProperty(46u, 184549422u, 2u, 4u, null);

	public static ProjProperty s_prop_task_outline_level = new ProjProperty(47u, 184549423u, 2u, 10u, null);

	public static ProjProperty s_prop_task_outline_number = new ProjProperty(48u, 184549424u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_task_display_id = new ProjProperty(49u, 184549425u, 4u, 7u, null);

	public static ProjProperty s_prop_task_budget_work = new ProjProperty(50u, 184549426u, 8u, 11u, null);

	public static ProjProperty s_prop_task_budget_cost = new ProjProperty(51u, 184549427u, 8u, 11u, null);

	public static ProjProperty s_prop_winproj_unique_id = new ProjProperty(52u, 184549428u, 4u, 7u, null);

	public static ProjProperty s_prop_wbs = new ProjProperty(53u, 184549429u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_task_is_milestone = new ProjProperty(54u, 184549430u, 2u, 4u, null);

	public static ProjProperty s_prop_task_is_effort_driven = new ProjProperty(55u, 184549431u, 2u, 4u, null);

	public static ProjProperty s_prop_task_lockdown_by_manager = new ProjProperty(56u, 184549432u, 2u, 4u, null);

	public static ProjProperty s_prop_task_leveling_delay = new ProjProperty(57u, 184549433u, 2u, 10u, null);

	public static ProjProperty s_prop_task_leveling_can_split = new ProjProperty(58u, 184549434u, 2u, 4u, null);

	public static ProjProperty s_prop_task_leveling_adjusts_assn = new ProjProperty(59u, 184549435u, 2u, 4u, null);

	public static ProjProperty s_prop_task_dur_is_est = new ProjProperty(60u, 184549436u, 2u, 4u, null);

	public static ProjProperty s_prop_task_priority = new ProjProperty(61u, 184549437u, 2u, 10u, null);

	public static ProjProperty s_prop_task_evmethod = new ProjProperty(62u, 184549438u, 2u, 10u, null);

	public static ProjProperty s_prop_task_is_active = new ProjProperty(63u, 184549439u, 2u, 4u, null);

	public static ProjProperty s_prop_task_is_ff = new ProjProperty(64u, 184549440u, 2u, 4u, null);

	public static ProjProperty s_prop_task_sched_start_date = new ProjProperty(65u, 184549441u, 4u, 6u, null);

	public static ProjProperty s_prop_task_sched_finish_date = new ProjProperty(66u, 184549442u, 4u, 6u, null);

	public static ProjProperty s_prop_task_sched_dur = new ProjProperty(67u, 184549443u, 4u, 3u, null);

	public static ProjProperty s_prop_task_sched_dur_format = new ProjProperty(74u, 184549450u, 2u, 10u, null);

	public static ProjProperty s_prop_task_ff_start_str = new ProjProperty(68u, 184549444u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_task_ff_finish_str = new ProjProperty(69u, 184549445u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_task_ff_dur_str = new ProjProperty(70u, 184549446u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_task_is_summary = new ProjProperty(71u, 184549447u, 2u, 4u, null);

	public static ProjProperty s_prop_task_is_rolled_up = new ProjProperty(72u, 184549448u, 2u, 4u, null);

	public static ProjProperty s_prop_task_is_external = new ProjProperty(73u, 184549449u, 2u, 4u, null);

	public static ProjProperty s_prop_task_status_manager = new ProjProperty(75u, 184549451u, 16u, 5u, null);

	public static ProjProperty[] s_rg_taskprops = new ProjProperty[76]
	{
		null, s_prop_task_guid, s_prop_task_calguid, s_prop_task_constype, s_prop_task_sched_work, s_prop_task_ovt_work, s_prop_task_remaining_work, s_prop_task_remainingovt_work, s_prop_task_actual_work, s_prop_task_actualovt_work,
		s_prop_task_start_date, s_prop_task_finish_date, s_prop_task_stop_date, s_prop_task_resume_date, s_prop_task_delay, s_prop_task_cons_date, s_prop_task_actstart_date, s_prop_task_actfinish_date, s_prop_task_deadline, s_prop_task_sched_cost,
		s_prop_task_ovt_cost, s_prop_task_remaining_cost, s_prop_task_remainingovt_cost, s_prop_task_actual_cost, s_prop_task_actualovt_cost, s_prop_task_fixed_cost, s_prop_task_fc_accrual, s_prop_task_name, s_prop_task_optindx, s_prop_task_dur_total,
		s_prop_task_dur_actual, s_prop_task_dur_remaining, s_prop_task_dur_format, s_prop_task_cost_is_valid, s_prop_task_pct_complete, s_prop_task_pct_wrk_complete, s_prop_task_phy_pct_complete, s_prop_task_assn_rollup, s_prop_task_is_elapsed, s_prop_task_regular_work,
		s_prop_task_regular_cost, s_prop_task_type, s_prop_published_notes, s_prop_published_guid, s_prop_parent_guid, s_prop_task_is_marked, s_prop_task_new_task, s_prop_task_outline_level, s_prop_task_outline_number, s_prop_task_display_id,
		s_prop_task_budget_work, s_prop_task_budget_cost, s_prop_winproj_unique_id, s_prop_wbs, s_prop_task_is_milestone, s_prop_task_is_effort_driven, s_prop_task_lockdown_by_manager, s_prop_task_leveling_delay, s_prop_task_leveling_can_split, s_prop_task_leveling_adjusts_assn,
		s_prop_task_dur_is_est, s_prop_task_priority, s_prop_task_evmethod, s_prop_task_is_active, s_prop_task_is_ff, s_prop_task_sched_start_date, s_prop_task_sched_finish_date, s_prop_task_sched_dur, s_prop_task_sched_dur_format, s_prop_task_ff_start_str,
		s_prop_task_ff_finish_str, s_prop_task_ff_dur_str, s_prop_task_is_summary, s_prop_task_is_rolled_up, s_prop_task_is_external, s_prop_task_status_manager
	};

	public static uint[] SetDataOrdering = new uint[34]
	{
		184549439u, 184549440u, 184549414u, 184549408u, 184549450u, 184549384u, 184549384u, 184549380u, 184549382u, 184549405u,
		184549406u, 184549407u, 184549443u, 184549386u, 184549387u, 184549441u, 184549442u, 184549379u, 184549393u, 184549444u,
		184549445u, 184549446u, 184549390u, 184549391u, 184549388u, 184549389u, 184549410u, 184549412u, 184549395u, 184549401u,
		184549399u, 184549392u, 184549411u, 184549402u
	};

	private TaskConst()
	{
	}
}
