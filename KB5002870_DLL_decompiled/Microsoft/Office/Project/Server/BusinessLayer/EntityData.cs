using Microsoft.Office.Project.Server.DataAccessLayer;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class EntityData
{
	public static SingleEntity Project = new SingleEntity(ProjectDataInfo.EntityInfo, "MSP_PROJECTS", new string[1] { "PROJ_UID" });

	public static SingleEntity Task = new SingleEntity(TaskDataInfo.EntityInfo, "MSP_TASKS", new string[2] { "PROJ_UID", "TASK_UID" });

	public static SingleEntity Resource = new SingleEntity(ResourceDataInfo.EntityInfo, "MSP_PROJECT_RESOURCES", new string[2] { "PROJ_UID", "RES_UID" });

	public static SingleEntity Assignment = new SingleEntity(AssignmentDataInfo.EntityInfo, "MSP_ASSIGNMENTS", new string[2] { "PROJ_UID", "ASSN_UID" });

	internal static TableInfo ResourceBookingTypeTableInfo = new TableInfo("MSP_PROJECT_RESOURCES", new ColumnInfo[2]
	{
		new ColumnInfo("RES_BOOKING_TYPE", ValidationType.ResourceBookingTypeValid),
		new ColumnInfo("RES_OPTINDX", ValidationType.SkipInternal)
	}, new string[2] { "PROJ_UID", "RES_UID" });

	internal static TableInfo DependencyTableInfo = new TableInfo("MSP_LINKS", new ColumnInfo[5]
	{
		new ColumnInfo("LINK_PRED_UID", ValidationType.SkipGuidValid),
		new ColumnInfo("LINK_SUCC_UID", ValidationType.SkipGuidValid),
		new ColumnInfo("LINK_TYPE", ValidationType.DependencyLinkTypeValid),
		new ColumnInfo("LINK_LAG", ValidationType.DependencyLinkLagValid),
		new ColumnInfo("LINK_LAG_FMT", ValidationType.DependencyLinkLagFormatValid)
	}, new string[2] { "PROJ_UID", "LINK_UID" });

	internal static TableInfo CalendarTableInfo = new TableInfo("MSP_PROJECT_CALENDARS", new ColumnInfo[6]
	{
		new ColumnInfo("CAL_NAME", ValidationType.SkipInternal),
		new ColumnInfo("CAL_BASE_UID", ValidationType.SkipInternal),
		new ColumnInfo("CAL_IS_BASE_CAL", ValidationType.SkipInternal),
		new ColumnInfo("CAL_ENTUID", ValidationType.SkipInternal),
		new ColumnInfo("CAL_IS_ENTERPRISE_CAL", ValidationType.SkipInternal),
		new ColumnInfo("CAL_INFO", ValidationType.SkipInternal)
	}, new string[2] { "PROJ_UID", "CAL_UID" });

	internal static TableInfo ProjectCustomFieldsTableInfo = new TableInfo("MSP_PROJ_CUSTOM_FIELD_VALUES", new string[13]
	{
		"CUSTOM_FIELD_UID", "PROJ_UID", "MD_PROP_UID", "MD_PROP_ID", "FIELD_TYPE_ENUM", "FLAG_VALUE", "DUR_VALUE", "NUM_VALUE", "DUR_FMT", "DATE_VALUE",
		"CODE_VALUE", "TEXT_VALUE", "INDICATOR_VALUE"
	}, new string[1] { "CUSTOM_FIELD_UID" });

	internal static TableInfo TaskCustomFieldsTableInfo = new TableInfo("MSP_TASK_CUSTOM_FIELD_VALUES", new string[14]
	{
		"CUSTOM_FIELD_UID", "PROJ_UID", "TASK_UID", "MD_PROP_UID", "MD_PROP_ID", "FIELD_TYPE_ENUM", "FLAG_VALUE", "DUR_VALUE", "NUM_VALUE", "DUR_FMT",
		"DATE_VALUE", "CODE_VALUE", "TEXT_VALUE", "INDICATOR_VALUE"
	}, new string[1] { "CUSTOM_FIELD_UID" });

	internal static TableInfo ProjectResourceCustomFieldsTableInfo = new TableInfo("MSP_PROJ_RES_CUSTOM_FIELD_VALUES", new string[14]
	{
		"CUSTOM_FIELD_UID", "PROJ_UID", "RES_UID", "MD_PROP_UID", "MD_PROP_ID", "FIELD_TYPE_ENUM", "FLAG_VALUE", "DUR_VALUE", "NUM_VALUE", "DUR_FMT",
		"DATE_VALUE", "CODE_VALUE", "TEXT_VALUE", "INDICATOR_VALUE"
	}, new string[1] { "CUSTOM_FIELD_UID" });

	internal static TableInfo AssignmentCustomFieldsTableInfo = new TableInfo("MSP_ASSN_CUSTOM_FIELD_VALUES", new string[14]
	{
		"CUSTOM_FIELD_UID", "PROJ_UID", "ASSN_UID", "MD_PROP_UID", "MD_PROP_ID", "FIELD_TYPE_ENUM", "FLAG_VALUE", "DUR_VALUE", "NUM_VALUE", "DUR_FMT",
		"DATE_VALUE", "CODE_VALUE", "TEXT_VALUE", "INDICATOR_VALUE"
	}, new string[1] { "CUSTOM_FIELD_UID" });

	internal static TableInfo LocalCustomFieldDefinitions = new TableInfo("MSP_PROJECT_CUSTOM_FIELDS", new string[24]
	{
		"PROJ_UID", "MD_PROP_ID", "MD_PROP_UID", "MD_PROP_UID_SECONDARY", "MD_PROP_ID_SECONDARY", "MD_ENT_TYPE_UID", "MD_PROP_NAME", "MD_LOOKUP_TABLE_UID", "MD_LOOKUP_DIMENSION_MASK", "MD_LOOKUP_IS_MEASURE",
		"MD_FREEFORM_ROLE", "MD_PROP_IS_REQUIRED", "MD_AGGREGATION_TYPE_ENUM", "MD_PROP_TYPE_ENUM", "MD_PROP_DEFAULT_VALUE", "MD_PROP_IS_LEAF_NODE_ONLY", "MD_PROP_MAX_VALUES", "MD_PROP_USE_FOR_MATCHING", "MD_PROP_FORMULA", "MD_PROP_GRAPHICAL_INDICATOR",
		"MD_PROP_SUMM_GRAPHICAL_INDICATOR", "MD_PROP_PROJ_SUMM_GRAPHICAL_INDICATOR", "MD_PROP_GRAPHICAL_INDICATOR_TOOLTIP", "MD_PROP_ROLLDOWN_TO_ASSN"
	}, new string[2] { "PROJ_UID", "MD_PROP_UID" });

	internal static TableInfo LocalLookupTables = new TableInfo("MSP_PROJECT_LOOKUP_TABLES", new string[6] { "LT_UID", "PROJ_UID", "LT_SORT_ORDER_ENUM", "LT_PRIMARY_LCID", "LT_FILL_ALL_LEVELS", "MOD_DATE" }, new string[2] { "PROJ_UID", "LT_UID" });

	internal static TableInfo LocalLookupTableMasks = new TableInfo("MSP_PROJECT_LOOKUP_TABLE_MASKS", new string[6] { "LT_UID", "PROJ_UID", "LT_MASK_STRUCT_LEVEL", "LT_MASK_STRUCT_TYPE_ENUM", "LT_MASK_STRUCT_LENGTH", "LT_MASK_VALUE_SEPARATOR" }, new string[3] { "PROJ_UID", "LT_UID", "LT_MASK_STRUCT_LEVEL" });

	internal static TableInfo LocalLookupTableTrees = new TableInfo("MSP_PROJECT_LOOKUP_TABLE_STRUCTURES", new string[15]
	{
		"LT_STRUCT_UID", "LT_UID", "PROJ_UID", "LT_PARENT_STRUCT_UID", "LT_VALUE_DUR", "LT_VALUE_DUR_FMT", "LT_VALUE_NUM", "LT_VALUE_DATE", "LT_VALUE_TEXT", "LT_VALUE_FULL",
		"LT_VALUE_DESC", "LT_VALUE_SORT_INDEX", "LT_VALUE_LOCALIZED_COOKIE", "LT_VALUE_PHONETIC", "LT_STRUCT_COOKIE"
	}, new string[2] { "PROJ_UID", "LT_STRUCT_UID" });
}
