using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Project.Server.Library;

public class FieldEditingInfo
{
	private static FieldEditingInfo _shared;

	private IEnumerable<string> _readWriteTaskFieldsWithNC = new string[16]
	{
		"TASK_ACT_WORK", "TASK_CONSTRAINT_TYPE", "TASK_COST", "TASK_DUR", "TASK_FIXED_COST", "TASK_PCT_WORK_COMP", "TASK_PCT_COMP", "TASK_REM_WORK", "TASK_WORK", "TASK_FINISH_DATE",
		"TASK_START_DATE", "TASK_CONSTRAINT_DATE", "PREDS", "TASK_IS_MANUAL", "TASK_NAME", "TASK_LOCKDOWN_BY_MANAGER"
	};

	private IEnumerable<string> _readWriteTaskFields = new string[19]
	{
		"TASK_SCHED_DUR_FMT", "TASK_IS_MARKED", "TASK_IS_COLLAPSED", "TASK_IS_MILESTONE", "TASK_PARENT_UID", "LINK_LAG", "LINK_LAG_FMT", "LINK_PRED_UID", "LINK_SUCC_UID", "LINK_TYPE",
		"TASK_TYPE", "TASK_IS_EFFORT_DRIVEN", "TASK_DEADLINE", "TASK_REM_DUR", "TASK_ACT_DUR", "TASK_ACT_START", "TASK_ACT_FINISH", "TASK_STOP_DATE", "TASK_RESUME_DATE"
	};

	private IEnumerable<string> _readWriteResFields = new string[18]
	{
		"RES_NAME", "PROJ_UID", "RES_INITIALS", "RES_MATERIAL_LABEL", "RES_PHONETICS", "RES_TYPE", "RES_COST_PER_USE", "RES_ACCRUE_AT", "RES_AVAIL_FROM", "RES_AVAIL_TO",
		"RES_BOOKING_TYPE", "RES_CAN_LEVEL", "RES_CODE", "RES_HYPERLINK_ADDRESS", "RES_HYPERLINK_FRIENDLY_NAME", "RES_HYPERLINK_SUB_ADDRESS", "RES_OVT_RATE_FMT", "RES_STD_RATE_FMT"
	};

	private static readonly HashSet<string> ReadOnlyIfProtectedActualsEditInfo = new HashSet<string>
	{
		"TASK_ACT_COST", "TASK_ACT_DUR", "TASK_ACT_OVT_COST", "TASK_ACT_FINISH", "TASK_ACT_START", "TASK_ACT_WORK", "TASK_DEADLINE", "TASK_FIXED_COST_ACCRUAL", "TASK_OUTLINE_LEVEL", "TASK_OVT_COST",
		"TASK_OVT_WORK", "TASK_PCT_COMP", "TASK_PCT_WORK_COMP", "TASK_PHY_PCT_COMP", "TASK_PRIORITY", "TASK_REM_DUR", "TASK_STOP_DATE", "TASK_WBS"
	};

	private static readonly IEnumerable<string> _readWriteAssnFields = new string[4] { "ASSN_START_DATE", "ASSN_FINISH_DATE", "ASSN_WORK", "ASSN_UNITS" };

	private IDictionary<string, FieldEditType> _editInfo;

	public static FieldEditingInfo Shared
	{
		get
		{
			if (_shared == null)
			{
				_shared = new FieldEditingInfo();
			}
			return _shared;
		}
	}

	public IEnumerable<string> ReadWriteTaskFieldsWithNC => _readWriteTaskFieldsWithNC;

	public IEnumerable<string> ReadWriteTaskFields => _readWriteTaskFields;

	public IEnumerable<string> ReadWriteResFields => _readWriteResFields;

	public IEnumerable<string> ReadWriteAssnFields => _readWriteAssnFields;

	public FieldEditType GetFieldEditType(string fieldDBName, bool protectedActuals)
	{
		if (protectedActuals && ReadOnlyIfProtectedActualsEditInfo.Contains(fieldDBName))
		{
			return FieldEditType.ReadOnly;
		}
		if (!_editInfo.TryGetValue(fieldDBName, out var value))
		{
			return FieldEditType.ReadOnly;
		}
		return value;
	}

	private FieldEditingInfo()
	{
		_editInfo = ReadWriteTaskFieldsWithNC.ToDictionary((string str) => str, (string str) => FieldEditType.ReadWriteWithNodeConsistency).AppendDictionary(ReadWriteTaskFields.ToDictionary((string str) => str, (string str) => FieldEditType.ReadWrite)).AppendDictionary(ReadWriteResFields.ToDictionary((string str) => str, (string str) => FieldEditType.ReadWrite))
			.AppendDictionary(ReadWriteAssnFields.ToDictionary((string str) => str, (string str) => FieldEditType.ReadWriteWithNodeConsistency));
	}
}
