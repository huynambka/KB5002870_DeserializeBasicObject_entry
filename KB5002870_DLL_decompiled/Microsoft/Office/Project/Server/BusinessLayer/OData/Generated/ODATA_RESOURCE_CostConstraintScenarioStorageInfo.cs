using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData.Generated;

internal class ODATA_RESOURCE_CostConstraintScenarioStorageInfo : EntityStorageInfo
{
	protected ODATA_RESOURCE_CostConstraintScenarioStorageInfo(IODataContext context, ReferencesBuilder refBuilder)
		: base(context, refBuilder)
	{
	}

	public static EntityStorageInfo GetInstance(IODataContext context)
	{
		return new ODATA_RESOURCE_CostConstraintScenarioStorageInfo(context, ReferencesBuilder.GetInstance("ODATA_RESOURCE_CostConstraintScenario", "MSP_EpmPortfolioCostConstraintScenario_UserView", context, "", new KeyPropertyInfo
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
			sqlColumnRef = AddPropertyReference(propertyName, "ScenarioUID", "MSP_EpmPortfolioCostConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_AnalysisId":
			sqlColumnRef = AddPropertyReference(propertyName, "AnalysisUID", "MSP_EpmPortfolioCostConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_AnalysisName":
			sqlColumnRef = AddPropertyReference(propertyName, "AnalysisName", "MSP_EpmPortfolioCostConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_CreatedByResourceId":
			sqlColumnRef = AddPropertyReference(propertyName, "CreatedByResourceUID", "MSP_EpmPortfolioCostConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_CreatedByResourceName":
			sqlColumnRef = AddPropertyReference(propertyName, "CreatedByResourceName", "MSP_EpmPortfolioCostConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_CreatedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "CreatedDate", "MSP_EpmPortfolioCostConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_ModifiedByResourceId":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedByResourceUID", "MSP_EpmPortfolioCostConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_ModifiedByResourceName":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedByResourceName", "MSP_EpmPortfolioCostConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_ModifiedDate":
			sqlColumnRef = AddPropertyReference(propertyName, "ModifiedDate", "MSP_EpmPortfolioCostConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_ScenarioDescription":
			sqlColumnRef = AddPropertyReference(propertyName, "ScenarioDescription", "MSP_EpmPortfolioCostConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_ScenarioName":
			sqlColumnRef = AddPropertyReference(propertyName, "ScenarioName", "MSP_EpmPortfolioCostConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_SelectedProjectsCost":
			sqlColumnRef = AddPropertyReference(propertyName, "SelectedProjectsCost", "MSP_EpmPortfolioCostConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_SelectedProjectsPriority":
			sqlColumnRef = AddPropertyReference(propertyName, "SelectedProjectsPriority", "MSP_EpmPortfolioCostConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_UnselectedProjectsCost":
			sqlColumnRef = AddPropertyReference(propertyName, "UnselectedProjectsCost", "MSP_EpmPortfolioCostConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_UnselectedProjectsPriority":
			sqlColumnRef = AddPropertyReference(propertyName, "UnselectedProjectsPriority", "MSP_EpmPortfolioCostConstraintScenario_UserView", null);
			break;
		case "ODATA_RESOURCE_UseDependencies":
			sqlColumnRef = AddPropertyReference(propertyName, "UseDependencies", "MSP_EpmPortfolioCostConstraintScenario_UserView", null);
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
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AnalysisId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_AnalysisName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CreatedByResourceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CreatedByResourceName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_CreatedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedByResourceId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedByResourceName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ModifiedDate", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ScenarioDescription", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ScenarioId", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_ScenarioName", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_SelectedProjectsCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_SelectedProjectsPriority", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_UnselectedProjectsCost", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_UnselectedProjectsPriority", context.LanguageCulture), methodToExecuteForEachProperty);
		ExecuteForPropertyName(instance.GetStringValue("ODATA_RESOURCE_UseDependencies", context.LanguageCulture), methodToExecuteForEachProperty);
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
		SqlConditionPart onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_EpmResource", null), BuildColumnReference("CreatedByResourceUID", "MSP_EpmPortfolioCostConstraintScenario_UserView", null));
		SqlJoinReference sqlJoinReference = BuildJoin("MSP_EpmPortfolioCostConstraintScenario_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_CreatedByResource", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ResourceUID", "MSP_EpmResource", null), BuildColumnReference("ModifiedByResourceUID", "MSP_EpmPortfolioCostConstraintScenario_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmPortfolioCostConstraintScenario_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_ModifiedByResource", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("AnalysisUID", "MSP_EpmPortfolioAnalysis_UserView", null), BuildColumnReference("AnalysisUID", "MSP_EpmPortfolioCostConstraintScenario_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmPortfolioCostConstraintScenario_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_Analysis", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("CostConstraintScenarioUID", "MSP_EpmPortfolioResourceConstraintScenario_UserView", null), BuildColumnReference("ScenarioUID", "MSP_EpmPortfolioCostConstraintScenario_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmPortfolioCostConstraintScenario_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_ResourceConstraintScenarios", context.LanguageCulture), sqlJoinReference);
		onClause = BuildOnClause("{0}={1}", BuildColumnReference("ScenarioUID", "MSP_EpmPortfolioCostConstraintProject_UserView", null), BuildColumnReference("ScenarioUID", "MSP_EpmPortfolioCostConstraintScenario_UserView", null));
		sqlJoinReference = BuildJoin("MSP_EpmPortfolioCostConstraintScenario_UserView", null, JoinType.LEFT_JOIN, onClause);
		instance.AppendJoinToPath(instance2.GetStringValue("ODATA_RESOURCE_CostScenarioProjects", context.LanguageCulture), sqlJoinReference);
		return instance;
	}
}
