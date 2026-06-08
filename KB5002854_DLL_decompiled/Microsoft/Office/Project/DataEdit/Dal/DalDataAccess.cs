using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Engagements;
using Microsoft.Office.Project.DataEdit.Util;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.BusinessLayer.NodeConsistency;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Dal;

[Serializable]
internal class DalDataAccess : ISvrDataAccess
{
	internal class ProjDataRow
	{
		private DataRow m_dataRow;

		public ProjDataRow(DataRow dataRow)
		{
			m_dataRow = dataRow;
		}

		public DateTime GetDateTime(string fieldName)
		{
			return ConvertDateTime(m_dataRow[fieldName]);
		}

		public static DateTime ConvertDateTime(object value)
		{
			if (!(value is DBNull))
			{
				return (DateTime)value;
			}
			return WinConst.s_bad_date;
		}

		public Guid GetGuid(string fieldName)
		{
			return ConvertGuid(m_dataRow[fieldName]);
		}

		public static Guid ConvertGuid(object value)
		{
			if (!(value is DBNull))
			{
				return (Guid)value;
			}
			return WinConst.s_bad_guid;
		}

		public string GetString(string fieldName)
		{
			return ConvertString(m_dataRow[fieldName]);
		}

		public static string ConvertString(object value)
		{
			if (!(value is DBNull))
			{
				return (string)value;
			}
			return string.Empty;
		}

		public double GetWork(string fieldName)
		{
			return ConvertWork(m_dataRow[fieldName]);
		}

		public static double ConvertWork(object value)
		{
			if (!(value is DBNull))
			{
				return System.Convert.ToDouble(value);
			}
			return 0.0;
		}

		public double GetCost(string fieldName)
		{
			return ConvertCost(m_dataRow[fieldName]);
		}

		public static double ConvertCost(object value)
		{
			if (!(value is DBNull))
			{
				return System.Convert.ToDouble(value);
			}
			return 0.0;
		}

		public double GetDouble(string fieldName)
		{
			return ConvertDouble(m_dataRow[fieldName]);
		}

		public static double ConvertDouble(object value)
		{
			if (!(value is DBNull))
			{
				return System.Convert.ToDouble(value);
			}
			return 0.0;
		}

		public int GetInt(string fieldName)
		{
			return ConvertInt(m_dataRow[fieldName]);
		}

		public static int ConvertInt(object value)
		{
			if (!(value is DBNull))
			{
				return System.Convert.ToInt32(value);
			}
			return 0;
		}

		public short GetShort(string fieldName)
		{
			return ConvertShort(m_dataRow[fieldName]);
		}

		public static short ConvertShort(object value)
		{
			if (!(value is DBNull))
			{
				return System.Convert.ToInt16(value);
			}
			return 0;
		}

		public short GetByte(string fieldName)
		{
			return ConvertByte(m_dataRow[fieldName]);
		}

		public static byte ConvertByte(object value)
		{
			if (!(value is DBNull))
			{
				return System.Convert.ToByte(value);
			}
			return 0;
		}

		public RscConst.RscType GetResourceType(string fieldName)
		{
			if (m_dataRow[fieldName] is DBNull)
			{
				return RscConst.RscType.s_rid_work;
			}
			Microsoft.Office.Project.Server.Library.Resource.Type type = (Microsoft.Office.Project.Server.Library.Resource.Type)System.Convert.ToInt32(m_dataRow[fieldName]);
			if (type > Microsoft.Office.Project.Server.Library.Resource.Type.INACTIVATED_OFFSET)
			{
				type -= 100;
			}
			switch (type)
			{
			case Microsoft.Office.Project.Server.Library.Resource.Type.PureUser:
			case Microsoft.Office.Project.Server.Library.Resource.Type.WorkResource:
			case Microsoft.Office.Project.Server.Library.Resource.Type.CAN_LOG_IN_MAXIMUM:
			case Microsoft.Office.Project.Server.Library.Resource.Type.IS_NONBUDGET_TYPE_MAXIMUM:
			case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetWorkResource:
				return RscConst.RscType.s_rid_work;
			case Microsoft.Office.Project.Server.Library.Resource.Type.MaterialResource:
			case Microsoft.Office.Project.Server.Library.Resource.Type.GenericMaterialResource:
			case Microsoft.Office.Project.Server.Library.Resource.Type.BudgetMaterialResource:
			case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetMaterialResource:
				return RscConst.RscType.s_rid_material;
			case Microsoft.Office.Project.Server.Library.Resource.Type.CostResources:
			case Microsoft.Office.Project.Server.Library.Resource.Type.GenericCostResources:
			case Microsoft.Office.Project.Server.Library.Resource.Type.BudgetCostResource:
			case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetCostResource:
				return RscConst.RscType.s_rid_cost;
			default:
				return RscConst.RscType.s_rid_work;
			}
		}

		public bool GetResourceBudgetState(string fieldName)
		{
			if (m_dataRow[fieldName] is DBNull)
			{
				return false;
			}
			Microsoft.Office.Project.Server.Library.Resource.Type resType = (Microsoft.Office.Project.Server.Library.Resource.Type)System.Convert.ToInt32(m_dataRow[fieldName]);
			return ProjectMain.GetBudgetStateFromResType(resType);
		}

		public ByteArray GetByteArray(string fieldName)
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected O, but got Unknown
			if (m_dataRow[fieldName] is DBNull)
			{
				return null;
			}
			return new ByteArray((byte[])m_dataRow[fieldName]);
		}

		public byte[] GetRawBytes(string fieldName)
		{
			if (m_dataRow[fieldName] is DBNull)
			{
				return null;
			}
			return (byte[])m_dataRow[fieldName];
		}

		public RelTime GetRelTime(string fieldName)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			return ConvertRelTime(m_dataRow[fieldName]);
		}

		public static RelTime ConvertRelTime(object value)
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			if (!(value is DBNull))
			{
				return new RelTime(System.Convert.ToInt32(value));
			}
			return WinConst.s_zero_duration;
		}

		public bool GetBool(string fieldName)
		{
			return ConvertBool(m_dataRow[fieldName]);
		}

		public static bool ConvertBool(object value)
		{
			if (!(value is DBNull))
			{
				return (bool)value;
			}
			return true;
		}

		public static decimal ConvertDecimal(object value)
		{
			if (!(value is DBNull))
			{
				return System.Convert.ToDecimal(value);
			}
			return 0m;
		}

		public object GetValue(string fieldName)
		{
			if (m_dataRow[fieldName] is DBNull)
			{
				return null;
			}
			return m_dataRow[fieldName];
		}
	}

	private const string UPDATE_OR_INSERT_PARAM_NAME = "@UPDATE_OR_INSERT";

	protected const uint _Pid_UnitsTable = 276u;

	protected const uint _Pid_RateTableA = 61u;

	protected const uint _Pid_RateTableB = 62u;

	protected const uint _Pid_RateTableC = 63u;

	protected const uint _Pid_RateTableD = 64u;

	protected const uint _Pid_RateTableE = 65u;

	private const int DAL_update_success = 1;

	private const int MaxSqlRetries = 5;

	private const int SqlRetryInterval = 10;

	[NonSerialized]
	private DAL.StoreDal m_store;

	[NonSerialized]
	private DAL.StoreDal m_globalStore;

	[NonSerialized]
	private DAL.StoreDal m_sraStore;

	[NonSerialized]
	private DAL.StoreDal m_entStore;

	[NonSerialized]
	private DAL.StoreDal m_engagementStore;

	private Guid m_globalGuid;

	private bool m_useSavedStore;

	private bool m_useSubmittedStore;

	[NonSerialized]
	private Dictionary<KeyValuePair<Guid, Guid>, List<Guid>> m_taskAssignments = new Dictionary<KeyValuePair<Guid, Guid>, List<Guid>>();

	[NonSerialized]
	private Dictionary<KeyValuePair<Guid, Guid>, Guid[]> m_resAssignments = new Dictionary<KeyValuePair<Guid, Guid>, Guid[]>();

	public static uint[] RatesTablePIDs => new uint[5] { 61u, 62u, 63u, 64u, 65u };

	public bool UseSavedStore
	{
		get
		{
			return m_useSavedStore;
		}
		set
		{
			m_useSavedStore = value;
		}
	}

	public bool UseSubmittedStore
	{
		get
		{
			return m_useSubmittedStore;
		}
		set
		{
			m_useSubmittedStore = (m_useSavedStore = value);
		}
	}

	internal DAL.StoreDal store => m_store;

	internal DAL.StoreDal globalStore => m_globalStore;

	internal DAL.StoreDal sraStore => m_sraStore;

	internal DAL.StoreDal entStore => m_entStore;

	internal DAL.StoreDal engagementStore => m_engagementStore;

	public static bool GetPIDForColumn(string col, out uint pid, out int entity)
	{
		switch (col)
		{
		case "ASSN_START_DATE":
			entity = 3;
			pid = 251658252u;
			break;
		case "ASSN_FINISH_DATE":
			entity = 3;
			pid = 251658253u;
			break;
		case "ASSN_WORK":
			entity = 3;
			pid = 251658246u;
			break;
		case "ASSN_ACT_WORK":
			entity = 3;
			pid = 251658250u;
			break;
		case "ASSN_REM_WORK":
			entity = 3;
			pid = 251658248u;
			break;
		case "ASSN_OVT_WORK":
			entity = 3;
			pid = 251658247u;
			break;
		case "ASSN_ACT_OVT_WORK":
			entity = 3;
			pid = 251658251u;
			break;
		case "ASSN_REM_OVT_WORK":
			entity = 3;
			pid = 251658249u;
			break;
		case "TASK_NAME":
			entity = 3;
			pid = 251658273u;
			break;
		case "ASSN_PCT_WORK_COMPLETE":
			entity = 3;
			pid = 251658274u;
			break;
		case "ASSN_ACT_COST":
			entity = 3;
			pid = 251658263u;
			break;
		case "ASSN_ACT_OVT_COST":
			entity = 3;
			pid = 251658264u;
			break;
		case "ASSN_COST":
			entity = 3;
			pid = 251658259u;
			break;
		case "ASSN_COST_RATE_TABLE":
			entity = 3;
			pid = 251658272u;
			break;
		case "ASSN_OVT_COST":
			entity = 3;
			pid = 251658260u;
			break;
		case "ASSN_REM_COST":
			entity = 3;
			pid = 251658261u;
			break;
		case "ASSN_REM_OVT_COST":
			entity = 3;
			pid = 251658262u;
			break;
		case "WASSN_REMOVED_BY_RES":
			entity = 3;
			pid = 251658293u;
			break;
		case "ASSN_IS_CONFIRMED":
			entity = 3;
			pid = 251658295u;
			break;
		case "WASSN_COMMENTS":
			entity = 3;
			pid = 251658287u;
			break;
		case "ASSN_ACT_START":
			entity = 3;
			pid = 251658256u;
			break;
		case "ASSN_ACT_FINISH":
			entity = 3;
			pid = 251658257u;
			break;
		case "ASSN_UNITS":
			entity = 3;
			pid = 251658275u;
			break;
		case "ASSN_REG_WORK":
			entity = 3;
			pid = 251658282u;
			break;
		case "TASK_WORK":
			entity = 1;
			pid = 184549380u;
			break;
		case "TASK_OVT_WORK":
			entity = 1;
			pid = 184549381u;
			break;
		case "TASK_REM_WORK":
			entity = 1;
			pid = 184549382u;
			break;
		case "TASK_REM_OVT_WORK":
			entity = 1;
			pid = 184549383u;
			break;
		case "TASK_ACT_WORK":
			entity = 1;
			pid = 184549384u;
			break;
		case "TASK_ACT_OVT_WORK":
			entity = 1;
			pid = 184549385u;
			break;
		case "TASK_SCHED_START":
			entity = 1;
			pid = 184549441u;
			break;
		case "TASK_SCHED_FINISH":
			entity = 1;
			pid = 184549442u;
			break;
		case "TASK_STOP_DATE":
			entity = 1;
			pid = 184549388u;
			break;
		case "TASK_RESUME_DATE":
			entity = 1;
			pid = 184549389u;
			break;
		case "TASK_ACT_START":
			entity = 1;
			pid = 184549390u;
			break;
		case "TASK_ACT_FINISH":
			entity = 1;
			pid = 184549391u;
			break;
		case "TASK_CONSTRAINT_DATE":
			entity = 1;
			pid = 184549393u;
			break;
		case "TASK_SCHED_DUR":
			entity = 1;
			pid = 184549443u;
			break;
		case "TASK_ACT_DUR":
			entity = 1;
			pid = 184549406u;
			break;
		case "TASK_REM_DUR":
			entity = 1;
			pid = 184549407u;
			break;
		case "TASK_LEVELING_DELAY":
			entity = 1;
			pid = 184549392u;
			break;
		case "TASK_COST":
			entity = 1;
			pid = 184549395u;
			break;
		case "TASK_OVT_COST":
			entity = 1;
			pid = 184549396u;
			break;
		case "TASK_REM_COST":
			entity = 1;
			pid = 184549397u;
			break;
		case "TASK_REM_OVT_COST":
			entity = 1;
			pid = 184549398u;
			break;
		case "TASK_ACT_COST":
			entity = 1;
			pid = 184549399u;
			break;
		case "TASK_ACT_OVT_COST":
			entity = 1;
			pid = 184549400u;
			break;
		case "TASK_CONSTRAINT_TYPE":
			entity = 1;
			pid = 184549379u;
			break;
		case "TASK_SCHED_DUR_FMT":
			entity = 1;
			pid = 184549450u;
			break;
		case "TASK_PCT_COMP":
			entity = 1;
			pid = 184549410u;
			break;
		case "TASK_PCT_WORK_COMP":
			entity = 1;
			pid = 184549411u;
			break;
		case "TASK_PHY_PCT_COMP":
			entity = 1;
			pid = 184549412u;
			break;
		case "TASK_FIXED_COST":
			entity = 1;
			pid = 184549401u;
			break;
		case "TASK_FIXED_COST_ACCRUAL":
			entity = 1;
			pid = 184549402u;
			break;
		case "EGMT_UID":
			entity = 8;
			pid = 436207617u;
			break;
		case "COMMITTED_START_DATE":
			entity = 8;
			pid = 436207641u;
			break;
		case "COMMITTED_FINISH_DATE":
			entity = 8;
			pid = 436207642u;
			break;
		case "COMMITTED_MAX_UNITS":
			entity = 8;
			pid = 436207643u;
			break;
		case "COMMITTED_WORK":
			entity = 8;
			pid = 436207644u;
			break;
		case "DRAFT_START_DATE":
			entity = 8;
			pid = 436207633u;
			break;
		case "DRAFT_FINISH_DATE":
			entity = 8;
			pid = 436207634u;
			break;
		case "DRAFT_MAX_UNITS":
			entity = 8;
			pid = 436207635u;
			break;
		case "DRAFT_WORK":
			entity = 8;
			pid = 436207636u;
			break;
		case "EGMT_NAME":
			entity = 8;
			pid = 436207618u;
			break;
		case "STATUS":
			entity = 8;
			pid = 436207645u;
			break;
		case "RES_UID":
			entity = 8;
			pid = 436207621u;
			break;
		default:
			entity = 0;
			pid = uint.MaxValue;
			return false;
		}
		return true;
	}

	public static string TryGetColumnForPID(uint pid)
	{
		return pid switch
		{
			251658257u => "ASSN_ACT_FINISH", 
			251658256u => "ASSN_ACT_START", 
			251658263u => "ASSN_ACT_COST", 
			251658250u => "ASSN_ACT_WORK", 
			251658264u => "ASSN_ACT_OVT_COST", 
			251658251u => "ASSN_ACT_OVT_WORK", 
			251658253u => "ASSN_FINISH_DATE", 
			251658295u => "ASSN_IS_CONFIRMED", 
			251658273u => "TASK_NAME", 
			251658247u => "ASSN_OVT_WORK", 
			251658274u => "ASSN_PCT_WORK_COMPLETE", 
			251658248u => "ASSN_REM_WORK", 
			251658249u => "ASSN_REM_OVT_WORK", 
			251658282u => "ASSN_REG_WORK", 
			251658243u => "RES_UID", 
			251658259u => "ASSN_COST", 
			251658246u => "ASSN_WORK", 
			251658252u => "ASSN_START_DATE", 
			251658287u => "TASK_RTF_NOTES", 
			184549391u => "TASK_ACT_FINISH", 
			184549390u => "TASK_ACT_START", 
			184549399u => "TASK_ACT_COST", 
			184549384u => "TASK_ACT_WORK", 
			184549400u => "TASK_ACT_OVT_COST", 
			184549385u => "TASK_ACT_OVT_WORK", 
			184549427u => "TASK_BUDGET_COST", 
			184549426u => "TASK_BUDGET_WORK", 
			184549393u => "TASK_CONSTRAINT_DATE", 
			184549379u => "TASK_CONSTRAINT_TYPE", 
			184549394u => "TASK_DEADLINE", 
			184549392u => "TASK_LEVELING_DELAY", 
			184549406u => "TASK_ACT_DUR", 
			184549408u => "TASK_DUR_FMT", 
			184549407u => "TASK_REM_DUR", 
			184549405u => "TASK_DUR", 
			184549402u => "TASK_FIXED_COST_ACCRUAL", 
			184549446u => "TASK_DUR_TXT", 
			184549445u => "TASK_FINISH_TXT", 
			184549444u => "TASK_START_TXT", 
			184549387u => "TASK_FINISH_DATE", 
			184549401u => "TASK_FIXED_COST", 
			184549431u => "TASK_IS_EFFORT_DRIVEN", 
			184549421u => "TASK_IS_MARKED", 
			184549430u => "TASK_IS_MILESTONE", 
			184549447u => "TASK_IS_SUMMARY", 
			184549435u => "TASK_LEVELING_ADJUSTS_ASSN", 
			184549433u => "TASK_LEVELING_DELAY", 
			184549403u => "TASK_NAME", 
			184549404u => "TASK_OPTINDX", 
			184549423u => "TASK_OUTLINE_LEVEL", 
			184549424u => "TASK_OUTLINE_NUM", 
			184549396u => "TASK_OVT_COST", 
			184549381u => "TASK_OVT_WORK", 
			184549420u => "TASK_PARENT_UID", 
			184549410u => "TASK_PCT_COMP", 
			184549411u => "TASK_PCT_WORK_COMP", 
			184549412u => "TASK_PHY_PCT_COMP", 
			184549437u => "TASK_PRIORITY", 
			184549418u => "TASK_RTF_NOTES", 
			184549415u => "TASK_REG_WORK", 
			184549397u => "TASK_REM_COST", 
			184549382u => "TASK_REM_WORK", 
			184549398u => "TASK_REM_OVT_COST", 
			184549383u => "TASK_REM_OVT_WORK", 
			184549389u => "TASK_RESUME_DATE", 
			184549448u => "TASK_IS_ROLLED_UP", 
			184549395u => "TASK_COST", 
			184549443u => "TASK_SCHED_DUR", 
			184549450u => "TASK_SCHED_DUR_FMT", 
			184549442u => "TASK_SCHED_FINISH", 
			184549441u => "TASK_SCHED_START", 
			184549380u => "TASK_WORK", 
			184549386u => "TASK_START_DATE", 
			184549388u => "TASK_STOP_DATE", 
			184549417u => "TASK_TYPE", 
			184549429u => "TASK_WBS", 
			_ => null, 
		};
	}

	private static uint GetAssnBaselineWorkPid(short i)
	{
		AssignmentContourPid result = AssignmentContourPid.BaselineWork;
		switch (i)
		{
		case 1:
			result = AssignmentContourPid.BaselineWork1;
			break;
		case 2:
			result = AssignmentContourPid.BaselineWork2;
			break;
		case 3:
			result = AssignmentContourPid.BaselineWork3;
			break;
		case 4:
			result = AssignmentContourPid.BaselineWork4;
			break;
		case 5:
			result = AssignmentContourPid.BaselineWork5;
			break;
		case 6:
			result = AssignmentContourPid.BaselineWork6;
			break;
		case 7:
			result = AssignmentContourPid.BaselineWork7;
			break;
		case 8:
			result = AssignmentContourPid.BaselineWork8;
			break;
		case 9:
			result = AssignmentContourPid.BaselineWork9;
			break;
		case 10:
			result = AssignmentContourPid.BaselineWork10;
			break;
		}
		return (uint)result;
	}

	private static uint GetAssnBaselineCostPid(short i)
	{
		AssignmentContourPid result = AssignmentContourPid.BaselineCost;
		switch (i)
		{
		case 1:
			result = AssignmentContourPid.BaselineCost1;
			break;
		case 2:
			result = AssignmentContourPid.BaselineCost2;
			break;
		case 3:
			result = AssignmentContourPid.BaselineCost3;
			break;
		case 4:
			result = AssignmentContourPid.BaselineCost4;
			break;
		case 5:
			result = AssignmentContourPid.BaselineCost5;
			break;
		case 6:
			result = AssignmentContourPid.BaselineCost6;
			break;
		case 7:
			result = AssignmentContourPid.BaselineCost7;
			break;
		case 8:
			result = AssignmentContourPid.BaselineCost8;
			break;
		case 9:
			result = AssignmentContourPid.BaselineCost9;
			break;
		case 10:
			result = AssignmentContourPid.BaselineCost10;
			break;
		}
		return (uint)result;
	}

	private static uint GetAssnBaselineBudgetWorkPid(short i)
	{
		AssignmentContourPid result = AssignmentContourPid.BaselineBudgetWork;
		switch (i)
		{
		case 1:
			result = AssignmentContourPid.BaselineBudgetWork1;
			break;
		case 2:
			result = AssignmentContourPid.BaselineBudgetWork2;
			break;
		case 3:
			result = AssignmentContourPid.BaselineBudgetWork3;
			break;
		case 4:
			result = AssignmentContourPid.BaselineBudgetWork4;
			break;
		case 5:
			result = AssignmentContourPid.BaselineBudgetWork5;
			break;
		case 6:
			result = AssignmentContourPid.BaselineBudgetWork6;
			break;
		case 7:
			result = AssignmentContourPid.BaselineBudgetWork7;
			break;
		case 8:
			result = AssignmentContourPid.BaselineBudgetWork8;
			break;
		case 9:
			result = AssignmentContourPid.BaselineBudgetWork9;
			break;
		case 10:
			result = AssignmentContourPid.BaselineBudgetWork10;
			break;
		}
		return (uint)result;
	}

	private static uint GetAssnBaselineBudgetCostPid(short i)
	{
		AssignmentContourPid result = AssignmentContourPid.BaselineBudgetCost;
		switch (i)
		{
		case 1:
			result = AssignmentContourPid.BaselineBudgetCost1;
			break;
		case 2:
			result = AssignmentContourPid.BaselineBudgetCost2;
			break;
		case 3:
			result = AssignmentContourPid.BaselineBudgetCost3;
			break;
		case 4:
			result = AssignmentContourPid.BaselineBudgetCost4;
			break;
		case 5:
			result = AssignmentContourPid.BaselineBudgetCost5;
			break;
		case 6:
			result = AssignmentContourPid.BaselineBudgetCost6;
			break;
		case 7:
			result = AssignmentContourPid.BaselineBudgetCost7;
			break;
		case 8:
			result = AssignmentContourPid.BaselineBudgetCost8;
			break;
		case 9:
			result = AssignmentContourPid.BaselineBudgetCost9;
			break;
		case 10:
			result = AssignmentContourPid.BaselineBudgetCost10;
			break;
		}
		return (uint)result;
	}

	private static uint GetTaskBaselineWorkPid(short i)
	{
		TaskContourPid result = TaskContourPid.BaselineWork;
		switch (i)
		{
		case 1:
			result = TaskContourPid.BaselineWork1;
			break;
		case 2:
			result = TaskContourPid.BaselineWork2;
			break;
		case 3:
			result = TaskContourPid.BaselineWork3;
			break;
		case 4:
			result = TaskContourPid.BaselineWork4;
			break;
		case 5:
			result = TaskContourPid.BaselineWork5;
			break;
		case 6:
			result = TaskContourPid.BaselineWork6;
			break;
		case 7:
			result = TaskContourPid.BaselineWork7;
			break;
		case 8:
			result = TaskContourPid.BaselineWork8;
			break;
		case 9:
			result = TaskContourPid.BaselineWork9;
			break;
		case 10:
			result = TaskContourPid.BaselineWork10;
			break;
		}
		return (uint)result;
	}

	private static uint GetTaskBaselineCostPid(short i)
	{
		TaskContourPid result = TaskContourPid.BaselineCost;
		switch (i)
		{
		case 1:
			result = TaskContourPid.BaselineCost1;
			break;
		case 2:
			result = TaskContourPid.BaselineCost2;
			break;
		case 3:
			result = TaskContourPid.BaselineCost3;
			break;
		case 4:
			result = TaskContourPid.BaselineCost4;
			break;
		case 5:
			result = TaskContourPid.BaselineCost5;
			break;
		case 6:
			result = TaskContourPid.BaselineCost6;
			break;
		case 7:
			result = TaskContourPid.BaselineCost7;
			break;
		case 8:
			result = TaskContourPid.BaselineCost8;
			break;
		case 9:
			result = TaskContourPid.BaselineCost9;
			break;
		case 10:
			result = TaskContourPid.BaselineCost10;
			break;
		}
		return (uint)result;
	}

	private static uint GetTaskBaselineBudgetWorkPid(short i)
	{
		TaskContourPid result = TaskContourPid.BaselineBudgetWork;
		switch (i)
		{
		case 1:
			result = TaskContourPid.BaselineBudgetWork1;
			break;
		case 2:
			result = TaskContourPid.BaselineBudgetWork2;
			break;
		case 3:
			result = TaskContourPid.BaselineBudgetWork3;
			break;
		case 4:
			result = TaskContourPid.BaselineBudgetWork4;
			break;
		case 5:
			result = TaskContourPid.BaselineBudgetWork5;
			break;
		case 6:
			result = TaskContourPid.BaselineBudgetWork6;
			break;
		case 7:
			result = TaskContourPid.BaselineBudgetWork7;
			break;
		case 8:
			result = TaskContourPid.BaselineBudgetWork8;
			break;
		case 9:
			result = TaskContourPid.BaselineBudgetWork9;
			break;
		case 10:
			result = TaskContourPid.BaselineBudgetWork10;
			break;
		}
		return (uint)result;
	}

	private static uint GetTaskBaselineBudgetCostPid(short i)
	{
		TaskContourPid result = TaskContourPid.BaselineBudgetCost;
		switch (i)
		{
		case 1:
			result = TaskContourPid.BaselineBudgetCost1;
			break;
		case 2:
			result = TaskContourPid.BaselineBudgetCost2;
			break;
		case 3:
			result = TaskContourPid.BaselineBudgetCost3;
			break;
		case 4:
			result = TaskContourPid.BaselineBudgetCost4;
			break;
		case 5:
			result = TaskContourPid.BaselineBudgetCost5;
			break;
		case 6:
			result = TaskContourPid.BaselineBudgetCost6;
			break;
		case 7:
			result = TaskContourPid.BaselineBudgetCost7;
			break;
		case 8:
			result = TaskContourPid.BaselineBudgetCost8;
			break;
		case 9:
			result = TaskContourPid.BaselineBudgetCost9;
			break;
		case 10:
			result = TaskContourPid.BaselineBudgetCost10;
			break;
		}
		return (uint)result;
	}

	private static uint GetResourceBaselineWorkPid(short i)
	{
		ResourceContourPid result = ResourceContourPid.BaselineWork;
		switch (i)
		{
		case 1:
			result = ResourceContourPid.BaselineWork1;
			break;
		case 2:
			result = ResourceContourPid.BaselineWork2;
			break;
		case 3:
			result = ResourceContourPid.BaselineWork3;
			break;
		case 4:
			result = ResourceContourPid.BaselineWork4;
			break;
		case 5:
			result = ResourceContourPid.BaselineWork5;
			break;
		case 6:
			result = ResourceContourPid.BaselineWork6;
			break;
		case 7:
			result = ResourceContourPid.BaselineWork7;
			break;
		case 8:
			result = ResourceContourPid.BaselineWork8;
			break;
		case 9:
			result = ResourceContourPid.BaselineWork9;
			break;
		case 10:
			result = ResourceContourPid.BaselineWork10;
			break;
		}
		return (uint)result;
	}

	private static uint GetResourceBaselineCostPid(short i)
	{
		ResourceContourPid result = ResourceContourPid.BaselineCost;
		switch (i)
		{
		case 1:
			result = ResourceContourPid.BaselineCost1;
			break;
		case 2:
			result = ResourceContourPid.BaselineCost2;
			break;
		case 3:
			result = ResourceContourPid.BaselineCost3;
			break;
		case 4:
			result = ResourceContourPid.BaselineCost4;
			break;
		case 5:
			result = ResourceContourPid.BaselineCost5;
			break;
		case 6:
			result = ResourceContourPid.BaselineCost6;
			break;
		case 7:
			result = ResourceContourPid.BaselineCost7;
			break;
		case 8:
			result = ResourceContourPid.BaselineCost8;
			break;
		case 9:
			result = ResourceContourPid.BaselineCost9;
			break;
		case 10:
			result = ResourceContourPid.BaselineCost10;
			break;
		}
		return (uint)result;
	}

	internal DalDataAccess(DAL dal, DataStoreEnum storeType)
	{
		InitDal(dal, storeType);
	}

	internal void InitDal(DAL dal, DataStoreEnum storeType)
	{
		if (m_store != null || m_globalStore != null || m_sraStore != null || m_entStore != null)
		{
			throw new ArgumentException("Cannot call InitDal on previously initialized DalDataAccess instance.");
		}
		switch (storeType)
		{
		case DataStoreEnum.PublishedStore:
			m_store = dal.Operational;
			break;
		case DataStoreEnum.WorkingStore:
			m_store = dal.Working;
			break;
		default:
			m_store = null;
			ULS.ShipAssertTag(926316595u, ULSCat.msoulscat_PS_ProjectOperations, false, "Unsupported DAL store type");
			break;
		}
		m_globalStore = dal.Operational;
		m_sraStore = dal.Operational;
		m_entStore = dal.Operational;
		m_engagementStore = dal.Operational;
		m_globalGuid = GetGlobalGuid();
		ULS.ShipAssertTag(926316596u, ULSCat.msoulscat_PS_ProjectOperations, m_store != null && m_globalStore != null && m_sraStore != null && m_entStore != null, "Invalid DAL store");
	}

	protected virtual IProjData NewProjData()
	{
		return new ProjData();
	}

	protected virtual ITaskData NewTaskData()
	{
		return new TaskData();
	}

	protected virtual IAssnData NewAssnData()
	{
		return new AssnData();
	}

	protected virtual IRscData NewRscData()
	{
		return new RscData();
	}

	protected virtual ICalData NewCalData()
	{
		return new CalData();
	}

	protected virtual IResourcePlanHeaderData NewResourcePlanHeaderData()
	{
		return new ResourcePlanHeaderData();
	}

	public static SqlParameter CreateParam(string parameterName, object objectValue, DbType dbType, ParameterDirection direction)
	{
		SqlParameter sqlParameter = new SqlParameter(parameterName, objectValue);
		sqlParameter.DbType = dbType;
		sqlParameter.Direction = direction;
		return sqlParameter;
	}

	public static void AddParameterIfValid(ArrayList param, string parameterName, DateTime date)
	{
		if (!CommonFunc.IsBadDate(date))
		{
			param.Add(CreateParam(parameterName, date, DbType.DateTime, ParameterDirection.Input));
		}
	}

	public static void AddParameter(ArrayList param, string parameterName, DateTime date)
	{
		if (!CommonFunc.IsBadDate(date))
		{
			param.Add(CreateParam(parameterName, date, DbType.DateTime, ParameterDirection.Input));
		}
		else
		{
			param.Add(CreateParam(parameterName, DBNull.Value, DbType.DateTime, ParameterDirection.Input));
		}
	}

	public static void AddParameterIfValid(ArrayList param, string parameterName, Guid guid)
	{
		if (guid != Guid.Empty)
		{
			param.Add(CreateParam(parameterName, guid, DbType.Guid, ParameterDirection.Input));
		}
	}

	protected static DateTime GetDateTime(object obj)
	{
		if (obj == null || obj is DBNull)
		{
			return WinConst.s_bad_date;
		}
		return (DateTime)obj;
	}

	private static IList<Guid> DataSetToGuidArray(DataSet ds)
	{
		if (ds == null)
		{
			return null;
		}
		DataTable dataTable = ds.Tables[0];
		Guid[] array = new Guid[dataTable.Rows.Count];
		int num = 0;
		foreach (DataRow row in dataTable.Rows)
		{
			ref Guid reference = ref array[num++];
			reference = (Guid)row[0];
		}
		return array;
	}

	public ChangeLog GetChangeLog(Guid docGuid, int entityID, Guid guid)
	{
		for (int i = 0; i < 5; i++)
		{
			try
			{
				if (m_useSavedStore)
				{
					switch (entityID)
					{
					case 3:
						return store.Project.ReadAssignmentChanges(guid);
					case 1:
						return store.Project.ReadTaskChanges(guid);
					}
				}
				return null;
			}
			catch (SqlException ex)
			{
				if (i >= 4 || !ex.IsDeadlockError())
				{
					throw;
				}
				Thread.Sleep(10);
			}
		}
		return null;
	}

	public virtual IProjData GetProjData(Guid docGuid)
	{
		DAL.StoreDal storeDal = (IsGlobal(docGuid) ? globalStore : store);
		DataSet projectData = storeDal.Project.GetProjectData(docGuid, Guid.Empty, ProjectDataType.Project);
		if (projectData == null || projectData.Tables[0].Rows.Count != 1)
		{
			return null;
		}
		IProjData projData = NewProjData();
		FillProjData(projData, docGuid, projectData.Tables[0].Rows[0]);
		return projData;
	}

	public static void FillProjData(IProjData data, Guid docGuid, DataRow row)
	{
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected O, but got Unknown
		ProjDataRow projDataRow = new ProjDataRow(row);
		data.projGuid = docGuid;
		data.projName = projDataRow.GetString("PROJ_NAME");
		data.projType = projDataRow.GetInt("PROJ_TYPE");
		data.fSchedFromStart = projDataRow.GetBool("PROJ_INFO_SCHED_FROM");
		data.dtStart = projDataRow.GetDateTime("PROJ_INFO_START_DATE");
		data.dtCurrent = projDataRow.GetDateTime("PROJ_INFO_CURRENT_DATE");
		data.dtStatus = projDataRow.GetDateTime("PROJ_INFO_STATUS_DATE");
		data.dtFinish = projDataRow.GetDateTime("PROJ_INFO_FINISH_DATE");
		data.projCalendar = projDataRow.GetGuid("CAL_UID");
		data.minsPerDay = projDataRow.GetShort("PROJ_OPT_MINUTES_PER_DAY");
		data.minsPerWeek = projDataRow.GetInt("PROJ_OPT_MINUTES_PER_WEEK");
		data.daysPerMonth = projDataRow.GetShort("PROJ_OPT_DAYS_PER_MONTH");
		data.defaultStartTime = projDataRow.GetDateTime("PROJ_OPT_DEF_START_TIME");
		data.defaultFinishTime = projDataRow.GetDateTime("PROJ_OPT_DEF_FINISH_TIME");
		data.fMoveActualIfLater = projDataRow.GetBool("PROJ_MOVE_ACTUAL_IF_LATER");
		data.fMoveRemainingToStatus = projDataRow.GetBool("PROJ_MOVE_REMAINING_TO_STATUS");
		data.fMoveRemainingIfEarlier = projDataRow.GetBool("PROJ_MOVE_REMAINING_IF_EARLIER");
		data.fMoveActualToStatus = projDataRow.GetBool("PROJ_MOVE_ACTUAL_TO_STATUS");
		data.fNewTasksAreManual = projDataRow.GetBool("PROJ_NEW_TASKS_ARE_MANUAL");
		data.defaultCalendar = new BasicCalendar(string.Empty, WebProjDataReader.ReadStandardWeek(projDataRow.GetByteArray("PROJ_DEF_CAL")));
		data.fixedCostAccrual = projDataRow.GetShort("PROJ_OPT_DEF_FIX_COST_ACCRUAL");
		data.taskType = projDataRow.GetShort("PROJ_OPT_DEF_TASK_TYPE");
		data.durFormat = projDataRow.GetShort("PROJ_OPT_DUR_ENTRY_FMT");
		data.fNewTasksEstimated = projDataRow.GetBool("PROJ_OPT_NEW_TASK_EST");
		data.fEffortDriven = projDataRow.GetBool("PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN");
		data.baselineCalendar = projDataRow.GetGuid("CAL_UID_BASELINE");
		if (data.baselineCalendar.Equals(Guid.Empty))
		{
			data.baselineCalendar = data.projCalendar;
		}
		data.wrkFormat = projDataRow.GetShort("PROJ_OPT_WORK_ENTRY_FMT");
		data.fEditableActualCosts = projDataRow.GetBool("PROJ_OPT_CALC_ACT_COSTS");
		data.fActualCostSpreadToStatus = projDataRow.GetBool("PROJ_OPT_SPREAD_ACT_COSTS");
		data.currencySymbol = projDataRow.GetString("PROJ_OPT_CURRENCY_SYMBOL");
		data.currencyDigits = projDataRow.GetInt("PROJ_OPT_CURRENCY_DIGITS");
		data.currencyPosition = projDataRow.GetInt("PROJ_OPT_CURRENCY_POSITION");
		data.currencyCode = projDataRow.GetString("PROJ_OPT_CURRENCY_CODE");
		data.tasksHonorConstraints = projDataRow.GetBool("PROJ_OPT_HONOR_CONSTRAINTS");
		data.trackingMode = projDataRow.GetInt("WPROJ_TRACKING_METHOD");
		data.managerGuid = projDataRow.GetGuid("WRES_UID");
		data.isVisibilityMode = projDataRow.GetBool("PROJ_IS_VISIBILITY_MODE");
	}

	public virtual ProjDataAll GetAllProjectData(Guid docGuid, int lcid)
	{
		bool success;
		return GetAllProjectData(docGuid, null, lcid, failOnInvalidData: false, out success);
	}

	public virtual ProjDataAll GetAllProjectData(Guid docGuid, Guid[] taskCustomFieldID, int lcid, bool failOnInvalidData, out bool success)
	{
		success = true;
		ProjDataAll projDataAll = new ProjDataAll();
		DAL.StoreDal storeDal = (IsGlobal(docGuid) ? globalStore : store);
		DataSet allProjectData = storeDal.Project.GetAllProjectData(docGuid, taskCustomFieldID, lcid);
		if (allProjectData == null)
		{
			return null;
		}
		DataTable dataTable = allProjectData.Tables[ProjectDal.TableNameProject];
		DataTable dataTable2 = allProjectData.Tables[ProjectDal.TableNameTask];
		DataTable dataTable3 = allProjectData.Tables[ProjectDal.TableNameAssignment];
		DataTable dataTable4 = allProjectData.Tables[ProjectDal.TableNameResource];
		DataTable dataTable5 = allProjectData.Tables[ProjectDal.TableNameCalendar];
		DataTable dataTable6 = allProjectData.Tables[ProjectDal.TableNameCustomFieldsTask];
		if (dataTable == null || dataTable2 == null || dataTable3 == null || dataTable4 == null || dataTable5 == null)
		{
			return null;
		}
		if (dataTable.Rows.Count != 1)
		{
			return null;
		}
		projDataAll.projData = NewProjData();
		FillProjData(projDataAll.projData, docGuid, dataTable.Rows[0]);
		int count = dataTable2.Rows.Count;
		Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>(count);
		if (count > 0)
		{
			projDataAll.taskData = new ITaskData[count];
			for (int i = 0; i < count; i++)
			{
				ProjDataRow projDataRow = new ProjDataRow(dataTable2.Rows[i]);
				Guid guid = projDataRow.GetGuid("TASK_UID");
				projDataAll.taskData[i] = NewTaskData();
				dictionary[guid] = i;
				FillTaskData(projDataAll.taskData[i], guid, projDataRow);
				FixupTaskData(projDataAll.taskData[i]);
			}
		}
		int count2 = dataTable3.Rows.Count;
		if (count2 > 0)
		{
			projDataAll.assnData = new IAssnData[count2];
			for (int j = 0; j < count2; j++)
			{
				ProjDataRow projDataRow2 = new ProjDataRow(dataTable3.Rows[j]);
				Guid guid2 = projDataRow2.GetGuid("ASSN_UID");
				projDataAll.assnData[j] = NewAssnData();
				success &= FillAssignmentData(projDataAll.assnData[j], guid2, docGuid, projDataRow2, getSRA: false, useSavedStore: false);
			}
		}
		int count3 = dataTable4.Rows.Count;
		if (count3 > 0)
		{
			projDataAll.rscData = new IRscData[count3];
			for (int k = 0; k < count3; k++)
			{
				ProjDataRow projDataRow3 = new ProjDataRow(dataTable4.Rows[k]);
				Guid guid3 = projDataRow3.GetGuid("RES_UID");
				projDataAll.rscData[k] = NewRscData();
				FillResourceData(projDataAll.rscData[k], guid3, projDataRow3);
			}
		}
		int count4 = dataTable5.Rows.Count;
		if (count4 > 0)
		{
			projDataAll.calData = new ICalData[count4];
			for (int l = 0; l < count4; l++)
			{
				ProjDataRow projDataRow4 = new ProjDataRow(dataTable5.Rows[l]);
				Guid guid4 = projDataRow4.GetGuid("CAL_UID");
				projDataAll.calData[l] = NewCalData();
				FillCalendarData(projDataAll.calData[l], guid4, projDataRow4);
			}
		}
		int num = dataTable6?.Rows.Count ?? 0;
		if (num > 0 && count > 0)
		{
			for (int m = 0; m < num; m++)
			{
				DataRow dataRow = dataTable6.Rows[m];
				Guid key = (Guid)dataRow[1];
				bool multivalued = !dataRow.IsNull("MD_PROP_MAX_VALUES") && 1 < (int)dataRow["MD_PROP_MAX_VALUES"];
				object ltFullValue = ((!dataRow.IsNull("LT_VALUE_FULL")) ? dataRow["LT_VALUE_FULL"] : null);
				if (dictionary.ContainsKey(key))
				{
					FillCustomFieldData(projDataAll.taskData[dictionary[key]], dataRow, ltFullValue, multivalued);
				}
			}
		}
		success = success || !failOnInvalidData;
		return projDataAll;
	}

	protected bool IsGlobal(Guid guid)
	{
		return m_globalGuid.Equals(guid);
	}

	public virtual DataSet GetProjectData(Guid projectUid, Guid entityUid, ProjectDataType type)
	{
		return store.Project.GetProjectData(projectUid, entityUid, type);
	}

	public virtual Dictionary<string, DataSet> GetProjectData(IEnumerable<Guid> projectUids, IEnumerable<Guid> entityUids, ProjectDataType type)
	{
		return store.Project.GetProjectData(projectUids.ToArray(), entityUids.ToArray(), type);
	}

	private Guid GetGlobalGuid()
	{
		DataSet projectData = globalStore.Project.GetProjectData(Guid.Empty, Guid.Empty, ProjectDataType.Global);
		if (projectData == null || projectData.Tables[0].Rows.Count != 1)
		{
			return WinConst.s_bad_guid;
		}
		ProjDataRow projDataRow = new ProjDataRow(projectData.Tables[0].Rows[0]);
		return projDataRow.GetGuid("PROJ_UID");
	}

	public virtual Guid GetGlobalDocGuid()
	{
		return m_globalGuid;
	}

	public virtual IProjData[] GetAllProjects()
	{
		DataSet projectData = GetProjectData(Guid.Empty, Guid.Empty, ProjectDataType.ProjectsList);
		if (projectData == null || projectData.Tables[0].Rows.Count < 1)
		{
			return null;
		}
		int count = projectData.Tables[0].Rows.Count;
		IProjData[] array = new IProjData[count];
		for (int i = 0; i < count; i++)
		{
			ProjDataRow projDataRow = new ProjDataRow(projectData.Tables[0].Rows[i]);
			array[i] = NewProjData();
			array[i].projGuid = projDataRow.GetGuid("PROJ_UID");
			array[i].projName = projDataRow.GetString("PROJ_NAME");
			array[i].projType = projDataRow.GetInt("PROJ_TYPE");
		}
		return array;
	}

	public virtual void Release(Guid docGuid)
	{
	}

	public void FixupTaskData(ITaskData taskData)
	{
		if (taskData.pctComplete > 0.0 && taskData.dtActualStart == WinConst.s_bad_date)
		{
			taskData.dtActualStart = taskData.dtStart;
		}
	}

	public virtual ITaskData GetDataForTask(Guid docGuid, Guid guidTask)
	{
		DataSet projectData = GetProjectData(docGuid, guidTask, m_useSubmittedStore ? ProjectDataType.TaskSubmitted : (m_useSavedStore ? ProjectDataType.TaskSaved : ProjectDataType.Task));
		if (projectData == null || projectData.Tables[0].Rows.Count != 1)
		{
			return null;
		}
		ITaskData taskData = NewTaskData();
		ProjDataRow dr = new ProjDataRow(projectData.Tables[0].Rows[0]);
		FillTaskData(taskData, guidTask, dr);
		return taskData;
	}

	public static void FillTaskData(ITaskData data, Guid guidTask, ProjDataRow dr)
	{
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		data.taskGuid = guidTask;
		data.calGuid = dr.GetGuid("TASK_CAL_UID");
		data.wrkTotal = dr.GetWork("TASK_WORK");
		data.wrkRegular = dr.GetWork("TASK_REG_WORK");
		data.wrkOvt = dr.GetWork("TASK_OVT_WORK");
		data.wrkRemaining = dr.GetWork("TASK_REM_WORK");
		data.wrkRemainingOvt = dr.GetWork("TASK_REM_OVT_WORK");
		data.wrkActual = dr.GetWork("TASK_ACT_WORK");
		data.wrkActualOvt = dr.GetWork("TASK_ACT_OVT_WORK");
		data.dtStart = dr.GetDateTime("TASK_SCHED_START");
		data.dtFinish = dr.GetDateTime("TASK_SCHED_FINISH");
		data.dtStop = dr.GetDateTime("TASK_STOP_DATE");
		data.dtResume = dr.GetDateTime("TASK_RESUME_DATE");
		data.dtActualStart = dr.GetDateTime("TASK_ACT_START");
		data.dtActualFinish = dr.GetDateTime("TASK_ACT_FINISH");
		data.dtConstraint = dr.GetDateTime("TASK_CONSTRAINT_DATE");
		data.dtDeadline = dr.GetDateTime("TASK_DEADLINE");
		data.durTotal = dr.GetRelTime("TASK_SCHED_DUR");
		data.durActual = dr.GetRelTime("TASK_ACT_DUR");
		data.durRemaining = dr.GetRelTime("TASK_REM_DUR");
		data.durDelay = dr.GetRelTime("TASK_LEVELING_DELAY");
		data.costTotal = dr.GetCost("TASK_COST");
		data.costOvt = dr.GetCost("TASK_OVT_COST");
		data.costRemaining = dr.GetCost("TASK_REM_COST");
		data.costRemainingOvt = dr.GetCost("TASK_REM_OVT_COST");
		data.costActual = dr.GetCost("TASK_ACT_COST");
		data.costActualOvt = dr.GetCost("TASK_ACT_OVT_COST");
		data.workBudget = dr.GetWork("TASK_BUDGET_WORK");
		data.costBudget = dr.GetCost("TASK_BUDGET_COST");
		data.hwdtb = null;
		data.hawdtb = null;
		data.consType = (short)dr.GetInt("TASK_CONSTRAINT_TYPE");
		data.name = dr.GetString("TASK_NAME");
		data.optindx = dr.GetDouble("TASK_OPTINDX");
		data.fSummary = dr.GetBool("TASK_IS_SUMMARY");
		data.type = dr.GetShort("TASK_TYPE");
		data.fSubProj = dr.GetBool("TASK_IS_SUBPROJ");
		data.fMilestone = dr.GetBool("TASK_IS_MILESTONE");
		data.durFormat = dr.GetShort("TASK_SCHED_DUR_FMT");
		data.fElapsed = (data.durFormat & 1) == 0;
		data.parentGuid = dr.GetGuid("TASK_PARENT_UID");
		data.pctComplete = dr.GetInt("TASK_PCT_COMP");
		data.pctWrkComplete = dr.GetInt("TASK_PCT_WORK_COMP");
		data.phyPctComplete = dr.GetInt("TASK_PHY_PCT_COMP");
		data.fAssnRollup = dr.GetBool("TASK_IS_ROLLUP_ASSN");
		data.fCostIsValid = dr.GetBool("TASK_COST_IS_VALID");
		data.fixedCost = dr.GetCost("TASK_FIXED_COST");
		data.fixedCostAccrual = dr.GetShort("TASK_FIXED_COST_ACCRUAL");
		data.publishedNotes = dr.GetByteArray("TASK_RTF_NOTES");
		data.publishedGuid = dr.GetGuid("TASK_PUBLISHED_UID");
		data.fIsMarked = dr.GetBool("TASK_IS_MARKED");
		data.outlineLevel = dr.GetShort("TASK_OUTLINE_LEVEL");
		data.outlineNumber = dr.GetString("TASK_OUTLINE_NUM");
		data.displayId = dr.GetInt("TASK_ID");
		data.winprojUniqueId = dr.GetInt("TASK_WINPROJ_UNIQUE_ID");
		data.wbs = dr.GetString("TASK_WBS");
		data.linkedIssues = dr.GetInt("WOBJ_ISSUE_REF_CNT");
		data.linkedDocs = dr.GetInt("WOBJ_DOC_REF_CNT");
		data.linkedRisks = dr.GetInt("WOBJ_RISK_REF_CNT");
		data.linkedOther = dr.GetInt("WOBJ_OTHER_REF_CNT");
		data.fIgnoreResourceCalendar = dr.GetBool("TASK_IGNORES_RES_CAL");
		data.Priority = dr.GetInt("TASK_PRIORITY");
		data.EffortDriven = dr.GetBool("TASK_IS_EFFORT_DRIVEN");
		data.Rolledup = dr.GetBool("TASK_IS_ROLLED_UP");
		data.External = dr.GetBool("TASK_IS_EXTERNAL");
		data.LevelingAdjustsAssignment = dr.GetBool("TASK_LEVELING_ADJUSTS_ASSN");
		data.fActive = dr.GetBool("TASK_IS_ACTIVE");
		data.fFreeform = dr.GetBool("TASK_IS_MANUAL");
		data.dtFreeformStart = dr.GetDateTime("TASK_START_DATE");
		data.dtFreeformFinish = dr.GetDateTime("TASK_FINISH_DATE");
		data.durFreeform = dr.GetRelTime("TASK_DUR");
		data.durFreeformFormat = dr.GetShort("TASK_DUR_FMT");
		object value = dr.GetValue("TASK_START_TXT");
		data.freeformStartString = ((value is DBNull) ? null : ((string)value));
		value = dr.GetValue("TASK_FINISH_TXT");
		data.freeformFinishString = ((value is DBNull) ? null : ((string)value));
		value = dr.GetValue("TASK_DUR_TXT");
		data.freeformDurationString = ((value is DBNull) ? null : ((string)value));
		if (data is TaskRow taskRow)
		{
			((TaskExternalData)taskRow).CompleteThrough = AbsDateTime.op_Implicit(dr.GetDateTime("TASK_COMPLETE_THROUGH"));
		}
	}

	protected static ArrayList CreateTaskParameters(ITaskData data, bool create)
	{
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d9: Unknown result type (might be due to invalid IL or missing references)
		DateTime utcNow = DateTime.UtcNow;
		ArrayList arrayList = new ArrayList(50);
		arrayList.Add(CreateParam("@TASK_UID", data.taskGuid, DbType.Guid, ParameterDirection.Input));
		AddParameterIfValid(arrayList, "@TASK_CAL_UID", data.calGuid);
		arrayList.Add(CreateParam("@TASK_WORK", data.wrkTotal, DbType.Double, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_REG_WORK", data.wrkRegular, DbType.Double, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_OVT_WORK", data.wrkOvt, DbType.Double, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_REM_WORK", data.wrkRemaining, DbType.Double, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_REM_OVT_WORK", data.wrkRemainingOvt, DbType.Double, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_ACT_WORK", data.wrkActual, DbType.Double, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_ACT_OVT_WORK", data.wrkActualOvt, DbType.Double, ParameterDirection.Input));
		AddParameterIfValid(arrayList, "@TASK_SCHED_START", data.dtStart);
		AddParameterIfValid(arrayList, "@TASK_SCHED_FINISH", data.dtFinish);
		AddParameterIfValid(arrayList, "@TASK_STOP_DATE", data.dtStop);
		AddParameterIfValid(arrayList, "@TASK_RESUME_DATE", data.dtResume);
		AddParameter(arrayList, "@TASK_ACT_START", data.dtActualStart);
		AddParameter(arrayList, "@TASK_ACT_FINISH", data.dtActualFinish);
		AddParameterIfValid(arrayList, "@TASK_CONSTRAINT_DATE", data.dtConstraint);
		AddParameter(arrayList, "@TASK_DEADLINE", data.dtDeadline);
		arrayList.Add(CreateParam("@TASK_SCHED_DUR", data.durTotal.Units, DbType.Int32, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_ACT_DUR", data.durActual.Units, DbType.Int32, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_REM_DUR", data.durRemaining.Units, DbType.Int32, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_LEVELING_DELAY", data.durDelay.Units, DbType.Int32, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_COST", data.costTotal, DbType.Double, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_OVT_COST", data.costOvt, DbType.Double, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_REM_COST", data.costRemaining, DbType.Double, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_REM_OVT_COST", data.costRemainingOvt, DbType.Double, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_ACT_COST", data.costActual, DbType.Double, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_ACT_OVT_COST", data.costActualOvt, DbType.Double, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_CONSTRAINT_TYPE", data.consType, DbType.Int16, ParameterDirection.Input));
		if (data.name != null)
		{
			arrayList.Add(CreateParam("@TASK_NAME", data.name, DbType.String, ParameterDirection.Input));
		}
		else
		{
			arrayList.Add(CreateParam("@TASK_NAME", DBNull.Value, DbType.String, ParameterDirection.Input));
		}
		arrayList.Add(CreateParam("@TASK_OPTINDX", System.Convert.ToDecimal(data.optindx), DbType.Decimal, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_IS_SUMMARY", data.fSummary, DbType.Boolean, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_TYPE", data.type, DbType.Int16, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_IS_SUBPROJ", data.fSubProj, DbType.Boolean, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_IS_MILESTONE", data.fMilestone, DbType.Boolean, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_SCHED_DUR_FMT", data.durFormat, DbType.Int16, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_PARENT_UID", (data.parentGuid == Guid.Empty) ? DBNull.Value : ((object)data.parentGuid), DbType.Guid, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_PCT_COMP", Microsoft.Office.Project.Server.BusinessLayer.Convert.ToDatabase.FromDataEdit.PercentComplete(data.pctComplete), DbType.Int16, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_PCT_WORK_COMP", Microsoft.Office.Project.Server.BusinessLayer.Convert.ToDatabase.FromDataEdit.PercentComplete(data.pctWrkComplete), DbType.Int16, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_PHY_PCT_COMP", Microsoft.Office.Project.Server.BusinessLayer.Convert.ToDatabase.FromDataEdit.PercentComplete(data.phyPctComplete), DbType.Int16, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_IS_ROLLUP_ASSN", data.fAssnRollup, DbType.Boolean, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_COST_IS_VALID", data.fCostIsValid, DbType.Boolean, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_FIXED_COST", data.fixedCost, DbType.Double, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_FIXED_COST_ACCRUAL", data.fixedCostAccrual, DbType.Int16, ParameterDirection.Input));
		if (data.publishedNotes != null && data.publishedNotes.Data != null)
		{
			arrayList.Add(CreateParam("@TASK_RTF_NOTES", data.publishedNotes.Data, DbType.Binary, ParameterDirection.Input));
		}
		else
		{
			arrayList.Add(CreateParam("@TASK_RTF_NOTES", DBNull.Value, DbType.Binary, ParameterDirection.Input));
		}
		if (!create)
		{
			arrayList.Add(CreateParam("@TASK_PUBLISHED_UID", data.publishedGuid, DbType.Guid, ParameterDirection.Input));
		}
		arrayList.Add(CreateParam("@TASK_IS_MARKED", data.fIsMarked, DbType.Boolean, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_OUTLINE_LEVEL", data.outlineLevel, DbType.Int16, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_OUTLINE_NUM", data.outlineNumber, DbType.String, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_ID", data.displayId, DbType.Int32, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_WINPROJ_UNIQUE_ID", data.winprojUniqueId, DbType.Int32, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_WBS", data.wbs, DbType.String, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_IS_ACTIVE", data.fActive, DbType.Boolean, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_IS_MANUAL", data.fFreeform, DbType.Boolean, ParameterDirection.Input));
		AddParameterIfValid(arrayList, "@TASK_START_DATE", data.fFreeform ? data.dtFreeformStart : data.dtStart);
		AddParameterIfValid(arrayList, "@TASK_FINISH_DATE", data.fFreeform ? data.dtFreeformFinish : data.dtFinish);
		arrayList.Add(CreateParam("@TASK_DUR", data.fFreeform ? data.durFreeform.Units : data.durTotal.Units, DbType.Int32, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_DUR_FMT", data.fFreeform ? data.durFreeformFormat : data.durFormat, DbType.Int16, ParameterDirection.Input));
		if (data.freeformStartString != null)
		{
			arrayList.Add(CreateParam("@TASK_START_TXT", data.freeformStartString, DbType.String, ParameterDirection.Input));
		}
		if (data.freeformFinishString != null)
		{
			arrayList.Add(CreateParam("@TASK_FINISH_TXT", data.freeformFinishString, DbType.String, ParameterDirection.Input));
		}
		if (data.freeformDurationString != null)
		{
			arrayList.Add(CreateParam("@TASK_DUR_TXT", data.freeformDurationString, DbType.String, ParameterDirection.Input));
		}
		AddParameterIfValid(arrayList, "@MOD_DATE", utcNow);
		if (create)
		{
			AddParameterIfValid(arrayList, "@CREATED_DATE", utcNow);
		}
		return arrayList;
	}

	public virtual int UpdateSavedTask(ITaskData data, Guid projGuid, Guid resID, ChangeLog changes)
	{
		if (data.publishedGuid == Guid.Empty)
		{
			throw new Exception("UpdateSavedTask() method can only update personal copies of saved tasks.");
		}
		ArrayList arrayList = CreateTaskParameters(data, create: false);
		arrayList.Add(CreateParam("@RES_UID", resID, DbType.Guid, ParameterDirection.Input));
		if (changes != null)
		{
			changes.Guid = data.publishedGuid;
			arrayList.Add(CreateParam("@CHANGEDATA", changes.ToBytes().Data, DbType.Binary, ParameterDirection.Input));
		}
		if (data.HasCustomFields)
		{
			UpdateCustomFieldsInSaved(data, projGuid);
		}
		for (int i = 0; i < 5; i++)
		{
			try
			{
				return store.Project.UpdateProjectData("MSP_DATAEDIT_SET_TASKSAVED_DATA", arrayList);
			}
			catch (SqlException ex)
			{
				if (i >= 4 || !ex.IsDeadlockError())
				{
					throw;
				}
				Thread.Sleep(10);
			}
		}
		return -1;
	}

	public virtual List<Guid> GetTaskChildren(Guid docGuid, Guid guidTask)
	{
		DataSet projectData = GetProjectData(docGuid, guidTask, ProjectDataType.TaskChildren);
		return DataSetToGuidArray(projectData).ToList();
	}

	public virtual int SetTaskParentGuid(Guid projUid, Guid newParentUid, Guid oldParentUid, Guid taskUid)
	{
		return 0;
	}

	private IEnumerable<ILinkData> GetLinksFromDS(DataSet ds)
	{
		return from dr in ds.Tables[0].Rows.OfType<DataRow>()
			select CreateLinkFromDr(dr);
	}

	public virtual IEnumerable<ILinkData> GetLinksWhereTaskIsSuccessorRich(Guid docGuid, Guid guidTask)
	{
		return GetLinksFromDS(GetProjectData(docGuid, guidTask, ProjectDataType.AllSucc));
	}

	public virtual IEnumerable<ILinkData> GetLinksWhereTaskIsPredecessorRich(Guid docGuid, Guid guidTask)
	{
		return GetLinksFromDS(GetProjectData(docGuid, guidTask, ProjectDataType.AllPreds));
	}

	public virtual Guid[] GetLinksWhereTaskIsSuccessor(Guid docGuid, Guid guidTask)
	{
		return (from link in GetLinksWhereTaskIsSuccessorRich(docGuid, guidTask)
			select link.linkGuid).ToArray();
	}

	public virtual Guid[] GetLinksWhereTaskIsPredecessor(Guid docGuid, Guid guidTask)
	{
		return (from link in GetLinksWhereTaskIsPredecessorRich(docGuid, guidTask)
			select link.linkGuid).ToArray();
	}

	public virtual IRscData GetDataForResource(Guid docGuid, Guid guidRsc)
	{
		DataSet projectData = GetProjectData(docGuid, guidRsc, ProjectDataType.Resource);
		if (projectData == null || projectData.Tables[0].Rows.Count != 1)
		{
			return null;
		}
		IRscData rscData = NewRscData();
		ProjDataRow dr = new ProjDataRow(projectData.Tables[0].Rows[0]);
		FillResourceData(rscData, guidRsc, dr);
		return rscData;
	}

	public static void InitCostResource(IRscData data)
	{
		data.rateStd = 1.0;
		data.rateOvt = 0.0;
		data.costPerUse = 0.0;
		data.unitsAvailable = 10000.0;
	}

	public static void FillResourceData(IRscData data, Guid guidRsc, ProjDataRow dr)
	{
		data.rscGuid = guidRsc;
		data.entRscGuid = guidRsc;
		data.calGuid = guidRsc;
		data.defaultOwnerGuid = dr.GetGuid("RES_DEF_ASSN_OWNER");
		data.wrkTotal = dr.GetWork("RES_WORK");
		data.wrkRegular = dr.GetWork("RES_REG_WORK");
		data.wrkOvt = dr.GetWork("RES_OVT_WORK");
		data.wrkRemaining = dr.GetWork("RES_REM_WORK");
		data.wrkRemainingOvt = dr.GetWork("RES_REM_OVT_WORK");
		data.wrkActual = dr.GetWork("RES_ACT_WORK");
		data.wrkActualOvt = dr.GetWork("RES_ACT_OVT_WORK");
		data.dtStart = dr.GetDateTime("RES_ASSN_START");
		data.dtFinish = dr.GetDateTime("RES_ASSN_FINISH");
		data.dtFrom = dr.GetDateTime("RES_AVAIL_FROM");
		data.dtTo = dr.GetDateTime("RES_AVAIL_TO");
		data.costTotal = dr.GetCost("RES_COST");
		data.costOvt = dr.GetCost("RES_OVT_COST");
		data.costRemaining = dr.GetCost("RES_REM_COST");
		data.costRemainingOvt = dr.GetCost("RES_REM_OVT_COST");
		data.costActual = dr.GetCost("RES_ACT_COST");
		data.costActualOvt = dr.GetCost("RES_ACT_OVT_COST");
		data.workBudget = dr.GetWork("RES_BUDGET_WORK");
		data.costBudget = dr.GetCost("RES_BUDGET_COST");
		data.rateStd = GeneralConvert.DoubleFromWinProjCostRate(dr.GetDouble("RES_STD_RATE"));
		data.rateOvt = GeneralConvert.DoubleFromWinProjCostRate(dr.GetDouble("RES_OVT_RATE"));
		data.costPerUse = dr.GetCost("RES_COST_PER_USE");
		data.unitsAvailable = dr.GetDouble("RES_MAX_UNITS");
		ByteArray byteArray = dr.GetByteArray("RES_RATES_TABLE");
		data.rateTableA = ByteArrayConvert.GetCostRateTable(byteArray, 61u);
		data.rateTableB = ByteArrayConvert.GetCostRateTable(byteArray, 62u);
		data.rateTableC = ByteArrayConvert.GetCostRateTable(byteArray, 63u);
		data.rateTableD = ByteArrayConvert.GetCostRateTable(byteArray, 64u);
		data.rateTableE = ByteArrayConvert.GetCostRateTable(byteArray, 65u);
		byteArray = dr.GetByteArray("RES_AVAILABILITY");
		data.hunits = ByteArrayConvert.GetAvailabilityContour(byteArray);
		data.accrual = dr.GetShort("RES_ACCRUE_AT");
		data.name = dr.GetString("RES_NAME");
		if (string.IsNullOrEmpty(data.name))
		{
			data.name = "DUMMY RESOURCE";
		}
		data.email = dr.GetString("WRES_EMAIL");
		data.materialLabel = dr.GetString("RES_MATERIAL_LABEL");
		data.type = (short)dr.GetResourceType("RES_TYPE");
		data.isBudget = dr.GetResourceBudgetState("RES_TYPE");
		data.isEnt = dr.GetBool("RES_IS_ENTERPRISE_RESOURCE");
		data.fCostIsValid = dr.GetBool("RES_COST_IS_VALID");
		data.bookingType = dr.GetShort("RES_BOOKING_TYPE");
		data.isTeam = dr.GetBool("RES_IS_TEAM");
		if (data.type == 2)
		{
			InitCostResource(data);
		}
	}

	public virtual IRscData GetDataForEnterpriseResource(Guid guidRsc)
	{
		DataSet projectData = entStore.Project.GetProjectData(Guid.Empty, guidRsc, ProjectDataType.EnterpriseResource);
		if (projectData == null || projectData.Tables[0].Rows.Count != 1)
		{
			return null;
		}
		ProjDataRow dr = new ProjDataRow(projectData.Tables[0].Rows[0]);
		IRscData rscData = NewRscData();
		FillEnterpriseResourceData(rscData, guidRsc, dr);
		return rscData;
	}

	public static void FillEnterpriseResourceData(IRscData data, Guid guidRsc, ProjDataRow dr)
	{
		data.rscGuid = guidRsc;
		data.entRscGuid = guidRsc;
		data.calGuid = guidRsc;
		data.defaultOwnerGuid = dr.GetGuid("RES_DEF_ASSN_OWNER");
		data.dtFrom = dr.GetDateTime("RES_AVAIL_FROM");
		data.dtTo = dr.GetDateTime("RES_AVAIL_TO");
		data.rateStd = GeneralConvert.DoubleFromWinProjCostRate(dr.GetDouble("RES_STD_RATE"));
		data.rateOvt = GeneralConvert.DoubleFromWinProjCostRate(dr.GetDouble("RES_OVT_RATE"));
		data.costPerUse = dr.GetDouble("RES_COST_PER_USE");
		data.unitsAvailable = dr.GetDouble("RES_MAX_UNITS");
		ByteArray byteArray = dr.GetByteArray("RES_RATES_TABLE");
		data.rateTableA = ByteArrayConvert.GetCostRateTable(byteArray, 61u);
		data.rateTableB = ByteArrayConvert.GetCostRateTable(byteArray, 62u);
		data.rateTableC = ByteArrayConvert.GetCostRateTable(byteArray, 63u);
		data.rateTableD = ByteArrayConvert.GetCostRateTable(byteArray, 64u);
		data.rateTableE = ByteArrayConvert.GetCostRateTable(byteArray, 65u);
		byteArray = dr.GetByteArray("RES_AVAILABILITY");
		data.hunits = ByteArrayConvert.GetAvailabilityContour(byteArray);
		data.accrual = dr.GetShort("RES_ACCRUE_AT");
		data.name = dr.GetString("RES_NAME");
		data.email = dr.GetString("WRES_EMAIL");
		data.materialLabel = dr.GetString("RES_MATERIAL_LABEL");
		data.isInactive = Microsoft.Office.Project.Server.BusinessLayer.Resource.IsInactivated(dr.GetInt("RES_TYPE"));
		data.type = (short)dr.GetResourceType("RES_TYPE");
		data.isBudget = dr.GetResourceBudgetState("RES_TYPE");
		data.isEnt = true;
		data.fCostIsValid = true;
		data.isTeam = dr.GetBool("RES_IS_TEAM");
		data.bookingType = dr.GetShort("RES_BOOKING_TYPE");
		if (data.type == 2)
		{
			InitCostResource(data);
		}
	}

	public virtual Guid GetGlobalStandardCalendarGuid()
	{
		Guid result = Guid.Empty;
		CalendarTableDataSet enterpriseStandardCalendar = entStore.Project.GetEnterpriseStandardCalendar();
		if (enterpriseStandardCalendar.Calendars.Count > 0)
		{
			result = enterpriseStandardCalendar.Calendars[0].CAL_UID;
		}
		return result;
	}

	public virtual ICalData GetDataForCalendar(Guid docGuid, Guid guidCal)
	{
		DataSet projectData = GetProjectData(docGuid, guidCal, ProjectDataType.Calendar);
		if (projectData == null || projectData.Tables[0].Rows.Count != 1)
		{
			return null;
		}
		ICalData calData = NewCalData();
		ProjDataRow dr = new ProjDataRow(projectData.Tables[0].Rows[0]);
		FillCalendarData(calData, guidCal, dr);
		return calData;
	}

	public virtual ICalData[] GetDatalForAllEnterpriseCalendars()
	{
		DataSet projectData = entStore.Project.GetProjectData(Guid.Empty, Guid.Empty, ProjectDataType.AllEnterpriseCalendars);
		return GetCalendarDataFromDataSet(projectData, isBaseCalendar: true);
	}

	public virtual ICalData GetDataForEnterpriseCalendar(Guid guidCal)
	{
		DataSet projectData = entStore.Project.GetProjectData(Guid.Empty, guidCal, ProjectDataType.EnterpriseCalendar);
		if (projectData == null || projectData.Tables[0].Rows.Count != 1)
		{
			return null;
		}
		ICalData[] calendarDataFromDataSet = GetCalendarDataFromDataSet(projectData);
		if (calendarDataFromDataSet != null && calendarDataFromDataSet.Length == 1)
		{
			ProjDataRow projDataRow = new ProjDataRow(projectData.Tables[0].Rows[0]);
			bool flag = projDataRow.GetBool("CAL_IS_BASE_CAL");
			calendarDataFromDataSet[0].fIsBase = flag;
			calendarDataFromDataSet[0].fIsResCal = !flag;
			return calendarDataFromDataSet[0];
		}
		return null;
	}

	public virtual ICalData[] GetDataForEnterpriseCalendars(Guid[] guidCals, bool isBaseCalendar)
	{
		DataSet enterpriseCalendars = entStore.Project.ReadEnterpriseCalendars(guidCals, isBaseCalendar);
		return GetCalendarDataFromDataSet(enterpriseCalendars, isBaseCalendar);
	}

	public ICalData[] GetCalendarDataFromDataSet(DataSet enterpriseCalendars, bool isBaseCalendar)
	{
		ICalData[] calendarDataFromDataSet = GetCalendarDataFromDataSet(enterpriseCalendars);
		if (calendarDataFromDataSet == null)
		{
			return null;
		}
		for (int i = 0; i < calendarDataFromDataSet.Length; i++)
		{
			calendarDataFromDataSet[i].fIsBase = isBaseCalendar;
			calendarDataFromDataSet[i].fIsResCal = !isBaseCalendar;
		}
		return calendarDataFromDataSet;
	}

	public ICalData[] GetCalendarDataFromDataSet(DataSet enterpriseCalendars)
	{
		ProjectErrorInformation errorInformation = null;
		ICalData[] calendarDataFromDataSet = GetCalendarDataFromDataSet(enterpriseCalendars, ref errorInformation);
		ULS.ShipAssertTag(926316598u, ULSCat.msoulscat_PS_ProjectOperations, errorInformation == null);
		return calendarDataFromDataSet;
	}

	public ICalData[] GetCalendarDataFromDataSet(DataSet enterpriseCalendars, ref ProjectErrorInformation errorInformation)
	{
		if (enterpriseCalendars == null || enterpriseCalendars.Tables[0].Rows.Count < 1)
		{
			return new CalData[0];
		}
		PhysicalCalendarsDataTableAdapter physicalCalendarsDataTableAdapter = new PhysicalCalendarsDataTableAdapter(enterpriseCalendars.Tables[0]);
		int count = physicalCalendarsDataTableAdapter.Count;
		ICalData[] array = new ICalData[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = GetCalendarDataFromDataRow(physicalCalendarsDataTableAdapter, i, ref errorInformation);
		}
		return array;
	}

	public ICalData GetCalendarDataFromDataRow(PhysicalCalendarsDataTableAdapter mspCalendarsDataTable, int rowNumber, ref ProjectErrorInformation errorInformation)
	{
		ProjDataRow projDataRow = new ProjDataRow(mspCalendarsDataTable.Table.Rows[rowNumber]);
		ICalData calData = NewCalData();
		string calendarName = string.Empty;
		if (mspCalendarsDataTable.Table.Columns.Contains("CAL_NAME"))
		{
			calendarName = projDataRow.GetString("CAL_NAME");
		}
		if (mspCalendarsDataTable.Table.Columns.Contains("CAL_INFO"))
		{
			ByteArray byteArray = projDataRow.GetByteArray("CAL_INFO");
			FillCalendarInfo(calData, byteArray, calendarName, ref errorInformation);
		}
		calData.calGuid = projDataRow.GetGuid("CAL_UID");
		if (mspCalendarsDataTable.Table.Columns.Contains("CAL_BASE_UID"))
		{
			calData.calInfo.BaseCalendarGuid = projDataRow.GetGuid("CAL_BASE_UID");
		}
		return calData;
	}

	public static void FillCalendarData(ICalData data, Guid guidCal, ProjDataRow dr)
	{
		data.calGuid = guidCal;
		string text = dr.GetString("CAL_NAME");
		if (string.IsNullOrEmpty(text))
		{
			text = "NO NAME";
		}
		Guid guid = dr.GetGuid("CAL_BASE_UID");
		bool flag = dr.GetBool("CAL_IS_BASE_CAL");
		ByteArray byteArray = dr.GetByteArray("CAL_INFO");
		ProjectErrorInformation errorInformation = null;
		FillCalendarInfo(data, byteArray, text, ref errorInformation);
		ULS.ShipAssertTag(926316599u, ULSCat.msoulscat_PS_ProjectOperations, errorInformation == null);
		data.fIsResCal = !flag;
		data.fIsBase = flag;
		if (!data.fIsBase)
		{
			if (guid == WinConst.s_cal_default_guid)
			{
				guid = WinConst.s_bad_guid;
			}
			data.calInfo.BaseCalendarGuid = guid;
		}
		ULS.ShipAssertTag(926316600u, ULSCat.msoulscat_PS_ProjectOperations, !data.calInfo.BaseCalendarGuid.Equals(data.calGuid));
	}

	public static void FillCalendarInfo(ICalData data, ByteArray binaryCalendarInformation, string calendarName, ref ProjectErrorInformation errorInformation)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		CalendarBuilder val = new CalendarBuilder();
		val.Name = calendarName;
		WebProjDataReader.GetCalendarInfo(binaryCalendarInformation, val);
		data.calInfo = (BasicCalendar)(object)val.ToCalendar(ref errorInformation, false, true);
	}

	public virtual ILinkData GetDataForLink(Guid docGuid, Guid linkGuid)
	{
		DataSet projectData = GetProjectData(docGuid, linkGuid, ProjectDataType.Link);
		if (projectData == null || projectData.Tables[0].Rows.Count != 1)
		{
			return null;
		}
		return CreateLinkFromDr(projectData.Tables[0].Rows[0]);
	}

	protected virtual ILinkData CreateLinkFromDr(DataRow dr)
	{
		ILinkData linkData = new LinkData();
		linkData.linkGuid = dr.Field<Guid>("LINK_UID");
		linkData.predecessorTaskGuid = dr.Field<Guid>("LINK_PRED_UID");
		linkData.successorTaskGuid = dr.Field<Guid>("LINK_SUCC_UID");
		linkData.linkType = dr.Field<short>("LINK_TYPE");
		linkData.linkLagFormat = dr.Field<short>("LINK_LAG_FMT");
		linkData.linkLag = dr.Field<int>("LINK_LAG");
		return linkData;
	}

	public virtual IEngagementData GetDataForEngagement(Guid docGuid, Guid engagementGuid)
	{
		HashSet<Guid> hashSet = new HashSet<Guid>();
		hashSet.Add(engagementGuid);
		EngagementDataSet engagementDataSet = engagementStore.Engagement.ReadEngagements(hashSet);
		if (engagementDataSet == null || engagementDataSet.Engagements.Count != 1)
		{
			return null;
		}
		return CreateIEngagementDataFromEngagementDataSet(engagementDataSet);
	}

	public static IEngagementData CreateIEngagementDataFromEngagementDataSet(EngagementDataSet ds)
	{
		IEngagementData engagementData = new EngagementData();
		EngagementDataSet.EngagementsRow engagementsRow = ds.Engagements[0];
		engagementData.engagementGuid = engagementsRow.EGMT_UID;
		engagementData.engagementName = (engagementsRow.IsEGMT_NAMENull() ? string.Empty : engagementsRow.EGMT_NAME);
		engagementData.projectGuid = engagementsRow.PROJ_UID;
		engagementData.projectName = (engagementsRow.IsPROJ_NAMENull() ? string.Empty : engagementsRow.PROJ_NAME);
		engagementData.resourceGuid = engagementsRow.RES_UID;
		engagementData.resourceName = (engagementsRow.IsRES_NAMENull() ? string.Empty : engagementsRow.RES_NAME);
		engagementData.lastModifiedByResourceGuid = (engagementsRow.IsLAST_MODIFIED_BY_RES_UIDNull() ? WinConst.s_bad_guid : engagementsRow.LAST_MODIFIED_BY_RES_UID);
		engagementData.lastModifiedByResourceName = (engagementsRow.IsLAST_MODIFIED_BY_RES_NAMENull() ? string.Empty : engagementsRow.LAST_MODIFIED_BY_RES_NAME);
		engagementData.submitterResourceGuid = (engagementsRow.IsSUBMITTER_RES_UIDNull() ? WinConst.s_bad_guid : engagementsRow.SUBMITTER_RES_UID);
		engagementData.submitterResourceName = (engagementsRow.IsSUBMITTER_RES_NAMENull() ? string.Empty : engagementsRow.SUBMITTER_RES_NAME);
		engagementData.reviewerResourceGuid = (engagementsRow.IsREVIEWER_RES_UIDNull() ? WinConst.s_bad_guid : engagementsRow.REVIEWER_RES_UID);
		engagementData.reviewerResourceName = (engagementsRow.IsREVIEWER_RES_NAMENull() ? string.Empty : engagementsRow.REVIEWER_RES_NAME);
		engagementData.createdDate = (engagementsRow.IsCREATED_DATENull() ? WinConst.s_bad_date : engagementsRow.CREATED_DATE);
		engagementData.submittedDate = (engagementsRow.IsSUBMITTED_DATENull() ? WinConst.s_bad_date : engagementsRow.SUBMITTED_DATE);
		engagementData.reviewedDate = (engagementsRow.IsREVIEWED_DATENull() ? WinConst.s_bad_date : engagementsRow.REVIEWED_DATE);
		engagementData.lastModifiedDate = (engagementsRow.IsLAST_MODIFIED_DATENull() ? WinConst.s_bad_date : engagementsRow.LAST_MODIFIED_DATE);
		engagementData.draftStartDate = (engagementsRow.IsDRAFT_START_DATENull() ? WinConst.s_bad_date : engagementsRow.DRAFT_START_DATE);
		engagementData.draftFinishDate = (engagementsRow.IsDRAFT_FINISH_DATENull() ? WinConst.s_bad_date : engagementsRow.DRAFT_FINISH_DATE);
		engagementData.draftMaxUnits = (engagementsRow.IsDRAFT_MAX_UNITSNull() ? 0.0 : ((double)engagementsRow.DRAFT_MAX_UNITS));
		engagementData.draftWork = (engagementsRow.IsDRAFT_WORKNull() ? 0.0 : ((double)engagementsRow.DRAFT_WORK));
		engagementData.proposedStartDate = (engagementsRow.IsPROPOSED_START_DATENull() ? WinConst.s_bad_date : engagementsRow.PROPOSED_START_DATE);
		engagementData.proposedFinishDate = (engagementsRow.IsPROPOSED_FINISH_DATENull() ? WinConst.s_bad_date : engagementsRow.PROPOSED_FINISH_DATE);
		engagementData.proposedMaxUnits = (engagementsRow.IsPROPOSED_MAX_UNITSNull() ? 0.0 : ((double)engagementsRow.PROPOSED_MAX_UNITS));
		engagementData.proposedWork = (engagementsRow.IsPROPOSED_WORKNull() ? 0.0 : ((double)engagementsRow.PROPOSED_WORK));
		engagementData.committedStartDate = (engagementsRow.IsCOMMITTED_START_DATENull() ? WinConst.s_bad_date : engagementsRow.COMMITTED_START_DATE);
		engagementData.committedFinishDate = (engagementsRow.IsCOMMITTED_FINISH_DATENull() ? WinConst.s_bad_date : engagementsRow.COMMITTED_FINISH_DATE);
		engagementData.committedMaxUnits = (engagementsRow.IsCOMMITTED_MAX_UNITSNull() ? 0.0 : ((double)engagementsRow.COMMITTED_MAX_UNITS));
		engagementData.committedWork = (engagementsRow.IsCOMMITTED_WORKNull() ? 0.0 : ((double)engagementsRow.COMMITTED_WORK));
		engagementData.status = (ResourceEngagements.Status)engagementsRow.STATUS;
		engagementData.draftRevisionCounter = engagementsRow.DRAFT_REV_COUNTER;
		engagementData.proposedRevisionCounter = engagementsRow.PROPOSED_REV_COUNTER;
		engagementData.committedRevisionCounter = engagementsRow.COMMITTED_REV_COUNTER;
		foreach (EngagementDataSet.EngagementSegmentsRow engagementSegment in ds.EngagementSegments)
		{
			ResourceEngagements.Status sEGMENT_TYPE = (ResourceEngagements.Status)engagementSegment.SEGMENT_TYPE;
			DateTime sEGMENT_START_DATE = engagementSegment.SEGMENT_START_DATE;
			DateTime sEGMENT_FINISH_DATE = engagementSegment.SEGMENT_FINISH_DATE;
			double units = (double)engagementSegment.SEGMENT_MAX_UNITS;
			double work = (double)engagementSegment.SEGMENT_WORK;
			EngagementSegment item = new EngagementSegment(sEGMENT_START_DATE, sEGMENT_FINISH_DATE, units, work);
			switch (sEGMENT_TYPE)
			{
			case ResourceEngagements.Status.Draft:
				engagementData.draftSegments.Add(item);
				break;
			case ResourceEngagements.Status.Proposed:
				engagementData.proposedSegments.Add(item);
				break;
			case ResourceEngagements.Status.Committed:
				engagementData.committedSegments.Add(item);
				break;
			}
		}
		return engagementData;
	}

	public virtual IAssnData GetBaselinesForAssignment(Guid docGuid, Guid guidAssn)
	{
		DataSet projectData = GetProjectData(docGuid, guidAssn, ProjectDataType.AssignmentBaselines);
		if (projectData == null || projectData.Tables[0].Rows.Count < 0)
		{
			return null;
		}
		IAssnData assnData = new AssnData();
		assnData.baselines = new Baseline[11];
		foreach (DataRow row in projectData.Tables[0].Rows)
		{
			ProjDataRow projDataRow = new ProjDataRow(row);
			short num = projDataRow.GetShort("AB_BASE_NUM");
			if (num < 0 || num > 10)
			{
				ULS.ShipAssertTag(926316601u, ULSCat.msoulscat_PS_ProjectOperations, false, "Invalid baseline contour data");
				continue;
			}
			ByteArray byteArray = projDataRow.GetByteArray("AB_BASE_CONTOUR_DATA");
			if (byteArray != null)
			{
				assnData.baselines[num] = new Baseline();
				ByteArray byteArrayFromContourData = ByteArrayConvert.GetByteArrayFromContourData(byteArray, GetAssnBaselineWorkPid(num));
				if (byteArrayFromContourData != null)
				{
					assnData.baselines[num].workContour = ByteArrayConvert.GetBaselineWorkContour(byteArrayFromContourData);
				}
				byteArrayFromContourData = ByteArrayConvert.GetByteArrayFromContourData(byteArray, GetAssnBaselineCostPid(num));
				if (byteArrayFromContourData != null)
				{
					assnData.baselines[num].costContour = ByteArrayConvert.GetActualCostContour(byteArrayFromContourData);
				}
				byteArrayFromContourData = ByteArrayConvert.GetByteArrayFromContourData(byteArray, GetAssnBaselineBudgetWorkPid(num));
				if (byteArrayFromContourData != null)
				{
					assnData.baselines[num].budgetWorkContour = ByteArrayConvert.GetBaselineWorkContour(byteArrayFromContourData);
				}
				byteArrayFromContourData = ByteArrayConvert.GetByteArrayFromContourData(byteArray, GetAssnBaselineBudgetCostPid(num));
				if (byteArrayFromContourData != null)
				{
					assnData.baselines[num].budgetCostContour = ByteArrayConvert.GetActualCostContour(byteArrayFromContourData);
				}
				if (assnData.baselines[num].workContour == null && assnData.baselines[num].costContour == null && assnData.baselines[num].budgetWorkContour == null && assnData.baselines[num].budgetCostContour == null)
				{
					assnData.baselines[num] = null;
				}
			}
		}
		return assnData;
	}

	public virtual ITaskData GetBaselinesForTask(Guid docGuid, Guid guidTask)
	{
		ITaskData taskData = new TaskData();
		if (GetBaselinesForTask(taskData, docGuid, guidTask))
		{
			return taskData;
		}
		return null;
	}

	public virtual bool GetBaselinesForTask(ITaskData data, Guid docGuid, Guid guidTask)
	{
		DataSet projectData = GetProjectData(docGuid, guidTask, ProjectDataType.TaskBaselines);
		if (projectData == null || projectData.Tables[0].Rows.Count < 0)
		{
			return false;
		}
		data.baselines = new Baseline[11];
		ULS.ShipAssertTag(926316641u, ULSCat.msoulscat_PS_ProjectOperations, data.baselines != null, "GetBaselinesForTask called with ITaskData that does not support baselines property.");
		foreach (DataRow row in projectData.Tables[0].Rows)
		{
			ProjDataRow projDataRow = new ProjDataRow(row);
			short num = projDataRow.GetShort("TB_BASE_NUM");
			if (num < 0 || num > 10)
			{
				ULS.ShipAssertTag(926316642u, ULSCat.msoulscat_PS_ProjectOperations, false, "Invalid baseline contour data");
				continue;
			}
			data.baselines[num] = new Baseline();
			ByteArray byteArray = projDataRow.GetByteArray("TB_BASE_CONTOUR_DATA");
			if (byteArray != null)
			{
				ByteArray byteArrayFromContourData = ByteArrayConvert.GetByteArrayFromContourData(byteArray, GetTaskBaselineWorkPid(num));
				if (byteArrayFromContourData != null)
				{
					data.baselines[num].workContour = ByteArrayConvert.GetBaselineWorkContour(byteArrayFromContourData);
				}
				byteArrayFromContourData = ByteArrayConvert.GetByteArrayFromContourData(byteArray, GetTaskBaselineCostPid(num));
				if (byteArrayFromContourData != null)
				{
					data.baselines[num].costContour = ByteArrayConvert.GetActualCostContour(byteArrayFromContourData);
				}
				byteArrayFromContourData = ByteArrayConvert.GetByteArrayFromContourData(byteArray, GetTaskBaselineBudgetWorkPid(num));
				if (byteArrayFromContourData != null)
				{
					data.baselines[num].budgetWorkContour = ByteArrayConvert.GetBaselineWorkContour(byteArrayFromContourData);
				}
				byteArrayFromContourData = ByteArrayConvert.GetByteArrayFromContourData(byteArray, GetTaskBaselineBudgetCostPid(num));
				if (byteArrayFromContourData != null)
				{
					data.baselines[num].budgetCostContour = ByteArrayConvert.GetActualCostContour(byteArrayFromContourData);
				}
			}
			data.baselines[num].fixedCost = projDataRow.GetCost("TB_BASE_FIXED_COST");
			data.baselines[num].fixedCostAccrual = projDataRow.GetShort("TB_BASE_FIXED_COST_ACCRUAL");
		}
		return true;
	}

	public virtual IRscData GetBaselinesForResource(Guid docGuid, Guid guidRsc)
	{
		DataSet projectData = GetProjectData(docGuid, guidRsc, ProjectDataType.ResourceBaselines);
		if (projectData == null || projectData.Tables[0].Rows.Count < 0)
		{
			return null;
		}
		IRscData rscData = new RscData();
		rscData.baselines = new Baseline[11];
		foreach (DataRow row in projectData.Tables[0].Rows)
		{
			ProjDataRow projDataRow = new ProjDataRow(row);
			short num = projDataRow.GetShort("RB_BASE_NUM");
			if (num < 0 || num > 10)
			{
				ULS.ShipAssertTag(926316643u, ULSCat.msoulscat_PS_ProjectOperations, false, "Invalid baseline contour data");
				continue;
			}
			rscData.baselines[num] = new Baseline();
			ByteArray byteArray = projDataRow.GetByteArray("RB_BASE_CONTOUR_DATA");
			if (byteArray != null)
			{
				ByteArray byteArrayFromContourData = ByteArrayConvert.GetByteArrayFromContourData(byteArray, GetResourceBaselineWorkPid(num));
				if (byteArrayFromContourData != null)
				{
					rscData.baselines[num].workContour = ByteArrayConvert.GetBaselineWorkContour(byteArrayFromContourData);
				}
				byteArrayFromContourData = ByteArrayConvert.GetByteArrayFromContourData(byteArray, GetResourceBaselineCostPid(num));
				if (byteArrayFromContourData != null)
				{
					rscData.baselines[num].costContour = ByteArrayConvert.GetActualCostContour(byteArrayFromContourData);
				}
			}
		}
		return rscData;
	}

	public static bool PrepareAssignmentContourData(IAssnData data, ByteArray previousContourData, out ByteArray contourData)
	{
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected O, but got Unknown
		bool result = true;
		contourData = null;
		if (previousContourData != null)
		{
			ProjectContourType contourChanges = ProjectContourType.AssignmentRemainingWork | ProjectContourType.AssignmentActualWork | ProjectContourType.AssignmentActualOvertimeWork | ProjectContourType.AssignmentActualCost;
			result = ProjectDal.GetAssignmentContourData(previousContourData, data.hawdtb, data.hwdtb, data.hawdtbOvt, null, null, data.actualExcept, data.remainingExcept, data.hcostActual, contourChanges, out contourData);
		}
		else
		{
			if (data == null || ((data.hwdtb == null || ((Int64Contour)data.hwdtb).SegmentCount == 0) && (data.hawdtb == null || ((Int64Contour)data.hawdtb).SegmentCount == 0) && (data.hawdtbOvt == null || ((Int64Contour)data.hawdtbOvt).SegmentCount == 0) && data.actualExcept == null && data.remainingExcept == null && data.hcostActual == null && (data.hawdtbForSRA == null || ((Int64Contour)data.hawdtbForSRA).SegmentCount == 0) && (data.hawdtbOvtForSRA == null || ((Int64Contour)data.hawdtbOvtForSRA).SegmentCount == 0)))
			{
				contourData = null;
				return result;
			}
			ByteArray val = ByteArrayConvert.SetRemainingWorkContour(data.hwdtb);
			ByteArray val2 = ByteArrayConvert.SetActualWorkContour(data.hawdtb);
			ByteArray val3 = ByteArrayConvert.SetActualWorkContour(data.hawdtbOvt);
			ByteArray val4 = ByteArrayConvert.SetActualExceptionsContour(data.actualExcept);
			ByteArray val5 = ByteArrayConvert.SetActualExceptionsContour(data.remainingExcept);
			ByteArray val6 = ByteArrayConvert.SetActualWorkContour(data.hawdtbForSRA);
			ByteArray val7 = ByteArrayConvert.SetActualWorkContour(data.hawdtbOvtForSRA);
			ByteArray val8 = ByteArrayConvert.SetActualCostContour(data.hcostActual);
			int num = 6;
			contourData = new ByteArray(((val != null) ? (val.Data.Length + num) : 0) + ((val2 != null) ? (val2.Data.Length + num) : 0) + ((val3 != null) ? (val3.Data.Length + num) : 0) + ((val4 != null) ? (val4.Data.Length + num) : 0) + ((val5 != null) ? (val5.Data.Length + num) : 0) + ((val6 != null) ? (val6.Data.Length + num) : 0) + ((val7 != null) ? (val7.Data.Length + num) : 0) + ((val8 != null) ? (val8.Data.Length + num) : 0));
			uint num2 = 0u;
			num2 = ByteArray.AppendByteArray(contourData, val, num2, 49u);
			num2 = ByteArray.AppendByteArray(contourData, val2, num2, 50u);
			num2 = ByteArray.AppendByteArray(contourData, val3, num2, 51u);
			num2 = ByteArray.AppendByteArray(contourData, val4, num2, 87u);
			num2 = ByteArray.AppendByteArray(contourData, val5, num2, 635u);
			num2 = ByteArray.AppendByteArray(contourData, val6, num2, 649u);
			num2 = ByteArray.AppendByteArray(contourData, val7, num2, 650u);
			num2 = ByteArray.AppendByteArray(contourData, val8, num2, 144u);
		}
		return result;
	}

	public static void ResetAssignmentContourData(IAssnData data)
	{
		data.hwdtb = null;
		data.hawdtbForSRA = null;
		data.hawdtbOvt = null;
		data.hawdtbOvtForSRA = null;
		data.hcostActual = null;
		data.hCostBudget = null;
		data.hwdtb = null;
		data.hWorkBudget = null;
	}

	public static bool ReadAssignmentContourData(IAssnData data, ByteArray contourData)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		if (contourData != null)
		{
			uint num = 0u;
			try
			{
				uint uInt32FromOffset;
				for (; num < contourData.Data.Length; num += 6 + uInt32FromOffset)
				{
					uint num2 = contourData.GetUInt32FromOffset((int)num) & 0xFFFF;
					uInt32FromOffset = contourData.GetUInt32FromOffset((int)(num + 2));
					if (num + 6 + uInt32FromOffset <= contourData.Data.Length)
					{
						ByteArray bytes = new ByteArray(contourData, (int)(num + 6), (int)uInt32FromOffset);
						switch (num2)
						{
						case 49u:
							data.hwdtb = ByteArrayConvert.GetRemainingWorkContour(data.assnGuid, bytes);
							break;
						case 50u:
							data.hawdtb = ByteArrayConvert.GetActualWorkContour(data.assnGuid, bytes);
							break;
						case 51u:
							data.hawdtbOvt = ByteArrayConvert.GetActualWorkContour(data.assnGuid, bytes);
							break;
						case 87u:
							data.actualExcept = new ContourExceptions(ByteArrayConvert.GetActualExceptions(bytes));
							break;
						case 635u:
							data.remainingExcept = new ContourExceptions(ByteArrayConvert.GetActualExceptions(bytes));
							break;
						case 649u:
							data.hawdtbForSRA = ByteArrayConvert.GetActualWorkContour(data.assnGuid, bytes);
							break;
						case 650u:
							data.hawdtbOvtForSRA = ByteArrayConvert.GetActualWorkContour(data.assnGuid, bytes);
							break;
						case 144u:
							data.hcostActual = ByteArrayConvert.GetActualCostContour(bytes);
							break;
						case 671u:
							data.hWorkBudget = ByteArrayConvert.GetBaselineWorkContour(bytes);
							break;
						case 672u:
							data.hCostBudget = ByteArrayConvert.GetActualCostContour(bytes);
							break;
						case 652u:
							data.rateCost = ByteArrayConvert.GetAssnCostRateTable(bytes);
							break;
						}
					}
				}
			}
			catch (ArgumentException)
			{
				ResetAssignmentContourData(data);
				return false;
			}
		}
		return true;
	}

	public virtual IAssnData GetDataForAssignment(Guid docGuid, Guid guidAssn)
	{
		DataSet dataSet = null;
		dataSet = (m_useSubmittedStore ? GetProjectData(docGuid, guidAssn, ProjectDataType.AssignmentSubmitted) : ((!m_useSavedStore) ? GetProjectData(docGuid, guidAssn, ProjectDataType.Assignment) : GetProjectData(docGuid, guidAssn, ProjectDataType.AssignmentSaved)));
		if (dataSet == null || dataSet.Tables[0].Rows.Count != 1)
		{
			return null;
		}
		IAssnData assnData = NewAssnData();
		ProjDataRow dr = new ProjDataRow(dataSet.Tables[0].Rows[0]);
		FillAssignmentData(assnData, guidAssn, docGuid, dr, getSRA: false, m_useSavedStore || m_useSavedStore);
		return assnData;
	}

	public static bool FillAssignmentData(IAssnData data, Guid guidAssn, Guid guidProj, ProjDataRow dr, bool getSRA, bool useSavedStore)
	{
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		data.assnGuid = guidAssn;
		data.name = dr.GetString("TASK_NAME");
		data.rscGuid = dr.GetGuid("RES_UID");
		data.projGuid = guidProj;
		if (!getSRA)
		{
			data.mgrGuid = dr.GetGuid("WRES_UID_MANAGER");
			data.ownerGuid = dr.GetGuid("RES_UID_OWNER");
			data.taskGuid = dr.GetGuid("TASK_UID");
		}
		data.wrkTotal = dr.GetWork("ASSN_WORK");
		data.wrkRegular = dr.GetWork("ASSN_REG_WORK");
		data.wrkOvt = dr.GetWork("ASSN_OVT_WORK");
		data.wrkRemaining = dr.GetWork("ASSN_REM_WORK");
		data.wrkRemainingOvt = dr.GetWork("ASSN_REM_OVT_WORK");
		if (!getSRA)
		{
			data.wrkActual = dr.GetWork("ASSN_ACT_WORK");
			data.wrkActualOvt = dr.GetWork("ASSN_ACT_OVT_WORK");
		}
		else
		{
			data.wrkActualForSRA = dr.GetWork("ASSN_ACT_WORK");
			data.wrkActualOvtForSRA = dr.GetWork("ASSN_ACT_OVT_WORK");
		}
		data.dtStart = dr.GetDateTime("ASSN_START_DATE");
		data.dtFinish = dr.GetDateTime("ASSN_FINISH_DATE");
		data.dtStop = dr.GetDateTime("ASSN_STOP_DATE");
		data.dtResume = dr.GetDateTime("ASSN_RESUME_DATE");
		data.dtActualStart = dr.GetDateTime("ASSN_ACT_START");
		data.dtActualFinish = dr.GetDateTime("ASSN_ACT_FINISH");
		data.durDelay = dr.GetRelTime("ASSN_DELAY");
		data.costTotal = dr.GetCost("ASSN_COST");
		data.costOvt = dr.GetCost("ASSN_OVT_COST");
		data.costRemaining = dr.GetCost("ASSN_REM_COST");
		data.costRemainingOvt = dr.GetCost("ASSN_REM_OVT_COST");
		data.costActual = dr.GetCost("ASSN_ACT_COST");
		data.costActualOvt = dr.GetCost("ASSN_ACT_OVT_COST");
		data.workBudget = dr.GetWork("ASSN_BUDGET_WORK");
		data.costBudget = dr.GetCost("ASSN_BUDGET_COST");
		data.hwdtb = null;
		data.hawdtb = null;
		data.hawdtbOvt = null;
		data.hcostActual = null;
		data.actualExcept = null;
		data.remainingExcept = null;
		ByteArray byteArray = dr.GetByteArray("ASSN_CONTOUR_DATA");
		flag &= ReadAssignmentContourData(data, byteArray);
		if (!getSRA)
		{
			data.fIsDelegated = dr.GetBool("WASSN_DELEG_PENDING");
			data.taskManagementFlags = dr.GetInt("ASSN_TASK_MANAGEMENT_FLAGS");
			data.trackingMode = dr.GetInt("WASSN_UPDATE_TRACKING_MODE");
			data.pctWrkComplete = dr.GetDouble("ASSN_PCT_WORK_COMPLETE");
		}
		data.units = Microsoft.Office.Project.Server.BusinessLayer.Convert.ToDataEdit.FromDatabase.Units(dr.GetDouble("ASSN_UNITS"));
		data.levelingDelay = dr.GetRelTime("ASSN_LEVELING_DELAY");
		data.rateTable = dr.GetShort("ASSN_COST_RATE_TABLE");
		data.submittedOn = dr.GetDateTime("WASSN_SEND_UPDATE_DATE");
		if (!getSRA)
		{
			data.fIsConfirmed = dr.GetBool("ASSN_IS_CONFIRMED");
			data.fCostIsValid = dr.GetBool("ASSN_COST_IS_VALID");
			data.fIsDeleted = dr.GetBool("WASSN_DELETED_IN_PROJ");
			data.fIsNew = dr.GetBool("WASSN_IS_NEW_ASSN");
			data.fResponsePending = dr.GetBool("ASSN_RESPONSE_PENDING");
			data.approvalStatus = dr.GetInt("WASSN_ACTUALS_PENDING");
			data.fUpdateNeeded = dr.GetBool("WASSN_SEND_UPDATE_NEEDED");
			data.submitNote = dr.GetString("WASSN_COMMENTS");
			data.fIsUpdated = dr.GetBool("WASSN_MGR_UPDATED");
			data.fIsInConflict = dr.GetBool("WASSN_UPDATE_CONFLICT");
			data.fRemovedByRes = dr.GetByte("WASSN_REMOVED_BY_RES") != 0;
			data.fLockedByMgr = dr.GetBool("WASSN_LOCKDOWN_BY_MANAGER");
			data.fSysIgnoreResCal = dr.GetBool("ASSN_SYS_IGNORE_RES_CAL");
		}
		if (data is AssignmentRow)
		{
			((AssignmentRow)data).ContourData = byteArray;
		}
		return flag;
	}

	public virtual Guid[] GetAllAssnForTask(Guid docGuid, Guid guidTask)
	{
		KeyValuePair<Guid, Guid> key = new KeyValuePair<Guid, Guid>(docGuid, guidTask);
		if (m_taskAssignments.ContainsKey(key))
		{
			return m_taskAssignments[key].ToArray();
		}
		ProjectDataType type = (UseSavedStore ? ProjectDataType.AssignmentsSavedForTask : ProjectDataType.AssignmentsForTask);
		DataSet projectData = GetProjectData(docGuid, guidTask, type);
		List<Guid> list = new List<Guid>();
		IList<Guid> list2 = DataSetToGuidArray(projectData);
		if (list2 != null)
		{
			list.AddRange(list2);
		}
		m_taskAssignments[key] = list;
		return list.ToArray();
	}

	public virtual Guid[] GetActiveAssnForRsc(Guid docGuid, Guid guidRsc)
	{
		KeyValuePair<Guid, Guid> key = new KeyValuePair<Guid, Guid>(docGuid, guidRsc);
		if (m_resAssignments.ContainsKey(key))
		{
			return m_resAssignments[key];
		}
		ProjectDataType type = (UseSavedStore ? ProjectDataType.ActiveAssignmentsSavedForResource : ProjectDataType.ActiveAssignmentsForResource);
		DataSet projectData = GetProjectData(docGuid, guidRsc, type);
		Guid[] array = DataSetToGuidArray(projectData).ToArray();
		m_resAssignments[key] = array;
		return array;
	}

	public virtual Guid[] GetAllAssnForRsc(Guid docGuid, Guid guidRsc)
	{
		KeyValuePair<Guid, Guid> key = new KeyValuePair<Guid, Guid>(docGuid, guidRsc);
		if (m_resAssignments.ContainsKey(key))
		{
			return m_resAssignments[key];
		}
		ProjectDataType type = (UseSavedStore ? ProjectDataType.AssignmentsSavedForResource : ProjectDataType.AssignmentsForResource);
		DataSet projectData = GetProjectData(docGuid, guidRsc, type);
		Guid[] array = DataSetToGuidArray(projectData).ToArray();
		m_resAssignments[key] = array;
		return array;
	}

	public virtual int CreateAssignment(Guid docGuid, IAssnData data)
	{
		int num = 134217742;
		DAL.StoreDal storeDal = store;
		ArrayList param = PopulateAddAssignmentParams(docGuid, data, isSRA: false);
		int num2 = storeDal.Project.UpdateProjectData("MSP_WINPROJ_CREATE_ASSIGNMENT", param);
		if (num2 == 1)
		{
			num = UpdateAssignment(data);
			if (num != 0)
			{
				DeleteAssignment(docGuid, data.assnGuid);
			}
		}
		return num;
	}

	protected static ArrayList PopulateAddAssignmentParams(Guid docGuid, IAssnData data, bool isSRA)
	{
		DateTime utcNow = DateTime.UtcNow;
		ArrayList arrayList = new ArrayList(10);
		arrayList.Add(CreateParam("@ASSN_UID", data.assnGuid, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(CreateParam("@PROJ_UID", docGuid, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(CreateParam("@TASK_UID", data.taskGuid, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(CreateParam("@RES_UID", data.rscGuid, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(CreateParam("@WRES_UID_MANAGER", data.mgrGuid, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(CreateParam("@CREATED_DATE", utcNow, DbType.DateTime, ParameterDirection.Input));
		arrayList.Add(CreateParam("@MOD_DATE", utcNow, DbType.DateTime, ParameterDirection.Input));
		arrayList.Add(CreateParam("@CREATED_REV_COUNTER", 1, DbType.Int32, ParameterDirection.Input));
		arrayList.Add(CreateParam("@MOD_REV_COUNTER", 1, DbType.Int32, ParameterDirection.Input));
		return arrayList;
	}

	protected virtual bool PopulateUpdateAssignmentParams(IAssnData data, bool create, ByteArray previousContourData, out ArrayList param)
	{
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		DateTime utcNow = DateTime.UtcNow;
		param = new ArrayList(45);
		param.Add(CreateParam("@ASSN_UID", data.assnGuid, DbType.Guid, ParameterDirection.Input));
		param.Add(CreateParam("@RES_UID", data.rscGuid, DbType.Guid, ParameterDirection.Input));
		param.Add(CreateParam("@RES_UID_OWNER", data.ownerGuid, DbType.Guid, ParameterDirection.Input));
		param.Add(CreateParam("@TASK_NAME", data.name, DbType.String, ParameterDirection.Input));
		param.Add(CreateParam("@TASK_UID", data.taskGuid, DbType.Guid, ParameterDirection.Input));
		param.Add(CreateParam("@PROJ_UID", data.projGuid, DbType.Guid, ParameterDirection.Input));
		param.Add(CreateParam("@WRES_UID_MANAGER", data.mgrGuid, DbType.Guid, ParameterDirection.Input));
		param.Add(CreateParam("@ASSN_WORK", data.wrkTotal, DbType.Double, ParameterDirection.Input));
		param.Add(CreateParam("@ASSN_REG_WORK", data.wrkRegular, DbType.Double, ParameterDirection.Input));
		param.Add(CreateParam("@ASSN_OVT_WORK", data.wrkOvt, DbType.Double, ParameterDirection.Input));
		param.Add(CreateParam("@ASSN_REM_WORK", data.wrkRemaining, DbType.Double, ParameterDirection.Input));
		param.Add(CreateParam("@ASSN_REM_OVT_WORK", data.wrkRemainingOvt, DbType.Double, ParameterDirection.Input));
		param.Add(CreateParam("@ASSN_ACT_WORK", data.wrkActual, DbType.Double, ParameterDirection.Input));
		param.Add(CreateParam("@ASSN_ACT_OVT_WORK", data.wrkActualOvt, DbType.Double, ParameterDirection.Input));
		if (!create)
		{
			param.Add(CreateParam("@WASSN_DELETED_IN_PROJ", data.fIsDeleted, DbType.Boolean, ParameterDirection.Input));
		}
		AddParameter(param, "@ASSN_START_DATE", data.dtStart);
		AddParameter(param, "@ASSN_FINISH_DATE", data.dtFinish);
		AddParameterIfValid(param, "@ASSN_STOP_DATE", data.dtStop);
		AddParameterIfValid(param, "@ASSN_RESUME_DATE", data.dtResume);
		AddParameter(param, "@ASSN_ACT_START", data.dtActualStart);
		AddParameter(param, "@ASSN_ACT_FINISH", data.dtActualFinish);
		param.Add(CreateParam("@ASSN_DELAY", data.durDelay.Units, DbType.Int32, ParameterDirection.Input));
		param.Add(CreateParam("@ASSN_COST", data.costTotal, DbType.Double, ParameterDirection.Input));
		param.Add(CreateParam("@ASSN_OVT_COST", data.costOvt, DbType.Double, ParameterDirection.Input));
		param.Add(CreateParam("@ASSN_REM_COST", data.costRemaining, DbType.Double, ParameterDirection.Input));
		param.Add(CreateParam("@ASSN_REM_OVT_COST", data.costRemainingOvt, DbType.Double, ParameterDirection.Input));
		param.Add(CreateParam("@ASSN_ACT_COST", data.costActual, DbType.Double, ParameterDirection.Input));
		param.Add(CreateParam("@ASSN_ACT_OVT_COST", data.costActualOvt, DbType.Double, ParameterDirection.Input));
		ByteArray contourData;
		bool result = PrepareAssignmentContourData(data, previousContourData, out contourData);
		if (contourData != null)
		{
			param.Add(CreateParam("@ASSN_CONTOUR_DATA", contourData.Data, DbType.Binary, ParameterDirection.Input));
		}
		if (m_useSavedStore || m_useSubmittedStore)
		{
			param.Add(CreateParam("@WASSN_DELEG_PENDING", data.fIsDelegated, DbType.Boolean, ParameterDirection.Input));
			param.Add(CreateParam("@ASSN_TASK_MANAGEMENT_FLAGS", data.taskManagementFlags, DbType.Int32, ParameterDirection.Input));
		}
		param.Add(CreateParam("@WASSN_UPDATE_TRACKING_MODE", data.trackingMode, DbType.Int32, ParameterDirection.Input));
		param.Add(CreateParam("@ASSN_PCT_WORK_COMPLETE", Microsoft.Office.Project.Server.BusinessLayer.Convert.ToDatabase.FromDataEdit.PercentComplete(data.pctWrkComplete), DbType.Int16, ParameterDirection.Input));
		param.Add(CreateParam("@ASSN_UNITS", Microsoft.Office.Project.Server.BusinessLayer.Convert.ToDatabase.FromDataEdit.Units(data.units), DbType.Double, ParameterDirection.Input));
		param.Add(CreateParam("@ASSN_LEVELING_DELAY", data.levelingDelay.Units, DbType.Int32, ParameterDirection.Input));
		param.Add(CreateParam("@ASSN_COST_RATE_TABLE", data.rateTable, DbType.Int16, ParameterDirection.Input));
		param.Add(CreateParam("@ASSN_IS_CONFIRMED", data.fIsConfirmed, DbType.Boolean, ParameterDirection.Input));
		param.Add(CreateParam("@ASSN_COST_IS_VALID", data.fCostIsValid, DbType.Boolean, ParameterDirection.Input));
		if (!create || m_useSavedStore || m_useSubmittedStore)
		{
			param.Add(CreateParam("@WASSN_IS_NEW_ASSN", data.fIsNew, DbType.Boolean, ParameterDirection.Input));
			if (!string.IsNullOrEmpty(data.submitNote))
			{
				param.Add(CreateParam("@WASSN_COMMENTS", data.submitNote, DbType.String, ParameterDirection.Input));
			}
			param.Add(CreateParam("@WASSN_MGR_UPDATED", data.fIsUpdated, DbType.Boolean, ParameterDirection.Input));
			param.Add(CreateParam("@WASSN_UPDATE_CONFLICT", data.fIsInConflict, DbType.Boolean, ParameterDirection.Input));
			param.Add(CreateParam("@WASSN_REMOVED_BY_RES", data.fRemovedByRes, DbType.Boolean, ParameterDirection.Input));
		}
		param.Add(CreateParam("@MOD_DATE", utcNow, DbType.DateTime, ParameterDirection.Input));
		return result;
	}

	public virtual int UpdateAssignment(IAssnData data)
	{
		ArrayList param;
		bool flag = PopulateUpdateAssignmentParams(data, create: false, null, out param);
		int result = UpdateAssignment(param, data.fIsNew);
		if (!flag)
		{
			return -1;
		}
		return result;
	}

	protected virtual int UpdateAssignment(ArrayList updateparams, bool fIsNew)
	{
		DAL.StoreDal storeDal = store;
		string storedProcedureName;
		if (m_useSavedStore)
		{
			storedProcedureName = ((!fIsNew) ? "MSP_DATAEDIT_SET_ASSIGNMENTSAVED_DATA" : "MSP_DATAEDIT_CREATE_ASSIGNMENTSAVED");
		}
		else
		{
			if (fIsNew)
			{
				ULS.ShipAssertTag(4798337u, ULSCat.msoulscat_PS_ProjectOperations, false, "Unexpected fIsNew value in UpdateAssignment.");
				return 134217742;
			}
			storedProcedureName = "MSP_DATAEDIT_SET_ASSIGNMENT_DATA";
		}
		storeDal.Project.UpdateProjectData(storedProcedureName, updateparams);
		return 0;
	}

	public virtual int UpdateSavedAssignment(IAssnData data, Guid projGuid, ChangeLog changes)
	{
		return UpdateSavedAssignment(data, projGuid, changes, data.fNewAssn);
	}

	public virtual int UpdateSavedAssignment(IAssnData data, Guid projGuid, ChangeLog changes, bool newAssignment)
	{
		return UpdateSavedAssignment(data, projGuid, changes, newAssignment, setSubmissionNeeded: false);
	}

	public virtual int UpdateSavedAssignment(IAssnData data, Guid projGuid, ChangeLog changes, bool newAssignment, bool setSubmissionNeeded)
	{
		ArrayList param;
		bool flag = PopulateUpdateAssignmentParams(data, create: false, null, out param);
		if (changes != null && !newAssignment)
		{
			param.Add(CreateParam("@CHANGEDATA", changes.ToBytes().Data, DbType.Binary, ParameterDirection.Input));
		}
		param.Add(CreateParam("@ASSN_RESPONSE_PENDING", data.fResponsePending, DbType.Boolean, ParameterDirection.Input));
		if (setSubmissionNeeded)
		{
			param.Add(CreateParam("@SET_WASSN_SEND_UPDATE_NEEDED", true, DbType.Boolean, ParameterDirection.Input));
		}
		if (m_useSavedStore)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Project {0}, Assignment: {1} submission needed {2}", data.projGuid, data.assnGuid, setSubmissionNeeded);
		}
		if (data.CustomFields.HasCustomFields)
		{
			UpdateCustomFieldsInSaved(data, projGuid);
		}
		int result = UpdateAssignment(param, newAssignment);
		if (!flag)
		{
			return -1;
		}
		return result;
	}

	public virtual int DeleteAssignment(Guid docGuid, Guid guidAssn)
	{
		ArrayList arrayList = new ArrayList();
		arrayList.Add(CreateParam("@PROJ_UID", docGuid, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(CreateParam("@ASSN_UID", guidAssn, DbType.Guid, ParameterDirection.Input));
		if (m_useSavedStore)
		{
			return store.Project.UpdateProjectData("MSP_DATAEDIT_DELETE_ASSIGNMENTSAVED", arrayList);
		}
		return store.Project.UpdateProjectData("MSP_WINPROJ_DELETE_ASSIGNMENT", arrayList);
	}

	public static object GetCustomFieldValue(DataRow row)
	{
		CustomField.LocalType localType = (CustomField.LocalType)ProjDataRow.ConvertInt(row["FIELD_TYPE_ENUM"]);
		if (!row.IsNull("CODE_VALUE"))
		{
			return row.GetValue<Guid>("CODE_VALUE");
		}
		switch (localType)
		{
		case CustomField.LocalType.Text:
			if (row["TEXT_VALUE"] != DBNull.Value)
			{
				return ProjDataRow.ConvertString(row["TEXT_VALUE"]);
			}
			break;
		case CustomField.LocalType.Cost:
			if (row["NUM_VALUE"] != DBNull.Value)
			{
				return ProjDataRow.ConvertCost(row["NUM_VALUE"]);
			}
			break;
		case CustomField.LocalType.Number:
			if (row["NUM_VALUE"] != DBNull.Value)
			{
				return row["NUM_VALUE"];
			}
			break;
		case CustomField.LocalType.Duration:
			if (row["DUR_VALUE"] != DBNull.Value)
			{
				return row["DUR_VALUE"];
			}
			break;
		case CustomField.LocalType.Flag:
			if (row["FLAG_VALUE"] != DBNull.Value)
			{
				return ProjDataRow.ConvertBool(row["FLAG_VALUE"]);
			}
			break;
		case CustomField.LocalType.Date:
		case CustomField.LocalType.FinishDate:
		case CustomField.LocalType.StartDate:
			if (row["DATE_VALUE"] != DBNull.Value)
			{
				return ProjDataRow.ConvertDateTime(row["DATE_VALUE"]);
			}
			break;
		default:
			ULS.ShipAssertTag(926316644u, ULSCat.msoulscat_PS_ProjectOperations, false, "Invalid property type.");
			break;
		}
		return null;
	}

	public static void FillCustomFieldData(ICustomFieldData data, DataRow dr, object ltFullValue, bool multivalued)
	{
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		ULS.ShipAssertTag(926316645u, ULSCat.msoulscat_PS_ProjectOperations, data != null);
		Guid propertyID = ProjDataRow.ConvertGuid(dr["MD_PROP_UID"]);
		CustomField.LocalType localType = (CustomField.LocalType)ProjDataRow.ConvertInt(dr["FIELD_TYPE_ENUM"]);
		object obj = null;
		obj = dr["CODE_VALUE"];
		if (obj != null && !(obj is DBNull))
		{
			Guid ltGuid = ProjDataRow.ConvertGuid(obj);
			obj = new LookupTableValueData(ltGuid, ltFullValue);
		}
		else
		{
			switch (localType)
			{
			case CustomField.LocalType.Flag:
				obj = dr["FLAG_VALUE"];
				if (obj != null && !(obj is DBNull))
				{
					obj = ProjDataRow.ConvertBool(obj);
				}
				break;
			case CustomField.LocalType.Duration:
				obj = dr["DUR_VALUE"];
				if (obj != null && !(obj is DBNull))
				{
					obj = ProjDataRow.ConvertRelTime(obj).Units;
				}
				break;
			case CustomField.LocalType.Cost:
				obj = dr["NUM_VALUE"];
				if (obj != null && !(obj is DBNull))
				{
					obj = ProjDataRow.ConvertCost(obj);
				}
				break;
			case CustomField.LocalType.Number:
				obj = dr["NUM_VALUE"];
				if (obj != null && !(obj is DBNull))
				{
					obj = ProjDataRow.ConvertDecimal(obj);
				}
				break;
			case CustomField.LocalType.Date:
			case CustomField.LocalType.FinishDate:
			case CustomField.LocalType.StartDate:
				obj = dr["DATE_VALUE"];
				if (obj != null && !(obj is DBNull))
				{
					obj = ProjDataRow.ConvertDateTime(obj);
				}
				break;
			case CustomField.LocalType.Text:
				obj = dr["TEXT_VALUE"];
				if (obj != null && !(obj is DBNull))
				{
					obj = ProjDataRow.ConvertString(obj);
				}
				break;
			}
		}
		if (obj != null && !(obj is DBNull))
		{
			data.SetCustomFieldValue(propertyID, obj, multivalued);
		}
	}

	private int UpdateCustomFieldsInSaved(ITaskData data, Guid projGuid)
	{
		return UpdateCustomFieldsInSaved(data, projGuid, "MSP_DATAEDIT_SET_TASKSAVED_CUSTOM_FIELD_VALUE", "MSP_DATAEDIT_DELETE_TASKSAVED_CUSTOM_FIELD_VALUES", data.taskGuid, 1);
	}

	private int UpdateCustomFieldsInSaved(IAssnData data, Guid projGuid)
	{
		return UpdateCustomFieldsInSaved(data.CustomFields, projGuid, "MSP_DATAEDIT_SET_ASSIGNMENTSAVED_CUSTOM_FIELD_VALUE", "MSP_DATAEDIT_DELETE_ASSIGNMENTSAVED_CUSTOM_FIELD_VALUES", data.assnGuid, 3);
	}

	private int UpdateCustomFieldsInSaved(ICustomFieldData data, Guid projGuid, string saveProcedureName, string deleteProcedureName, Guid dataGuid, int entityType)
	{
		int num = 0;
		Dictionary<Guid, object> dictionary = new Dictionary<Guid, object>();
		data.CopyCustomFieldValuesTo(dictionary);
		foreach (KeyValuePair<Guid, object> item in dictionary)
		{
			CustomField.LocalType localType = CustomFieldParameterType(item.Key, item.Value);
			if (IsMultivaluedOutlineCode(item.Value))
			{
				ArrayList param = CreateDeleteCustomFieldParams(dataGuid, projGuid, item.Key, entityType);
				store.Project.UpdateProjectData(deleteProcedureName, param);
				List<LookupTableValueData> list = OutlineCodeValues(item.Value);
				for (int i = 0; i < list.Count; i++)
				{
					ArrayList arrayList = CreateUpdateCustomFieldParams(dataGuid, projGuid, entityType);
					((SqlParameter)arrayList[15]).Value = false;
					ULS.SendTraceTag(9003097u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, "Custom field is multivalued outline code, calling UpdateCustomFieldsInSaved for [saveProcedureName: {0}, Action: Insert, CUSTOM_FIELD_UID: {1}, ProjGuid: {2}, {3}: {4}]", saveProcedureName, ((SqlParameter)arrayList[0]).Value, projGuid, ((SqlParameter)arrayList[2]).ParameterName, ((SqlParameter)arrayList[2]).Value);
					num = UpdateCustomFieldsInSaved(saveProcedureName, arrayList, item.Key, localType, list[i]);
				}
			}
			else if (localType == (CustomField.LocalType)(-2))
			{
				ArrayList param2 = CreateDeleteCustomFieldParams(dataGuid, projGuid, item.Key, entityType);
				store.Project.UpdateProjectData(deleteProcedureName, param2);
			}
			else
			{
				ArrayList arrayList2 = CreateUpdateCustomFieldParams(dataGuid, projGuid, entityType);
				ULS.SendTraceTag(9003098u, ULSCat.msoulscat_PS_ProjectTimesheet, ULSTraceLevel.Verbose, "Calling UpdateCustomFieldsInSaved for [saveProcedureName: {0}, Action: Update, CUSTOM_FIELD_UID: {1}, ProjGuid: {2}, {3}: {4}]", saveProcedureName, ((SqlParameter)arrayList2[0]).Value, projGuid, ((SqlParameter)arrayList2[2]).ParameterName, ((SqlParameter)arrayList2[2]).Value);
				num = UpdateCustomFieldsInSaved(saveProcedureName, arrayList2, item.Key, localType, item.Value);
			}
			if (num != 0)
			{
				break;
			}
		}
		return num;
	}

	public static bool IsMultivaluedOutlineCode(object value)
	{
		return value is List<LookupTableValueData>;
	}

	public static List<LookupTableValueData> OutlineCodeValues(object value)
	{
		return value as List<LookupTableValueData>;
	}

	private int UpdateCustomFieldsInSaved(string procedureName, ArrayList param, Guid propUID, CustomField.LocalType type, object value)
	{
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		((SqlParameter)param[3]).Value = propUID;
		((SqlParameter)param[4]).Value = -1;
		if (CustomFields.IsAssignmentLocalCustomField(propUID))
		{
			((SqlParameter)param[4]).Value = CustomFields.ConvertMdPropUidToMdPropId(propUID);
		}
		switch (type)
		{
		case (CustomField.LocalType)(-2):
			((SqlParameter)param[5]).Value = 0;
			store.Project.UpdateProjectData(procedureName, param);
			break;
		case (CustomField.LocalType)(-3):
		{
			LookupTableValueData lookupTableValueData = (LookupTableValueData)value;
			CustomField.LocalType localType = CustomFieldParameterType(propUID, lookupTableValueData.LTValue);
			if (lookupTableValueData.LTValue == null)
			{
				localType = CustomField.LocalType.Text;
			}
			((SqlParameter)param[5]).Value = System.Convert.ToByte(localType);
			int num2 = CustomFieldParameterIndex(type);
			if (num2 >= 0)
			{
				((SqlParameter)param[num2]).Value = lookupTableValueData.LTGuid;
				store.Project.UpdateProjectData(procedureName, param);
				((SqlParameter)param[num2]).Value = DBNull.Value;
				break;
			}
			return 134217742;
		}
		default:
		{
			((SqlParameter)param[5]).Value = System.Convert.ToByte(type);
			int num = CustomFieldParameterIndex(type);
			if (num >= 0)
			{
				switch (type)
				{
				case CustomField.LocalType.Duration:
					((SqlParameter)param[num]).Value = ((typeof(RelTime) == value.GetType()) ? ((object)((RelTime)value).Units) : value);
					((SqlParameter)param[num + 1]).Value = Microsoft.Office.Project.Server.Library.Task.DurationFormat.Day;
					break;
				case CustomField.LocalType.Cost:
				case CustomField.LocalType.Number:
					((SqlParameter)param[num]).Value = ((typeof(decimal) == value.GetType()) ? ((object)decimal.ToDouble((decimal)value)) : value);
					break;
				default:
					((SqlParameter)param[num]).Value = value;
					break;
				}
				store.Project.UpdateProjectData(procedureName, param);
				((SqlParameter)param[num]).Value = DBNull.Value;
				if (CustomField.LocalType.Duration == type)
				{
					((SqlParameter)param[num + 1]).Value = DBNull.Value;
				}
				break;
			}
			return 134217742;
		}
		}
		return 0;
	}

	public static CustomField.LocalType CustomFieldParameterType(Guid cfGuid, object item)
	{
		CustomField.LocalType result = (CustomField.LocalType)(-1);
		if (item == null)
		{
			result = (CustomField.LocalType)(-2);
		}
		else
		{
			Type type = item.GetType();
			if (type == typeof(LookupTableValueData) || IsMultivaluedOutlineCode(item))
			{
				result = (CustomField.LocalType)(-3);
			}
			else if (CustomFields.IsAssignmentLocalCustomField(cfGuid))
			{
				result = CustomFields.GetAssignmentLocalCustomFieldType(CustomFields.ConvertMdPropUidToMdPropId(cfGuid));
			}
			else if (type == typeof(RelTime) || type == typeof(int))
			{
				result = CustomField.LocalType.Duration;
			}
			else if (type == typeof(DateTime))
			{
				result = CustomField.LocalType.Date;
			}
			else if (type == typeof(bool))
			{
				result = CustomField.LocalType.Flag;
			}
			else if (type == typeof(double) || type == typeof(decimal))
			{
				result = CustomField.LocalType.Number;
			}
			else if (type == typeof(string))
			{
				result = CustomField.LocalType.Text;
			}
			else if (type == typeof(int) || type == typeof(long) || type == typeof(float) || type == typeof(short))
			{
				result = CustomField.LocalType.Number;
			}
		}
		return result;
	}

	private static int CustomFieldParameterIndex(CustomField.LocalType type)
	{
		switch (type)
		{
		case (CustomField.LocalType)(-2):
			return 10;
		case (CustomField.LocalType)(-3):
			return 10;
		case CustomField.LocalType.Duration:
			return 7;
		case CustomField.LocalType.Date:
		case CustomField.LocalType.FinishDate:
		case CustomField.LocalType.StartDate:
			return 11;
		case CustomField.LocalType.Flag:
			return 6;
		case CustomField.LocalType.Cost:
		case CustomField.LocalType.Number:
			return 9;
		case CustomField.LocalType.Text:
			return 12;
		default:
			return -1;
		}
	}

	private static ArrayList CreateUpdateCustomFieldParams(Guid dataGuid, Guid projGuid, int dataType)
	{
		return dataType switch
		{
			1 => CreateUpdateCustomFieldParams("@TASK_UID", dataGuid, projGuid), 
			3 => CreateUpdateCustomFieldParams("@ASSN_UID", dataGuid, projGuid), 
			_ => null, 
		};
	}

	private static ArrayList CreateUpdateCustomFieldParams(string entityUIDParamName, Guid entityUIDParamValue, Guid projGuid)
	{
		DateTime utcNow = DateTime.UtcNow;
		ArrayList arrayList = new ArrayList(15);
		arrayList.Add(CreateParam("CUSTOM_FIELD_UID", PSUtility.NewSequentialUid(), DbType.Guid, ParameterDirection.Input));
		arrayList.Add(CreateParam("PROJ_UID", projGuid, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(CreateParam(entityUIDParamName, entityUIDParamValue, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(CreateParam("MD_PROP_UID", Guid.Empty, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(CreateParam("MD_PROP_ID", 0, DbType.Int32, ParameterDirection.Input));
		arrayList.Add(CreateParam("FIELD_TYPE_ENUM", (byte)0, DbType.Byte, ParameterDirection.Input));
		arrayList.Add(CreateParam("FLAG_VALUE", DBNull.Value, DbType.Boolean, ParameterDirection.Input));
		arrayList.Add(CreateParam("DUR_VALUE", DBNull.Value, DbType.Int32, ParameterDirection.Input));
		arrayList.Add(CreateParam("DUR_FMT", DBNull.Value, DbType.Byte, ParameterDirection.Input));
		arrayList.Add(CreateParam("NUM_VALUE", DBNull.Value, DbType.Double, ParameterDirection.Input));
		arrayList.Add(CreateParam("CODE_VALUE", DBNull.Value, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(CreateParam("DATE_VALUE", DBNull.Value, DbType.DateTime, ParameterDirection.Input));
		arrayList.Add(CreateParam("TEXT_VALUE", DBNull.Value, DbType.String, ParameterDirection.Input));
		arrayList.Add(CreateParam("CREATED_DATE", utcNow, DbType.DateTime, ParameterDirection.Input));
		arrayList.Add(CreateParam("MOD_DATE", utcNow, DbType.DateTime, ParameterDirection.Input));
		arrayList.Add(CreateParam("@UPDATE_OR_INSERT", true, DbType.Boolean, ParameterDirection.Input));
		return arrayList;
	}

	private static ArrayList CreateDeleteCustomFieldParams(Guid dataGuid, Guid projGuid, Guid mdPropGuid, int dataType)
	{
		return dataType switch
		{
			1 => CreateDeleteCustomFieldParams("@TASK_UID", dataGuid, projGuid, mdPropGuid), 
			3 => CreateDeleteCustomFieldParams("@ASSN_UID", dataGuid, projGuid, mdPropGuid), 
			_ => null, 
		};
	}

	private static ArrayList CreateDeleteCustomFieldParams(string entityUIDParamName, Guid entityUIDParamValue, Guid projGuid, Guid mdPropGuid)
	{
		ArrayList arrayList = new ArrayList(3);
		arrayList.Add(CreateParam("PROJ_UID", projGuid, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(CreateParam(entityUIDParamName, entityUIDParamValue, DbType.Guid, ParameterDirection.Input));
		arrayList.Add(CreateParam("MD_PROP_UID", mdPropGuid, DbType.Guid, ParameterDirection.Input));
		return arrayList;
	}

	public virtual IAssnData GetDataForSummaryResourceAssignment(Guid docGuid, Guid guidAssn)
	{
		SummaryResourceAssignmentDataSet summaryResourceAssignmentDataSet = store.Assignment.ReadSummaryResourceAssignment(docGuid, guidAssn);
		if (summaryResourceAssignmentDataSet == null || summaryResourceAssignmentDataSet.Tables[0].Rows.Count != 1)
		{
			return null;
		}
		IAssnData assnData = NewAssnData();
		SummaryResourceAssignmentDataSet.SummaryResourceAssignmentRow summaryResourceAssignmentRow = (SummaryResourceAssignmentDataSet.SummaryResourceAssignmentRow)summaryResourceAssignmentDataSet.Tables[0].Rows[0];
		assnData.projGuid = summaryResourceAssignmentRow.PROJ_UID;
		assnData.name = (summaryResourceAssignmentRow.IsASSN_NAMENull() ? string.Empty : summaryResourceAssignmentRow.ASSN_NAME);
		FillSummaryResourceAssignmentData(assnData, summaryResourceAssignmentRow);
		return assnData;
	}

	public virtual Guid[] GetAllProjectLevelSummaryResourceAssignmentsForResource(Guid guidRsc, bool includeProposedBookings)
	{
		DataSet projectLevelSRAGuids = sraStore.Assignment.GetProjectLevelSRAGuids(guidRsc, includeProposedBookings);
		return DataSetToGuidArray(projectLevelSRAGuids).ToArray();
	}

	public virtual Guid GetSummaryResourceAssignmentUid(Guid docGuid, Guid guidRsc)
	{
		return sraStore.Assignment.GetSRAGuid(docGuid, guidRsc);
	}

	public virtual DataSet GetSummaryResourceAssignmentUids(Guid docGuid, Guid[] guidRscList)
	{
		return sraStore.Assignment.GetSRAGuidsForResources(docGuid, guidRscList);
	}

	public virtual Guid LockServerLevelSummaryResourceAssignment(Guid guidRsc)
	{
		return sraStore.Assignment.LockSRA(guidRsc);
	}

	public virtual int UpdateSummaryResourceAssignments(IAssnData[] assignments)
	{
		SummaryResourceAssignmentDataSet summaryResourceAssignmentDataSet = new SummaryResourceAssignmentDataSet();
		DataColumn dataColumn = summaryResourceAssignmentDataSet.SummaryResourceAssignment.Columns.Add("MOD_REV_RANK", typeof(int));
		int revRank = 0;
		int revCount = 0;
		for (int i = 0; i < assignments.Length; i++)
		{
			if (assignments[i] != null)
			{
				sraStore.Assignment.GetNextSRARevisionCounter(assignments[i].rscGuid, out revRank, out revCount);
				break;
			}
		}
		foreach (IAssnData assnData in assignments)
		{
			if (assnData == null)
			{
				continue;
			}
			SummaryResourceAssignmentDataSet.SummaryResourceAssignmentRow summaryResourceAssignmentRow = summaryResourceAssignmentDataSet.SummaryResourceAssignment.NewSummaryResourceAssignmentRow();
			summaryResourceAssignmentRow.ASSN_UID = assnData.assnGuid;
			summaryResourceAssignmentRow.PROJ_UID = assnData.projGuid;
			summaryResourceAssignmentRow.RES_UID = assnData.rscGuid;
			summaryResourceAssignmentRow[dataColumn.Ordinal] = revRank;
			summaryResourceAssignmentDataSet.SummaryResourceAssignment.AddSummaryResourceAssignmentRow(summaryResourceAssignmentRow);
			if (assnData.fIsDeleted)
			{
				summaryResourceAssignmentRow.AcceptChanges();
				summaryResourceAssignmentRow.Delete();
				continue;
			}
			if (!assnData.fIsNew)
			{
				summaryResourceAssignmentRow.AcceptChanges();
			}
			summaryResourceAssignmentRow.ASSN_NAME = assnData.name;
			PopulateUpdateSRAParams(summaryResourceAssignmentRow, assnData);
		}
		try
		{
			sraStore.Assignment.WriteSummaryResourceAssignmentsViaADONET(summaryResourceAssignmentDataSet, revCount);
		}
		catch (SqlException ex)
		{
			ULS.SendTraceTag(2131738u, ULSCat.msoulscat_PS_ProjectSummaryResourceAssignments, ULSTraceLevel.High, "UpdateSummaryResourceAssignments() caught sql exception {0} innerException {1}", ex, ex.InnerException);
			return 134217742;
		}
		return 0;
	}

	private static void FillSummaryResourceAssignmentData(IAssnData data, SummaryResourceAssignmentDataSet.SummaryResourceAssignmentRow row)
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Expected O, but got Unknown
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		data.assnGuid = row.ASSN_UID;
		data.rscGuid = row.RES_UID;
		if (!row.IsASSN_WORKNull())
		{
			data.wrkTotal = row.ASSN_WORK;
		}
		if (!row.IsASSN_REG_WORKNull())
		{
			data.wrkRegular = row.ASSN_REG_WORK;
		}
		if (!row.IsASSN_OVT_WORKNull())
		{
			data.wrkOvt = row.ASSN_OVT_WORK;
		}
		if (!row.IsASSN_REM_WORKNull())
		{
			data.wrkRemaining = row.ASSN_REM_WORK;
		}
		if (!row.IsASSN_REM_OVT_WORKNull())
		{
			data.wrkRemainingOvt = row.ASSN_REM_OVT_WORK;
		}
		data.wrkActualForSRA = row.ASSN_ACT_WORK;
		data.wrkActualOvtForSRA = row.ASSN_ACT_OVT_WORK;
		if (!row.IsASSN_START_DATENull())
		{
			data.dtStart = row.ASSN_START_DATE;
		}
		if (!row.IsASSN_FINISH_DATENull())
		{
			data.dtFinish = row.ASSN_FINISH_DATE;
		}
		if (!row.IsASSN_STOP_DATENull())
		{
			data.dtStop = row.ASSN_STOP_DATE;
		}
		if (!row.IsASSN_RESUME_DATENull())
		{
			data.dtResume = row.ASSN_RESUME_DATE;
		}
		if (!row.IsASSN_ACT_STARTNull())
		{
			data.dtActualStart = row.ASSN_ACT_START;
		}
		if (!row.IsASSN_ACT_FINISHNull())
		{
			data.dtActualFinish = row.ASSN_ACT_FINISH;
		}
		if (!row.IsASSN_DELAYNull())
		{
			data.durDelay = RelTime.op_Implicit(row.ASSN_DELAY);
		}
		if (!row.IsASSN_COSTNull())
		{
			data.costTotal = row.ASSN_COST;
		}
		if (!row.IsASSN_OVT_COSTNull())
		{
			data.costOvt = row.ASSN_OVT_COST;
		}
		if (!row.IsASSN_REM_COSTNull())
		{
			data.costRemaining = row.ASSN_REM_COST;
		}
		if (!row.IsASSN_REM_OVT_COSTNull())
		{
			data.costRemainingOvt = row.ASSN_REM_OVT_COST;
		}
		if (!row.IsASSN_ACT_COSTNull())
		{
			data.costActual = row.ASSN_ACT_COST;
		}
		if (!row.IsASSN_ACT_OVT_COSTNull())
		{
			data.costActualOvt = row.ASSN_ACT_OVT_COST;
		}
		data.hwdtb = null;
		data.hawdtb = null;
		data.hawdtbOvt = null;
		data.hcostActual = null;
		data.actualExcept = null;
		data.remainingExcept = null;
		if (!row.IsASSN_CONTOUR_DATANull())
		{
			ByteArray contourData = new ByteArray(row.ASSN_CONTOUR_DATA);
			ReadAssignmentContourData(data, contourData);
		}
		if (!row.IsASSN_UNITSNull())
		{
			data.units = Microsoft.Office.Project.Server.BusinessLayer.Convert.ToDataEdit.FromDatabase.Units(row.ASSN_UNITS);
		}
		if (!row.IsASSN_LEVELING_DELAYNull())
		{
			data.levelingDelay = RelTime.op_Implicit(row.ASSN_LEVELING_DELAY);
		}
		if (!row.IsASSN_COST_RATE_TABLENull())
		{
			data.rateTable = (short)row.ASSN_COST_RATE_TABLE;
		}
		if (!row.IsASSN_BOOKING_TYPENull())
		{
			data.bookingType = row.ASSN_BOOKING_TYPE;
		}
		if (!row.IsASSN_IS_OVERALLOCATEDNull())
		{
			data.fIsOverallocated = row.ASSN_IS_OVERALLOCATED;
		}
	}

	private static void PopulateUpdateSRAParams(SummaryResourceAssignmentDataSet.SummaryResourceAssignmentRow row, IAssnData data)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		DateTime utcNow = DateTime.UtcNow;
		row.ASSN_BOOKING_TYPE = data.bookingType;
		row.ASSN_WORK = data.wrkTotal;
		row.ASSN_REG_WORK = data.wrkRegular;
		row.ASSN_OVT_WORK = data.wrkOvt;
		row.ASSN_REM_WORK = data.wrkRemaining;
		row.ASSN_REM_OVT_WORK = data.wrkRemainingOvt;
		row.ASSN_ACT_WORK = data.wrkActualForSRA;
		row.ASSN_ACT_OVT_WORK = data.wrkActualOvtForSRA;
		if (!CommonFunc.IsBadDate(data.dtStart))
		{
			row.ASSN_START_DATE = data.dtStart;
		}
		if (!CommonFunc.IsBadDate(data.dtFinish))
		{
			row.ASSN_FINISH_DATE = data.dtFinish;
		}
		if (!CommonFunc.IsBadDate(data.dtStop))
		{
			row.ASSN_STOP_DATE = data.dtStop;
		}
		if (!CommonFunc.IsBadDate(data.dtResume))
		{
			row.ASSN_RESUME_DATE = data.dtResume;
		}
		if (!CommonFunc.IsBadDate(data.dtActualStart))
		{
			row.ASSN_ACT_START = data.dtActualStart;
		}
		if (!CommonFunc.IsBadDate(data.dtActualFinish))
		{
			row.ASSN_ACT_FINISH = data.dtActualFinish;
		}
		row.ASSN_DELAY = data.durDelay.Units;
		row.ASSN_COST = data.costTotal;
		row.ASSN_OVT_COST = data.costOvt;
		row.ASSN_REM_COST = data.costRemaining;
		row.ASSN_REM_OVT_COST = data.costRemainingOvt;
		row.ASSN_ACT_COST = data.costActual;
		row.ASSN_ACT_OVT_COST = data.costActualOvt;
		PrepareAssignmentContourData(data, null, out var contourData);
		if (contourData != null)
		{
			row.ASSN_CONTOUR_DATA = contourData.Data;
		}
		row.ASSN_UNITS = Microsoft.Office.Project.Server.BusinessLayer.Convert.ToDatabase.FromDataEdit.Units(data.units);
		row.ASSN_LEVELING_DELAY = data.levelingDelay.Units;
		row.ASSN_COST_RATE_TABLE = data.rateTable;
		row.ASSN_BOOKING_TYPE = data.bookingType;
		row.ASSN_IS_OVERALLOCATED = data.fIsOverallocated;
		row.MOD_DATE = utcNow;
	}

	public virtual int DeleteSummaryResourceAssignment(Guid docGuid, Guid rscGuid)
	{
		return sraStore.Assignment.DeleteSummaryResourceAssignment(docGuid, rscGuid);
	}

	public virtual IAssnData GetDataForResourcePlanAssignment(Guid projGuid, Guid guidItem, bool byResourceUid)
	{
		SummaryResourceAssignmentDataSet summaryResourceAssignmentDataSet = store.ResourcePlan.ReadResourcePlanAssignment(projGuid, guidItem, byResourceUid);
		if (summaryResourceAssignmentDataSet == null || summaryResourceAssignmentDataSet.Tables[0].Rows.Count != 1)
		{
			return null;
		}
		IAssnData assnData = NewAssnData();
		SummaryResourceAssignmentDataSet.SummaryResourceAssignmentRow row = (SummaryResourceAssignmentDataSet.SummaryResourceAssignmentRow)summaryResourceAssignmentDataSet.Tables[0].Rows[0];
		FillSummaryResourceAssignmentData(assnData, row);
		return assnData;
	}

	public virtual Guid[] GetAllResourcesInResourcePlan(Guid projGuid)
	{
		DataSet ds = store.ResourcePlan.ReadResourcesInResourcePlan(projGuid);
		return DataSetToGuidArray(ds).ToArray();
	}

	public virtual IResourcePlanHeaderData GetDataForResourcePlanHeader(Guid docGuid)
	{
		short utilizationType = 0;
		DateTime utilizationDate = WinConst.s_bad_date;
		DateTime startDate = WinConst.s_bad_date;
		DateTime finishDate = WinConst.s_bad_date;
		if (!store.ResourcePlan.ReadResourcePlanHeader(docGuid, ref utilizationType, ref utilizationDate, ref startDate, ref finishDate))
		{
			return null;
		}
		IResourcePlanHeaderData resourcePlanHeaderData = NewResourcePlanHeaderData();
		resourcePlanHeaderData.projGuid = docGuid;
		resourcePlanHeaderData.utilizationType = utilizationType;
		resourcePlanHeaderData.utilizationDate = utilizationDate;
		resourcePlanHeaderData.startDate = startDate;
		resourcePlanHeaderData.finishDate = finishDate;
		return resourcePlanHeaderData;
	}

	public virtual int UpdateResourcePlan(IPlatformContext context, Guid resPlanGuid, Guid projGuid, short utilizationType, DateTime utilizationDate, DateTime startDate, DateTime finishDate, IAssnData[] assignments, DataTable customFieldsTable, int revisionCounter)
	{
		DataSet dataSet = new SummaryResourceAssignmentDataSet();
		DataTable dataTable = dataSet.Tables.Add("ResourcePlanHeader");
		dataTable.Columns.Add("PROJ_UID", typeof(Guid));
		dataTable.Columns.Add("RESPLAN_UTILIZATION_TYPE", typeof(short));
		dataTable.Columns.Add("RESPLAN_UTILIZATION_DATE", typeof(DateTime));
		dataTable.Columns.Add("RESPLAN_START_DATE", typeof(DateTime));
		dataTable.Columns.Add("RESPLAN_FINISH_DATE", typeof(DateTime));
		DataTable dataTable2 = dataSet.Tables["SummaryResourceAssignment"];
		DataRow dataRow = dataTable.NewRow();
		dataTable.Rows.Add(dataRow);
		if (revisionCounter != 0)
		{
			dataRow.AcceptChanges();
		}
		dataRow[0] = projGuid;
		dataRow[1] = utilizationType;
		if (!CommonFunc.IsBadDate(utilizationDate))
		{
			dataRow[2] = utilizationDate;
		}
		if (!CommonFunc.IsBadDate(startDate))
		{
			dataRow[3] = startDate;
		}
		if (!CommonFunc.IsBadDate(finishDate))
		{
			dataRow[4] = finishDate;
		}
		if (assignments != null)
		{
			for (int i = 0; i < assignments.Length; i++)
			{
				SummaryResourceAssignmentDataSet.SummaryResourceAssignmentRow summaryResourceAssignmentRow = (SummaryResourceAssignmentDataSet.SummaryResourceAssignmentRow)dataTable2.NewRow();
				IAssnData assnData = assignments[i];
				summaryResourceAssignmentRow.ASSN_UID = assnData.assnGuid;
				summaryResourceAssignmentRow.RES_UID = assnData.rscGuid;
				summaryResourceAssignmentRow.PROJ_UID = projGuid;
				dataTable2.Rows.Add(summaryResourceAssignmentRow);
				if (assnData.fIsDeleted)
				{
					summaryResourceAssignmentRow.AcceptChanges();
					summaryResourceAssignmentRow.Delete();
				}
				else if (!assnData.fIsNew)
				{
					summaryResourceAssignmentRow.AcceptChanges();
				}
				if (summaryResourceAssignmentRow.RowState != DataRowState.Deleted)
				{
					summaryResourceAssignmentRow.ASSN_NAME = assnData.name;
					PopulateUpdateSRAParams(summaryResourceAssignmentRow, assnData);
				}
			}
		}
		DataTable dataTable3 = customFieldsTable.Copy();
		dataTable3.TableName = "SummaryResourceAssignmentCustomFields";
		dataSet.Tables.Add(dataTable3);
		if (context != null && customFieldsTable != null)
		{
			CustomFields customFields = new CustomFields(context);
			customFields.ValidateForProject(dataTable3, "ASSN_UID", dataTable2, new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId), projGuid);
			if (context.Error.HasErrors)
			{
				return -1;
			}
		}
		store.ResourcePlan.WriteResourcePlanViaADONET(dataSet, revisionCounter);
		return 0;
	}

	internal void AddOrRemoveAssignmentToTask(Guid projGuid, Guid assnGuid, Guid taskGuid, bool addAssn)
	{
		KeyValuePair<Guid, Guid> key = new KeyValuePair<Guid, Guid>(projGuid, taskGuid);
		List<Guid> list = null;
		if (!m_taskAssignments.ContainsKey(key))
		{
			ProjectDataType type = (UseSavedStore ? ProjectDataType.AssignmentsSavedForTask : ProjectDataType.AssignmentsForTask);
			DataSet projectData = GetProjectData(projGuid, taskGuid, type);
			Guid[] array = DataSetToGuidArray(projectData).ToArray();
			list = (m_taskAssignments[key] = ((array != null) ? new List<Guid>(array) : new List<Guid>()));
		}
		else
		{
			list = m_taskAssignments[key];
		}
		if (!list.Contains(assnGuid) && addAssn)
		{
			list.Add(assnGuid);
		}
		else if (list.Contains(assnGuid) && !addAssn)
		{
			list.Remove(assnGuid);
		}
	}

	internal bool ValidateServerLevelSummaryResourceAssignment(Guid rscGuid, Guid serverSRAGuid)
	{
		return sraStore.Assignment.ValidateServerLevelSummaryResourceAssignment(rscGuid, serverSRAGuid);
	}
}
