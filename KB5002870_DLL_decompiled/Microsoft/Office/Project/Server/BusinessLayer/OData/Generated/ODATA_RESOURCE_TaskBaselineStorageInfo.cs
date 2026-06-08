using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_TaskBaselineStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_TaskBaselineStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_TaskBaselineStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_TaskBaseline", "MSP_EpmTaskBaseline", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_ProjectId",
			ColumnName = "ProjectUID"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_TaskId",
			ColumnName = "TaskUID"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_BaselineNumber",
			ColumnName = "BaselineNumber"
		}));
	}

	public override bool TryGetColumnRef(string propertyName, out SqlColumnReferenceBase sqlColumnRef)
	{
		if (base.TryGetColumnRef(propertyName, out sqlColumnRef))
		{
			return true;
		}
		IOdataResourceManager instance = OdataResourceManager.Instance;
		switch (instance.GetResourceIdForString(propertyName, context.LanguageCulture))
		{
		case "ODATA_RESOURCE_ProjectId":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectUID", "MSP_EpmTaskBaseline", null);
			break;
		case "ODATA_RESOURCE_TaskId":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskUID", "MSP_EpmTaskBaseline", null);
			break;
		case "ODATA_RESOURCE_BaselineNumber":
			sqlColumnRef = AddPropertyReference(propertyName, "BaselineNumber", "MSP_EpmTaskBaseline", null);
			break;
		case "ODATA_RESOURCE_ProjectName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectName", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_TaskBaselineBudgetCost":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBaselineBudgetCost", "MSP_EpmTaskBaseline", null);
			break;
		case "ODATA_RESOURCE_TaskBaselineBudgetWork":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBaselineBudgetWork", "MSP_EpmTaskBaseline", null);
			break;
		case "ODATA_RESOURCE_TaskBaselineCost":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBaselineCost", "MSP_EpmTaskBaseline", null);
			break;
		case "ODATA_RESOURCE_TaskBaselineDeliverableFinishDate":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBaselineDeliverableFinishDate", "MSP_EpmTaskBaseline", null);
			break;
		case "ODATA_RESOURCE_TaskBaselineDeliverableStartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBaselineDeliverableStartDate", "MSP_EpmTaskBaseline", null);
			break;
		case "ODATA_RESOURCE_TaskBaselineDuration":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBaselineDuration", "MSP_EpmTaskBaseline", null);
			break;
		case "ODATA_RESOURCE_TaskBaselineDurationString":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBaselineDurationString", "MSP_EpmTaskBaseline", null);
			break;
		case "ODATA_RESOURCE_TaskBaselineFinishDate":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBaselineFinishDate", "MSP_EpmTaskBaseline", null);
			break;
		case "ODATA_RESOURCE_TaskBaselineFinishDateString":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBaselineFinishDateString", "MSP_EpmTaskBaseline", null);
			break;
		case "ODATA_RESOURCE_TaskBaselineFixedCost":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBaselineFixedCost", "MSP_EpmTaskBaseline", null);
			break;
		case "ODATA_RESOURCE_TaskBaselineModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBaselineModifiedDate", "MSP_EpmTaskBaseline", null);
			break;
		case "ODATA_RESOURCE_TaskBaselineStartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBaselineStartDate", "MSP_EpmTaskBaseline", null);
			break;
		case "ODATA_RESOURCE_TaskBaselineStartDateString":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBaselineStartDateString", "MSP_EpmTaskBaseline", null);
			break;
		case "ODATA_RESOURCE_TaskBaselineWork":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskBaselineWork", "MSP_EpmTaskBaseline", null);
			break;
		case "ODATA_RESOURCE_TaskName":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskName", "MSP_EpmTask", null);
			break;
		default:
			sqlColumnRef = null;
			return false;
		}
		return true;
	}

	public override void ExecuteForEachProperty(Action<string, SqlColumnReferenceBase> methodToExecuteForEachProperty)
	{
		IOdataResourceManager instance = OdataResourceManager.Instance;
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_BaselineNumber", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskBaselineBudgetCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskBaselineBudgetWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskBaselineCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskBaselineDeliverableFinishDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskBaselineDeliverableStartDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskBaselineDuration", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskBaselineDurationString", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskBaselineFinishDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskBaselineFinishDateString", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskBaselineFixedCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskBaselineModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskBaselineStartDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskBaselineStartDateString", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskBaselineWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskName", context.LanguageCulture), methodToExecuteForEachProperty);
		base.ExecuteForEachProperty(methodToExecuteForEachProperty);
	}

	protected override ICustomFieldData LazyInitializeCustomFieldData()
	{
		return null;
	}

	protected override JoinProvider GetJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmTaskBaseline", null), BuildColumnReference("ProjectUID", "MSP_EpmProject", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmProject", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmProject", sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("TaskUID", "MSP_EpmTaskBaseline", null), BuildColumnReference("TaskUID", "MSP_EpmTask", null));
		sqlJoinReference = BuildJoin("MSP_EpmTask", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmTask", sqlJoinReference);
		return instance;
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		IOdataResourceManager instance2 = OdataResourceManager.Instance;
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("ProjectUID", "MSP_EpmTaskBaseline", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmTaskBaseline", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}={3}", BuildColumnReference("ProjectUID", "MSP_EpmTask", null), BuildColumnReference("ProjectUID", "MSP_EpmTaskBaseline", null), BuildColumnReference("TaskUID", "MSP_EpmTask", null), BuildColumnReference("TaskUID", "MSP_EpmTaskBaseline", null));
		sqlJoinReference = BuildJoin("MSP_EpmTaskBaseline", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Task", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1} AND {2}={3}", BuildColumnReference("ProjectUID", "MSP_EpmTaskBaselineByDay", null), BuildColumnReference("ProjectUID", "MSP_EpmTaskBaseline", null), BuildColumnReference("TaskUID", "MSP_EpmTaskBaselineByDay", null), BuildColumnReference("TaskUID", "MSP_EpmTaskBaseline", null));
		sqlJoinReference = BuildJoin("MSP_EpmTaskBaseline", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_TaskBaselineTimephasedDataSet", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
