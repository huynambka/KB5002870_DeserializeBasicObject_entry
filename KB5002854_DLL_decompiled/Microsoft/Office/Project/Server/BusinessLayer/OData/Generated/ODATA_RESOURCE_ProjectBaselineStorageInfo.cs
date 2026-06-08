using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_ProjectBaselineStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_ProjectBaselineStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_ProjectBaselineStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_ProjectBaseline", "MSP_ProjectBaseline_ODATAView", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_ProjectId",
			ColumnName = "ProjectUID"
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
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectUID", "MSP_ProjectBaseline_ODATAView", null);
			break;
		case "ODATA_RESOURCE_BaselineNumber":
			sqlColumnRef = AddPropertyReference(propertyName, "BaselineNumber", "MSP_ProjectBaseline_ODATAView", null);
			break;
		case "ODATA_RESOURCE_ProjectBaselineBudgetCost":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectBaselineBudgetCost", "MSP_ProjectBaseline_ODATAView", null);
			break;
		case "ODATA_RESOURCE_ProjectBaselineBudgetWork":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectBaselineBudgetWork", "MSP_ProjectBaseline_ODATAView", null);
			break;
		case "ODATA_RESOURCE_ProjectBaselineCost":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectBaselineCost", "MSP_ProjectBaseline_ODATAView", null);
			break;
		case "ODATA_RESOURCE_ProjectBaselineDeliverableFinishDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectBaselineDeliverableFinishDate", "MSP_ProjectBaseline_ODATAView", null);
			break;
		case "ODATA_RESOURCE_ProjectBaselineDeliverableStartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectBaselineDeliverableStartDate", "MSP_ProjectBaseline_ODATAView", null);
			break;
		case "ODATA_RESOURCE_ProjectBaselineDuration":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectBaselineDuration", "MSP_ProjectBaseline_ODATAView", null);
			break;
		case "ODATA_RESOURCE_ProjectBaselineDurationString":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectBaselineDurationString", "MSP_ProjectBaseline_ODATAView", null);
			break;
		case "ODATA_RESOURCE_ProjectBaselineFinishDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectBaselineFinishDate", "MSP_ProjectBaseline_ODATAView", null);
			break;
		case "ODATA_RESOURCE_ProjectBaselineFinishDateString":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectBaselineFinishDateString", "MSP_ProjectBaseline_ODATAView", null);
			break;
		case "ODATA_RESOURCE_ProjectBaselineFixedCost":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectBaselineFixedCost", "MSP_ProjectBaseline_ODATAView", null);
			break;
		case "ODATA_RESOURCE_ProjectBaselineModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectBaselineModifiedDate", "MSP_ProjectBaseline_ODATAView", null);
			break;
		case "ODATA_RESOURCE_ProjectBaselineStartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectBaselineStartDate", "MSP_ProjectBaseline_ODATAView", null);
			break;
		case "ODATA_RESOURCE_ProjectBaselineStartDateString":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectBaselineStartDateString", "MSP_ProjectBaseline_ODATAView", null);
			break;
		case "ODATA_RESOURCE_ProjectBaselineWork":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectBaselineWork", "MSP_ProjectBaseline_ODATAView", null);
			break;
		case "ODATA_RESOURCE_ProjectName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectName", "MSP_EpmProject", null);
			break;
		case "ODATA_RESOURCE_TaskId":
			sqlColumnRef = AddPropertyReference(propertyName, "TaskUID", "MSP_ProjectBaseline_ODATAView", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectBaselineBudgetCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectBaselineBudgetWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectBaselineCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectBaselineDeliverableFinishDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectBaselineDeliverableStartDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectBaselineDuration", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectBaselineDurationString", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectBaselineFinishDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectBaselineFinishDateString", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectBaselineFixedCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectBaselineModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectBaselineStartDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectBaselineStartDateString", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectBaselineWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_TaskId", context.LanguageCulture), methodToExecuteForEachProperty);
		base.ExecuteForEachProperty(methodToExecuteForEachProperty);
	}

	protected override ICustomFieldData LazyInitializeCustomFieldData()
	{
		return null;
	}

	protected override JoinProvider GetJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_ProjectBaseline_ODATAView", null), BuildColumnReference("ProjectUID", "MSP_EpmProject", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmProject", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath("MSP_EpmProject", sqlJoinReference);
		return instance;
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		IOdataResourceManager instance2 = OdataResourceManager.Instance;
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("ProjectUID", "MSP_ProjectBaseline_ODATAView", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_ProjectBaseline_ODATAView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
