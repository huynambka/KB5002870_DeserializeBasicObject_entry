using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_ResourceConstraintScenarioStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_ResourceConstraintScenarioStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_ResourceConstraintScenarioStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_ResourceConstraintScenario", "MSP_EpmPortfolioResourceConstraintScenario_UserView", context, "", new KeyPropertyInfo
		{
			PropertyName = "ODATA_RESOURCE_ScenarioId",
			ColumnName = "ScenarioUID"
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
			sqlColumnRef = AddPropertyReference(propertyName, "ScenarioUID", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_AllocationThreshold":
			sqlColumnRef = AddPropertyReference(propertyName, "AllocationThreshold", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_AnalysisId":
			sqlColumnRef = AddPropertyReference(propertyName, "AnalysisUID", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_AnalysisName":
			sqlColumnRef = AddPropertyReference(propertyName, "AnalysisName", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_ConstraintType":
			sqlColumnRef = AddPropertyReference(propertyName, "ConstraintType", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_ConstraintValue":
			sqlColumnRef = AddPropertyReference(propertyName, "ConstraintValue", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_CostConstraintScenarioId":
			sqlColumnRef = AddPropertyReference(propertyName, "CostConstraintScenarioUID", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_CostConstraintScenarioName":
			sqlColumnRef = AddPropertyReference(propertyName, "CostConstraintScenarioName", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_CreatedByResourceId":
			sqlColumnRef = AddPropertyReference(propertyName, "CreatedByResourceUID", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_CreatedByResourceName":
			sqlColumnRef = AddPropertyReference(propertyName, "CreatedByResourceName", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_CreatedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "CreatedDate", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_EnforceProjectDependencies":
			sqlColumnRef = AddPropertyReference(propertyName, "EnforceProjectDependencies", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_EnforceSchedulingConstraints":
			sqlColumnRef = AddPropertyReference(propertyName, "EnforceSchedulingConstraints", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_HiringType":
			sqlColumnRef = AddPropertyReference(propertyName, "HiringType", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_ModifiedByResourceId":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedByResourceUID", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_ModifiedByResourceName":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedByResourceName", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_ModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedDate", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_RateTable":
			sqlColumnRef = AddPropertyReference(propertyName, "RateTable", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_ScenarioDescription":
			sqlColumnRef = AddPropertyReference(propertyName, "ScenarioDescription", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_ScenarioName":
			sqlColumnRef = AddPropertyReference(propertyName, "ScenarioName", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AllocationThreshold", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AnalysisId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AnalysisName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ConstraintType", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ConstraintValue", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CostConstraintScenarioId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CostConstraintScenarioName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CreatedByResourceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CreatedByResourceName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CreatedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_EnforceProjectDependencies", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_EnforceSchedulingConstraints", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_HiringType", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedByResourceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedByResourceName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_RateTable", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ScenarioDescription", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ScenarioId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ScenarioName", context.LanguageCulture), methodToExecuteForEachProperty);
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
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_EpmResource", null), BuildColumnReference("CreatedByResourceUID", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmPortfolioResourceConstraintScenario_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_CreatedByResource", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_EpmResource", null), BuildColumnReference("ModifiedByResourceUID", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmPortfolioResourceConstraintScenario_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_ModifiedByResource", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("AnalysisUID", "MSP_EpmPortfolioAnalysis_UserView", null), BuildColumnReference("AnalysisUID", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmPortfolioResourceConstraintScenario_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Analysis", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("CostConstraintScenarioUID", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null), BuildColumnReference("ScenarioUID", "MSP_EpmPortfolioCostConstraintScenario_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmPortfolioResourceConstraintScenario_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_CostConstraintScenario", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ScenarioUID", "MSP_EpmPortfolioResourceConstraintProject_UserView", null), BuildColumnReference("ScenarioUID", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmPortfolioResourceConstraintScenario_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_ResourceScenarioProjects", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
