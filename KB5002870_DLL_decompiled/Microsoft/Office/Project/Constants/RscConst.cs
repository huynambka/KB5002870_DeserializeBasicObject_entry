using Microsoft.Office.Project.DataEdit.Obj;

namespace Microsoft.Office.Project.Constants;

internal class RscConst
{
	internal enum RscType : short
	{
		s_rid_work,
		s_rid_material,
		s_rid_cost
	}

	internal enum AccrualType : short
	{
		s_rid_beginning = 1,
		s_rid_end,
		s_rid_prorated,
		s_rid_bad_accrual
	}

	internal enum BookingType : short
	{
		s_rid_hard,
		s_rid_soft
	}

	internal enum RateScale : short
	{
		s_rid_tseconds,
		s_rid_tminutes,
		s_rid_thours,
		s_rid_tdays,
		s_rid_tweeks,
		s_rid_tmonths,
		s_rid_tquarters,
		s_rid_tyears
	}

	public const short s_min_accrual_type = 1;

	public const short s_max_accrual_type = 3;

	public static ProjProperty s_prop_rsc_guid = new ProjProperty(1u, 201326593u, 16u, 5u, null);

	public static ProjProperty s_prop_rsc_calguid = new ProjProperty(2u, 201326594u, 16u, 5u, null);

	public static ProjProperty s_prop_rsc_isenterprise = new ProjProperty(3u, 201326595u, 16u, 5u, null);

	public static ProjProperty s_prop_rsc_sched_work = new ProjProperty(4u, 201326596u, 8u, 2u, null);

	public static ProjProperty s_prop_rsc_ovt_work = new ProjProperty(5u, 201326597u, 8u, 2u, null);

	public static ProjProperty s_prop_rsc_remaining_work = new ProjProperty(6u, 201326598u, 8u, 2u, null);

	public static ProjProperty s_prop_rsc_remainingovt_work = new ProjProperty(7u, 201326599u, 8u, 2u, null);

	public static ProjProperty s_prop_rsc_actual_work = new ProjProperty(8u, 201326600u, 8u, 2u, null);

	public static ProjProperty s_prop_rsc_actualovt_work = new ProjProperty(9u, 201326601u, 8u, 2u, null);

	public static ProjProperty s_prop_rsc_start_date = new ProjProperty(10u, 201326602u, 4u, 6u, null);

	public static ProjProperty s_prop_rsc_finish_date = new ProjProperty(11u, 201326603u, 4u, 6u, null);

	public static ProjProperty s_prop_rsc_available_from = new ProjProperty(12u, 201326604u, 4u, 6u, null);

	public static ProjProperty s_prop_rsc_available_to = new ProjProperty(13u, 201326605u, 4u, 6u, null);

	public static ProjProperty s_prop_rsc_rate_tableA = new ProjProperty(14u, 201326606u, uint.MaxValue, 9u, null);

	public static ProjProperty s_prop_rsc_rate_tableB = new ProjProperty(15u, 201326607u, uint.MaxValue, 9u, null);

	public static ProjProperty s_prop_rsc_rate_tableC = new ProjProperty(16u, 201326608u, uint.MaxValue, 9u, null);

	public static ProjProperty s_prop_rsc_rate_tableD = new ProjProperty(17u, 201326609u, uint.MaxValue, 9u, null);

	public static ProjProperty s_prop_rsc_rate_tableE = new ProjProperty(18u, 201326610u, uint.MaxValue, 9u, null);

	public static ProjProperty s_prop_rsc_sched_cost = new ProjProperty(19u, 201326611u, 8u, 1u, null);

	public static ProjProperty s_prop_rsc_ovt_cost = new ProjProperty(20u, 201326612u, 8u, 1u, null);

	public static ProjProperty s_prop_rsc_remaining_cost = new ProjProperty(21u, 201326613u, 8u, 1u, null);

	public static ProjProperty s_prop_rsc_remainingovt_cost = new ProjProperty(22u, 201326614u, 8u, 1u, null);

	public static ProjProperty s_prop_rsc_actual_cost = new ProjProperty(23u, 201326615u, 8u, 1u, null);

	public static ProjProperty s_prop_rsc_actualovt_cost = new ProjProperty(24u, 201326616u, 8u, 1u, null);

	public static ProjProperty s_prop_rsc_avail_table = new ProjProperty(25u, 201326617u, uint.MaxValue, 9u, null);

	public static ProjProperty s_prop_rsc_accrual = new ProjProperty(26u, 201326618u, 2u, 10u, null);

	public static ProjProperty s_prop_rsc_std_rate = new ProjProperty(27u, 201326619u, 8u, 1u, null);

	public static ProjProperty s_prop_rsc_ovt_rate = new ProjProperty(28u, 201326620u, 8u, 1u, null);

	public static ProjProperty s_prop_rsc_cost_per_use = new ProjProperty(29u, 201326621u, 8u, 1u, null);

	public static ProjProperty s_prop_rsc_units_avail = new ProjProperty(30u, 201326622u, 8u, 1u, null);

	public static ProjProperty s_prop_rsc_name = new ProjProperty(31u, 201326623u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_rsc_email = new ProjProperty(32u, 201326624u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_rsc_cost_is_valid = new ProjProperty(33u, 201326625u, 2u, 4u, null);

	public static ProjProperty s_prop_rsc_regular_work = new ProjProperty(34u, 201326626u, 8u, 2u, null);

	public static ProjProperty s_prop_rsc_regular_cost = new ProjProperty(35u, 201326626u, 8u, 1u, null);

	public static ProjProperty s_prop_rsc_booking_type = new ProjProperty(36u, 201326628u, 2u, 10u, null);

	public static ProjProperty s_prop_rsc_isbudget = new ProjProperty(37u, 201326629u, 2u, 4u, null);

	public static ProjProperty s_prop_rsc_budget_work = new ProjProperty(38u, 201326630u, 8u, 11u, null);

	public static ProjProperty s_prop_rsc_budget_cost = new ProjProperty(39u, 201326631u, 8u, 11u, null);

	public static ProjProperty s_prop_rsc_material_label = new ProjProperty(40u, 201326632u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_rsc_initials = new ProjProperty(41u, 201326633u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_rsc_phonetics = new ProjProperty(42u, 201326634u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_rsc_code = new ProjProperty(43u, 201326635u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_rsc_group = new ProjProperty(44u, 201326636u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_rsc_hyperlink_address = new ProjProperty(45u, 201326637u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_rsc_hyperlink_friendly_name = new ProjProperty(46u, 201326638u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_rsc_hyperlink_sub_address = new ProjProperty(47u, 201326639u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_rsc_type = new ProjProperty(48u, 201326640u, 4u, 7u, null);

	public static ProjProperty s_prop_rsc_std_rate_fmt = new ProjProperty(49u, 201326641u, 4u, 7u, null);

	public static ProjProperty s_prop_rsc_ovt_rate_fmt = new ProjProperty(50u, 201326642u, 4u, 7u, null);

	public static ProjProperty s_prop_rsc_max_units = new ProjProperty(51u, 201326643u, 8u, 11u, null);

	public static ProjProperty s_prop_rsc_account = new ProjProperty(52u, 201326644u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_rsc_can_level = new ProjProperty(53u, 201326645u, 2u, 4u, null);

	public static ProjProperty s_prop_rsc_cost_center = new ProjProperty(54u, 201326646u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_rsc_proj_opt_currency_digits = new ProjProperty(55u, 201326647u, 4u, 7u, null);

	public static ProjProperty s_prop_rsc_proj_opt_currency_position = new ProjProperty(56u, 201326648u, 4u, 7u, null);

	public static ProjProperty s_prop_rsc_proj_opt_currency_symbol = new ProjProperty(57u, 201326649u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_rsc_def_assn_owner = new ProjProperty(58u, 201326650u, 16u, 5u, null);

	public static ProjProperty[] s_rg_rscprops = new ProjProperty[59]
	{
		null, s_prop_rsc_guid, s_prop_rsc_calguid, s_prop_rsc_isenterprise, s_prop_rsc_sched_work, s_prop_rsc_ovt_work, s_prop_rsc_remaining_work, s_prop_rsc_remainingovt_work, s_prop_rsc_actual_work, s_prop_rsc_actualovt_work,
		s_prop_rsc_start_date, s_prop_rsc_finish_date, s_prop_rsc_available_from, s_prop_rsc_available_to, s_prop_rsc_rate_tableA, s_prop_rsc_rate_tableB, s_prop_rsc_rate_tableC, s_prop_rsc_rate_tableD, s_prop_rsc_rate_tableE, s_prop_rsc_sched_cost,
		s_prop_rsc_ovt_cost, s_prop_rsc_remaining_cost, s_prop_rsc_remainingovt_cost, s_prop_rsc_actual_cost, s_prop_rsc_actualovt_cost, s_prop_rsc_avail_table, s_prop_rsc_accrual, s_prop_rsc_std_rate, s_prop_rsc_ovt_rate, s_prop_rsc_cost_per_use,
		s_prop_rsc_units_avail, s_prop_rsc_name, s_prop_rsc_email, s_prop_rsc_cost_is_valid, s_prop_rsc_regular_work, s_prop_rsc_regular_cost, s_prop_rsc_booking_type, s_prop_rsc_isbudget, s_prop_rsc_budget_work, s_prop_rsc_budget_cost,
		s_prop_rsc_material_label, s_prop_rsc_initials, s_prop_rsc_phonetics, s_prop_rsc_code, s_prop_rsc_group, s_prop_rsc_hyperlink_address, s_prop_rsc_hyperlink_friendly_name, s_prop_rsc_hyperlink_sub_address, s_prop_rsc_type, s_prop_rsc_std_rate_fmt,
		s_prop_rsc_ovt_rate_fmt, s_prop_rsc_max_units, s_prop_rsc_account, s_prop_rsc_can_level, s_prop_rsc_cost_center, s_prop_rsc_proj_opt_currency_digits, s_prop_rsc_proj_opt_currency_position, s_prop_rsc_proj_opt_currency_symbol, s_prop_rsc_def_assn_owner
	};

	private RscConst()
	{
	}
}
