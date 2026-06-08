using Microsoft.Office.Project.DataEdit.Obj;

namespace Microsoft.Office.Project.Constants;

internal class CalConst
{
	public const short s_cdr_MaxExceptions = 1400;

	public const short s_cdr_SkipCount = 30;

	public const short s_cdr_MaxShifts = 5;

	public const short s_cdr_MaxLevels = 4;

	public const short s_cdr_None = -1;

	public const uint s_cal_mask = 218103808u;

	public const uint s_cid_guid = 1u;

	public const uint s_cid_basecal_guid = 2u;

	public const uint s_cid_cal_name = 3u;

	public const uint s_cid_is_base_cal = 4u;

	public const uint s_cid_cal_info = 5u;

	public const int s_cid_total_props = 6;

	public const uint s_cpid_guid = 218103809u;

	public const uint s_cpid_basecal_guid = 218103810u;

	public const uint s_cpid_cal_name = 218103811u;

	public const uint s_cpid_is_base_cal = 218103812u;

	public const uint s_cpid_cal_info = 218103813u;

	public static ProjProperty s_prop_cal_guid = new ProjProperty(1u, 218103809u, 16u, 5u, null);

	public static ProjProperty s_prop_basecal_guid = new ProjProperty(2u, 218103810u, 16u, 5u, null);

	public static ProjProperty s_prop_cal_name = new ProjProperty(3u, 218103811u, uint.MaxValue, 8u, null);

	public static ProjProperty s_prop_is_base_cal = new ProjProperty(4u, 218103812u, 2u, 4u, null);

	public static ProjProperty s_prop_cal_info = new ProjProperty(5u, 218103813u, uint.MaxValue, 9u, null);

	public static ProjProperty[] s_rg_calprops = new ProjProperty[6] { null, s_prop_cal_guid, s_prop_basecal_guid, s_prop_cal_name, s_prop_is_base_cal, s_prop_cal_info };

	private CalConst()
	{
	}
}
