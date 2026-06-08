using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_ResourceScenarioProjectStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_ResourceScenarioProjectStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_ResourceScenarioProjectStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_ResourceScenarioProject", "MSP_EpmPortfolioResourceConstraintProject_UserView", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_ScenarioId",
			ColumnName = "ScenarioUID"
		}, new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_ProjectId",
			ColumnName = "ProjectUID"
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
		case "ODATA_RESOURCE_ScenarioId":
			sqlColumnRef = AddPropertyReference(propertyName, "ScenarioUID", "MSP_EpmPortfolioResourceConstraintProject_UserView", null);
			break;
		case "ODATA_RESOURCE_ProjectId":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectUID", "MSP_EpmPortfolioResourceConstraintProject_UserView", null);
			break;
		case "ODATA_RESOURCE_AbsolutePriority":
			sqlColumnRef = AddPropertyReference(propertyName, "AbsolutePriority", "MSP_EpmPortfolioResourceConstraintProject_UserView", null);
			break;
		case "ODATA_RESOURCE_AnalysisId":
			sqlColumnRef = AddPropertyReference(propertyName, "AnalysisUID", "MSP_EpmPortfolioResourceConstraintProject_UserView", null);
			break;
		case "ODATA_RESOURCE_AnalysisName":
			sqlColumnRef = AddPropertyReference(propertyName, "AnalysisName", "MSP_EpmPortfolioResourceConstraintProject_UserView", null);
			break;
		case "ODATA_RESOURCE_CostConstraintScenarioId":
			sqlColumnRef = AddPropertyReference(propertyName, "CostConstraintScenarioUID", "MSP_EpmPortfolioResourceConstraintProject_UserView", null);
			break;
		case "ODATA_RESOURCE_CostConstraintScenarioName":
			sqlColumnRef = AddPropertyReference(propertyName, "CostConstraintScenarioName", "MSP_EpmPortfolioResourceConstraintProject_UserView", null);
			break;
		case "ODATA_RESOURCE_ForceAliasLookupTableId":
			sqlColumnRef = AddPropertyReference(propertyName, "ForceAliasLookupTableUID", "MSP_EpmPortfolioResourceConstraintProject_UserView", null);
			break;
		case "ODATA_RESOURCE_ForceAliasLookupTableName":
			sqlColumnRef = AddPropertyReference(propertyName, "ForceAliasLookupTableName", "MSP_EpmPortfolioResourceConstraintProject_UserView", null);
			break;
		case "ODATA_RESOURCE_ForceStatus":
			sqlColumnRef = AddPropertyReference(propertyName, "ForceStatus", "MSP_EpmPortfolioResourceConstraintProject_UserView", null);
			break;
		case "ODATA_RESOURCE_HardConstraintValue":
			sqlColumnRef = AddPropertyReference(propertyName, "HardConstraintValue", "MSP_EpmPortfolioResourceConstraintProject_UserView", null);
			break;
		case "ODATA_RESOURCE_NewStartDate":
			sqlColumnRef = AddPropertyReference(propertyName, "NewStartDate", "MSP_EpmPortfolioResourceConstraintProject_UserView", null);
			break;
		case "ODATA_RESOURCE_Priority":
			sqlColumnRef = AddPropertyReference(propertyName, "Priority", "MSP_EpmPortfolioResourceConstraintProject_UserView", null);
			break;
		case "ODATA_RESOURCE_ProjectName":
			sqlColumnRef = AddPropertyReference(propertyName, "ProjectName", "MSP_EpmPortfolioResourceConstraintProject_UserView", null);
			break;
		case "ODATA_RESOURCE_ResourceCost":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceCost", "MSP_EpmPortfolioResourceConstraintProject_UserView", null);
			break;
		case "ODATA_RESOURCE_ResourceWork":
			sqlColumnRef = AddPropertyReference(propertyName, "ResourceWork", "MSP_EpmPortfolioResourceConstraintProject_UserView", null);
			break;
		case "ODATA_RESOURCE_ScenarioName":
			sqlColumnRef = AddPropertyReference(propertyName, "ScenarioName", "MSP_EpmPortfolioResourceConstraintProject_UserView", null);
			break;
		case "ODATA_RESOURCE_Status":
			sqlColumnRef = AddPropertyReference(propertyName, "Status", "MSP_EpmPortfolioResourceConstraintProject_UserView", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AbsolutePriority", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AnalysisId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AnalysisName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CostConstraintScenarioId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CostConstraintScenarioName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ForceAliasLookupTableId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ForceAliasLookupTableName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ForceStatus", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_HardConstraintValue", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_NewStartDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Priority", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ProjectName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ResourceWork", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ScenarioId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ScenarioName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_Status", context.LanguageCulture), methodToExecuteForEachProperty);
		base.ExecuteForEachProperty(methodToExecuteForEachProperty);
	}

	protected override ICustomFieldData LazyInitializeCustomFieldData()
	{
		return null;
	}

	protected override JoinProvider GetJoinProvider()
	{
		return JoinProvider.GetInstance();
	}

	protected override JoinProvider GetNavigationalJoinProvider()
	{
		JoinProvider instance = JoinProvider.GetInstance();
		IOdataResourceManager instance2 = OdataResourceManager.Instance;
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ProjectUID", "MSP_EpmProject", null), BuildColumnReference("ProjectUID", "MSP_EpmPortfolioResourceConstraintProject_UserView", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmPortfolioResourceConstraintProject_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Project", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("AnalysisUID", "MSP_EpmPortfolioAnalysis_UserView", null), BuildColumnReference("AnalysisUID", "MSP_EpmPortfolioResourceConstraintProject_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmPortfolioResourceConstraintProject_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Analysis", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ScenarioUID", "MSP_EpmPortfolioCostConstraintScenario_UserView", null), BuildColumnReference("CostConstraintScenarioUID", "MSP_EpmPortfolioResourceConstraintProject_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmPortfolioResourceConstraintProject_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_CostConstraintScenario", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ScenarioUID", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null), BuildColumnReference("ScenarioUID", "MSP_EpmPortfolioResourceConstraintProject_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmPortfolioResourceConstraintProject_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_ResourceConstraintScenario", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
