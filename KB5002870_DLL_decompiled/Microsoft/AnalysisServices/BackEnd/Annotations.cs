using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

public class Annotations
{
	public const string DefaultMeasure = "DefaultMeasure";

	public const string IsLinkedTable = "IsLinkedTable";

	public const string IsTablePrivate = "IsTablePrivate";

	public const string LinguisticSchemas = "LinguisticSchemas";

	public const string LinguisticSchema = "LinguisticSchema";

	public const string LinguisticDesignerState = "LinguisticDesignerState";

	public const string SandboxVersion = "SandboxVersion";

	public const string ConnectionEditUISource = "ConnectionEditUISource";

	public const string CustomParameters = "CustomParameters";

	public const string IsQueryEditorUsed = "IsQueryEditorUsed";

	public const string IsSystemTable = "IsSystemTable";

	public const string MODIFIED_IN_PP = "MODIFIED_IN_PP";

	public const string PasswordRemoved = "PasswordRemoved";

	public const string QueryEditorSerialization = "QueryEditorSerialization";

	public const string RSQueryDesignState = "RSQueryDesignState";

	public const string RSQueryCommandText = "RSQueryCommandText";

	public const string RSQueryCommandType = "RSQueryCommandType";

	public const string TableWidgetSerialization = "TableWidgetSerialization";

	public const string TableWidgetSourceTable = "TableWidgetSourceTable";

	public const string ColumnCategorySetBy = "CategorySetBy";

	public const string ColumnSuggestedCategory = "SuggestedCategory";

	public const string DeleteNotAllowed = "DeleteNotAllowed";

	public const string Format = "Format";

	public const string ShortColumnId = "ShortColumnId";

	public const string MeasureAggregation = "Aggregation";

	public const string MeasureApplication = "Application";

	public const string MeasureApplicationExcel = "Excel";

	public const string MeasureColumn = "Column";

	public const string MeasureIsPrivate = "IsPrivate";

	public const string MeasureMainObjectName = "MainObjectName";

	public const string MeasureMainObjectType = "MainObjectType";

	public const string MeasureMainObjectTypeValue = "Measure";

	public const string MeasureRefCount = "RefCount";

	public const string MeasureType = "Type";

	public const string MeasureTypeImplicit = "Implicit";

	public const string MeasureTypeKPI = "Kpi";

	public const string MeasureTypeSupportKpi = "SupportKpi";

	public const string MeasureTypeSupportMdx = "SupportMdx";

	public const string MeasureTypeUser = "User";

	public const string MeasureFullName = "FullName";

	public const string MeasureTable = "Table";

	public const string KpiGoalType = "GoalType";

	public const string KpiGoalMeasure = "GoalMeasure";

	public const string KpiGoalMeasureTableName = "GoalMeasureTableName";

	public const string KpiGoalValue = "GoalValue";

	public const string KpiValueDescription = "ValueDescription";

	public const string KpiGoalDescription = "GoalDescription";

	public const string KpiStatusDescription = "StatusDescription";

	public const string KpiTrendDescription = "TrendDescription";

	public const string KpiStatusType = "KpiStatusType";

	public const string KpiThresholdType = "KpiThresholdType";

	public const string KpiThresholdOrdering = "KpiThresholdOrdering";

	public const string KpiThresholdCount = "KpiThresholdCount";

	public const string KpiThreshold = "KpiThreshold_{0}";

	public const string TM_ExtProp_Prefix = "_TM_ExtProp_";

	public const string TM_ExtProp_DataSourceID = "_TM_ExtProp_DataSourceID";

	public const string TM_ExtProp_IsLogical = "_TM_ExtProp_IsLogical";

	public const string TM_ExtProp_FriendlyName = "_TM_ExtProp_FriendlyName";

	public const string TM_ExtProp_DbTableName = "_TM_ExtProp_DbTableName";

	public const string TM_ExtProp_TableType = "_TM_ExtProp_TableType";

	public const string TM_ExtProp_Description = "_TM_ExtProp_Description";

	public const string TM_ExtProp_QueryDefinition = "_TM_ExtProp_QueryDefinition";

	internal static readonly HashSet<string> MarkedForRemoval = new HashSet<string>
	{
		"Column", "DefaultMeasure", "DeleteNotAllowed", "IsQueryEditorUsed", "Aggregation", "Application", "Excel", "RefCount", "Type", "Implicit",
		"User", "Kpi", "MODIFIED_IN_PP", "PasswordRemoved", "ShortColumnId", "_TM_ExtProp_DataSourceID", "_TM_ExtProp_Description", "_TM_ExtProp_FriendlyName", "_TM_ExtProp_IsLogical", "_TM_ExtProp_TableType"
	};

	internal static readonly HashSet<string> KpiAnnotationKeys = new HashSet<string>
	{
		"GoalType", "GoalMeasure", "GoalMeasureTableName", "GoalValue", "KpiThresholdCount", "KpiStatusType", "KpiThreshold_{0}", "KpiThresholdOrdering", "KpiThresholdType", "ValueDescription",
		"GoalDescription", "StatusDescription", "TrendDescription"
	};
}
