using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Library;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct PSDBField
{
	public const string CREATED_DATE = "CREATED_DATE";

	public const string MOD_DATE = "MOD_DATE";

	public const string DELETED_DATE = "DELETED_DATE";

	public const string CREATED_REV_COUNTER = "CREATED_REV_COUNTER";

	public const string MOD_REV_COUNTER = "MOD_REV_COUNTER";

	public const string DELETED_REV_COUNTER = "DELETED_REV_COUNTER";

	public const string MOD_STATUS_REV_COUNTER = "MOD_STATUS_REV_COUNTER";

	public const string REV_RANK = "REV_RANK";

	public const string REV_NEXT_SEED = "REV_NEXT_SEED";

	public const string UPDATE_SEQUENCE_NUMBER = "UPDATE_SEQUENCE_NUMBER";

	public const string UPDATE_COLUMN_NAMES = "UPDATE_COLUMN_NAMES";

	public const string AB_BASE_NUM = "AB_BASE_NUM";

	public const string AB_BASE_START = "AB_BASE_START";

	public const string AB_BASE_FINISH = "AB_BASE_FINISH";

	public const string AB_BASE_WORK = "AB_BASE_WORK";

	public const string AB_BASE_COST = "AB_BASE_COST";

	public const string AB_BASE_COST_PER_USE = "AB_BASE_COST_PER_USE";

	public const string AB_BASE_BUDGET_WORK = "AB_BASE_BUDGET_WORK";

	public const string AB_BASE_BUDGET_COST = "AB_BASE_BUDGET_COST";

	public const string AB_BASE_CONTOUR_DATA = "AB_BASE_CONTOUR_DATA";

	public const string ASSN_STATE = "ASSN_STATE";

	public const string ASSN_TRANS_UID = "ASSN_TRANS_UID";

	public const string ASSN_TRANS_STATE_ENUM = "ASSN_TRANS_STATE_ENUM";

	public const string ASSN_TRANS_TYPE_ENUM = "ASSN_TRANS_TYPE_ENUM";

	public const string ASSN_TRANS_ACTION_ENUM = "ASSN_TRANS_ACTION_ENUM";

	public const string ASSN_TRANS_DELEGATEE_RES_UID = "ASSN_TRANS_DELEGATEE_RES_UID";

	public const string ASSN_TRANS_SUBMITTER_RES_UID = "ASSN_TRANS_SUBMITTER_RES_UID";

	public const string ASSN_TRANS_UPDATE_DATE = "ASSN_TRANS_UPDATE_DATE";

	public const string ASSN_TRANS_SUBMIT_DATE = "ASSN_TRANS_SUBMIT_DATE";

	public const string ASSN_CHANGE_DATA = "ASSN_CHANGE_DATA";

	public const string TASK_CHANGE_DATA = "TASK_CHANGE_DATA";

	public const string ASSN_TRANS_COMMENT_UID = "ASSN_TRANS_COMMENT_UID";

	public const string ASSN_TRANS_COMMENT_TYPE_ENUM = "ASSN_TRANS_COMMENT_TYPE_ENUM";

	public const string ASSN_TRANS_AUTHOR_RES_UID = "ASSN_TRANS_AUTHOR_RES_UID";

	public const string ASSN_TRANS_COMMENT = "ASSN_TRANS_COMMENT";

	public const string ASSN_TRANS_DATE_ENTERED = "ASSN_TRANS_DATE_ENTERED";

	public const string ASSN_UID = "ASSN_UID";

	public const string ASSN_ACT_FINISH = "ASSN_ACT_FINISH";

	public const string ASSN_ACT_START = "ASSN_ACT_START";

	public const string ASSN_IS_OVERALLOCATED = "ASSN_IS_OVERALLOCATED";

	public const string ASSN_UPDATE_NEEDED = "ASSN_UPDATE_NEEDED";

	public const string WASSN_REMOVED_BY_RES = "WASSN_REMOVED_BY_RES";

	public const string ASSN_HAS_LINKED_FIELDS = "ASSN_HAS_LINKED_FIELDS";

	public const string AssignmentHyperlinkHref = "AssignmentHyperlinkHref";

	public const string ASSN_IS_CONFIRMED = "ASSN_IS_CONFIRMED";

	public const string ASSN_TEAM_STATUS_PENDING = "ASSN_TEAM_STATUS_PENDING";

	public const string RES_UID_OWNER = "RES_UID_OWNER";

	public const string ASSN_START_DATE = "ASSN_START_DATE";

	public const string ASSN_FINISH_DATE = "ASSN_FINISH_DATE";

	public const string ASSN_DELAY = "ASSN_DELAY";

	public const string ASSN_LEVELING_DELAY = "ASSN_LEVELING_DELAY";

	public const string ASSN_COST_RATE_TABLE = "ASSN_COST_RATE_TABLE";

	public const string ASSN_MATERIAL_RATE_FMT = "ASSN_MATERIAL_RATE_FMT";

	public const string ASSN_UNITS = "ASSN_UNITS";

	public const string ASSN_WORK = "ASSN_WORK";

	public const string ASSN_ACT_WORK = "ASSN_ACT_WORK";

	public const string ASSN_REG_WORK = "ASSN_REG_WORK";

	public const string ASSN_REM_WORK = "ASSN_REM_WORK";

	public const string ASSN_COST = "ASSN_COST";

	public const string ASSN_ACT_COST = "ASSN_ACT_COST";

	public const string ASSN_REM_COST = "ASSN_REM_COST";

	public const string ASSN_OVT_WORK = "ASSN_OVT_WORK";

	public const string ASSN_ACT_OVT_WORK = "ASSN_ACT_OVT_WORK";

	public const string ASSN_REM_OVT_WORK = "ASSN_REM_OVT_WORK";

	public const string ASSN_REM_OVT_COST = "ASSN_REM_OVT_COST";

	public const string ASSN_BOOKING_TYPE = "ASSN_BOOKING_TYPE";

	public const string ASSN_PARENT_UID = "ASSN_PARENT_UID";

	public const string TASK_NAME = "TASK_NAME";

	public const string WRES_UID_MANAGER = "WRES_UID_MANAGER";

	public const string ASSN_LAST_WORK = "ASSN_LAST_WORK";

	public const string WASSN_COMMENTS = "WASSN_COMMENTS";

	public const string WASSN_HISTORY_NOTES = "WASSN_HISTORY_NOTES";

	public const string WASSN_NOTE_STATUS = "WASSN_NOTE_STATUS";

	public const string WASSN_IS_CONFIRMED = "WASSN_IS_CONFIRMED";

	public const string WASSN_MGR_UPDATED = "WASSN_MGR_UPDATED";

	public const string WASSN_LOCKDOWN_BY_MANAGER = "WASSN_LOCKDOWN_BY_MANAGER";

	public const string WASSN_CREATED_BY_RES_UID = "WASSN_CREATED_BY_RES_UID";

	public const string WASSN_CURRENT_TRACKING_MODE = "WASSN_CURRENT_TRACKING_MODE";

	public const string WASSN_UPDATE_TRACKING_MODE = "WASSN_UPDATE_TRACKING_MODE";

	public const string WASSN_SEND_UPDATE_NEEDED = "WASSN_SEND_UPDATE_NEEDED";

	public const string WASSN_DELETED_IN_PROJ = "WASSN_DELETED_IN_PROJ";

	public const string WASSN_RESOURCE_UPDATE = "WASSN_RESOURCE_UPDATE";

	public const string WASSN_REQUEST_UPDATE = "WASSN_REQUEST_UPDATE";

	public const string WASSN_UPDATES_ACCEPTED = "WASSN_UPDATES_ACCEPTED";

	public const string WASSN_ACTUALS_PENDING = "WASSN_ACTUALS_PENDING";

	public const string WASSN_DELEG_PENDING = "WASSN_DELEG_PENDING";

	public const string WASSN_IS_DELEGATED = "WASSN_IS_DELEGATED";

	public const string WASSN_IS_NEW_ASSN = "WASSN_IS_NEW_ASSN";

	public const string ASSN_RESPONSE_PENDING = "ASSN_RESPONSE_PENDING";

	public const string WASSN_UPDATE_STATUS = "WASSN_UPDATE_STATUS";

	public const string WASSN_LAST_DELEG_UID = "WASSN_LAST_DELEG_UID";

	public const string ASSN_PCT_WORK_COMPLETE = "ASSN_PCT_WORK_COMPLETE";

	public const string WASSN_SEND_UPDATE_DATE = "WASSN_SEND_UPDATE_DATE";

	public const string WASSN_SUMMARY_PROGRESS = "WASSN_SUMMARY_PROGRESS";

	public const string WRES_TEAM_LEAD_UID = "WRES_TEAM_LEAD_UID";

	public const string WNWRK_UID = "WNWRK_UID";

	public const string WNWORK_ENTRY_UID = "WNWORK_ENTRY_UID";

	public const string ASSN_TD_MOD_DATE = "ASSN_TD_MOD_DATE";

	public const string ASSN_TD_MOD_COUNTER = "ASSN_TD_MOD_COUNTER";

	public const string ASSN_BINARY_DATA = "ASSN_BINARY_DATA";

	public const string ASSN_CONTOUR_DATA = "ASSN_CONTOUR_DATA";

	public const string WASSN_ASSIGNED_TO_EXISTING = "WASSN_ASSIGNED_TO_EXISTING";

	public const string ASSN_STOP_DATE = "ASSN_STOP_DATE";

	public const string ASSN_RESUME_DATE = "ASSN_RESUME_DATE";

	public const string ASSN_OVT_COST = "ASSN_OVT_COST";

	public const string ASSN_ACT_OVT_COST = "ASSN_ACT_OVT_COST";

	public const string ASSN_COST_IS_VALID = "ASSN_COST_IS_VALID";

	public const string WASSN_UPDATE_CONFLICT = "WASSN_UPDATE_CONFLICT";

	public const string ASSN_BUDGET_COST = "ASSN_BUDGET_COST";

	public const string ASSN_BUDGET_WORK = "ASSN_BUDGET_WORK";

	public const string ASSN_DEMAND_REQ = "ASSN_DEMAND_REQ";

	public const string EWS_ID = "EWS_ID";

	public const string EWS_PARENT_FOLDERID = "EWS_PARENT_FOLDERID";

	public const string ASSN_IS_PUBLISHED = "ASSN_IS_PUBLISHED";

	public const string ASSN_COST_IS_EDITED = "ASSN_COST_IS_EDITED";

	public const string ASSN_OTHER_TYPE = "ASSN_OTHER_TYPE";

	public const string ASSN_CV = "ASSN_CV";

	public const string ASSN_NOTES = "ASSN_NOTES";

	public const string ASSN_VAC = "ASSN_VAC";

	public const string ASSN_SV = "ASSN_SV";

	public const string ASSN_SYS_IGNORE_RES_CAL = "ASSN_SYS_IGNORE_RES_CAL";

	public const string ASSN_OWNER_NAME = "ASSN_OWNER_NAME";

	public const string ASSN_OWNER_EMAIL = "ASSN_OWNER_EMAIL";

	public const string ASSN_STATUS_MANAGER_NAME = "ASSN_STATUS_MANAGER_NAME";

	public const string ASSN_STATUS_MANAGER_EMAIL = "ASSN_STATUS_MANAGER_EMAIL";

	public const string ASSN_HYPERLINK_FRIENDLY_NAME = "ASSN_HYPERLINK_FRIENDLY_NAME";

	public const string ASSN_HYPERLINK_ADDRESS = "ASSN_HYPERLINK_ADDRESS";

	public const string ASSN_HYPERLINK_SUB_ADDRESS = "ASSN_HYPERLINK_SUB_ADDRESS";

	public const string ASSN_WORK_VAR = "ASSN_WORK_VAR";

	public const string ASSN_COST_VAR = "ASSN_COST_VAR";

	public const string ASSN_TASK_MANAGEMENT_FLAGS = "ASSN_TASK_MANAGEMENT_FLAGS";

	public const string EWS_NEED_SYNC = "EWS_NEED_SYNC";

	public const string EWS_NEED_PULL = "EWS_NEED_PULL";

	public const string ASSN_TEAM_STATUS_PENDING_SAVED = "ASSN_TEAM_STATUS_PENDING_SAVED";

	public const string MATERIAL_LABEL = "MATERIAL_LABEL";

	public const string TASK_STATUS_MANAGER_NAME = "TASK_STATUS_MANAGER_NAME";

	public const string TASK_SUMMARY_NAME = "TASK_SUMMARY_NAME";

	[Obsolete("The ASSN_STATUS_MANAGER_NAMES view field has been removed. Use TASK_STATUS_MANAGER_NAME instead.")]
	public const string ASSN_STATUS_MANAGER_NAMES = "ASSN_STATUS_MANAGER_NAMES";

	public const string CUSTOM_FIELD_UID = "CUSTOM_FIELD_UID";

	public const string ATTRIBUTE_UID = "ATTRIBUTE_UID";

	public const string FLAG_VALUE = "FLAG_VALUE";

	public const string NUM_VALUE = "NUM_VALUE";

	public const string COST_VALUE = "COST_VALUE";

	public const string TEXT_VALUE = "TEXT_VALUE";

	public const string FIELD_TYPE_ENUM = "FIELD_TYPE_ENUM";

	public const string DATE_VALUE = "DATE_VALUE";

	public const string CODE_VALUE = "CODE_VALUE";

	public const string DUR_VALUE = "DUR_VALUE";

	public const string DUR_FMT = "DUR_FMT";

	public const string TASK_DURATION_IS_ELAPSED = "TASK_DURATION_IS_ELAPSED";

	public const string INDICATOR_VALUE = "INDICATOR_VALUE";

	public const string ASSN_ENTSUMPROJID = "ASSN_ENTSUMPROJID";

	public const string ASSN_ACWP = "ASSN_ACWP";

	public const string ASSN_BCWP = "ASSN_BCWP";

	public const string ASSN_BCWS = "ASSN_BCWS";

	public const string ASSN_RES_TYPE = "ASSN_RES_TYPE";

	public const string ASSN_WORK_CONTOUR = "ASSN_WORK_CONTOUR";

	public const string ASSN_START_VAR = "ASSN_START_VAR";

	public const string ASSN_FINISH_VAR = "ASSN_FINISH_VAR";

	public const string ASSN_HAS_NOTES = "ASSN_HAS_NOTES";

	public const string ASSN_DELAY_FMT = "ASSN_DELAY_FMT";

	public const string ASSN_RTF_NOTES = "ASSN_RTF_NOTES";

	public const string MOD_REV_RANK = "MOD_REV_RANK";

	public const string CAL_UID = "CAL_UID";

	public const string CAL_BASE_UID = "CAL_BASE_UID";

	public const string CAL_IS_BASE_CAL = "CAL_IS_BASE_CAL";

	public const string CAL_IS_ENTERPRISE_CAL = "CAL_IS_ENTERPRISE_CAL";

	public const string CAL_NAME = "CAL_NAME";

	public const string CAL_INFO = "CAL_INFO";

	public const string CAL_ENT_UID = "CAL_ENT_UID";

	public const string CAL_CHECKEDOUT = "CAL_CHECKEDOUT";

	public const string CAL_CHECKOUTBY = "CAL_CHECKOUTBY";

	public const string CAL_CURRENT_REV_COUNTER = "CAL_CURRENT_REV_COUNTER";

	public const string CAL_CURRENT_REV_RANK = "CAL_CURRENT_REV_RANK";

	public const string BASE_CAL_NAME = "BASE_CAL_NAME";

	public const string CAL_CHECKOUTDATE = "CAL_CHECKOUTDATE";

	public const string MD_PROP_CURRENT_REV_RANK = "MD_PROP_CURRENT_REV_RANK";

	public const string MD_PROP_CURRENT_REV_COUNTER = "MD_PROP_CURRENT_REV_COUNTER";

	public const string MD_AGGREGATION_TYPE_ENUM = "MD_AGGREGATION_TYPE_ENUM";

	public const string MD_PROP_IS_WORKFLOW_CONTROLLED = "MD_PROP_IS_WORKFLOW_CONTROLLED";

	public const string MD_PROP_IS_EDITABLE_IN_VISIBILITY = "MD_PROP_IS_EDITABLE_IN_VISIBILITY";

	public const string MD_PROP_DEPARTMENT_UID = "MD_PROP_DEPARTMENT_UID";

	public const string MD_PROP_IS_MULTILINE_TEXT = "MD_PROP_IS_MULTILINE_TEXT";

	public const string MD_PROP_DESCRIPTION = "MD_PROP_DESCRIPTION";

	public const string MD_PROP_CHECKOUTDATE = "MD_PROP_CHECKOUTDATE";

	public const string const_dbWOBJ_DOC_REF_CNT = "WOBJ_DOC_REF_CNT";

	public const string const_dbWOBJ_DOC_REF_CNT_PORTFOLIO = "WOBJ_DOC_REF_CNT_PORTFOLIO";

	public const string const_dbWOBJ_ISSUE_REF_CNT = "WOBJ_ISSUE_REF_CNT";

	public const string const_dbWOBJ_ISSUE_REF_CNT_PORTFOLIO = "WOBJ_ISSUE_REF_CNT_PORTFOLIO";

	public const string const_dbWOBJ_RISK_REF_CNT = "WOBJ_RISK_REF_CNT";

	public const string const_dbWOBJ_RISK_REF_CNT_PORTFOLIO = "WOBJ_RISK_REF_CNT_PORTFOLIO";

	public const string TIME_BY_DAY = "TIME_BY_DAY";

	public const string CAPACITY = "CAPACITY";

	public const string CP_START_DATE = "StartDate";

	public const string CP_END_DATE = "EndDate";

	public const string ASSIGNMENT_WORK = "ASSIGNMENT_WORK";

	public const string TIMESHEET_WORK = "TIMESHEET_WORK";

	public const string PROJECTUID = "PROJECTUID";

	public const string PROJECTNAME = "PROJECTNAME";

	public const string EGMT_UID = "EGMT_UID";

	public const string EGMT_NAME = "EGMT_NAME";

	public const string EGMT_LAST_MODIFIED_BY_RES_UID = "LAST_MODIFIED_BY_RES_UID";

	public const string EGMT_LAST_MODIFIED_BY_RES_NAME = "LAST_MODIFIED_BY_RES_NAME";

	public const string EGMT_SUBMITTER_RES_UID = "SUBMITTER_RES_UID";

	public const string EGMT_SUBMITTER_RES_NAME = "SUBMITTER_RES_NAME";

	public const string EGMT_REVIEWER_RES_UID = "REVIEWER_RES_UID";

	public const string EGMT_REVIEWER_RES_NAME = "REVIEWER_RES_NAME";

	public const string EGMT_CREATED_DATE = "CREATED_DATE";

	public const string EGMT_SUBMITTED_DATE = "SUBMITTED_DATE";

	public const string EGMT_REVIEWED_DATE = "REVIEWED_DATE";

	public const string EGMT_LAST_MODIFIED_DATE = "LAST_MODIFIED_DATE";

	public const string EGMT_START_DATE = "START_DATE";

	public const string EGMT_FINISH_DATE = "FINISH_DATE";

	public const string EGMT_MAX_UNITS = "MAX_UNITS";

	public const string EGMT_WORK = "WORK";

	public const string EGMT_DRAFT_START_DATE = "DRAFT_START_DATE";

	public const string EGMT_DRAFT_FINISH_DATE = "DRAFT_FINISH_DATE";

	public const string EGMT_DRAFT_MAX_UNITS = "DRAFT_MAX_UNITS";

	public const string EGMT_DRAFT_WORK = "DRAFT_WORK";

	public const string EGMT_PROPOSED_START_DATE = "PROPOSED_START_DATE";

	public const string EGMT_PROPOSED_FINISH_DATE = "PROPOSED_FINISH_DATE";

	public const string EGMT_PROPOSED_MAX_UNITS = "PROPOSED_MAX_UNITS";

	public const string EGMT_PROPOSED_WORK = "PROPOSED_WORK";

	public const string EGMT_COMMITTED_START_DATE = "COMMITTED_START_DATE";

	public const string EGMT_COMMITTED_FINISH_DATE = "COMMITTED_FINISH_DATE";

	public const string EGMT_COMMITTED_MAX_UNITS = "COMMITTED_MAX_UNITS";

	public const string EGMT_COMMITTED_WORK = "COMMITTED_WORK";

	public const string EGMT_STATUS = "STATUS";

	public const string EGMT_DRAFT_REV_COUNTER = "DRAFT_REV_COUNTER";

	public const string EGMT_PROPOSED_REV_COUNTER = "PROPOSED_REV_COUNTER";

	public const string EGMT_COMMITTED_REV_COUNTER = "COMMITTED_REV_COUNTER";

	public const string EGMT_DRAFT_CUSTOM_CONTOUR = "EGMT_DRAFT_CUSTOM_CONTOUR";

	public const string EGMT_PROPOSED_CUSTOM_CONTOUR = "EGMT_PROPOSED_CUSTOM_CONTOUR";

	public const string EGMT_COMMITTED_CUSTOM_CONTOUR = "EGMT_COMMITTED_CUSTOM_CONTOUR";

	public const string EGMT_PUBLISHED_PROJ_UID = "PUBLISHED_PROJ_UID";

	public const string ENTITY_LINK_UID = "ENTITY_LINK_UID";

	public const string PROPERTY_TYPE = "PROPERTY_TYPE";

	public const string PROPERTY_VALUE = "PROPERTY_VALUE";

	public const string ENTITY_LINK_COUNT = "ENTITY_LINK_COUNT";

	public const string LINK_UID = "LINK_UID";

	public const string LINK_PRED_UID = "LINK_PRED_UID";

	public const string LINK_SUCC_UID = "LINK_SUCC_UID";

	public const string LINK_TYPE = "LINK_TYPE";

	public const string LINK_LAG_FMT = "LINK_LAG_FMT";

	public const string LINK_LAG = "LINK_LAG";

	internal const string PROJ_SUCC_UID = "PROJ_SUCC_UID";

	internal const string PROJ_PRED_UID = "PROJ_PRED_UID";

	public const string LT_MASK_STRUCT_LEVEL = "LT_MASK_STRUCT_LEVEL";

	public const string LT_MASK_STRUCT_TYPE_ENUM = "LT_MASK_STRUCT_TYPE_ENUM";

	public const string LT_MASK_STRUCT_LENGTH = "LT_MASK_STRUCT_LENGTH";

	public const string LT_MASK_VALUE_SEPARATOR = "LT_MASK_VALUE_SEPARATOR";

	public const string LT_STRUCT_UID = "LT_STRUCT_UID";

	public const string LT_PARENT_STRUCT_UID = "LT_PARENT_STRUCT_UID";

	public const string LT_STRUCT_BINARY_DATA = "LT_STRUCT_BINARY_DATA";

	public const string LT_VALUE = "LT_VALUE";

	public const string LT_VALUE_DESC = "LT_VALUE_DESC";

	public const string LT_VALUE_FULL = "LT_VALUE_FULL";

	public const string LT_VALUE_TEXT = "LT_VALUE_TEXT";

	public const string LT_VALUE_DATE = "LT_VALUE_DATE";

	public const string LT_VALUE_NUM = "LT_VALUE_NUM";

	public const string LT_VALUE_DUR = "LT_VALUE_DUR";

	public const string LT_VALUE_DUR_FMT = "LT_VALUE_DUR_FMT";

	public const string LT_VALUE_SORT_INDEX = "LT_VALUE_SORT_INDEX";

	public const string LT_LCID = "LT_LCID";

	public const string LT_UID = "LT_UID";

	public const string LT_NAME = "LT_NAME";

	public const string LT_SORT_ORDER_ENUM = "LT_SORT_ORDER_ENUM";

	public const string LT_PRIMARY_LCID = "LT_PRIMARY_LCID";

	public const string LT_FILL_ALL_LEVELS = "LT_FILL_ALL_LEVELS";

	public const string LT_ONLY_ALLOW_CODES_IN_TABLE = "LT_ONLY_ALLOW_CODES_IN_TABLE";

	public const string LT_ONLY_ALLOW_LEAF_NODES = "LT_ONLY_ALLOW_LEAF_NODES";

	public const string LT_CHECKEDOUT = "LT_CHECKEDOUT";

	public const string LT_CHECKOUTBY = "LT_CHECKOUTBY";

	public const string LT_CURRENT_REV_COUNTER = "LT_CURRENT_REV_COUNTER";

	public const string LT_CURRENT_REV_RANK = "LT_CURRENT_REV_RANK";

	public const string LT_CHECKOUTDATE = "LT_CHECKOUTDATE";

	public const string MD_PROP_UID = "MD_PROP_UID";

	public const string MD_LOOKUP_TABLE_UID = "MD_LOOKUP_TABLE_UID";

	public const string MD_PROP_IS_REQUIRED = "MD_PROP_IS_REQUIRED";

	public const string MD_PROP_ROLLDOWN_TO_ASSN = "MD_PROP_ROLLDOWN_TO_ASSN";

	public const string MD_PHYS_TAB_UID = "MD_PHYS_TAB_UID";

	public const string MD_PROP_DEFAULT_VALUE = "MD_PROP_DEFAULT_VALUE";

	public const string MD_PROP_IS_LEAF_NODE_ONLY = "MD_PROP_IS_LEAF_NODE_ONLY";

	public const string MD_PROP_COPY_ON_REASSIGNMENT = "MD_PROP_COPY_ON_REASSIGNMENT";

	public const string MD_PROP_USE_FOR_MATCHING = "MD_PROP_USE_FOR_MATCHING";

	public const string MD_PROP_GRAPHICAL_INDICATOR = "MD_PROP_GRAPHICAL_INDICATOR";

	public const string MD_PROP_SUMM_GRAPHICAL_INDICATOR = "MD_PROP_SUMM_GRAPHICAL_INDICATOR";

	public const string MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR = "MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR";

	public const string MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP = "MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP";

	public const string MD_PROP_CHECKOUTBY = "MD_PROP_CHECKOUTBY";

	public const string MD_PROP_UID_SECONDARY = "MD_PROP_UID_SECONDARY";

	public const string MD_PROP_ID_SECONDARY = "MD_PROP_ID_SECONDARY";

	public const string MD_PROP_HAS_GRAPHICAL_INDICATOR = "MD_PROP_HAS_GRAPHICAL_INDICATOR";

	public const string MD_PROP_MAX_VALUES = "MD_PROP_MAX_VALUES";

	public const string PM_UID = "PM_UID";

	public const string PM_NAME = "PM_NAME";

	public const string PM_DESC = "PM_DESC";

	public const string PM_LAST_UPDATED_DATE = "PM_LAST_UPDATED_DATE";

	public const string PM_CHECKEDOUT = "PM_CHECKEDOUT";

	public const string PM_CHECKOUTBY = "PM_CHECKOUTBY";

	public const string PM_CHECKOUTBYNAME = "CHECKED_OUT_BY_NAME";

	public const string OPTIMIZER_DECISION = "OPTIMIZER_DECISION";

	public const string PLANNER_DECISION = "PLANNER_DECISION";

	public const string OPTIMIZER_MOD_DATE = "OPTIMIZER_MOD_DATE";

	public const string PLANNER_MOD_DATE = "PLANNER_MOD_DATE";

	public const string PLANNER_START_DATE = "PLANNER_START_DATE";

	public const string PLANNER_END_DATE = "PLANNER_END_DATE";

	public const string ENTITY_UID = "ENTITY_UID";

	public const string PFE_UID = "PFE_UID";

	public const string PFE_OBJECT_NAME = "PFE_OBJECT_NAME";

	public const string PFE_OBJECT_DATA = "PFE_OBJECT_DATA";

	public const string PFE_PROPERTIES = "PFE_PROPERTIES";

	public const string MD_PROP_ID = "MD_PROP_ID";

	public const string MD_ENT_TYPE_UID = "MD_ENT_TYPE_UID";

	public const string MD_PROP_NAME = "MD_PROP_NAME";

	public const string MD_PROP_TYPE_ENUM = "MD_PROP_TYPE_ENUM";

	public const string MD_PROP_FORMULA = "MD_PROP_FORMULA";

	public const string PROJ_UID = "PROJ_UID";

	public const string PROJ_NAME = "PROJ_NAME";

	public const string PROJ_PROP_AUTHOR = "PROJ_PROP_AUTHOR";

	public const string PROJ_OPT_CALC_ACT_COSTS = "PROJ_OPT_CALC_ACT_COSTS";

	public const string PROJ_PROP_CATEGORY = "PROJ_PROP_CATEGORY";

	public const string PROJ_PROP_COMPANY = "PROJ_PROP_COMPANY";

	public const string PROJ_OPT_CRITICAL_SLACK_LIMIT = "PROJ_OPT_CRITICAL_SLACK_LIMIT";

	public const string PROJ_NEW_TASKS_ARE_MANUAL = "PROJ_NEW_TASKS_ARE_MANUAL";

	public const string PROJ_OPT_CURRENCY_DIGITS = "PROJ_OPT_CURRENCY_DIGITS";

	public const string PROJ_OPT_CURRENCY_POSITION = "PROJ_OPT_CURRENCY_POSITION";

	public const string PROJ_OPT_CURRENCY_SYMBOL = "PROJ_OPT_CURRENCY_SYMBOL";

	public const string PROJ_OPT_CURRENCY_CODE = "PROJ_OPT_CURRENCY_CODE";

	public const string PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN = "PROJ_OPT_NEW_TASKS_ARE_EFFORT_DRIVEN";

	public const string PROJ_INFO_CURRENT_DATE = "PROJ_INFO_CURRENT_DATE";

	public const string PROJ_OPT_DEF_FINISH_TIME = "PROJ_OPT_DEF_FINISH_TIME";

	public const string PROJ_OPT_DEF_FIX_COST_ACCRUAL = "PROJ_OPT_DEF_FIX_COST_ACCRUAL";

	public const string PROJ_OPT_MINUTES_PER_DAY = "PROJ_OPT_MINUTES_PER_DAY";

	public const string PROJ_OPT_MINUTES_PER_WEEK = "PROJ_OPT_MINUTES_PER_WEEK";

	public const string PROJ_OPT_DEF_OVT_RATE = "PROJ_OPT_DEF_OVT_RATE";

	public const string PROJ_OPT_DEF_STD_RATE = "PROJ_OPT_DEF_STD_RATE";

	public const string PROJ_OPT_DEF_START_TIME = "PROJ_OPT_DEF_START_TIME";

	public const string PROJ_OPT_DEF_TASK_TYPE = "PROJ_OPT_DEF_TASK_TYPE";

	public const string PROJ_OPT_DUR_ENTRY_FMT = "PROJ_OPT_DUR_ENTRY_FMT";

	public const string PROJ_INFO_FINISH_DATE = "PROJ_INFO_FINISH_DATE";

	public const string PROJ_OPT_HONOR_CONSTRAINTS = "PROJ_OPT_HONOR_CONSTRAINTS";

	public const string PROJ_PROP_KEYWORDS = "PROJ_PROP_KEYWORDS";

	public const string PROJ_LAST_SAVED = "PROJ_LAST_SAVED";

	public const string PROJ_PROP_MANAGER = "PROJ_PROP_MANAGER";

	public const string PROJ_OPT_MULT_CRITICAL_PATHS = "PROJ_OPT_MULT_CRITICAL_PATHS";

	public const string PROJ_CREATION_DATE = "PROJ_CREATION_DATE";

	public const string PROJ_INFO_SCHED_FROM = "PROJ_INFO_SCHED_FROM";

	public const string PROJ_OPT_SPLIT_IN_PROGRESS = "PROJ_OPT_SPLIT_IN_PROGRESS";

	public const string PROJ_OPT_SPREAD_ACT_COSTS = "PROJ_OPT_SPREAD_ACT_COSTS";

	public const string PROJ_OPT_SPREAD_PCT_COMP = "PROJ_OPT_SPREAD_PCT_COMP";

	public const string PROJ_INFO_START_DATE = "PROJ_INFO_START_DATE";

	public const string PROJ_INFO_STATUS_DATE = "PROJ_INFO_STATUS_DATE";

	public const string PROJ_PROP_SUBJECT = "PROJ_PROP_SUBJECT";

	public const string PROJ_PROP_TITLE = "PROJ_PROP_TITLE";

	public const string PROJ_OPT_TASK_UPDATES_RES = "PROJ_OPT_TASK_UPDATES_RES";

	public const string PROJ_OPT_WORK_ENTRY_FMT = "PROJ_OPT_WORK_ENTRY_FMT";

	public const string PROJ_OPT_WEEK_START_DAY = "PROJ_OPT_WEEK_START_DAY";

	public const string PROJ_OPT_FY_START_MONTH = "PROJ_OPT_FY_START_MONTH";

	public const string PROJ_OPT_FY_USE_START_YR = "PROJ_OPT_FY_USE_START_YR";

	public const string PROJ_OPT_DAYS_PER_MONTH = "PROJ_OPT_DAYS_PER_MONTH";

	public const string PROJ_OPT_NEW_TASK_EST = "PROJ_OPT_NEW_TASK_EST";

	public const string PROJ_OPT_SHOW_EST_DUR = "PROJ_OPT_SHOW_EST_DUR";

	public const string PROJ_EXT_EDITED = "PROJ_EXT_EDITED";

	public const string PROJ_PUBLISH_STATUS = "PROJ_PUBLISH_STATUS";

	public const string PROJ_TYPE = "PROJ_TYPE";

	public const string PROJ_TYPE_NAME = "PROJ_TYPE_NAME";

	public const string PROJ_CHECKOUTBY = "PROJ_CHECKOUTBY";

	public const string PROJ_CHECKOUTBY_EMAIL = "PROJ_CHECKOUTBY_EMAIL";

	public const string PROJ_CHECKOUTDATE = "PROJ_CHECKOUTDATE";

	public const string PROJ_SESSION_UID = "PROJ_SESSION_UID";

	public const string PROJ_SESSION_DESCRIPTION = "PROJ_SESSION_DESCRIPTION";

	public const string PROJ_READ_COUNT = "PROJ_READ_COUNT";

	public const string PROJ_READ_LOCK_DATE = "PROJ_READ_LOCK_DATE";

	public const string PROJ_WINPROJ_VERSION_NUMBER = "PROJ_WINPROJ_VERSION_NUMBER";

	public const string PROJ_WRITE_LOCK_DATE = "PROJ_WRITE_LOCK_DATE";

	public const string PROJ_WRITE_PENDING_DATE = "PROJ_WRITE_PENDING_DATE";

	public const string PROJ_VERSION = "PROJ_VERSION";

	public const string PROJ_VERSION_UID = "PROJ_VERSION_UID";

	public const string PROJ_VERSION_DESCRIPTION = "PROJ_VERSION_DESCRIPTION";

	public const string PROJ_PROTECTED_ACTUALS_SYNCH = "PROJ_PROTECTED_ACTUALS_SYNCH";

	public const string PROJ_ENT_LIST_SEPARATOR = "PROJ_ENT_LIST_SEPARATOR";

	public const string WPROJ_DESCRIPTION = "WPROJ_DESCRIPTION";

	public const string WLOCAL_PATH = "WLOCAL_PATH";

	public const string WPROJ_TRACKING_METHOD = "WPROJ_TRACKING_METHOD";

	public const string WPROJ_LAST_PUB = "WPROJ_LAST_PUB";

	public const string WPROJ_TYPE = "WPROJ_TYPE";

	public const string WPROJ_STS_SUBWEB_NAME = "WPROJ_STS_SUBWEB_NAME";

	public const string WSTS_SERVER_UID = "WSTS_SERVER_UID";

	public const string WPROJ_ISSUE_LIST_NAME = "WPROJ_ISSUE_LIST_NAME";

	public const string WPROJ_RISK_LIST_NAME = "WPROJ_RISK_LIST_NAME";

	public const string WSS_PWA_ADMIN_ROLE_ID = "WSS_PWA_ADMIN_ROLE_ID";

	public const string WSS_PWA_PROJECT_MANAGER_ROLE_ID = "WSS_PWA_PROJECT_MANAGER_ROLE_ID";

	public const string WSS_PWA_TEAM_MEMBER_ROLE_ID = "WSS_PWA_TEAM_MEMBER_ROLE_ID";

	public const string WSS_PWA_READER_ROLE_ID = "WSS_PWA_READER_ROLE_ID";

	public const string WSS_LISTITEM_UID = "WSS_LISTITEM_UID";

	public const string PROJ_PROPOSAL_WORKFLOW_INSTANCE_UID = "PROJ_PROPOSAL_WORKFLOW_INSTANCE_UID";

	public const string PROJ_TOTAL_DOC_COUNT = "PROJ_TOTAL_DOC_COUNT";

	public const string PROJ_ACTIVE_ISSUE_COUNT = "PROJ_ACTIVE_ISSUE_COUNT";

	public const string PROJ_ACTIVE_RISK_COUNT = "PROJ_ACTIVE_RISK_COUNT";

	public const string PROJ_CREATED_DATE = "CREATED_DATE";

	public const string PROJ_MOD_DATE = "MOD_DATE";

	public const string PROJ_CURRENT_REV_COUNTER = "PROJ_CURRENT_REV_COUNTER";

	public const string PROJ_CURRENT_REV_RANK = "PROJ_CURRENT_REV_RANK";

	public const string PROJ_WBS_PREFIX = "PROJ_WBS_PREFIX";

	public const string ASSN_WINPROJ_UNIQUE_ID = "ASSN_WINPROJ_UNIQUE_ID";

	public const string IDEA_WEB_UID = "IDEA_WEB_UID";

	public const string IDEA_LIST_UID = "IDEA_LIST_UID";

	public const string IDEA_ITEM_ID = "IDEA_ITEM_ID";

	public const string PROJ_SUMMARY_TASK_UID = "PROJ_SUMMARY_TASK_UID";

	public const string PROJ_IS_VISIBILITY_MODE = "PROJ_IS_VISIBILITY_MODE";

	public const string PROJ_IS_TASK_LIST = "PROJ_IS_TASK_LIST";

	public const string WSS_REMOVED = "WSS_REMOVED";

	public const string PROJ_UTILIZATION_TYPE = "PROJ_UTILIZATION_TYPE";

	public const string PROJ_UTILIZATION_DATE = "PROJ_UTILIZATION_DATE";

	public const string PROJ_IDENTIFIER = "PROJ_IDENTIFIER";

	internal const string PROJ_MOVE_ACTUAL_IF_LATER = "PROJ_MOVE_ACTUAL_IF_LATER";

	internal const string PROJ_MOVE_REMAINING_TO_STATUS = "PROJ_MOVE_REMAINING_TO_STATUS";

	internal const string PROJ_MOVE_REMAINING_IF_EARLIER = "PROJ_MOVE_REMAINING_IF_EARLIER";

	internal const string PROJ_MOVE_ACTUAL_TO_STATUS = "PROJ_MOVE_ACTUAL_TO_STATUS";

	internal const string PROJ_DEF_CAL = "PROJ_DEF_CAL";

	internal const string CAL_UID_BASELINE = "CAL_UID_BASELINE";

	public const string PROJ_CAN_READ = "PROJ_CAN_READ";

	public const string PROJ_CAN_EDIT = "PROJ_CAN_EDIT";

	public const string PROJ_CHECKEDOUT = "PROJ_CHECKEDOUT";

	public const string PROJ_CHECKEDOUT_TO_YOU = "PROJ_CHECKEDOUT_TO_YOU";

	public const string PROJ_CHECKOUTBY_NAME = "PROJ_CHECKOUTBY_NAME";

	public const string PROJ_CAN_BUILD_TEAM = "PROJ_CAN_BUILD_TEAM";

	public const string PROJ_IS_SERVER_READONLY = "PROJ_IS_SERVER_READONLY";

	public const string PROJ_STATUS = "PROJ_STATUS";

	public const string PROJ_IS_MASTER_PROJECT = "PROJ_IS_MASTER_PROJECT";

	public const string HAS_WRITE_LOCK = "HAS_WRITE_LOCK";

	internal const string PROJ_WORKSPACE_FULL_URL = "PROJ_WORKSPACE_FULL_URL";

	internal const string PROJ_OWNER_NAME = "PROJ_OWNER_NAME";

	public const string REMINDER_UID = "REMINDER_UID";

	public const string RECIPIENT_TYPE = "RECIPIENT_TYPE";

	public const string FREQUENCY_PERIOD = "FREQUENCY_PERIOD";

	public const string FREQUENCY_VALUE = "FREQUENCY_VALUE";

	public const string NEXT_RUN = "NEXT_RUN";

	public const string REMINDER_ADDDATE = "REMINDER_ADDDATE";

	public const string REMINDER_SUBDATE = "REMINDER_SUBDATE";

	public const string ResourceUID = "ResourceUID";

	public const string ManagerUID = "ManagerUID";

	public const string TeamMemberUID = "TeamMemberUID";

	public const string RB_BASE_NUM = "RB_BASE_NUM";

	public const string RB_BASE_WORK = "RB_BASE_WORK";

	public const string RB_BASE_COST = "RB_BASE_COST";

	public const string RB_BASE_BUDGET_WORK = "RB_BASE_BUDGET_WORK";

	public const string RB_BASE_BUDGET_COST = "RB_BASE_BUDGET_COST";

	public const string RB_BASE_CONTOUR_DATA = "RB_BASE_CONTOUR_DATA";

	public const string RESERVED_DATA = "RESERVED_DATA";

	public const string RES_ACWP = "RES_ACWP";

	public const string WRES_UID = "WRES_UID";

	public const string RES_BCWP = "RES_BCWP";

	public const string RES_BCWS = "RES_BCWS";

	public const string RES_NUM_OBJECTS = "RES_NUM_OBJECTS";

	public const string EXT_EDIT_REF_DATA = "EXT_EDIT_REF_DATA";

	public const string RES_UID = "RES_UID";

	public const string RES_ID = "RES_ID";

	public const string RES_HAS_LINKED_FIELDS = "RES_HAS_LINKED_FIELDS";

	public const string RES_IS_OVERALLOCATED = "RES_IS_OVERALLOCATED";

	public const string RES_TYPE = "RES_TYPE";

	public const string RES_TYPE_NAME = "RES_TYPE_NAME";

	public const string RES_HAS_NOTES = "RES_HAS_NOTES";

	public const string RES_CAN_LEVEL = "RES_CAN_LEVEL";

	public const string RES_STD_RATE_FMT = "RES_STD_RATE_FMT";

	public const string RES_OVT_RATE_FMT = "RES_OVT_RATE_FMT";

	public const string RES_ACCRUE_AT = "RES_ACCRUE_AT";

	public const string RES_WORKGROUP_MESSAGING = "RES_WORKGROUP_MESSAGING";

	public const string RES_CAL_UID = "RES_CAL_UID";

	public const string RES_AVAIL_FROM = "RES_AVAIL_FROM";

	public const string RES_AVAIL_TO = "RES_AVAIL_TO";

	public const string RES_STD_RATE = "RES_STD_RATE";

	public const string RES_OVT_RATE = "RES_OVT_RATE";

	public const string RES_MAX_UNITS = "RES_MAX_UNITS";

	public const string RES_WORK = "RES_WORK";

	public const string RES_ACT_WORK = "RES_ACT_WORK";

	public const string RES_BASE_WORK = "RES_BASE_WORK";

	public const string RES_OVT_WORK = "RES_OVT_WORK";

	public const string RES_COST_PER_USE = "RES_COST_PER_USE";

	public const string RES_REM_WORK = "RES_REM_WORK";

	public const string RES_REG_WORK = "RES_REG_WORK";

	public const string RES_ACT_OVT_WORK = "RES_ACT_OVT_WORK";

	public const string RES_REM_OVT_WORK = "RES_REM_OVT_WORK";

	public const string RES_PEAK = "RES_PEAK";

	public const string RES_ACT_COST = "RES_ACT_COST";

	public const string RES_COST = "RES_COST";

	public const string RES_BASE_COST = "RES_BASE_COST";

	public const string RES_REM_COST = "RES_REM_COST";

	public const string RES_OVT_COST = "RES_OVT_COST";

	public const string RES_ACT_OVT_COST = "RES_ACT_OVT_COST";

	public const string RES_REM_OVT_COST = "RES_REM_OVT_COST";

	public const string RES_NAME = "RES_NAME";

	public const string RES_INITIALS = "RES_INITIALS";

	public const string RES_PHONETICS = "RES_PHONETICS";

	public const string RES_MATERIAL_LABEL = "RES_MATERIAL_LABEL";

	public const string RES_RTF_NOTES = "RES_RTF_NOTES";

	public const string RES_RTYPE = "RES_RTYPE";

	public const string RES_CHECKEDOUT = "RES_CHECKEDOUT";

	public const string RES_CHECKOUTBY = "RES_CHECKOUTBY";

	public const string RES_CHECKOUTDATE = "RES_CHECKOUTDATE";

	public const string RES_ENTERPRISE_TIMESTAMP = "RES_ENTERPRISE_TIMESTAMP";

	public const string RES_EUID = "RES_EUID";

	public const string RES_BOOKING_TYPE = "RES_BOOKING_TYPE";

	public const string RES_AD_GUID = "RES_AD_GUID";

	public const string RES_PREVENT_ADSYNC = "RES_PREVENT_ADSYNC";

	public const string RES_NOTES = "RES_NOTES";

	public const string RES_ACT_WORK_PROT = "RES_ACT_WORK_PROT";

	public const string RES_ACT_OVT_WORK_PROT = "RES_ACT_OVT_WORK_PROT";

	public const string RES_OPTIMIZATION_INDEX = "RES_OPTIMIZATION_INDEX";

	public const string RES_PARENT_RES_UID = "RES_PARENT_RES_UID";

	public const string RES_CREATED_DATE = "RES_CREATED_DATE";

	public const string RES_BINARY_DATA = "RES_BINARY_DATA";

	public const string RES_TD_MOD_DATE = "RES_TD_MOD_DATE";

	public const string RES_TD_MOD_COUNTER = "RES_TD_MOD_COUNTER";

	public const string RES_MOD_DATE = "RES_MOD_DATE";

	public const string RES_CONTOUR_DATA = "RES_CONTOUR_DATA";

	public const string RES_CODE = "RES_CODE";

	public const string RES_HIRE_DATE = "RES_HIRE_DATE";

	public const string RES_TERMINATION_DATE = "RES_TERMINATION_DATE";

	public const string RES_IS_TEAM = "RES_IS_TEAM";

	public const string RES_GROUP = "RES_GROUP";

	public const string RES_EXTERNAL_ID = "RES_EXTERNAL_ID";

	public const string RES_COST_CENTER = "RES_COST_CENTER";

	public const string RES_OPTINDX = "RES_OPTINDX";

	public const string RES_WINPROJ_UNIQUE_ID = "RES_WINPROJ_UNIQUE_ID";

	public const string RES_CURRENT_REV_RANK = "RES_CURRENT_REV_RANK";

	public const string RES_CURRENT_REV_COUNTER = "RES_CURRENT_REV_COUNTER";

	public const string RES_DEF_ASSN_OWNER = "RES_DEF_ASSN_OWNER";

	public const string RES_CAN_BE_DELEGATE = "RES_CAN_BE_DELEGATE";

	public const string RES_ACTING_AS_UID = "RES_ACTING_AS_UID";

	public const string RES_EXCHANGE_SYNC = "RES_EXCHANGE_SYNC";

	public const string RES_CAL_OOF_EXCHANGE_SYNC = "RES_CAL_OOF_EXCHANGE_SYNC";

	public const string RES_SECURITY_GUID = "RES_SECURITY_GUID";

	[Obsolete("This field has been removed from the database")]
	public const string WRES_EMAIL_MODE = "WRES_EMAIL_MODE";

	public const string RES_LAST_ACTIVITY = "RES_LAST_ACTIVITY";

	public const string RES_EXCHANGE_EWS_URL = "RES_EXCHANGE_EWS_URL";

	public const string RES_REQUIRES_ENGAGEMENTS = "RES_REQUIRES_ENGAGEMENTS";

	public const string RES_IS_ACTIVE = "RES_IS_ACTIVE";

	public const string RES_IS_WORK = "RES_IS_WORK";

	public const string ResourceIsGeneric = "ResourceIsGeneric";

	public const string RES_IS_COST = "RES_IS_COST";

	public const string RES_CAN_READ = "RES_CAN_READ";

	public const string RES_CAN_EDIT = "RES_CAN_EDIT";

	public const string RES_STATUS = "RES_STATUS";

	public const string RES_EXISTS = "RES_EXISTS";

	public const string RES_CAN_ASSIGN = "RES_CAN_ASSIGN";

	public const string RES_IS_SELECTED = "RES_IS_SELECTED";

	public const string ResourceIsBudget = "ResourceIsBudget";

	public const string RES_DEF_ASSN_OWNER_NAME = "RES_DEF_ASSN_OWNER_NAME";

	public const string RES_DEF_ASSN_OWNER_EMAIL = "RES_DEF_ASSN_OWNER_EMAIL";

	public const string RES_TIMESHEET_MGR_NAME = "RES_TIMESHEET_MGR_NAME";

	public const string RES_TIMESHEET_MGR_EMAIL = "RES_TIMESHEET_MGR_EMAIL";

	public const string RES_PLAN_EXISTS = "RES_PLAN_EXISTS";

	public const string CORE_RES_TYPE = "CORE_RES_TYPE";

	public const string RES_HAS_ASSN_IN_PROGRESS = "RES_HAS_ASSN_IN_PROGRESS";

	public const string RES_NAMES = "RES_NAMES";

	public const string WRES_EMAILS = "WRES_EMAILS";

	public const string RES_IS_ENTERPRISE_RESOURCE = "RES_IS_ENTERPRISE_RESOURCE";

	public const string RES_RATES_TABLE = "RES_RATES_TABLE";

	public const string RES_AVAILABILITY = "RES_AVAILABILITY";

	public const string RES_PCT_WORK_COMPLETE = "RES_PCT_WORK_COMPLETE";

	public const string RES_IS_NULL = "RES_IS_NULL";

	public const string RES_ASSN_START = "RES_ASSN_START";

	public const string RES_ASSN_FINISH = "RES_ASSN_FINISH";

	public const string RES_COST_IS_VALID = "RES_COST_IS_VALID";

	public const string RES_CV = "RES_CV";

	public const string RES_SV = "RES_SV";

	public const string RES_VAC = "RES_VAC";

	public const string RES_WORK_VAR = "RES_WORK_VAR";

	public const string RES_COST_VAR = "RES_COST_VAR";

	public const string RES_BUDGET_WORK = "RES_BUDGET_WORK";

	public const string RES_BUDGET_COST = "RES_BUDGET_COST";

	public const string ENT_RES_NAME = "ENT_RES_NAME";

	public const string ENT_RES_GROUP = "ENT_RES_GROUP";

	public const string ENT_RES_INITIALS = "ENT_RES_INITIALS";

	public const string ENT_RES_PHONETICS = "ENT_RES_PHONETICS";

	public const string SM_UID = "SM_UID";

	public const string SM_DEFAULT = "SM_DEFAULT";

	public const string SM_TITLE = "SM_TITLE";

	public const string SM_PARENT_UID = "SM_PARENT_UID";

	public const string SM_ORDER = "SM_ORDER";

	public const string SM_TYPE = "SM_TYPE";

	public const string SM_CUSTOM_TITLE = "SM_CUSTOM_TITLE";

	public const string SM_CUSTOM_URL = "SM_CUSTOM_URL";

	public const string SM_HIDDEN = "SM_HIDDEN";

	[Obsolete("The SM_PERMISSION field has been removed because the underlying table has been deleted.")]
	public const string SM_PERMISSION = "SM_PERMISSION";

	public const string DELEGATE_UID = "DELEGATE_UID";

	public const string DELEGATION_START = "DELEGATION_START";

	public const string DELEGATION_FINISH = "DELEGATION_FINISH";

	public const string RES_WSS_FLAGS = "RES_WSS_FLAGS";

	public const string SR_DEFAULT_SECTIONS = "SR_DEFAULT_SECTIONS";

	public const string LCID = "LCID";

	public const string SR_UID = "SR_UID";

	public const string SR_MGR_RES_UID = "SR_MGR_RES_UID";

	public const string SR_NAME = "SR_NAME";

	public const string SR_IS_ENABLED = "SR_IS_ENABLED";

	public const string SR_FORMAT = "SR_FORMAT";

	public const string SR_START_DATE = "SR_START_DATE";

	public const string SR_FREQ = "SR_FREQ";

	public const string SR_FREQPAR1 = "SR_FREQPAR1";

	public const string SR_FREQPAR2 = "SR_FREQPAR2";

	public const string SR_FREQPAR3 = "SR_FREQPAR3";

	public const string SR_FREQPAR4 = "SR_FREQPAR4";

	public const string SR_FREQPAR5 = "SR_FREQPAR5";

	public const string SR_FREQPAR6 = "SR_FREQPAR6";

	public const string SR_FREQPAR_DATE = "SR_FREQPAR_DATE";

	public const string SR_REQ_RECEIVER_RES_UID = "SR_REQ_RECEIVER_RES_UID";

	public const string SR_REQ_DUE_DATE = "SR_REQ_DUE_DATE";

	public const string SR_REQ_IS_NEW_REQUEST = "SR_REQ_IS_NEW_REQUEST";

	public const string SR_REQ_IS_ENABLED = "SR_REQ_IS_ENABLED";

	public const string SR_RESP_UID = "SR_RESP_UID";

	public const string SR_RESP_PERIOD_START_DATE = "SR_RESP_PERIOD_START_DATE";

	public const string SR_RESP_PERIOD_FINISH_DATE = "SR_RESP_PERIOD_FINISH_DATE";

	public const string SR_RESP_SUBMIT_STATUS = "SR_RESP_SUBMIT_STATUS";

	public const string SR_RESP_SUBMIT_DATE = "SR_RESP_SUBMIT_DATE";

	public const string SR_RESP_SENT_UID = "SR_RESP_SENT_UID";

	public const string SR_RESP_NUM_SECTIONS = "SR_RESP_NUM_SECTIONS";

	public const string SR_RESP_IS_MATCHING = "SR_RESP_IS_MATCHING";

	public const string SR_RESP_IS_NEW_RESPONSE = "SR_RESP_IS_NEW_RESPONSE";

	public const string SR_RESP_TEXT = "SR_RESP_TEXT";

	public const string SR_DISTR_RECIP_RES_UID = "SR_DISTR_RECIP_RES_UID";

	public const string SR_SECTION_UID = "SR_SECTION_UID";

	public const string SR_SECTION_TEXT = "SR_SECTION_TEXT";

	public const string SR_SECTION_INDEX = "SR_SECTION_INDEX";

	public const string SR_SECTION_NAME = "SR_SECTION_NAME";

	public const string SR_SECTION_DESC = "SR_SECTION_DESC";

	[PSObsolete]
	public const string SYNC_WSS_LIST_UID = "SYNC_WSS_LIST_UID";

	[PSObsolete]
	public const string SYNC_WSS_FIELD_NAME = "SYNC_WSS_FIELD_NAME";

	[PSObsolete]
	public const string SYNC_PROJECT_FIELD_NAME = "SYNC_PROJECT_FIELD_NAME";

	[PSObsolete]
	public const string SYNC_IS_PROJECT_CUSTOM_FIELD = "SYNC_IS_PROJECT_CUSTOM_FIELD";

	[PSObsolete]
	public const string SYNC_WSS_LIST_ITEM_ID = "SYNC_WSS_LIST_ITEM_ID";

	[PSObsolete]
	public const string SYNC_TASK_UID = "SYNC_TASK_UID";

	[PSObsolete]
	public const string SYNC_WSS_SERVER_URL = "SYNC_WSS_SERVER_URL";

	[PSObsolete]
	public const string SYNC_LAST_SYNC_DATE = "SYNC_LAST_SYNC_DATE";

	[PSObsolete]
	public const string SYNC_WSS_VALUE = "SYNC_WSS_VALUE";

	[PSObsolete]
	public const string SYNC_PROJECT_VALUE = "SYNC_PROJECT_VALUE";

	public const string TB_BASE_NUM = "TB_BASE_NUM";

	public const string TB_BASE_DUR = "TB_BASE_DUR";

	public const string TB_BASE_DUR_FMT = "TB_BASE_DUR_FMT";

	public const string TB_BASE_DUR_TXT = "TB_BASE_DUR_TXT";

	public const string TB_BASE_START = "TB_BASE_START";

	public const string TB_BASE_START_TXT = "TB_BASE_START_TXT";

	public const string TB_BASE_FINISH = "TB_BASE_FINISH";

	public const string TB_BASE_FINISH_TXT = "TB_BASE_FINISH_TXT";

	public const string TB_BASE_WORK = "TB_BASE_WORK";

	public const string TB_BASE_COST = "TB_BASE_COST";

	public const string TB_BASE_FIXED_COST = "TB_BASE_FIXED_COST";

	public const string TB_BASE_FIXED_COST_ACCRUAL = "TB_BASE_FIXED_COST_ACCRUAL";

	public const string TB_BASE_COMMITMENT_START = "TB_BASE_COMMITMENT_START";

	public const string TB_BASE_COMMITMENT_FINISH = "TB_BASE_COMMITMENT_FINISH";

	public const string TB_BASE_BUDGET_WORK = "TB_BASE_BUDGET_WORK";

	public const string TB_BASE_BUDGET_COST = "TB_BASE_BUDGET_COST";

	public const string TB_BASE_CONTOUR_DATA = "TB_BASE_CONTOUR_DATA";

	public const string TASK_ACWP = "TASK_ACWP";

	public const string TASK_BCWP = "TASK_BCWP";

	public const string TASK_BCWS = "TASK_BCWS";

	public const string TASK_DUR_VAR = "TASK_DUR_VAR";

	public const string TASK_FINISH_VAR = "TASK_FINISH_VAR";

	public const string TASK_OUTLINE_NUM = "TASK_OUTLINE_NUM";

	public const string TASK_START_VAR = "TASK_START_VAR";

	public const string TASK_IS_OVERALLOCATED = "TASK_IS_OVERALLOCATED";

	public const string TASK_OVT_WORK = "TASK_OVT_WORK";

	public const string TASK_VAC = "TASK_VAC";

	public const string TASK_REG_WORK = "TASK_REG_WORK";

	public const string TASK_TOTAL_SLACK = "TASK_TOTAL_SLACK";

	public const string TASK_UID = "TASK_UID";

	public const string TASK_ID = "TASK_ID";

	public const string TASK_PARENT_UID = "TASK_PARENT_UID";

	public const string TASK_HAS_LINKED_FIELDS = "TASK_HAS_LINKED_FIELDS";

	public const string TASK_HYPERLINK_HREF = "TASK_HYPERLINK_HREF";

	public const string TASK_IS_MILESTONE = "TASK_IS_MILESTONE";

	public const string TASK_IS_CRITICAL = "TASK_IS_CRITICAL";

	public const string TaskCritical = "TaskCritical";

	public const string TASK_IS_SUMMARY = "TASK_IS_SUMMARY";

	public const string TASK_IS_SUBPROJ = "TASK_IS_SUBPROJ";

	public const string TASK_IS_MARKED = "TASK_IS_MARKED";

	public const string TASK_IGNORES_RES_CAL = "TASK_IGNORES_RES_CAL";

	public const string TASK_IS_ROLLED_UP = "TASK_IS_ROLLED_UP";

	public const string TASK_IS_FROM_FINISH_SUBPROJ = "TASK_IS_FROM_FINISH_SUBPROJ";

	public const string TASK_BAR_IS_HIDDEN = "TASK_BAR_IS_HIDDEN";

	public const string TASK_IS_RECURRING = "TASK_IS_RECURRING";

	public const string TASK_IS_RECURRING_SUMMARY = "TASK_IS_RECURRING_SUMMARY";

	public const string TASK_IS_EXTERNAL = "TASK_IS_EXTERNAL";

	public const string TASK_IS_EFFORT_DRIVEN = "TASK_IS_EFFORT_DRIVEN";

	public const string TASK_IS_COLLAPSED = "TASK_IS_COLLAPSED";

	public const string TASK_IS_NULL = "TASK_IS_NULL";

	public const string TASK_DELETED_IN_PROJ = "TASK_DELETED_IN_PROJ";

	public const string TASK_HAS_NOTES = "TASK_HAS_NOTES";

	public const string TASK_NOTES = "TASK_NOTES";

	public const string TASK_IS_READONLY_SUBPROJ = "TASK_IS_READONLY_SUBPROJ";

	public const string TASK_LEVELING_CAN_SPLIT = "TASK_LEVELING_CAN_SPLIT";

	public const string TASK_LEVELING_ADJUSTS_ASSN = "TASK_LEVELING_ADJUSTS_ASSN";

	public const string TASK_DUR_IS_EST = "TASK_DUR_IS_EST";

	public const string TASK_EARLY_FINISH = "TASK_EARLY_FINISH";

	public const string TASK_LATE_START = "TASK_LATE_START";

	public const string TASK_STOP_DATE = "TASK_STOP_DATE";

	public const string TASK_RESUME_DATE = "TASK_RESUME_DATE";

	public const string TASK_COMPLETE_THROUGH = "TASK_COMPLETE_THROUGH";

	public const string TASK_FREE_SLACK = "TASK_FREE_SLACK";

	public const string TASK_OUTLINE_LEVEL = "TASK_OUTLINE_LEVEL";

	public const string TASK_SCHED_DUR = "TASK_SCHED_DUR";

	public const string TASK_SCHED_DUR_FMT = "TASK_SCHED_DUR_FMT";

	public const string TASK_ACT_DUR = "TASK_ACT_DUR";

	public const string TASK_REM_DUR = "TASK_REM_DUR";

	public const string TASK_CONSTRAINT_TYPE = "TASK_CONSTRAINT_TYPE";

	public const string TASK_LEVELING_DELAY = "TASK_LEVELING_DELAY";

	public const string TASK_LEVELING_DELAY_FMT = "TASK_LEVELING_DELAY_FMT";

	public const string TASK_SCHED_START = "TASK_SCHED_START";

	public const string TASK_SCHED_FINISH = "TASK_SCHED_FINISH";

	public const string TASK_ACT_START = "TASK_ACT_START";

	public const string TASK_ACT_FINISH = "TASK_ACT_FINISH";

	public const string TASK_CONSTRAINT_DATE = "TASK_CONSTRAINT_DATE";

	public const string TASK_PRIORITY = "TASK_PRIORITY";

	public const string TASK_PCT_COMP = "TASK_PCT_COMP";

	public const string TASK_PCT_WORK_COMP = "TASK_PCT_WORK_COMP";

	public const string TASK_TYPE = "TASK_TYPE";

	public const string TASK_FIXED_COST_ACCRUAL = "TASK_FIXED_COST_ACCRUAL";

	public const string TASK_PRELEVELED_START = "TASK_PRELEVELED_START";

	public const string TASK_PRELEVELED_FINISH = "TASK_PRELEVELED_FINISH";

	public const string TASK_EARLY_START = "TASK_EARLY_START";

	public const string TASK_LATE_FINISH = "TASK_LATE_FINISH";

	public const string TASK_CAL_UID = "TASK_CAL_UID";

	public const string TASK_DEADLINE = "TASK_DEADLINE";

	public const string TASK_WORK = "TASK_WORK";

	public const string TASK_ACT_WORK = "TASK_ACT_WORK";

	public const string TASK_REM_WORK = "TASK_REM_WORK";

	public const string TASK_COST = "TASK_COST";

	public const string TASK_FIXED_COST = "TASK_FIXED_COST";

	public const string TASK_ACT_COST = "TASK_ACT_COST";

	public const string TASK_REM_COST = "TASK_REM_COST";

	public const string TASK_ACT_OVT_WORK = "TASK_ACT_OVT_WORK";

	public const string TASK_REM_OVT_WORK = "TASK_REM_OVT_WORK";

	public const string TASK_OVT_COST = "TASK_OVT_COST";

	public const string TASK_ACT_OVT_COST = "TASK_ACT_OVT_COST";

	public const string TASK_REM_OVT_COST = "TASK_REM_OVT_COST";

	public const string TASK_WBS = "TASK_WBS";

	public const string TASK_RTF_NOTES = "TASK_RTF_NOTES";

	public const string TASK_PHY_PCT_COMP = "TASK_PHY_PCT_COMP";

	public const string TASK_EAC = "TASK_EAC";

	public const string TASK_EVMETHOD = "TASK_EVMETHOD";

	public const string TASK_CONTOUR_DATA = "TASK_CONTOUR_DATA";

	public const string TASK_TD_MOD_DATE = "TASK_TD_MOD_DATE";

	public const string TASK_TD_MOD_COUNTER = "TASK_TD_MOD_COUNTER";

	public const string TASK_START_OFFSET = "TASK_START_OFFSET";

	public const string TASK_BINARY_DATA = "TASK_BINARY_DATA";

	public const string TASK_EXT_PROJ_UID = "TASK_EXT_PROJ_UID";

	public const string TASK_EXT_TASK_UID = "TASK_EXT_TASK_UID";

	public const string TASK_IS_ROLLUP_ASSN = "TASK_IS_ROLLUP_ASSN";

	public const string TASK_LOCKDOWN_BY_MANAGER = "TASK_LOCKDOWN_BY_MANAGER";

	public const string TASK_COST_IS_VALID = "TASK_COST_IS_VALID";

	public const string TASK_PUBLISHED_UID = "TASK_PUBLISHED_UID";

	public const string TASK_OPTINDX = "TASK_OPTINDX";

	public const string TASK_SUMMARY_PROGRESS_DATE = "TASK_SUMMARY_PROGRESS_DATE";

	public const string TASK_WINPROJ_UNIQUE_ID = "TASK_WINPROJ_UNIQUE_ID";

	public const string TASK_WBS_RIGHTMOST_LEVEL = "TASK_WBS_RIGHTMOST_LEVEL";

	public const string TASK_FINISH_SLACK = "TASK_FINISH_SLACK";

	public const string TASK_START_SLACK = "TASK_START_SLACK";

	public const string TASK_BUDGET_COST = "TASK_BUDGET_COST";

	public const string TASK_BUDGET_WORK = "TASK_BUDGET_WORK";

	public const string TASK_IS_ACTIVE = "TASK_IS_ACTIVE";

	public const string TASK_IS_MANUAL = "TASK_IS_MANUAL";

	public const string TASK_START_DATE = "TASK_START_DATE";

	public const string TASK_FINISH_DATE = "TASK_FINISH_DATE";

	public const string TASK_DUR = "TASK_DUR";

	public const string TASK_START_TXT = "TASK_START_TXT";

	public const string TASK_FINISH_TXT = "TASK_FINISH_TXT";

	public const string TASK_DUR_TXT = "TASK_DUR_TXT";

	public const string TASK_DUR_VALUE = "TASK_DUR_VALUE";

	public const string TASK_START_VALUE = "TASK_START_VALUE";

	public const string TASK_FINISH_VALUE = "TASK_FINISH_VALUE";

	public const string TASK_DUR_FMT = "TASK_DUR_FMT";

	public const string TASK_IS_DISPSUMMARY = "TASK_IS_DISPSUMMARY";

	public const string DELETED_FLAG = "DELETED_FLAG";

	public const string WTASK_UPDATE_CONFLICT = "WTASK_UPDATE_CONFLICT";

	public const string TASK_POSITION_FIELD_MOD_REV_COUNTER = "TASK_POSITION_FIELD_MOD_REV_COUNTER";

	public const string TASK_CONTACT = "TASK_CONTACT";

	public const string TASK_CPI = "TASK_CPI";

	public const string TASK_CV = "TASK_CV";

	public const string TASK_HYPERLINK_FRIENDLY_NAME = "TASK_HYPERLINK_FRIENDLY_NAME";

	public const string TASK_HYPERLINK_ADDRESS = "TASK_HYPERLINK_ADDRESS";

	public const string TASK_HYPERLINK_SUB_ADDRESS = "TASK_HYPERLINK_SUB_ADDRESS";

	public const string TASK_SPI = "TASK_SPI";

	public const string TASK_SV = "TASK_SV";

	public const string TASK_TCPI = "TASK_TCPI";

	public const string TASK_WORK_VAR = "TASK_WORK_VAR";

	public const string TASK_COST_VAR = "TASK_COST_VAR";

	public const string TASK_COMMITMENT_TYPE = "TASK_COMMITMENT_TYPE";

	public const string TASK_COMMITMENT_GUID = "TASK_COMMITMENT_GUID";

	public const string TASK_COMMITMENT_START = "TASK_COMMITMENT_START";

	public const string TASK_COMMITMENT_FINISH = "TASK_COMMITMENT_FINISH";

	public const string TASK_HIERARCHY = "TASK_HIERARCHY";

	public const string AddPosition = "AddPosition";

	public const string AddAfterTaskUID = "AddAfterTaskUID";

	public const string Indent = "Indent";

	public const string StatusManager = "StatusManager";

	public const string TaskCVP = "TaskCVP";

	public const string TaskSVP = "TaskSVP";

	public const string TASK_CAL_NAME = "TASK_CAL_NAME";

	public const string TASK_IS_PROJECT_SUMMARY = "TASK_IS_PROJECT_SUMMARY";

	internal const string LandingUrl = "LandingUrl";

	internal const string LandingUrlType = "LandingUrlType";

	public const string TASK_SCHED_START_PREVIOUS = "TASK_SCHED_START_PREVIOUS";

	public const string TASK_SCHED_FINISH_PREVIOUS = "TASK_SCHED_FINISH_PREVIOUS";

	public const string TASK_PCT_COMP_PREVIOUS = "TASK_PCT_COMP_PREVIOUS";

	public const string TASK_DUR_PREVIOUS = "TASK_DUR_PREVIOUS";

	public const string TASK_COMPLETE_THROUGH_PREVIOUS = "TASK_COMPLETE_THROUGH_PREVIOUS";

	public const string TS_ACTION_UID = "TS_ACTION_UID";

	public const string TS_ACTION_ENUM = "TS_ACTION_ENUM";

	public const string TS_ACTION_DATE = "TS_ACTION_DATE";

	public const string TS_ACTION_COMMENT = "TS_ACTION_COMMENT";

	public const string TS_ACTION_CACHED_RES_NAME = "TS_ACTION_CACHED_RES_NAME";

	public const string TS_ACTION_LEVEL = "TS_ACTION_LEVEL";

	public const string TS_ACT_AUD_UID = "TS_ACT_AUD_UID";

	public const string TS_ACT_AUD_OPERATION_ENUM = "TS_ACT_AUD_OPERATION_ENUM";

	public const string TS_ACT_AUD_SEQUENCE = "TS_ACT_AUD_SEQUENCE";

	public const string TS_ACT_AUD_DELTA_VALUE = "TS_ACT_AUD_DELTA_VALUE";

	public const string TS_ACT_AUD_OVT_DELTA_VALUE = "TS_ACT_AUD_OVT_DELTA_VALUE";

	public const string TS_ACT_AUD_NONBILL_DELTA_VALUE = "TS_ACT_AUD_NONBILL_DELTA_VALUE";

	public const string TS_ACT_AUD_NONBILL_OVT_DELTA_VALUE = "TS_ACT_AUD_NONBILL_OVT_DELTA_VALUE";

	public const string TS_ACT_AUD_CACHED_RES_NAME = "TS_ACT_AUD_CACHED_RES_NAME";

	public const string TS_ACT_AUD_IS_PROCESSED = "TS_ACT_AUD_IS_PROCESSED";

	public const string TS_ACT_AUD_RES_ROLE = "TS_ACT_AUD_RES_ROLE";

	public const string TS_ACT_AUD_VALUE = "TS_ACT_AUD_VALUE";

	public const string TS_ACT_AUD_OPERATION = "TS_ACT_AUD_OPERATION";

	public const string TS_ACT_AUD_PLAN_DELTA_VALUE = "TS_ACT_AUD_PLAN_DELTA_VALUE";

	public const string TS_LINE_CLASS_MULTILINE = "TS_LINE_CLASS_MULTILINE";

	public const string TS_ACT_START_DATE = "TS_ACT_START_DATE";

	public const string TS_ACT_FINISH_DATE = "TS_ACT_FINISH_DATE";

	public const string TS_ACT_COMMENT = "TS_ACT_COMMENT";

	public const string TS_ACT_VALUE = "TS_ACT_VALUE";

	public const string TS_ACT_OVT_VALUE = "TS_ACT_OVT_VALUE";

	public const string TS_ACT_NON_BILLABLE_VALUE = "TS_ACT_NON_BILLABLE_VALUE";

	public const string TS_ACT_NON_BILLABLE_OVT_VALUE = "TS_ACT_NON_BILLABLE_OVT_VALUE";

	public const string TS_ACT_CREATED_DATE = "TS_ACT_CREATED_DATE";

	public const string TS_ACT_MOD_DATE = "TS_ACT_MOD_DATE";

	public const string TS_ACT_PLAN_VALUE = "TS_ACT_PLAN_VALUE";

	public const string TS_LINE_CLASS_IS_EDITABLE = "TS_LINE_CLASS_IS_EDITABLE";

	public const string TS_LINE_CLASS_NAME = "TS_LINE_CLASS_NAME";

	public const string TS_LINE_CLASS_DESC = "TS_LINE_CLASS_DESC";

	public const string TS_LINE_CLASS_LCID = "TS_LINE_CLASS_LCID";

	public const string TS_LINE_CLASS_IS_DISABLED = "TS_LINE_CLASS_IS_DISABLED";

	public const string TS_LINE_CLASS_ALWAYS_DISPLAY = "TS_LINE_CLASS_ALWAYS_DISPLAY";

	public const string TS_LINE_CLASS_TYPE = "TS_LINE_CLASS_TYPE";

	public const string TS_LINE_CLASS_NEED_APPROVAL = "TS_LINE_CLASS_NEED_APPROVAL";

	public const string TS_LINE_CLASS_ORGANIZATION = "TS_LINE_CLASS_ORGANIZATION";

	public const string TS_LINE_CLASS_CREATED_DATE = "TS_LINE_CLASS_CREATED_DATE";

	public const string TS_LINE_CLASS_MOD_DATE = "MOD_DATE";

	public const string TS_LINE_TASK_HIERARCHY = "TS_LINE_TASK_HIERARCHY";

	public const string TS_LINE_CLASS_DEPARTMENT_UID = "TS_LINE_CLASS_DEPARTMENT_UID";

	public const string TS_LINE_UID = "TS_LINE_UID";

	public const string TS_UID = "TS_UID";

	public const string TS_LINE_COMMENT = "TS_LINE_COMMENT";

	public const string TS_LINE_ACTUAL_SUM = "TS_LINE_ACTUAL_SUM";

	public const string TS_LINE_VALIDATION_TYPE = "TS_LINE_VALIDATION_TYPE";

	public const string TS_LINE_CACHED_ASSIGN_NAME = "TS_LINE_CACHED_ASSIGN_NAME";

	public const string TS_LINE_CACHED_PROJ_NAME = "TS_LINE_CACHED_PROJ_NAME";

	public const string TS_LINE_CLASS_UID = "TS_LINE_CLASS_UID";

	public const string TS_LINE_ACT_SUM_VALUE = "TS_LINE_ACT_SUM_VALUE";

	public const string TS_LINE_STATUS = "TS_LINE_STATUS";

	public const string TS_NAME = "TS_NAME";

	public const string TS_COMMENTS = "TS_COMMENTS";

	public const string TS_CREATOR_RES_UID = "TS_CREATOR_RES_UID";

	public const string TS_DESCRIPTION = "TS_DESCRIPTION";

	public const string TS_ENTRY_MODE_ENUM = "TS_ENTRY_MODE_ENUM";

	public const string TS_STATUS_ENUM = "TS_STATUS_ENUM";

	public const string TS_QUEUE_JOB_STATUS = "TS_QUEUE_JOB_STATUS";

	public const string TS_WEEK_STARTS_ON = "TS_WEEK_STARTS_ON";

	public const string TS_CREATED_DATE = "TS_CREATED_DATE";

	public const string TS_LAST_APPROVER_RES_UID = "TS_LAST_APPROVER_RES_UID";

	public const string TS_NEXT_APPROVER_RES_UID = "TS_NEXT_APPROVER_RES_UID";

	public const string TS_MOD_DATE = "TS_MOD_DATE";

	public const string TS_CACHED_RES_NAME = "TS_CACHED_RES_NAME";

	public const string TS_CACHED_CREATOR_RES_NAME = "TS_CACHED_CREATOR_RES_NAME";

	public const string TS_CACHED_LAST_APPROVER_RES_NAME = "TS_CACHED_LAST_APPROVER_RES_NAME";

	public const string TS_NEXT_APPROVER_RES_NAME = "TS_NEXT_APPROVER_RES_NAME";

	public const string TS_IS_PROCESSED = "TS_IS_PROCESSED";

	public const string TS_IS_CONTROLLED_BY_OWNER = "TS_IS_CONTROLLED_BY_OWNER";

	public const string TREADONLY = "TReadOnly";

	public const string TS_TOTAL_ACT_VALUE = "TS_TOTAL_ACT_VALUE";

	public const string TS_TOTAL_ACT_OVT_VALUE = "TS_TOTAL_ACT_OVT_VALUE";

	public const string TS_TOTAL_ACT_NON_BILLABLE_VALUE = "TS_TOTAL_ACT_NON_BILLABLE_VALUE";

	public const string TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE = "TS_TOTAL_ACT_NON_BILLABLE_OVT_VALUE";

	public const string TS_GRAND_TOTAL_ACT_VALUE = "TS_GRAND_TOTAL_ACT_VALUE";

	public const string RES_TIMESHEET_MGR_UID = "RES_TIMESHEET_MGR_UID";

	public const string YTD_SICK_VALUE = "YTD_SICK_VALUE";

	public const string YTD_VACATION_VALUE = "YTD_VACATION_VALUE";

	public const string TS_FAILED_JOB_UID = "TS_FAILED_JOB_UID";

	public const string TS_FAILED_RES_UID = "TS_FAILED_RES_UID";

	public const string TS_JOB_MESSAGE_TYPE = "TS_JOB_MESSAGE_TYPE";

	public const string TS_NEED_EXCEPTIONS = "TS_NEED_EXCEPTIONS";

	public const string VERS_UID = "VERS_UID";

	public const string VERS_VERSION = "VERS_VERSION";

	public const string WFISCAL_PERIOD_UID = "WFISCAL_PERIOD_UID";

	public const string WFISCAL_MONTH = "WFISCAL_MONTH";

	public const string WFISCAL_QUARTER = "WFISCAL_QUARTER";

	public const string WFISCAL_PERIOD_START_DATE = "WFISCAL_PERIOD_START_DATE";

	public const string WFISCAL_PERIOD_FINISH_DATE = "WFISCAL_PERIOD_FINISH_DATE";

	public const string WFISCAL_YEAR = "WFISCAL_YEAR";

	public const string WFISCAL_PERIOD_NAME = "WFISCAL_PERIOD_NAME";

	public const string WADMIN_UIDFAKE = "WADMIN_UIDFAKE";

	public const string WADMIN_WEEK_STARTS_ON = "WADMIN_WEEK_STARTS_ON";

	[Obsolete("This field has been removed from the database")]
	public const string WADMIN_NTFY_FROM_EMAIL = "WADMIN_NTFY_FROM_EMAIL";

	[Obsolete("This field has been removed from the database")]
	public const string WADMIN_NTFY_EMAIL_TRAILER = "WADMIN_NTFY_EMAIL_TRAILER";

	[Obsolete("This field has been removed from the database")]
	public const string WADMIN_ORG_EMAIL_ADDRESS = "WADMIN_ORG_EMAIL_ADDRESS";

	[Obsolete("This field has been removed from the database")]
	public const string WADMIN_EMAIL_CHARSET = "WADMIN_EMAIL_CHARSET";

	public const string WADMIN_DEFAULT_LANGUAGE = "WADMIN_DEFAULT_LANGUAGE";

	public const string WADMIN_DEFAULT_TRACKING_METHOD = "WADMIN_DEFAULT_TRACKING_METHOD";

	public const string WADMIN_DEFAULT_SITE_COLLECTION = "WADMIN_DEFAULT_SITE_COLLECTION";

	public const string WADMIN_IS_TRACKING_METHOD_LOCKED = "WADMIN_IS_TRACKING_METHOD_LOCKED";

	internal const string WADMIN_AUTO_CREATE_SUBWEBS = "WADMIN_AUTO_CREATE_SUBWEBS";

	internal const string WADMIN_AUTO_ADD_USER_TO_SUBWEB = "WADMIN_AUTO_ADD_USER_TO_SUBWEB";

	[Obsolete("This field has been removed from the database")]
	public const string WADMIN_NPE_LAST_RUN = "WADMIN_NPE_LAST_RUN";

	[Obsolete("This field has been removed from the database")]
	public const string WADMIN_NPE_NEXT_RUN = "WADMIN_NPE_NEXT_RUN";

	[Obsolete("This field has been removed from the database")]
	public const string WADMIN_NPE_SCHEDULED_TIME = "WADMIN_NPE_SCHEDULED_TIME";

	[Obsolete("This field has been removed from the database")]
	public const string WADMIN_SMTP_SERVER_NAME = "WADMIN_SMTP_SERVER_NAME";

	[Obsolete("This field has been removed from the database")]
	public const string WADMIN_SMTP_SERVER_PORT = "WADMIN_SMTP_SERVER_PORT";

	internal const string WADMIN_INTRANET_SERVER_URL = "WADMIN_INTRANET_SERVER_URL";

	internal const string WADMIN_EXTRANET_SERVER_URL = "WADMIN_EXTRANET_SERVER_URL";

	public const string WADMIN_PROTECT_ACTUALS = "WADMIN_PROTECT_ACTUALS";

	public const string WADMIN_STS_TEMPLATE_LCID = "WADMIN_STS_TEMPLATE_LCID";

	public const string WADMIN_STS_TEMPLATE_ID = "WADMIN_STS_TEMPLATE_ID";

	public const string WADMIN_STS_PRIMARY_OWNER_EMAIL = "WADMIN_STS_PRIMARY_OWNER_EMAIL";

	public const string WADMIN_PROPOSAL_LIST_UID = "WADMIN_PROPOSAL_LIST_UID";

	public const string WADMIN_IS_PROPOSAL_DLC_INSTALLED = "WADMIN_IS_PROPOSAL_DLC_INSTALLED";

	public const string WADMIN_WSS_PWA_ADMIN_ROLE_ID = "WADMIN_WSS_PWA_ADMIN_ROLE_ID";

	public const string WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID = "WADMIN_WSS_PWA_PROJECT_MANAGER_ROLE_ID";

	public const string WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID = "WADMIN_WSS_PWA_TEAM_MEMBER_ROLE_ID";

	public const string WADMIN_WSS_PWA_READER_ROLE_ID = "WADMIN_WSS_PWA_READER_ROLE_ID";

	public const string WADMIN_VERSION_MAJOR = "WADMIN_VERSION_MAJOR";

	public const string WADMIN_VERSION_MINOR = "WADMIN_VERSION_MINOR";

	public const string WADMIN_VERSION_BUILD = "WADMIN_VERSION_BUILD";

	public const string WADMIN_VERSION_REVISION = "WADMIN_VERSION_REVISION";

	public const string WADMIN_TS_IS_UNVERS_TASK_ALLOWED = "WADMIN_TS_IS_UNVERS_TASK_ALLOWED";

	public const string WADMIN_TS_IS_AUDIT_ENABLED = "WADMIN_TS_IS_AUDIT_ENABLED";

	public const string WADMIN_TS_IS_FUTURE_REP_ALLOWED = "WADMIN_TS_IS_FUTURE_REP_ALLOWED";

	public const string WADMIN_TS_FIXED_APPROVAL_ROUTING = "WADMIN_TS_FIXED_APPROVAL_ROUTING";

	public const string WADMIN_TS_MIN_HR_PER_TS = "WADMIN_TS_MIN_HR_PER_TS";

	public const string WADMIN_TS_MAX_HR_PER_TS = "WADMIN_TS_MAX_HR_PER_TS";

	public const string WADMIN_TS_MAX_HR_PER_DAY = "WADMIN_TS_MAX_HR_PER_DAY";

	public const string WADMIN_TS_HOURS_PER_DAY = "WADMIN_TS_HOURS_PER_DAY";

	public const string WADMIN_TS_HOURS_PER_WEEK = "WADMIN_TS_HOURS_PER_WEEK";

	public const string WADMIN_TS_CREATE_MODE_ENUM = "WADMIN_TS_CREATE_MODE_ENUM";

	public const string WADMIN_TS_DEF_DISPLAY_ENUM = "WADMIN_TS_DEF_DISPLAY_ENUM";

	public const string WADMIN_TS_DEF_ENTRY_MODE_ENUM = "WADMIN_TS_DEF_ENTRY_MODE_ENUM";

	public const string WADMIN_TS_OUTLOOK_DISPLAY_ENUM = "WADMIN_TS_OUTLOOK_DISPLAY_ENUM";

	public const string WADMIN_TS_REPORT_UNIT_ENUM = "WADMIN_TS_REPORT_UNIT_ENUM";

	public const string WADMIN_TS_PROJECT_MANAGER_COORDINATION = "WADMIN_TS_PROJECT_MANAGER_COORDINATION";

	public const string WADMIN_TS_PROJECT_MANAGER_APPROVAL = "WADMIN_TS_PROJECT_MANAGER_APPROVAL";

	internal const string WADMIN_TS_MAXIMUM_LINE_ITEMS = "WADMIN_TS_MAXIMUM_LINE_ITEMS";

	public const string WADMIN_TS_TIED_MODE = "WADMIN_TS_TIED_MODE";

	public const string WADMIN_WEEK_START_ON_ENUM = "WADMIN_WEEK_START_ON_ENUM";

	public const string WADMIN_STAT_LOOK_AHEAD = "WADMIN_STAT_LOOK_AHEAD";

	public const string WADMIN_STAT_ALLOW_FREEFORM_PERIODS = "WADMIN_STAT_ALLOW_FREEFORM_PERIODS";

	public const string WADMIN_STAT_LOOK_AHEAD_PERIODS = "WADMIN_STAT_LOOK_AHEAD_PERIODS";

	public const string WADMIN_STAT_PERIOD_TYPE = "WADMIN_STAT_PERIOD_TYPE";

	public const string WADMIN_STAT_ENABLE_DOWNLOAD = "WADMIN_STAT_ENABLE_DOWNLOAD";

	public const string WADMIN_STAT_TIMESHEET_TIED = "WADMIN_STAT_TIMESHEET_TIED";

	public const string WADMIN_STAT_IMPORT_LINE_CLASSES = "WADMIN_STAT_IMPORT_LINE_CLASSES";

	public const string WADMIN_RESPLAN_FTE = "WADMIN_RESPLAN_FTE";

	public const string WADMIN_RESOURCE_CAPACITY_MONTHS_BEHIND = "WADMIN_RESOURCE_CAPACITY_MONTHS_BEHIND";

	public const string WADMIN_RESOURCE_CAPACITY_MONTHS_AHEAD = "WADMIN_RESOURCE_CAPACITY_MONTHS_AHEAD";

	[Obsolete("This field has been removed from the database")]
	public const string WADMIN_RESOURCE_CAPACITY_RUN_TIME = "WADMIN_RESOURCE_CAPACITY_RUN_TIME";

	public const string WADMIN_RESOURCE_CAPACITY_JOB_UID = "WADMIN_RESOURCE_CAPACITY_JOB_UID";

	public const string WADMIN_RES_SCHEDULED_TIME = "WADMIN_RES_SCHEDULED_TIME";

	public const string WADMIN_LIST_SEPARATOR = "WADMIN_LIST_SEPARATOR";

	internal const string WADMIN_SERVER_CURRENCY = "WADMIN_SERVER_CURRENCY";

	internal const string WADMIN_SITEMAP_CACHE_VERSION = "WADMIN_SITEMAP_CACHE_VERSION";

	internal const string WADMIN_IS_PSPERMMODE_OFFPEAK_SYNC_ENABLED = "WADMIN_IS_PSPERMMODE_OFFPEAK_SYNC_ENABLED";

	public const string WADMIN_MIN_WINPROJ_BUILD_NUMBERS = "WADMIN_MIN_WINPROJ_BUILD_NUMBERS";

	public const string WADMIN_TS_ALLOW_PROJECT_LEVEL = "WADMIN_TS_ALLOW_PROJECT_LEVEL";

	public const string WADMIN_SECURITY_MODE = "WADMIN_SECURITY_MODE";

	public const string WADMIN_USER_SYNC_SETTING = "WADMIN_USER_SYNC_SETTING";

	public const string WADMIN_FULL_SYNC_THRESHOLD = "WADMIN_FULL_SYNC_THRESHOLD";

	public const string WADMIN_OFF_PEAK_SYNC_THRESHOLD = "WADMIN_OFF_PEAK_SYNC_THRESHOLD";

	public const string WADMIN_DISABLED_SYNC_THRESHOLD = "WADMIN_DISABLED_SYNC_THRESHOLD";

	public const string WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID = "WADMIN_PSMODE_OFF_PEAK_SYNC_JOB_UID";

	public const string WADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UID = "WADMIN_EXCHANGE_CALENDAR_OOF_SYNC_JOB_UID";

	public const string WADMIN_SPPERMMODE_LAST_SYNC = "WADMIN_SPPERMMODE_LAST_SYNC";

	internal const string WADMIN_WSS_RESTRICT_WORKSPACE_CREATION = "WADMIN_WSS_RESTRICT_WORKSPACE_CREATION";

	internal const string WADMIN_PERMISSION_MODE = "WADMIN_PERMISSION_MODE";

	internal const string WADMIN_AD_SYNC_REPLACE_CHAR = "WADMIN_AD_SYNC_REPLACE_CHAR";

	[Obsolete("This field has been removed from the database")]
	internal const string WADMIN_REMINDER_TIMER_JOB_UID = "WADMIN_REMINDER_TIMER_JOB_UID";

	internal const string WADMIN_MAX_SQL_BATCH_SIZE = "WADMIN_MAX_SQL_BATCH_SIZE";

	internal const string WADMIN_MAX_SSP_BATCH_SIZE = "WADMIN_MAX_SSP_BATCH_SIZE";

	internal const string WADMIN_CORE_SQL_TIMEOUT = "WADMIN_CORE_SQL_TIMEOUT";

	internal const string WADMIN_DATABASE_CACHE_ENABLED = "WADMIN_DATABASE_CACHE_ENABLED";

	internal const string WADMIN_CURRENT_STS_SERVER_UID = "WADMIN_CURRENT_STS_SERVER_UID";

	internal const string WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED = "WADMIN_EXCHANGE_OOF_INTEGRATION_ENABLED";

	internal const string WADMIN_WORKFLOW_PROXY_ACCT = "WADMIN_WORKFLOW_PROXY_ACCT";

	internal const string WADMIN_WORKFLOW_PROXY_UID = "WADMIN_WORKFLOW_PROXY_UID";

	internal const string WADMIN_WORKFLOW_PROXY_WINDOWS = "WADMIN_WORKFLOW_PROXY_WINDOWS";

	internal const string WADMIN_WORKFLOW_PROXY_MOD_DATE = "WADMIN_WORKFLOW_PROXY_MOD_DATE";

	internal const string WADMIN_WORKFLOW_PROXY_MOD_BY = "WADMIN_WORKFLOW_PROXY_MOD_BY";

	internal const string WADMIN_AUTHENTICATION_TYPE = "WADMIN_AUTHENTICATION_TYPE";

	internal const string WADMIN_NEW_ACCOUNT_PRIVILEGE = "WADMIN_NEW_ACCOUNT_PRIVILEGE";

	internal const string WADMIN_IS_DELEGATION_ALLOWED = "WADMIN_IS_DELEGATION_ALLOWED";

	internal const string WADMIN_AUTH_REQUIRED_FOR_PUBLISH = "WADMIN_AUTH_REQUIRED_FOR_PUBLISH";

	internal const string WADMIN_MIN_PASSWORD_LENGTH = "WADMIN_MIN_PASSWORD_LENGTH";

	internal const string WADMIN_CAN_PUBLISH_CONSOLIDATED_PROJECTS = "WADMIN_CAN_PUBLISH_CONSOLIDATED_PROJECTS";

	internal const string WADMIN_TRANS_HISTORY_DAYS = "WADMIN_TRANS_HISTORY_DAYS";

	internal const string WADMIN_TIMESHEET_SPAN = "WADMIN_TIMESHEET_SPAN";

	internal const string WADMIN_WEEKLY_TIMESHEET_NUM_WEEKS = "WADMIN_WEEKLY_TIMESHEET_NUM_WEEKS";

	internal const string WADMIN_MONTHLY_REPORTS_PER_MONTH = "WADMIN_MONTHLY_REPORTS_PER_MONTH";

	internal const string WADMIN_MONTHLY_1PRD_1ST_START = "WADMIN_MONTHLY_1PRD_1ST_START";

	internal const string WADMIN_MONTHLY_2PRDS_1ST_START = "WADMIN_MONTHLY_2PRDS_1ST_START";

	internal const string WADMIN_MONTHLY_2PRDS_1ST_END = "WADMIN_MONTHLY_2PRDS_1ST_END";

	internal const string WADMIN_MONTHLY_3PRDS_1ST_START = "WADMIN_MONTHLY_3PRDS_1ST_START";

	internal const string WADMIN_MONTHLY_3PRDS_1ST_END = "WADMIN_MONTHLY_3PRDS_1ST_END";

	internal const string WADMIN_MONTHLY_3PRDS_2ND_END = "WADMIN_MONTHLY_3PRDS_2ND_END";

	internal const string WADMIN_MAX_HOUR_PER_DAY = "WADMIN_MAX_HOUR_PER_DAY";

	internal const string WADMIN_LOOKAHEAD = "WADMIN_LOOKAHEAD";

	internal const string WADMIN_TIMEPERIOD_GRANULARITY = "WADMIN_TIMEPERIOD_GRANULARITY";

	internal const string WADMIN_LICENSES = "WADMIN_LICENSES";

	internal const string WADMIN_ENABLE_ENTERPRISE = "WADMIN_ENABLE_ENTERPRISE";

	internal const string WADMIN_DISPLAY_MASTER_IN_ENTERPRISE = "WADMIN_DISPLAY_MASTER_IN_ENTERPRISE";

	internal const string WADMIN_ALLOW_LOCAL_BASE_CALS_IN_ENTERPRISE = "WADMIN_ALLOW_LOCAL_BASE_CALS_IN_ENTERPRISE";

	internal const string WADMIN_ENFORCE_CURRENCY = "WADMIN_ENFORCE_CURRENCY";

	internal const string WADMIN_LAST_STS_ADMIN_SYNCH_TIME = "WADMIN_LAST_STS_ADMIN_SYNCH_TIME";

	internal const string WADMIN_ONLY_PRO_PUBLISH = "WADMIN_ONLY_PRO_PUBLISH";

	internal const string WADMIN_BUILD_TEAM_BY_RBS = "WADMIN_BUILD_TEAM_BY_RBS";

	internal const string WADMIN_IS_HOSTED_ORG = "WADMIN_IS_HOSTED_ORG";

	internal const string WADMIN_USE_BASELINE_SUMMARY_DATA = "WADMIN_USE_BASELINE_SUMMARY_DATA";

	internal const string WADMIN_PROJECT_BUILD = "WADMIN_PROJECT_BUILD";

	internal const string WADMIN_TS_MODE_ENUM = "WADMIN_TS_MODE_ENUM";

	internal const string WADMIN_STAT_MAX_HR_PER_DAY = "WADMIN_STAT_MAX_HR_PER_DAY";

	internal const string WADMIN_STAT_MAX_HR_PER_TASK = "WADMIN_STAT_MAX_HR_PER_TASK";

	internal const string WADMIN_STAT_REP_SCHED_ENUM = "WADMIN_STAT_REP_SCHED_ENUM";

	internal const string WADMIN_STAT_SPAN_MODE_ENUM = "WADMIN_STAT_SPAN_MODE_ENUM";

	internal const string WADMIN_STAT_NUM_WK_SPANNED = "WADMIN_STAT_NUM_WK_SPANNED";

	internal const string WADMIN_STAT_NUM_UPDATES_PER_MONTH = "WADMIN_STAT_NUM_UPDATES_PER_MONTH";

	internal const string WADMIN_STAT_1PRD_1ST_START = "WADMIN_STAT_1PRD_1ST_START";

	internal const string WADMIN_STAT_2PRD_1ST_START = "WADMIN_STAT_2PRD_1ST_START";

	internal const string WADMIN_STAT_2PRD_1ST_END = "WADMIN_STAT_2PRD_1ST_END";

	internal const string WADMIN_STAT_3PRD_1ST_START = "WADMIN_STAT_3PRD_1ST_START";

	internal const string WADMIN_STAT_3PRD_1ST_END = "WADMIN_STAT_3PRD_1ST_END";

	internal const string WADMIN_STAT_3PRD_2ND_END = "WADMIN_STAT_3PRD_2ND_END";

	internal const string WADMIN_USE_PROJECT_STATE = "WADMIN_USE_PROJECT_STATE";

	internal const string WADMIN_SHOW_WSS_NAV_LINKS = "WADMIN_SHOW_WSS_NAV_LINKS";

	internal const string WADMIN_ALWAYS_EXPAND_NAV_LINKS = "WADMIN_ALWAYS_EXPAND_NAV_LINKS";

	internal const string WADMIN_EXCHANGE_INTEGRATION_ENABLED = "WADMIN_EXCHANGE_INTEGRATION_ENABLED";

	internal const string WADMIN_EXCHANGE_URL_REFRESH_JOB_UID = "WADMIN_EXCHANGE_URL_REFRESH_JOB_UID";

	internal const string WADMIN_EXCHANGE_SUBSCRIPTION_REFRESH_JOB_UID = "WADMIN_EXCHANGE_SUBSCRIPTION_REFRESH_JOB_UID";

	internal const string WADMIN_PUBLISH_MANUAL_TASKS = "WADMIN_PUBLISH_MANUAL_TASKS";

	internal const string WADMIN_SERVER_DEFAULT_TASK_MODE = "WADMIN_SERVER_DEFAULT_TASK_MODE";

	internal const string WADMIN_LOCK_PRO_DEFAULT_TASK_MODE = "WADMIN_LOCK_PRO_DEFAULT_TASK_MODE";

	internal const string TIMESHEET_CURRENT_VIEWSET_UID = "TIMESHEET_CURRENT_VIEWSET_UID";

	internal const string WADMIN_PROJECT_READ_LOCK_TIMEOUT_MILLIS = "WADMIN_PROJECT_READ_LOCK_TIMEOUT_MILLIS";

	internal const string WADMIN_PROJECT_WRITE_LOCK_TIMEOUT_MILLIS = "WADMIN_PROJECT_WRITE_LOCK_TIMEOUT_MILLIS";

	internal const string WADMIN_SQL_BATCHING_ENABLED = "WADMIN_SQL_BATCHING_ENABLED";

	internal const string WADMIN_SQL_BATCHING_BUFFER_SIZE = "WADMIN_SQL_BATCHING_BUFFER_SIZE";

	internal const string WADMIN_SETTINGS_VERSION = "WADMIN_SETTINGS_VERSION";

	internal const string WADMIN_ACTIVE_CACHE_DIR = "WADMIN_ACTIVE_CACHE_DIR";

	internal const string WADMIN_ACTIVE_CACHE_MAX_SIZE_MB = "WADMIN_ACTIVE_CACHE_MAX_SIZE_MB";

	internal const string WADMIN_IS_UPDATING = "WADMIN_IS_UPDATING";

	internal const string WADMIN_PROVISIONING_RESULT = "WADMIN_PROVISIONING_RESULT";

	internal const string WADMIN_LOGICAL_READONLY = "WADMIN_LOGICAL_READONLY";

	internal const string WADMIN_OVER_QUOTA = "WADMIN_OVER_QUOTA";

	internal const string WADMIN_IS_DELETED = "WADMIN_IS_DELETED";

	internal const string WADMIN_SYNC_TASKS_TO_TASKLIST = "WADMIN_SYNC_TASKS_TO_TASKLIST";

	internal const string WADMIN_USE_ENGAGEMENTS = "WADMIN_USE_ENGAGEMENTS";

	internal const string WADMIN_IS_NOTIFICATION_ENABLED = "WADMIN_IS_NOTIFICATION_ENABLED";

	internal const string WADMIN_TEAMTASK_MULTIASSIGN = "WADMIN_TEAMTASK_MULTIASSIGN";

	internal const string WADMIN_AUTOPUBLISH = "WADMIN_AUTOPUBLISH";

	internal const string WADMIN_REPORTING_TP_SYNCMODE = "WADMIN_REPORTING_TP_SYNCMODE";

	internal const string WADMIN_IS_LICENSE_SUSPENDED = "WADMIN_IS_LICENSE_SUSPENDED";

	public const string WADMIN_AD_UID = "WADMIN_AD_UID";

	public const string WADMIN_AD_GRP_ENABLE_UPDATE = "WADMIN_AD_GRP_ENABLE_UPDATE";

	public const string WADMIN_AD_GRP_LOG_STATUS = "WADMIN_AD_GRP_LOG_STATUS";

	public const string WADMIN_AD_GRP_LAST_UPDATE_TIME = "WADMIN_AD_GRP_LAST_UPDATE_TIME";

	public const string WADMIN_AD_GRP_TIMER_JOB_UID = "WADMIN_AD_GRP_TIMER_JOB_UID";

	public const string WADMIN_AD_GRP_REACTIVATE_INACTIVE = "WADMIN_AD_GRP_REACTIVATE_INACTIVE";

	public const string WADMIN_AD_ERESPOOL_ENABLE_UPDATE = "WADMIN_AD_ERESPOOL_ENABLE_UPDATE";

	public const string WADMIN_AD_ERESPOOL_GRP_GUIDS = "WADMIN_AD_ERESPOOL_GRP_GUIDS";

	public const string WADMIN_AD_ERESPOOL_LOG_STATUS = "WADMIN_AD_ERESPOOL_LOG_STATUS";

	public const string WADMIN_AD_ERESPOOL_LAST_UPDATE_TIME = "WADMIN_AD_ERESPOOL_LAST_UPDATE_TIME";

	public const string WADMIN_AD_ERESPOOL_TIMER_JOB_UID = "WADMIN_AD_ERESPOOL_TIMER_JOB_UID";

	public const string WADMIN_AD_ERESPOOL_REACTIVATE_INACTIVE = "WADMIN_AD_ERESPOOL_REACTIVATE_INACTIVE";

	internal const string WADMIN_AD_TENANT_DISTINGUISHED_NAME = "WADMIN_AD_TENANT_DISTINGUISHED_NAME";

	public const string WADMIN_AS_DATABASE_UID = "WADMIN_AS_DATABASE_UID";

	public const string WADMIN_CUBE_UID = "WADMIN_AS_DATABASE_UID";

	public const string WADMIN_CUBE_OLAP_SERVER = "WADMIN_CUBE_OLAP_SERVER";

	public const string WADMIN_CUBE_NAME = "WADMIN_CUBE_NAME";

	public const string WADMIN_CUBE_DESCRIPTION = "WADMIN_CUBE_DESCRIPTION";

	public const string WADMIN_CUBE_DATE_RANGE = "WADMIN_CUBE_DATE_RANGE";

	public const string WADMIN_CUBE_DATE_RANGE_NEXT_NUM = "WADMIN_CUBE_DATE_RANGE_NEXT_NUM";

	public const string WADMIN_CUBE_DATE_RANGE_NEXT_UNIT = "WADMIN_CUBE_DATE_RANGE_NEXT_UNIT";

	public const string WADMIN_CUBE_DATE_RANGE_PAST_NUM = "WADMIN_CUBE_DATE_RANGE_PAST_NUM";

	public const string WADMIN_CUBE_DATE_RANGE_PAST_UNIT = "WADMIN_CUBE_DATE_RANGE_PAST_UNIT";

	public const string WADMIN_CUBE_DATE_RANGE_FROM = "WADMIN_CUBE_DATE_RANGE_FROM";

	public const string WADMIN_CUBE_DATE_RANGE_TO = "WADMIN_CUBE_DATE_RANGE_TO";

	public const string WADMIN_UPDATE_RECUR = "WADMIN_UPDATE_RECUR";

	public const string WADMIN_UPDATE_FREQ_EVERY = "WADMIN_UPDATE_FREQ_EVERY";

	public const string WADMIN_UPDATE_FREQ_UNIT = "WADMIN_UPDATE_FREQ_UNIT";

	public const string WADMIN_UPDATE_FREQ_START_DATE = "WADMIN_UPDATE_FREQ_START_DATE";

	public const string WADMIN_UPDATE_FREQ_START_TIME = "WADMIN_UPDATE_FREQ_START_TIME";

	public const string WGANTT_SCHEME_UID = "WGANTT_SCHEME_UID";

	public const string WGANTT_SCHEME_TYPE = "WGANTT_SCHEME_TYPE";

	public const string WGANTT_SCHEME_NAME = "WGANTT_SCHEME_NAME";

	public const string WGANTT_SCHEME_ORDER = "WGANTT_SCHEME_ORDER";

	public const string WGANTT_SHOW = "WGANTT_SHOW";

	public const string WGANTT_BAR_TYPE = "WGANTT_BAR_TYPE";

	public const string WGANTT_BAR_PATTERN = "WGANTT_BAR_PATTERN";

	public const string WGANTT_BAR_COLOR = "WGANTT_BAR_COLOR";

	public const string WGANTT_START_SHAPE = "WGANTT_START_SHAPE";

	public const string WGANTT_START_COLOR = "WGANTT_START_COLOR";

	public const string WGANTT_END_SHAPE = "WGANTT_END_SHAPE";

	public const string WGANTT_END_COLOR = "WGANTT_END_COLOR";

	public const string WGANTT_STYLE_ID = "WGANTT_STYLE_ID";

	public const string WGANTT_STYLE_NAME = "WGANTT_STYLE_NAME";

	public const string WGROUP_SCHEME_UID = "WGROUP_SCHEME_UID";

	public const string WGROUP_SCHEME_NAME = "WGROUP_SCHEME_NAME";

	public const string WGROUP_SCHEME_ORDER = "WGROUP_SCHEME_ORDER";

	public const string WGROUP_ROW_COLOR = "WGROUP_ROW_COLOR";

	public const string WGROUP_ROW_PATTERN = "WGROUP_ROW_PATTERN";

	public const string WGROUP_TEXT_COLOR = "WGROUP_TEXT_COLOR";

	public const string WGROUP_FONT_STYLE = "WGROUP_FONT_STYLE";

	public const string WGROUP_STYLE_ID = "WGROUP_STYLE_ID";

	public const string WGROUP_STYLE_NAME = "WGROUP_STYLE_NAME";

	public const string WLANG_LCID = "WLANG_LCID";

	public const string CONV_VALUE = "CONV_VALUE";

	public const string WRULE_UID = "WRULE_UID";

	public const string RES_UID_MGR = "RES_UID_MGR";

	public const string WRULE_NAME = "WRULE_NAME";

	public const string WRULE_IS_ENABLED = "WRULE_IS_ENABLED";

	public const string WRULE_TYPE = "WRULE_TYPE";

	public const string WRULE_CONDITION_TYPE = "WRULE_CONDITION_TYPE";

	public const string WRULE_FIELD1_ID = "WRULE_FIELD1_ID";

	public const string WRULE_FIELD2_ID = "WRULE_FIELD2_ID";

	public const string WRULE_OPERATOR = "WRULE_OPERATOR";

	public const string WRULE_VALTYPE = "WRULE_VALTYPE";

	public const string WRULE_INT_VAL = "WRULE_INT_VAL";

	public const string WRULE_DATE_VAL = "WRULE_DATE_VAL";

	public const string WRULE_DECIMAL_VAL = "WRULE_DECIMAL_VAL";

	public const string WRULE_VARCHAR_VAL = "WRULE_VARCHAR_VAL";

	public const string WRULE_IS_EXCL_PROJID = "WRULE_IS_EXCL_PROJID";

	public const string WRULE_IS_EXCL_RES1ID = "WRULE_IS_EXCL_RES1ID";

	public const string WRULE_IS_EXCL_RES2ID = "WRULE_IS_EXCL_RES2ID";

	public const string WRULE_DESCRIPTION = "WRULE_DESCRIPTION";

	public const string WRULE_CREATED_DATE = "WRULE_CREATED_DATE";

	public const string WRULE_MOD_DATE = "WRULE_MOD_DATE";

	public const string ITEM_TYPE = "ITEM_TYPE";

	public const string ITEM_UID = "ITEM_UID";

	public const string WRULE_LIST_CREATED_DATE = "WRULE_LIST_CREATED_DATE";

	public const string WRULE_LIST_MOD_DATE = "WRULE_LIST_MOD_DATE";

	public const string WOBJ_TYPE = "WOBJ_TYPE";

	public const string WOBJ_PROJ_UID = "WOBJ_PROJ_UID";

	public const string WOBJ_TASK_UID = "WOBJ_TASK_UID";

	public const string WOBJ_DOC_REF_CNT = "WOBJ_DOC_REF_CNT";

	public const string WOBJ_ISSUE_REF_CNT = "WOBJ_ISSUE_REF_CNT";

	public const string WOBJ_OTHER_REF_CNT = "WOBJ_OTHER_REF_CNT";

	public const string WOBJ_RISK_REF_CNT = "WOBJ_RISK_REF_CNT";

	public const string WOBJ_DOC_REF_CNT_PORTFOLIO = "WOBJ_DOC_REF_CNT_PORTFOLIO";

	public const string WOBJ_ISSUE_REF_CNT_PORTFOLIO = "WOBJ_ISSUE_REF_CNT_PORTFOLIO";

	public const string WOBJ_RISK_REF_CNT_PORTFOLIO = "WOBJ_RISK_REF_CNT_PORTFOLIO";

	public const string WOBJ_OTHER_REF_CNT_PORTFOLIO = "WOBJ_OTHER_REF_CNT_PORTFOLIO";

	public const string WRES_GUID = "WRES_GUID";

	public const string WRES_USE_NT_LOGON = "WRES_USE_NT_LOGON";

	public const string WRES_ACCOUNT = "WRES_ACCOUNT";

	public const string WRES_CLAIMS_ACCOUNT = "WRES_CLAIMS_ACCOUNT";

	public const string RES_IS_WINDOWS_USER = "RES_IS_WINDOWS_USER";

	public const string WRES_EMAIL = "WRES_EMAIL";

	public const string WRES_EMAIL_LANGUAGE = "WRES_EMAIL_LANGUAGE";

	public const string WRES_EMAIL_LANGUAGE_ID = "WRES_EMAIL_LANGUAGE_ID";

	public const string WRES_LAST_UPDATE_TIME = "WRES_LAST_UPDATE_TIME";

	public const string WRES_LAST_CHECKED_TIME = "WRES_LAST_CHECKED_TIME";

	public const string WRES_IS_OFFLINE = "WRES_IS_OFFLINE";

	public const string WRES_LAST_CONNECT = "WRES_LAST_CONNECT";

	public const string WRES_IS_MANAGER = "WRES_IS_MANAGER";

	public const string WRES_IS_ADMIN = "WRES_IS_ADMIN";

	public const string WRES_IS_ENABLED = "WRES_IS_ENABLED";

	public const string WRES_PASSWORD = "WRES_PASSWORD";

	public const string WRES_DEL_TASKUPDATE_MSG = "WRES_DEL_TASKUPDATE_MSG";

	public const string WRES_DEL_DELEG_MSG = "WRES_DEL_DELEG_MSG";

	public const string WRES_DEL_NEWTASK_MSG = "WRES_DEL_NEWTASK_MSG";

	public const string WRES_DEL_REASSN_MSG = "WRES_DEL_REASSN_MSG";

	public const string WRES_INCL_TEAMLEAD_RESOURCES = "WRES_INCL_TEAMLEAD_RESOURCES";

	public const string WRES_INCL_TEAMASSIGN_RESOURCES = "WRES_INCL_TEAMASSIGN_RESOURCES";

	public const string WRES_CAN_LOGIN = "WRES_CAN_LOGIN";

	public const string WRES_COUNT_LICENSE = "WRES_COUNT_LICENSE";

	public const string RESERVED_DATA1 = "RESERVED_DATA1";

	public const string RESERVED_DATA2 = "RESERVED_DATA2";

	public const string RESERVED_DATA3 = "RESERVED_DATA3";

	public const string RESERVED_DATA4 = "RESERVED_DATA4";

	public const string WRES_AD_GUID = "WRES_AD_GUID";

	public const string WRES_RBS_UID = "WRES_RBS_UID";

	public const string WRES_WSS_VALIDATOR_GUID = "WRES_WSS_VALIDATOR_GUID";

	public const string WRES_CREATED_DATE = "WRES_CREATED_DATE";

	public const string WRES_MOD_DATE = "WRES_MOD_DATE";

	public const string RES_PARENT_RESOURCE = "RES_PARENT_RESOURCE";

	public const string WRES_LAST_CONNECT_DATE = "WRES_LAST_CONNECT_DATE";

	public const string RES_HYPERLINK_FRIENDLY_NAME = "RES_HYPERLINK_FRIENDLY_NAME";

	public const string RES_HYPERLINK_ADDRESS = "RES_HYPERLINK_ADDRESS";

	public const string RES_HYPERLINK_SUB_ADDRESS = "RES_HYPERLINK_SUB_ADDRESS";

	public const string RES_HYPERLINK_HREF = "RES_HYPERLINK_HREF";

	public const string WSEC_CAT_NAME = "WSEC_CAT_NAME";

	public const string WSEC_CAT_DESC = "WSEC_CAT_DESC";

	public const string WSEC_OBJ_UID = "WSEC_OBJ_UID";

	public const string WSEC_OBJ_RULE_TYPE = "WSEC_OBJ_RULE_TYPE";

	public const string WFAC_FIELD_ACCESS = "WFAC_FIELD_ACCESS";

	public const string WSEC_FEA_ACT_UID = "WSEC_FEA_ACT_UID";

	public const string WSEC_FEA_ACT_NAME_ID = "WSEC_FEA_ACT_NAME_ID";

	public const string WSEC_FEA_ACT_NAME = "WSEC_FEA_ACT_NAME";

	public const string WSEC_FEA_ACT_PARENT = "WSEC_FEA_ACT_PARENT";

	public const string WSEC_IS_ACTION = "WSEC_IS_ACTION";

	public const string WSEC_ON_OBJECT = "WSEC_ON_OBJECT";

	public const string WSEC_OBJ_TYPE_UID = "WSEC_OBJ_TYPE_UID";

	public const string WSEC_GRP_UID = "WSEC_GRP_UID";

	public const string WSEC_GRP_NAME = "WSEC_GRP_NAME";

	public const string WSEC_GRP_DESC = "WSEC_GRP_DESC";

	public const string WSEC_GRP_AD_GUID = "WSEC_GRP_AD_GUID";

	public const string WSEC_GRP_AD_GROUP = "WSEC_GRP_AD_GROUP";

	public const string WSEC_GRP_AD_LOG = "WSEC_GRP_AD_LOG";

	public const string WSEC_GRP_AD_LASTSYNC = "WSEC_GRP_AD_LASTSYNC";

	public const string WSEC_GRP_GUID = "WSEC_GRP_GUID";

	public const string WSEC_GRP_SPGROUPID = "WSEC_GRP_SPGROUPID";

	public const string WSEC_REL_UID = "WSEC_REL_UID";

	public const string WSEC_ALLOW = "WSEC_ALLOW";

	public const string WSEC_DENY = "WSEC_DENY";

	public const string WSEC_ACCESS = "WSEC_ACCESS";

	public const string WSEC_TMPL_UID = "WSEC_TMPL_UID";

	public const string WSEC_TMPL_NAME = "WSEC_TMPL_NAME";

	public const string WSEC_TMPL_DESC = "WSEC_TMPL_DESC";

	public const string PRINCIPAL_UID = "PRINCIPAL_UID";

	public const string WSEC_PRINCIPAL_UID = "WSEC_PRINCIPAL_UID";

	public const string WSEC_PRINCIPAL_NAME = "WSEC_PRINCIPAL_NAME";

	public const string WSEC_FEA_AREA_UID = "WSEC_FEA_AREA_UID";

	public const string WSEC_FEA_AREA_NAME = "WSEC_FEA_AREA_NAME";

	public const string WSEC_RIGHT_MASK = "WSEC_RIGHT_MASK";

	public const string WPRD_UID = "WPRD_UID";

	public const string WPRD_START_DATE = "WPRD_START_DATE";

	public const string WPRD_NAME = "WPRD_NAME";

	public const string WPRD_FINISH_DATE = "WPRD_FINISH_DATE";

	public const string WPRD_STATE_ENUM = "WPRD_STATE_ENUM";

	public const string WPRD_CREATED_DATE = "WPRD_CREATED_DATE";

	public const string WPRD_MOD_DATE = "WPRD_MOD_DATE";

	public const string PROP_STRING = "PROP_STRING";

	public const string PROP_DATA = "PROP_DATA";

	public const string PERSISTENCEKEY = "PERSISTENCEKEY";

	public const string WFIELD_UID = "WFIELD_UID";

	public const string WFIELD_NAME_OLEDB = "WFIELD_NAME_OLEDB";

	public const string WFIELD_NAME_SQL = "WFIELD_NAME_SQL";

	public const string WFIELD_NAME_CONV_VALUE = "WFIELD_NAME_CONV_VALUE";

	public const string WFIELD_TEXTCONV_TYPE = "WFIELD_TEXTCONV_TYPE";

	public const string WFIELD_GROUP = "WFIELD_GROUP";

	public const string WFIELD_IS_CUSTOM_FIELD = "WFIELD_IS_CUSTOM_FIELD";

	public const string WFIELD_LOOKUP_TABLE_UID = "WFIELD_LOOKUP_TABLE_UID";

	public const string WFIELD_IS_MULTI_VALUE = "WFIELD_IS_MULTI_VALUE";

	public const string WFIELD_IS_MULTILINE_TEXT = "WFIELD_IS_MULTILINE_TEXT";

	internal const string WFIELD_IN_PROJECT_VIEW = "WFIELD_IN_PROJECT_VIEW";

	internal const string WFIELD_IN_PORTFOLIO_VIEW = "WFIELD_IN_PORTFOLIO_VIEW";

	internal const string WFIELD_IN_WEBCLIENT_VIEW = "WFIELD_IN_WEBCLIENT_VIEW";

	internal const string WFIELD_IN_RESPLAN_VIEW = "WFIELD_IN_RESPLAN_VIEW";

	internal const string WFIELD_IS_GANTT_DEFAULT = "WFIELD_IS_GANTT_DEFAULT";

	internal const string WFIELD_IS_ENTRES_FIELD = "WFIELD_IS_ENTRES_FIELD";

	public const string WVIEW_NAME = "WVIEW_NAME";

	public const string WVIEW_DESCRIPTION = "WVIEW_DESCRIPTION";

	public const string WVIEW_TYPE = "WVIEW_TYPE";

	public const string WVIEW_DISPLAY_TYPE = "WVIEW_DISPLAY_TYPE";

	public const string WVIEW_FILTER = "WVIEW_FILTER";

	public const string WVIEW_REPORT_KIND = "WVIEW_REPORT_KIND";

	public const string WVIEW_PATH = "WVIEW_PATH";

	public const string WVIEW_TIMESTAMP = "WVIEW_TIMESTAMP";

	public const string WVIEW_OUTLINE_LEVEL = "WVIEW_OUTLINE_LEVEL";

	public const string WVIEW_SPLITTER_POS = "WVIEW_SPLITTER_POS";

	public const string WVIEW_DEFAULT_LAYOUT = "WVIEW_DEFAULT_LAYOUT";

	public const string WVIEW_UID = "WVIEW_UID";

	public const string WVIEW_FIELD_WIDTH = "WVIEW_FIELD_WIDTH";

	public const string WVIEW_FIELD_AUTOSIZE = "WVIEW_FIELD_AUTOSIZE";

	public const string WVIEW_FIELD_CUSTOM_LABEL = "WVIEW_FIELD_CUSTOM_LABEL";

	public const string WVIEW_FIELD_IS_READ_ONLY = "WVIEW_FIELD_IS_READ_ONLY";

	public const string WVIEW_FIELD_IS_HIDDEN = "WVIEW_FIELD_IS_HIDDEN";

	public const string WTABLE_UID = "WTABLE_UID";

	public const string PERMISSION_ID = "PERMISSION_ID";

	public const string WSEC_CAT_UID = "WSEC_CAT_UID";

	public const string PROPERTY_ID = "PROPERTY_ID";

	public const string WCSTATUS_CUBE_UID = "WCSTATUS_CUBE_UID";

	public const string WCSTATUS_MSG_GROUP = "WCSTATUS_MSG_GROUP";

	public const string WCSTATUS_START_TIME = "WCSTATUS_START_TIME";

	public const string WCSTATUS_END_TIME = "WCSTATUS_END_TIME";

	public const string WCSTATUS_MSG_TYPE = "WCSTATUS_MSG_TYPE";

	public const string WCSTATUS_MSG_TEXT = "WCSTATUS_MSG_TEXT";

	public const string OlapBuildStatus = "OlapBuildStatus";

	public const string PROP_UID = "PROP_UID";

	public const string ENT_TYPE_UID = "ENT_TYPE_UID";

	public const string ENT_NAME = "ENT_NAME";

	public const string PROP_NAME = "PROP_NAME";

	public const string InCube = "InCube";

	public const string PROP_TYPE = "PROP_TYPE";

	public const string IsIntrinsic = "IsIntrinsic";

	public const string IsLookUp = "IsLookUp";

	public const string EntityType = "EntityType";

	public const string OlapRole = "OlapRole";

	public const string DEPARTMENT_UID = "DEPARTMENT_UID";

	public const string DEPARTMENT_NAME = "DEPARTMENT_NAME";

	public const string DEPARTMENT_PARENT_UID = "DEPARTMENT_PARENT_UID";

	public const string WADMIN_ARCHIVE_RETENTION = "WADMIN_ARCHIVE_RETENTION";

	public const string WADMIN_PROJECTS_TIMER = "WADMIN_PROJECTS_TIMER";

	public const string WADMIN_ENTERPRISE_RESOURCE_POOL_TIMER = "WADMIN_ENTERPRISE_RESOURCE_POOL_TIMER";

	public const string WADMIN_ENTERPRISE_CUSTOM_FIELDS_TIMER = "WADMIN_ENTERPRISE_CUSTOM_FIELDS_TIMER";

	public const string WADMIN_ENTERPRISE_GLOBAL_TIMER = "WADMIN_ENTERPRISE_GLOBAL_TIMER";

	public const string WADMIN_SYSTEM_SETTINGS_TIMER = "WADMIN_SYSTEM_SETTINGS_TIMER";

	public const string WADMIN_CATEGORY_GROUP_TIMER = "WADMIN_CATEGORY_GROUP_TIMER";

	public const string WADMIN_VIEW_DEFINITIONS_TIMER = "WADMIN_VIEW_DEFINITIONS_TIMER";

	public const string DRIVER_UID = "DRIVER_UID";

	public const string DRIVER_NAME = "DRIVER_NAME";

	public const string DRIVER_DESCRIPTION = "DRIVER_DESCRIPTION";

	public const string DRIVER_IS_ACTIVE = "DRIVER_IS_ACTIVE";

	public const string DESCRIPTION = "DESCRIPTION";

	public const string PRIORITIZATION_UID = "PRIORITIZATION_UID";

	public const string PRIORITIZATION_NAME = "PRIORITIZATION_NAME";

	public const string PRIORITIZATION_DESCRIPTION = "PRIORITIZATION_DESCRIPTION";

	public const string PRIORITIZATION_IS_MANUAL = "PRIORITIZATION_IS_MANUAL";

	public const string PRIORITIZATION_IS_COMPLETE = "PRIORITIZATION_IS_COMPLETE";

	public const string PRIORITY = "PRIORITY";

	public const string DRIVER1_UID = "DRIVER1_UID";

	public const string DRIVER2_UID = "DRIVER2_UID";

	public const string ANALYSIS_UID = "ANALYSIS_UID";

	public const string ANALYSIS_NAME = "ANALYSIS_NAME";

	public const string ANALYSIS_DESCRIPTION = "ANALYSIS_DESCRIPTION";

	public const string ANALYSIS_TYPE = "ANALYSIS_TYPE";

	public const string PRIORITIZATION_TYPE = "PRIORITIZATION_TYPE";

	public const string SOLUTION_UID = "SOLUTION_UID";

	public const string SOLUTION_NAME = "SOLUTION_NAME";

	public const string SOLUTION_DESCRIPTION = "SOLUTION_DESCRIPTION";

	public const string OPT_USE_DEPENDENCIES = "OPT_USE_DEPENDENCIES";

	public const string ABSOLUTE_PRIORITY = "ABSOLUTE_PRIORITY";

	public const string WEIGHT = "WEIGHT";

	public const string MIN_VALUE = "MIN_VALUE";

	public const string MAX_VALUE = "MAX_VALUE";

	public const string MD_PROP_POS = "MD_PROP_POS";

	public const string STATUS = "STATUS";

	public const string FORCE_STATUS = "FORCE_STATUS";

	public const string DEPENDENCY_UID = "DEPENDENCY_UID";

	public const string DEPENDENCY_NAME = "DEPENDENCY_NAME";

	public const string DEPENDENCY_TYPE = "DEPENDENCY_TYPE";

	public const string DEPENDENCY_DESCRIPTION = "DEPENDENCY_DESCRIPTION";

	public const string LAST_UPDATED_BY_RES_UID = "LAST_UPDATED_BY_RES_UID";

	public const string CREATED_BY_RES_UID = "CREATED_BY_RES_UID";

	public const string OLAP_ROLE = "OLAP_ROLE";

	public const string IS_INTRINSIC = "IS_INTRINSIC";

	public const string WORKFLOW_INSTANCE_UID = "WORKFLOW_INSTANCE_UID";

	public const string WORKFLOW_ENGINE_VERSION = "WORKFLOW_ENGINE_VERSION";

	public const string WORKFLOW_ASSOCIATION_UID = "WORKFLOW_ASSOCIATION_UID";

	public const string WORKFLOW_ASSOCIATION_NAME = "WORKFLOW_ASSOCIATION_NAME";

	public const string WORKFLOW_OWNER = "WORKFLOW_OWNER";

	public const string WORKFLOW_ERROR = "WORKFLOW_ERROR";

	public const string WORKFLOW_ERROR_RESPONSE_CODE = "WORKFLOW_ERROR_RESPONSE_CODE";

	public const string WORKFLOW_CREATED_DATE = "WORKFLOW_CREATED_DATE";

	public const string ENTERPRISE_PROJECT_TYPE_UID = "ENTERPRISE_PROJECT_TYPE_UID";

	public const string ENTERPRISE_PROJECT_TYPE_NAME = "ENTERPRISE_PROJECT_TYPE_NAME";

	public const string ENTERPRISE_PROJECT_TYPE_DESCRIPTION = "ENTERPRISE_PROJECT_TYPE_DESCRIPTION";

	public const string IS_DEFAULT_PROJECT_TYPE = "IS_DEFAULT_PROJECT_TYPE";

	public const string ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID = "ENTERPRISE_PROJECT_PLAN_TEMPLATE_UID";

	public const string ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME = "ENTERPRISE_PROJECT_WORKSPACE_TEMPLATE_NAME";

	public const string ENTERPRISE_PROJECT_TYPE_ORDER = "ENTERPRISE_PROJECT_TYPE_ORDER";

	public const string ENTERPRISE_PROJECT_TYPE_IMAGE_URL = "ENTERPRISE_PROJECT_TYPE_IMAGE_URL";

	public const string IS_MANAGED_PROJECT = "IS_MANAGED_PROJECT";

	public const string PROJ_IDENTIFIER_PREFIX = "PROJ_IDENTIFIER_PREFIX";

	public const string PROJ_IDENTIFIER_SEED = "PROJ_IDENTIFIER_SEED";

	public const string PROJ_IDENTIFIER_POSTFIX = "PROJ_IDENTIFIER_POSTFIX";

	public const string PROJ_IDENTIFIER_MINDIGIT = "PROJ_IDENTIFIER_MINDIGIT";

	public const string AUTO_CREATE_SUBWEBS = "AUTO_CREATE_SUBWEBS";

	public const string SYNC_USERS_TO_PROJECT_SITE = "SYNC_USERS_TO_PROJECT_SITE";

	public const string SYNC_TASKS_TO_TASKLIST = "SYNC_TASKS_TO_TASKLIST";

	public const string WSS_SERVER_URL = "WSS_SERVER_URL";

	public const string WSS_DEFAULT_LANGUAGE = "WSS_DEFAULT_LANGUAGE";

	public const string IS_CREATE_PDP = "IS_CREATE_PDP";

	public const string PHASE_UID = "PHASE_UID";

	public const string PHASE_NAME = "PHASE_NAME";

	public const string PHASE_DESCRIPTION = "PHASE_DESCRIPTION";

	public const string STAGE_UID = "STAGE_UID";

	public const string STAGE_NAME = "STAGE_NAME";

	public const string STAGE_DESCRIPTION = "STAGE_DESCRIPTION";

	public const string CHECKIN_REQUIRED = "CHECKIN_REQUIRED";

	public const string STAGE_SUBMIT_DESCRIPTION = "STAGE_SUBMIT_DESCRIPTION";

	public const string STATUS_PDP_UID = "STATUS_PDP_UID";

	public const string REQUIRED = "REQUIRED";

	public const string READ_ONLY = "READ_ONLY";

	public const string PDP_UID = "PDP_UID";

	public const string PDP_ID = "PDP_ID";

	public const string PDP_NAME = "PDP_NAME";

	public const string PDP_POSITION = "PDP_POSITION";

	public const string PDP_STAGE_DESCRIPTION = "PDP_STAGE_DESCRIPTION";

	public const string PDP_REQUIRES_ATTENTION = "PDP_REQUIRES_ATTENTION";

	public const string BEHAVIOR = "BEHAVIOR";

	public const string STAGE_ORDER = "STAGE_ORDER";

	public const string STAGE_STATUS = "STAGE_STATUS";

	public const string STAGE_ENTRY_DATE = "STAGE_ENTRY_DATE";

	public const string STAGE_COMPLETION_DATE = "STAGE_COMPLETION_DATE";

	public const string STAGE_INFO = "STAGE_INFO";

	public const string WORKFLOW_MOD_DATE = "WORKFLOW_MOD_DATE";

	public const string SUBMITTED_DATE = "SUBMITTED_DATE";

	public const string NEXT_STAGE1 = "NEXT_STAGE1";

	public const string NEXT_STAGE2 = "NEXT_STAGE2";

	public const string HAS_RESPLAN_ASSN = "HAS_RESPLAN_ASSN";

	public const string IS_ROLLED_DOWN = "IS_ROLLED_DOWN";

	public const string RESPLAN_UTILIZATION_TYPE = "RESPLAN_UTILIZATION_TYPE";

	public const string RESPLAN_UTILIZATION_DATE = "RESPLAN_UTILIZATION_DATE";

	public const string RESPLAN_START_DATE = "RESPLAN_START_DATE";

	public const string RESPLAN_FINISH_DATE = "RESPLAN_FINISH_DATE";

	public const string RESPLAN_CHECKOUTDATE = "RESPLAN_CHECKOUTDATE";

	public const string TB_BASE_START_0 = "TB_BASE_START_0";

	public const string TB_BASE_FINISH_0 = "TB_BASE_FINISH_0";

	public const string AB_BASE_START_0 = "AB_BASE_START_0";

	public const string AB_BASE_FINISH_0 = "AB_BASE_FINISH_0";

	public const string LW_EntityUID = "LW_EntityUID";

	public const string LW_EntityType = "LW_EntityType";

	public const string LW_TraceLevel = "LW_TraceLevel";

	public const string LW_CreatedBy = "LW_CreatedBy";

	public const string LW_CreatedDate = "LW_CreatedDate";

	public const string LW_ExpiryDate = "LW_ExpiryDate";

	public const string LW_Comment = "LW_Comment";

	public const string BEC_ContainerUID = "CONTAINER_UID";

	public const string BEC_ContainerTypeUID = "CNTR_TYPE_UID";

	public const string BEC_ContainerTypeName = "CNTR_TYPE_NAME";

	public const string BEC_BinaryData = "BINARY_DATA";
}
